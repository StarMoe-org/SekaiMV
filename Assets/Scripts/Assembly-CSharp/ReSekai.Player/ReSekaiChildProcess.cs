#if UNITY_STANDALONE || UNITY_EDITOR
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace ReSekai
{
	/// <summary>
	/// A child process with redirected standard streams. IL2CPP does not implement Process.Start (it fails with
	/// "Native error= Success"), so on Windows this calls CreateProcess itself. The child runs in a job object, and
	/// <see cref="Kill"/> ends the whole tree: package managers install launchers that start the real program as a
	/// grandchild.
	/// </summary>
	public sealed class ReSekaiChildProcess : IDisposable
	{
		public Stream StandardInput { get; private set; }
		public Stream StandardOutput { get; private set; }
		public Stream StandardError { get; private set; }

		public static ReSekaiChildProcess Start(string exe, string arguments, bool input, bool output, bool error)
		{
			return new ReSekaiChildProcess(exe, arguments, input, output, error);
		}

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
		private IntPtr process;
		private IntPtr job;

		// Handles become inheritable only inside this lock, so a child started at the same time on another
		// thread cannot keep this child's pipes open.
		private static readonly object startLock = new object();

		private ReSekaiChildProcess(string exe, string arguments, bool input, bool output, bool error)
		{
			var sa = new SecurityAttributes { nLength = Marshal.SizeOf(typeof(SecurityAttributes)), bInheritHandle = 1 };
			var childEnds = new IntPtr[3];
			IntPtr nul = IntPtr.Zero;
			lock (startLock)
			{
				try
				{
					IntPtr Unused()
					{
						if (nul == IntPtr.Zero) nul = Check(CreateFileW("NUL", 0xC0000000, 3, ref sa, 3, 0, IntPtr.Zero), "NUL");
						return nul;
					}
					IntPtr Pipe(bool childReads, out Stream parentEnd)
					{
						Check(CreatePipe(out IntPtr read, out IntPtr write, ref sa, 0), "CreatePipe");
						IntPtr mine = childReads ? write : read;
						SetHandleInformation(mine, 1, 0);
						// Mono's FileStream(SafeFileHandle, ...) never closes the handle, so closing the stream would not
						// end the child's input; the IntPtr overload with ownsHandle does (Mono's own Process uses it).
#pragma warning disable 618
						parentEnd = new FileStream(mine, childReads ? FileAccess.Write : FileAccess.Read, true, 4096);
#pragma warning restore 618
						return childReads ? read : write;
					}
					Stream s = null;
					childEnds[0] = input ? Pipe(true, out s) : Unused();
					if (input) StandardInput = s;
					childEnds[1] = output ? Pipe(false, out s) : Unused();
					if (output) StandardOutput = s;
					childEnds[2] = error ? Pipe(false, out s) : Unused();
					if (error) StandardError = s;

					var si = new StartupInfo
					{
						cb = Marshal.SizeOf(typeof(StartupInfo)),
						dwFlags = 0x100, // STARTF_USESTDHANDLES
						hStdInput = childEnds[0],
						hStdOutput = childEnds[1],
						hStdError = childEnds[2]
					};
					var commandLine = new StringBuilder("\"" + exe + "\" " + arguments);
					// CREATE_NO_WINDOW | CREATE_SUSPENDED: joins the job before it can start anything.
					if (!CreateProcessW(exe, commandLine, IntPtr.Zero, IntPtr.Zero, true, 0x08000004, IntPtr.Zero, null, ref si, out ProcessInformation pi))
					{
						int code = Marshal.GetLastWin32Error();
						throw new Win32Exception(code, "无法启动 " + exe + "：" + new Win32Exception(code).Message);
					}
					process = pi.hProcess;
					job = CreateJobObjectW(IntPtr.Zero, IntPtr.Zero);
					if (job != IntPtr.Zero && !AssignProcessToJobObject(job, process))
					{
						CloseHandle(job);
						job = IntPtr.Zero;
					}
					ResumeThread(pi.hThread);
					CloseHandle(pi.hThread);
				}
				catch
				{
					Dispose();
					throw;
				}
				finally
				{
					// The child has its own copies now.
					foreach (IntPtr h in childEnds)
					{
						if (h != IntPtr.Zero && h != nul) CloseHandle(h);
					}
					if (nul != IntPtr.Zero) CloseHandle(nul);
				}
			}
		}

		private static IntPtr Check(IntPtr handle, string what)
		{
			if (handle == IntPtr.Zero || handle == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error(), what);
			return handle;
		}

		private static void Check(bool ok, string what)
		{
			if (!ok) throw new Win32Exception(Marshal.GetLastWin32Error(), what);
		}

		/// <summary>Waits up to this many milliseconds (-1: no limit); true once the process has exited.</summary>
		public bool WaitForExit(int milliseconds) => process == IntPtr.Zero || WaitForSingleObject(process, unchecked((uint)milliseconds)) == 0;

		public bool HasExited => WaitForExit(0);

		public int ExitCode => GetExitCodeProcess(process, out uint code) ? unchecked((int)code) : -1;

		/// <summary>Ends the process and everything it started.</summary>
		public void Kill()
		{
			if (process == IntPtr.Zero) return;
			if ((job == IntPtr.Zero || !TerminateJobObject(job, 1)) && !HasExited) TerminateProcess(process, 1);
		}

		public void Dispose()
		{
			foreach (Stream stream in new[] { StandardInput, StandardOutput, StandardError })
			{
				try { stream?.Dispose(); }
				catch (IOException) { } // input still buffered for a child that has gone
			}
			if (process != IntPtr.Zero) CloseHandle(process);
			if (job != IntPtr.Zero) CloseHandle(job);
			process = job = IntPtr.Zero;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct SecurityAttributes
		{
			public int nLength;
			public IntPtr lpSecurityDescriptor;
			public int bInheritHandle;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct StartupInfo
		{
			public int cb;
			public IntPtr lpReserved, lpDesktop, lpTitle;
			public int dwX, dwY, dwXSize, dwYSize, dwXCountChars, dwYCountChars, dwFillAttribute, dwFlags;
			public short wShowWindow, cbReserved2;
			public IntPtr lpReserved2, hStdInput, hStdOutput, hStdError;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct ProcessInformation
		{
			public IntPtr hProcess, hThread;
			public int dwProcessId, dwThreadId;
		}

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool CreatePipe(out IntPtr read, out IntPtr write, ref SecurityAttributes sa, int size);
		[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
		private static extern IntPtr CreateFileW(string name, uint access, uint share, ref SecurityAttributes sa, uint disposition, uint flags, IntPtr template);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool SetHandleInformation(IntPtr handle, int mask, int flags);
		[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
		private static extern bool CreateProcessW(string application, StringBuilder commandLine, IntPtr processAttributes, IntPtr threadAttributes,
			bool inheritHandles, int flags, IntPtr environment, string directory, ref StartupInfo startupInfo, out ProcessInformation info);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr CreateJobObjectW(IntPtr attributes, IntPtr name);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool TerminateJobObject(IntPtr job, uint exitCode);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool TerminateProcess(IntPtr process, uint exitCode);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern int ResumeThread(IntPtr thread);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool GetExitCodeProcess(IntPtr process, out uint exitCode);
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool CloseHandle(IntPtr handle);
#else
		private readonly System.Diagnostics.Process process;

		private ReSekaiChildProcess(string exe, string arguments, bool input, bool output, bool error)
		{
			process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe, arguments)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardInput = input,
				RedirectStandardOutput = output,
				RedirectStandardError = error
			});
			if (input) StandardInput = process.StandardInput.BaseStream;
			if (output) StandardOutput = process.StandardOutput.BaseStream;
			if (error) StandardError = process.StandardError.BaseStream;
		}

		public bool WaitForExit(int milliseconds) => process.WaitForExit(milliseconds);

		public bool HasExited => process.HasExited;

		public int ExitCode => process.ExitCode;

		public void Kill()
		{
			try
			{
				if (!process.HasExited) process.Kill();
			}
			catch (InvalidOperationException) { }
		}

		public void Dispose() => process.Dispose();
#endif
	}
}
#endif
