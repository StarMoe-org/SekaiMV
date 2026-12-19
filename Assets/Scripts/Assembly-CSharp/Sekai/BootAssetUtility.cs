using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.Live.Model;

namespace Sekai
{
	public static class BootAssetUtility
	{
		public static global::System.Collections.Generic.List<string> GetPrePreDownloadAssetBundleNameList(BootDataBase bootData)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (bootData != null)
			{
				if (!(bootData is LiveBootDataBase))
				{
					return list;
				}
				LiveBootDataBase liveBootDataBase = bootData as LiveBootDataBase;
				MasterMusic music = liveBootDataBase.MusicData.Music;
				if (music == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (liveBootDataBase.MusicCategory != MusicCategory.mv)
				{
					return list;
				}
				list.Add(AssetBundleNames.GetMusicVideoDataBundleName(music.id));
			}
			return list;
		}

		public static global::System.Collections.Generic.List<string> GetPreDownloadAssetBundleNameList(BootDataBase bootData)
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (bootData != null)
			{
				if (bootData is LiveBootDataBase)
				{
					LiveBootDataBase liveBootDataBase = bootData as LiveBootDataBase;
					int id = liveBootDataBase.MusicData.Music.id;
					MusicCategory musicCategory = liveBootDataBase.MusicCategory;
					bool flag2;
					if ((uint)musicCategory <= 4u)
					{
						string item;
						switch (musicCategory)
						{
						case MusicCategory.original:
						{
							bool flag4 = hashSet.Add(AssetBundleNames.GetLive2dModeBackGroundAssetBundleName("default"));
							item = AssetBundleNames.Get2DModeOriginalMVAssetBundleName(id.ToString("0000"));
							goto IL_02c4;
						}
						case MusicCategory.image:
						{
							bool flag3 = hashSet.Add(AssetBundleNames.GetLive2dModeBackGroundAssetBundleName("default"));
							item = AssetBundleNames.Get2DModeImageAssetBundleName(id.ToString("0000"));
							goto IL_02c4;
						}
						case MusicCategory.mv_2d:
						{
							bool flag = hashSet.Add(AssetBundleNames.GetLive2dModeBackGroundAssetBundleName("default"));
							flag2 = hashSet.Add(AssetBundleNames.Get2DModeSekaiMVAssetBundleNameByMusicData(liveBootDataBase.MusicData));
							return hashSet.ToList();
						}
						default:
							AddMusicVideoPreDownloadAssetBundleNameList(liveBootDataBase, hashSet, id);
							return hashSet.ToList();
						case MusicCategory.none:
							break;
							IL_02c4:
							flag2 = hashSet.Add(item);
							return hashSet.ToList();
						}
					}
					flag2 = hashSet.Add(AssetBundleNames.GetLive2dModeBackGroundAssetBundleName("default"));
				}
				else
				{
					{
						return hashSet.ToList();
					}
					
				}
			}
			return hashSet.ToList();
		}

		private static void AddMusicVideoPreDownloadAssetBundleNameList(BootDataBase bootData, global::System.Collections.Generic.HashSet<string> datas, int musicId)
		{
			if (bootData != null)
			{
				string musicVideoDataBundleName = AssetBundleNames.GetMusicVideoDataBundleName(musicId);
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(musicVideoDataBundleName))
				{
					global::Sekai.Core.MusicVideoData musicVideoData = AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(musicVideoDataBundleName, "data", disposeAssetBundle: true);
					int[] childIds = musicVideoData.CutinInfo.ChildIds;
					if (childIds == null || childIds.Length == 0)
					{
						return;
					}
					if (!CutInControlUtility.CheckCutInSupported(bootData, childIds))
					{
						datas.Add(musicVideoDataBundleName);
						return;
					}
					int[] childIds2 = musicVideoData.CutinInfo.ChildIds;
					for (long num = 0L; num < childIds2.Length; num++)
					{
						bool flag = datas.Add(AssetBundleNames.GetMusicVideoDataBundleName(childIds2[(nint)num]));
						childIds2 = musicVideoData.CutinInfo.ChildIds;
					}
				}
				else
				{
					datas.Add(musicVideoDataBundleName);
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"bootDataがnullです。 musicId = {musicId}");
			}
		}

		public static global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList(BootDataBase bootData)
		{
			if (bootData != null)
			{
				if (bootData is LiveBootDataBase)
				{
					return GetDownloadAssetBundleNameList(bootData as LiveBootDataBase);
				}
				{
					return null;
				}
				
			}
			return null;
		}

		private static global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList(LiveBootDataBase liveBootData)
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (liveBootData.MusicCategory != MusicCategory.mv)
			{
				hashSet.UnionWith(from x in liveBootData.DeckData.Members
					where x != null
					select x.GetMemberCutOutAssetBundleName());
			}
			else
			{
				hashSet = GetMusicVideoDownloadAssetBundleNameList(liveBootData);
			}
			global::System.Collections.Generic.IEnumerable<string> enumerable = liveBootData.LiveEventData?.Cutins.SelectMany((CutinData x) => x.GetAssetBundleNames());
			if (enumerable == null)
			{
				enumerable = global::System.Array.Empty<string>();
			}
			hashSet.UnionWith(enumerable);
			bool flag = hashSet.Add(global::Sekai.Live.LiveConfig.NoteBundleName);
			bool flag2 = hashSet.Add(global::Sekai.Live.LiveConfig.EffectBundleName);
			bool flag3 = hashSet.Add(global::Sekai.Live.LiveConfig.ResultBundleName);
			bool flag4 = hashSet.Add(global::Sekai.Live.LiveConfig.CutinBundleName);
			bool flag5 = hashSet.Add(AssetBundleNames.GetLiveMusicName(liveBootData.MusicData.Vocal.assetbundleName));
			bool flag6 = hashSet.Add(AssetBundleNames.GetLiveMusicScoreName("tutorial"));
			bool flag7 = hashSet.Add(AssetBundleNames.GetMusicJacketName(liveBootData.MusicData.Music.assetbundleName));
			bool flag8 = hashSet.Add(AssetBundleNames.GetCharacterThumbnailName());
			bool flag9 = hashSet.Add(AssetBundleNames.GetLiveSEBundleName("default"));
			LiveMusicData musicData = liveBootData.MusicData;
			bool flag10 = hashSet.Add(new global::Sekai.Live.Model.LiveSEAssetBundleModel(musicData.CollaboModeState, musicData.CollaborationMode).AssetBundleName);
			bool flag11 = hashSet.Add(global::Sekai.Live.LiveConfig.FeverBundleName);
			if (EventUtility.CheckPlayableInSession)
			{
				MasterEvent masterEventInSession = EventUtility.GetMasterEventInSession();
				(string, string) eventIconAssetPath = EventUtility.GetEventIconAssetPath(masterEventInSession, EventUtility.EventIconType.Point, EventUtility.EventIconSize.L);
				(string, string) eventIconAssetPath2 = EventUtility.GetEventIconAssetPath(masterEventInSession, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.L);
				bool flag12 = hashSet.Add(eventIconAssetPath.Item1);
				bool flag13 = hashSet.Add(eventIconAssetPath2.Item1);
				bool flag14 = hashSet.Add(AssetBundleNames.GetEventLogoBundleName(masterEventInSession.assetbundleName));
				bool flag15 = hashSet.Add(AssetBundleNames.GetEventScreenBundleName(masterEventInSession.assetbundleName));
			}
			return hashSet.ToList();
		}

		public static global::System.Collections.Generic.HashSet<string> GetMusicVideoDownloadAssetBundleNameList(LiveBootDataBase liveBootData, bool isEpisodeMusicVideo = false)
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			int musicId;
			global::Sekai.Core.MusicVideoData musicVideoData = AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(AssetBundleNames.GetMusicVideoDataBundleName(musicId = liveBootData.MusicData.Music.id), "data");
			if (musicVideoData == null)
			{
				global::CP.LogUtility.LogError($"MusicVideoDataのロードに失敗しました : musicId = {musicId}");
			}
			else
			{
				int[] childIds = musicVideoData.CutinInfo.ChildIds;
				int num = childIds?.Length ?? 0;
				bool flag = CutInControlUtility.CheckCutInSupported(liveBootData, childIds);
				global::Sekai.Core.MusicVideoData[] array = new global::Sekai.Core.MusicVideoData[flag ? num : 0];
				if ((flag ? num : 0) >= 1)
				{
					long num2 = 8L;
					long num3 = 0L;
					while (true)
					{
						int[] childIds2 = musicVideoData.CutinInfo.ChildIds;
						if (childIds2 != null)
						{
							int num4 = childIds2[(nint)(num2 + -8L)];
							global::Sekai.Core.MusicVideoData musicVideoData2 = AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(AssetBundleNames.GetMusicVideoDataBundleName(num4), "data");
							if (array == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (musicVideoData2 is not null && !(musicVideoData2 is global::Sekai.Core.MusicVideoData))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							if ((uint)(num2 + -8L) >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[(nint)num3] = musicVideoData2;
							if ((uint)(num2 + -8L) >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (array[(nint)num3] == null)
							{
								global::CP.LogUtility.LogError(string.Format("カットインのMusicVideoDataのロードに失敗しました {0}={1}", "cutInId", num4));
							}
						}
						if (0L - ((!flag) ? 0L : ((uint)num)) + (num2 + 1L) == 8L)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
				bool flag2 = Add3DCutinBundleName(musicVideoData, hashSet, array, isEpisodeMusicVideo);
				hashSet.UnionWith(global::Sekai.Live.LiveConfig.TimelineBundleNames.Select((string x) => AssetBundleNames.GetLiveTimelinelName(musicId, x)));
				ApplicationLocalSettings localSettings = ApplicationLocalSettings.LoadFromStorage();
				MasterMusicAll masterMusicAllAt = MusicUtility.GetMasterMusicAllAt(liveBootData.MusicData.Music.id);
				liveBootData.LiveModelData.Members = CreateMembers(liveBootData, musicVideoData.CharacterInfos, masterMusicAllAt, localSettings);
				if (!isEpisodeMusicVideo)
				{
					if (array.IsNullOrEmpty())
					{
						liveBootData.LiveModelData.CutInMembers = global::System.Array.Empty<LiveCharacterModelData>();
					}
					else
					{
						bool flag3 = array[0].Id.ToString().StartsWith("2");
						liveBootData.LiveModelData.CutInMembers = ((!flag3) ? global::Sekai.Core.CutInMemberFactory.CreateAnotherCutInMembers(liveBootData, array) : global::Sekai.Core.CutInMemberFactory.CreateNormalCutInMembers(liveBootData, musicVideoData.CharacterInfos, array));
					}
				}
				else
				{
					liveBootData.LiveModelData.CutInMembers = global::System.Array.Empty<LiveCharacterModelData>();
				}
				hashSet.UnionWith(liveBootData.LiveModelData.Members.Where((LiveCharacterModelData x) => x != null).SelectMany((LiveCharacterModelData x) => x.GetAssetBundleNames()));
				LiveModelData liveModelData = liveBootData.LiveModelData;
				long num5 = 0L;
				int num6 = 0;
				while (num5 < liveModelData.CutInMembers.Length)
				{
					if (global::Sekai.Core.Live.CutInFlags.IsCutInActive(num6))
					{
						LiveCharacterModelData liveCharacterModelData = liveBootData.LiveModelData.CutInMembers[(nint)num5];
						if (liveCharacterModelData != null)
						{
							hashSet.UnionWith(liveCharacterModelData.GetAssetBundleNames());
						}
					}
					liveModelData = liveBootData.LiveModelData;
					num5++;
					num6++;
				}
				bool flag4 = hashSet.Add(AssetBundleNames.GetLiveCharacterWaterEyePresetTableName());
				bool flag5 = hashSet.Add(AssetBundleNames.GetWaterCausticsProjectorBundleName());
				bool flag6 = hashSet.Add(AssetBundleNames.GetLiveStageModelName(musicVideoData.StageInfo.Id.ToString("0000")));
				if (musicVideoData.StageInfo.OverrideTexture)
				{
					bool flag7 = hashSet.Add(AssetBundleNames.GetLiveStageOverrideTextureName(musicVideoData.Id));
				}
				bool flag8 = hashSet.Add(AssetBundleNames.GetLivePenlightModelName(musicVideoData.StageInfo.PenlightInfo.Id));
				hashSet.UnionWith(musicVideoData.StageInfo.StageDecorationInfos.Select((global::Sekai.Core.StageDecorationInfo x) => AssetBundleNames.GetLiveStageDecorationModelName(x.Id)));
				if (musicVideoData.PostEffectInfo.EnableMeshFlarePara)
				{
					bool flag9 = hashSet.Add(AssetBundleNames.GetLiveMeshFlareParaTexDataFolderPath(musicVideoData.Id));
					flag2 = true;
				}
				if (musicVideoData.StageInfo.EnableHeightFog)
				{
					bool flag10 = hashSet.Add(AssetBundleNames.GetLiveHeightFogPath(musicVideoData.Id));
				}
				if (flag2)
				{
					bool flag11 = hashSet.Add(AssetBundleNames.GetLiveMeshFlareParaControllerFolderPath());
				}
				hashSet.UnionWith(musicVideoData.CharacterInfos.SelectMany((global::Sekai.Core.CharacterInfo x) => global::System.Linq.Enumerable.Select(x.MusicItemInfos, (global::Sekai.Core.MusicItemInfo y) => AssetBundleNames.GetLiveMusicItemModelName(y.Id.ToString("0000")))));
				int num7 = array.Length;
				if (num7 != 0 && num7 >= 1)
				{
					long num8 = 0L;
					int num9 = 0;
					while (true)
					{
						hashSet.UnionWith(array[(nint)num8].CharacterInfos.SelectMany((global::Sekai.Core.CharacterInfo x) => global::System.Linq.Enumerable.Select(x.MusicItemInfos, (global::Sekai.Core.MusicItemInfo y) => AssetBundleNames.GetLiveMusicItemModelName(y.Id.ToString("0000")))));
						if (num9 + 1 >= array.Length)
						{
							break;
						}
						num8++;
						num9++;
					}
				}
				if (musicVideoData.CameraInfo.HasCameraDecoration)
				{
					bool flag12 = hashSet.Add(AssetBundleNames.GetLiveCameraDecorationModelName(musicVideoData.Id));
				}
			}
			return hashSet;
		}

		private static LiveCharacterModelData[] CreateMembers(LiveBootDataBase liveBootData, global::Sekai.Core.CharacterInfo[] characterInfos, MasterMusicAll music, ApplicationLocalSettings localSettings)
		{
			LiveModelData liveModelData = liveBootData.LiveModelData;
			if (liveModelData.OriginalMember)
			{
				int num = characterInfos.Length;
				if (num != 0)
				{
					liveModelData.Members = new LiveCharacterModelData[num];
					int num2 = characterInfos.Length;
					if (num2 >= 1)
					{
						long num3 = 0L;
						uint num4 = (uint)num2;
						while (true)
						{
							LiveModelData liveModelData2 = liveBootData.LiveModelData;
							if (liveModelData2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if ((uint)num3 >= num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							LiveCharacterModelData[] members = liveModelData2.Members;
							LiveCharacterModelData liveCharacterModelData = new LiveCharacterModelData(characterInfos[(nint)num3]);
							if (members == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (liveCharacterModelData != null)
							{
								object obj = liveCharacterModelData;
								if (((!members.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							members[(nint)num3] = liveCharacterModelData;
							int num5 = characterInfos.Length;
							if (num3 + 1L >= num5)
							{
								break;
							}
							num3++;
							num4 = (uint)num5;
						}
					}
				}
			}
			int num6 = characterInfos.Length;
			if (num6 != 0)
			{
				int num7 = liveBootData.LiveModelData.Members.Length;
				if (num6 - num7 >= 1)
				{
					global::System.Collections.Generic.List<global::Sekai.Core.CharacterInfo> list = new global::System.Collections.Generic.List<global::Sekai.Core.CharacterInfo>(characterInfos);
					global::System.Collections.Generic.List<global::Sekai.Core.CharacterInfo> list2 = list.Where((global::Sekai.Core.CharacterInfo characterInfo3) => !characterInfo3.IsInsertCharacter).ToList();
					global::System.Collections.Generic.List<global::Sekai.Core.CharacterInfo> list3 = list.Where((global::Sekai.Core.CharacterInfo characterInfo3) => characterInfo3.IsInsertCharacter).ToList();
					LiveCharacterModelData[] array = new LiveCharacterModelData[list.Count];
					LiveCharacterModelData[] members2 = liveBootData.LiveModelData.Members;
					global::System.Array.Copy(members2, array, members2.Length);
					if (list.Count == 26)
					{
						CreateMembersMaxCharacter(array, liveBootData.LiveModelData.Members, list);
						global::Sekai.MVPlayer.MVStage.Arrange(music.id, array, list); // SekaiMV: the other twenty from their slots
						liveBootData.LiveModelData.Members = array;
					}
					else
					{
						bool flag = MusicUtility.TryGetMusicVideoCharactersFrom(music, localSettings.DefaultMusicType, out var videoCharacters);
						global::System.Collections.Generic.Dictionary<int, int> seqTable = new global::System.Collections.Generic.Dictionary<int, int>(videoCharacters.Count);
						if (0 < videoCharacters.Count)
						{
							int num8 = 0;
							while (true)
							{
								(int, UnitType) tuple = CharacterUtility.ParseGameCharacterUnitIdOf(videoCharacters[num8].gameCharacterUnitId);
								if (seqTable.ContainsKey(tuple.Item1))
								{
									global::CP.LogUtility.LogError($"キャラクターID [{tuple.Item1}] が重複しています。");
								}
								else
								{
									seqTable.Add(videoCharacters[num8].gameCharacterUnitId, videoCharacters[num8].dancePriority);
								}
								if (num8 + 1 < videoCharacters.Count)
								{
									num8++;
									continue;
								}
								break;
							}
						}
						list2.Sort((global::Sekai.Core.CharacterInfo a, global::Sekai.Core.CharacterInfo b) =>
						{
							bool flag3 = seqTable.TryGetValue(a.Id, out var value);
							bool flag4 = seqTable.TryGetValue(b.Id, out var value2);
							return (flag3 ? value : 0) - (flag4 ? value2 : 0);
						});
						global::System.Collections.Generic.Stack<int> stack = new global::System.Collections.Generic.Stack<int>();
						if (list2.Count >= 1)
						{
							int num9 = 0;
							while (stack.Count < num6 - num7)
							{
								(int, UnitType) tuple2 = CharacterUtility.ParseGameCharacterUnitIdOf(list2[num9].Id);
								LiveCharacterModelData[] members3 = liveBootData.LiveModelData.Members;
								int num10 = members3.Length;
								int num11 = 0;
								long num12 = 0L;
								bool flag2 = true;
								while (num11 < num10)
								{
									int id = members3[(nint)num12].Character.id;
									int num13 = num11 + 1;
									ulong num14 = (uint)(num11 + 1);
									flag2 = flag2 && id != tuple2.Item1;
									num12 = (long)num14;
									num11 = num13;
								}
								if (flag2)
								{
									stack.Push(num9);
								}
								if (num9 + 1 >= list2.Count)
								{
									break;
								}
								num9++;
							}
						}
						if (stack.Count >= 1)
						{
							int num15 = 0;
							while (true)
							{
								int num16 = liveBootData.LiveModelData.Members.Length;
								LiveCharacterModelData liveCharacterModelData2 = new LiveCharacterModelData(list2[stack.Pop()].Id);
								if (array == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (liveCharacterModelData2 != null && !(liveCharacterModelData2 is LiveCharacterModelData))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array[num15 + num16] = liveCharacterModelData2;
								if (stack.Count <= 0)
								{
									break;
								}
								num15++;
							}
						}
						if (list3.Count < 1)
						{
							liveBootData.LiveModelData.Members = array;
						}
						else
						{
							int num17 = 0;
							while (true)
							{
								if (list2.Count >= 1)
								{
									int num18 = 0;
									long num19 = 0L;
									while (true)
									{
										global::Sekai.Core.CharacterInfo characterInfo = list3[num17];
										global::Sekai.Core.CharacterInfo characterInfo2 = list[num18];
										if (characterInfo.Id != characterInfo2.Id)
										{
											if (num18 + 1 >= list2.Count)
											{
												break;
											}
											num18++;
											num19++;
											continue;
										}
										LiveCharacterModelData liveCharacterModelData3 = array[(nint)num19];
										int count = list2.Count;
										if (liveCharacterModelData3 != null && !(liveCharacterModelData3 is LiveCharacterModelData))
										{
											throw new global::System.ArrayTypeMismatchException();
										}
										array[count + num17] = liveCharacterModelData3;
										break;
									}
								}
								if (num17 + 1 >= list3.Count)
								{
									break;
								}
								num17++;
							}
							liveBootData.LiveModelData.Members = array;
						}
					}
				}
			}
			if (liveBootData.LivePlayMode == LivePlayMode.Challenge)
			{
				ChallengeLiveBootData challengeLiveBootData = liveBootData as ChallengeLiveBootData;
				LiveModelData liveModelData3 = challengeLiveBootData.LiveModelData;
				ChallengeLiveBootData challengeLiveBootData2 = challengeLiveBootData;
				MasterMusic music2 = challengeLiveBootData.MusicData.Music;
				LiveCharacterModelData[] members4 = liveModelData3.Members;
				int selfDancerPosition = music2.selfDancerPosition;
				if ((uint)selfDancerPosition >= (uint)members4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MasterCard masterCard = challengeLiveBootData.DeckData.Members[0].MasterCard;
				int characterId = challengeLiveBootData2.CharacterId;
				int id2 = masterCard.id;
				LiveCharacterModelData liveCharacterModelData4 = members4[selfDancerPosition];
				LiveCharacterModelData liveCharacterModelData5 = new LiveCharacterModelData(characterId, id2);
				if (members4.Length < 1)
				{
					return liveBootData.LiveModelData.Members;
				}
				long num20 = 0L;
				int num21 = 0;
				while (true)
				{
					int id3 = members4[(nint)num20].Character.id;
					if (id3 == characterId)
					{
						LiveCharacterModelData[] members5 = challengeLiveBootData.LiveModelData.Members;
						if (members5 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (liveCharacterModelData4 != null)
						{
							object obj2 = liveCharacterModelData4;
							if (((!members5.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						members5[(nint)num20] = liveCharacterModelData4;
					}
					else if (id3 == liveCharacterModelData4.Character.id)
					{
						LiveCharacterModelData[] members6 = challengeLiveBootData.LiveModelData.Members;
						if (members6 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (liveCharacterModelData5 != null)
						{
							object obj3 = liveCharacterModelData5;
							if (((!members6.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						members6[(nint)num20] = liveCharacterModelData5;
					}
					if (num21 + 1 >= members4.Length)
					{
						break;
					}
					num20 = (uint)(num21 + 1);
					num21++;
				}
				return liveBootData.LiveModelData.Members;
			}
			return liveBootData.LiveModelData.Members;
		}

		private static void CreateMembersMaxCharacter(LiveCharacterModelData[] newMembers, LiveCharacterModelData[] deckMembers, global::System.Collections.Generic.List<global::Sekai.Core.CharacterInfo> originalCharacterInfos)
		{
			global::System.Collections.Generic.List<int> list = (from id in (from x in originalCharacterInfos
					where !x.IsInsertCharacter
					select x.Id).ToList()
				where !deckMembers.Select((LiveCharacterModelData x) => x.Character.id).Contains(id)
				select id).ToList();
			LiveCharacterModelData[] array = deckMembers;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num < array.Length)
				{
					int currentDeckMemberId = deckMembers[(nint)num2].Character.id;
					int num3 = originalCharacterInfos.FindIndex((global::Sekai.Core.CharacterInfo x) =>
					{
						int num6 = currentDeckMemberId;
						return x.Id == num6;
					});
					if (newMembers[num3] == null)
					{
						if ((from m in newMembers
							where m != null
							select m.Character.id).Contains(originalCharacterInfos[num].Id))
						{
							LiveCharacterModelData liveCharacterModelData = new LiveCharacterModelData(list.First());
							if (liveCharacterModelData != null)
							{
								object obj = liveCharacterModelData;
								if (((!newMembers.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									break;
								}
							}
							newMembers[num3] = liveCharacterModelData;
							list.RemoveAt(0);
						}
						else
						{
							LiveCharacterModelData liveCharacterModelData2 = new LiveCharacterModelData(originalCharacterInfos[num]);
							if (liveCharacterModelData2 != null)
							{
								object obj2 = liveCharacterModelData2;
								if (((!newMembers.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							newMembers[num3] = liveCharacterModelData2;
						}
					}
					array = deckMembers;
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				if (newMembers.Length < 1)
				{
					return;
				}
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					if (newMembers[(nint)num4] == null)
					{
						LiveCharacterModelData liveCharacterModelData3 = new LiveCharacterModelData(originalCharacterInfos[num5]);
						if (liveCharacterModelData3 != null)
						{
							object obj3 = liveCharacterModelData3;
							if (((!newMembers.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						newMembers[(nint)num4] = liveCharacterModelData3;
					}
					if (num4 + 1L >= newMembers.Length)
					{
						break;
					}
					num4++;
					num5++;
				}
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public static bool Add3DCutinBundleName(global::Sekai.Core.MusicVideoData mvData, global::System.Collections.Generic.HashSet<string> bundleNameList, global::Sekai.Core.MusicVideoData[] cutinMvDataArray, bool isEpisodeMusicVideo)
		{
			bool result;
			if (!isEpisodeMusicVideo)
			{
				int[] childIds = mvData.CutinInfo.ChildIds;
				if (childIds == null)
				{
					result = false;
				}
				else if (childIds.Length == 0)
				{
					result = false;
				}
				else
				{
					bool flag = bundleNameList.Add(AssetBundleNames.GetLiveTimelinelName(mvData.Id, "cutin"));
					int[] childIds2 = mvData.CutinInfo.ChildIds;
					long num = 0L;
					int num2 = 0;
					result = false;
					while (num < childIds2.Length)
					{
						int mvId = childIds2[(nint)num];
						if (global::Sekai.Core.Live.CutInFlags.IsCutInActive(num2))
						{
							if (cutinMvDataArray[(nint)num] == null)
							{
								global::CP.LogUtility.LogError($"カットインMusicVideoData[{num2}]がロードできていません。関連アセットをダウンロード対象から除外します");
							}
							else
							{
								bundleNameList.UnionWith(AssetBundleNames.Get3DCutinBundleNames(cutinMvDataArray[(nint)num]));
								if (cutinMvDataArray[(nint)num].PostEffectInfo.EnableMeshFlarePara)
								{
									bool flag2 = bundleNameList.Add(AssetBundleNames.GetLiveMeshFlareParaTexDataFolderPath(mvId));
									result = true;
								}
							}
						}
						childIds2 = mvData.CutinInfo.ChildIds;
						num++;
						num2++;
					}
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		public static global::System.Collections.Generic.List<string> GetEpisodeMusicVideoDownloadAssetBundleNameList(LiveBootDataBase liveBootData)
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (liveBootData.MusicCategory == MusicCategory.mv)
			{
				hashSet = GetMusicVideoDownloadAssetBundleNameList(liveBootData, isEpisodeMusicVideo: true);
				bool flag = hashSet.Add(AssetBundleNames.GetLiveMusicName(liveBootData.MusicData.Vocal.assetbundleName));
				bool flag2 = hashSet.Add(AssetBundleNames.GetLiveSEBundleName("default"));
			}
			return hashSet.ToList();
		}

		
	}
}
