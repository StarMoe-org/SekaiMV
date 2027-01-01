using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Sekai.MVPlayer.Mmd
{
	/// <summary>
	/// The textures of one model folder. PMX paths are relative to the .pmx, written with either slash, and their case
	/// often differs from the files (they were made on Windows). PNG and JPG load through Unity; BMP and TGA (common in
	/// older models) are decoded here; anything else comes back null. The same model in several places shares one set
	/// (<see cref="Acquire"/>, <see cref="Release"/>), and what is drawn is kept block-compressed: models with eight or
	/// nine 4096 textures are common, about 700 MB each uncompressed.
	/// </summary>
	public sealed class MmdTextures
	{
		public sealed class Entry
		{
			public Texture2D texture;
			/// <summary>Some texels are see-through (an alpha channel that is solid all over does not count).</summary>
			public bool hasAlpha;
		}

		private readonly string folder;
		private readonly int maxSize;
		private readonly Dictionary<string, Entry> loaded = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
		private Dictionary<string, string> filesByLowerPath;

		public readonly List<string> Problems = new List<string>();

		private static readonly List<MmdTextures> shared = new List<MmdTextures>();
		private int users;

		/// <summary>The textures of a folder, shared with the other models on stage from there; give back with <see cref="Release"/>.</summary>
		/// <param name="maxSize">Larger textures are halved until they fit (phones).</param>
		public static MmdTextures Acquire(string folder, int maxSize)
		{
			MmdTextures set = shared.Find(t => t.maxSize == maxSize && t.folder == folder);
			if (set == null) shared.Add(set = new MmdTextures(folder, maxSize));
			set.users++;
			return set;
		}

		public void Release()
		{
			if (--users > 0) return;
			shared.Remove(this);
			Destroy();
		}

		private MmdTextures(string folder, int maxSize)
		{
			this.folder = folder;
			this.maxSize = maxSize;
		}

		public IEnumerable<Texture2D> All
		{
			get
			{
				foreach (Entry e in loaded.Values)
				{
					if (e?.texture != null) yield return e.texture;
				}
			}
		}

		/// <param name="readable">Keep the pixels on the CPU (toon ramps are sampled once).</param>
		public Entry Get(string relativePath, bool readable = false)
		{
			if (string.IsNullOrEmpty(relativePath)) return null;
			string key = relativePath.Replace('\\', '/').Trim();
			if (loaded.TryGetValue(key, out Entry cached)) return cached;
			Entry entry = null;
			string path = Resolve(key);
			if (path == null)
			{
				Problems.Add("缺少贴图 " + key);
			}
			else
			{
				try
				{
					entry = Load(path, readable);
					if (entry == null) Problems.Add("贴图格式不支持 " + key);
					else entry.texture.name = Path.GetFileName(path);
				}
				catch (Exception ex)
				{
					Problems.Add($"贴图读不了 {key}：{ex.Message}");
				}
			}
			loaded[key] = entry;
			return entry;
		}

		private string Resolve(string key)
		{
			string direct = Path.Combine(folder, key);
			if (File.Exists(direct)) return direct;
			if (filesByLowerPath == null)
			{
				filesByLowerPath = new Dictionary<string, string>();
				foreach (string file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
				{
					string relative = file.Substring(folder.Length).TrimStart('/', '\\').Replace('\\', '/').ToLowerInvariant();
					filesByLowerPath[relative] = file;
				}
			}
			if (filesByLowerPath.TryGetValue(key.ToLowerInvariant(), out string found)) return found;
			// Some models point into a folder that was renamed: fall back to the file name alone.
			string name = Path.GetFileName(key).ToLowerInvariant();
			foreach (KeyValuePair<string, string> pair in filesByLowerPath)
			{
				if (Path.GetFileName(pair.Key) == name) return pair.Value;
			}
			return null;
		}

		private Entry Load(string path, bool readable)
		{
			byte[] data = File.ReadAllBytes(path);
			Texture2D texture;
			bool hasAlpha;
			if (IsPng(data) || IsJpeg(data))
			{
				hasAlpha = IsPng(data) && PngHasAlpha(data);
				texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
				if (!texture.LoadImage(data, false))
				{
					UnityEngine.Object.Destroy(texture);
					return null;
				}
			}
			else if (data.Length > 2 && data[0] == 'B' && data[1] == 'M')
			{
				texture = DecodeBmp(data, out hasAlpha);
			}
			else if (path.EndsWith(".tga", StringComparison.OrdinalIgnoreCase))
			{
				texture = DecodeTga(data, out hasAlpha);
			}
			else
			{
				return null;
			}
			if (texture == null) return null;
			texture = Fit(texture);
			hasAlpha = hasAlpha && SeeThrough(texture);
			texture.wrapMode = TextureWrapMode.Repeat;
			texture.filterMode = FilterMode.Trilinear;
			texture.anisoLevel = 4;
			// Mipmaps first: compressing takes the levels there are.
			texture.Apply(true, false);
			if (!readable)
			{
				if (texture.width % 4 == 0 && texture.height % 4 == 0) texture.Compress(true);
				texture.Apply(false, true);
			}
			return new Entry { texture = texture, hasAlpha = hasAlpha };
		}

		/// <summary>Many textures carry an alpha channel that is 255 everywhere: those need no blending.</summary>
		private static bool SeeThrough(Texture2D texture)
		{
			int offset = texture.format == TextureFormat.ARGB32 ? 0 : 3;
			if (offset == 3 && texture.format != TextureFormat.RGBA32 && texture.format != TextureFormat.BGRA32) return true;
			Unity.Collections.NativeArray<byte> bytes = texture.GetPixelData<byte>(0);
			for (int i = offset; i < bytes.Length; i += 4)
			{
				if (bytes[i] < 250) return true;
			}
			return false;
		}

		private Texture2D Fit(Texture2D texture)
		{
			if (texture.width <= maxSize && texture.height <= maxSize) return texture;
			int w = texture.width, h = texture.height;
			while (w > maxSize || h > maxSize)
			{
				w = Mathf.Max(1, w / 2);
				h = Mathf.Max(1, h / 2);
			}
			RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
			Graphics.Blit(texture, rt);
			RenderTexture previous = RenderTexture.active;
			RenderTexture.active = rt;
			var small = new Texture2D(w, h, TextureFormat.RGBA32, true);
			small.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
			RenderTexture.active = previous;
			RenderTexture.ReleaseTemporary(rt);
			UnityEngine.Object.Destroy(texture);
			return small;
		}

		private static bool IsPng(byte[] d) => d.Length > 8 && d[0] == 0x89 && d[1] == 'P' && d[2] == 'N' && d[3] == 'G';

		private static bool IsJpeg(byte[] d) => d.Length > 3 && d[0] == 0xFF && d[1] == 0xD8;

		/// <summary>Colour type 4 or 6, or a tRNS chunk before the image data.</summary>
		private static bool PngHasAlpha(byte[] d)
		{
			if (d.Length < 26) return false;
			byte colorType = d[25];
			if (colorType == 4 || colorType == 6) return true;
			int p = 8;
			while (p + 8 <= d.Length)
			{
				int length = (d[p] << 24) | (d[p + 1] << 16) | (d[p + 2] << 8) | d[p + 3];
				string type = System.Text.Encoding.ASCII.GetString(d, p + 4, 4);
				if (type == "tRNS") return true;
				if (type == "IDAT" || length < 0) return false;
				p += 12 + length;
			}
			return false;
		}

		/// <summary>Uncompressed 8, 24 and 32-bit BMP (bottom-up or top-down).</summary>
		private static Texture2D DecodeBmp(byte[] d, out bool hasAlpha)
		{
			hasAlpha = false;
			int offset = BitConverter.ToInt32(d, 10);
			int headerSize = BitConverter.ToInt32(d, 14);
			int width = BitConverter.ToInt32(d, 18);
			int height = BitConverter.ToInt32(d, 22);
			int bits = BitConverter.ToUInt16(d, 28);
			int compression = BitConverter.ToInt32(d, 30);
			if (width <= 0 || height == 0 || (compression != 0 && compression != 3)) return null;
			bool topDown = height < 0;
			height = Math.Abs(height);
			int stride = ((width * bits + 31) / 32) * 4;
			var pixels = new Color32[width * height];
			Color32[] palette = null;
			if (bits == 8)
			{
				int colors = BitConverter.ToInt32(d, 46);
				if (colors == 0) colors = 256;
				palette = new Color32[colors];
				int p = 14 + headerSize;
				for (int i = 0; i < colors && p + 4 * i + 3 < d.Length; i++) palette[i] = new Color32(d[p + 4 * i + 2], d[p + 4 * i + 1], d[p + 4 * i], 255);
			}
			else if (bits != 24 && bits != 32)
			{
				return null;
			}
			hasAlpha = bits == 32;
			bool anyAlpha = false;
			for (int y = 0; y < height; y++)
			{
				int row = offset + (topDown ? height - 1 - y : y) * stride;
				for (int x = 0; x < width; x++)
				{
					int p = row + x * (bits / 8);
					if (p + bits / 8 > d.Length) break;
					Color32 c;
					if (bits == 8) c = d[p] < palette.Length ? palette[d[p]] : new Color32(0, 0, 0, 255);
					else c = new Color32(d[p + 2], d[p + 1], d[p], bits == 32 ? d[p + 3] : (byte)255);
					if (bits == 32 && c.a != 0) anyAlpha = true;
					pixels[y * width + x] = c;
				}
			}
			// Many 32-bit BMPs leave the fourth byte at zero: treat them as opaque.
			if (bits == 32 && !anyAlpha)
			{
				hasAlpha = false;
				for (int i = 0; i < pixels.Length; i++) pixels[i].a = 255;
			}
			var texture = new Texture2D(width, height, TextureFormat.RGBA32, true);
			texture.SetPixels32(pixels);
			return texture;
		}

		/// <summary>True-colour TGA, raw or RLE (types 2 and 10), 24 or 32 bits.</summary>
		private static Texture2D DecodeTga(byte[] d, out bool hasAlpha)
		{
			hasAlpha = false;
			if (d.Length < 18) return null;
			int idLength = d[0];
			int type = d[2];
			int width = BitConverter.ToUInt16(d, 12);
			int height = BitConverter.ToUInt16(d, 14);
			int bits = d[16];
			bool topDown = (d[17] & 0x20) != 0;
			if ((type != 2 && type != 10) || (bits != 24 && bits != 32) || width == 0 || height == 0) return null;
			hasAlpha = bits == 32;
			int bytes = bits / 8;
			var pixels = new Color32[width * height];
			int p = 18 + idLength;
			int count = 0;
			while (count < pixels.Length && p < d.Length)
			{
				int run = 1;
				bool packed = false;
				if (type == 10)
				{
					byte head = d[p++];
					run = (head & 0x7F) + 1;
					packed = (head & 0x80) != 0;
				}
				else
				{
					run = pixels.Length;
				}
				for (int i = 0; i < run && count < pixels.Length; i++)
				{
					if (p + bytes > d.Length) break;
					pixels[count++] = new Color32(d[p + 2], d[p + 1], d[p], bytes == 4 ? d[p + 3] : (byte)255);
					if (!packed || i == run - 1) p += bytes;
				}
			}
			if (topDown)
			{
				var flipped = new Color32[pixels.Length];
				for (int y = 0; y < height; y++) Array.Copy(pixels, y * width, flipped, (height - 1 - y) * width, width);
				pixels = flipped;
			}
			var texture = new Texture2D(width, height, TextureFormat.RGBA32, true);
			texture.SetPixels32(pixels);
			return texture;
		}

		private void Destroy()
		{
			foreach (Texture2D t in All) UnityEngine.Object.Destroy(t);
			loaded.Clear();
		}
	}
}
