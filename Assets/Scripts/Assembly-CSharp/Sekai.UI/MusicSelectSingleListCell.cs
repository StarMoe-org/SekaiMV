using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;
using CP;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class MusicSelectSingleListCell : ListViewItem
	{
		private const float LOCK_COVER_ALPHA_HIGHT = 0.5f;

		private const float LOCK_COVER_ALPHA_NOT_HIGHT = 0.3f;

		private readonly global::Sekai.MusicDifficulty[] existsPlayLvDifficulties = new global::Sekai.MusicDifficulty[5]
		{
			global::Sekai.MusicDifficulty.easy,
			global::Sekai.MusicDifficulty.normal,
			global::Sekai.MusicDifficulty.hard,
			global::Sekai.MusicDifficulty.expert,
			global::Sekai.MusicDifficulty.master
		};

		[global::UnityEngine.SerializeField]
		private float highlightSizeX;

		[global::UnityEngine.SerializeField]
		private float highlightSizeY;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject highlightPanel;

		[global::UnityEngine.SerializeField]
		private CustomButton selfButton;

		[global::UnityEngine.SerializeField]
		private global::CP.ClickDetector selfButtonClickDetector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsThumbnail jacketThumbnail;

		[global::UnityEngine.SerializeField]
		private CustomImage playLvCirce;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 playLvCirceHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 playLvCirceNotHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject playLvTitleObject;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh playLvText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh playLvRangeText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform titleShowArea;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 titleShowAreaHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 titleShowAreaNotHighlightSize;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh titleText;

		[global::UnityEngine.SerializeField]
		private int titleTextHighlightFontSize;

		[global::UnityEngine.SerializeField]
		private int titleTextNotHighlightFontSize;

		[global::UnityEngine.SerializeField]
		private CustomText creatorText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh vocalText;

		[global::UnityEngine.SerializeField]
		private UIPartsMarqueeGroup titleAndVocalMarqueeGroup;

		[global::UnityEngine.SerializeField]
		private CustomImage clearStatusEasyImage;

		[global::UnityEngine.SerializeField]
		private CustomImage clearStatusNormalImage;

		[global::UnityEngine.SerializeField]
		private CustomImage clearStatusHardImage;

		[global::UnityEngine.SerializeField]
		private CustomImage clearStatusExpertImage;

		[global::UnityEngine.SerializeField]
		private CustomImage clearStatusMasterImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 clearStatusHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 clearStatusNotHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] clearStatusSprites;

		[global::UnityEngine.SerializeField]
		private CustomImage mv3dImage;

		[global::UnityEngine.SerializeField]
		private CustomImage mv2dImage;

		[global::UnityEngine.SerializeField]
		private CustomImage mvOriginalImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mvHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mvNotHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite mv3dHighlightSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite mv3dNotHighlightSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite mv2dHighlightSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite mv2dNotHighlightSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite mvOriginalHighlightSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite mvOriginalNotHighlightSprite;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		private CustomImage lockCoverImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform lockIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 lockIconHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 lockIconNotHighlightSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject underLineObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSpectrumAnalyzer audioSpectrumAnalyzer;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenPosition[] highlightPositionTweens;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject sekaiCupParts;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject aprilFoolParts;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] lockObjectGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject highLightLockPanel;

		private global::Sekai.MusicViewDataBase viewData;

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> _selectedCustomScores;

		public global::System.Action<global::Sekai.UI.MusicSelectSingleListCell> OnClickSelectedCellEvent;

		private bool isReleased;

		public bool EnableSelfButton
		{
			get
			{
				return selfButton.enabled;
			}
			set
			{
				selfButton.enabled = value;
				selfButtonClickDetector.raycastTarget = value;
			}
		}

		public float HighlightSizeX => highlightSizeX;

		public float HighlightSizeY => highlightSizeY;

		public bool VisibleUnderLine
		{
			get
			{
				return underLineObject.activeSelf;
			}
			set
			{
				if (underLineObject.activeSelf != value)
				{
					underLineObject.SetActive(value);
				}
			}
		}

		public bool IsShowAprilFool
		{
			get
			{
				return aprilFoolParts.activeSelf;
			}
			set
			{
				aprilFoolParts.SetActive(value);
			}
		}

		public global::Sekai.MusicViewDataBase ViewData => viewData;

		public virtual void Initialize()
		{
			ChangeNotHighlightedDisplay();
		}

		public virtual void Setup(global::Sekai.MusicViewDataBase data, global::Sekai.MusicDifficulty difficultyType, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectedCustomScores = null)
		{
			viewData = data;
			try
			{
				_selectedCustomScores = selectedCustomScores;
				if (viewData.MasterMusicAll != null)
				{
					LoadJacket();
					UpdateTitleFittingShowArea();
					if (!playLvText.gameObject.activeSelf)
					{
						playLvText.gameObject.SetActive(value: true);
					}
					if (!playLvRangeText.gameObject.activeSelf)
					{
						playLvRangeText.gameObject.SetActive(value: true);
					}
					UpdatePlayLv(difficultyType, data.PlayType == global::Sekai.MusicPlayType.multi);
					SetClearStatusImage(clearStatusEasyImage, viewData.ExistsDifficulty(global::Sekai.MusicDifficulty.easy), GetClearStatusWithCustomScore(global::Sekai.MusicDifficulty.easy));
					SetClearStatusImage(clearStatusNormalImage, viewData.ExistsDifficulty(global::Sekai.MusicDifficulty.normal), GetClearStatusWithCustomScore(global::Sekai.MusicDifficulty.normal));
					SetClearStatusImage(clearStatusHardImage, viewData.ExistsDifficulty(global::Sekai.MusicDifficulty.hard), GetClearStatusWithCustomScore(global::Sekai.MusicDifficulty.hard));
					SetClearStatusImage(clearStatusExpertImage, viewData.ExistsDifficulty(global::Sekai.MusicDifficulty.expert), GetClearStatusWithCustomScore(global::Sekai.MusicDifficulty.expert));
					SetClearStatusImage(clearStatusMasterImage, viewData.ExistsDifficulty(global::Sekai.MusicDifficulty.master), GetClearStatusWithCustomScore(global::Sekai.MusicDifficulty.master));
					global::Sekai.MasterMusicAllModel masterMusicAll = viewData.MasterMusicAll;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicUtility).TypeHandle);
					bool active = global::Sekai.MusicUtility.HasAny2DMV(masterMusicAll);
					bool active2 = global::Sekai.MusicUtility.HasMusicCategoryOf(viewData.MasterMusicAll, global::Sekai.MusicCategory.mv);
					bool active3 = global::Sekai.MusicUtility.HasMusicCategoryOf(viewData.MasterMusicAll, global::Sekai.MusicCategory.original);
					mv2dImage.gameObject.SetActive(value: false); // SekaiMV plays 3D MVs only: no 2D and original-video marks.
					mv3dImage.gameObject.SetActive(active2);
					mvOriginalImage.gameObject.SetActive(value: false);
					bool flag = viewData.IsReleased(difficultyType);
					global::UnityEngine.GameObject gameObject = lockObject;
					isReleased = flag;
					gameObject.gameObject.SetActive(!isReleased);
					global::UnityEngine.GameObject[] array = lockObjectGroup;
					if (array.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							array[(nint)num].SetActive(!isReleased);
							if (num2 + 1 >= array.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					highLightLockPanel.SetActive(value: false);
					UpdateTextColor(isHighlight: false, isReleased);
					sekaiCupParts.SetActive(value: false);
					aprilFoolParts.SetActive(value: false);
				}
				else
				{
					global::CP.LogUtility.LogError("Not Found Master Music All");
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void UpdateTextColor(bool isHighlight, bool isReleased)
		{
			CustomTextMesh customTextMesh = titleText;
			if (isHighlight)
			{
				customTextMesh.color = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
				vocalText.color = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
			}
			else if (isReleased)
			{
				customTextMesh.color = global::Sekai.ColorUtility.FONT_COLOR_WHITE;
				vocalText.color = global::Sekai.ColorUtility.FONT_COLOR_WHITE;
			}
			else
			{
				customTextMesh.color = global::Sekai.ColorUtility.FONT_COLOR_GRAY;
				vocalText.color = global::Sekai.ColorUtility.FONT_COLOR_GRAY;
			}
		}

		public void SetupSekaiCupObj()
		{
			global::Sekai.MusicViewDataBase musicViewDataBase = viewData;
			
		}

		public void ChangeHighlightDisplay(global::Sekai.MusicDifficulty difficultyType)
		{
			try
			{
				transform.SetAsLastSibling();
				if (viewData != null)
				{
					if (!highlightPanel.activeSelf)
					{
						highlightPanel.SetActive(value: true);
					}
					titleShowArea.sizeDelta = titleShowAreaHighlightSize;
					titleText.fontSize = titleTextHighlightFontSize;
					global::Sekai.MasterMusicAllModel masterMusicAll = viewData.MasterMusicAll;
					if (masterMusicAll != null)
					{
						titleText.text = masterMusicAll.Music.Title;
					}
					if (!playLvTitleObject.activeSelf)
					{
						playLvTitleObject.SetActive(value: true);
					}
					playLvCirce.GetComponent<global::UnityEngine.RectTransform>().sizeDelta = playLvCirceHighlightSize;
					playLvCirce.color = global::Sekai.ColorUtility.GetDifficultyColor(difficultyType);
					if (!creatorText.gameObject.activeSelf)
					{
						creatorText.gameObject.SetActive(value: true);
					}
					global::Sekai.MusicViewDataBase musicViewDataBase = viewData;
					creatorText.text = musicViewDataBase.CreatorName;
					if (!vocalText.gameObject.activeSelf)
					{
						vocalText.gameObject.SetActive(value: true);
					}
					global::Sekai.MusicViewDataBase musicViewDataBase2 = viewData;
					vocalText.text = musicViewDataBase2.VocalName;
					if (jacketThumbnail.gameObject.activeSelf)
					{
						jacketThumbnail.gameObject.SetActive(value: false);
					}
					if (!audioSpectrumAnalyzer.gameObject.activeSelf)
					{
						audioSpectrumAnalyzer.gameObject.SetActive(value: true);
					}
					clearStatusEasyImage.rectTransform.sizeDelta = clearStatusHighlightSize;
					clearStatusNormalImage.rectTransform.sizeDelta = clearStatusHighlightSize;
					clearStatusHardImage.rectTransform.sizeDelta = clearStatusHighlightSize;
					clearStatusExpertImage.rectTransform.sizeDelta = clearStatusHighlightSize;
					clearStatusMasterImage.rectTransform.sizeDelta = clearStatusHighlightSize;
					SetHighlightMvLabel(isHighlight: true);
					lockIcon.sizeDelta = lockIconHighlightSize;
					global::UnityEngine.Color color = lockCoverImage.color;
					lockCoverImage.color = new global::UnityEngine.Color
					{
						r = color.r,
						g = color.g,
						b = color.b,
						a = 0.5f
					};
					global::Sekai.TweenPosition[] array = highlightPositionTweens;
					int num = 4;
					long num2 = 4L;
					while (true)
					{
						int num3 = array.Length;
						if (num + -4 >= num3)
						{
							break;
						}
						if ((uint)(num + -4) >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::Sekai.TweenPosition tweenPosition = array[(nint)(num2 + -4L)];
						tweenPosition.Direction = global::Sekai.TweenBase.PlayDirection.Forward;
						tweenPosition.Play(global::Sekai.TweenBase.PlayDirection.Forward);
						global::Sekai.TweenPosition[] array2 = highlightPositionTweens;
						if ((uint)(num + -4) >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[(nint)(num2 + -4L)].ForceFinish();
						array = highlightPositionTweens;
						num++;
						num2++;
					}
					global::UnityEngine.RectTransform rectTransform = titleText.rectTransform;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
					global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
					global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(vocalText.rectTransform);
					global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(creatorText.rectTransform);
					titleAndVocalMarqueeGroup.EnableMarquee = true;
					VisibleUnderLine = false;
					lockObject.gameObject.SetActive(!isReleased);
					global::UnityEngine.GameObject[] array3 = lockObjectGroup;
					if (array3.Length >= 1)
					{
						long num4 = 0L;
						int num5 = 0;
						while (true)
						{
							array3[(nint)num4].SetActive(value: false);
							if (num5 + 1 >= array3.Length)
							{
								break;
							}
							num4 = (uint)(num5 + 1);
							num5++;
						}
					}
					highLightLockPanel.SetActive(!isReleased);
					UpdateTextColor(isHighlight: true, isReleased);
				}
				else
				{
					global::CP.LogUtility.LogError("Not Found View Data");
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void UpdateTitleFittingShowArea()
		{
			global::Sekai.MusicViewDataBase musicViewDataBase = viewData;
			if (musicViewDataBase != null)
			{
				global::Sekai.MasterMusicAllModel masterMusicAll = musicViewDataBase.MasterMusicAll;
				if (masterMusicAll != null)
				{
					global::Sekai.UITextUtility.UpdateFittingShowAreaText(masterMusicAll.Music.Title, titleText, titleShowArea);
				}
			}
		}

		public void LoadJacket()
		{
			(string, string) jacketResourceInfo = global::Sekai.MusicUtility.GetJacketResourceInfo(viewData.MasterMusicAll);
			global::Sekai.UIPartsThumbnail uIPartsThumbnail = jacketThumbnail;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			uIPartsThumbnail.Load(lruCache: global::Sekai.LruAssetCache.MusicJacket, bundleName: jacketResourceInfo.Item1, fileName: jacketResourceInfo.Item2);
		}

		public void ChangeNotHighlightedDisplay()
		{
			if (highlightPanel.activeSelf)
			{
				highlightPanel.SetActive(value: false);
			}
			titleShowArea.sizeDelta = titleShowAreaNotHighlightSize;
			titleText.fontSize = titleTextNotHighlightFontSize;
			UpdateTitleFittingShowArea();
			if (playLvTitleObject.activeSelf)
			{
				playLvTitleObject.SetActive(value: false);
			}
			playLvCirce.GetComponent<global::UnityEngine.RectTransform>().sizeDelta = playLvCirceNotHighlightSize;
			if (creatorText.gameObject.activeSelf)
			{
				creatorText.gameObject.SetActive(value: false);
			}
			if (vocalText.gameObject.activeSelf)
			{
				vocalText.gameObject.SetActive(value: false);
			}
			if (!jacketThumbnail.gameObject.activeSelf)
			{
				jacketThumbnail.gameObject.SetActive(value: true);
			}
			if (audioSpectrumAnalyzer.gameObject.activeSelf)
			{
				audioSpectrumAnalyzer.gameObject.SetActive(value: false);
			}
			clearStatusEasyImage.rectTransform.sizeDelta = clearStatusNotHighlightSize;
			clearStatusNormalImage.rectTransform.sizeDelta = clearStatusNotHighlightSize;
			clearStatusHardImage.rectTransform.sizeDelta = clearStatusNotHighlightSize;
			clearStatusExpertImage.rectTransform.sizeDelta = clearStatusNotHighlightSize;
			clearStatusMasterImage.rectTransform.sizeDelta = clearStatusNotHighlightSize;
			SetHighlightMvLabel(isHighlight: false);
			lockIcon.sizeDelta = lockIconNotHighlightSize;
			global::UnityEngine.Color color = lockCoverImage.color;
			lockCoverImage.color = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = 0.3f
			};
			global::Sekai.TweenPosition[] array = highlightPositionTweens;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = array.Length;
				if (num + -4 >= num3)
				{
					break;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.TweenPosition tweenPosition = array[(nint)(num2 + -4L)];
				tweenPosition.Direction = global::Sekai.TweenBase.PlayDirection.Back;
				tweenPosition.Play(global::Sekai.TweenBase.PlayDirection.Back);
				global::Sekai.TweenPosition[] array2 = highlightPositionTweens;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num2 + -4L)].ForceFinish();
				array = highlightPositionTweens;
				num++;
				num2++;
			}
			titleAndVocalMarqueeGroup.EnableMarquee = false;
			VisibleUnderLine = true;
			lockObject.gameObject.SetActive(!isReleased);
			global::UnityEngine.GameObject[] array3 = lockObjectGroup;
			if (array3.Length >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					array3[(nint)num4].SetActive(!isReleased);
					if (num5 + 1 >= array3.Length)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
				}
			}
			highLightLockPanel.SetActive(value: false);
			UpdateTextColor(isHighlight: false, isReleased);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickSelectedCell()
		{
			global::CP.SystemUtility.SafeCallback(OnClickSelectedCellEvent, this);
		}

		public void UpdatePlayLv(global::Sekai.MusicDifficulty difficultyType, bool showRange)
		{
			global::Sekai.MusicViewDataBase musicViewDataBase = viewData;
			if (musicViewDataBase != null)
			{
				if (musicViewDataBase.MasterMusicAll != null)
				{
					playLvCirce.color = global::Sekai.ColorUtility.GetDifficultyColor(difficultyType);
					if (showRange)
					{
						playLvText.text = string.Empty;
						global::Sekai.MusicDifficulty[] array = existsPlayLvDifficulties;
						long num = 0L;
						bool flag = false;
						bool flag2 = true;
						int num2 = int.MaxValue;
						int num3 = int.MinValue;
						while (true)
						{
							int num4 = array.Length;
							if (num >= num4)
							{
								break;
							}
							if ((uint)num >= (uint)num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::Sekai.MusicViewDataBase musicViewDataBase2 = viewData;
							if (musicViewDataBase2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							int playLevel = musicViewDataBase2.GetPlayLevel(array[(nint)num]);
							array = existsPlayLvDifficulties;
							if (array == null)
							{
								throw new global::System.NullReferenceException();
							}
							long num5 = num + 1L;
							bool flag3 = ((playLevel >= num2) ? flag : ((uint)playLevel >> 31 != 0));
							bool flag4 = ((playLevel <= num3) ? flag2 : ((uint)playLevel >> 31 != 0));
							int num6 = ((playLevel >= num2) ? num2 : playLevel);
							num3 = ((playLevel <= num3) ? num3 : playLevel);
							num2 = num6;
							flag2 = flag4;
							flag = flag3;
							num = num5;
						}
						if (!(flag || flag2))
						{
							playLvRangeText.text = string.Format(global::Sekai.WordingManager.Get("MSG_MUSIC_LEVEL_RANGE"), num2, num3);
							return;
						}
						global::CP.LogUtility.LogError("楽曲プレイレベルが不明. musicId.{0} difficultyType.{1} minPlayLv.{2} maxPlayLv.{3}", viewData.MasterMusicAll.Id, difficultyType, num2, num3);
						playLvRangeText.text = string.Empty;
					}
					else
					{
						playLvRangeText.text = string.Empty;
						int playLevel2 = viewData.GetPlayLevel(difficultyType);
						if ((uint)playLevel2 >> 31 << 31 == 0)
						{
							playLvText.text = playLevel2.ToString();
							return;
						}
						global::CP.LogUtility.LogError("楽曲プレイレベルが不明. musicId.{0} difficultyType.{1}", viewData.MasterMusicAll.Id, difficultyType);
						playLvText.text = string.Empty;
					}
				}
				else
				{
					global::CP.LogUtility.LogError("Not Found Master Music All");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Not Found View Data");
			}
		}

		private global::Sekai.MusicClearStatus GetClearStatusWithCustomScore(global::Sekai.MusicDifficulty difficulty)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectedCustomScores = _selectedCustomScores;
			if (selectedCustomScores != null)
			{
				bool flag = selectedCustomScores.TryGetValue(difficulty, out var value);
				if (value == null)
				{
					return viewData.GetClearStatus(difficulty);
				}
				if (!flag)
				{
					return viewData.GetClearStatus(difficulty);
				}
				return value.GetClearStatus();
			}
			return viewData.GetClearStatus(difficulty);
		}

		private void SetClearStatusImage(CustomImage image, bool existsDifficulty, global::Sekai.MusicClearStatus clearStatus)
		{
			if (image.gameObject.activeSelf != existsDifficulty)
			{
				image.gameObject.SetActive(existsDifficulty);
			}
			if (!existsDifficulty)
			{
				return;
			}
			if (clearStatus + -1 >= global::Sekai.MusicClearStatus.Undefined)
			{
				global::UnityEngine.Sprite[] array = clearStatusSprites;
				if ((int)(clearStatus + -1) < array.Length)
				{
					global::UnityEngine.Sprite sprite = array[(int)(clearStatus + -1)];
					if (image.sprite != sprite)
					{
						image.sprite = sprite;
					}
					return;
				}
			}
			object[] array2 = new object[2]
			{
				viewData.MasterMusicAll.Music.Id,
				null
			};
			object obj = clearStatus;
			if (obj != null)
			{
				array2[1] = obj;
				global::CP.LogUtility.LogError("範囲外のクリア状況. musicId.{0} clearStatus.{1}", array2);
			}
			else
			{
				array2[1] = obj;
				global::CP.LogUtility.LogError("範囲外のクリア状況. musicId.{0} clearStatus.{1}", array2);
			}
		}

		private void SetHighlightMvLabel(bool isHighlight)
		{
			CustomImage customImage = mv3dImage;
			global::UnityEngine.RectTransform rectTransform;
			float x;
			float y;
			if (isHighlight)
			{
				customImage.sprite = mv3dHighlightSprite;
				mv3dImage.rectTransform.sizeDelta = mvHighlightSize;
				mv2dImage.sprite = mv2dHighlightSprite;
				mv2dImage.rectTransform.sizeDelta = mvHighlightSize;
				mvOriginalImage.sprite = mvOriginalHighlightSprite;
				rectTransform = mvOriginalImage.rectTransform;
				x = mvHighlightSize.x;
				y = mvHighlightSize.y;
			}
			else
			{
				customImage.sprite = mv3dNotHighlightSprite;
				mv3dImage.rectTransform.sizeDelta = mvNotHighlightSize;
				mv2dImage.sprite = mv2dNotHighlightSprite;
				mv2dImage.rectTransform.sizeDelta = mvNotHighlightSize;
				mvOriginalImage.sprite = mvOriginalNotHighlightSprite;
				rectTransform = mvOriginalImage.rectTransform;
				x = mvNotHighlightSize.x;
				y = mvNotHighlightSize.y;
			}
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}
	}
}
