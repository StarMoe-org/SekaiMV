using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Core.Live;
using Sekai.Extensions;
using Sekai.Live;

using Sekai.Mysekai;
using Sekai.Service;

namespace Sekai
{
	public static class MusicUtility
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.Live.NoteBase, bool> _003C_003E9__35_1;

			public static global::System.Func<global::Sekai.Live.NoteBase, global::System.Collections.Generic.IEnumerable<global::Sekai.Live.NoteBase>> _003C_003E9__35_0;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, bool> _003C_003E9__52_0;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, bool> _003C_003E9__52_1;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, int> _003C_003E9__52_2;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, bool> _003C_003E9__52_3;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, bool> _003C_003E9__52_4;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, int> _003C_003E9__52_5;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, bool> _003C_003E9__53_2;

			public static global::System.Func<global::Sekai.MasterMusicVocalCharacterModel, int> _003C_003E9__57_0;

			public static global::System.Comparison<global::Sekai.MasterMusicVideoCharacter> _003C_003E9__92_0;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase>, bool> _003C_003E9__101_0;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase>, int> _003C_003E9__101_1;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase>, global::Sekai.MusicViewDataBase> _003C_003E9__101_2;

			public static global::System.Func<global::Sekai.MasterMusicTag, int> _003C_003E9__111_1;

			public static global::System.Func<global::Sekai.MasterMusicVocal, int> _003C_003E9__113_0;

			public static global::System.Func<global::Sekai.MasterMusicTag, int> _003C_003E9__113_2;

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory, bool> _003C_003E9__114_0;

			public static global::System.Func<global::Sekai.MusicItemData, bool> _003C_003E9__122_0;

			public static global::System.Func<global::Sekai.MusicItemData, int> _003C_003E9__122_1;

			public static global::System.Func<global::Sekai.MusicItemData, bool> _003C_003E9__122_2;

			public static global::System.Func<global::Sekai.MusicItemData, global::System.DateTime> _003C_003E9__122_3;

			public static global::System.Func<global::Sekai.MusicItemData, bool> _003C_003E9__122_4;

			public static global::System.Func<global::Sekai.MusicItemData, string> _003C_003E9__122_5;

			public static global::System.Func<global::Sekai.MusicItemData, int> _003C_003E9__122_6;

			public static global::System.Func<global::Sekai.MusicItemData, bool> _003C_003E9__122_8;

			public static global::System.Func<global::Sekai.MusicItemData, bool> _003C_003E9__122_10;

			public static global::System.Func<global::Sekai.MusicItemData, int> _003C_003E9__122_12;

			public static global::System.Func<global::Sekai.MusicItemData, bool> _003C_003E9__124_0;

			public static global::System.Func<global::Sekai.MusicItemData, int> _003C_003E9__124_1;

			public static global::System.Func<global::Sekai.MusicItemData, bool> _003C_003E9__124_2;

			public static global::System.Func<global::Sekai.MusicItemData, global::System.DateTime> _003C_003E9__124_3;

			public static global::System.Func<global::Sekai.MusicItemData, bool> _003C_003E9__124_4;

			public static global::System.Func<global::Sekai.MusicItemData, string> _003C_003E9__124_5;

			public static global::System.Func<global::Sekai.MusicItemData, int> _003C_003E9__124_6;

			public static global::System.Func<global::Sekai.MasterMusicDifficultyModel, global::Sekai.MusicDifficulty> _003C_003E9__125_0;

			public static global::System.Func<global::Sekai.MasterMusicDifficultyModel, bool> _003C_003E9__125_1;

			internal global::System.Collections.Generic.IEnumerable<global::Sekai.Live.NoteBase> _003CGetTechnicalScoreRankStr_003Eb__35_0(global::Sekai.Live.NoteBase x)
			{
				return x.NoteList.Where((global::Sekai.Live.NoteBase y) => y.HasJudgment);
			}

			internal bool _003CGetTechnicalScoreRankStr_003Eb__35_1(global::Sekai.Live.NoteBase y)
			{
				return y.HasJudgment;
			}

			internal bool _003CGetMasterMusicVocal_003Eb__52_0(MasterMusicVocalModel x)
			{
				return x.MusicVocalType != MusicVocalType.another_vocal;
			}

			internal bool _003CGetMasterMusicVocal_003Eb__52_1(MasterMusicVocalModel x)
			{
				return x.MusicVocalType == MusicVocalType.sekai;
			}

			internal int _003CGetMasterMusicVocal_003Eb__52_2(MasterMusicVocalModel x)
			{
				return x.Seq;
			}

			internal bool _003CGetMasterMusicVocal_003Eb__52_3(MasterMusicVocalModel x)
			{
				MusicVocalType musicVocalType = x.MusicVocalType;
				return musicVocalType != MusicVocalType.another_vocal && musicVocalType != MusicVocalType.april_fool_2022;
			}

			internal bool _003CGetMasterMusicVocal_003Eb__52_4(MasterMusicVocalModel x)
			{
				MusicVocalType musicVocalType = x.MusicVocalType;
				return ((int)(musicVocalType & MusicVocalType.sekai) | (int)((uint)musicVocalType >> 2 << 2)) == 0;
			}

			internal int _003CGetMasterMusicVocal_003Eb__52_5(MasterMusicVocalModel x)
			{
				return x.Seq;
			}

			internal bool _003CGetMasterMusicVocal_003Eb__53_2(MasterMusicVocalModel i)
			{
				return i.MusicVocalType == MusicVocalType.original_song;
			}

			internal int _003CGetVocalInfoStr_003Eb__57_0(MasterMusicVocalCharacterModel x)
			{
				return x.Seq;
			}

			internal int _003CTryGetMusicVideoCharactersFrom_003Eb__92_0(MasterMusicVideoCharacter a, MasterMusicVideoCharacter b)
			{
				return a.dancePriority - b.dancePriority;
			}

			internal bool _003CGetMusicIds_003Eb__101_0(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> x)
			{
				return !x.Value.MasterMusicAll.IsLimitedTimeMusic;
			}

			internal int _003CGetMusicIds_003Eb__101_1(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> x)
			{
				return x.Key;
			}

			internal MusicViewDataBase _003CGetMusicIds_003Eb__101_2(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> x)
			{
				return x.Value;
			}

			internal int _003CCreateLimitedMusic_003Eb__111_1(MasterMusicTag musicTag)
			{
				return musicTag.musicId;
			}

			internal int _003CCreateSpecialSeasonMusicIds_003Eb__113_0(MasterMusicVocal musicVocal)
			{
				return musicVocal.musicId;
			}

			internal int _003CCreateSpecialSeasonMusicIds_003Eb__113_2(MasterMusicTag musicTag)
			{
				return musicTag.musicId;
			}

			internal bool _003CAssortUseCategoryMusic_003Eb__114_0(global::Sekai.ApiData.MasterMysekaiMusicRecordCategory category)
			{
				return category.mysekaiMusicTrackType == "music_sound_track";
			}

			internal bool _003CSortMusicItemDataList_003Eb__122_0(MusicItemData data)
			{
				return data.IsReleasedMusic;
			}

			internal int _003CSortMusicItemDataList_003Eb__122_1(MusicItemData data)
			{
				return data.MusicData.seq;
			}

			internal bool _003CSortMusicItemDataList_003Eb__122_2(MusicItemData data)
			{
				return data.IsReleasedMusic;
			}

			internal global::System.DateTime _003CSortMusicItemDataList_003Eb__122_3(MusicItemData data)
			{
				return data.PublishTime;
			}

			internal bool _003CSortMusicItemDataList_003Eb__122_4(MusicItemData data)
			{
				return data.IsReleasedMusic;
			}

			internal string _003CSortMusicItemDataList_003Eb__122_5(MusicItemData data)
			{
				return data.MusicData.pronunciation;
			}

			internal int _003CSortMusicItemDataList_003Eb__122_6(MusicItemData x)
			{
				return x.MusicData.seq;
			}

			internal bool _003CSortMusicItemDataList_003Eb__122_8(MusicItemData data)
			{
				return data.IsReleasedMusic;
			}

			internal bool _003CSortMusicItemDataList_003Eb__122_10(MusicItemData data)
			{
				return data.IsReleasedMusic;
			}

			internal int _003CSortMusicItemDataList_003Eb__122_12(MusicItemData x)
			{
				return x.MusicData.seq;
			}

			internal bool _003CSortMusicItemDataList_003Eb__124_0(MusicItemData data)
			{
				return data.IsReleasedMusic;
			}

			internal int _003CSortMusicItemDataList_003Eb__124_1(MusicItemData data)
			{
				return data.MusicData.seq;
			}

			internal bool _003CSortMusicItemDataList_003Eb__124_2(MusicItemData data)
			{
				return data.IsReleasedMusic;
			}

			internal global::System.DateTime _003CSortMusicItemDataList_003Eb__124_3(MusicItemData data)
			{
				return data.PublishTime;
			}

			internal bool _003CSortMusicItemDataList_003Eb__124_4(MusicItemData data)
			{
				return data.IsReleasedMusic;
			}

			internal string _003CSortMusicItemDataList_003Eb__124_5(MusicItemData data)
			{
				return data.MusicData.pronunciation;
			}

			internal int _003CSortMusicItemDataList_003Eb__124_6(MusicItemData x)
			{
				return x.MusicData.seq;
			}

			internal MusicDifficulty _003CGetPlayLevelScore_003Eb__125_0(MasterMusicDifficultyModel x)
			{
				return x.MusicDifficulty;
			}

			internal bool _003CGetPlayLevelScore_003Eb__125_1(MasterMusicDifficultyModel x)
			{
				return x.MusicDifficulty > MusicDifficulty.hard;
			}
		}

		public const string SCORE_RANK_D_STR = "D";

		public const string SCORE_RANK_C_STR = "C";

		public const string SCORE_RANK_B_STR = "B";

		public const string SCORE_RANK_A_STR = "A";

		public const string SCORE_RANK_S_STR = "S";

		public const string DIFFICULTY_NONE_STR = "NONE";

		public const string DIFFICULTY_EASY_STR = "EASY";

		public const string DIFFICULTY_NORMAL_STR = "NORMAL";

		public const string DIFFICULTY_HARD_STR = "HARD";

		public const string DIFFICULTY_EXPERT_STR = "EXPERT";

		public const string DIFFICULTY_MASTER_STR = "MASTER";

		public const string DIFFICULTY_APPEND_STR = "APPEND";

		public const int SCORE_RANK_UNKNOWN_INT = 0;

		public const int SCORE_RANK_D_INT = 1;

		public const int SCORE_RANK_C_INT = 2;

		public const int SCORE_RANK_B_INT = 3;

		public const int SCORE_RANK_A_INT = 4;

		public const int SCORE_RANK_S_INT = 5;

		private static int[] existOriginalJacketIds;

		public static readonly int MAX_MYLIST_COUNT;

		public const string COLLABO_MUSIC_OUT_OF_TERM_ERROR_DIALOG_NAME = "CollaboMusicOutOfTermErrorDialog";

		private static readonly global::System.Collections.Generic.List<global::Sekai.CategoryTabType> MyListCategoryTypeList;

		public static int MusicDifficultySize()
		{
			global::System.Array values = global::System.Enum.GetValues(typeof(MusicDifficulty));
			if (values == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(values is MusicDifficulty[]))
			{
				throw new global::System.InvalidCastException();
			}
			if (!(values is MusicDifficulty[] array2))
			{
				throw new global::System.InvalidCastException();
			}
			return array2.Length;
		}

		public static int GetDisplayIndexByMusicDifficulty(MusicDifficulty difficulty)
		{
			return (int)(difficulty + -1);
		}

		public static MusicDifficulty GetMusicDifficultyByDisplayIndex(int index)
		{
			return (MusicDifficulty)(index + 1);
		}

		static MusicUtility()
		{
			existOriginalJacketIds = null;
			MAX_MYLIST_COUNT = 5;
			MyListCategoryTypeList = new global::System.Collections.Generic.List<global::Sekai.CategoryTabType>
			{
				CategoryTabType.MY_LIST_1,
				CategoryTabType.MY_LIST_2,
				CategoryTabType.MY_LIST_3,
				CategoryTabType.MY_LIST_4,
				CategoryTabType.MY_LIST_5,
				CategoryTabType.ADD_MY_LIST
			};
			string[] array = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("special_jacket_music_ids").Split(',');
			existOriginalJacketIds = new int[array.Length];
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				bool flag = int.TryParse(array[(nint)num], out var result);
				existOriginalJacketIds[(nint)num] = (flag ? result : 0);
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		public static string GetClearStatusSpriteName(string playResult, bool allPerfectFlag, bool fullComboFlag)
		{
			if (playResult == "not_clear")
			{
				return "icon_notClear";
			}
			if (playResult == "clear")
			{
				return allPerfectFlag ? "icon_allPerfect" : ((!fullComboFlag) ? "icon_clear" : "icon_fullCombo");
			}
			return string.Empty;
		}

		public static MusicClearStatus GetClearStatus(MasterMusicAllModel musicAllModel, MusicDifficulty musicDifficulty)
		{
			MasterMusicAllModel masterMusicAllModel = musicAllModel;
			MusicDifficulty musicDifficulty2 = musicDifficulty;
			if (masterMusicAllModel.ExistDifficulty(musicDifficulty))
			{
				UserMusicResult[] array = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusicResults.Where((UserMusicResult i) =>
				{
					MasterMusicAllModel masterMusicAllModel2 = musicAllModel;
					return i.musicId == masterMusicAllModel2.Id && i.MusicDifficulty == musicDifficulty2;
				}).ToArray();
				if (array.IsNullOrEmpty())
				{
					return MusicClearStatus.NotClear;
				}
				return GetBetterClearStatus(global::System.Linq.Enumerable.Select(array, GetClearStatusInt).ToArray());
			}
			return MusicClearStatus.Undefined;
		}

		public static MusicClearStatus GetClearStatusFromPlayResult(string playResult)
		{
			switch (playResult)
			{
			case "full_perfect":
				return MusicClearStatus.AllPerfect;
			case "full_combo":
				return MusicClearStatus.FullCombo;
			case "clear":
				return MusicClearStatus.Clear;
			default:
			{
				bool flag = playResult == "not_clear";
				return MusicClearStatus.NotClear;
			}
			}
		}

		public static int GetClearStatusInt(UserMusicResult userMusicResult)
		{
			if (userMusicResult.fullPerfectFlg)
			{
				return 4;
			}
			if (userMusicResult.fullComboFlg)
			{
				return 3;
			}
			if (userMusicResult.playResult == "not_clear")
			{
				return 1;
			}
			return (userMusicResult.playResult == "clear") ? 2 : 0;
		}

		public static MusicClearStatus GetBetterClearStatus(params int[] clearStatuses)
		{
			return (MusicClearStatus)GetBetterClearStatusInt(clearStatuses);
		}

		public static int GetBetterClearStatusInt(params int[] clearStatuses)
		{
			int num = clearStatuses.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				int num4 = 1;
				int num5;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num5 = clearStatuses[(nint)num3];
					if (((num5 <= num4) ? num4 : num5) == 4)
					{
						return (num5 <= num4) ? num4 : num5;
					}
					if (num == num2 + 1)
					{
						break;
					}
					int num6 = num2 + 1;
					ulong num7 = (uint)(num2 + 1);
					num4 = ((num5 <= num4) ? num4 : num5);
					num3 = (long)num7;
					num2 = num6;
				}
				return (num5 <= num4) ? num4 : num5;
			}
			return 1;
		}

		public static string GetScoreRankStr(int score, int playLevel, string liveType)
		{
			return GetScoreRankStr(score, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPlayLevelScore(playLevel, liveType));
		}

		public static string GetScoreRankStr(int score, MasterPlayLevelScore masterPlayLevelScore)
		{
			if (masterPlayLevelScore != null)
			{
				if (masterPlayLevelScore.s > score)
				{
					if (masterPlayLevelScore.a > score)
					{
						if (masterPlayLevelScore.b > score)
						{
							return (masterPlayLevelScore.c <= score) ? "C" : "D";
						}
						return "B";
					}
					return "A";
				}
				return "S";
			}
			global::CP.LogUtility.LogError("Not Found Master Play Level Score");
			return string.Empty;
		}

		public static ScoreRank ScoreRankStrToEnum(string scoreRankStr)
		{
			int result;
			switch (scoreRankStr)
			{
			case "D":
				return ScoreRank.D;
			case "C":
				return ScoreRank.C;
			case "B":
				return ScoreRank.B;
			case "A":
				return ScoreRank.A;
			case "S":
				result = 0;
				break;
			default:
				result = 4;
				break;
			}
			return (ScoreRank)result;
		}

		public static string GetTechnicalScoreRankStr(int score, LiveBootDataBase liveBootData)
		{
			int num = global::Sekai.Live.MusicScoreFactory.Create(liveBootData).NoteArray.SelectMany((global::Sekai.Live.NoteBase x) => x.NoteList.Where((global::Sekai.Live.NoteBase y) => y.HasJudgment)).Count();
			MasterIngameNoteJudgeTechnicalScore technicalScore = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetTechnicalScore(global::Sekai.Live.NoteResult.Perfect);
			int score2 = technicalScore.score;
			{
				{
					{
						
					}
					return "B";
				}
				return "A";
			}
			return "S";
		}

		public static string GetScoreRankStr(ScoreRankType scoreRankType)
		{
			if ((uint)scoreRankType <= 4u)
			{
				switch (scoreRankType)
				{
				case ScoreRankType.rank_s:
					return "S";
				case ScoreRankType.rank_a:
					return "A";
				case ScoreRankType.rank_b:
					return "B";
				case ScoreRankType.rank_c:
					return "C";
				}
			}
			else
			{
				object[] array = new object[1];
				object obj = scoreRankType;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("不明なScoreRankTypeなのでrank_dとして扱いました scoreRankType.{0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("不明なScoreRankTypeなのでrank_dとして扱いました scoreRankType.{0}", array);
				}
			}
			return "D";
		}

		public static int GetScoreRankInt(int score, int playLevel, string liveType)
		{
			return GetScoreRankInt(score, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPlayLevelScore(playLevel, liveType));
		}

		public static int GetScoreRankInt(int score, MasterPlayLevelScore masterPlayLevelScore)
		{
			if (masterPlayLevelScore != null)
			{
				if (masterPlayLevelScore.s > score)
				{
					if (masterPlayLevelScore.a > score)
					{
						if (masterPlayLevelScore.b > score)
						{
							return (masterPlayLevelScore.c > score) ? 1 : 2;
						}
						return 3;
					}
					return 4;
				}
				return 5;
			}
			global::CP.LogUtility.LogError("Not Found Master Play Level Score");
			return 0;
		}

		public static bool HaveTags(MasterMusicTag[] masterMusicTags, MasterMusicAllModel masterMusic)
		{
			if (masterMusicTags.IsNullOrEmpty())
			{
				return false;
			}
			return global::System.Array.Exists(masterMusicTags, (MasterMusicTag t) =>
			{
				MasterMusicAllModel masterMusicAllModel = masterMusic;
				return t.musicId == masterMusicAllModel.Id;
			});
		}

		public static string GetDifficultyString(MusicDifficulty difficultyType)
		{
			if ((uint)difficultyType <= 6u)
			{
				switch (difficultyType)
				{
				case MusicDifficulty.append:
					return "APPEND";
				case MusicDifficulty.master:
					return "MASTER";
				case MusicDifficulty.expert:
					return "EXPERT";
				case MusicDifficulty.hard:
					return "HARD";
				case MusicDifficulty.normal:
					return "NORMAL";
				default:
					return "NONE";
				case MusicDifficulty.easy:
					break;
				}
			}
			else
			{
				object[] array = new object[1];
				object obj = difficultyType;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("定義外の楽曲難易度. difficultyType.{0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("定義外の楽曲難易度. difficultyType.{0}", array);
				}
			}
			return "EASY";
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public static UserMusicResult GetUserMusicResult(int musicId, string difficulty, string playType)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicResult(musicId, difficulty, playType);
		}

		public static bool CheckAnyUserMusicClear(int musicId, string difficulty)
		{
			UserMusicResult userMusicResult = GetUserMusicResult(musicId, difficulty, "solo");
			UserMusicResult userMusicResult2 = GetUserMusicResult(musicId, difficulty, "multi");
			UserMusicResult[] array = new UserMusicResult[2] { userMusicResult, null };
			if (userMusicResult2 != null)
			{
				array[1] = userMusicResult2;
				return CheckAnyUserMusicClear(array);
			}
			array[1] = userMusicResult2;
			return CheckAnyUserMusicClear(array);
		}

		public static bool CheckAnyUserMusicClear(params UserMusicResult[] results)
		{
			if (results != null)
			{
				int num = results.Length;
				if (num < 1)
				{
					return false;
				}
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					UserMusicResult userMusicResult = results[(nint)num2];
					if (userMusicResult != null)
					{
						if (userMusicResult.playType != "not_clear")
						{
							return true;
						}
						num3 = (uint)results.Length;
					}
					if (num2 + 1L >= (int)num3)
					{
						break;
					}
					num2++;
				}
				return false;
			}
			return false;
		}

		public static bool CheckAnyUserMusicFullCombo(int musicId, string difficulty)
		{
			UserMusicResult userMusicResult = GetUserMusicResult(musicId, difficulty, "solo");
			UserMusicResult userMusicResult2 = GetUserMusicResult(musicId, difficulty, "multi");
			UserMusicResult[] array = new UserMusicResult[2] { userMusicResult, null };
			if (userMusicResult2 != null)
			{
				array[1] = userMusicResult2;
				return CheckAnyUserMusicFullCombo(array);
			}
			array[1] = userMusicResult2;
			return CheckAnyUserMusicFullCombo(array);
		}

		public static bool CheckAnyUserMusicFullCombo(params UserMusicResult[] results)
		{
			if (results == null)
			{
				return false;
			}
			int num = results.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					UserMusicResult userMusicResult = results[(nint)num2];
					if (userMusicResult != null && userMusicResult.fullComboFlg)
					{
						return true;
					}
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
				return false;
			}
			return false;
		}

		public static bool CheckAnyUserMusicAllPerfect(int musicId, string difficulty)
		{
			UserMusicResult userMusicResult = GetUserMusicResult(musicId, difficulty, "solo");
			UserMusicResult userMusicResult2 = GetUserMusicResult(musicId, difficulty, "multi");
			UserMusicResult[] array = new UserMusicResult[2] { userMusicResult, null };
			if (userMusicResult2 != null)
			{
				array[1] = userMusicResult2;
				return CheckAnyUserMusicAllPerfect(array);
			}
			array[1] = userMusicResult2;
			return CheckAnyUserMusicAllPerfect(array);
		}

		public static bool CheckAnyUserMusicAllPerfect(params UserMusicResult[] results)
		{
			if (results == null)
			{
				return false;
			}
			int num = results.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					UserMusicResult userMusicResult = results[(nint)num2];
					if (userMusicResult != null && userMusicResult.fullPerfectFlg)
					{
						return true;
					}
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
				return false;
			}
			return false;
		}

		public static MasterMusicAll GetMasterMusicAllAt(int id)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(id);
		}

		public static MasterMusicDifficulty GetMasterMusicDifficulty(int musicId, MusicDifficulty musicDifficulty)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicDifficultyAll().Values.FirstOrDefault((MasterMusicDifficulty a) => a.musicDifficulty == musicDifficulty.ToString() && a.musicId == musicId);
		}

		public static MasterMusicAll GetMasterMusicAllByMusicDifficultyId(int musicDifficultyId)
		{
			MasterMusicDifficulty masterMusicDifficulty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicDifficultyAll().Values.FirstOrDefault((MasterMusicDifficulty i) => i.id == musicDifficultyId);
			if (masterMusicDifficulty != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMusicDifficulty.musicId);
			}
			global::CP.LogUtility.LogError($"楽曲難易度id({musicDifficultyId})に該当するマスタが見つかりません");
			return null;
		}

		public static string GetCreatorInfoStr(string artistName)
		{
			return string.Format(WordingManager.Get("WORD_CREATOR_NAME"), (!artistName.IsNullOrEmpty()) ? artistName : "-");
		}

		public static MasterMusicVocalModel GetMasterMusicVocal(MasterMusicAllModel musicAll, DefaultMusicType defaultMusicType)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.MasterMusicVocalModel> source;
			global::System.Func<global::Sekai.MasterMusicVocalModel, int> keySelector;
			switch (defaultMusicType)
			{
			case DefaultMusicType.sekai:
				source = from x in musicAll.MusicVocals
					where x.MusicVocalType != MusicVocalType.another_vocal
					orderby x.MusicVocalType == MusicVocalType.sekai descending
					select x;
				keySelector = (MasterMusicVocalModel x) => x.Seq;
				break;
			default:
				return null;
			case DefaultMusicType.original_music:
				source = musicAll.MusicVocals.Where((MasterMusicVocalModel x) =>
				{
					MusicVocalType musicVocalType = x.MusicVocalType;
					return musicVocalType != MusicVocalType.another_vocal && musicVocalType != MusicVocalType.april_fool_2022;
				}).OrderByDescending((MasterMusicVocalModel x) =>
				{
					MusicVocalType musicVocalType = x.MusicVocalType;
					return ((int)(musicVocalType & MusicVocalType.sekai) | (int)((uint)musicVocalType >> 2 << 2)) == 0;
				});
				keySelector = (MasterMusicVocalModel x) => x.Seq;
				break;
			}
			return source.ThenBy(keySelector).FirstOrDefault();
		}

		[global::System.ObsoleteAttribute("このオーバーロードはエイプリルフール期間外チェックを行わず、保存済みのボーカルID（エイプリルフールver）をそのまま返します。エイプリルフール期間外に正しいボーカルが必要な場合や、アウトゲーム／プレビュー用途では使用せず、GetMasterMusicVocal(int) を使用してください。", false)]
		public static MasterMusicVocalModel GetMasterMusicVocal(MasterMusicAllModel musicAll)
		{
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVocalModel> musicVocals = musicAll.MusicVocals;
			int id = musicAll.Music.Id;
			MusicSettingData musicSettingData = MusicSettingDataList.LoadFromStorage().GetOrCreateSettingData(id);
			MasterMusicVocalModel masterMusicVocalModel;
			if (musicSettingData.VocalId != 0)
			{
				masterMusicVocalModel = musicVocals.FirstOrDefault((MasterMusicVocalModel i) => i.Id == musicSettingData.VocalId);
				if (masterMusicVocalModel != null)
				{
					return masterMusicVocalModel;
				}
			}
			MusicVocalType musicVocalType = GetDefaultVocalType(musicAll, id);
			masterMusicVocalModel = musicVocals.FirstOrDefault((MasterMusicVocalModel i) => i.MusicVocalType == musicVocalType);
			if (masterMusicVocalModel != null)
			{
				return masterMusicVocalModel;
			}
			if (musicVocalType == MusicVocalType.virtual_singer)
			{
				masterMusicVocalModel = musicVocals.FirstOrDefault((MasterMusicVocalModel i) => i.MusicVocalType == MusicVocalType.original_song);
				if (masterMusicVocalModel != null)
				{
					return masterMusicVocalModel;
				}
				return musicVocals.FirstOrDefault();
			}
			return musicVocals.FirstOrDefault();
		}

		public static MasterMusicVocalModel GetMasterMusicVocal(int masterMusicAllId)
		{
			MusicSettingDataList musicSettingDataList = MusicSettingDataList.LoadFromStorage();
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			MusicSettingData orCreateSettingData = musicSettingDataList.GetOrCreateSettingData(masterMusicAllId);
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMusicAllId);
			if (orCreateSettingData.VocalId != 0)
			{
				int num = SpecialSeasonUtility.GetCurrentSpecialSeason()?.id ?? 0;
				MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(orCreateSettingData.VocalId);
				if (!SpecialSeasonUtility.IsAprilFool())
				{
					if (num == masterMusicVocal.specialSeasonId)
					{
						return new MasterMusicVocalModel(masterMusicVocal);
					}
					return GetMasterMusicVocal(new MasterMusicAllModel(masterMusicAll), applicationLocalSettings.DefaultMusicType);
				}
				return new MasterMusicVocalModel(masterMusicVocal);
			}
			return GetMasterMusicVocal(new MasterMusicAllModel(masterMusicAll), applicationLocalSettings.DefaultMusicType);
		}

		public static string GetVocalText(MasterMusicVocalModel masterVocal, bool addVo = true)
		{
			if (masterVocal.MusicVocalType == MusicVocalType.instrumental)
			{
				return WordingManager.Get("WORD_INSTRUMENTLE_VERSION");
			}
			return GetVocalInfoStr(masterVocal, addVo);
		}

		public static string GetVocalOrHyphenText(MasterMusicVocalModel masterVocal, bool addVo = true)
		{
			if (masterVocal.MusicVocalType == MusicVocalType.instrumental)
			{
				return WordingManager.Get("WORD_INSTRUMENTLE_VERSION_NAMES");
			}
			return GetVocalInfoStr(masterVocal, addVo);
		}

		public static string GetVocalInfoStr(MasterMusicVocalModel masterVocal, bool addVo = true)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			foreach (MasterMusicVocalCharacterModel item in masterVocal.Characters.OrderBy((MasterMusicVocalCharacterModel x) => x.Seq))
			{
				string text;
				switch (item.CharacterType)
				{
				case CharacterType.outside_character:
					text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOutsideCharacter(item.CharacterId)?.name;
					if (text == null)
					{
						text = string.Empty;
					}
					break;
				default:
					text = string.Empty;
					break;
				case CharacterType.game_character:
					text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(item.CharacterId).FullName;
					break;
				}
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendFormat("{0}、", text);
			}
			string text2 = stringBuilder.ToString();
			if (string.IsNullOrEmpty(text2))
			{
				global::CP.LogUtility.LogError("MusicUtility.GetVocalInfoStr ヴォーカルキャラクター名が設定されていません");
				if (!addVo)
				{
					return text2;
				}
			}
			else
			{
				text2 = text2.Substring(0, text2.Length + -1);
				if (!addVo)
				{
					return text2;
				}
			}
			return string.Format(WordingManager.Get((masterVocal.MusicVocalType != MusicVocalType.instrumental) ? "MSG_MUSIC_VOCAL" : "WORD_INSTRUMENTLE_VERSION"), text2);
		}

		public static string ConvertNamesTextToMultiLineText(string namesStr)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			int num = namesStr.IndexOf('、');
			string[] array = namesStr.Split((num < 0) ? ',' : '、');
			int num2 = array.Length;
			int num3 = array.Length;
			if (num3 >= 1)
			{
				long num4 = 0L;
				uint num5 = (uint)num3;
				while (true)
				{
					if (num4 != 0L)
					{
						long num6;
						if ((float)global::System.Math.Floor((float)num2 * 0.5f) == float.PositiveInfinity)
						{
							num6 = 2147483648L;
						}
						else
						{
							float num7 = (float)global::System.Math.Floor((float)num2 * 0.5f);
							num6 = (uint)((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
						}
						if (num6 == num4)
						{
							global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Remove(stringBuilder.Length + -1, 1);
							global::System.Text.StringBuilder stringBuilder3 = stringBuilder.AppendLine();
							global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append("\u3000\u3000");
							goto IL_0201;
						}
					}
					if ((uint)num4 >= num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (stringBuilder == null)
					{
						throw new global::System.NullReferenceException();
					}
					IL_0201:
					global::System.Text.StringBuilder stringBuilder5 = stringBuilder.Append(array[(nint)num4]);
					global::System.Text.StringBuilder stringBuilder6 = stringBuilder.Append((num < 0) ? ',' : '、');
					int num8 = array.Length;
					if (num4 + 1L >= num8)
					{
						break;
					}
					num4++;
					num5 = (uint)num8;
				}
			}
			global::System.Text.StringBuilder stringBuilder7 = stringBuilder.Remove(stringBuilder.Length + -1, 1);
			return stringBuilder.ToString();
		}

		public static bool CheckDifferentDefaultMusic(DefaultMusicType defaultMusicType)
		{
			return ApplicationLocalSettings.LoadFromStorage().DefaultMusicType != defaultMusicType;
		}

		public static bool CheckChangedVocal(int musicId)
		{
			return MusicSettingDataList.LoadFromStorage().GetOrCreateSettingData(musicId).VocalId != 0;
		}

		public static int GetCurrentVocalId(MasterMusicAllModel musicAll)
		{
			MusicSettingData orCreateSettingData = MusicSettingDataList.LoadFromStorage().GetOrCreateSettingData(musicAll.Id);
			MasterMusicVocalModel defaultVocal = GetDefaultVocal(musicAll);
			if (orCreateSettingData.VocalId != 0)
			{
				int num = SpecialSeasonUtility.GetCurrentSpecialSeason()?.id ?? 0;
				MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(orCreateSettingData.VocalId);
				if (SpecialSeasonUtility.IsAprilFool())
				{
					return orCreateSettingData.VocalId;
				}
				if (num == masterMusicVocal.specialSeasonId)
				{
					return orCreateSettingData.VocalId;
				}
			}
			if (defaultVocal.Id == 0)
			{
				defaultVocal = musicAll.MusicVocals.FirstOrDefault();
				if (defaultVocal != null)
				{
					return defaultVocal.Id;
				}
				global::CP.LogUtility.LogError("Vocalのマスタが曲に存在しない。");
				return 0;
			}
			return defaultVocal.Id;
		}

		public static MasterMusicVocalModel GetDefaultVocal(MasterMusicAllModel musicAll)
		{
			MusicVocalType defaultType = GetDefaultVocalType(musicAll, musicAll.Id);
			MasterMusicVocalModel masterMusicVocalModel = musicAll.MusicVocals.FirstOrDefault((MasterMusicVocalModel x) => x.MusicVocalType == defaultType);
			if (masterMusicVocalModel != null)
			{
				return masterMusicVocalModel;
			}
			return musicAll.MusicVocals.FirstOrDefault();
		}

		public static int GetDefaultVocalIfChanged(int vocalId, MasterMusicAllModel musicAll)
		{
			MasterMusicVocalModel defaultVocal = GetDefaultVocal(musicAll);
			bool flag = CheckChangedVocal(musicAll.Id);
			if (defaultVocal != null && flag)
			{
				return defaultVocal.Id;
			}
			return vocalId;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExcuteMusicVideoAPI(int musicId, int vocalId, string status, MusicCategory musicCategory)
		{
			bool isFinish = false;
			APIState apiState = APIState.Ready;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish);
			return apiState == APIState.SuccessComplete;
		}

		public static MusicVocalType GetDefaultVocalType(MasterMusicAllModel masterMusic, int musicId)
		{
			if (masterMusic != null)
			{
				MusicSettingDataList musicSettingDataList = MusicSettingDataList.LoadFromStorage();
				DefaultMusicType defaultMusicType = ApplicationLocalSettings.LoadFromStorage().DefaultMusicType;
				MusicSettingData orCreateSettingData = musicSettingDataList.GetOrCreateSettingData(musicId);
				if (orCreateSettingData.VocalId == 0)
				{
					return (MusicVocalType)(((defaultMusicType == DefaultMusicType.sekai) ? 1 : 0) & 1);
				}
				MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(orCreateSettingData.VocalId);
				int num = SpecialSeasonUtility.GetCurrentSpecialSeason()?.id ?? 0;
				if (SpecialSeasonUtility.IsAprilFool())
				{
					if (masterMusicVocal == null)
					{
						return (MusicVocalType)(((defaultMusicType == DefaultMusicType.sekai) ? 1 : 0) & 1);
					}
				}
				else
				{
					bool flag;
					int valueOrDefault;
					if (masterMusicVocal != null)
					{
						int specialSeasonId = masterMusicVocal.specialSeasonId;
						int? num2 = null;
						num2 = specialSeasonId;
						if (masterMusicVocal == null)
						{
							return (MusicVocalType)(((defaultMusicType == DefaultMusicType.sekai) ? 1 : 0) & 1);
						}
						bool hasValue = num2.HasValue;
						valueOrDefault = num2.GetValueOrDefault();
						flag = hasValue;
					}
					else
					{
						if (true)
						{
							return (MusicVocalType)(((defaultMusicType == DefaultMusicType.sekai) ? 1 : 0) & 1);
						}
						flag = false;
						valueOrDefault = 0;
					}
					if (!flag)
					{
						return (MusicVocalType)(((defaultMusicType == DefaultMusicType.sekai) ? 1 : 0) & 1);
					}
					if (num != valueOrDefault)
					{
						return (MusicVocalType)(((defaultMusicType == DefaultMusicType.sekai) ? 1 : 0) & 1);
					}
				}
				return masterMusicVocal.MusicVocalType;
			}
			return MusicVocalType.sekai;
		}

		public static (string assetBundleName, string fileName) GetJacketResourceInfo(MasterMusicAllModel musicAll)
		{
			int num = MusicSettingDataList.LoadFromStorage().GetOrCreateSettingData(musicAll.Id).VocalId;
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CheckExistMasterMusicAssetVariant(musicAll.MasterMusicAll, MusicAssetType.jacket))
			{
				return GetJacketResourceDefault(musicAll.MasterMusicAll);
			}
			if (num == 0)
			{
				MusicVocalType defaultType = GetDefaultVocalType(musicAll, musicAll.Id);
				MasterMusicVocalModel masterMusicVocalModel = musicAll.MusicVocals.FirstOrDefault((MasterMusicVocalModel x) => x.MusicVocalType == defaultType);
				if (masterMusicVocalModel == null)
				{
					return GetJacketResourceDefault(musicAll.MasterMusicAll);
				}
				num = masterMusicVocalModel.Id;
			}
			return GetJacketVariableResourceInfo(musicAll.MasterMusicAll, num);
		}

		public static (string assetBundleName, string fileName) GetJacketResourceDefault(MasterMusicAll musicAll)
		{
			string musicJacketName = AssetBundleNames.GetMusicJacketName(musicAll.music.assetbundleName);
			string assetbundleName = musicAll.music.assetbundleName;
			(string, string) tuple = default;
			return (assetBundleName: musicJacketName, fileName: assetbundleName);
		}

		public static (string assetBundleName, string fileName) GetJacketVariableResourceInfo(MasterMusicAll musicAll, int vocalId)
		{
			MasterMusicAssetVariant masterMusicAssetVariant = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAssetVariant(vocalId, MusicAssetType.jacket);
			string musicJacketName = AssetBundleNames.GetMusicJacketName(musicAll.music.assetbundleName);
			string item = ((masterMusicAssetVariant == null) ? musicAll.music.assetbundleName : masterMusicAssetVariant.assetbundleName);
			(string, string) tuple = default;
			return (assetBundleName: musicJacketName, fileName: item);
		}

		public static bool ExistOriginalJacket(int id)
		{
			int num = 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				num3 = existOriginalJacketIds.Length;
				if (num >= num3)
				{
					break;
				}
				if (existOriginalJacketIds[(nint)num2] != id)
				{
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				return num < num3;
			}
			return num < num3;
		}

		public static MusicDifficulty GetLastLiveDifficulty(MasterMusicAllModel masterMusicAll)
		{
			LastSelectedMusicConfig lastSelectedMusicConfig = new LastSelectedMusicConfig();
			MusicSettingDataList musicSettingDataList = MusicSettingDataList.LoadFromStorage();
			MusicDifficulty musicDifficulty = lastSelectedMusicConfig.SettingDataConfig.DifficultyType;
			{
				musicDifficulty = ((musicDifficulty != MusicDifficulty.master) ? musicDifficulty : MusicDifficulty.expert);
			}
			return musicDifficulty;
		}

		public static MusicDifficulty GetMultiLiveAvailableDifficulty(MasterMusicAllModel masterMusicAll, MusicDifficulty lastSelectedMusicDifficulty)
		{
			
			switch (lastSelectedMusicDifficulty)
			{
			case MusicDifficulty.append:
				if (masterMusicAll.ExistsAppend)
				{
					return lastSelectedMusicDifficulty;
				} break;
				
			default:
				return lastSelectedMusicDifficulty;
			
				
			}
		 return default; }

		public static bool HasMusicCategoryOf(MasterMusicAllModel master, MusicCategory category)
		{
			return master.Music.Categories.Any((MusicCategory i) => category == i);
		}

		public static bool HasVocalSpecificMusicCategory(int musicId, int musicVocalId, MusicCategory category)
		{
			return GetPublishedVocalSpecificVariant(musicId, musicVocalId, category) != null;
		}

		public static MasterMusicAssetVariant GetPublishedVocalSpecificVariant(int musicId, int musicVocalId, MusicCategory category)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance == null)
			{
				return null;
			}
			long currentTimestamp = TimeUtility.GetCurrentTimestamp();
			MasterMusicAssetVariant masterMusicAssetVariant;
			using (global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMusicCategory> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMusicCategoryEntries(musicId).GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						masterMusicAssetVariant = null;
						break;
					}
					global::Sekai.ApiData.MasterMusicCategory current = enumerator.Current;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
					if (global::Sekai.MVPlayer.MVSelectionSettings.IsPublished(current.publishedAt, currentTimestamp) && current.musicAssetVariantId != 0 && global::System.Enum.TryParse<MusicCategory>(current.musicCategoryName, out var result) && result == category)
					{
						MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
						int musicAssetVariantId = current.musicAssetVariantId;
						int? num = null;
						masterMusicAssetVariant = instance.GetMasterMusicAssetVariant(musicAssetVariantId);
						if (masterMusicAssetVariant != null && masterMusicAssetVariant.musicVocalId == musicVocalId)
						{
							break;
						}
					}
				}
			}
			return masterMusicAssetVariant;
		}

		public static MasterMusicAssetVariant ResolveMv2dVariant(int musicId, int musicVocalId)
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance == null;
			if (musicVocalId != 0 && !flag)
			{
				if (HasAnyVocalSpecificMusicCategoryRecord(musicId, MusicCategory.mv_2d))
				{
					return GetPublishedVocalSpecificVariant(musicId, musicVocalId, MusicCategory.mv_2d);
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAssetVariant(musicVocalId, MusicAssetType.mv);
			}
			return null;
		}

		private static bool IsPublishedMusicCategory(global::Sekai.ApiData.MasterMusicCategory category, long currentTimestamp)
		{
			return global::Sekai.MVPlayer.MVSelectionSettings.IsPublished(category.publishedAt, currentTimestamp);
		}

		public static bool HasCommonMusicCategory(int musicId, MusicCategory category)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance == null)
			{
				return false;
			}
			long currentTimestamp = TimeUtility.GetCurrentTimestamp();
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMusicCategory> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMusicCategoryEntries(musicId).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					global::Sekai.ApiData.MasterMusicCategory current = enumerator.Current;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
					if (global::Sekai.MVPlayer.MVSelectionSettings.IsPublished(current.publishedAt, currentTimestamp) && current.musicAssetVariantId == 0 && global::System.Enum.TryParse<MusicCategory>(current.musicCategoryName, out var result) && result == category)
					{
						goto IL_0189;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_01bf;
			}
			ex2 = null;
			IL_01bf:
			if (enumerator != null)
			{
				flag = false;
			}
			else
			{
				flag = false;
				goto IL_01f8;
			}
			IL_01e9:
			enumerator.Dispose();
			goto IL_01f8;
			IL_0189:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_01e9;
			}
			ex2 = null;
			IL_01f8:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
		}

		public static bool HasAnyVocalSpecific2DMV(int musicId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance == null)
			{
				return false;
			}
			long currentTimestamp = TimeUtility.GetCurrentTimestamp();
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMusicCategory> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMusicCategoryEntries(musicId).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					global::Sekai.ApiData.MasterMusicCategory current = enumerator.Current;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
					if (global::Sekai.MVPlayer.MVSelectionSettings.IsPublished(current.publishedAt, currentTimestamp) && current.musicAssetVariantId != 0 && global::System.Enum.TryParse<MusicCategory>(current.musicCategoryName, out var result) && result == MusicCategory.mv_2d)
					{
						goto IL_0187;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_01bd;
			}
			ex2 = null;
			IL_01bd:
			if (enumerator != null)
			{
				flag = false;
			}
			else
			{
				flag = false;
				goto IL_01f6;
			}
			IL_01e7:
			enumerator.Dispose();
			goto IL_01f6;
			IL_0187:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_01e7;
			}
			ex2 = null;
			IL_01f6:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
		}

		public static bool HasAnyVocalSpecificMusicCategoryRecord(int musicId, MusicCategory category)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance == null)
			{
				return false;
			}
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMusicCategory> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMusicCategoryEntries(musicId).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					global::Sekai.ApiData.MasterMusicCategory current = enumerator.Current;
					if (current.musicAssetVariantId != 0 && global::System.Enum.TryParse<MusicCategory>(current.musicCategoryName, out var result) && result == category)
					{
						goto IL_0127;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_015d;
			}
			ex2 = null;
			IL_015d:
			if (enumerator != null)
			{
				flag = false;
			}
			else
			{
				flag = false;
				goto IL_0196;
			}
			IL_0187:
			enumerator.Dispose();
			goto IL_0196;
			IL_0127:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0187;
			}
			ex2 = null;
			IL_0196:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
		}

		public static void GetWatchableMvCategories(int musicId, int musicVocalId, global::System.Collections.Generic.List<global::Sekai.MusicCategory> result)
		{
			result.Clear();
			if (HasCommonMusicCategory(musicId, MusicCategory.mv))
			{
				result.Add(MusicCategory.mv);
			}
			if (HasWatchable2DMv(musicId, musicVocalId))
			{
				result.Add(MusicCategory.mv_2d);
			}
			if (HasCommonMusicCategory(musicId, MusicCategory.original))
			{
				result.Add(MusicCategory.original);
			}
		}

		public static bool HasWatchable2DMv(int musicId, int musicVocalId)
		{
			if (HasCommonMusicCategory(musicId, MusicCategory.mv_2d))
			{
				return true;
			}
			return HasVocalSpecificMusicCategory(musicId, musicVocalId, MusicCategory.mv_2d);
		}

		public static bool RequiresAnotherVocalPurchaseForMv(MasterMusicAllModel musicAll)
		{
			int musicVocalId;
			return TryGetRequiredAnotherVocalForMv(musicAll, out musicVocalId);
		}

		public static bool TryGetRequiredAnotherVocalForMv(MasterMusicAllModel musicAll, out int musicVocalId)
		{
			musicVocalId = 0;
			int id = musicAll.Music.Id;
			if (!HasAnyCommonMv(id))
			{
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> userMusicVocals = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(id);
				global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicVocalModel> enumerator = musicAll.MusicVocals.GetEnumerator();
				int num = 0;
				try
				{
					while (enumerator.MoveNext())
					{
						MasterMusicVocalModel current = enumerator.Current;
						int id2 = current.Id;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
						if (HasVocalSpecificMusicCategory(id, id2, MusicCategory.mv_2d))
						{
							int id3 = current.Id;
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
							if (IsOwnedMusicVocal(userMusicVocals, id3))
							{
								break;
							}
							if (num == 0)
							{
								num = current.Id;
							}
						}
					}
				}
				finally
				{
					enumerator?.Dispose();
				}
			}
			return false;
		}

		public static bool HasAnyWatchableMv(int musicId, int musicVocalId)
		{
			if (HasAnyCommonMv(musicId))
			{
				return true;
			}
			if (HasVocalSpecificMusicCategory(musicId, musicVocalId, MusicCategory.mv_2d))
			{
				return IsOwnedMusicVocal(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(musicId), musicVocalId);
			}
			return false;
		}

		public static bool CanSwitchToWatchableMvVocal(MasterMusicAllModel musicAll, int currentVocalId)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicVocalModel> enumerator = musicAll.MusicVocals.GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					MasterMusicVocalModel current = enumerator.Current;
					if (current.Id == currentVocalId)
					{
						continue;
					}
					int id = musicAll.Id;
					int id2 = current.Id;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
					if (HasAnyWatchableMv(id, id2))
					{
						goto IL_00d7;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_010d;
			}
			ex2 = null;
			IL_010d:
			if (enumerator != null)
			{
				flag = false;
				goto IL_0137;
			}
			flag = false;
			goto IL_0146;
			IL_00d7:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0137;
			}
			ex2 = null;
			IL_0146:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_0137:
			enumerator.Dispose();
			goto IL_0146;
		}

		public static int FindFirstWatchableMvVocalId(MasterMusicAllModel musicAll)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicVocalModel> enumerator = musicAll.MusicVocals.GetEnumerator();
			int result;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					MasterMusicVocalModel current = enumerator.Current;
					int id = musicAll.Id;
					int id2 = current.Id;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
					if (!HasAnyWatchableMv(id, id2))
					{
						continue;
					}
					result = current.Id;
					goto IL_00c2;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00f8;
			}
			ex2 = null;
			IL_00f8:
			if (enumerator != null)
			{
				result = 0;
				goto IL_0122;
			}
			result = 0;
			goto IL_0131;
			IL_00c2:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0122;
			}
			ex2 = null;
			IL_0131:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0122:
			enumerator.Dispose();
			goto IL_0131;
		}

		private static bool HasAnyCommonMv(int musicId)
		{
			if (!HasCommonMusicCategory(musicId, MusicCategory.mv))
			{
				if (HasCommonMusicCategory(musicId, MusicCategory.mv_2d))
				{
					return true;
				}
				return HasCommonMusicCategory(musicId, MusicCategory.original);
			}
			return true;
		}

		public static bool IsOwnedMusicVocal(global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> userMusicVocals, int musicVocalId)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.UserMusicVocal> enumerator;
			bool flag;
			global::System.Exception ex2;
			if (userMusicVocals != null)
			{
				enumerator = userMusicVocals.GetEnumerator();
				try
				{
					while (true)
					{
						flag = enumerator.MoveNext();
						if (!flag)
						{
							break;
						}
						if (enumerator.Current.musicVocalId == musicVocalId)
						{
							goto IL_0098;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_00ce;
				}
				ex2 = null;
				goto IL_00ce;
			}
			return false;
			IL_0107:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_00ce:
			if (enumerator != null)
			{
				flag = false;
				enumerator.Dispose();
				goto IL_0107;
			}
			flag = false;
			goto IL_0107;
			IL_0098:
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
				goto IL_0107;
			}
			ex2 = null;
			goto IL_0107;
		}

		public static bool HasAny2DMV(MasterMusicAllModel musicAll)
		{
			if (HasMusicCategoryOf(musicAll, MusicCategory.mv_2d))
			{
				return true;
			}
			return HasAnyVocalSpecific2DMV(musicAll.Music.Id);
		}

		public static bool HasAnyMV(MasterMusicAllModel musicAll)
		{
			if (!HasMusicCategoryOf(musicAll, MusicCategory.mv))
			{
				if (HasMusicCategoryOf(musicAll, MusicCategory.original))
				{
					return true;
				}
				return HasAny2DMV(musicAll);
			}
			return true;
		}

		public static bool TryGetMusicVideoCharacterTable(MasterMusicAll music, out global::System.Collections.Generic.Dictionary<global::Sekai.DefaultMusicType, global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>> table)
		{
			table = new global::System.Collections.Generic.Dictionary<global::Sekai.DefaultMusicType, global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>>();
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter> musicVideoCharacters = music.musicVideoCharacters;
			if (musicVideoCharacters == null)
			{
				return false;
			}
			if (musicVideoCharacters.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					DefaultMusicType defaultMusicType = musicVideoCharacters[num].DefaultMusicType;
					if (!table.ContainsKey(defaultMusicType))
					{
						table.Add(defaultMusicType, new global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>());
					}
					table[defaultMusicType].Add(music.musicVideoCharacters[num]);
					musicVideoCharacters = music.musicVideoCharacters;
					if (num + 1 >= musicVideoCharacters.Count)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return false;
		}

		public static bool TryGetMusicVideoCharactersFrom(MasterMusicAll music, DefaultMusicType musicType, out global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter> videoCharacters)
		{
			videoCharacters = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>();
			if (TryGetMusicVideoCharacterTable(music, out var table))
			{
				if (!table.TryGetValue(musicType, out videoCharacters))
				{
					switch (musicType)
					{
					case DefaultMusicType.original_music:
						if (table.TryGetValue(DefaultMusicType.sekai, out videoCharacters))
						{
							break;
						}
						return false;
					case DefaultMusicType.sekai:
						if (table.TryGetValue(DefaultMusicType.original_music, out videoCharacters))
						{
							break;
						}
						return false;
					}
				}
				videoCharacters.Sort((MasterMusicVideoCharacter a, MasterMusicVideoCharacter b) => a.dancePriority - b.dancePriority);
				return videoCharacters.Count > 0;
			}
			return false;
		}

		public static int GetValidMusicVocalCount(MasterMusicAllModel masterMusicAll)
		{
			if (masterMusicAll.MusicVocals.Any())
			{
				MasterSpecialSeason currentSpecialSeason = SpecialSeasonUtility.GetCurrentSpecialSeason();
				int num2;
				bool flag;
				if (currentSpecialSeason != null)
				{
					int id = currentSpecialSeason.id;
					int? num = null;
					num = id;
					bool hasValue = num.HasValue;
					num2 = num.GetValueOrDefault();
					flag = hasValue;
				}
				else
				{
					flag = false;
					num2 = 0;
				}
				using global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicVocalModel> enumerator = masterMusicAll.MusicVocals.GetEnumerator();
				int num3 = 0;
				num3 = 0;
				while (enumerator.MoveNext())
				{
					MasterMusicVocalModel current = enumerator.Current;
					if (current.SpecialSeasonId < 1 || (flag && current.SpecialSeasonId == num2))
					{
						num3++;
					}
				}
				return num3;
			}
			return 0;
		}

		public static MasterMusicDifficulty GetMasterMusicDifficulty(int musicDifficultyId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicDifficulty(musicDifficultyId);
		}

		public static void SafeAddScreenLayerMusicSelectBackground(MasterMusicAllModel musicAllModel, MasterMusicDifficulty musicDifficulty)
		{
			if (!ScreenManager.Instance.IsActiveScreen(MenuScreenType.MusicSelectBackground))
			{
				ScreenManager.Instance.AddScreen(MenuScreenType.MusicSelectBackground);
				
				
				
				
			}
		}

		public static void SafeRemoveScreenLayerMusicSelectBackground()
		{
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.MusicSelectBackground))
			{
				ScreenManager.Instance.RemoveScreen(MenuScreenType.MusicSelectBackground);
			}
		}

		public static bool HasSpecifiedMusic(int musicId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics.Any((UserMusic i) => i.musicId == musicId);
		}

		public static MusicTag GetMusicTagByUnitType(UnitType unitType)
		{
			if ((uint)unitType < 8u)
			{
				return unitType switch
				{
					UnitType.none => MusicTag.other, 
					UnitType.piapro => MusicTag.vocaloid, 
					UnitType.theme_park => MusicTag.theme_park, 
					UnitType.idol => MusicTag.idol, 
					UnitType.street => MusicTag.street, 
					UnitType.light_sound => MusicTag.light_music_club, 
					UnitType.school_refusal => MusicTag.school_refusal, 
					_ => MusicTag.all, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("unitType", unitType, null);
		}

		public static MusicTag GetMusicTagByCategoryType(CategoryTabType categoryTabType)
		{
			if ((uint)categoryTabType < 18u && ((197119u >> (int)categoryTabType) & 1) != 0)
			{
				return categoryTabType switch
				{
					CategoryTabType.ALL => MusicTag.all, 
					CategoryTabType.VOCALOID => MusicTag.vocaloid, 
					CategoryTabType.LIGHT_MUSIC_CLUB => MusicTag.light_music_club, 
					CategoryTabType.IDOL => MusicTag.idol, 
					CategoryTabType.STREET => MusicTag.street, 
					CategoryTabType.THEME_PARK => MusicTag.theme_park, 
					CategoryTabType.SCHOOL_REFUSAL => MusicTag.school_refusal, 
					CategoryTabType.OTHER => MusicTag.other, 
					CategoryTabType.TOURNAMENT => MusicTag.all, 
					CategoryTabType.MY_LIST_START => MusicTag.all, 
					CategoryTabType.MY_LIST_1 => MusicTag.all, 
					CategoryTabType.MY_LIST_2 => MusicTag.all, 
					CategoryTabType.MY_LIST_3 => MusicTag.all, 
					CategoryTabType.MY_LIST_4 => MusicTag.all, 
					CategoryTabType.MY_LIST_5 => MusicTag.all, 
					CategoryTabType.ADD_MY_LIST => MusicTag.all, 
					CategoryTabType.LIMITED => MusicTag.all, 
					_ => MusicTag.BGM, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("categoryTabType", categoryTabType, null);
		}

		public static CategoryTabType GetCategoryTypeByUnitType(UnitType musicTag)
		{
			if ((uint)musicTag < 8u)
			{
				return musicTag switch
				{
					UnitType.none => CategoryTabType.ALL, 
					UnitType.piapro => CategoryTabType.VOCALOID, 
					UnitType.theme_park => CategoryTabType.THEME_PARK, 
					UnitType.idol => CategoryTabType.IDOL, 
					UnitType.street => CategoryTabType.STREET, 
					UnitType.light_sound => CategoryTabType.LIGHT_MUSIC_CLUB, 
					UnitType.school_refusal => CategoryTabType.SCHOOL_REFUSAL, 
					_ => CategoryTabType.OTHER, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("musicTag", musicTag, null);
		}

		public static int[] GetMusicIds(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> allMusicViewDataBases, CategoryTabType categoryTabType, MusicDifficulty difficultyType, DefaultMusicType defaultMusicType = DefaultMusicType.sekai, LiveType liveType = LiveType.none, bool isCustomRoom = false, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = null)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (MusicViewDataBase value in allMusicViewDataBases.Values)
			{
				value.SetMasterMusicVocal(defaultMusicType);
			}
			if (categoryTabType == CategoryTabType.LIMITED)
			{
				return CreateLimitedTermMusicIds(allMusicViewDataBases, difficultyType, SpecialSeasonUtility.GetCurrentSpecialSeason());
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicAllCellDataListMap = allMusicViewDataBases.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> x) => !x.Value.MasterMusicAll.IsLimitedTimeMusic).ToDictionary((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> x) => x.Key, (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> x) => x.Value);
			if (IsMyListCategoryType(categoryTabType))
			{
				global::System.Collections.Generic.List<int> tempTags = list;
				AssortMyListMusic(categoryTabType, musicAllCellDataListMap, difficultyType, liveType, isCustomRoom, ref tempTags, musicCustomScoreDataDic);
			}
			else
			{
				switch (categoryTabType)
				{
				case CategoryTabType.TOURNAMENT:
				{
					global::System.Collections.Generic.List<int> tempTags4 = list;
					AssortTournamentMusic(musicAllCellDataListMap, difficultyType, ref tempTags4);
					break;
				}
				default:
				{
					global::System.Collections.Generic.List<int> tempTags3 = list;
					AssortUseCategoryMusic(categoryTabType, musicAllCellDataListMap, difficultyType, liveType, isCustomRoom, ref tempTags3, musicCustomScoreDataDic);
					break;
				}
				case CategoryTabType.VOCALOID:
				{
					global::System.Collections.Generic.List<int> tempTags2 = list;
					AssortVocaloidMusic(musicAllCellDataListMap, difficultyType, liveType, isCustomRoom, ref tempTags2, musicCustomScoreDataDic);
					break;
				}
				}
			}
			return list.ToArray();
		}

		public static int[] GetMusicVideoIds(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> allMusicViewDataBases, CategoryTabType categoryTabType, DefaultMusicType defaultMusicType = DefaultMusicType.sekai)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (MusicViewDataBase value in allMusicViewDataBases.Values)
			{
				// SekaiMV: the game leaves MySEKAI sound tracks out of this; there are none here, so every entry gets its vocal.
				value.SetMasterMusicVocal(defaultMusicType);
			}
			if (IsMyListCategoryType(categoryTabType))
			{
				global::System.Collections.Generic.List<int> tempTags = list;
				AssortMyListMusic(categoryTabType, allMusicViewDataBases, MusicDifficulty.easy, LiveType.none, isCustomRoom: false, ref tempTags);
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
				if (categoryTabType == CategoryTabType.VOCALOID)
				{
					global::System.Collections.Generic.List<int> tempTags2 = list;
					AssortVocaloidMusic(allMusicViewDataBases, MusicDifficulty.easy, LiveType.none, isCustomRoom: false, ref tempTags2);
				}
				else
				{
					global::System.Collections.Generic.List<int> tempTags3 = list;
					AssortUseCategoryMusic(categoryTabType, allMusicViewDataBases, MusicDifficulty.easy, LiveType.none, isCustomRoom: false, ref tempTags3);
				}
			}
			return list.ToArray();
		}

		public static CategoryTabType MyListIndexToCategoryType(int index)
		{
			if (MyListCategoryTypeList.Count() > index)
			{
				return MyListCategoryTypeList.ElementAt(index);
			}
			return CategoryTabType.ADD_MY_LIST;
		}

		public static UserMusicMyList GetMyList(int listNum)
		{
			UserMusicMyList[] userMusicMyList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMusicMyList;
			UserMusicMyList userMusicMyList2;
			if (!userMusicMyList.IsNullOrEmpty())
			{
				int num = userMusicMyList.Length;
				if (num < 1)
				{
					userMusicMyList2 = null;
				}
				else
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						userMusicMyList2 = userMusicMyList[(nint)num3];
						if (userMusicMyList2.listNo == listNum)
						{
							break;
						}
						if (num != num2 + 1)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						userMusicMyList2 = null;
						break;
					}
				}
			}
			else
			{
				userMusicMyList2 = null;
			}
			return userMusicMyList2;
		}

		public static bool ExistsMyList(int listNo)
		{
			return GetMyList(listNo)?.musicIds.Any() ?? false;
		}

		public static bool IsMyListCategoryType(CategoryTabType type)
		{
			return MyListCategoryTypeList.Any((CategoryTabType x) => type == x);
		}

		private static void AssortMyListMusic(CategoryTabType type, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicAllCellDataListMap, MusicDifficulty difficultyType, LiveType liveType, bool isCustomRoom, ref global::System.Collections.Generic.List<int> tempTags, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = null)
		{
			if (type == CategoryTabType.ADD_MY_LIST)
			{
				return;
			}
			UserMusicMyList myList = GetMyList((int)(type + -9));
			if (myList == null)
			{
				return;
			}
			int[] musicIds = myList.musicIds;
			int num = musicIds.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (musicAllCellDataListMap == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = musicIds[(nint)num2];
				if (musicAllCellDataListMap.ContainsKey(num4))
				{
					MusicViewDataBase musicViewDataBase = musicAllCellDataListMap[num4];
					if (musicViewDataBase.IsPublished && (musicViewDataBase.ExistsDifficulty(difficultyType) || HasSelectableCustomScore(musicCustomScoreDataDic, num4, difficultyType, liveType, isCustomRoom)))
					{
						tempTags.Add(num4);
					}
				}
				int num5 = musicIds.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
			}
		}

		private static void AssortTournamentMusic(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicAllCellDataListMap, MusicDifficulty difficultyType, ref global::System.Collections.Generic.List<int> tempTags)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
			MasterMusicTag[] masterMusicTags = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(MusicTag.all);
			
			if (masterMusicTags.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MasterMusicTag masterMusicTag = masterMusicTags[(nint)num];
				
				if (num2 + 1 >= masterMusicTags.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static void AssortVocaloidMusic(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicAllCellDataListMap, MusicDifficulty difficultyType, LiveType liveType, bool isCustomRoom, ref global::System.Collections.Generic.List<int> tempTags, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = null)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
			MasterMusicTag[] masterMusicTags = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(MusicTag.vocaloid);
			if (masterMusicTags.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MasterMusicTag masterMusicTag = masterMusicTags[(nint)num];
				if (musicAllCellDataListMap.TryGetValue(masterMusicTag.musicId, out var value))
				{
					MusicViewDataBase musicViewDataBase;
					if (value == null)
					{
						musicViewDataBase = null;
					}
					else {
						musicViewDataBase = value;
					}
					if (musicViewDataBase.IsPublished && (value.ExistsDifficulty(difficultyType) || HasSelectableCustomScore(musicCustomScoreDataDic, masterMusicTag.musicId, difficultyType, liveType, isCustomRoom)) && value.MasterMusicAll.IsForVirtualSinger)
					{
						tempTags.Add(masterMusicTag.musicId);
					}
				}
				IL_0224:
				if (num2 + 1 >= masterMusicTags.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static int[] CreateLimitedTermMusicIds(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicViewDataMap, MusicDifficulty difficultyType, MasterSpecialSeason specialSeason)
		{
			global::System.Collections.Generic.List<int> list = CreateLimitedMusic(musicViewDataMap, difficultyType);
			list.AddRange(CreateSpecialSeasonMusicIds(musicViewDataMap, difficultyType, specialSeason));
			return list.ToArray();
		}

		private static global::System.Collections.Generic.List<int> CreateLimitedMusic(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicViewDataMap, MusicDifficulty difficultyType)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
			MasterMusicTag[] masterMusicTags = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(MusicTag.all);
			global::Sekai.Service.LimitedTimeMusicService service = new global::Sekai.Service.LimitedTimeMusicService();
			global::System.Collections.Generic.List<int> list = masterMusicTags?.Where((MasterMusicTag musicTag) => ShouldShowLimitedMusic(musicViewDataMap, service, musicTag.musicId, MusicDifficulty.none)).Select((MasterMusicTag musicTag) => musicTag.musicId).ToList();
			if (list == null)
			{
				list = new global::System.Collections.Generic.List<int>();
			}
			return list;
		}

		private static bool ShouldShowLimitedMusic(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicViewDataMap, global::Sekai.Service.LimitedTimeMusicService service, int musicId, MusicDifficulty difficultyType)
		{
			if (musicViewDataMap.ContainsKey(musicId))
			{
				MusicViewDataBase musicViewDataBase = musicViewDataMap[musicId];
				if (!musicViewDataBase.IsPublished)
				{
					return false;
				}
				return service.ExistsOpenedLimitedTimeMusic(musicViewDataBase.SelectedId);
			}
			return false;
		}

		private static global::System.Collections.Generic.List<int> CreateSpecialSeasonMusicIds(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicViewDataMap, MusicDifficulty difficultyType, MasterSpecialSeason specialSeason)
		{
			global::System.Collections.Generic.List<int> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetSpecialSeasonMusicVocals(specialSeason)?.Select((MasterMusicVocal musicVocal) => musicVocal.musicId).ToList();
			if (list == null)
			{
				list = new global::System.Collections.Generic.List<int>();
			}
			global::System.Collections.Generic.List<int> specialSeasonMusicIds = list;
			MasterMusicTag[] array = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(MusicTag.all);
			if (array == null)
			{
				array = new MasterMusicTag[0];
			}
			return (from musicTag in array
				where specialSeasonMusicIds.Contains(musicTag.musicId) && musicViewDataMap.ContainsKey(musicTag.musicId) && musicViewDataMap[musicTag.musicId].IsPublished
				select musicTag.musicId).ToList();
		}

		private static void AssortUseCategoryMusic(CategoryTabType category, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicAllCellDataListMap, MusicDifficulty difficultyType, LiveType liveType, bool isCustomRoom, ref global::System.Collections.Generic.List<int> tempTags, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = null)
		{
			MusicTag musicTagByCategoryType = GetMusicTagByCategoryType(category);
			MasterMusicTag[] masterMusicTags = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(musicTagByCategoryType);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase>.Enumerator enumerator = musicAllCellDataListMap.GetEnumerator();
			global::Sekai.ApiData.MasterMysekaiMusicRecordCategory masterMysekaiMusicRecordCategory = null;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> current = enumerator.Current;
					// SekaiMV: in the game this first loop adds only MySEKAI sound tracks (everything else is skipped here and
					// added by tag below). The trimmed copy had lost the test, so every MV was added here and again below.
					if (current.Value != null)
					{
						continue;
					}
					if (masterMysekaiMusicRecordCategory != null)
					{
						if (category != CategoryTabType.ALL)
						{
							goto IL_01bc;
						}
					}
					else
					{
						masterMysekaiMusicRecordCategory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiMusicRecordCategories.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiMusicRecordCategory masterMysekaiMusicRecordCategory2) => masterMysekaiMusicRecordCategory2.mysekaiMusicTrackType == "music_sound_track");
						if (category != CategoryTabType.ALL)
						{
							goto IL_01bc;
						}
					}
					IL_01db:
					global::System.Collections.Generic.List<int> list = tempTags;
					if (list != null)
					{
						list.Add(current.Key);
						continue;
					}
					throw new global::System.NullReferenceException();
					IL_01bc:
					if (category != CategoryTabType.BGM)
					{
						continue;
					}
					goto IL_01db;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (category == CategoryTabType.BGM || masterMusicTags.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MasterMusicTag masterMusicTag = masterMusicTags[(nint)num];
				if (musicAllCellDataListMap.ContainsKey(masterMusicTag.musicId))
				{
					MusicViewDataBase musicViewDataBase = musicAllCellDataListMap[masterMusicTag.musicId];
					if (musicViewDataBase.IsPublished)
					{
						bool flag = musicViewDataBase.ExistsDifficulty(difficultyType);
						if (category == CategoryTabType.LIMITED || flag || HasSelectableCustomScore(musicCustomScoreDataDic, masterMusicTag.musicId, difficultyType, liveType, isCustomRoom))
						{
							tempTags.Add(masterMusicTag.musicId);
						}
					}
				}
				if (num2 + 1 >= masterMusicTags.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static bool HasSelectableCustomScore(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic, int musicId, MusicDifficulty difficultyType, LiveType liveType, bool isCustomRoom)
		{
			if (musicCustomScoreDataDic != null)
			{
				if (!musicCustomScoreDataDic.TryGetValue(musicId, out var value))
				{
					return false;
				}
				if (!value.SelectableCustomMusicScoreListDic.TryGetValue(difficultyType, out var value2))
				{
					return false;
				}
				if (value2 == null)
				{
					return false;
				}
				if (value2.Count < 1)
				{
					return false;
				}
				return liveType == LiveType.solo || isCustomRoom;
			}
			return false;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MusicItemData> CreateMyListCellDataList(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> allMusicViewDataBases, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> masterMusicAllMap, string playType, CategoryTabType type, MusicSelectClearFilterType clearFilter, MusicSelectMusicFilterType musicFilter, MusicSelectMVFilterType[] unCheckedFilterMVTypes, LiveType liveType, MusicDifficulty difficulty = MusicDifficulty.easy, bool isCustomRoom = false)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicItemData> list = new global::System.Collections.Generic.List<global::Sekai.MusicItemData>();
			int[] musicIds = GetMusicIds(allMusicViewDataBases, type, difficulty, DefaultMusicType.sekai, liveType, isCustomRoom);
			if (musicIds.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					int num2 = musicIds[(nint)num];
					MasterMusicAllModel musicAll = new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(num2));
					if (masterMusicAllMap.ContainsKey(num2) && IsTargetMusicItem(musicAll, playType, difficulty, clearFilter, musicFilter, unCheckedFilterMVTypes))
					{
						
						
						
						
					}
					if (num + 1L >= musicIds.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		

		private static void ForceUpdateAprilFoolVocalIdIfNeeded(ref MusicItemData result)
		{
			if (!SpecialSeasonUtility.IsAprilFool())
			{
				return;
			}
			int? num = SpecialSeasonUtility.GetAprilFoolVocalId(result.MusicId);
			if (!num.HasValue)
			{
				MasterMusicVocal currentSpecialSeasonMusicVocal = SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal(result.MusicId);
				if (currentSpecialSeasonMusicVocal == null)
				{
					return;
				}
				num = currentSpecialSeasonMusicVocal.id;
				if (!num.HasValue)
				{
					return;
				}
			}
			SpecialSeasonUtility.SetAprilFoolVocalId(result.MusicId, num.Value);
			result.ChangeMusicVocal(num.Value);
			result.UpdateVocalName();
		}

		public static MusicPlayRecordData CreateMusicPlayRecordData(string playType, int musicId)
		{
			MusicPlayRecordData musicPlayRecordData = new MusicPlayRecordData();
			musicPlayRecordData.Setup(playType, musicId);
			return musicPlayRecordData;
		}

		public static bool IsTargetMusicItem(MasterMusicAllModel musicAll, string playType, MusicDifficulty difficulty, MusicSelectClearFilterType clearFilter, MusicSelectMusicFilterType musicFilter, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
		{
			if ((uint)(clearFilter + -1) <= 3u)
			{
				switch (clearFilter + -1)
				{
				case MusicSelectClearFilterType.NotScoreS:
					if (CreateMusicPlayRecordData(playType, musicAll.Id).GetClearStatus(difficulty) < MusicClearStatus.AllPerfect)
					{
						break;
					}
					return false;
				case MusicSelectClearFilterType.NotFullCombo:
					if (!CreateMusicPlayRecordData(playType, musicAll.Id).AchievedScoreS)
					{
						break;
					}
					return false;
				case MusicSelectClearFilterType.NotClear:
					if (CreateMusicPlayRecordData(playType, musicAll.Id).GetClearStatus(difficulty) < MusicClearStatus.FullCombo)
					{
						break;
					}
					return false;
				default:
					if (CreateMusicPlayRecordData(playType, musicAll.Id).GetClearStatus(difficulty) <= MusicClearStatus.NotClear)
					{
						break;
					}
					return false;
				}
			}
			if (!IsTargetMVFilterType(musicAll, unCheckedFilterMVTypes))
			{
				return false;
			}
			return musicFilter switch
			{
				MusicSelectMusicFilterType.NewlyWrittenMusic => musicAll.Music.IsNewlyWrittenMusic, 
				MusicSelectMusicFilterType.ExistAppend => musicAll.ExistsAppend, 
				_ => true, 
			};
		}

		public static bool IsTargetMVFilterType(MasterMusicAllModel musicAll, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicCategory> addMusicCategoryList = new global::System.Collections.Generic.List<global::Sekai.MusicCategory>();
			MusicSelectMVFilterType[] source = ((unCheckedFilterMVTypes == null) ? global::System.Array.Empty<MusicSelectMVFilterType>() : unCheckedFilterMVTypes);
			foreach (object value in global::System.Enum.GetValues(typeof(MusicSelectMVFilterType)))
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				MusicSelectMVFilterType musicSelectMVFilterType = (MusicSelectMVFilterType)value;
				if (!source.Contains(musicSelectMVFilterType) && (uint)musicSelectMVFilterType <= 3u)
				{
					switch (musicSelectMVFilterType)
					{
					case MusicSelectMVFilterType.None:
						addMusicCategoryList.Add(MusicCategory.none);
						break;
					case MusicSelectMVFilterType.OriginalMV:
						addMusicCategoryList.Add(MusicCategory.original);
						break;
					case MusicSelectMVFilterType.MV2D:
						addMusicCategoryList.Add(MusicCategory.mv_2d);
						break;
					default:
						addMusicCategoryList.Add(MusicCategory.mv);
						break;
					}
				}
			}
			return musicAll.Music.Categories.Any((MusicCategory x) => addMusicCategoryList.Contains(x));
		}

		public static void SortMusicItemDataList(string playType, MusicSelectSortType sortKey, MusicDifficulty difficulty, ref global::System.Collections.Generic.List<global::Sekai.MusicItemData> result)
		{
			if (result.IsNullOrEmpty() || (uint)sortKey > 4u)
			{
				return;
			}
			global::System.Linq.IOrderedEnumerable<global::Sekai.MusicItemData> source2;
			global::System.Linq.IOrderedEnumerable<global::Sekai.MusicItemData> source;
			global::System.Func<global::Sekai.MusicItemData, int> func;
			switch (sortKey)
			{
			case MusicSelectSortType.HighScore:
				source2 = from data in result
					orderby data.IsReleasedMusic descending, GetHighScore(data.MusicId)
					select data;
				break;
			case MusicSelectSortType.MusicLevel:
				source = from data in result
					orderby data.IsReleasedMusic descending, data.GetPlayLevel(difficulty)
					select data;
				func = (MusicItemData x) => x.MusicData.seq;
				goto IL_050c;
			case MusicSelectSortType.AlphabeticalOrder:
				source = from data in result
					orderby data.IsReleasedMusic descending, data.MusicData.pronunciation
					select data;
				func = (MusicItemData x) => x.MusicData.seq;
				{
					goto IL_04ef;
				}
				func = (MusicItemData x) => x.MusicData.seq;
				goto IL_050c;
			case MusicSelectSortType.ReleaseDate:
				source2 = from data in result
					orderby data.IsReleasedMusic descending, data.PublishTime
					select data;
				break;
			default:
				{
					source = result.OrderByDescending((MusicItemData data) => data.IsReleasedMusic);
					func = (MusicItemData data) => data.MusicData.seq;
					goto IL_050c;
				}
				IL_050c:
				source2 = source.ThenBy(func);
				break;
				IL_04ef:
				source2 = source.ThenBy(func);
				break;
			}
			result = source2.ToList();
			int GetHighScore(int musicId)
			{
				return CreateMusicPlayRecordData(playType, musicId).GetHighScore(difficulty);
			}
		}

		

		

		public static MasterPlayLevelScore GetPlayLevelScore(MasterMusicAllModel musicAllModel, string liveType)
		{
			MasterMusicDifficultyModel masterMusicDifficultyModel = musicAllModel.MusicDifficulties.OrderBy((MasterMusicDifficultyModel x) => x.MusicDifficulty).First((MasterMusicDifficultyModel x) => x.MusicDifficulty > MusicDifficulty.hard);
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPlayLevelScore(masterMusicDifficultyModel.PlayLevel, liveType);
		}

		public static bool IsValidRandomPickMusic([global::JetBrains.Annotations.NotNullAttribute] MasterMusicAll musicAll, long currentTime)
		{
			if (global::Sekai.MVPlayer.MVSelectionSettings.IsPublished(musicAll.music.publishedAt, currentTime))
			{
				if (musicAll.isLimitedTimeMusic)
				{
					global::Sekai.ApiData.MasterLimitedTimeMusic masterLimitedTimeMusic = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLimitedTimeMusic(musicAll.music.id);
					if (masterLimitedTimeMusic == null)
					{
						return false;
					}
					if (masterLimitedTimeMusic.collaborationModeId < 1)
					{
						return false;
					}
					if (!TimeUtility.IsWithinTime(currentTime, masterLimitedTimeMusic.startAt, masterLimitedTimeMusic.endAt))
					{
						return false;
					}
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCollaborationMode(masterLimitedTimeMusic.collaborationModeId) != null;
				}
				return true;
			}
			return false;
		}

		public static bool CheckLimitedTimeMusicExpiredAndShowDialog(int musicId, global::System.Action onExpired)
		{
			global::Sekai.ApiData.MasterLimitedTimeMusic masterLimitedTimeMusic = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLimitedTimeMusic(musicId);
			if (masterLimitedTimeMusic == null)
			{
				return false;
			}
			if (TimeUtility.IsWithinTime(TimeUtility.GetCurrentTimestamp(), masterLimitedTimeMusic.startAt, masterLimitedTimeMusic.endAt))
			{
				return false;
			}
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, string.Empty, "MSG_COLLABORATION_MUSIC_OUT_OF_TERM", "WORD_OK", onExpired, DisplayLayerType.Layer_Overlay);
			if (common1ButtonDialog != null)
			{
				common1ButtonDialog.gameObject.name = "CollaboMusicOutOfTermErrorDialog";
			}
			return true;
		}

		public static string GetCustomMusicScorePlayResult(int life, bool fullPerfectFlg, bool fullComboFlg)
		{
			return (life <= 0) ? "not_clear" : (fullPerfectFlg ? "full_perfect" : ((!fullComboFlg) ? "clear" : "full_combo"));
		}
	}
}
