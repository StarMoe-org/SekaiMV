using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using UnityEngine;

namespace Sekai
{
	public class MusicViewDataBase
	{
		private static readonly MusicSelectMVFilterType[] MusicSelectMVFilterTypeValues = global::System.Enum.GetValues(typeof(MusicSelectMVFilterType)).Cast<MusicSelectMVFilterType>().ToArray();

		public DefaultMusicType DefaultMusicType { get; private set; }

		public LiveType LiveType { get; private set; }

		public MusicPlayType PlayType { get; private set; }

		public MasterMusicAllModel MasterMusicAll { get; protected set; }

		public MasterMusicVocalModel MasterMusicVocal { get; private set; }

		public MasterMusicCollaboration MasterMusicCollaboration { get; private set; }

		public bool IsCollaboration => MasterMusicCollaboration != null;

		public MasterReleaseCondition MasterReleaseConditionMusic { get; private set; }

		public MasterReleaseCondition MasterReleaseConditionDifficultyMaster { get; private set; }

		public UserMusic UserMusic { get; private set; }

		public UserMusicAchievement[] UserMusicAchievements { get; private set; }

		public int MusicId => MasterMusicAll?.Id ?? 0;

		public int SelectedId { get; protected set; }

		public string CreatorName { get; private set; }

		public string VocalName { get; private set; }

		public bool NotScoreS { get; private set; }

		public bool IsReleasedMusic { get; private set; }

		public long PublishedAt => MasterMusicAll?.Music.PublishedAt ?? 0L;

		public bool IsPublished => global::Sekai.MVPlayer.MVSelectionSettings.IsPublished(PublishedAt);

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.MusicClearStatus> ClearStatusTable { get; set; }

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>> PlayTypeClearStatusTable { get; set; }

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int> HighScoreTable { get; set; }

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int> PlayLevelTable { get; set; }

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, bool> ReleasedTable { get; set; }

		public MusicViewDataBase()
		{
		}

		public MusicViewDataBase(int musicId, MusicPlayType playType, LiveType liveType)
		{
			MasterMusicAll = new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId));
			SelectedId = musicId;
			SetupData(playType, liveType, ApplicationLocalSettings.LoadFromStorage().DefaultMusicType);
		}

		public MusicViewDataBase(MasterMusicAllModel masterMusicAll, MusicPlayType playType, LiveType liveType, DefaultMusicType defaultMusicType)
		{
			MasterMusicAll = masterMusicAll;
			SelectedId = MasterMusicAll.Id;
			SetupData(playType, liveType, defaultMusicType);
		}

		public MusicViewDataBase(MasterMusicAllModel masterMusicAll, DefaultMusicType defaultMusicType)
		{
			MasterMusicAll = masterMusicAll;
			SelectedId = MasterMusicAll.Id;
			SetupData(defaultMusicType);
		}

		public void SetupData(MusicPlayType playType, LiveType liveType, DefaultMusicType defaultMusicType)
		{
			MasterMusicAllModel masterMusicAllModel = MasterMusicAll;
			LiveType = liveType;
			PlayType = playType;
			DefaultMusicType = defaultMusicType;
			if (masterMusicAllModel != null)
			{
				if (masterMusicAllModel.MusicDifficulties != null)
				{
					MasterMusicCollaboration = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicCollaboration(MasterMusicAll.Music.MusicCollaborationId);
					SetupUserData();
					CreatorName = MusicUtility.GetCreatorInfoStr(MasterMusicAll.ArtistName);
					SetMasterMusicVocal(defaultMusicType);
					SetupAprilFool();
					int num = MusicUtility.MusicDifficultySize();
					SetupPlayLevelTable(num);
					NotScoreS = true;
					ClearStatusTable = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.MusicClearStatus>(num);
					PlayTypeClearStatusTable = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>>();
					HighScoreTable = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>(num);
					ReleasedTable = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, bool>(num);
					if (UserMusic == null)
					{
						return;
					}
					global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> readOnlyDictionary = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicResults(UserMusic.musicId);
					if (readOnlyDictionary == null)
					{
						readOnlyDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>>();
					}
					foreach (MusicDifficulty key in readOnlyDictionary.Keys)
					{
						global::System.Collections.Generic.List<global::Sekai.UserMusicResult> list = readOnlyDictionary[key];
						global::System.Collections.Generic.Dictionary<string, int> dictionary = new global::System.Collections.Generic.Dictionary<string, int>();
						MusicClearStatus musicClearStatus;
						int num3;
						if (list.Count >= 1)
						{
							int num2 = 0;
							musicClearStatus = MusicClearStatus.NotClear;
							num3 = 0;
							while (true)
							{
								UserMusicResult userMusicResult = list[num2];
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
								int clearStatusInt = MusicUtility.GetClearStatusInt(userMusicResult);
								int[] array = new int[2];
								int num4 = array.Length;
								array[0] = (int)musicClearStatus;
								array[1] = clearStatusInt;
								musicClearStatus = MusicUtility.GetBetterClearStatus(array);
								if (userMusicResult.playType == PlayType.ToString())
								{
									if (!dictionary.ContainsKey(userMusicResult.playType))
									{
										dictionary.Add(userMusicResult.playType, 1);
									}
									string playType2 = userMusicResult.playType;
									int[] array2 = new int[2];
									int num5 = dictionary[userMusicResult.playType];
									int num6 = array2.Length;
									array2[0] = num5;
									array2[1] = clearStatusInt;
									global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
									dictionary[playType2] = MusicUtility.GetBetterClearStatusInt(array2);
									int highScore = userMusicResult.highScore;
									num3 = ((highScore <= num3) ? num3 : highScore);
								}
								if (num2 + 1 >= list.Count)
								{
									break;
								}
								num2++;
							}
						}
						else
						{
							musicClearStatus = MusicClearStatus.NotClear;
							num3 = 0;
						}
						foreach (global::System.Collections.Generic.KeyValuePair<string, int> item in dictionary)
						{
							if (!PlayTypeClearStatusTable.ContainsKey(item.Key))
							{
								PlayTypeClearStatusTable.Add(value: new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>(), key: item.Key);
							}
							bool flag = PlayTypeClearStatusTable[item.Key].ContainsKey(key);
							global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>> dictionary2 = PlayTypeClearStatusTable;
							if (flag)
							{
								dictionary2[item.Key][key] = item.Value;
							}
							else
							{
								dictionary2[item.Key].Add(key, item.Value);
							}
						}
						SetupClearStatus(key, musicClearStatus, num3, isReleasedDifficulty: true);
					}
					SetupSRankScore();
				}
				else
				{
					object[] array3 = new object[1];
					object obj = MasterMusicAll.Id;
					string formatMessage;
					if (obj != null)
					{
						array3[0] = obj;
						formatMessage = "Not Found Master Music Difficulties. musicId.{0}";
					}
					else
					{
						array3[0] = obj;
						formatMessage = "Not Found Master Music Difficulties. musicId.{0}";
					}
					global::CP.LogUtility.LogError(formatMessage, array3);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Not Found Master Music All");
			}
		}

		public void SetupData(DefaultMusicType defaultMusicType)
		{
			MasterMusicAllModel masterMusicAllModel = MasterMusicAll;
			DefaultMusicType = defaultMusicType;
			if (masterMusicAllModel != null)
			{
				if (masterMusicAllModel.MusicDifficulties != null)
				{
					MasterMusicCollaboration = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicCollaboration(MasterMusicAll.Music.MusicCollaborationId);
					SetupUserData();
					CreatorName = MusicUtility.GetCreatorInfoStr(MasterMusicAll.ArtistName);
					SetMasterMusicVocal(defaultMusicType);
					SetupAprilFool();
					int num = MusicUtility.MusicDifficultySize();
					SetupPlayLevelTable(num);
					NotScoreS = true;
					ClearStatusTable = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.MusicClearStatus>(num);
					PlayTypeClearStatusTable = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>>();
					HighScoreTable = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>(num);
					ReleasedTable = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, bool>(num);
					if (UserMusic == null)
					{
						return;
					}
					global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> readOnlyDictionary = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicResults(UserMusic.musicId);
					if (readOnlyDictionary == null)
					{
						readOnlyDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>>();
					}
					foreach (MusicDifficulty key in readOnlyDictionary.Keys)
					{
						global::System.Collections.Generic.List<global::Sekai.UserMusicResult> list = readOnlyDictionary[key];
						global::System.Collections.Generic.Dictionary<string, int> dictionary = new global::System.Collections.Generic.Dictionary<string, int>();
						MusicClearStatus musicClearStatus;
						int highScore2;
						if (list.Count >= 1)
						{
							int num2 = 0;
							musicClearStatus = MusicClearStatus.NotClear;
							int num3 = 0;
							int highScore;
							while (true)
							{
								UserMusicResult userMusicResult = list[num2];
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
								int clearStatusInt = MusicUtility.GetClearStatusInt(userMusicResult);
								int[] array = new int[2];
								int num4 = array.Length;
								array[0] = (int)musicClearStatus;
								array[1] = clearStatusInt;
								musicClearStatus = MusicUtility.GetBetterClearStatus(array);
								if (!dictionary.ContainsKey(userMusicResult.playType))
								{
									dictionary.Add(userMusicResult.playType, 1);
								}
								string playType = userMusicResult.playType;
								int[] array2 = new int[2];
								int num5 = dictionary[userMusicResult.playType];
								int num6 = array2.Length;
								array2[0] = num5;
								array2[1] = clearStatusInt;
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
								dictionary[playType] = MusicUtility.GetBetterClearStatusInt(array2);
								highScore = userMusicResult.highScore;
								if (num2 + 1 >= list.Count)
								{
									break;
								}
								int num7 = num2 + 1;
								num3 = ((highScore <= num3) ? num3 : highScore);
								num2 = num7;
							}
							if (dictionary == null)
							{
								throw new global::System.NullReferenceException();
							}
							highScore2 = ((highScore <= num3) ? num3 : highScore);
						}
						else
						{
							musicClearStatus = MusicClearStatus.NotClear;
							highScore2 = 0;
						}
						foreach (global::System.Collections.Generic.KeyValuePair<string, int> item in dictionary)
						{
							if (!PlayTypeClearStatusTable.ContainsKey(item.Key))
							{
								PlayTypeClearStatusTable.Add(value: new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>(), key: item.Key);
							}
							bool flag = PlayTypeClearStatusTable[item.Key].ContainsKey(key);
							global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>> dictionary2 = PlayTypeClearStatusTable;
							if (flag)
							{
								dictionary2[item.Key][key] = item.Value;
							}
							else
							{
								dictionary2[item.Key].Add(key, item.Value);
							}
						}
						SetupClearStatus(key, musicClearStatus, highScore2, isReleasedDifficulty: true);
					}
					SetupSRankScore();
				}
				else
				{
					object[] array3 = new object[1];
					object obj = MasterMusicAll.Id;
					string formatMessage;
					if (obj != null)
					{
						array3[0] = obj;
						formatMessage = "Not Found Master Music Difficulties. musicId.{0}";
					}
					else
					{
						array3[0] = obj;
						formatMessage = "Not Found Master Music Difficulties. musicId.{0}";
					}
					global::CP.LogUtility.LogError(formatMessage, array3);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Not Found Master Music All");
			}
		}

		private void SetupUserData()
		{
			UserMusic = global::System.Array.Find(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics, (UserMusic t) =>
			{
				MasterMusicAllModel masterMusicAllModel = MasterMusicAll;
				return t.musicId == masterMusicAllModel.Music.Id;
			});
			UserMusicAchievements = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMusicAchievementsOf(MasterMusicAll.Music.Id);
		}

		private void SetupAprilFool()
		{
			if (!SpecialSeasonUtility.IsAprilFool())
			{
				return;
			}
			int? aprilFoolVocalId = SpecialSeasonUtility.GetAprilFoolVocalId(MasterMusicAll.Music.Id);
			if (!aprilFoolVocalId.HasValue)
			{
				MasterMusicVocal currentSpecialSeasonMusicVocal = SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal(MasterMusicAll.MasterMusicAll);
				if (currentSpecialSeasonMusicVocal != null)
				{
					aprilFoolVocalId = currentSpecialSeasonMusicVocal.id;
					SpecialSeasonUtility.SetAprilFoolVocalId(MasterMusicAll.Music.Id, aprilFoolVocalId.Value);
					if (aprilFoolVocalId.HasValue)
					{
						bool flag = SetMasterMusicVocal(aprilFoolVocalId.Value);
					}
				}
			}
			else
			{
				bool flag = SetMasterMusicVocal(aprilFoolVocalId.Value);
			}
		}

		private void SetupPlayLevelTable(int validDifficultyCount)
		{
			PlayLevelTable = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int>(validDifficultyCount);
			MasterMusicAllModel masterMusicAllModel = MasterMusicAll;
			for (int num = 0; num < masterMusicAllModel.MusicDifficulties.Count; num++)
			{
				MasterMusicDifficultyModel masterMusicDifficultyModel = MasterMusicAll.MusicDifficulties[num];
				bool flag = PlayLevelTable.ContainsKey(masterMusicDifficultyModel.MusicDifficulty);
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int> dictionary = PlayLevelTable;
				MusicDifficulty musicDifficulty = masterMusicDifficultyModel.MusicDifficulty;
				int playLevel = masterMusicDifficultyModel.PlayLevel;
				if (flag)
				{
					dictionary[musicDifficulty] = playLevel;
				}
				else
				{
					dictionary.Add(musicDifficulty, playLevel);
				}
				masterMusicAllModel = MasterMusicAll;
			}
		}

		private void SetupClearStatus(MusicDifficulty musicDifficulty, MusicClearStatus clearStatus, int highScore, bool isReleasedDifficulty)
		{
			bool flag = ClearStatusTable.ContainsKey(musicDifficulty);
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.MusicClearStatus> dictionary = ClearStatusTable;
			if (flag)
			{
				dictionary[musicDifficulty] = clearStatus;
			}
			else
			{
				dictionary.Add(musicDifficulty, clearStatus);
			}
			bool flag2 = HighScoreTable.ContainsKey(musicDifficulty);
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, int> dictionary2 = HighScoreTable;
			if (flag2)
			{
				dictionary2[musicDifficulty] = highScore;
			}
			else
			{
				dictionary2.Add(musicDifficulty, highScore);
			}
			bool flag3 = ReleasedTable.ContainsKey(musicDifficulty);
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, bool> dictionary3 = ReleasedTable;
			if (flag3)
			{
				dictionary3[musicDifficulty] = isReleasedDifficulty;
			}
			else
			{
				dictionary3.Add(musicDifficulty, isReleasedDifficulty);
			}
		}

		private void SetupSRankScore()
		{
			MasterMusicAchievement[] musicAchievements = MasterMusicAll.MusicAchievements;
			if (musicAchievements.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MasterMusicAchievement masterMusicAchievement = musicAchievements[(nint)num];
				if (!(masterMusicAchievement.musicAchievementType != "score_rank") && !(masterMusicAchievement.musicAchievementTypeValue != "RANK_S"))
				{
					UserMusicAchievement[] array = UserMusicAchievements;
					int num3 = array.Length;
					if (num3 >= 1)
					{
						int num4 = 0;
						long num5 = 0L;
						while (true)
						{
							if (num3 == num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							UserMusicAchievement userMusicAchievement = array[(nint)num5];
							if (userMusicAchievement.musicId == SelectedId && masterMusicAchievement.id == userMusicAchievement.musicAchievementId)
							{
								NotScoreS = false;
								break;
							}
							if (num3 == num4 + 1)
							{
								break;
							}
							num5 = (uint)(num4 + 1);
							num4++;
						}
					}
				}
				if (num2 + 1 >= musicAchievements.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdateTypes(MusicPlayType playType, LiveType liveType, DefaultMusicType defaultMusicType)
		{
			LiveType = liveType;
			PlayType = playType;
			SetMasterMusicVocal(defaultMusicType);
			global::UnityEngine.Debug.Log("... PlayType/LiveType/DefaultMusicTypeを更新する");
		}

		public void UpdateTypes(MusicPlayType playType, LiveType liveType)
		{
			LiveType = liveType;
			PlayType = playType;
		}

		public void SetMasterMusicVocal(DefaultMusicType defaultMusicType)
		{
			bool flag = MusicSettingDataList.LoadFromStorage().MusicSettings.TryGetValue(SelectedId, out var value);
			if (value != null && value.VocalId != 0 && UserMusic != null)
			{
				int num = SpecialSeasonUtility.GetCurrentSpecialSeason()?.id ?? 0;
				MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(value.VocalId);
				if (SpecialSeasonUtility.IsAprilFool())
				{
					bool flag2 = SetMasterMusicVocal(value.VocalId);
					return;
				}
				if (num == masterMusicVocal.specialSeasonId)
				{
					bool flag2 = SetMasterMusicVocal(value.VocalId);
					return;
				}
			}
			MasterMusicVocalModel masterMusicVocal2 = MusicUtility.GetMasterMusicVocal(MasterMusicAll, defaultMusicType);
			if (masterMusicVocal2 != null)
			{
				bool flag2 = SetMasterMusicVocal(masterMusicVocal2.Id);
			}
		}

		public bool SetMasterMusicVocal(int vocalId)
		{
			if (MasterMusicAll != null)
			{
				MasterMusicVocal = null;
				MasterMusicAllModel masterMusicAllModel = MasterMusicAll;
				for (int num = 0; num < masterMusicAllModel.MusicVocals.Count; num++)
				{
					MasterMusicVocalModel masterMusicVocalModel = MasterMusicAll.MusicVocals[num];
					if (masterMusicVocalModel.Id == vocalId)
					{
						MasterMusicVocal = masterMusicVocalModel;
					}
					masterMusicAllModel = MasterMusicAll;
				}
				MasterMusicVocalModel masterMusicVocalModel2 = MasterMusicVocal;
				MasterMusicVocalModel masterMusicVocalModel3;
				object[] array;
				if (masterMusicVocalModel2 != null)
				{
					masterMusicVocalModel3 = masterMusicVocalModel2;
				}
				else
				{
					global::CP.LogUtility.LogError("Not Found Master Music Vocal. musicId.{0} vocalId.{1} 指定のvocalIdのMasterMusiVocalが見つからないかったので設定できるMasterMusicVocalを指定します。", MasterMusicAll.Music.Id, vocalId);
					MasterMusicVocal = MasterMusicAll.MusicVocals.FirstOrDefault();
					masterMusicVocalModel3 = MasterMusicVocal;
					if (masterMusicVocalModel3 == null)
					{
						array = new object[1];
						object obj = MasterMusicAll.Music.Id;
						string formatMessage;
						if (obj != null)
						{
							array[0] = obj;
							formatMessage = "このmusicIdのMasterMusicVocalが見つかりませんでした. musicId.{0}";
						}
						else
						{
							array[0] = obj;
							formatMessage = "このmusicIdのMasterMusicVocalが見つかりませんでした. musicId.{0}";
						}
						global::CP.LogUtility.LogError(formatMessage, array);
						return false;
					}
				}
				global::System.Collections.Generic.List<global::Sekai.MasterMusicVocalCharacterModel> characters = masterMusicVocalModel3.Characters;
				if ((characters != null && characters.Count != 0) || masterMusicVocalModel3.MusicVocalType == MusicVocalType.instrumental)
				{
					VocalName = masterMusicVocalModel3.VocalText;
					UserMusic userMusic = UserMusic;
					IsReleasedMusic = false;
					if (userMusic != null)
					{
						global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> userMusicVocals = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(UserMusic.musicId);
						if (userMusicVocals == null || userMusicVocals.FirstOrDefault((UserMusicVocal x) =>
						{
							MasterMusicVocalModel masterMusicVocalModel4 = MasterMusicVocal;
							return x.musicVocalId == masterMusicVocalModel4.Id;
						}) == null)
						{
							if (MasterMusicVocal.SpecialSeasonId >= 1)
							{
								IsReleasedMusic = true;
								return masterMusicVocalModel2 != null;
							}
							MasterReleaseConditionMusic = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(MasterMusicVocal.ReleaseConditionId);
							if (MasterReleaseConditionMusic != null)
							{
								return masterMusicVocalModel2 != null;
							}
							array = new object[2] { MasterMusicAll.Id, null };
							object obj2 = MasterMusicVocal.Id;
							if (obj2 != null)
							{
								array[1] = obj2;
								global::CP.LogUtility.LogError("Not Found Master Release Condition. musicId.{0} vocalId.{1}", array);
								return false;
							}
							array[1] = obj2;
							global::CP.LogUtility.LogError("Not Found Master Release Condition. musicId.{0} vocalId.{1}", array);
							return false;
						}
						IsReleasedMusic = true;
						return masterMusicVocalModel2 != null;
					}
					MasterReleaseConditionMusic = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(MasterMusicAll.Music.ReleaseConditionId);
					if (MasterReleaseConditionMusic != null)
					{
						return masterMusicVocalModel2 != null;
					}
					array = new object[1];
					object obj3 = MasterMusicAll.Id;
					if (obj3 != null)
					{
						array[0] = obj3;
						global::CP.LogUtility.LogError("Not Found Master Release Condition. musicId.{0}", array);
						return false;
					}
					array[0] = obj3;
					global::CP.LogUtility.LogError("Not Found Master Release Condition. musicId.{0}", array);
					return false;
				}
				array = new object[2]
				{
					MasterMusicAll.Music.Id,
					null
				};
				object obj4 = vocalId;
				if (obj4 != null)
				{
					array[1] = obj4;
					global::CP.LogUtility.LogError("Not Found Master Music Vocal Characters. musicId.{0} vocalId.{1}", array);
					return false;
				}
				array[1] = obj4;
				global::CP.LogUtility.LogError("Not Found Master Music Vocal Characters. musicId.{0} vocalId.{1}", array);
				return false;
			}
			global::CP.LogUtility.LogError("Not Found Master Music All");
			return false;
		}

		public bool ExistsUserMusic()
		{
			return UserMusic != null;
		}

		public bool ExistsDifficulty(MusicDifficulty difficultyType)
		{
			if (PlayLevelTable.ContainsKey(difficultyType))
			{
				return GetPlayLevel(difficultyType) > 0;
			}
			return false;
		}

		public int GetPlayLevel(MusicDifficulty difficultyType)
		{
			if (PlayLevelTable.TryGetValue(difficultyType, out var value))
			{
				return value;
			}
			if (difficultyType != MusicDifficulty.none)
			{
				return 0;
			}
			object[] array = new object[2] { MasterMusicAll.Id, null };
			object obj = MusicDifficulty.none;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("定義外の楽曲難易度. musicId.{0} difficultyType.{1}", array);
				return -1;
			}
			array[1] = obj;
			global::CP.LogUtility.LogError("定義外の楽曲難易度. musicId.{0} difficultyType.{1}", array);
			return -1;
		}

		public MusicClearStatus GetClearStatus(MusicDifficulty difficultyType)
		{
			if (ClearStatusTable.TryGetValue(difficultyType, out var value))
			{
				return value;
			}
			if (difficultyType != MusicDifficulty.none)
			{
				return MusicClearStatus.NotClear;
			}
			object[] array = new object[2] { MasterMusicAll.Id, null };
			object obj = MusicDifficulty.none;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("定義外の楽曲難易度. musicId.{0} difficultyType.{1}", array);
				return MusicClearStatus.Undefined;
			}
			array[1] = obj;
			global::CP.LogUtility.LogError("定義外の楽曲難易度. musicId.{0} difficultyType.{1}", array);
			return MusicClearStatus.Undefined;
		}

		public int GetHighScore(MusicDifficulty difficultyType)
		{
			if (HighScoreTable.TryGetValue(difficultyType, out var value))
			{
				return value;
			}
			if (difficultyType != MusicDifficulty.none)
			{
				return 0;
			}
			object[] array = new object[2] { MasterMusicAll.Id, null };
			object obj = MusicDifficulty.none;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("定義外の楽曲難易度. musicId.{0} difficultyType.{1}", array);
				return -1;
			}
			array[1] = obj;
			global::CP.LogUtility.LogError("定義外の楽曲難易度. musicId.{0} difficultyType.{1}", array);
			return -1;
		}

		public bool IsReleased(MusicDifficulty difficultyType)
		{
			bool flag = ReleasedTable.TryGetValue(difficultyType, out var value);
			bool flag2 = IsReleasedMusic;
			return (((!flag) ? ((flag2 ? 1 : 0) & 1) : (((value & flag2) ? 1 : 0) & 1)) & 0xFF) != 0;
		}

		public MusicDifficulty GetSelectedCellTournamentMusicDifficulty()
		{
			MasterMusicAllModel masterMusicAllModel = MasterMusicAll;
			int num = 0;
			while (num < masterMusicAllModel.MusicDifficulties.Count)
			{
				MasterMusicDifficultyModel masterMusicDifficultyModel = MasterMusicAll.MusicDifficulties[num];
				{
					masterMusicAllModel = MasterMusicAll;
					num++;
					continue;
				}
				return masterMusicDifficultyModel.MusicDifficulty;
			}
			global::CP.LogUtility.LogError("指定楽曲難易度が見つかりませんでした、マスタを確認してください。");
			return MusicDifficulty.none;
		}

		public bool IsTargetMVFilterType(MasterMusicAllModel musicAll, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
		{
			MusicSelectMVFilterType[] source = ((unCheckedFilterMVTypes == null) ? global::System.Array.Empty<MusicSelectMVFilterType>() : unCheckedFilterMVTypes);
			MusicSelectMVFilterType[] musicSelectMVFilterTypeValues = MusicSelectMVFilterTypeValues;
			if (musicSelectMVFilterTypeValues.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					if ((uint)num >= (uint)musicSelectMVFilterTypeValues.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MusicSelectMVFilterType filterType = musicSelectMVFilterTypeValues[(nint)num];
					if (!source.Any((MusicSelectMVFilterType type) => filterType == type))
					{
						MusicSelectMVFilterType musicSelectMVFilterType = filterType;
						if ((uint)musicSelectMVFilterType <= 3u)
						{
							switch (musicSelectMVFilterType)
							{
							case MusicSelectMVFilterType.None:
								if (musicAll.Music.HasAnyMusicVideo)
								{
									break;
								}
								return true;
							case MusicSelectMVFilterType.OriginalMV:
								if (!musicAll.Music.HasOriginalMusicVideo)
								{
									break;
								}
								return true;
							case MusicSelectMVFilterType.MV2D:
								if (!musicAll.Music.Has2DMusicVideo)
								{
									break;
								}
								return true;
							default:
								if (!musicAll.Music.HasMusicVideo)
								{
									break;
								}
								return true;
							}
						}
					}
					if (num + 1L >= musicSelectMVFilterTypeValues.Length)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}

		public MasterReleaseCondition GetMasterReleaseCondition()
		{
			if (IsReleasedMusic)
			{
				if (IsReleased(MusicDifficulty.master))
				{
					return null;
				}
				return MasterReleaseConditionDifficultyMaster;
			}
			return MasterReleaseConditionMusic;
		}

		public bool IsTargetClearFilterType(MusicDifficulty difficultyType, MusicSelectClearFilterType clearFilterType)
		{
			if ((uint)clearFilterType <= 4u)
			{
				return clearFilterType switch
				{
					MusicSelectClearFilterType.NotAP => GetClearStatus(difficultyType) < MusicClearStatus.AllPerfect, 
					MusicSelectClearFilterType.NotScoreS => NotScoreS, 
					MusicSelectClearFilterType.NotFullCombo => GetClearStatus(difficultyType) < MusicClearStatus.FullCombo, 
					MusicSelectClearFilterType.NotClear => GetClearStatus(difficultyType) == MusicClearStatus.NotClear, 
					_ => true, 
				};
			}
			return false;
		}

		private bool IsClear(int clearStatus)
		{
			return clearStatus > 1;
		}
	}
}
