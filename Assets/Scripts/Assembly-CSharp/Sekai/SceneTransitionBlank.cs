using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Core;
using Sekai.Core.Rendering;

using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class SceneTransitionBlank : SceneEntryPoint
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CToInGame_003Ed__7 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public SceneTransitionBlank _003C_003E4__this;

			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CToInGame_003Ed__7(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				bool result;
				int num2;
				if (num != 2)
				{
					if (num != 1)
					{
						if (num != 0)
						{
							result = false;
							return result;
						}
						SceneTransitionBlank sceneTransitionBlank = _003C_003E4__this;
						_003C_003E1__state = -1;
						global::Sekai.Utility.DisplayUtility.ActivateFixedScreenOrientation(enable: true);
						sceneTransitionBlank.CleanUpMemory();
						global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(sceneTransitionBlank.loadingIndicatorPrefab.gameObject);
						global::Sekai.Core.ShaderPreloader.SetupLoadingStatus(global::Sekai.Core.ShaderPreloader.PreloadStatus.WaitLoading);
						global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene);
					}
					else
					{
						_003C_003E1__state = -1;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == SceneManager.Scene.Core)
					{
						global::CP.SystemUtility.DelayInboke(1, () =>
						{
							global::Sekai.Core.ShaderPreloader.PreloadShadersInLive().Forget();
						});
						num2 = 2;
					}
					else
					{
						num2 = 1;
					}
					_003C_003E2__current = null;
					result = true;
				}
				else
				{
					num2 = -1;
					result = false;
				}
				_003C_003E1__state = num2;
				return result;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		[global::UnityEngine.SerializeField]
		private SceneTransitionLoadingIndicator loadingIndicatorPrefab;

		protected override void Start()
		{
			SceneManager.Scene nextScene = global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene;
			if ((uint)nextScene <= 9u)
			{
				global::System.Collections.IEnumerator routine;
				switch (nextScene)
				{
				case SceneManager.Scene.MusicScoreMaker:
					ToMusicScoreMaker().Forget();
					return;
				case SceneManager.Scene.Mysekai:
					routine = ToMysekai();
					goto IL_011c;
				case SceneManager.Scene.VirtualLiveLobby:
				case SceneManager.Scene.SuperVirtualLiveLobby:
					routine = ToVirtualLiveLobby();
					goto IL_011c;
				case SceneManager.Scene.Core:
					routine = ToInGame();
					goto IL_011c;
				case SceneManager.Scene.VRMode:
					routine = ToVRMode();
					goto IL_011c;
				case SceneManager.Scene.OutGame:
					routine = ToOutGame();
					goto IL_011c;
				default:
					routine = ToTitle();
					goto IL_011c;
				case SceneManager.Scene.TransitionBlank:
				case SceneManager.Scene.Splash:
					break;
					IL_011c:
					StartCoroutine(routine);
					return;
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene);
		}

		private void CleanUpMemory()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundleAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ClearUnloadIgnoreSoundBundle();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.ClearBundleElementCacheAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.ForceDisposeAll(global::System.Array.Empty<string>());
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CleanUpMemory();
			global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.DisposeSnippetCache();
			global::UnityEngine.AsyncOperation asyncOperation = global::UnityEngine.Resources.UnloadUnusedAssets();
			global::CP.ExpandableCacheBase.CleanupAll();
			global::Sekai.Core.Rendering.RenderConfig.DestroySekaiRenderers(requireDisposeUIBlurTexHandle: true);
			ForceGC();
			global::CP.SystemUtility.GCCollect();
		}

		private void ForceGC()
		{
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: true, compacting: true);
			global::System.GC.WaitForPendingFinalizers();
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: true, compacting: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask CleanUpMemoryAsync()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundleAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ClearUnloadIgnoreSoundBundle();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.ClearBundleElementCacheAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.ForceDisposeAll(global::System.Array.Empty<string>());
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CleanUpMemory();
			global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.DisposeSnippetCache();
			await global::UnityEngine.Resources.UnloadUnusedAssets().ToUniTask();
			global::CP.ExpandableCacheBase.CleanupAll();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.Core.Rendering.RenderConfig).TypeHandle);
			global::Sekai.Core.Rendering.RenderConfig.DestroySekaiRenderers(requireDisposeUIBlurTexHandle: true);
			await ForceGCAsync();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ForceGCAsync()
		{
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: true, compacting: true);
			if (!global::ReSekai.ReSekaiWeb.Active)
			{
				// ReSekai web: a page has no thread pool (the task would never finish).
				await global::Cysharp.Threading.Tasks.UniTask.RunOnThreadPool(global::System.GC.WaitForPendingFinalizers);
			}
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: true, compacting: true);
		}

		private global::System.Collections.IEnumerator ToVRMode()
		{
			SceneTransitionBlank sceneTransitionBlank = this;
			sceneTransitionBlank.CleanUpMemory();
			sceneTransitionBlank.CleanUpMemory();
			global::Sekai.Core.ShaderPreloader.SetupLoadingStatus(global::Sekai.Core.ShaderPreloader.PreloadStatus.WaitLoading);
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene);
			while (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != SceneManager.Scene.Core)
			{
				yield return null;
			}
			global::CP.SystemUtility.DelayInboke(1, () =>
			{
				global::Sekai.Core.ShaderPreloader.PreloadShadersInLive().Forget();
			});
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CToInGame_003Ed__7))]
		private global::System.Collections.IEnumerator ToInGame()
		{
			//yield-return decompiler failed: Unable to find new state assignment for yield return
			_003CToInGame_003Ed__7 obj = new _003CToInGame_003Ed__7(0);
			obj._003C_003E4__this = this;
			return obj;
		}

		private global::System.Collections.IEnumerator ToOutGame()
		{
			SceneTransitionBlank sceneTransitionBlank = this;
			global::Sekai.Utility.DisplayUtility.LoadScreenOrientation();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.PrevScene == SceneManager.Scene.Mysekai)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.LoadCachedMasterData();
			}
			sceneTransitionBlank.CleanUpMemory();
			
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene);
			yield return null;
		}

		private global::System.Collections.IEnumerator ToVirtualLiveLobby()
		{
			CleanUpMemory();
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene);
			yield return null;
		}

		private global::System.Collections.IEnumerator ToTitle()
		{
			CleanUpMemory();
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene);
			yield return null;
		}

		private global::System.Collections.IEnumerator ToMysekai()
		{
			SceneTransitionBlank sceneTransitionBlank = this;
			if (sceneTransitionBlank is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DeleteCacheGameObjectAll();
			sceneTransitionBlank.CleanUpMemory();
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene);
			yield return null;
		}

		private void ForceLoadAggregatablesPluginIfNeeded()
		{
		}

		private async global::Cysharp.Threading.Tasks.UniTask ToMusicScoreMaker()
		{
			await CleanUpMemoryAsync();
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene);
		}
	}
}
