using System;
using System.IO;

namespace ReSekai
{
	/// <summary>
	/// Errors as the user reads them: one Chinese sentence with a way forward, for what a .NET exception, an HTTP status
	/// or a curl message says (网络连接中断 / 服务器拒绝了这个文件 / 磁盘空间不足 …). The raw English stays in the log only:
	/// callers log the exception as before and show this. Messages that are already Chinese are kept as they are, with an
	/// English tail (a status line, a curl text) replaced by its description.
	/// </summary>
	public static class ReSekaiErrors
	{
		/// <summary>The sentence for an exception (its inner ones are looked at too).</summary>
		public static string Describe(Exception ex)
		{
			if (ex == null) return "出现未知错误";
			if (ex is OperationCanceledException) return "已取消";
			// The innermost exception usually says what happened; the outer ones say where.
			Exception inner = ex;
			while (inner.InnerException != null && !(inner is ReSekaiSync.HttpStatusException)) inner = inner.InnerException;
			long code = inner is ReSekaiSync.HttpStatusException http ? http.Code : ex is ReSekaiSync.HttpStatusException outer ? outer.Code : 0;
			string text = ex.Message ?? string.Empty;
			if (inner != ex && !string.IsNullOrEmpty(inner.Message)) text += " " + inner.Message;

			string known = Known(inner, text, code);
			if (known != null) return Join(ex.Message, known);
			if (ChinesePart(ex.Message, out _) != null) return ex.Message.Trim();
			return $"出现错误（{inner.GetType().Name}），详情已写入日志";
		}

		/// <summary>
		/// The sentence for a failure of this computer's own files and programs (a recording, a screenshot, an export, a
		/// file that is read): the disk, the permission, a missing file. Not the network's sentences: the words they go by
		/// ("timeout", "corrupt", "Unexpected end") also stand in an encoder's last lines and a parser's errors, and
		/// "ffmpeg 退出码 1：服务器没有响应" would send the user to their network. A message of ours that is Chinese
		/// throughout is the sentence already and is returned as it is.
		/// </summary>
		public static string DescribeLocal(Exception ex)
		{
			if (ex == null) return "出现未知错误";
			if (ex is OperationCanceledException) return "已取消";
			Exception inner = ex;
			while (inner.InnerException != null) inner = inner.InnerException;
			string message = (ex.Message ?? string.Empty).Trim();
			string head = ChinesePart(message, out _);
			if (head != null && head.Length >= message.TrimEnd('：', ':', '，', ',', '。').Length) return message;
			string text = message;
			if (inner != ex && !string.IsNullOrEmpty(inner.Message)) text += " " + inner.Message;
			string known = KnownLocal(inner, text);
			if (known != null) return Join(message, known);
			if (head != null) return message;
			return $"出现错误（{inner.GetType().Name}），详情已写入日志";
		}

		/// <summary>The sentence for an HTTP status (0: no answer), with the library's error text when there is one.</summary>
		public static string Describe(long httpCode, string error = null)
		{
			string known = Known(null, error ?? string.Empty, httpCode);
			if (known != null) return known;
			if (httpCode > 0) return $"服务器返回了错误（{httpCode}），请稍后重试";
			return string.IsNullOrEmpty(error) ? "网络请求失败，请稍后重试" : Describe(error);
		}

		/// <summary>The sentence for an error text (a curl message, a download result name such as DownloadError).</summary>
		public static string Describe(string error)
		{
			if (string.IsNullOrEmpty(error)) return "出现未知错误";
			string known = Known(null, error, 0);
			if (known != null) return Join(error, known);
			if (ChinesePart(error, out _) != null) return error.Trim();
			return "出现错误，详情已写入日志";
		}

		/// <summary>The disk, the permission, a missing file: what a failure on this computer can be; null when none of them.</summary>
		private static string KnownLocal(Exception ex, string text)
		{
			string t = text ?? string.Empty;
			// The disk first: a full disk can surface as any kind of failure.
			if (Has(t, "No space left", "Disk full", "not enough space", "There is not enough space", "StorageError") || (ex is IOException io && (io.HResult & 0xFFFF) == 0x70))
				return "磁盘空间不足，请清理空间后重试";
			if (ex is UnauthorizedAccessException || Has(t, "Access to the path", "Permission denied", "UnauthorizedAccess", "Operation not permitted"))
				return "没有权限读写该位置，请更换文件夹";
			if (ex is DirectoryNotFoundException || ex is FileNotFoundException || Has(t, "Could not find a part of the path", "Could not find file"))
				return "找不到所需的文件或文件夹";
			return null;
		}

		/// <summary>What the error is, from its type, status and text; null when it is none of the known ones.</summary>
		private static string Known(Exception ex, string text, long code)
		{
			string t = text ?? string.Empty;
			string local = KnownLocal(ex, t);
			if (local != null) return local;

			if (code == 0) code = StatusIn(t);
			if (code == 403) return "服务器拒绝了该请求（403）" + (t.Contains("官方服务器") ? string.Empty : "，请更换网络或稍后重试");
			if (code == 404) return "服务器上不存在该文件（404）";
			if (code == 401) return "服务器要求重新验证（401），请重新同步";
			if (code == 429) return "请求太频繁（429），请稍后重试";
			if (code == 408 || code == 504) return $"服务器没有及时响应（{code}），请稍后重试";
			if (code >= 500 && code < 600) return $"服务器暂时出错（{code}），请稍后重试";

			if (Has(t, "SSL", "TLS", "certificate", "Certificate", "handshake"))
				return "安全连接失败，请检查代理设置或系统时间";
			if (Has(t, "resolve host", "resolve destination host", "Name or service not known", "nodename nor servname", "No such host", "DNS"))
				return "无法解析服务器地址，请检查网络连接";
			if (Has(t, "timed out", "Timeout", "timeout", "Request timeout"))
				return "服务器没有响应，请稍后重试";
			if (Has(t, "Cannot connect", "Failed to connect", "Unable to connect", "Connection refused", "Network is unreachable", "ConnectionError", "No Internet"))
				return "无法连接到服务器，请检查网络连接";
			if (Has(t, "Curl error 18", "transfer closed", "Received no data", "Connection reset", "connection reset", "Recv failure", "DownloadError", "Unexpected end"))
				return "网络连接中断，请重试";
			if (Has(t, "DataProcessingError", "CRC", "corrupt"))
				return "下载的文件不完整，请重试";
			if (code > 0) return $"服务器返回了错误（{code}），请稍后重试";
			return null;
		}

		private static bool Has(string text, params string[] parts)
		{
			foreach (string p in parts)
			{
				if (text.IndexOf(p, StringComparison.Ordinal) >= 0) return true;
			}
			return false;
		}

		/// <summary>
		/// An HTTP status written in the text: three digits standing alone, 400-599, and said to be one — in brackets
		/// ("(403)", "（502）"), after a word for it ("HTTP 403", "HTTP/1.1 404", "status 429", "code: 500", "error 503"), or
		/// at the very start before a Latin word ("404 Not Found"). Any other number is not a status: the app's own
		/// sentences count files and megabytes ("尚有 412 个文件未下载完成" was told as "the server answered 412", 403 and
		/// 404 files left as "refused" and "not there").
		/// </summary>
		private static long StatusIn(string text)
		{
			for (int i = 0; i + 3 <= text.Length; i++)
			{
				if ((i > 0 && char.IsDigit(text[i - 1])) || (i + 3 < text.Length && char.IsDigit(text[i + 3]))) continue;
				if (!char.IsDigit(text[i]) || !char.IsDigit(text[i + 1]) || !char.IsDigit(text[i + 2])) continue;
				int value = (text[i] - '0') * 100 + (text[i + 1] - '0') * 10 + (text[i + 2] - '0');
				if (value < 400 || value >= 600) continue;
				char next = i + 3 < text.Length ? text[i + 3] : '\0';
				if (i > 0 && (text[i - 1] == '(' || text[i - 1] == '（') && (next == ')' || next == '）')) return value;
				int after = i + 3;
				while (after < text.Length && text[after] == ' ') after++;
				bool latinNext = after >= text.Length || text[after] < 0x80;
				if (i == 0 && latinNext && after > i + 3 && after < text.Length && char.IsLetter(text[after])) return value;
				// The word before the number, without the colon or spaces between them.
				int end = i;
				while (end > 0 && (text[end - 1] == ' ' || text[end - 1] == ':' || text[end - 1] == '：')) end--;
				if (end == i || end == 0) continue;
				int start = end;
				while (start > 0 && text[start - 1] != ' ' && text[start - 1] != '(' && text[start - 1] != '（') start--;
				string word = text.Substring(start, end - start);
				if (word.StartsWith("HTTP", StringComparison.OrdinalIgnoreCase) || word.Equals("status", StringComparison.OrdinalIgnoreCase)
					|| word.Equals("code", StringComparison.OrdinalIgnoreCase) || word.Equals("error", StringComparison.OrdinalIgnoreCase))
				{
					return value;
				}
			}
			return 0;
		}

		/// <summary>
		/// The known description in the words of the message: its Chinese beginning (where it happened), the description,
		/// and the Chinese after the English part (a hint such as the official server's), each once.
		/// </summary>
		private static string Join(string message, string known)
		{
			string head = ChinesePart(message, out string tail);
			// The English part stood in brackets ("尚有 3 个文件未下载完成（Curl error 18…），再次点击…"): the sentence for it
			// takes its place there, without the colon and full stop that made it "（：…。）".
			bool bracketed = head != null && (head.EndsWith("（") || head.EndsWith("("));
			string result = head != null && !known.StartsWith(head) ? head + (bracketed ? string.Empty : "：") + known : known;
			if (!string.IsNullOrEmpty(tail) && !result.Contains(tail)) result += (bracketed ? string.Empty : "。") + tail;
			return result;
		}

		/// <summary>
		/// The Chinese the message begins with (up to where an English status or library text starts), or null when it
		/// has no Chinese; <paramref name="tail"/> is the Chinese after that English part, if any.
		/// "下载签名失败 0 Cannot resolve destination host" → "下载签名失败".
		/// </summary>
		private static string ChinesePart(string message, out string tail)
		{
			tail = null;
			if (string.IsNullOrEmpty(message)) return null;
			int firstWide = -1;
			for (int i = 0; i < message.Length; i++)
			{
				if (message[i] >= 0x2E80)
				{
					firstWide = i;
					break;
				}
			}
			if (firstWide < 0) return null;
			// An English sentence with a Chinese or Japanese file name in it ("Access to the path "/…/秘密の練習.msk" is
			// denied.") does not begin in Chinese: three or more English words stand before the first wide character. One
			// or two do ("ffmpeg 退出码 1", "output_dir 无法使用").
			int words = 0;
			for (int i = 0; i < firstWide; i++)
			{
				if (char.IsLetter(message[i]) && (i == 0 || !char.IsLetter(message[i - 1])) && LettersRun(message, i) >= 3) words++;
			}
			if (words >= 3) return null;
			// From the start to the last Chinese character before a run of plain ASCII words.
			int end = message.Length;
			int lastWide = firstWide;
			for (int i = firstWide; i < message.Length; i++)
			{
				if (message[i] >= 0x2E80) lastWide = i;
				else if (char.IsLetter(message[i]) && message[i] < 0x80 && i > lastWide + 1 && LettersRun(message, i) >= 4)
				{
					end = i;
					break;
				}
			}
			if (end < message.Length)
			{
				for (int i = end; i < message.Length; i++)
				{
					if (message[i] < 0x2E80 || message[i] == '。' || message[i] == '，') continue;
					tail = message.Substring(i).Trim();
					break;
				}
			}
			string part = message.Substring(0, Math.Min(end, lastWide + 1)).Trim().TrimEnd('：', ':', '，', ',');
			return part.Length > 0 ? part : null;
		}

		private static int LettersRun(string s, int i)
		{
			int n = 0;
			while (i + n < s.Length && s[i + n] < 0x80 && (char.IsLetter(s[i + n]) || s[i + n] == ' ')) n++;
			return n;
		}
	}
}
