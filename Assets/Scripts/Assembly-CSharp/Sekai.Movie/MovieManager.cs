using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CP;
using CP.CRI;
using CP.Extensions;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Movie.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Movie
{
	public class MovieManager : global::CP.CRI.CriCore<global::Sekai.Movie.MovieManager>
	{
		private const string LOAD_RESOURCE_DATA = "MovieBundleBuildData";

		private const float UNLOADING_WAIT_TIMEOUT_SECONDS = 5f;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.Movie.MovieController> movieControllers = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Movie.MovieController>();

		private readonly global::System.Collections.Generic.HashSet<string> prefetchedMovieBundles = new global::System.Collections.Generic.HashSet<string>();

		private readonly global::System.Collections.Generic.Dictionary<string, global::Cysharp.Threading.Tasks.UniTask<bool>> prefetchTasks = new global::System.Collections.Generic.Dictionary<string, global::Cysharp.Threading.Tasks.UniTask<bool>>();

		private string movie_data_storage_path => global::UnityEngine.Application.temporaryCachePath + "/movie";

		public override async void OnInitialize()
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
		}

		private global::System.Collections.IEnumerator DelayInitialize()
		{
			while (global::UnityEngine.Rendering.SplashScreen.isFinished)
			{
				yield return null;
			}
		}

		private void Initialize()
		{
		}

		public bool IsMoviePreloaded(string key)
		{
			if (!key.IsNullOrEmpty())
			{
				if (!movieControllers.ContainsKey(key))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public CriWare.CriMana.Player.Status Status(string key)
		{
			if (IsMoviePreloaded(key))
			{
				return movieControllers[key].MoviePlayer.Status;
			}
			return CriWare.CriMana.Player.Status.Error;
		}

		public global::Sekai.Movie.Player.MoviePlayerState MoviePlayerState(string key)
		{
			if (IsMoviePreloaded(key))
			{
				return movieControllers[key].MoviePlayerState;
			}
			return null;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> PreLoad(string key, global::UnityEngine.GameObject gameObject, global::UnityEngine.Shader shader = null)
		{
			if (IsMoviePreloaded(key))
			{
				bool isUnloading = movieControllers[key].MoviePlayerState.IsUnloading;
				if (!isUnloading)
				{
					await Free(key);
				}
				else
				{
					await WaitUnloadingOrForceRemove(key);
				}
			}
			return await NextPreLoad(key, gameObject, shader);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> PreLoadFromBuildData(string key, global::Sekai.AssetBundleLoader loader, MovieBundleBuildData buildData, global::UnityEngine.GameObject gameObject, global::UnityEngine.Shader shader = null)
		{
			if (IsMoviePreloaded(key))
			{
				bool isUnloading = movieControllers[key].MoviePlayerState.IsUnloading;
				if (!isUnloading)
				{
					await Free(key);
				}
				else
				{
					await WaitUnloadingOrForceRemove(key);
				}
			}
			return await NextPreLoadFromBuildData(key, loader, buildData, gameObject, shader);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitUnloadingOrForceRemove(string key)
		{
			float deadline = global::UnityEngine.Time.realtimeSinceStartup + 5f;
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => movieControllers.ContainsKey(key) && movieControllers[key].MoviePlayerState.IsUnloading && global::UnityEngine.Time.realtimeSinceStartup < deadline);
			if (movieControllers.ContainsKey(key) && movieControllers[key].MoviePlayerState.IsUnloading)
			{
				MovieController movieController = movieControllers[key];
				movieControllers.Remove(key);
				if (movieController.OwnsAssetBundleRef && !movieController.IsAssetBundleRefReturned)
				{
					movieController.TryMarkAssetBundleRefReturned();
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(key);
				}
			}
		}

		public void SetSeekPosition(string key, int frameNumber)
		{
			if (IsMoviePreloaded(key))
			{
				movieControllers[key].MoviePlayer.SetSeekPosition(frameNumber);
			}
		}

		public void Play(string key, bool isLoop = false)
		{
			if (IsMoviePreloaded(key))
			{
				movieControllers[key].MoviePlayer.Play(isLoop);
				movieControllers[key].MoviePlayerState.IsPlaying = true;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> Prepare(string key)
		{
			return IsMoviePreloaded(key) && await movieControllers[key].MoviePlayer.Prepare();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> PrepareForRendering(string key)
		{
			return IsMoviePreloaded(key) && await movieControllers[key].MoviePlayer.PrepareForRendering();
		}

		private bool IsSameController(string key, MovieController controller)
		{
			if (controller != null)
			{
				if (!movieControllers.TryGetValue(key, out var value))
				{
					return false;
				}
				return value == controller;
			}
			return false;
		}

		public global::CriWare.CriMana.MovieInfo GetMovieInfo(string key)
		{
			if (IsMoviePreloaded(key))
			{
				return movieControllers[key].MoviePlayer.MovieInfo;
			}
			return null;
		}

		public global::CriWare.CriMana.FrameInfo GetFrameInfo(string key)
		{
			if (IsMoviePreloaded(key))
			{
				return movieControllers[key].MoviePlayer.FrameInfo;
			}
			return null;
		}

		public async global::Cysharp.Threading.Tasks.UniTask WaitEnd(string key)
		{
			if (IsMoviePreloaded(key))
			{
				await movieControllers[key].MoviePlayer.WaitEnd();
			}
		}

		public void Pause(string key)
		{
			if (IsMoviePreloaded(key))
			{
				movieControllers[key].MoviePlayer.Pause();
			}
		}

		public void Resume(string key)
		{
			if (IsMoviePreloaded(key))
			{
				movieControllers[key].MoviePlayer.Resume();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask Stop(string key)
		{
			if (IsMoviePreloaded(key) && !movieControllers[key].MoviePlayerState.IsUnloading)
			{
				MovieController target = movieControllers[key];
				await target.MoviePlayer.Stop();
				target.MoviePlayerState.IsPlaying = false;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> Free(string key, global::UnityEngine.GameObject owner = null, MovieController expectedController = null)
		{
			bool result;
			if (IsMoviePreloaded(key) && !movieControllers[key].MoviePlayerState.IsUnloading)
			{
				bool isRemoved = false;
				MovieController target = movieControllers[key];
				if (expectedController == null || target == expectedController)
				{
					if (owner is not null)
					{
						global::UnityEngine.GameObject renderTarget = target.RenderTarget;
						if ((object)renderTarget != owner && renderTarget != null)
						{
							result = false;
							return result;
						}
					}
					try
					{
						MovieController movieController = target;
						global::Sekai.Movie.Player.MoviePlayerState moviePlayerState = movieController.MoviePlayerState;
						if (moviePlayerState.PlayerStatus != CriWare.CriMana.Player.Status.Stop)
						{
							moviePlayerState.IsUnloading = true;
							await movieController.MoviePlayer.Stop();
						}
					}
					catch (global::System.Exception ex)
					{
						bool flag = ex is global::Sekai.Movie.Player.MoviePlayerException;
						if (!flag)
						{
						}
						if (!flag)
						{
							global::CP.LogUtility.LogError($"MovieManager.Free : ムービーの停止で想定外の例外が発生しました。 key : {key}, error : {ex}");
						}
					}
					finally
					{
						MovieController movieController2 = target;
						global::Sekai.Movie.Player.MoviePlayerState moviePlayerState2 = movieController2.MoviePlayerState;
						moviePlayerState2.IsPlaying = false;
						moviePlayerState2.IsUnloading = false;
						if (!IsSameController(key, movieController2))
						{
							MovieController movieController3 = target;
							if (movieController3.OwnsAssetBundleRef && !movieController3.IsAssetBundleRefReturned)
							{
								movieController3.TryMarkAssetBundleRefReturned();
								global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(key);
							}
						}
						else
						{
							movieControllers.Remove(key);
							isRemoved = true;
							MovieController movieController3 = target;
							if (movieController3.OwnsAssetBundleRef && !movieController3.IsAssetBundleRefReturned)
							{
								movieController3.TryMarkAssetBundleRefReturned();
								global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(key);
							}
						}
					}
					result = isRemoved;
					return result;
				}
			}
			result = false;
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ForceFree(string key)
		{
			if (!IsMoviePreloaded(key))
			{
				return;
			}
			MovieController target = movieControllers[key];
			if (target.RenderTarget != null)
			{
				return;
			}
			MovieController movieController = target;
			movieController.MoviePlayerState.IsUnloading = false;
			await Free(key, null, movieController);
			if (IsSameController(key, target))
			{
				movieControllers.Remove(key);
				MovieController movieController2 = target;
				if (movieController2.OwnsAssetBundleRef && !movieController2.IsAssetBundleRefReturned)
				{
					movieController2.TryMarkAssetBundleRefReturned();
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(key);
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask StopFree(string key)
		{
			await Stop(key);
			await Free(key);
		}

		public async void FreeAll()
		{
			if (movieControllers.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Movie.MovieController>> list = movieControllers.ToList();
			int i = 0;
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Movie.MovieController>> list2 = list;
				if (num >= list2.Count)
				{
					break;
				}
				await Free(list2[num].Key);
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> NextPreLoad(string assetBundleName, global::UnityEngine.GameObject gameObject, global::UnityEngine.Shader shader = null)
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = await LoadReadyAssetBundle(assetBundleName);
			MovieLoadResult result;
			if (assetBundleLoader != null)
			{
				global::Sekai.AssetBundleLoader assetBundleLoader2 = assetBundleLoader;
				if (gameObject == null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
					result = MovieLoadResult.Aborted;
				}
				else
				{
					MovieBundleBuildData movieBundleBuildData = assetBundleLoader2.LoadResource<MovieBundleBuildData>("MovieBundleBuildData");
					if (movieBundleBuildData == null)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
						result = MovieLoadResult.Failed;
						return result;
					}
					try
					{
						MovieData movieData = await Copy(assetBundleName, movieBundleBuildData, assetBundleLoader2);
						if (gameObject == null)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
							goto IL_044d;
						}
						global::System.Collections.Generic.Dictionary<string, global::Sekai.Movie.MovieController> dictionary = movieControllers;
						dictionary.Add(assetBundleName, new MovieController(assetBundleName, gameObject, movieData, shader, ownsAssetBundleRef: true));
					}
					catch (global::System.Exception ex)
					{
						if (ex is object)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
							throw;
						}
						throw ex;
					}
					result = MovieLoadResult.Success;
				}
				return result;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
			result = MovieLoadResult.Failed;
			return result;
			IL_044d:
			result = MovieLoadResult.Aborted;
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetBundleLoader> LoadReadyAssetBundle(string assetBundleName)
		{
			global::Sekai.AssetBundleLoader loader = null;
			bool isFinished = false;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(assetBundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(assetBundleName, showDLIndicator: false, (global::Sekai.AssetManager.BundleElement bundleElement) =>
				{
					loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
					isFinished = true;
				});
			}
			else
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
				isFinished = true;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished);
			global::Sekai.AssetBundleLoader assetBundleLoader = loader;
			global::Sekai.AssetBundleLoader result;
			if (assetBundleLoader != null && (assetBundleLoader.ResourceLoadState == global::Sekai.AssetLoader.LoadState.Ready || loader.ResourceLoadState == global::Sekai.AssetLoader.LoadState.Done))
			{
				result = loader;
			}
			else
			{
				object[] array = new object[4]
				{
					assetBundleName,
					loader == null,
					null,
					null
				};
				global::Sekai.AssetBundleLoader assetBundleLoader2 = loader;
				string text;
				if (assetBundleLoader2 == null)
				{
					text = (("-" == null) ? null : "-");
				}
				else
				{
					text = assetBundleLoader2.ResourceLoadState.ToString();
					if (text == null)
					{
						text = null;
					}
				}
				array[2] = text;
				global::Sekai.AssetBundleLoader assetBundleLoader3 = loader;
				string text2;
				if (assetBundleLoader3 == null)
				{
					text2 = (("-" == null) ? null : "-");
				}
				else
				{
					text2 = assetBundleLoader3.AssetBundleLoadState.ToString();
					if (text2 == null)
					{
						text2 = null;
					}
				}
				array[3] = text2;
				global::CP.LogUtility.LogError(string.Format("MovieManager.LoadReadyAssetBundle : ロード失敗 ab={0}, loaderNull={1}, resourceState={2}, bundleState={3}", array));
				result = null;
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> NextPreLoadFromBuildData(string assetBundleName, global::Sekai.AssetBundleLoader loader, MovieBundleBuildData buildData, global::UnityEngine.GameObject gameObject, global::UnityEngine.Shader shader = null)
		{
			MovieLoadResult result;
			if (!(buildData == null))
			{
				MovieData movieData = await Copy(assetBundleName, buildData, loader);
				if (!(gameObject == null))
				{
					global::System.Collections.Generic.Dictionary<string, global::Sekai.Movie.MovieController> dictionary = movieControllers;
					dictionary.Add(assetBundleName, new MovieController(assetBundleName, gameObject, movieData, shader));
					result = MovieLoadResult.Success;
				}
				else
				{
					result = MovieLoadResult.Aborted;
				}
			}
			else
			{
				result = MovieLoadResult.Failed;
			}
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> Prefetch(string assetBundleName)
		{
			bool result;
			if (!IsMoviePreloaded(assetBundleName) && !prefetchedMovieBundles.Contains(assetBundleName))
			{
				global::Cysharp.Threading.Tasks.UniTask<bool> uniTask;
				if (prefetchTasks.TryGetValue(assetBundleName, out var value))
				{
					uniTask = value;
				}
				else
				{
					global::Cysharp.Threading.Tasks.UniTask<bool> uniTask2 = PrefetchInternal(assetBundleName).Preserve();
					prefetchTasks[assetBundleName] = uniTask2;
					uniTask = uniTask2;
				}
				result = await uniTask;
				prefetchTasks.Remove(assetBundleName);
			}
			else
			{
				result = true;
			}
			return result;
		}

		/// <summary>SekaiMV: the bundle's film as a file, for a player of its own (MVMovieView, which deletes it); null when there is none.</summary>
		public async global::Cysharp.Threading.Tasks.UniTask<string> ExtractAsync(string assetBundleName)
		{
			global::Sekai.AssetBundleLoader loader = await LoadReadyAssetBundle(assetBundleName);
			try
			{
				MovieBundleBuildData buildData = loader?.LoadResource<MovieBundleBuildData>("MovieBundleBuildData");
				return buildData == null ? null : (await Copy(assetBundleName, buildData, loader)).FilePathDatas.FirstOrDefault();
			}
			finally
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> PrefetchInternal(string assetBundleName)
		{
			bool result;
			try
			{
				global::Sekai.AssetBundleLoader assetBundleLoader = await LoadReadyAssetBundle(assetBundleName);
				if (assetBundleLoader != null)
				{
					MovieBundleBuildData movieBundleBuildData = assetBundleLoader.LoadResource<MovieBundleBuildData>("MovieBundleBuildData");
					if (!(movieBundleBuildData == null))
					{
						await Copy(assetBundleName, movieBundleBuildData, assetBundleLoader);
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
						prefetchedMovieBundles.Add(assetBundleName);
						result = true;
						return result;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
				}
			}
			catch (global::System.Exception)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
			}
			result = false;
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieData> Copy(string key, MovieBundleBuildData buildData, global::Sekai.AssetBundleLoader loader)
		{
			string outputFilePath = string.Empty;
			MovieData movieData = new MovieData();
			MovieBundleBuildData movieBundleBuildData = buildData;
			if (movieBundleBuildData.MovieBundleDatas != null)
			{
				int index = 0;
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.Movie.MovieBundleData> movieBundleDatas = movieBundleBuildData.MovieBundleDatas;
					if (num >= movieBundleDatas.Count)
					{
						break;
					}
					MovieBundleData movieBundleData = movieBundleDatas[num];
					if (index == 0)
					{
						outputFilePath = movie_data_storage_path + "/" + key + "/" + movieBundleData.UsmFileName;
						string path = outputFilePath;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
						if (!global::System.IO.Directory.Exists(global::System.IO.Path.GetDirectoryName(path)))
						{
							string path2 = outputFilePath;
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
							global::System.IO.Directory.CreateDirectory(global::System.IO.Path.GetDirectoryName(path2));
						}
						movieData.FilePathDatas.Add(outputFilePath);
					}
					if (this is null)
					{
						throw new global::System.NullReferenceException();
					}
					await this.Save(index, buildData.Totalbyte, movieBundleData.UsmFileName, outputFilePath, loader);
					int num2 = index;
					movieBundleBuildData = buildData;
					index = num2 + 1;
					num = num2 + 1;
				}
			}
			return movieData;
		}

		private async global::Cysharp.Threading.Tasks.UniTask Save(int index, long totalbyte, string usmFileName, string outputFilePath, global::Sekai.AssetBundleLoader loader)
		{
			// ReSekai: the name is out of the bundle, which can come from any address: it stays in the film's folder.
			if (!global::ReSekai.ReSekaiPaths.IsSafe(usmFileName)) throw new global::System.IO.InvalidDataException("MovieManager.Save: " + usmFileName);
			if (global::System.IO.File.Exists(outputFilePath))
			{
				if (new global::System.IO.FileInfo(outputFilePath).Length == totalbyte)
				{
					return;
				}
				if (index == 0)
				{
					global::System.IO.File.Delete(outputFilePath);
				}
			}
			global::UnityEngine.TextAsset textAsset = loader.LoadResource<global::UnityEngine.TextAsset>(usmFileName);
			bool flag = textAsset == null;
			if (!flag)
			{
				byte[] bytes = ((!flag) ? textAsset : null).bytes;
				using (global::System.IO.FileStream fileStream = new global::System.IO.FileStream(outputFilePath, global::System.IO.FileMode.Append, global::System.IO.FileAccess.Write))
				{
					fileStream.Write(bytes, 0, bytes.Length);
				}
				await global::System.Threading.Tasks.Task.CompletedTask;
				return;
			}
			throw new global::System.IO.InvalidDataException("MovieManager.Save : USMファイルがアセットバンドル内に存在しません。 usmFileName : " + usmFileName + ", outputFilePath : " + outputFilePath);
		}

		private async global::Cysharp.Threading.Tasks.UniTask Dispose()
		{
			if (movieControllers.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Movie.MovieController>> list = movieControllers.ToList();
			int i = 0;
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Movie.MovieController>> list2 = list;
				if (num >= list2.Count)
				{
					break;
				}
				MovieController movie = list2[num].Value;
				MovieController movieController = movie;
				movieController.MoviePlayerState.IsPlaying = false;
				await movieController.MoviePlayer.Stop();
				movie.MoviePlayer.Dispose();
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
			movieControllers.Clear();
		}

		public async void OnApplicationQuit()
		{
			await Dispose();
		}
	}
}
