using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ReSekai
{
	/// <summary>
	/// Where the game's asset bundles come from (settings page 资源来源, kept per app like the other settings).
	/// - Official (default): the game's own route, a signed CloudFront cookie, the app info and the encrypted manifest.
	/// - MoeSekai mirror: storage-2.pjsk.moe keeps the game's Android bundles as they are under their names, with a JSON
	///   index of them (<see cref="ReSekaiWeb.DefaultBundleIndex"/>); nothing is asked of the game's servers.
	/// The index carries the official crc and cache names, so files downloaded either way serve both. When the mirror
	/// does not answer, is behind the game or stops in the middle of a download, the official way takes over
	/// (<see cref="FallBack"/>) until the next sync. The page always uses the mirror (a browser cannot send the cookie).
	/// - An address of the user's own, laid out like that mirror; nothing takes its place when it fails.
	/// This is Japan's; the choices of all servers are in <see cref="ReSekaiServer"/>.
	/// </summary>
	public static class ReSekaiSource
	{
		/// <summary>Under the address of a mirror: the list, and the bundles by their names.</summary>
		public const string IndexPath = "index/android.json", BundlePath = "android/";

		private const int MirrorIndex = ReSekaiServer.MirrorFiles, OwnIndex = ReSekaiServer.CustomFiles;
		// Not RESEKAI_ASSET_SOURCE: there 0 was the mirror.
		private const string Pref = "RESEKAI_ASSET_FROM", PrefUrl = "RESEKAI_ASSET_URL";
		private const string CachedIndexName = "mirror-android.json";
		private static int index = -1;
		private static bool fellBack;

		/// <summary>Index into <see cref="ReSekaiServer.FileNames"/>; applies from the next sync.</summary>
		public static int Index
		{
			get
			{
				if (index < 0) index = Mathf.Clamp(ReSekaiShared.Int(ReSekaiShared.AssetSource, PlayerPrefs.GetInt(Pref, 0)), 0, OwnIndex);
				if (index == OwnIndex && OwnUrl.Length == 0) index = 0;
				return index;
			}
			set
			{
				index = Mathf.Clamp(value, 0, OwnIndex);
				fellBack = false;
				PlayerPrefs.SetInt(Pref, index);
				PlayerPrefs.Save();
				ReSekaiShared.Follow(ReSekaiShared.AssetSource, index);
			}
		}

		private static string ownUrl;

		/// <summary>The address of the user's own, ending in "/", or empty.</summary>
		public static string OwnUrl
		{
			get => ownUrl ?? (ownUrl = ReSekaiServer.Clean(ReSekaiShared.Text(ReSekaiShared.AssetUrl, PlayerPrefs.GetString(PrefUrl, string.Empty))) ?? string.Empty);
			set
			{
				ownUrl = value ?? string.Empty;
				PlayerPrefs.SetString(PrefUrl, ownUrl);
				PlayerPrefs.Save();
				// Beside the choice, which would mean nothing to another app without it.
				if (ReSekaiShared.Has(ReSekaiShared.AssetSource)) ReSekaiShared.Put(ReSekaiShared.AssetUrl, ownUrl);
			}
		}

		/// <summary>The address in use when it is the user's own, else null: its lists are kept apart from the others'.</summary>
		public static string OwnInUse => !ReSekaiWeb.Active && ReSekaiSourcePlatform.IsAndroid && Index == OwnIndex ? OwnUrl : null;

		public static string IndexUrl => OwnInUse != null ? OwnInUse + IndexPath : ReSekaiWeb.DefaultBundleIndex;

		public static string BundleBase => OwnInUse != null ? OwnInUse + BundlePath : ReSekaiWeb.DefaultBundleBase;

		/// <summary>
		/// Whether there is a choice to offer: the mirror only has the Android files, so not where the app takes another
		/// platform's (macOS: iOS). A saved choice of the mirror has no effect there (<see cref="Mirror"/> is false).
		/// </summary>
		public static bool Offered => ReSekaiSourcePlatform.IsAndroid;

		/// <summary>Bundles and their index come from a mirror (MoeSekai's or the user's own), with no signature (chosen, and not fallen back from).</summary>
		public static bool Mirror => ReSekaiWeb.Active || (ReSekaiSourcePlatform.IsAndroid && Index != 0 && !fellBack);

		/// <summary>The mirror is chosen but this run went the official way after it failed.</summary>
		public static bool FellBack => fellBack && !ReSekaiWeb.Active;

		/// <summary>Start of a sync: the chosen source gets its chance again.</summary>
		public static void ResetFallBack() => fellBack = false;

		/// <summary>
		/// An address of the game's own servers in Japan. The signature goes to these and nowhere else: what is chosen can
		/// change while the list in use is still the one of another source.
		/// </summary>
		public static bool IsSigned(string url)
		{
			if (!Uri.TryCreate(url, UriKind.Absolute, out Uri address) || address.Scheme != Uri.UriSchemeHttps) return false;
			// The second one has the relocated bundles (EnvironmentConfig.AssetBundleSecondaryUrlBase).
			return address.Host.EndsWith(".sekai.colorfulpalette.org", StringComparison.OrdinalIgnoreCase) || address.Host.EndsWith(".sekai.colorfulpalette.net", StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Appended to an error from the game's servers (<paramref name="url"/>): a 403 there, before any download, means
		/// they refuse this network, typically a proxy or VPN whose address they block.
		/// </summary>
		public static string OfficialHint(string url, long code)
		{
			if (code != 403) return string.Empty;
			string host;
			try { host = new Uri(url).Host; } catch (UriFormatException) { return string.Empty; }
			return host.Contains("colorfulpalette") ? "。官方服务器拒绝了当前网络（常见于被屏蔽的代理或 VPN），请更换网络或关闭代理后重试" : string.Empty;
		}

		/// <summary>The mirror failed (<paramref name="reason"/>): the official route until the next sync. False on the page, which has no other way, and with an address of the user's own.</summary>
		public static bool FallBack(string reason)
		{
			if (ReSekaiWeb.Active || Index != MirrorIndex) return false;
			fellBack = true;
			Debug.LogWarning("[ReSekaiSource] mirror unavailable, using the official CDN: " + reason);
			return true;
		}

		/// <summary>The asset version the mirror has, from the first bytes of its index (the whole is 15 MB); null when it does not say.</summary>
		public static async UniTask<string> PeekMirrorVersionAsync(CancellationToken ct)
		{
			try
			{
				return (await PeekAsync(IndexUrl, ct)).version;
			}
			catch (ReSekaiSync.HttpStatusException)
			{
				return null;
			}
		}

		/// <summary>The asset version of the index at an address, and the first bundle it names; nulls when it is something else. Throws when there is no file.</summary>
		public static async UniTask<(string version, string bundle)> PeekAsync(string url, CancellationToken ct)
		{
			string slot = (DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 600).ToString();
			using (UnityWebRequest req = UnityWebRequest.Get(url + "?t=" + slot))
			{
				req.timeout = 20;
				req.SetRequestHeader("Range", "bytes=0-299");
				try
				{
					await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				}
				catch (UnityWebRequestException)
				{
				}
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new ReSekaiSync.HttpStatusException(req.responseCode, $"{ReSekaiTables.HostOf(url)} 返回 {req.responseCode} {req.error}");
				}
				string head = req.downloadHandler.text ?? string.Empty;
				if (head.Length > 300) head = head.Substring(0, 300);
				Match version = Regex.Match(head, "\"assetVersion\"\\s*:\\s*\"([^\"]+)\""), name = Regex.Match(head, "\"names\"\\s*:\\s*\\[\\s*\"([^\"]+)\"");
				return (version.Success && ReSekaiPaths.IsVersion(version.Groups[1].Value) ? version.Groups[1].Value : null, name.Success ? name.Groups[1].Value : null);
			}
		}

		private static string CachedIndex => Path.Combine(ReSekaiPaths.Folder(ReSekaiPaths.Japan, "manifest", OwnInUse), CachedIndexName);

		/// <summary>
		/// The mirror's index, fetched; outside the page a copy stays beside the official manifests for starts without network.
		/// With <paramref name="reuseVersion"/> the copy is used instead when it is of that asset version (15 MB less per start).
		/// </summary>
		public static async UniTask<global::Sekai.AssetBundleInfo> LoadMirrorIndexAsync(CancellationToken ct, string reuseVersion = null, Action<long, long> onProgress = null)
		{
			if (ReSekaiWeb.Active) return await ReSekaiWeb.LoadBundleIndexAsync(ct);
			if (!string.IsNullOrEmpty(reuseVersion))
			{
				global::Sekai.AssetBundleInfo saved = await LoadCachedMirrorIndexAsync();
				if (saved != null && saved.version == reuseVersion)
				{
					Debug.Log($"[ReSekaiSource] saved mirror index {saved.version} reused");
					return saved;
				}
			}
			string url = IndexUrl;
			string json = await ReSekaiWeb.GetIndexText(url, ct, onProgress);
			global::Sekai.AssetBundleInfo info = await ReSekaiWeb.Run(() => ReSekaiWeb.ParseBundleIndex(json, url), ct);
			try
			{
				ReSekaiCache.WriteAllBytes(CachedIndex, Encoding.UTF8.GetBytes(json), replace: true);
			}
			catch (IOException ex)
			{
				Debug.LogWarning("[ReSekaiSource] index copy: " + ex.Message);
			}
			return info;
		}

		/// <summary>The copy of the mirror's index from the last sync; null when there is none (or on the page).</summary>
		public static async UniTask<global::Sekai.AssetBundleInfo> LoadCachedMirrorIndexAsync()
		{
			string path = CachedIndex;
			if (ReSekaiWeb.Active || !File.Exists(path)) return null;
			try
			{
				return await ReSekaiWeb.Run(() => ReSekaiWeb.ParseBundleIndex(File.ReadAllText(path, Encoding.UTF8), path));
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[ReSekaiSource] cached index: " + ex.Message);
				return null;
			}
		}
	}
}
