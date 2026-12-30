using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// A game server and where its data comes from: the tables (主数据) and the resources (the list of bundles, the
	/// bundles). Every server has the same choices, set for each by itself; only their addresses differ. All apps use
	/// Japan's (<see cref="Japan"/>), SekaiMV the others too.
	/// </summary>
	public class ReSekaiServer
	{
		public static readonly string[] TableNames = { "MoeSekai 源", "GitHub", "ghfast", "gh-proxy", "自定义" };
		public const int CustomTables = 4;

		public static readonly string[] FileNames = { "官方", "MoeSekai 镜像", "自定义" };
		public const int OfficialFiles = 0, MirrorFiles = 1, CustomFiles = 2;

		private const string MoeSekai = "StarMoe-org/moesekai-masterdata-";

		public static readonly ReSekaiServer Japan = new JapanServer();

		/// <summary>Short name in addresses and folders (jp), and what the user reads (日服).</summary>
		public string Key, Name;

		/// <summary>The address of the game's own bundle server, as it is shown; the version's part comes behind it.</summary>
		public string Official;

		/// <summary>The GitHub repository of the tables. MoeSekai's have none of Taiwan's and Korea's: those are another project's.</summary>
		public string Repository;

		/// <summary>What the tables and the list are doing and which version is here, for the settings page.</summary>
		public readonly ReSekaiSyncState State = new ReSekaiSyncState();

		/// <summary>Whether the user has it switched on; null in an app without that choice.</summary>
		public Func<bool> IsOn;

		public bool On => IsOn == null || IsOn();

		/// <summary>The mirror is chosen, but the last sync went to the official servers.</summary>
		public virtual bool UsesStandIn => State.List.Host != null && FileSource == MirrorFiles && State.List.Host != ReSekaiTables.HostOf(MirrorUrl);

		/// <summary>JP, CN …: what a badge says.</summary>
		public string Code => Key.ToUpperInvariant();

		private string[] tableUrls;

		/// <summary>The addresses behind <see cref="TableNames"/>, without 自定义.</summary>
		public string[] TableUrls
		{
			get
			{
				if (tableUrls != null) return tableUrls;
				string raw = $"https://raw.githubusercontent.com/{Repository ?? MoeSekai + Key}/main/";
				return tableUrls = new[] { $"https://metadata.pjsk.moe/{Key}/", raw, "https://ghfast.top/" + raw, "https://gh-proxy.com/" + raw };
			}
		}

		/// <summary>
		/// The sources that may stand in for the chosen one without being asked: MoeSekai's data only. Another project's
		/// tables are used when the user chose them.
		/// </summary>
		public string[] TableStandIns => Repository == null ? TableUrls : TableUrls.Take(1).ToArray();

		/// <summary>The chosen source of the tables, ending in "/".</summary>
		public virtual string TableUrl
		{
			get
			{
				string saved = PlayerPrefs.GetString(Pref("tables"), string.Empty);
				return saved.Length > 0 ? saved : TableUrls[0];
			}
			set
			{
				PlayerPrefs.SetString(Pref("tables"), value == TableUrls[0] ? string.Empty : value);
				PlayerPrefs.Save();
			}
		}

		public int TableSource
		{
			get
			{
				int i = Array.IndexOf(TableUrls, TableUrl);
				return i < 0 ? CustomTables : i;
			}
		}

		/// <summary>The address of the user's own the tables come from, null with one of the presets.</summary>
		public string OwnTableUrl => TableSource == CustomTables ? TableUrl : null;

		/// <summary>Index into <see cref="FileNames"/>.</summary>
		public virtual int FileSource
		{
			get => ReSekaiSourcePlatform.IsAndroid ? Mathf.Clamp(PlayerPrefs.GetInt(Pref("files"), 0), 0, CustomFiles) : OfficialFiles;
			set
			{
				PlayerPrefs.SetInt(Pref("files"), value);
				PlayerPrefs.Save();
			}
		}

		public virtual string OwnFileUrl
		{
			get => PlayerPrefs.GetString(Pref("fileUrl"), string.Empty);
			set
			{
				PlayerPrefs.SetString(Pref("fileUrl"), value ?? string.Empty);
				PlayerPrefs.Save();
			}
		}

		public string MirrorUrl => $"https://storage-2.pjsk.moe/sekai-{Key}-assetbundle/";

		/// <summary>Where the resources of a choice are; a mirror has index/android.json and android/&lt;bundle&gt; under it.</summary>
		public string FileUrl(int source) => source == OfficialFiles ? Official : source == MirrorFiles ? MirrorUrl : OwnFileUrl;

		private string Pref(string name) => "RESEKAI_SOURCE_" + Key + "_" + name;

		/// <summary>The tables a source must have; asked for by 测试 and, when one is missing, an error of the sync.</summary>
		public Func<IReadOnlyCollection<string>> NeededTables;

		/// <summary>Asks the game's own servers for this server's resources, as a sync would; throws when they do not answer.</summary>
		public Func<CancellationToken, UniTask<string>> AskOfficial;

		/// <summary>An address as it is saved: http(s), with a host, ending in "/"; null when it is none.</summary>
		public static string Clean(string typed)
		{
			string text = (typed ?? string.Empty).Trim();
			if (!Uri.TryCreate(text, UriKind.Absolute, out Uri uri) || uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp || string.IsNullOrEmpty(uri.Host)) return null;
			return text.EndsWith("/") ? text : text + "/";
		}

		/// <summary>测试 of the tables' source.</summary>
		public async UniTask<(bool ok, string text)> TestTablesAsync(string url, CancellationToken ct)
		{
			try
			{
				return await ReSekaiTables.TestAsync(url, NeededTables?.Invoke() ?? Array.Empty<string>(), ct);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				return (false, "测试未通过：" + Failure(ex, url));
			}
		}

		/// <summary>测试 of the resources' source: the list of a mirror and one bundle out of it.</summary>
		public async UniTask<(bool ok, string text)> TestFilesAsync(int source, string url, CancellationToken ct)
		{
			try
			{
				if (source == OfficialFiles)
				{
					string version = AskOfficial == null ? string.Empty : await AskOfficial(ct);
					return (true, "测试通过：可以从官方服务器下载" + (string.IsNullOrEmpty(version) ? "。" : $"，资源 {version}。"));
				}
				(string has, string name) = await ReSekaiSource.PeekAsync(url + ReSekaiSource.IndexPath, ct);
				if (has == null) return (false, $"测试未通过：{ReSekaiTables.HostOf(url)} 的 {ReSekaiSource.IndexPath} 不是资源清单。");
				if (name != null && !await ReSekaiTables.ExistsAsync(url + ReSekaiSource.BundlePath + name, ct)) return (false, $"测试未通过：{ReSekaiTables.HostOf(url)} 缺少文件 {ReSekaiSource.BundlePath}{name}。");
				return (true, $"测试通过：资源 {has}。");
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				return (false, "测试未通过：" + Failure(ex, url));
			}
		}

		/// <summary>What went wrong, in one sentence that names the host.</summary>
		public static string Failure(Exception ex, string url)
		{
			if (ex is ReSekaiSync.HttpStatusException http && http.Code == 0) return $"无法连接 {ReSekaiTables.HostOf(url)}。";
			string text = ex is ReSekaiSync.HttpStatusException own && own.Said ? ex.Message : ReSekaiErrors.Describe(ex);
			return text.TrimEnd('。') + "。";
		}

		/// <summary>Japan's choices are where all apps and the launcher look for them, as before there were others.</summary>
		private sealed class JapanServer : ReSekaiServer
		{
			public JapanServer()
			{
				Key = ReSekaiPaths.Japan;
				Name = "日服";
				Official = "https://assetbundle.sekai.colorfulpalette.org/";
			}

			public override string TableUrl
			{
				get => global::Sekai.EnvironmentConfig.MasterDataBaseUrl;
				set
				{
					global::Sekai.EnvironmentConfig.MasterDataBaseUrl = value;
					ReSekaiShared.Follow(ReSekaiShared.MasterUrl, value);
				}
			}

			public override int FileSource
			{
				get => ReSekaiSource.Index;
				set => ReSekaiSource.Index = value;
			}

			public override bool UsesStandIn => ReSekaiSource.FellBack;

			public override string OwnFileUrl
			{
				get => ReSekaiSource.OwnUrl;
				set => ReSekaiSource.OwnUrl = value;
			}
		}
	}

	/// <summary>A server's sync: the tables, and the list of its bundles. Changed on the main thread, drawn by the settings page.</summary>
	public sealed class ReSekaiSyncState
	{
		public sealed class Part
		{
			/// <summary>主数据 or 资源清单.</summary>
			public readonly string Name;

			public bool Running;

			/// <summary>Tables that are here, and how many there are to be.</summary>
			public int Done, Total;

			/// <summary>Received of the list, and its size when the server said it.</summary>
			public long Bytes, AllBytes;

			/// <summary>Whom it is or was asked of.</summary>
			public string Host;

			/// <summary>Why the last try failed, null when it did not.</summary>
			public string Error;

			/// <summary>The version that is here.</summary>
			public string Version;

			public Part(string name = "")
			{
				Name = name;
			}

			public void Start(string host)
			{
				Running = true;
				Error = null;
				Host = host;
				Done = Total = 0;
				Bytes = AllBytes = 0L;
			}

			public void End(string version)
			{
				Running = false;
				Version = version;
			}

			/// <summary>Ends it with what went wrong; a cancelled one has no error.</summary>
			public void Fail(Exception ex, string url)
			{
				Running = false;
				Error = ex is OperationCanceledException ? null : ReSekaiServer.Failure(ex, url);
			}

			public void Progress(long bytes, long all)
			{
				Bytes = bytes;
				AllBytes = all;
			}

			/// <summary>0..1, or -1 when it cannot be told.</summary>
			public float Fraction => Total > 0 ? (float)Done / Total : AllBytes > 0L ? Mathf.Clamp01((float)Bytes / AllBytes) : -1f;

			/// <summary>"5 / 11 张表", "12.3 / 24.0 MB": how far it is.</summary>
			public string Amount
			{
				get
				{
					if (Total > 0) return $"{Done} / {Total} 张表";
					if (Bytes <= 0L) return "正在连接";
					string got = (Bytes / 1048576f).ToString("0.0");
					return AllBytes > 0L ? $"{got} / {AllBytes / 1048576f:0.0} MB" : got + " MB";
				}
			}
		}

		public readonly Part Tables = new Part("主数据"), List = new Part("资源清单");

		public bool Running => Tables.Running || List.Running;

		/// <summary>The part to speak of: what is being fetched, the tables first; else what failed; else null.</summary>
		public Part Current => Tables.Running ? Tables : List.Running ? List : Tables.Error != null ? Tables : List.Error != null ? List : null;

		public bool Failed => !Running && (Tables.Error != null || List.Error != null);

		/// <summary>Both are here.</summary>
		public bool Ready => Tables.Version != null && List.Version != null;
	}
}
