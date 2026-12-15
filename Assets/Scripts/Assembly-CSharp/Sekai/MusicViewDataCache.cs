using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class MusicViewDataCache
	{
		public enum Status
		{
			Ready,
			Executing
		}

		private const float TIMEOUT = 3f;

		private const int ASYNC_CREATE_COUNT = 10;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> allMusicViewData;

		private global::System.Threading.CancellationTokenSource cts;

		private Status CurrentStatus { get; set; }

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> CacheData => allMusicViewData;

		/// <summary>SekaiMV: the asynchronous build is still running (MVLaunch waits for it before pushing the MV list).</summary>
		public bool IsBuilding => CurrentStatus == Status.Executing;

		private void Cancel()
		{
			cts?.Cancel();
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateCacheAsync()
		{
			// SekaiMV: the build that owns the cache settles it in finally; WaitForCacheComplete may have taken over meanwhile.
			global::System.Threading.CancellationTokenSource mine = null;
			try
			{
				if (CurrentStatus == Status.Executing)
				{
					cts?.Cancel();
					if (await WaitForCacheCompleteAsync())
					{
						return;
					}
				}
				if (allMusicViewData != null)
				{
					Dispose();
				}
				CurrentStatus = Status.Executing;
				cts = mine = new global::System.Threading.CancellationTokenSource();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> masterMusicAllMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap();
				allMusicViewData = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase>(masterMusicAllMap.Values.Count);
				ApplicationLocalSettings localSettings = ApplicationLocalSettings.LoadFromStorage();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>.KeyCollection.Enumerator enumerator = masterMusicAllMap.Keys.GetEnumerator();
				try
				{
					while (true)
					{
						IL_02ee:
						int num = 11;
						while (enumerator.MoveNext())
						{
							global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> dictionary = masterMusicAllMap;
							int current = ((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>.KeyCollection.Enumerator)enumerator).Current;
							allMusicViewData.Add(current, new MusicViewDataBase(new MasterMusicAllModel(dictionary[current]), localSettings.DefaultMusicType));
							if (num != 1)
							{
								num += -1;
								continue;
							}
							await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cts.Token);
							goto IL_02ee;
						}
						break;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 16 : 15) != 15)
				{
					global::CP.LogUtility.LogException(ex);
				}
			}
			finally
			{
				// SekaiMV: only the build that still owns the cache resets it. A build that was cancelled and replaced (by
				// WaitForCacheComplete, or by a call that waited for it) must not dispose the newer token or end its status.
				if (cts == mine)
				{
					cts?.Dispose();
					cts = null;
					CurrentStatus = Status.Ready;
				}
				else
				{
					mine?.Dispose();
				}
			}
		}

		private void CreateCache()
		{
			try
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> masterMusicAllMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap();
				allMusicViewData = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase>(masterMusicAllMap.Values.Count);
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				foreach (int key in masterMusicAllMap.Keys)
				{
					allMusicViewData.Add(key, new MusicViewDataBase(new MasterMusicAllModel(masterMusicAllMap[key]), applicationLocalSettings.DefaultMusicType));
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void UpdateTypes(MusicPlayType playType, LiveType liveType, DefaultMusicType defaultMusicType)
		{
			if (allMusicViewData.Values.Count < 1)
			{
				return;
			}
			if (allMusicViewData.Values.First().DefaultMusicType == defaultMusicType)
			{
				foreach (MusicViewDataBase value in allMusicViewData.Values)
				{
					value.UpdateTypes(playType, liveType);
				}
				return;
			}
			foreach (MusicViewDataBase value2 in allMusicViewData.Values)
			{
				value2.UpdateTypes(playType, liveType, defaultMusicType);
			}
		}

		public void WaitForCacheComplete()
		{
			// SekaiMV: the game spun here for up to 3 s, but on the main thread the asynchronous build (which yields to the
			// next frame) can never finish while it spins, so every wait timed out and froze the window (NAT-1). Stop that
			// build and make the cache at once instead; the result is the same cache the timeout made.
			if (CurrentStatus != Status.Executing)
			{
				return;
			}
			global::UnityEngine.Debug.Log("[SekaiMV] MusicViewDataCache: still building when needed, made at once");
			global::System.Threading.CancellationTokenSource running = cts;
			running?.Cancel();
			cts = null;
			CreateCache();
			CurrentStatus = Status.Ready;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> WaitForCacheCompleteAsync()
		{
			float start = global::UnityEngine.Time.realtimeSinceStartup;
			Status status;
			while (true)
			{
				status = CurrentStatus;
				if (status != Status.Executing)
				{
					break;
				}
				if (global::UnityEngine.Time.realtimeSinceStartup - start > 3f)
				{
					global::UnityEngine.Debug.LogError("MusicViewDataCache.WaitForCacheComplete: Timeout");
					CreateCache();
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			return status == Status.Executing;
		}

		public void Dispose()
		{
			cts?.Cancel();
			allMusicViewData?.Clear();
			allMusicViewData = null;
		}
	}
}
