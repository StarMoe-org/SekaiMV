using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckView : global::UnityEngine.MonoBehaviour
	{
		public class DeckData
		{
			public UserDeck UserDeck { get; set; }

			public UserMvDeck UserMvDeck { get; set; }

			public int LeaderCardId => MemberDatas[0].CardId;

			public int SubLeaderCardId => MemberDatas[1].CardId;

			public int Mv6thMemberCardId => MemberDatas[5].CardId;

			public bool IsExistMv6thMember => MemberDatas.Length > 5;

			public bool ExistsLeaderCharacter => LeaderCardId != 0;

			public string Name { get; set; }

			public int DeckIndex { get; set; }

			public CardDeckCutOutViewDataBase[] MemberDatas { get; set; }

			public DeckData()
			{
			}

			public DeckData(UserDeck userDeck, int deckIndex)
			{
				UserDeck = userDeck;
				if (UserDeck != null)
				{
					UserMvDeck = LoadUserMvDeck(deckIndex);
					UserDeck userDeck2 = UserDeck;
					DeckIndex = deckIndex;
					Name = userDeck2.name;
					MemberDatas = new CardDeckCutOutViewDataBase[6];
					int member = UserDeck.member1;
					CardDeckCutOutViewDataBase[] array = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase;
					if (member != 0)
					{
						cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase(member, deckIndex, 0);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 0);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase != null)
					{
						object obj = cardDeckCutOutViewDataBase;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[0] = cardDeckCutOutViewDataBase;
					int member2 = UserDeck.member2;
					CardDeckCutOutViewDataBase[] array2 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2;
					if (member2 != 0)
					{
						cardDeckCutOutViewDataBase2 = new CardDeckCutOutViewDataBase(member2, deckIndex, 1);
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase2 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 1);
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase2 != null)
					{
						object obj2 = cardDeckCutOutViewDataBase2;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[1] = cardDeckCutOutViewDataBase2;
					int member3 = UserDeck.member3;
					CardDeckCutOutViewDataBase[] array3 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3;
					if (member3 != 0)
					{
						cardDeckCutOutViewDataBase3 = new CardDeckCutOutViewDataBase(member3, deckIndex, 2);
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase3 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 2);
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase3 != null)
					{
						object obj3 = cardDeckCutOutViewDataBase3;
						if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array3[2] = cardDeckCutOutViewDataBase3;
					int member4 = UserDeck.member4;
					CardDeckCutOutViewDataBase[] array4 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase4;
					if (member4 != 0)
					{
						cardDeckCutOutViewDataBase4 = new CardDeckCutOutViewDataBase(member4, deckIndex, 3);
						if (array4 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase4 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 3);
						if (array4 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase4 != null)
					{
						object obj4 = cardDeckCutOutViewDataBase4;
						if (((!array4.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array4[3] = cardDeckCutOutViewDataBase4;
					int member5 = UserDeck.member5;
					CardDeckCutOutViewDataBase[] array5 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase5;
					if (member5 != 0)
					{
						cardDeckCutOutViewDataBase5 = new CardDeckCutOutViewDataBase(member5, deckIndex, 4);
						if (array5 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase5 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 4);
						if (array5 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase5 != null)
					{
						object obj5 = cardDeckCutOutViewDataBase5;
						if (((!array5.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array5[4] = cardDeckCutOutViewDataBase5;
					int member6 = UserMvDeck.Member6;
					CardDeckCutOutViewDataBase[] array6 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase6;
					if (member6 != 0)
					{
						cardDeckCutOutViewDataBase6 = new CardDeckCutOutViewDataBase(member6, deckIndex, 5);
						if (array6 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase6 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 5);
						if (array6 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase6 != null)
					{
						object obj6 = cardDeckCutOutViewDataBase6;
						if (((!array6.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array6[5] = cardDeckCutOutViewDataBase6;
					global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
					CardDeckCutOutViewDataBase[] array7 = MemberDatas;
					if (array7.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase7 = array7[(nint)num];
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							list.Add(cardDeckCutOutViewDataBase7.MasterCard);
							if (num2 + 1 >= array7.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					CardDeckCutOutViewDataBase[] array8 = MemberDatas;
					int num3 = array8.Length;
					if (num3 < 1)
					{
						return;
					}
					int num4 = 0;
					long num5 = 0L;
					while (true)
					{
						if ((uint)num4 >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						array8[(nint)num5].DeckInfo = list.ToArray();
						num3 = array8.Length;
						if (num4 + 1 >= num3)
						{
							break;
						}
						num5 = (uint)(num4 + 1);
						num4++;
					}
				}
				else
				{
					global::CP.LogUtility.LogError("Not Found User Deck");
				}
			}

			public DeckData(UserDeck userDeck, int deckIndex, UserCard[] userCards)
			{
				UserDeck = userDeck;
				if (UserDeck != null)
				{
					UserMvDeck = LoadUserMvDeck(deckIndex + -1);
					UserDeck userDeck2 = UserDeck;
					DeckIndex = deckIndex;
					Name = userDeck2.name;
					MemberDatas = new CardDeckCutOutViewDataBase[6];
					int member = UserDeck.member1;
					CardDeckCutOutViewDataBase[] array = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase;
					if (member != 0)
					{
						cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((UserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member1;
						}), deckIndex, 0);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 0);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase != null)
					{
						object obj = cardDeckCutOutViewDataBase;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[0] = cardDeckCutOutViewDataBase;
					int member2 = UserDeck.member2;
					CardDeckCutOutViewDataBase[] array2 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2;
					if (member2 != 0)
					{
						cardDeckCutOutViewDataBase2 = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((UserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member2;
						}), deckIndex, 1);
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase2 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 1);
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase2 != null)
					{
						object obj2 = cardDeckCutOutViewDataBase2;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[1] = cardDeckCutOutViewDataBase2;
					int member3 = UserDeck.member3;
					CardDeckCutOutViewDataBase[] array3 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3;
					if (member3 != 0)
					{
						cardDeckCutOutViewDataBase3 = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((UserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member3;
						}), deckIndex, 2);
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase3 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 2);
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase3 != null)
					{
						object obj3 = cardDeckCutOutViewDataBase3;
						if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array3[2] = cardDeckCutOutViewDataBase3;
					int member4 = UserDeck.member4;
					CardDeckCutOutViewDataBase[] array4 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase4;
					if (member4 != 0)
					{
						cardDeckCutOutViewDataBase4 = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((UserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member4;
						}), deckIndex, 3);
						if (array4 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase4 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 3);
						if (array4 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase4 != null)
					{
						object obj4 = cardDeckCutOutViewDataBase4;
						if (((!array4.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array4[3] = cardDeckCutOutViewDataBase4;
					int member5 = UserDeck.member5;
					CardDeckCutOutViewDataBase[] array5 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase5;
					if (member5 != 0)
					{
						cardDeckCutOutViewDataBase5 = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((UserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member5;
						}), deckIndex, 4);
						if (array5 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase5 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 4);
						if (array5 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase5 != null)
					{
						object obj5 = cardDeckCutOutViewDataBase5;
						if (((!array5.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array5[4] = cardDeckCutOutViewDataBase5;
					int member6 = UserMvDeck.Member6;
					CardDeckCutOutViewDataBase[] array6 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase6;
					if (member6 != 0)
					{
						cardDeckCutOutViewDataBase6 = new CardDeckCutOutViewDataBase(member6, deckIndex, 5);
						if (array6 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase6 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 5);
						if (array6 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase6 != null)
					{
						object obj6 = cardDeckCutOutViewDataBase6;
						if (((!array6.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array6[5] = cardDeckCutOutViewDataBase6;
					global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
					CardDeckCutOutViewDataBase[] array7 = MemberDatas;
					if (array7.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase7 = array7[(nint)num];
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							list.Add(cardDeckCutOutViewDataBase7.MasterCard);
							if (num2 + 1 >= array7.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					CardDeckCutOutViewDataBase[] array8 = MemberDatas;
					int num3 = array8.Length;
					if (num3 < 1)
					{
						return;
					}
					int num4 = 0;
					long num5 = 0L;
					while (true)
					{
						if ((uint)num4 >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						array8[(nint)num5].DeckInfo = list.ToArray();
						num3 = array8.Length;
						if (num4 + 1 >= num3)
						{
							break;
						}
						num5 = (uint)(num4 + 1);
						num4++;
					}
				}
				else
				{
					global::CP.LogUtility.LogError("Not Found User Deck");
				}
			}

			public DeckData(UserDeck userDeck, int deckIndex, AnotherUserCard[] userCards)
			{
				UserDeck = userDeck;
				if (UserDeck != null)
				{
					UserMvDeck = LoadUserMvDeck(deckIndex + -1);
					UserDeck userDeck2 = UserDeck;
					DeckIndex = deckIndex;
					Name = userDeck2.name;
					MemberDatas = new CardDeckCutOutViewDataBase[6];
					int member = UserDeck.member1;
					CardDeckCutOutViewDataBase[] array = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase;
					if (member != 0)
					{
						cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((AnotherUserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member1;
						}), deckIndex, 0);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 0);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase != null)
					{
						object obj = cardDeckCutOutViewDataBase;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[0] = cardDeckCutOutViewDataBase;
					int member2 = UserDeck.member2;
					CardDeckCutOutViewDataBase[] array2 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2;
					if (member2 != 0)
					{
						cardDeckCutOutViewDataBase2 = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((AnotherUserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member2;
						}), deckIndex, 1);
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase2 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 1);
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase2 != null)
					{
						object obj2 = cardDeckCutOutViewDataBase2;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[1] = cardDeckCutOutViewDataBase2;
					int member3 = UserDeck.member3;
					CardDeckCutOutViewDataBase[] array3 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3;
					if (member3 != 0)
					{
						cardDeckCutOutViewDataBase3 = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((AnotherUserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member3;
						}), deckIndex, 2);
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase3 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 2);
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase3 != null)
					{
						object obj3 = cardDeckCutOutViewDataBase3;
						if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array3[2] = cardDeckCutOutViewDataBase3;
					int member4 = UserDeck.member4;
					CardDeckCutOutViewDataBase[] array4 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase4;
					if (member4 != 0)
					{
						cardDeckCutOutViewDataBase4 = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((AnotherUserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member4;
						}), deckIndex, 3);
						if (array4 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase4 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 3);
						if (array4 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase4 != null)
					{
						object obj4 = cardDeckCutOutViewDataBase4;
						if (((!array4.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array4[3] = cardDeckCutOutViewDataBase4;
					int member5 = UserDeck.member5;
					CardDeckCutOutViewDataBase[] array5 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase5;
					if (member5 != 0)
					{
						cardDeckCutOutViewDataBase5 = new CardDeckCutOutViewDataBase(userCards.FirstOrDefault((AnotherUserCard x) =>
						{
							UserDeck userDeck3 = UserDeck;
							return x.cardId == userDeck3.member5;
						}), deckIndex, 4);
						if (array5 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase5 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 4);
						if (array5 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase5 != null)
					{
						object obj5 = cardDeckCutOutViewDataBase5;
						if (((!array5.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array5[4] = cardDeckCutOutViewDataBase5;
					int member6 = UserMvDeck.Member6;
					CardDeckCutOutViewDataBase[] array6 = MemberDatas;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase6;
					if (member6 != 0)
					{
						cardDeckCutOutViewDataBase6 = new CardDeckCutOutViewDataBase(member6, deckIndex, 5);
						if (array6 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						cardDeckCutOutViewDataBase6 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 5);
						if (array6 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					if (cardDeckCutOutViewDataBase6 != null)
					{
						object obj6 = cardDeckCutOutViewDataBase6;
						if (((!array6.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array6[5] = cardDeckCutOutViewDataBase6;
					global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
					CardDeckCutOutViewDataBase[] array7 = MemberDatas;
					if (array7.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase7 = array7[(nint)num];
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							list.Add(cardDeckCutOutViewDataBase7.MasterCard);
							if (num2 + 1 >= array7.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					CardDeckCutOutViewDataBase[] array8 = MemberDatas;
					int num3 = array8.Length;
					if (num3 < 1)
					{
						return;
					}
					int num4 = 0;
					long num5 = 0L;
					while (true)
					{
						if ((uint)num4 >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						array8[(nint)num5].DeckInfo = list.ToArray();
						num3 = array8.Length;
						if (num4 + 1 >= num3)
						{
							break;
						}
						num5 = (uint)(num4 + 1);
						num4++;
					}
				}
				else
				{
					global::CP.LogUtility.LogError("Not Found User Deck");
				}
			}

			public DeckData(DeckData data)
			{
				UserDeck = data.UserDeck;
				DeckIndex = data.DeckIndex;
				Name = data.Name;
				MemberDatas = new CardDeckCutOutViewDataBase[data.MemberDatas.Length];
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				long num = 4L;
				while (num + -4L < array.Length)
				{
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase(data.MemberDatas[(nint)(num + -4L)]);
					if (cardDeckCutOutViewDataBase != null)
					{
						object obj = cardDeckCutOutViewDataBase;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)(num + -4L)] = cardDeckCutOutViewDataBase;
					array = MemberDatas;
					num++;
				}
				global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
				CardDeckCutOutViewDataBase[] array2 = MemberDatas;
				if (array2.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2 = array2[(nint)num2];
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						list.Add(cardDeckCutOutViewDataBase2.MasterCard);
						if (num3 + 1 >= array2.Length)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
				CardDeckCutOutViewDataBase[] array3 = MemberDatas;
				int num4 = array3.Length;
				if (num4 < 1)
				{
					return;
				}
				int num5 = 0;
				long num6 = 0L;
				while (true)
				{
					if ((uint)num5 >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					array3[(nint)num6].DeckInfo = list.ToArray();
					num4 = array3.Length;
					if (num5 + 1 >= num4)
					{
						break;
					}
					num6 = (uint)(num5 + 1);
					num5++;
				}
			}

			public DeckData(MVOnlyDeckCharacterLocalData[] characterLocalDatas)
			{
				DeckIndex = 0;
				Name = WordingManager.Get("WORD_MV_ONLY_DECK_NAME");
				MemberDatas = new CardDeckCutOutViewDataBase[6];
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (characterLocalDatas[(nint)num].cardId != 0 && global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(characterLocalDatas[(nint)num].cardId) != null)
					{
						int cardId = characterLocalDatas[(nint)num].cardId;
						CardDeckCutOutViewDataBase[] array = MemberDatas;
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase(cardId, DeckIndex, num2);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (cardDeckCutOutViewDataBase != null)
						{
							object obj = cardDeckCutOutViewDataBase;
							if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						array[(nint)num] = cardDeckCutOutViewDataBase;
					}
					else
					{
						int deckIndex = DeckIndex;
						CardDeckCutOutViewDataBase[] array2 = MemberDatas;
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, num2);
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (cardDeckCutOutViewDataBase2 != null)
						{
							object obj2 = cardDeckCutOutViewDataBase2;
							if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						array2[(nint)num] = cardDeckCutOutViewDataBase2;
					}
					if (num + 1L == 6L)
					{
						break;
					}
					num++;
					num2++;
				}
				global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
				CardDeckCutOutViewDataBase[] array3 = MemberDatas;
				if (array3.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3 = array3[(nint)num3];
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						list.Add(cardDeckCutOutViewDataBase3.MasterCard);
						if (num4 + 1 >= array3.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				CardDeckCutOutViewDataBase[] array4 = MemberDatas;
				int num5 = array4.Length;
				if (num5 < 1)
				{
					return;
				}
				int num6 = 0;
				long num7 = 0L;
				while (true)
				{
					if ((uint)num6 >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					array4[(nint)num7].DeckInfo = list.ToArray();
					num5 = array4.Length;
					if (num6 + 1 >= num5)
					{
						break;
					}
					num7 = (uint)(num6 + 1);
					num6++;
				}
			}

			public CardDeckCutOutViewDataBase GetMemberData(int index)
			{
				return MemberDatas[index];
			}

			public static DeckData CreateEmptyDeckData(int deckIndex)
			{
				DeckData deckData = new DeckData();
				deckData.DeckIndex = deckIndex;
				deckData.Name = string.Format(arg0: $"{deckIndex + 1:00}", format: WordingManager.Get("MSG_DECK_DEFAULT_NAME"));
				deckData.MemberDatas = new CardDeckCutOutViewDataBase[6];
				CardDeckCutOutViewDataBase[] array = deckData.MemberDatas;
				long num = 0L;
				int num2 = 0;
				while (num < array.Length)
				{
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex & 0xFF, num2 & 0xFF);
					if (cardDeckCutOutViewDataBase != null)
					{
						object obj = cardDeckCutOutViewDataBase;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)num] = cardDeckCutOutViewDataBase;
					array = deckData.MemberDatas;
					num++;
					num2++;
				}
				return deckData;
			}

			public static int ConvertDeckIdToDeckIndex(int deckId)
			{
				return deckId + -1;
			}

			public static int ConvertDeckIndexToDeckId(int deckIndex)
			{
				return deckIndex + 1;
			}

			public bool IsEmptyDeck(int maxMember = 6)
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				int num = array.Length;
				if (num == maxMember)
				{
					if (num >= 1)
					{
						bool flag = num > 0;
						long num2 = 0L;
						uint num3 = (uint)num;
						int num4 = 0;
						int num5;
						while (true)
						{
							if ((uint)num4 >= num3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (array[(nint)num2].ExistsCard())
							{
								return !flag;
							}
							array = MemberDatas;
							num5 = array.Length;
							if (num4 + 1 >= num5)
							{
								break;
							}
							int num6 = num4 + 1;
							ulong num7 = (uint)(num4 + 1);
							flag = num4 + 1 < num5;
							num2 = (long)num7;
							num3 = (uint)num5;
							num4 = num6;
						}
						return !(num4 + 1 < num5);
					}
					return !(num > 0);
				}
				object[] array2 = new object[2] { 6, null };
				object obj = MemberDatas.Length;
				if (obj != null)
				{
					array2[1] = obj;
					global::CP.LogUtility.LogError("メンバー数が想定と違う。 想定.{0} 実際.{1}", array2);
					return false;
				}
				array2[1] = obj;
				global::CP.LogUtility.LogError("メンバー数が想定と違う。 想定.{0} 実際.{1}", array2);
				return false;
			}

			public bool IsEnoughMemberDeck()
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				bool flag;
				if (array.Length == 6)
				{
					long num = 0L;
					while (true)
					{
						flag = array[(nint)num].ExistsCard();
						if (!flag)
						{
							break;
						}
						if (num + 1L == 5L)
						{
							return flag;
						}
						array = MemberDatas;
						num++;
					}
				}
				else
				{
					object[] array2 = new object[2] { 6, null };
					object obj = MemberDatas.Length;
					if (obj != null)
					{
						array2[1] = obj;
						global::CP.LogUtility.LogError("メンバー数が想定と違う。 想定.{0} 実際.{1}", array2);
						flag = false;
					}
					else
					{
						array2[1] = obj;
						global::CP.LogUtility.LogError("メンバー数が想定と違う。 想定.{0} 実際.{1}", array2);
						flag = false;
					}
				}
				return flag;
			}

			public bool EnabledSaveMainDeck()
			{
				if (IsEmptyDeck())
				{
					return false;
				}
				return IsEnoughMemberDeck();
			}

			public bool EnabledSaveDeck()
			{
				if (IsEmptyDeck())
				{
					return true;
				}
				return IsEnoughMemberDeck();
			}

			public UserDeck GetConvertedUserDeck()
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				UserDeck userDeck;
				if (array != null)
				{
					if (array.Length != 6)
					{
						userDeck = null;
					}
					else
					{
						userDeck = new UserDeck();
						userDeck.userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId;
						userDeck.deckId = DeckIndex + 1;
						userDeck.name = Name;
						userDeck.leader = LeaderCardId;
						userDeck.subLeader = SubLeaderCardId;
						CardDeckCutOutViewDataBase[] array2 = MemberDatas;
						userDeck.member1 = array2[0].CardId;
						userDeck.member2 = array2[1].CardId;
						userDeck.member3 = array2[2].CardId;
						userDeck.member4 = array2[3].CardId;
						userDeck.member5 = array2[4].CardId;
					}
				}
				else
				{
					userDeck = null;
				}
				return userDeck;
			}

			public UserMvDeck GetConvertedUserMvDeck()
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				if (array != null)
				{
					if (array.Length == 6)
					{
						return new UserMvDeck(member6: array[5].CardId, deckId: DeckIndex + 1);
					}
					return null;
				}
				return null;
			}

			public int GetConvertedDeckId()
			{
				return DeckIndex + 1;
			}

			public int GetTotalPower(int mvCardId = 0)
			{
				return MemberDatas.Where((CardDeckCutOutViewDataBase data) =>
				{
					return this.IsSumCard(data, mvCardId);
				}).Sum((CardDeckCutOutViewDataBase member) => member.TotalPower);
			}

			public int GetAreaItemPower(int mvCardId = 0)
			{
				return MemberDatas.Where((CardDeckCutOutViewDataBase data) =>
				{
					return this.IsSumCard(data, mvCardId);
				}).Sum((CardDeckCutOutViewDataBase member) => member.AreaItemPower);
			}

			public int GetCharacterRankBonusPower(int mvCardId = 0)
			{
				return MemberDatas.Where((CardDeckCutOutViewDataBase data) =>
				{
					return this.IsSumCard(data, mvCardId);
				}).Sum((CardDeckCutOutViewDataBase member) => member.CharacterRankBonusPower);
			}

			public int GetGateBonusPower(int mvCardId = 0)
			{
				return MemberDatas.Where((CardDeckCutOutViewDataBase data) =>
				{
					return this.IsSumCard(data, mvCardId);
				}).Sum((CardDeckCutOutViewDataBase member) => member.GateBonusPower);
			}

			public int GetFixtureBonusPower(int mvCardId = 0)
			{
				return MemberDatas.Where((CardDeckCutOutViewDataBase data) =>
				{
					return this.IsSumCard(data, mvCardId);
				}).Sum((CardDeckCutOutViewDataBase member) => member.FixtureBonusPower);
			}

			public int GetTotalPowerIncludeBuff(int mvCardId = 0)
			{
				int num = MemberDatas.Where((CardDeckCutOutViewDataBase data) =>
				{
					return this.IsSumCard(data, mvCardId);
				}).Sum((CardDeckCutOutViewDataBase member) => member.TotalPowerIncludeBuff);
				
			 return default; }

			private bool IsSumCard(CardDeckCutOutViewDataBase data, int mvCardId)
			{
				if (mvCardId != 0)
				{
					return data.CardId != mvCardId;
				}
				return data.IsNot6thMember;
			}

			public bool IsSameUserDeck(UserDeck userDeck)
			{
				if (userDeck != null)
				{
					UserDeck convertedUserDeck = GetConvertedUserDeck();
					if (convertedUserDeck != null)
					{
						if (convertedUserDeck.deckId == userDeck.deckId && !(convertedUserDeck.name != userDeck.name) && convertedUserDeck.leader == userDeck.leader && convertedUserDeck.subLeader == userDeck.subLeader && convertedUserDeck.member1 == userDeck.member1 && convertedUserDeck.member2 == userDeck.member2 && convertedUserDeck.member3 == userDeck.member3 && convertedUserDeck.member4 == userDeck.member4)
						{
							return convertedUserDeck.member5 == userDeck.member5;
						}
					}
					else
					{
						global::CP.LogUtility.LogError("Failed Convert UserDeck");
					}
				}
				else
				{
					global::CP.LogUtility.LogError("Not Found userDeck");
				}
				return false;
			}

			public void CheckAndClearSameCharacterInUserMvDeck()
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				if (array.Length < 6 || !array[5].ExistsCard())
				{
					return;
				}
				CardDeckCutOutViewDataBase[] array2 = MemberDatas;
				int mvDeckMasterCharacterId = array2[5].MasterCharacter.id;
				if (!array2.Any((CardDeckCutOutViewDataBase x) => x.IsNot6thMember && x.MasterCharacter.id == mvDeckMasterCharacterId))
				{
					return;
				}
				int deckIndex = DeckIndex;
				CardDeckCutOutViewDataBase[] array3 = MemberDatas;
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, 5);
				if (array3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (cardDeckCutOutViewDataBase != null)
				{
					object obj = cardDeckCutOutViewDataBase;
					if (((!array3.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array3[5] = cardDeckCutOutViewDataBase;
				}
				else
				{
					array3[5] = cardDeckCutOutViewDataBase;
				}
			}

			public bool IsSameUserMvDeck(UserMvDeck userMvDeck)
			{
				if (userMvDeck != null)
				{
					UserMvDeck convertedUserMvDeck = GetConvertedUserMvDeck();
					if (convertedUserMvDeck != null)
					{
						if (convertedUserMvDeck.DeckId != userMvDeck.DeckId)
						{
							return false;
						}
						return convertedUserMvDeck.Member6 == userMvDeck.Member6;
					}
					global::CP.LogUtility.LogError("Failed Convert UserMvDeck");
					return false;
				}
				global::CP.LogUtility.LogError("Not Found userMvDeck");
				return false;
			}

			public bool ContainsCard(int cardId)
			{
				return MemberDatas.Any((CardDeckCutOutViewDataBase t) => t.ExistsCard() && t.CardId == cardId);
			}

			public bool ContainsCardExcept6thMember(int cardId)
			{
				return MemberDatas.Any((CardDeckCutOutViewDataBase t) => t.IsNot6thMember && t.ExistsCard() && t.CardId == cardId);
			}

			public CardDeckCutOutViewDataBase GetSameCharacterMember(CardDeckCutOutViewDataBase data)
			{
				if (data.ExistsCard())
				{
					if (data.MasterCharacter == null)
					{
						return null;
					}
					return global::System.Linq.Enumerable.FirstOrDefault(MemberDatas, (CardDeckCutOutViewDataBase t) =>
					{
						if (t.ExistsCard())
						{
							MasterGameCharacter masterCharacter = t.MasterCharacter;
							if (masterCharacter == null)
							{
								return false;
							}
							MasterGameCharacter masterCharacter2 = data.MasterCharacter;
							return masterCharacter.id == masterCharacter2.id;
						}
						return false;
					});
				}
				return null;
			}

			public void RemoveCard(CardDeckCutOutViewDataBase data, bool isUpdate = true)
			{
				if (!data.ExistsCard())
				{
					return;
				}
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					if (num >= array.Length)
					{
						return;
					}
					bool flag = array[(nint)num2].ExistsCard();
					array = MemberDatas;
					if (flag)
					{
						MasterCard masterCard = array[(nint)num2].MasterCard;
						if (masterCard != null)
						{
							MasterCard masterCard2 = data.MasterCard;
							if (masterCard.id == masterCard2.id)
							{
								break;
							}
						}
					}
					num2 = (uint)(num + 1);
					num++;
				}
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(DeckIndex, num);
				if (cardDeckCutOutViewDataBase != null)
				{
					object obj = cardDeckCutOutViewDataBase;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num2] = cardDeckCutOutViewDataBase;
				if (isUpdate)
				{
					UpdateMembersDeckInfo();
					UpdateData();
				}
			}

			public void RemoveCharacter(CardDeckCutOutViewDataBase data, bool isUpdate = true)
			{
				if (!data.ExistsCard() || data.MasterCharacter == null)
				{
					return;
				}
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					if (num >= array.Length)
					{
						return;
					}
					bool flag = array[(nint)num2].ExistsCard();
					array = MemberDatas;
					if (flag)
					{
						MasterGameCharacter masterCharacter = array[(nint)num2].MasterCharacter;
						if (masterCharacter != null)
						{
							MasterGameCharacter masterCharacter2 = data.MasterCharacter;
							if (masterCharacter.id == masterCharacter2.id)
							{
								break;
							}
						}
					}
					num2 = (uint)(num + 1);
					num++;
				}
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(DeckIndex, num);
				if (cardDeckCutOutViewDataBase != null)
				{
					object obj = cardDeckCutOutViewDataBase;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num2] = cardDeckCutOutViewDataBase;
				if (isUpdate)
				{
					UpdateMembersDeckInfo();
					UpdateData();
				}
			}

			public void Add(CardDeckCutOutViewDataBase data, bool isUpdate = true)
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					int num3 = array.Length;
					if (num >= num3)
					{
						return;
					}
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!array[(nint)num2].ExistsCard())
					{
						break;
					}
					array = MemberDatas;
					num++;
					num2++;
				}
				CardDeckCutOutViewDataBase[] array2 = MemberDatas;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (data != null)
				{
					if (((!array2.GetType().GetElementType().IsInstanceOfType(data)) ? null : data) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num2] = data;
				if (isUpdate)
				{
					UpdateMembersDeckInfo();
					UpdateData();
				}
			}

			public void RefreshMemberInfo()
			{
				UpdateMembersDeckInfo();
				UpdateData();
			}

			public void UpdateMembersDeckInfo()
			{
				MasterCard[] membersInfo = GetMembersInfo();
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].DeckInfo = membersInfo;
					array = MemberDatas;
					num++;
					num2++;
				}
			}

			public MasterCard[] GetMembersInfo()
			{
				global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = array[(nint)num];
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						list.Add(cardDeckCutOutViewDataBase.MasterCard);
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}

			public void UpdateData()
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].SetupUserCardData();
					array = MemberDatas;
					num++;
					num2++;
				}
			}

			public void SwapMember(int sourceIndex, int targetIndex)
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = array[targetIndex];
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2 = array[sourceIndex];
				if (cardDeckCutOutViewDataBase != null)
				{
					object obj = cardDeckCutOutViewDataBase;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[sourceIndex] = cardDeckCutOutViewDataBase;
				if (cardDeckCutOutViewDataBase2 != null)
				{
					object obj2 = cardDeckCutOutViewDataBase2;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[targetIndex] = cardDeckCutOutViewDataBase2;
				CardDeckCutOutViewDataBase[] array2 = MemberDatas;
				if ((uint)sourceIndex >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3 = array2[targetIndex];
				if (cardDeckCutOutViewDataBase3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase4 = array2[sourceIndex];
				int memberIndex = cardDeckCutOutViewDataBase3.MemberIndex;
				int memberIndex2 = cardDeckCutOutViewDataBase4.MemberIndex;
				cardDeckCutOutViewDataBase4.MemberIndex = memberIndex;
				cardDeckCutOutViewDataBase3.MemberIndex = memberIndex2;
			}

			public void ResetDeckData(int memberIndex)
			{
				CardDeckCutOutViewDataBase[] array = MemberDatas;
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(DeckIndex, memberIndex);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (cardDeckCutOutViewDataBase != null)
				{
					object obj = cardDeckCutOutViewDataBase;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[memberIndex] = cardDeckCutOutViewDataBase;
				}
				else
				{
					array[memberIndex] = cardDeckCutOutViewDataBase;
				}
			}

			public void ResetSelected()
			{
				MemberDatas.ForEach((CardDeckCutOutViewDataBase x, int _) =>
				{
					x.IsSelected = false;
				});
			}

			private UserMvDeck LoadUserMvDeck(int deckIndex)
			{
				return UserMvDeckData.LoadFromStorage().UserMvDecks[deckIndex];
			}

			public MVOnlyDeckCharacterLocalData[] ConvertMVOnlyDeckCharacterLocalData()
			{
				MVOnlyDeckCharacterLocalData[] array = new MVOnlyDeckCharacterLocalData[6];
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UnitType unitType;
					if (MemberDatas[(nint)num].ExistsCard())
					{
						SupportUnitType supportUnitType = MemberDatas[(nint)num].MasterCharacter.SupportUnitType;
						CardDeckCutOutViewDataBase[] array2 = MemberDatas;
						if (supportUnitType == SupportUnitType.full)
						{
							unitType = array2[(nint)num].MasterCard.SupportUnitType;
							if (unitType != UnitType.none)
							{
								goto IL_0153;
							}
						}
						unitType = array2[(nint)num].MasterCharacter.UnitType;
						goto IL_0153;
					}
					MVOnlyDeckCharacterLocalData mVOnlyDeckCharacterLocalData = new MVOnlyDeckCharacterLocalData();
					mVOnlyDeckCharacterLocalData.memberIndex = num2;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					IL_0235:
					if (!(mVOnlyDeckCharacterLocalData is MVOnlyDeckCharacterLocalData))
					{
						break;
					}
					array[(nint)num] = mVOnlyDeckCharacterLocalData;
					if (num2 + 1 != 6)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return array;
					IL_0153:
					mVOnlyDeckCharacterLocalData = new MVOnlyDeckCharacterLocalData();
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = MemberDatas[(nint)num];
					int cardId = cardDeckCutOutViewDataBase.CardId;
					mVOnlyDeckCharacterLocalData.memberIndex = num2;
					mVOnlyDeckCharacterLocalData.cardId = cardId;
					mVOnlyDeckCharacterLocalData.characterId = cardDeckCutOutViewDataBase.MasterCharacter.id;
					mVOnlyDeckCharacterLocalData.unit = unitType.ToString();
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					goto IL_0235;
				}
				throw new global::System.ArrayTypeMismatchException();
			}
		}

		[global::UnityEngine.SerializeField]
		private DeckCardView[] memberCardViews = new DeckCardView[5];

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh deckNameText;

		[global::UnityEngine.SerializeField]
		private DeckTotalPowerView _deckTotalPowerView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _totalPowerInfoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _openBondRankDialogButton;

		private TotalPowerDetailDialog.ViewData totalPowerDetailDialogData;

		private DeckData deckData;

		private bool _isMVOnlyDeck;

		private TotalPowerDataModel _totalPowerData;

		private TotalPowerDataModel _detailDialogTotalPowerData;

		public DeckData CurrentData => deckData;

		public bool EnableTouch
		{
			set
			{
				DeckCardView[] array = memberCardViews;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].EnableToutch = value;
					array = memberCardViews;
					num++;
					num2++;
				}
			}
		}

		public DeckCardView MvDeckCardView
		{
			get
			{
				DeckCardView[] array = memberCardViews;
				if (array.Length < 6)
				{
					return null;
				}
				return array[5];
			}
		}

		public void SetupTotalPowerData(TotalPowerDataModel totalPowerData)
		{
			_totalPowerData = totalPowerData;
			_detailDialogTotalPowerData = EventUtility.CreateCurrentEventTotalPowerDataModel(EventUtility.TotalPowerLimitApplyStartType.StandbyScreenDisplayStart);
		}

		public void Setup(DeckData data, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onClick = null, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onLongPress = null, bool isAvailableCostumeSelection = false, bool isSelfData = true, bool isMusicVideo = false, bool isMVOnlyDeck = false)
		{
			_isMVOnlyDeck = isMVOnlyDeck;
			CardDeckCutOutViewDataBase[] memberDatas = data.MemberDatas;
			DeckCardView[] array = memberCardViews;
			int num = memberDatas.Length;
			int num2;
			if (isMusicVideo)
			{
				num2 = array.Length;
			}
			else
			{
				num2 = array.Length;
				num += -1;
			}
			if (num == num2)
			{
				if (_totalPowerInfoButton != null)
				{
					_totalPowerInfoButton.RemoveAllAndAddListener(OnClickTotalPowerInfo);
					// SekaiMV: the power total is not worked out here (no area items, ranks, honors), so there are no
					// details to show: the button is off.
					_totalPowerInfoButton.gameObject.SetActive(value: false);
				}
				data.UpdateMembersDeckInfo();
				if (isSelfData)
				{
					data.UpdateData();
				}
				deckData = data;
				SetName(data);
				MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
				DeckCardView[] array2 = memberCardViews;
				int num3 = 4;
				long num4 = 4L;
				while (true)
				{
					int num5 = array2.Length;
					if (num3 + -4 >= num5)
					{
						break;
					}
					if ((uint)(num3 + -4) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					CardDeckCutOutViewDataBase[] memberDatas2 = data.MemberDatas;
					if ((uint)(num3 + -4) >= (uint)memberDatas2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)(num4 + -4L)].Setup(memberDatas2[(nint)(num4 + -4L)], onClick, onLongPress);
					DeckCardView[] array3 = memberCardViews;
					if ((uint)(num3 + -4) >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[(nint)(num4 + -4L)].UpdateLeaderDisplay();
					if (_isMVOnlyDeck)
					{
						CardDeckCutOutViewDataBase[] memberDatas3 = data.MemberDatas;
						if ((uint)(num3 + -4) >= (uint)memberDatas3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (memberDatas3[(nint)(num4 + -4L)].ExistsCard())
						{
							MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
							if ((uint)(num3 + -4) >= (uint)mVOnlyDeckCostumeDatas.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mVOnlyDeckCostumeDatas[(nint)(num4 + -4L)];
							if (mVOnlyDeckCostumeLocalData.hairCostume3dId == 0 || mVOnlyDeckCostumeLocalData.bodyCostume3dId == 0)
							{
								CardDeckCutOutViewDataBase[] memberDatas4 = data.MemberDatas;
								if ((uint)(num3 + -4) >= (uint)memberDatas4.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = memberDatas4[(nint)(num4 + -4L)];
								UnitType mVOnlyDeckFixCostumeUnitType = mVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(cardDeckCutOutViewDataBase.MasterCharacter, cardDeckCutOutViewDataBase.MasterCard);
								UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
								CardDeckCutOutViewDataBase[] memberDatas5 = data.MemberDatas;
								if ((uint)(num3 + -4) >= (uint)memberDatas5.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								UserCharacterCostume3D characterCostume3D = instance.GetCharacterCostume3D(memberDatas5[(nint)(num4 + -4L)].MasterCharacter.id, mVOnlyDeckFixCostumeUnitType);
								mVOnlyDeckCostumeLocalData.bodyCostume3dId = characterCostume3D.bodyCostume3dId;
								int headCostume3dId = characterCostume3D.headCostume3dId;
								int hairCostume3dId = characterCostume3D.hairCostume3dId;
								mVOnlyDeckCostumeLocalData.headCostume3dId = headCostume3dId;
								mVOnlyDeckCostumeLocalData.hairCostume3dId = hairCostume3dId;
								mVOnlyDeckCostumeLocalData.SetUnitType(characterCostume3D.UnitType);
							}
						}
					}
					array2 = memberCardViews;
					num3++;
					num4++;
				}
				int totalPower = data.GetTotalPower();
				int areaItemPower = data.GetAreaItemPower();
				int characterRankBonusPower = data.GetCharacterRankBonusPower();
				
				int gateBonusPower = data.GetGateBonusPower();
				int fixtureBonusPower = data.GetFixtureBonusPower();
				
				SetDisplayThumbnailsType(isAvailableCostumeSelection);
				ShowCardAttribute(!isMusicVideo);
				SetupOpenBondRankDialogButton(!isMusicVideo, data.LeaderCardId != 0, data);
				
				if (_deckTotalPowerView != null)
				{
					TotalPowerDataModel totalPowerData = _totalPowerData;
					_deckTotalPowerView.Setup(totalPowerData.CreateTotalPowerViewData());
				}
				
				
			}
			else
			{
				object[] array4 = new object[2]
				{
					data.MemberDatas.Length,
					null
				};
				object obj = memberCardViews.Length;
				if (obj != null)
				{
					array4[1] = obj;
					global::CP.LogUtility.LogError("Not equal data length. data.Length {0}. view.Length {1}", array4);
				}
				else
				{
					array4[1] = obj;
					global::CP.LogUtility.LogError("Not equal data length. data.Length {0}. view.Length {1}", array4);
				}
			}
		}

		public void SetupCostumeInfo()
		{
			DeckCardView[] array = memberCardViews;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].SetupCostumeInfo(_isMVOnlyDeck);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetDisplayThumbnailsType(bool dispCostumeInfo)
		{
			if (dispCostumeInfo)
			{
				SetupCostumeInfo();
			}
			DeckCardView[] array = memberCardViews;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].SetDisplayThumbnailType(dispCostumeInfo);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void ShowCardAttribute(bool showsCardAttribute)
		{
			DeckCardView[] array = memberCardViews;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				DeckCardView deckCardView = array[(nint)num];
				deckCardView.SetActiveAttribute(showsCardAttribute);
				deckCardView.SetActiveFrame(showsCardAttribute);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetTotalPowerData([global::JetBrains.Annotations.NotNullAttribute] TotalPowerDataModel totalPowerData)
		{
			if (_deckTotalPowerView != null)
			{
				_deckTotalPowerView.Setup(totalPowerData.CreateTotalPowerViewData());
			}
			_detailDialogTotalPowerData?.UpdateTotalPower(totalPowerData.TotalPowerWithoutLimit);
		}

		public void SetName(DeckData data)
		{
			deckNameText.text = data.Name;
		}

		public void SetCardViews()
		{
			memberCardViews.ForEach((DeckCardView x, int i) =>
			{
				x.SetView();
			});
		}

		private void OnClickTotalPowerInfo()
		{
			if (totalPowerDetailDialogData == null)
			{
				return;
			}
			ScreenManager.Instance.Show1ButtonDialog<TotalPowerDetailDialog>(DialogType.TotalPowerDetailDialog, string.Empty, "WORD_CLOSE", null).Initialize(totalPowerDetailDialogData);
		}

		public void SetupOpenBondRankDialogButton(bool isActive, bool isEnabled, DeckData data)
		{
			if (!(_openBondRankDialogButton != null))
			{
				return;
			}
			_openBondRankDialogButton.enabled = isEnabled;
			_openBondRankDialogButton.gameObject.SetActive(isActive);
			_openBondRankDialogButton.RemoveAllAndAddListener(() =>
			{
				this.OnClickOpenBondRankDialogButton(data);
			});
		}

		private void OnClickOpenBondRankDialogButton(DeckData data)
		{
			ScreenManager.Instance.Show1ButtonDialog<BondExpDialog>(DialogType.BondExpDialog, null).Setup(BondExpDialog.CreateBondExpDialogViewData(data));
		}

		public DeckCardView[] GetDeckCardViews()
		{
			return memberCardViews;
		}
	}
}
