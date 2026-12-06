using System;
using System.Threading.Tasks;
using CP;

namespace Sekai
{
	public static class NGWordChecker
	{
		public static bool CheckNGWords(string str)
		{
			return CheckNgWordsByConcurrent(str);
		}

		private static bool CheckNgWordsByConcurrent(string str)
		{
			string[] nGWordsArray = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetNGWordsArray();
			if (nGWordsArray != null)
			{
				if (nGWordsArray.Length == 0)
				{
					global::CP.LogUtility.LogError("NGワード配列がnullです");
					return false;
				}
				bool isNg = false;
				if (global::ReSekai.ReSekaiWeb.Active)
				{
					// ReSekai web: no worker threads on the page.
					foreach (string ngWord in nGWordsArray)
					{
						if (str.Contains(ngWord)) return true;
					}
					return false;
				}
				global::System.Threading.Tasks.ParallelLoopResult parallelLoopResult = global::System.Threading.Tasks.Parallel.ForEach(nGWordsArray, (string ngWord, global::System.Threading.Tasks.ParallelLoopState state) =>
				{
					if (str.Contains(ngWord))
					{
						isNg = true;
						state.Stop();
					}
				});
				return isNg;
			}
			global::CP.LogUtility.LogError("NGワード配列がnullです");
			return false;
		}

		public static void ShowNGWordSubWindow(global::System.Action onClickOk = null)
		{
			string messageBody = WordingManager.Get("MSG_NG_WORD");
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(messageBody, onClickOk);
		}

		public static string ChangeNGWords(string str)
		{
			string[] nGWordsArray = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetNGWordsArray();
			string text;
			if (nGWordsArray != null)
			{
				int num = nGWordsArray.Length;
				if (num < 1)
				{
					text = str;
				}
				else
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					text = str;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (text == null)
						{
							throw new global::System.NullReferenceException();
						}
						text = text.Replace(nGWordsArray[(nint)num2], "***");
						int num4 = nGWordsArray.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError("NGワードがNULLです");
				text = str;
			}
			return text;
		}
	}
}
