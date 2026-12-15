using System;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.Extensions;

namespace Sekai.Service
{
	public class DeckEditDataService : ServiceBase
	{
		private bool _isInterruption;

		private global::System.Action _onSuccessSaveDeck;

		public bool IsValidRequest(global::Sekai.PutUserDeckRequest userDeckRequest)
		{
			if (userDeckRequest.userDeckUpdates.IsNullOrEmpty())
			{
				if (!userDeckRequest.userWorldBloomSupportDeckUpdates.IsNullOrEmpty())
				{
					return true;
				}
				return ((int?)userDeckRequest.mainDeckId).HasValue;
			}
			return true;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> PutDeckAPI(global::Sekai.PutUserDeckRequest userDeckRequest, global::System.Action onSuccessSaveDeck = null)
		{
			status = Status.None;
			_isInterruption = false;
			_onSuccessSaveDeck = onSuccessSaveDeck;
			// SekaiMV: no server. The game posts the request and finishes in OnFinishDeckAPI; the local decks answer here
			// (without this the wait below never ends and the deck screens cannot be left).
			global::Sekai.MVPlayer.MVDecks.Answer(userDeckRequest);
			status = Status.Success;
			onSuccessSaveDeck?.Invoke();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
			{
				bool isInterruption = _isInterruption;
				Status status = base.status;
				return isInterruption ? (status == Status.Error) : (status == Status.Success);
			});
			global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = default;
			_ = asyncUniTaskMethodBuilder;
			return status == Status.Success;
		}

		

		private void OnFinishDeckAPI(global::Sekai.APICore<global::Sekai.PutUserDeckRequest, global::Sekai.UserDeckResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::System.Action onSuccessSaveDeck = _onSuccessSaveDeck;
				status = Status.Success;
				onSuccessSaveDeck?.Invoke();
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		private void OnInterruption()
		{
			_isInterruption = true;
		}
	}
}
