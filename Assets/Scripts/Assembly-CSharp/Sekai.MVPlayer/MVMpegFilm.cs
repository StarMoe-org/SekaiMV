using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The film of a CRI movie file (.usm, codec Sofdec Prime, which is MPEG-1) without CRI: for macOS, where the apps have
	/// their own CRI library, one for sound only. Any frame can be asked for; what it is made from is decoded from the key
	/// frame before it on. The decoder is a C# version of the video part of PL_MPEG by Dominic Szablewski
	/// (https://github.com/phoboslab/pl_mpeg, MIT, see THIRD-PARTY.md), without its order of pictures. The game's films carry
	/// the mark TMPGEXS: the mean of an intra block has 11 bits in them and not 8, else they are plain MPEG-1.
	/// </summary>
	public sealed unsafe class MVMpegFilm : IDisposable
	{
		private const int PictureI = 1, PictureP = 2, PictureB = 3;

		/// <summary>One picture in the order of the file.</summary>
		private struct Picture
		{
			public int At;       // of its header, behind the start code
			public int Sequence; // the sequence header that holds for it
			public int Type;
			public int Shown;    // which frame of the film it is
		}

		private sealed class Frame
		{
			public byte[] Data;
			public GCHandle Pin;
			public byte* Y, U, V;
			public int Picture = -1;
		}

		private readonly byte[] stream;
		private readonly int length;
		private readonly GCHandle streamPin;
		private readonly byte* bytes;
		private readonly Picture[] pictures;
		private readonly int[] pictureOf;

		/// <summary>The size with whole macroblocks, that of the planes.</summary>
		public int Width { get; private set; }
		public int Height { get; private set; }
		public int DisplayWidth { get; }
		public int DisplayHeight { get; }
		public float Fps { get; }
		public int Frames => pictureOf.Length;

		/// <summary>The frame in <see cref="Y"/>, U and V; -1 before the first.</summary>
		public int FrameNo { get; private set; } = -1;

		private Frame shown;
		public IntPtr Y => (IntPtr)shown.Y;
		public IntPtr U => (IntPtr)shown.U;
		public IntPtr V => (IntPtr)shown.V;

		public MVMpegFilm(string path)
		{
			byte[] file = File.ReadAllBytes(path);
			var header = new Dictionary<string, uint>();
			stream = Demux(file, header, out length);
			DisplayWidth = (int)Value(header, "disp_width");
			DisplayHeight = (int)Value(header, "disp_height");
			Fps = Value(header, "framerate_n") / (float)Value(header, "framerate_d");
			if (DisplayWidth <= 0 || DisplayHeight <= 0 || !(Fps > 0f)) throw new InvalidDataException("no size or frame rate in the film's header");
			fine = Find("TMPGEXS", Math.Min(length, 4096));
			pictures = Index();
			pictureOf = new int[pictures.Length];
			for (int i = 0; i < pictureOf.Length; i++) pictureOf[i] = -1;
			for (int i = 0; i < pictures.Length; i++)
			{
				if (pictures[i].Shown < pictureOf.Length) pictureOf[pictures[i].Shown] = i;
			}
			if (pictures.Length == 0 || pictures[0].Type != PictureI || Array.IndexOf(pictureOf, -1) >= 0) throw new InvalidDataException("the film's pictures are not in order");
			streamPin = GCHandle.Alloc(stream, GCHandleType.Pinned);
			bytes = (byte*)streamPin.AddrOfPinnedObject();
			ReadSequence(pictures[0].Sequence);
			forward = NewFrame();
			backward = NewFrame();
			current = NewFrame();
		}

		private bool Find(string mark, int end)
		{
			for (int i = 0, same = 0; i < end; i++)
			{
				same = stream[i] == mark[same] ? same + 1 : stream[i] == mark[0] ? 1 : 0;
				if (same == mark.Length) return true;
			}
			return false;
		}

		private static uint Value(Dictionary<string, uint> header, string name) => header.TryGetValue(name, out uint value) ? value : 0u;

		public void Dispose()
		{
			foreach (Frame frame in new[] { forward, backward, current })
			{
				if (frame != null && frame.Pin.IsAllocated) frame.Pin.Free();
			}
			if (streamPin.IsAllocated) streamPin.Free();
			shown = null;
			FrameNo = -1;
		}

		// ------------------------------------------------------------------ the file

		private static uint U32(byte[] b, int at) => (uint)(b[at] << 24 | b[at + 1] << 16 | b[at + 2] << 8 | b[at + 3]);
		private static int U16(byte[] b, int at) => b[at] << 8 | b[at + 1];

		/// <summary>The video out of the container's chunks (all big endian), and the numbers of the video's header.</summary>
		private static byte[] Demux(byte[] file, Dictionary<string, uint> header, out int length)
		{
			const uint video = 0x40534656;   // @SFV
			if (file.Length < 32 || U32(file, 0) != 0x43524944) throw new InvalidDataException("not a CRI movie file");   // CRID
			var target = new byte[file.Length + 16];   // zeros behind the end: the reader looks a few bytes ahead
			length = 0;
			int at = 0;
			while (at + 32 <= file.Length)
			{
				long size = U32(file, at + 4);
				int from = at + 8 + file[at + 9];
				long count = size - file[at + 9] - U16(file, at + 10);
				if (U32(file, at) == video && file[at + 12] == 0 && count > 0 && from + count <= file.Length)
				{
					int kind = file[at + 15] & 3;
					if (kind == 0)
					{
						Buffer.BlockCopy(file, from, target, length, (int)count);
						length += (int)count;
					}
					else if (kind == 1) ReadTable(file, from, header);
				}
				if (at + 8 + size > file.Length) break;
				at += (int)(8 + size);
			}
			return target;
		}

		/// <summary>The whole numbers in the first row of an @UTF table.</summary>
		private static void ReadTable(byte[] b, int at, Dictionary<string, uint> values)
		{
			if (U32(b, at) != 0x40555446) return;
			int origin = at + 8, row = origin + U16(b, origin + 2), names = origin + (int)U32(b, origin + 4), columns = U16(b, origin + 16);
			int column = origin + 24;
			for (int i = 0; i < columns; i++)
			{
				int flags = b[column], type = flags & 15, name = names + (int)U32(b, column + 1), end = name;
				column += 5;
				int size = type <= 1 ? 1 : type <= 3 ? 2 : type == 4 || type == 5 || type == 8 || type == 10 ? 4 : 8;
				int place = -1;
				if ((flags & 0x20) != 0)
				{
					place = column;
					column += size;
				}
				if ((flags & 0x40) != 0)
				{
					place = row;
					row += size;
				}
				if (place < 0 || type > 5) continue;
				while (b[end] != 0) end++;
				values[System.Text.Encoding.ASCII.GetString(b, name, end - name)] = size == 1 ? b[place] : size == 2 ? (uint)U16(b, place) : U32(b, place);
			}
		}

		/// <summary>
		/// Every picture. The number in its header counts within its group, whose frames follow those of all groups before it.
		/// </summary>
		private Picture[] Index()
		{
			var list = new List<Picture>();
			int sequence = -1, group = 0;
			for (int i = 0; i + 6 < length; i++)
			{
				if (stream[i + 2] > 1)
				{
					i += 2;
					continue;
				}
				if (stream[i] != 0 || stream[i + 1] != 0 || stream[i + 2] != 1) continue;
				int code = stream[i + 3];
				if (code == 0xB3) sequence = i + 4;
				else if (code == 0xB8) group = list.Count;
				else if (code == 0 && sequence >= 0)
				{
					list.Add(new Picture { At = i + 4, Sequence = sequence, Type = stream[i + 5] >> 3 & 7, Shown = group + (stream[i + 4] << 2 | stream[i + 5] >> 6) });
				}
				i += 3;
			}
			return list.ToArray();
		}

		// ------------------------------------------------------------------ frames

		private Frame forward, backward, current;
		private int last = -1;   // the picture decoded last

		private Frame NewFrame()
		{
			int luma = Width * Height;
			var frame = new Frame { Data = new byte[luma + luma / 2 + 64] };
			frame.Pin = GCHandle.Alloc(frame.Data, GCHandleType.Pinned);
			frame.Y = (byte*)frame.Pin.AddrOfPinnedObject();
			frame.U = frame.Y + luma;
			frame.V = frame.U + luma / 4;
			return frame;
		}

		/// <summary>
		/// Decodes on to this frame of the film; false when <paramref name="budgetMs"/> is over before (go on with the next
		/// call; negative: no limit). The planes are those of the frame until the next call.
		/// </summary>
		public bool Go(int frame, int budgetMs)
		{
			frame = Math.Max(0, Math.Min(frame, Frames - 1));
			if (frame == FrameNo) return true;
			int target = pictureOf[frame];
			Frame ready = backward.Picture == target ? backward : forward.Picture == target ? forward : current.Picture == target ? current : null;
			if (ready == null)
			{
				int key = target;
				while (pictures[key].Type != PictureI || pictures[key].Shown > frame) key--;   // picture 0 is a key frame and frame 0
				if (target <= last || key > last + 1)
				{
					last = key - 1;
					forward.Picture = backward.Picture = current.Picture = -1;
				}
				long until = budgetMs < 0 ? long.MaxValue : Stopwatch.GetTimestamp() + budgetMs * Stopwatch.Frequency / 1000;
				while (last < target)
				{
					last++;
					// Nothing is made from a B picture.
					if (pictures[last].Type == PictureB && last != target) continue;
					Decode(last);
					if (last < target && Stopwatch.GetTimestamp() > until) return false;
				}
				ready = pictures[target].Type == PictureB ? current : backward;
			}
			shown = ready;
			FrameNo = frame;
			return true;
		}

		// ------------------------------------------------------------------ reading bits

		private long bit, bitEnd;

		private int Bit()
		{
			if (bit >= bitEnd) return 0;
			int value = bytes[bit >> 3] >> (int)(7 - (bit & 7)) & 1;
			bit++;
			return value;
		}

		private int Bits(int count)
		{
			if (bit + count > bitEnd)
			{
				bit = bitEnd;
				return 0;
			}
			byte* p = bytes + (bit >> 3);
			uint word = (uint)(p[0] << 24 | p[1] << 16 | p[2] << 8 | p[3]);
			int value = (int)(word << (int)(bit & 7) >> 32 - count);   // up to 25 bits
			bit += count;
			return value;
		}

		/// <summary>A code word: each entry has the next pair in the upper half (0: done, -1: no such word) and the value in the lower.</summary>
		private int Code(int[] table)
		{
			int state = 0;
			do
			{
				state = table[(state >> 16) + Bit()];
			}
			while (state >> 16 > 0);
			return (short)state;
		}

		/// <summary>The code behind the next start code; -1 at the end.</summary>
		private int NextStart()
		{
			for (long i = bit + 7 >> 3; i + 3 < length; i++)
			{
				if (bytes[i] != 0 || bytes[i + 1] != 0 || bytes[i + 2] != 1) continue;
				bit = i + 4 << 3;
				return bytes[i + 3];
			}
			bit = bitEnd;
			return -1;
		}

		private bool MoreInSlice()
		{
			if (bit + 23 > bitEnd) return false;
			long at = bit;
			int value = Bits(23);
			bit = at;
			return value != 0;
		}

		// ------------------------------------------------------------------ the decoder

		private struct Motion
		{
			public bool FullPixel, IsSet;
			public int Size, H, V;
		}

		private Motion motionForward, motionBackward;
		private readonly byte[] intraMatrix = new byte[64], otherMatrix = new byte[64];
		private readonly int[] block = new int[64];
		private readonly int[] predictor = new int[3];
		private int sequenceRead = -1, columns, rows, macroblocks, type, scale, address, mbRow, mbColumn;
		private bool sliceBegins, intra;
		private readonly bool fine;   // TMPGEXS

		private void ReadSequence(int at)
		{
			if (sequenceRead == at) return;
			bitEnd = (long)length << 3;
			bit = (long)at << 3;
			int width = Bits(12), height = Bits(12);
			int c = width + 15 >> 4, r = height + 15 >> 4;
			if (c == 0 || r == 0 || columns != 0 && (c != columns || r != rows)) throw new InvalidDataException("the film's size is not right");
			columns = c;
			rows = r;
			macroblocks = c * r;
			Width = c << 4;
			Height = r << 4;
			Bits(8);   // shape of a pixel, frame rate
			Bits(18);
			Bits(12);
			ReadMatrix(intraMatrix, IntraMatrix);
			ReadMatrix(otherMatrix, OtherMatrix);
			sequenceRead = at;
		}

		private void ReadMatrix(byte[] matrix, byte[] standard)
		{
			if (Bit() == 0) Array.Copy(standard, matrix, 64);
			else
			{
				for (int i = 0; i < 64; i++) matrix[ZigZag[i]] = (byte)Bits(8);
			}
		}

		private void Decode(int index)
		{
			Picture picture = pictures[index];
			ReadSequence(picture.Sequence);
			bitEnd = (long)length << 3;
			bit = ((long)picture.At << 3) + 10;
			type = Bits(3);
			Bits(16);
			if (type != PictureI && type != PictureP && type != PictureB) return;
			if (type != PictureI && !ReadMotion(ref motionForward)) return;
			if (type == PictureB && !ReadMotion(ref motionBackward)) return;
			Frame free = forward;
			if (type != PictureB) forward = backward;

			int code;
			do
			{
				code = NextStart();
			}
			while (code == 0xB5 || code == 0xB2);
			while (code >= 1 && code <= 0xAF)
			{
				DecodeSlice(code);
				if (address >= macroblocks - 1) break;
				code = NextStart();
			}
			current.Picture = index;
			if (type == PictureB) return;
			backward = current;
			current = free;
		}

		private bool ReadMotion(ref Motion motion)
		{
			motion.FullPixel = Bit() != 0;
			int size = Bits(3);
			motion.Size = size - 1;
			return size != 0;
		}

		private void ResetPredictors() => predictor[0] = predictor[1] = predictor[2] = fine ? 1024 : 128;

		private void DecodeSlice(int slice)
		{
			sliceBegins = true;
			address = (slice - 1) * columns - 1;
			motionForward.H = motionForward.V = motionBackward.H = motionBackward.V = 0;
			ResetPredictors();
			scale = Bits(5);
			while (Bit() != 0) Bits(8);
			do
			{
				if (!DecodeMacroblock()) return;
			}
			while (address < macroblocks - 1 && MoreInSlice());
		}

		private bool DecodeMacroblock()
		{
			int increment = 0, t = Code(Increment);
			while (t == 34) t = Code(Increment);
			while (t == 35)
			{
				increment += 33;
				t = Code(Increment);
			}
			increment += t;
			if (sliceBegins)
			{
				sliceBegins = false;
				address += increment;
			}
			else
			{
				if (address + increment >= macroblocks) return false;
				if (increment > 1)
				{
					ResetPredictors();
					if (type == PictureP) motionForward.H = motionForward.V = 0;
				}
				for (; increment > 1; increment--)
				{
					address++;
					mbRow = address / columns;
					mbColumn = address % columns;
					Predict();
				}
				address++;
			}
			if (address < 0 || address >= macroblocks) return false;
			mbRow = address / columns;
			mbColumn = address % columns;

			int kind = Code(type == PictureI ? TypeI : type == PictureP ? TypeP : TypeB);
			intra = (kind & 1) != 0;
			motionForward.IsSet = (kind & 8) != 0;
			motionBackward.IsSet = (kind & 4) != 0;
			if ((kind & 16) != 0) scale = Bits(5);
			if (intra) motionForward.H = motionForward.V = motionBackward.H = motionBackward.V = 0;
			else
			{
				ResetPredictors();
				if (motionForward.IsSet)
				{
					motionForward.H = MotionValue(motionForward.Size, motionForward.H);
					motionForward.V = MotionValue(motionForward.Size, motionForward.V);
				}
				else if (type == PictureP) motionForward.H = motionForward.V = 0;
				if (motionBackward.IsSet)
				{
					motionBackward.H = MotionValue(motionBackward.Size, motionBackward.H);
					motionBackward.V = MotionValue(motionBackward.Size, motionBackward.V);
				}
				Predict();
			}
			int pattern = (kind & 2) != 0 ? Code(Pattern) : intra ? 0x3F : 0;
			for (int i = 0, mask = 0x20; i < 6; i++, mask >>= 1)
			{
				if ((pattern & mask) != 0) DecodeBlock(i);
			}
			return true;
		}

		private int MotionValue(int size, int motion)
		{
			int range = 1 << size, code = Code(MotionCode), d = code;
			if (code != 0 && range != 1)
			{
				d = (Math.Abs(code) - 1 << size) + Bits(size) + 1;
				if (code < 0) d = -d;
			}
			motion += d;
			if (motion > (range << 4) - 1) motion -= range << 5;
			else if (motion < -(range << 4)) motion += range << 5;
			return motion;
		}

		private void Predict()
		{
			int h = motionForward.FullPixel ? motionForward.H * 2 : motionForward.H, v = motionForward.FullPixel ? motionForward.V * 2 : motionForward.V;
			if (type != PictureB)
			{
				Copy(forward, h, v, false);
				return;
			}
			int bh = motionBackward.FullPixel ? motionBackward.H * 2 : motionBackward.H, bv = motionBackward.FullPixel ? motionBackward.V * 2 : motionBackward.V;
			if (motionForward.IsSet)
			{
				Copy(forward, h, v, false);
				if (motionBackward.IsSet) Copy(backward, bh, bv, true);
			}
			else Copy(backward, bh, bv, false);
		}

		private void Copy(Frame from, int h, int v, bool mix)
		{
			CopyPlane(from.Y, current.Y, h, v, 16, mix);
			CopyPlane(from.U, current.U, h / 2, v / 2, 8, mix);
			CopyPlane(from.V, current.V, h / 2, v / 2, 8, mix);
		}

		private void CopyPlane(byte* source, byte* target, int h, int v, int size, bool mix)
		{
			int stride = columns * size;
			long from = (long)(mbRow * size + (v >> 1)) * stride + mbColumn * size + (h >> 1);
			int to = (mbRow * stride + mbColumn) * size;
			long most = stride * (rows * size - size + 1) - size;
			bool halfH = (h & 1) != 0, halfV = (v & 1) != 0;
			// The last row and column have no neighbour: only a broken file asks for them.
			if (from < 0 || from > most || (halfV && from + stride > most)) return;
			byte* s = source + from;
			byte* d = target + to;
			for (int y = 0; y < size; y++, s += stride, d += stride)
			{
				if (!mix && !halfH && !halfV)
				{
					((long*)d)[0] = ((long*)s)[0];
					if (size == 16) ((long*)d)[1] = ((long*)s)[1];
				}
				else if (!mix && !halfH) for (int x = 0; x < size; x++) d[x] = (byte)(s[x] + s[x + stride] + 1 >> 1);
				else if (!mix && !halfV) for (int x = 0; x < size; x++) d[x] = (byte)(s[x] + s[x + 1] + 1 >> 1);
				else if (!mix) for (int x = 0; x < size; x++) d[x] = (byte)(s[x] + s[x + 1] + s[x + stride] + s[x + stride + 1] + 2 >> 2);
				else if (!halfH && !halfV) for (int x = 0; x < size; x++) d[x] = (byte)(d[x] + s[x] + 1 >> 1);
				else if (!halfH) for (int x = 0; x < size; x++) d[x] = (byte)(d[x] + (s[x] + s[x + stride] + 1 >> 1) + 1 >> 1);
				else if (!halfV) for (int x = 0; x < size; x++) d[x] = (byte)(d[x] + (s[x] + s[x + 1] + 1 >> 1) + 1 >> 1);
				else for (int x = 0; x < size; x++) d[x] = (byte)(d[x] + (s[x] + s[x + 1] + s[x + stride] + s[x + stride + 1] + 2 >> 2) + 1 >> 1);
			}
		}

		private void DecodeBlock(int index)
		{
			int n = 0;
			byte[] matrix = otherMatrix;
			fixed (int* s = block)
			{
				if (intra)
				{
					int plane = index > 3 ? index - 3 : 0, size = Code(plane == 0 ? SizeLuma : SizeChroma), value = predictor[plane];
					if (size > 0)
					{
						int difference = Bits(size);
						value += (difference & 1 << size - 1) != 0 ? difference : -(1 << size) | difference + 1;
					}
					predictor[plane] = value;
					s[0] = fine ? value << 5 : value << 8;
					matrix = intraMatrix;
					n = 1;
				}
				while (true)
				{
					int coefficient = (ushort)Code(Coefficient), run, level;
					if (coefficient == 1 && n > 0 && Bit() == 0) break;
					if (coefficient == 0xFFFF)
					{
						run = Bits(6);
						level = Bits(8);
						if (level == 0) level = Bits(8);
						else if (level == 128) level = Bits(8) - 256;
						else if (level > 128) level -= 256;
					}
					else
					{
						run = coefficient >> 8;
						level = coefficient & 0xFF;
						if (Bit() != 0) level = -level;
					}
					n += run;
					if (n >= 64 || bit >= bitEnd)
					{
						Array.Clear(block, 0, 64);
						return;
					}
					int place = ZigZag[n++];
					level *= 2;
					if (!intra) level += level < 0 ? -1 : 1;
					level = level * scale * matrix[place] >> 4;
					if ((level & 1) == 0) level -= level > 0 ? 1 : -1;
					s[place] = Math.Max(-2048, Math.Min(2047, level)) * Premultiplier[place];
				}

				int stride = index < 4 ? Width : Width >> 1;
				byte* d = index < 4 ? current.Y + mbRow * 16 * stride + mbColumn * 16 + (index & 1) * 8 + (index >> 1) * 8 * stride
					: (index == 4 ? current.U : current.V) + mbRow * 8 * stride + mbColumn * 8;
				if (n == 1)
				{
					int value = s[0] + 128 >> 8;
					s[0] = 0;
					for (int y = 0; y < 8; y++, d += stride)
					{
						for (int x = 0; x < 8; x++) d[x] = Clamp(intra ? value : d[x] + value);
					}
					return;
				}
				Transform(s);
				int* from = s;
				for (int y = 0; y < 8; y++, d += stride, from += 8)
				{
					if (intra) for (int x = 0; x < 8; x++) d[x] = Clamp(from[x]);
					else for (int x = 0; x < 8; x++) d[x] = Clamp(d[x] + from[x]);
				}
				for (int i = 0; i < 64; i++) s[i] = 0;
			}
		}

		private static byte Clamp(int value) => (uint)value <= 255u ? (byte)value : value < 0 ? (byte)0 : (byte)255;

		private static void Transform(int* b)
		{
			for (int i = 0; i < 8; i++) Transform(b + i, 8, 0, 0);
			for (int i = 0; i < 64; i += 8) Transform(b + i, 1, 128, 8);
		}

		private static void Transform(int* b, int step, int round, int shift)
		{
			int b1 = b[4 * step], b3 = b[2 * step] + b[6 * step], b4 = b[5 * step] - b[3 * step];
			int t1 = b[step] + b[7 * step], t2 = b[3 * step] + b[5 * step];
			int b6 = b[step] - b[7 * step], b7 = t1 + t2, m0 = b[0];
			int x4 = (b6 * 473 - b4 * 196 + 128 >> 8) - b7;
			int x0 = x4 - ((t1 - t2) * 362 + 128 >> 8);
			int x1 = m0 - b1;
			int x2 = ((b[2 * step] - b[6 * step]) * 362 + 128 >> 8) - b3;
			int x3 = m0 + b1;
			int y3 = x1 + x2, y4 = x3 + b3, y5 = x1 - x2, y6 = x3 - b3;
			int y7 = -x0 - (b4 * 473 + b6 * 196 + 128 >> 8);
			b[0] = b7 + y4 + round >> shift;
			b[step] = x4 + y3 + round >> shift;
			b[2 * step] = y5 - x0 + round >> shift;
			b[3 * step] = y6 - y7 + round >> shift;
			b[4 * step] = y6 + y7 + round >> shift;
			b[5 * step] = x0 + y5 + round >> shift;
			b[6 * step] = y3 - x4 + round >> shift;
			b[7 * step] = y4 - b7 + round >> shift;
		}

		// ------------------------------------------------------------------ tables

		private static readonly int[] Increment =
		{
			0x20000, 0x1, 0x40000, 0x60000, 0x80000, 0xA0000, 0x3, 0x2, 0xC0000, 0xE0000, 0x5, 0x4,
			0x100000, 0x120000, 0x7, 0x6, 0x140000, 0x160000, 0x180000, 0x1A0000, 0x1C0000, 0x1E0000, 0x200000, 0x220000,
			0x240000, 0x260000, 0x9, 0x8, unchecked((int)0xFFFF0000), 0x280000, unchecked((int)0xFFFF0000), 0x2A0000, 0x2C0000, 0x2E0000, 0xF, 0xE,
			0xD, 0xC, 0xB, 0xA, 0x300000, 0x320000, 0x340000, 0x360000, 0x380000, 0x3A0000, 0x3C0000, 0x3E0000,
			0x400000, unchecked((int)0xFFFF0000), unchecked((int)0xFFFF0000), 0x420000, 0x440000, 0x460000, 0x480000, 0x4A0000, 0x4C0000, 0x4E0000, 0x15, 0x14,
			0x13, 0x12, 0x11, 0x10, 0x23, unchecked((int)0xFFFF0000), unchecked((int)0xFFFF0000), 0x22, 0x21, 0x20, 0x1F, 0x1E,
			0x1D, 0x1C, 0x1B, 0x1A, 0x19, 0x18, 0x17, 0x16
		};

		private static readonly int[] TypeI =
		{
			0x20000, 0x1, unchecked((int)0xFFFF0000), 0x11
		};

		private static readonly int[] TypeP =
		{
			0x20000, 0xA, 0x40000, 0x2, 0x60000, 0x8, 0x80000, 0xA0000, 0xC0000, 0x12, 0x1A, 0x1,
			unchecked((int)0xFFFF0000), 0x11
		};

		private static readonly int[] TypeB =
		{
			0x20000, 0x40000, 0x60000, 0x80000, 0xC, 0xE, 0xA0000, 0xC0000, 0x4, 0x6, 0xE0000, 0x100000,
			0x8, 0xA, 0x120000, 0x140000, 0x1E, 0x1, unchecked((int)0xFFFF0000), 0x11, 0x16, 0x1A
		};

		private static readonly int[] Pattern =
		{
			0x20000, 0x40000, 0x60000, 0x80000, 0xA0000, 0xC0000, 0xE0000, 0x100000, 0x120000, 0x140000, 0x160000, 0x180000,
			0x1A0000, 0x3C, 0x1C0000, 0x1E0000, 0x200000, 0x220000, 0x240000, 0x260000, 0x280000, 0x2A0000, 0x2C0000, 0x2E0000,
			0x20, 0x10, 0x8, 0x4, 0x300000, 0x320000, 0x340000, 0x360000, 0x380000, 0x3A0000, 0x3C0000, 0x3E0000,
			0x3E, 0x2, 0x3D, 0x1, 0x38, 0x34, 0x2C, 0x1C, 0x28, 0x14, 0x30, 0xC,
			0x400000, 0x420000, 0x440000, 0x460000, 0x480000, 0x4A0000, 0x4C0000, 0x4E0000, 0x500000, 0x520000, 0x540000, 0x560000,
			0x3F, 0x3, 0x24, 0x18, 0x580000, 0x5A0000, 0x5C0000, 0x5E0000, 0x600000, 0x620000, 0x640000, 0x660000,
			0x680000, 0x6A0000, 0x6C0000, 0x6E0000, 0x700000, 0x720000, 0x740000, 0x760000, 0x22, 0x12, 0xA, 0x6,
			0x21, 0x11, 0x9, 0x5, unchecked((int)0xFFFF0000), 0x780000, 0x7A0000, 0x7C0000, 0x3A, 0x36, 0x2E, 0x1E,
			0x39, 0x35, 0x2D, 0x1D, 0x26, 0x1A, 0x25, 0x19, 0x2B, 0x17, 0x33, 0xF,
			0x2A, 0x16, 0x32, 0xE, 0x29, 0x15, 0x31, 0xD, 0x23, 0x13, 0xB, 0x7,
			0x27, 0x1B, 0x3B, 0x37, 0x2F, 0x1F
		};

		private static readonly int[] MotionCode =
		{
			0x20000, 0x0, 0x40000, 0x60000, 0x80000, 0xA0000, 0x1, 0xFFFF, 0xC0000, 0xE0000, 0x2, 0xFFFE,
			0x100000, 0x120000, 0x3, 0xFFFD, 0x140000, 0x160000, 0x180000, 0x1A0000, unchecked((int)0xFFFF0000), 0x1C0000, 0x1E0000, 0x200000,
			0x220000, 0x240000, 0x4, 0xFFFC, unchecked((int)0xFFFF0000), 0x260000, 0x280000, 0x2A0000, 0x7, 0xFFF9, 0x6, 0xFFFA,
			0x5, 0xFFFB, 0x2C0000, 0x2E0000, 0x300000, 0x320000, 0x340000, 0x360000, 0x380000, 0x3A0000, 0x3C0000, 0x3E0000,
			0x400000, 0x420000, 0xA, 0xFFF6, 0x9, 0xFFF7, 0x8, 0xFFF8, 0x10, 0xFFF0, 0xF, 0xFFF1,
			0xE, 0xFFF2, 0xD, 0xFFF3, 0xC, 0xFFF4, 0xB, 0xFFF5
		};

		private static readonly int[] SizeLuma =
		{
			0x20000, 0x40000, 0x1, 0x2, 0x60000, 0x80000, 0x0, 0x3, 0x4, 0xA0000, 0x5, 0xC0000,
			0x6, 0xE0000, 0x7, 0x100000, 0x8, 0x120000, 0x9, 0x140000, 0xA, 0xB
		};

		private static readonly int[] SizeChroma =
		{
			0x20000, 0x40000, 0x0, 0x1, 0x2, 0x60000, 0x3, 0x80000, 0x4, 0xA0000, 0x5, 0xC0000,
			0x6, 0xE0000, 0x7, 0x100000, 0x8, 0x120000, 0x9, 0x140000, 0xA, 0xB
		};

		private static readonly int[] Coefficient =
		{
			0x20000, 0x1, 0x40000, 0x60000, 0x80000, 0xA0000, 0xC0000, 0x101, 0xE0000, 0x100000, 0x120000, 0x140000,
			0x2, 0x201, 0x160000, 0x180000, 0x1A0000, 0x1C0000, 0x1E0000, 0x3, 0x401, 0x301, 0x200000, 0xFFFF,
			0x220000, 0x240000, 0x701, 0x601, 0x102, 0x501, 0x260000, 0x280000, 0x2A0000, 0x2C0000, 0x202, 0x901,
			0x4, 0x801, 0x2E0000, 0x300000, 0x320000, 0x340000, 0x360000, 0x380000, 0x3A0000, 0x3C0000, 0xD01, 0x6,
			0xC01, 0xB01, 0x302, 0x103, 0x5, 0xA01, 0x3E0000, 0x400000, 0x420000, 0x440000, 0x460000, 0x480000,
			0x4A0000, 0x4C0000, 0x4E0000, 0x500000, 0x520000, 0x540000, 0x560000, 0x580000, 0x5A0000, 0x5C0000, 0x1001, 0x502,
			0x7, 0x203, 0x104, 0xF01, 0xE01, 0x402, 0x5E0000, 0x600000, 0x620000, 0x640000, 0x660000, 0x680000,
			0x6A0000, 0x6C0000, 0x6E0000, 0x700000, 0x720000, 0x740000, 0x760000, 0x780000, 0x7A0000, 0x7C0000, unchecked((int)0xFFFF0000), 0x7E0000,
			0x800000, 0x820000, 0x840000, 0x860000, 0x880000, 0x8A0000, 0x8C0000, 0x8E0000, 0x900000, 0x920000, 0x940000, 0x960000,
			0x980000, 0x9A0000, 0xB, 0x802, 0x403, 0xA, 0x204, 0x702, 0x1501, 0x1401, 0x9, 0x1301,
			0x1201, 0x105, 0x303, 0x8, 0x602, 0x1101, 0x9C0000, 0x9E0000, 0xA00000, 0xA20000, 0xA40000, 0xA60000,
			0xA80000, 0xAA0000, 0xAC0000, 0xAE0000, 0xB00000, 0xB20000, 0xB40000, 0xB60000, 0xA02, 0x902, 0x503, 0x304,
			0x205, 0x107, 0x106, 0xF, 0xE, 0xD, 0xC, 0x1A01, 0x1901, 0x1801, 0x1701, 0x1601,
			0xB80000, 0xBA0000, 0xBC0000, 0xBE0000, 0xC00000, 0xC20000, 0xC40000, 0xC60000, 0xC80000, 0xCA0000, 0xCC0000, 0xCE0000,
			0x1F, 0x1E, 0x1D, 0x1C, 0x1B, 0x1A, 0x19, 0x18, 0x17, 0x16, 0x15, 0x14,
			0x13, 0x12, 0x11, 0x10, 0xD00000, 0xD20000, 0xD40000, 0xD60000, 0xD80000, 0xDA0000, 0xDC0000, 0xDE0000,
			0x28, 0x27, 0x26, 0x25, 0x24, 0x23, 0x22, 0x21, 0x20, 0x10E, 0x10D, 0x10C,
			0x10B, 0x10A, 0x109, 0x108, 0x112, 0x111, 0x110, 0x10F, 0x603, 0x1002, 0xF02, 0xE02,
			0xD02, 0xC02, 0xB02, 0x1F01, 0x1E01, 0x1D01, 0x1C01, 0x1B01
		};

		private static readonly byte[] ZigZag =
		{
			0, 1, 8, 16, 9, 2, 3, 10, 17, 24, 32, 25, 18, 11, 4, 5,
			12, 19, 26, 33, 40, 48, 41, 34, 27, 20, 13, 6, 7, 14, 21, 28,
			35, 42, 49, 56, 57, 50, 43, 36, 29, 22, 15, 23, 30, 37, 44, 51,
			58, 59, 52, 45, 38, 31, 39, 46, 53, 60, 61, 54, 47, 55, 62, 63
		};

		private static readonly byte[] IntraMatrix =
		{
			8, 16, 19, 22, 26, 27, 29, 34, 16, 16, 22, 24, 27, 29, 34, 37,
			19, 22, 26, 27, 29, 34, 34, 38, 22, 22, 26, 27, 29, 34, 37, 40,
			22, 26, 27, 29, 32, 35, 40, 48, 26, 27, 29, 32, 35, 40, 48, 58,
			26, 27, 29, 34, 38, 46, 56, 69, 27, 29, 35, 38, 46, 56, 69, 83
		};

		private static readonly byte[] OtherMatrix =
		{
			16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
			16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
			16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
			16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16
		};

		private static readonly byte[] Premultiplier =
		{
			32, 44, 42, 38, 32, 25, 17, 9, 44, 62, 58, 52, 44, 35, 24, 12,
			42, 58, 55, 49, 42, 33, 23, 12, 38, 52, 49, 44, 38, 30, 20, 10,
			32, 44, 42, 38, 32, 25, 17, 9, 25, 35, 33, 30, 25, 20, 14, 7,
			17, 24, 23, 20, 17, 14, 9, 5, 9, 12, 12, 10, 9, 7, 5, 2
		};
	}
}
