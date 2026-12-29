using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Sekai.MVPlayer.Mmd
{
	/// <summary>
	/// Whom to credit for a model (own feature): what its author wrote, in the file next to it (a readme) or in the model
	/// itself. The readme comes first: it often asks for a fixed line the model does not have. Nothing found stays empty;
	/// a wrong name would be worse than none.
	/// </summary>
	public static class MmdCredits
	{
		public sealed class Source
		{
			/// <summary>From the readme, and that file's name.</summary>
			public string Document, DocumentName;
			/// <summary>From the note inside the model file.</summary>
			public string Model;
			public string Auto => Document ?? Model;
		}

		private const int MaxDocument = 512 * 1024, MaxLine = 200, MaxLines = 3;

		private static readonly Regex DocumentNames = new Regex("read.?me|りーどみー|りどみ|リードミー|お読み|読んで|はじめに|説明|说明|規約|规约|規定|约定|licen[sc]e|credit|クレジット|使用|利用|注意", RegexOptions.IgnoreCase);
		private static readonly Regex CreditWord = new Regex("credit|クレジット|署名|権利表記|著作権表示", RegexOptions.IgnoreCase);
		private static readonly Regex Label = new Regex(@"^[\s【\[■●◆○・*#>\-]*(?:モデル|模型|model)?\s*(?:作者|原作者|制作者?|製作者?|モデラー|モデリング|建模|著作権者?|版权|版權|author|modell?er|modell?ed by|created by|made by|copyright)\s*[】\]]?\s*[:：】\]]\s*\S", RegexOptions.IgnoreCase);
		private static readonly Regex Sign = new Regex(@"©|\(C\)|（C）|\(c\)\s*\d{4}|\bcopyright\b.*\d{4}", RegexOptions.None);
		private static readonly Regex Licence = new Regex(@"\bCC[- ]?(BY(?:-(?:NC|SA|ND))*)[- ]?(\d\.\d)", RegexOptions.IgnoreCase);

		public static Source Read(MmdStandIns.LibraryItem item)
		{
			var source = new Source { Model = Lines(item.comment) };
			try
			{
				foreach (string file in Documents(Path.GetDirectoryName(item.path)))
				{
					string credit = FromDocument(Decode(File.ReadAllBytes(file)));
					if (credit == null) continue;
					source.Document = credit;
					source.DocumentName = Path.GetFileName(file);
					break;
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			return source;
		}

		/// <summary>
		/// The texts beside the model that may name its author, likeliest first. Only its own folder: a readme further up
		/// (a downloads folder) could be about something else.
		/// </summary>
		private static List<string> Documents(string folder)
		{
			var found = new List<string>();
			if (!Directory.Exists(folder)) return found;
			var texts = new List<string>();
			foreach (string file in Directory.GetFiles(folder))
			{
				string extension = Path.GetExtension(file).ToLowerInvariant();
				if (extension != ".txt" && extension != ".md" && extension.Length > 0) continue;
				if (new FileInfo(file).Length > MaxDocument) continue;
				if (extension.Length > 0) texts.Add(file);
				if (DocumentNames.IsMatch(Path.GetFileName(file))) found.Add(file);
			}
			if (found.Count == 0 && texts.Count == 1) found.Add(texts[0]);
			return found.OrderBy(f => Path.GetFileName(f).Length).ThenBy(f => f, StringComparer.Ordinal).ToList();
		}

		/// <summary>The line a readme asks for (a quoted block after the word credit), else the lines that name an author.</summary>
		private static string FromDocument(string text)
		{
			string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
			string credit = null;
			for (int i = 0; i < lines.Length && credit == null; i++)
			{
				if (!CreditWord.IsMatch(lines[i])) continue;
				for (int k = i + 1; k < lines.Length && k <= i + 4; k++)
				{
					if (!lines[k].TrimStart().StartsWith("```")) continue;
					var block = new List<string>();
					for (k++; k < lines.Length && !lines[k].TrimStart().StartsWith("```"); k++)
					{
						if (lines[k].Trim().Length > 0) block.Add(lines[k].Trim());
					}
					if (block.Count > 0 && block.Count <= MaxLines && block.All(l => l.Length <= MaxLine)) credit = string.Join("\n", block);
					break;
				}
			}
			credit = credit ?? Lines(text);
			if (credit == null) return null;
			Match licence = Licence.Match(text);
			if (licence.Success && !Licence.IsMatch(credit)) credit += $"（CC {licence.Groups[1].Value.ToUpperInvariant()} {licence.Groups[2].Value}）";
			return credit;
		}

		/// <summary>The lines that name an author or a copyright, or null.</summary>
		private static string Lines(string text)
		{
			if (string.IsNullOrWhiteSpace(text)) return null;
			var found = new List<string>();
			foreach (string raw in text.Split('\n', '\r'))
			{
				string line = raw.Trim().Trim('*', '#', '>', '|', '`').Trim();
				if (line.Length == 0 || line.Length > MaxLine || line.Contains("<") || line.Contains("](")) continue;
				if (!Label.IsMatch(line) && !Sign.IsMatch(line)) continue;
				if (!found.Contains(line)) found.Add(line);
				if (found.Count == MaxLines) break;
			}
			return found.Count > 0 ? string.Join("\n", found) : null;
		}

		/// <summary>A readme in whatever encoding it was written: Unicode, else Japanese (Shift JIS) or Chinese (GBK).</summary>
		private static string Decode(byte[] data)
		{
			if (data.Length >= 3 && data[0] == 0xEF && data[1] == 0xBB && data[2] == 0xBF) return Encoding.UTF8.GetString(data, 3, data.Length - 3);
			if (data.Length >= 2 && data[0] == 0xFF && data[1] == 0xFE) return Encoding.Unicode.GetString(data, 2, data.Length - 2);
			if (data.Length >= 2 && data[0] == 0xFE && data[1] == 0xFF) return Encoding.BigEndianUnicode.GetString(data, 2, data.Length - 2);
			try
			{
				return new UTF8Encoding(false, true).GetString(data);
			}
			catch (ArgumentException)
			{
			}
			string japanese = FromCodePage(data, 932), chinese = FromCodePage(data, 936);
			if (japanese == null || chinese == null) return japanese ?? chinese ?? string.Empty;
			// Japanese prose is full of kana; Chinese read as Shift JIS gives half-width kana instead.
			int kana = japanese.Count(c => c >= '\u3041' && c <= '\u30FE'), half = japanese.Count(c => c >= '\uFF61' && c <= '\uFF9F');
			return kana > half ? japanese : chinese;
		}

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		private const uint MB_ERR_INVALID_CHARS = 0x8;

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern int MultiByteToWideChar(uint codePage, uint flags, byte[] bytes, int byteCount, [Out] char[] chars, int charCount);

		private static string FromCodePage(byte[] data, int page)
		{
			if (data.Length == 0) return string.Empty;
			int count = MultiByteToWideChar((uint)page, MB_ERR_INVALID_CHARS, data, data.Length, null, 0);
			if (count <= 0) return null;
			var chars = new char[count];
			return MultiByteToWideChar((uint)page, MB_ERR_INVALID_CHARS, data, data.Length, chars, count) > 0 ? new string(chars) : null;
		}
#else
		/// <summary>The player may lack these code pages; the readme then does not count.</summary>
		private static string FromCodePage(byte[] data, int page)
		{
			try
			{
				return Encoding.GetEncoding(page, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback).GetString(data);
			}
			catch (Exception)
			{
				return null;
			}
		}
#endif
	}
}
