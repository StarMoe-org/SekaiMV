using System;
using System.Diagnostics;
using System.Text;
using CP;


namespace Sekai.Core
{
	public abstract class CutInMemberFactory
	{
		public static global::Sekai.LiveCharacterModelData[] CreateNormalCutInMembers(global::Sekai.LiveBootDataBase liveBootData, CharacterInfo[] characterInfos, MusicVideoData[] cutInMusicVideoDataArray)
		{
			int num = cutInMusicVideoDataArray.Length;
			global::Sekai.LiveCharacterModelData[] array;
			if (num != 0)
			{
				global::Sekai.LiveCharacterModelData[] members = liveBootData.LiveModelData.Members;
				if (members != null)
				{
					array = new global::Sekai.LiveCharacterModelData[num];
					int[] array2 = CreateNormalCutInMembersDeckIndex(characterInfos, cutInMusicVideoDataArray, num);
					if (num >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							int num4 = array2[(nint)num2];
							if ((uint)num4 >= (uint)members.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (array == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::Sekai.LiveCharacterModelData liveCharacterModelData = members[num4];
							if (liveCharacterModelData != null && !(liveCharacterModelData is global::Sekai.LiveCharacterModelData))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[(nint)num2] = liveCharacterModelData;
							if (num == num3 + 1)
							{
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
						}
					}
				}
				else
				{
					global::CP.LogUtility.LogError("メインのメンバー情報が存在しません");
					array = global::System.Array.Empty<global::Sekai.LiveCharacterModelData>();
				}
			}
			else
			{
				array = global::System.Array.Empty<global::Sekai.LiveCharacterModelData>();
			}
			return array;
		}

		public static global::Sekai.LiveCharacterModelData[] CreateAnotherCutInMembers(global::Sekai.LiveBootDataBase liveBootData, MusicVideoData[] cutInMusicVideoDataArray)
		{
			int num = cutInMusicVideoDataArray.Length;
			global::Sekai.LiveCharacterModelData[] array;
			if (num != 0)
			{
				global::Sekai.LiveCharacterModelData[] members = liveBootData.LiveModelData.Members;
				if (members != null)
				{
					array = new global::Sekai.LiveCharacterModelData[num];
					// SekaiMV: assign cut-in members from the per-song special cut slot plan (decoupled from fixed cards/characters).
					global::Sekai.MVPlayer.MVSpecialCuts.FillAnotherCutInMembers(liveBootData, cutInMusicVideoDataArray, array, members);
					CreateAnotherCutInMember(cutInMusicVideoDataArray, array, num);
				}
				else
				{
					global::CP.LogUtility.LogError("メインのメンバー情報が存在しません");
					array = global::System.Array.Empty<global::Sekai.LiveCharacterModelData>();
				}
			}
			else
			{
				array = global::System.Array.Empty<global::Sekai.LiveCharacterModelData>();
			}
			return array;
		}

		

		

		private static int[] CreateNormalCutInMembersDeckIndex(CharacterInfo[] characterInfos, MusicVideoData[] cutInMusicVideoDataArray, int cutInCount)
		{
			int[] array = new int[cutInCount];
			int num = cutInMusicVideoDataArray.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num2 == num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					CharacterInfo[] characterInfos2 = cutInMusicVideoDataArray[(nint)num3].CharacterInfos;
					if (characterInfos2.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num4 = characterInfos.Length;
					if (num4 >= 1)
					{
						int id = ((CharacterInfo)characterInfos2[0]).Id;
						int num5 = 0;
						long num6 = 0L;
						while (true)
						{
							if (num4 == num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (((CharacterInfo)characterInfos[(nint)num6]).Id != id)
							{
								if (num4 == num5 + 1)
								{
									break;
								}
								num6 = (uint)(num5 + 1);
								num5++;
								continue;
							}
							array[(nint)num3] = num5;
							break;
						}
					}
					if (num2 + 1 == num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				return array;
			}
			return array;
		}

		private static void CreateAnotherCutInMembersDeck(int musicId, global::Sekai.LiveDeckMember[] deckMembers, MusicVideoData[] cutInMusicVideoDataArray, global::Sekai.LiveCharacterModelData[] cutInMembers, global::Sekai.LiveCharacterModelData[] mainMembers, int cutInCount)
		{
			int num = deckMembers.Length;
			global::Sekai.AnotherCutInCharacterData[] array = new global::Sekai.AnotherCutInCharacterData[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::Sekai.AnotherCutInCharacterData anotherCutInCharacterData = new global::Sekai.AnotherCutInCharacterData(musicId, deckMembers[(nint)num2]);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (anotherCutInCharacterData != null && !(anotherCutInCharacterData is global::Sekai.AnotherCutInCharacterData))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = anotherCutInCharacterData;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				OverrideCharacterSingle(musicId, cutInMusicVideoDataArray, num, array, cutInMembers, mainMembers);
				CreateAnotherCutInMember(cutInMusicVideoDataArray, cutInMembers, cutInCount);
			}
			else
			{
				OverrideCharacterSingle(musicId, cutInMusicVideoDataArray, num, array, cutInMembers, mainMembers);
				CreateAnotherCutInMember(cutInMusicVideoDataArray, cutInMembers, cutInCount);
			}
		}

		private static void OverrideCharacterSingle(int musicId, MusicVideoData[] cutInMusicVideoDataArray, int characterCount, global::Sekai.AnotherCutInCharacterData[] characterDataArray, global::Sekai.LiveCharacterModelData[] cutInMembers, global::Sekai.LiveCharacterModelData[] mainMembers)
		{
			if (characterCount < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				OverrideCharacterOneDeck(musicId, cutInMusicVideoDataArray, characterDataArray[(nint)num], cutInMembers, mainMembers, num2);
				if ((uint)characterCount == num + 1L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private static void OverrideCharacterMulti(int musicId, MusicVideoData[] cutInMusicVideoDataArray, int partyCount, int[] partyToFormationIndex, global::Sekai.AnotherCutInCharacterData[] characterDataArray, global::Sekai.LiveCharacterModelData[] cutInMembers, global::Sekai.LiveCharacterModelData[] mainMembers)
		{
			if (partyCount < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int num2;
				long num3;
				if (num < partyToFormationIndex.Length)
				{
					num2 = partyToFormationIndex[(nint)num];
					num3 = (uint)num2;
				}
				else
				{
					num3 = 4294967295L;
					num2 = -1;
				}
				OverrideCharacterOneMulti(musicId, cutInMusicVideoDataArray, characterDataArray, cutInMembers, mainMembers[(nint)num3], num2);
				if ((uint)partyCount == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		private static void OverrideCharacterOneMulti(int musicId, MusicVideoData[] cutInMusicVideoDataArray, global::Sekai.AnotherCutInCharacterData[] characterDataArray, global::Sekai.LiveCharacterModelData[] cutInMembers, global::Sekai.LiveCharacterModelData member, int formationIndex)
		{
			if (!global::Sekai.DeckUtility.IsMatchCutInCostumeSelect(characterDataArray[formationIndex]))
			{
				return;
			}
			global::Sekai.AnotherCutInCharacterData anotherCutInCharacterData = characterDataArray[formationIndex];
			int num = global::Sekai.DeckUtility.GetCutInSlotIndex(anotherCutInCharacterData.CardId, musicId, anotherCutInCharacterData.CharacterId, cutInMusicVideoDataArray);
			if ((uint)num >> 31 << 31 != 0)
			{
				return;
			}
			if (num < cutInMembers.Length)
			{
				if (member != null)
				{
					if (cutInMembers[num] == null)
					{
						if (((!cutInMembers.GetType().GetElementType().IsInstanceOfType(member)) ? null : member) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						cutInMembers[num] = member;
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"メンバーがnullです formationIndex = {formationIndex}, characterId = {characterDataArray[formationIndex].CharacterId}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError(string.Format("配列外アクセス : {0}={1} cutInMembers.Length={2}", "cutInOrder", num, cutInMembers.Length));
			}
		}

		private static void OverrideCharacterOneDeck(int musicId, MusicVideoData[] cutInMusicVideoDataArray, global::Sekai.AnotherCutInCharacterData characterData, global::Sekai.LiveCharacterModelData[] cutInMembers, global::Sekai.LiveCharacterModelData[] mainMembers, int formationIndex)
		{
			if (!global::Sekai.DeckUtility.IsMatchCutInCostumeSelect(characterData))
			{
				return;
			}
			global::Sekai.AnotherCutInCharacterData anotherCutInCharacterData = characterData;
			int num = global::Sekai.DeckUtility.GetCutInSlotIndex(anotherCutInCharacterData.CardId, musicId, anotherCutInCharacterData.CharacterId, cutInMusicVideoDataArray);
			if ((uint)num >> 31 << 31 != 0)
			{
				return;
			}
			if (num < cutInMembers.Length)
			{
				global::Sekai.LiveCharacterModelData liveCharacterModelData = mainMembers.FirstOrDefault((global::Sekai.LiveCharacterModelData m) => IsMatchingCharacter(m, characterData));
				if (liveCharacterModelData != null)
				{
					if (cutInMembers[num] == null)
					{
						object obj = liveCharacterModelData;
						if (((!cutInMembers.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						cutInMembers[num] = liveCharacterModelData;
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"メンバーがnullです formationIndex = {formationIndex}, characterId = {characterData.CharacterId}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError(string.Format("配列外アクセス : {0}={1} cutInMembers.Length={2}", "cutInOrder", num, cutInMembers.Length));
			}
		}

		private static bool IsMatchingCharacter(global::Sekai.LiveCharacterModelData member, global::Sekai.AnotherCutInCharacterData characterData)
		{
			global::Sekai.MasterCard card = member.Card;
			int id;
			int num;
			if (card != null)
			{
				id = card.id;
				num = characterData.CardId;
			}
			else
			{
				id = member.Character.id;
				num = characterData.CharacterId;
			}
			return id == num;
		}

		private static void CreateAnotherCutInMember(MusicVideoData[] cutInMusicVideoDataArray, global::Sekai.LiveCharacterModelData[] cutInMembers, int cutInCount)
		{
			if (cutInCount < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.LiveCharacterModelData liveCharacterModelData2;
				if (cutInMembers[(nint)num] == null)
				{
					MusicVideoData musicVideoData = cutInMusicVideoDataArray[(nint)num];
					string formatMessage;
					if (musicVideoData == null)
					{
						formatMessage = string.Format("カットインMusicVideoDataがnullです : {0} = {1}", "cutInOrder", num2);
					}
					else
					{
						CharacterInfo[] characterInfos = musicVideoData.CharacterInfos;
						if (characterInfos.Length != 0)
						{
							global::Sekai.LiveCharacterModelData liveCharacterModelData = cutInMembers[(nint)num];
							if (liveCharacterModelData != null)
							{
								global::Sekai.MasterGameCharacter character = liveCharacterModelData.Character;
								if (character != null)
								{
									int id = character.id;
									int? num3 = null;
									num3 = id;
									liveCharacterModelData2 = new global::Sekai.LiveCharacterModelData(musicVideoData.CharacterInfos[0]);
									if (liveCharacterModelData2 != null)
									{
										goto IL_0299;
									}
									liveCharacterModelData2 = null;
								}
								else
								{
									liveCharacterModelData2 = new global::Sekai.LiveCharacterModelData(characterInfos[0]);
									if (liveCharacterModelData2 != null)
									{
										goto IL_0299;
									}
									liveCharacterModelData2 = null;
								}
							}
							else
							{
								liveCharacterModelData2 = new global::Sekai.LiveCharacterModelData(characterInfos[0]);
								if (liveCharacterModelData2 != null)
								{
									goto IL_0299;
								}
								liveCharacterModelData2 = null;
							}
							goto IL_02fd;
						}
						object[] array = new object[4];
						string text;
						if ("cutInOrder" != null)
						{
							if (!("cutInOrder" is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							text = "cutInOrder";
						}
						else
						{
							text = null;
						}
						array[0] = text;
						array[1] = num2;
						array[2] = musicVideoData.Id;
						array[3] = num2;
						formatMessage = string.Format("カットインにキャラクター情報が登録されていません : {0} = {1}, cutInMvData.Id = {2}, cutInOrder = {3}", array);
					}
					global::CP.LogUtility.LogError(formatMessage);
				}
				goto IL_052e;
				IL_0299:
				object obj2 = liveCharacterModelData2;
				if (((!cutInMembers.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) != null)
				{
					goto IL_02fd;
				}
				throw new global::System.ArrayTypeMismatchException();
				IL_052e:
				if ((uint)cutInCount == num + 1L)
				{
					break;
				}
				num++;
				num2++;
				continue;
				IL_02fd:
				cutInMembers[(nint)num] = liveCharacterModelData2;
				goto IL_052e;
			}
		}

		

		
	}
}
