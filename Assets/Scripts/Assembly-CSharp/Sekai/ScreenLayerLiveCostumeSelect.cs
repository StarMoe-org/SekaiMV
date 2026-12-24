using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Events;
using MVPreviewMotionOverlay = global::Sekai.MVPlayer.MVPreviewMotionOverlay;
using MVPreviewMotionSelection = global::Sekai.MVPlayer.MVPreviewMotionSelection;

namespace Sekai
{
	public class ScreenLayerLiveCostumeSelect : ScreenLayer, global::Sekai.MVPlayer.MVHairLiveTweakOverlay.IHost, MVPreviewMotionOverlay.IHost
	{
		public enum CostumePage
		{
			Body,
			Accessory,
			Hair
		}

		public enum StepType
		{
			CostumeSelect,
			ColorSelect
		}

		public enum RefreshType
		{
			Initialize,
			ChangeParts
		}

		public enum SelectMode
		{
			Wear,
			TryOn
		}

		public struct EditData
		{
			public int AccessoryLiveCostumeId { get; set; }

			public int BodyLiveCostumeId { get; set; }

			public int HairLiveCostumeId { get; set; }
		}

		public class BootData
		{
			public int CharacterId { get; set; }

			public UnitType UnitType { get; set; }

			public CostumePartType CostumePartType { get; set; }

			public bool IsMVOnlyDeckEdit { get; set; }

			public int MVOnlyDeckMemberIndex { get; set; }

			public CostumePage StartPage
			{
				get
				{
					CostumePartType costumePartType = CostumePartType;
					return (costumePartType + -1 == CostumePartType.undefined) ? CostumePage.Accessory : ((CostumePage)((((costumePartType + -1 == CostumePartType.body) ? 1 : 0) & 1) << 1));
				}
			}
		}

		private const int DATA_MAP_CHUNKED_COUNT_PER_FRAME = 2048;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CostumeSelectView costumeSelectView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CostumeSelectInfoView infoView;

		[global::UnityEngine.SerializeField]
		private UIParts3DCharacterViewer characterViewer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform extentionColliderParent;

		[global::UnityEngine.SerializeField]
		private TweenRotation newIconMasterTween;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform topContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rightContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform bottomContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform windowRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton decideButton;

		[global::UnityEngine.SerializeField]
		private CostumeSelectMVSettings mvSettings;

		[global::UnityEngine.SerializeField]
		private UIPartsSortOrder sortOrder;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CostumeSelectSortDropdown sortDropdown;

		[global::UnityEngine.SerializeField]
		private UIPartsToggle tryOnToggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject tryOnBackGround;

		private MasterGameCharacter masterCharacter;

		private UserCharacterCostume3D userCharacterCostume3D;

		private global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> accessoryList;

		private global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> bodyList;

		private global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> hairList;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> bodyAllMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> accessoryAllMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> hairAllMap;

		private readonly global::Sekai.UI.CostumeSelectViewUseCase viewUseCase = new global::Sekai.UI.CostumeSelectViewUseCase();

		private CostumePage _currentPage;

		private EditData backupEditData;

		private UnitType selectUnitType;

		private global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey _sortKey;

		private SelectMode currentSelectMode;

		private int? cachedTryOnBodyColorIndex;

		private int? cachedTryOnHeadColorIndex;

		private CostumeSelectSortOrder _costumeSelectSortOrder = new CostumeSelectSortOrder();

		private MasterCostume3DDataModel _bodyCostume;

		private MasterCostume3DDataModel _headCostume;

		private MasterCostume3DDataModel _hairCostume;

		private BootData _bootData;

		private global::UnityEngine.GameObject favoriteButton;

		private readonly global::Sekai.MVPlayer.MVServerFilter serverFilter = new global::Sekai.MVPlayer.MVServerFilter();

		private global::Sekai.MVPlayer.MVHairSwapSpec committedHairSwap;

		private global::Sekai.MVPlayer.MVHairSwapSpec workingHairSwap;

		private readonly global::System.Collections.Generic.List<int> donorDedicatedHeadMapKeys = new global::System.Collections.Generic.List<int>();

		private CharacterModelRenderStudio previewStudio;
		private MasterGameCharacterUnit defaultMotionUnit;
		private MVPreviewMotionSelection selectedPreviewMotion;
		private int motionRequestVersion;
		private string motionStatusText;
		private string motionErrorText;
		private bool isClosing;

		private bool IsTryOn => currentSelectMode == SelectMode.TryOn;

		private bool IsMVHairSwapSlot => _bootData != null && _bootData.IsMVOnlyDeckEdit && _bootData.MVOnlyDeckMemberIndex >= 0;

		private bool HasActiveWorkingHairSwap => workingHairSwap != null && workingHairSwap.IsActive;

		private bool HasActiveCommittedHairSwap => committedHairSwap != null && committedHairSwap.IsActive;

		protected override void OnBoot(BootArgBase bootArg)
		{
			UIParts3DCharacterViewer uIParts3DCharacterViewer = characterViewer;
			uIParts3DCharacterViewer.Hold = true;
			uIParts3DCharacterViewer.Initialize(Model3DViewerType.CostumeSelect, isResizeScreenContentSize: false);
			_currentPage = CostumePage.Body;
			backupEditData = default;
			if (ScreenManager.Instance.BootArgObject != null)
			{
				object bootArgObject = ScreenManager.Instance.BootArgObject;
				if (bootArgObject != null && bootArgObject is BootData)
				{
					BootData bootData = bootArgObject as BootData;
					object bootArgObject2 = ScreenManager.Instance.BootArgObject;
					if (bootArgObject2 != null)
					{
						_bootData = bootArgObject2 as BootData;
						if (bootArgObject2 is BootData)
						{
							BootData bootData2 = bootArgObject2 as BootData;
						}
					}
					else
					{
						_bootData = null;
					}
					CostumePartType costumePartType = _bootData.CostumePartType;
					_currentPage = ((costumePartType + -1 == CostumePartType.undefined) ? CostumePage.Accessory : ((CostumePage)((((costumePartType + -1 == CostumePartType.body) ? 1 : 0) & 1) << 1)));
					Setup(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(_bootData.CharacterId), _bootData.UnitType);
					ScreenManager.Instance.BootArgObject = null;
				}
			}
			bool flag = CostumeUtility.IsChangeableUnit(masterCharacter);
			global::UnityEngine.GameObject gameObject = mvSettings.gameObject;
			if (flag)
			{
				gameObject.SetActive(value: true);
				BootData bootData3 = _bootData;
				mvSettings.Setup(masterCharacter, selectUnitType, mvOnlyDeckMemberIndex: bootData3.MVOnlyDeckMemberIndex, isMVOnlyDeckEdit: bootData3.IsMVOnlyDeckEdit);
			}
			else
			{
				gameObject.SetActive(value: false);
				mvSettings.SetEnableSubmit(enable: false);
			}
			StartCoroutine(CreateCostumeAllMap(selectUnitType, ScreenBootDone));
		}

		/// <summary>
		/// What the slot wears now. It stays in the lists when 显示未上线内容 was turned off after it was put on: this screen
		/// takes the first costume of a list for one it cannot find there, and the decide button would save that.
		/// </summary>
		private global::System.Collections.Generic.HashSet<int> WornCostumeIds()
		{
			UserCharacterCostume3D worn = LoadWornCostume();
			return worn == null ? new global::System.Collections.Generic.HashSet<int>()
				: new global::System.Collections.Generic.HashSet<int> { worn.headCostume3dId, worn.hairCostume3dId, worn.bodyCostume3dId };
		}

		private global::System.Collections.IEnumerator CreateCostumeAllMap(UnitType availableUnit, global::System.Action onFinished)
		{
			bodyAllMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData>();
			accessoryAllMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData>();
			hairAllMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData>();
			LoadSlotHairSwapState();
			int index = 0;
			MasterGameCharacter masterGameCharacter = masterCharacter;
			foreach (MasterCostume3D item in viewUseCase.GetFilteredMasterCostume3D(masterGameCharacter.id, availableUnit, WornCostumeIds()))
			{
				CostumePartType costumePartType = item.CostumePartType;
				if (costumePartType != CostumePartType.head)
				{
					if (costumePartType == CostumePartType.body)
					{
						if (!bodyAllMap.ContainsKey(item.costume3dGroupId))
						{
							CostumeSelectCell.ViewData value = new CostumeSelectCell.ViewData();
							bodyAllMap.Add(item.costume3dGroupId, value);
						}
						bodyAllMap[item.costume3dGroupId].AddLiveCostume(new MasterCostume3DDataModel(item));
						costumePartType = item.CostumePartType;
						if (costumePartType == CostumePartType.head)
						{
							goto IL_03c8;
						}
					}
					goto IL_04fa;
				}
				IL_03c8:
				if (!accessoryAllMap.ContainsKey(item.costume3dGroupId))
				{
					CostumeSelectCell.ViewData value2 = new CostumeSelectCell.ViewData();
					accessoryAllMap.Add(item.costume3dGroupId, value2);
				}
				accessoryAllMap[item.costume3dGroupId].AddLiveCostume(new MasterCostume3DDataModel(item));
				costumePartType = item.CostumePartType;
				IL_04fa:
				if (costumePartType == CostumePartType.hair)
				{
					if (!hairAllMap.ContainsKey(item.costume3dGroupId))
					{
						CostumeSelectCell.ViewData value3 = new CostumeSelectCell.ViewData();
						hairAllMap.Add(item.costume3dGroupId, value3);
					}
					hairAllMap[item.costume3dGroupId].AddLiveCostume(new MasterCostume3DDataModel(item));
				}
				int num = index;
				index = num + 1;
				if ((((num & 0x7FF) + 1) & 0x7FF) == 0)
				{
					yield return null;
				}
			}
			AppendDonorHairsToMap();
			SyncDonorDedicatedHeadsInMap();
			SetCompatibleIds();
			onFinished?.Invoke();
		}

		private void LoadSlotHairSwapState()
		{
			committedHairSwap = null;
			workingHairSwap = null;
			if (!IsMVHairSwapSlot)
			{
				return;
			}
			global::Sekai.MVPlayer.MVHairSwapSpec raw = global::Sekai.MVPlayer.MVHairSwapStore.GetSlotRaw(_bootData.MVOnlyDeckMemberIndex);
			if (raw != null && raw.HasDonorCharacter)
			{
				committedHairSwap = raw.Clone();
				workingHairSwap = raw.Clone();
			}
		}

		private void AppendDonorHairsToMap()
		{
			if (!IsMVHairSwapSlot || workingHairSwap == null || !workingHairSwap.HasDonorCharacter)
			{
				return;
			}
			int donorCharId = workingHairSwap.donorCharacterId;
			global::System.Collections.Generic.List<global::Sekai.MVPlayer.MVDonorHairOption> opts = global::Sekai.MVPlayer.MVHairCatalog.ListHairOptions(donorCharId, workingHairSwap.donorHairCostume3dId);
			if (opts == null || opts.Count == 0)
			{
				return;
			}
			MasterDataManager master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			var nativeSameCharBundles = new global::System.Collections.Generic.HashSet<string>(global::System.StringComparer.Ordinal);
			if (masterCharacter != null && donorCharId == masterCharacter.id)
			{
				foreach (CostumeSelectCell.ViewData nativeHair in hairAllMap.Values)
				{
					if (nativeHair?.DefautCostume == null) continue;
					MasterCostume3DModel nm = master.GetMasterCostume3DModel(nativeHair.DefautCostume.Id, selectUnitType);
					if (nm != null && !string.IsNullOrEmpty(nm.assetbundleName))
					{
						nativeSameCharBundles.Add(nm.assetbundleName);
					}
				}
			}
			int order = 0;
			for (int i = 0; i < opts.Count; i++)
			{
				global::Sekai.MVPlayer.MVDonorHairOption opt = opts[i];
				if (opt == null || string.IsNullOrEmpty(opt.AssetbundleName)) continue;
				if (nativeSameCharBundles.Contains(opt.AssetbundleName))
				{
					bool isCurrentActive = HasActiveWorkingHairSwap
						&& workingHairSwap.donorHairCostume3dId == opt.Costume3dId
						&& string.Equals(workingHairSwap.donorAssetbundleName, opt.AssetbundleName, global::System.StringComparison.Ordinal);
					if (!isCurrentActive) continue;
				}
				MasterCostume3D mc = master.GetMasterCostume3D(opt.Costume3dId);
				if (mc == null) continue;
				CostumeSelectCell.ViewData vd = new CostumeSelectCell.ViewData();
				vd.AddLiveCostume(new MasterCostume3DDataModel(mc));
				vd.IsDonorHair = true;
				vd.DonorCharacterId = opt.CharacterId;
				vd.DonorUnit = opt.Unit;
				vd.DonorAssetbundleName = opt.AssetbundleName;
				vd.DonorDisplayLabel = opt.DisplayLabel;
				vd.DonorOrder = order;
				hairAllMap[-2000000 - order] = vd;
				order++;
			}
		}

		private void SyncDonorDedicatedHeadsInMap()
		{
			if (accessoryAllMap == null)
			{
				return;
			}
			for (int i = 0; i < donorDedicatedHeadMapKeys.Count; i++)
			{
				accessoryAllMap.Remove(donorDedicatedHeadMapKeys[i]);
			}
			donorDedicatedHeadMapKeys.Clear();
			if (!IsMVHairSwapSlot || !HasActiveWorkingHairSwap)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MVPlayer.MVDonorHeadOption> heads = global::Sekai.MVPlayer.MVHairCatalog.ListDedicatedHeadOptions(
				workingHairSwap.donorCharacterId,
				workingHairSwap.donorHairCostume3dId,
				workingHairSwap.DonorUnitType,
				committedHairSwap != null ? committedHairSwap.donorHeadCostume3dId : 0);
			if (heads == null || heads.Count == 0)
			{
				return;
			}
			MasterDataManager master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			var byGroup = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MVPlayer.MVDonorHeadOption>>();
			var groupOrder = new global::System.Collections.Generic.List<int>();
			for (int i = 0; i < heads.Count; i++)
			{
				global::Sekai.MVPlayer.MVDonorHeadOption h = heads[i];
				if (h == null) continue;
				int gKey = h.GroupId > 0 ? h.GroupId : h.Costume3dId;
				if (!byGroup.TryGetValue(gKey, out var bucket))
				{
					bucket = new global::System.Collections.Generic.List<global::Sekai.MVPlayer.MVDonorHeadOption>();
					byGroup[gKey] = bucket;
					groupOrder.Add(gKey);
				}
				bucket.Add(h);
			}
			for (int g = 0; g < groupOrder.Count; g++)
			{
				var bucket = byGroup[groupOrder[g]];
				bucket.Sort((a, b) =>
				{
					int cmp = a.ColorId.CompareTo(b.ColorId);
					if (cmp != 0) return cmp;
					cmp = a.Seq.CompareTo(b.Seq);
					return cmp != 0 ? cmp : a.Costume3dId.CompareTo(b.Costume3dId);
				});
				CostumeSelectCell.ViewData vd = new CostumeSelectCell.ViewData();
				global::Sekai.MVPlayer.MVDonorHeadOption first = bucket[0];
				vd.IsDonorDedicatedHead = true;
				vd.DonorCharacterId = first.CharacterId;
				vd.DonorUnit = first.Unit;
				vd.DonorAssetbundleName = first.AssetbundleName;
				vd.DonorDisplayLabel = first.CostumeName;
				vd.DonorLinkedHairCostume3dId = workingHairSwap.donorHairCostume3dId;
				for (int j = 0; j < bucket.Count; j++)
				{
					MasterCostume3D mc = master.GetMasterCostume3D(bucket[j].Costume3dId);
					if (mc != null)
					{
						vd.AddLiveCostume(new MasterCostume3DDataModel(mc));
					}
				}
				if (vd.Costumes.Count > 0)
				{
					int mapKey = -1000000 - g;
					accessoryAllMap[mapKey] = vd;
					donorDedicatedHeadMapKeys.Add(mapKey);
				}
			}
		}

		private bool IsCommittedHairCell(CostumeSelectCell.ViewData vd)
		{
			if (vd == null || vd.DefautCostume == null)
			{
				return false;
			}
			if (HasActiveCommittedHairSwap)
			{
				return vd.IsDonorHair
					&& vd.DefautCostume.Id == committedHairSwap.donorHairCostume3dId
					&& string.Equals(vd.DonorAssetbundleName, committedHairSwap.donorAssetbundleName, global::System.StringComparison.Ordinal);
			}
			return !vd.IsDonorHair && vd.Costumes != null && vd.Costumes.Any((MasterCostume3DDataModel x) => x.Id == userCharacterCostume3D.hairCostume3dId);
		}

		private bool IsCommittedAccessoryCell(CostumeSelectCell.ViewData vd)
		{
			if (vd == null || vd.DefautCostume == null)
			{
				return false;
			}
			if (HasActiveCommittedHairSwap && committedHairSwap.HasDedicatedHead)
			{
				return vd.IsDonorDedicatedHead
					&& vd.Costumes != null
					&& vd.Costumes.Any((MasterCostume3DDataModel x) => x.Id == committedHairSwap.donorHeadCostume3dId);
			}
			return !vd.IsDonorDedicatedHead && vd.Costumes != null && vd.Costumes.Any((MasterCostume3DDataModel x) => x.Id == userCharacterCostume3D.headCostume3dId);
		}

		private void ApplySettingOverridesForHair()
		{
			if (hairAllMap == null) return;
			foreach (CostumeSelectCell.ViewData vd in hairAllMap.Values)
			{
				vd.SettingUpSortOverride = IsMVHairSwapSlot ? (bool?)IsCommittedHairCell(vd) : null;
			}
		}

		private void ApplySettingOverridesForAccessory()
		{
			if (accessoryAllMap == null) return;
			foreach (CostumeSelectCell.ViewData vd in accessoryAllMap.Values)
			{
				vd.SettingUpSortOverride = IsMVHairSwapSlot ? (bool?)IsCommittedAccessoryCell(vd) : null;
			}
		}

		private int GetDefaultNoneAccessoryId()
		{
			MasterCostume3DModel defAcc = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetDefaultAccessory3dCostumeModel(masterCharacter.id, selectUnitType);
			if (defAcc != null)
			{
				return defAcc.costume3dId;
			}
			if (accessoryAllMap != null)
			{
				foreach (CostumeSelectCell.ViewData vd in accessoryAllMap.Values)
				{
					if (!vd.IsDonorDedicatedHead && vd.DefautCostume != null && vd.DefautCostume.IsUnset)
					{
						return vd.DefautCostume.Id;
					}
				}
			}
			return userCharacterCostume3D != null ? userCharacterCostume3D.headCostume3dId : 0;
		}

		private bool IsNativeDedicatedHead(int headCostume3dId)
		{
			MasterCostume3DModel model = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(headCostume3dId, selectUnitType);
			return model != null && model.HeadCostume3dAssetbundleType == HeadCostume3dAssetbundleType.head_and_hair;
		}

		private int GetSafeNativeHairIdForViewer()
		{
			CostumeSelectCell.ViewData selHair = viewUseCase.SelectedHairCostume;
			if (selHair != null && !selHair.IsDonorHair)
			{
				return viewUseCase.GetSelectedCostumeHeadId();
			}
			return userCharacterCostume3D != null ? userCharacterCostume3D.hairCostume3dId : 0;
		}

		private int GetSafeNativeAccessoryIdForViewer()
		{
			if (HasActiveWorkingHairSwap && workingHairSwap.HasDedicatedHead)
			{
				return GetDefaultNoneAccessoryId();
			}
			CostumeSelectCell.ViewData selAcc = viewUseCase.SelectedAccessoryCostume;
			if (selAcc != null && !selAcc.IsDonorDedicatedHead)
			{
				return viewUseCase.GetSelectedCostumeAccessoryId();
			}
			return GetDefaultNoneAccessoryId();
		}

		private CostumeSelectCell.ViewData FindDonorHairViewData(global::Sekai.MVPlayer.MVHairSwapSpec spec)
		{
			if (spec == null || !spec.IsActive || hairList == null) return null;
			for (int i = 0; i < hairList.Count; i++)
			{
				CostumeSelectCell.ViewData h = hairList[i];
				if (h != null && h.IsDonorHair && h.DefautCostume != null
					&& h.DefautCostume.Id == spec.donorHairCostume3dId
					&& string.Equals(h.DonorAssetbundleName, spec.donorAssetbundleName, global::System.StringComparison.Ordinal))
				{
					return h;
				}
			}
			return null;
		}

		private CostumeSelectCell.ViewData FindDonorDedicatedHeadViewData(global::Sekai.MVPlayer.MVHairSwapSpec spec)
		{
			if (spec == null || !spec.IsActive || !spec.HasDedicatedHead || accessoryList == null) return null;
			for (int i = 0; i < accessoryList.Count; i++)
			{
				CostumeSelectCell.ViewData a = accessoryList[i];
				if (a != null && a.IsDonorDedicatedHead && a.FindAndSelect(spec.donorHeadCostume3dId) != null)
				{
					return a;
				}
			}
			return null;
		}

		private void UpdateWorkingDonorHeadFromCostume(CostumeSelectCell.ViewData accCell, MasterCostume3DDataModel chosenColor)
		{
			if (workingHairSwap == null || !workingHairSwap.IsActive || chosenColor == null) return;
			workingHairSwap.donorHeadCostume3dId = chosenColor.Id;
			global::System.Collections.Generic.List<global::Sekai.MVPlayer.MVDonorHeadOption> heads = global::Sekai.MVPlayer.MVHairCatalog.ListDedicatedHeadOptions(
				workingHairSwap.donorCharacterId,
				workingHairSwap.donorHairCostume3dId,
				workingHairSwap.DonorUnitType,
				chosenColor.Id);
			global::Sekai.MVPlayer.MVDonorHeadOption match = heads.FirstOrDefault((global::Sekai.MVPlayer.MVDonorHeadOption h) => h.Costume3dId == chosenColor.Id);
			if (match != null)
			{
				workingHairSwap.donorHeadAssetbundleName = match.AssetbundleName;
				workingHairSwap.donorHeadDisplayName = match.DisplayLabel;
			}
			else
			{
				workingHairSwap.donorHeadAssetbundleName = !string.IsNullOrEmpty(chosenColor.AssetBundleName) ? chosenColor.AssetBundleName : (accCell?.DonorAssetbundleName ?? string.Empty);
				string colorSuffix = !string.IsNullOrEmpty(chosenColor.ColorName) ? $" ({chosenColor.ColorName})" : string.Empty;
				workingHairSwap.donorHeadDisplayName = (chosenColor.Name ?? string.Empty) + colorSuffix;
			}
		}

		private void SyncHairOverlay()
		{
			if (isClosing || !IsMVHairSwapSlot) return;
			string wearer = masterCharacter != null ? (masterCharacter.firstName ?? string.Empty) + (masterCharacter.givenName ?? string.Empty) : string.Empty;
			global::Sekai.MVPlayer.MVHairLiveTweakOverlay.Sync(this, workingHairSwap, wearer);
		}

		void global::Sekai.MVPlayer.MVHairLiveTweakOverlay.IHost.OnHairTweaked(global::Sekai.MVPlayer.MVHairSwapSpec spec)
		{
			workingHairSwap = spec;
			characterViewer.KeepHairTweaks(spec);
		}

		void global::Sekai.MVPlayer.MVHairLiveTweakOverlay.IHost.OnHairRebuild(global::Sekai.MVPlayer.MVHairSwapSpec spec)
		{
			workingHairSwap = spec;
			characterViewer.SetHairSwap(spec, forceReload: true, playSe: false);
		}

		/// <summary>Settings of hair that is already worn are kept at once; hair still being tried on waits for the decide button.</summary>
		void global::Sekai.MVPlayer.MVHairLiveTweakOverlay.IHost.OnHairSettled(global::Sekai.MVPlayer.MVHairSwapSpec spec)
		{
			if (!IsMVHairSwapSlot || !HasActiveCommittedHairSwap || !committedHairSwap.SameHair(spec)) return;
			committedHairSwap = spec;
			global::Sekai.MVPlayer.MVHairSwapStore.SetSlot(_bootData.MVOnlyDeckMemberIndex, spec);
			global::Sekai.MVPlayer.MVPresets.KeepSong();
		}

		private void RefreshList()
		{
			RefreshItemCostumeList(_currentPage);
			if (currentSelectMode != SelectMode.TryOn)
			{
				SetSelectedBodyCostume(viewUseCase.SelectedBodyCostume.SelectCostume.Id);
				if (HasActiveWorkingHairSwap && workingHairSwap.HasDedicatedHead)
				{
					CostumeSelectCell.ViewData donorHead = FindDonorDedicatedHeadViewData(workingHairSwap);
					if (donorHead != null)
					{
						viewUseCase.SetSelectedAccessoryCostume(donorHead);
						viewUseCase.SetSelectedAccessoryColor(null);
					}
					else
					{
						SetSelectedAccessoryCostume(viewUseCase.SelectedAccessoryCostume.SelectCostume.Id);
					}
				}
				else
				{
					SetSelectedAccessoryCostume(viewUseCase.SelectedAccessoryCostume.SelectCostume.Id);
				}
				if (HasActiveWorkingHairSwap)
				{
					CostumeSelectCell.ViewData donorHair = FindDonorHairViewData(workingHairSwap);
					if (donorHair != null)
					{
						viewUseCase.SetSelectedHairCostume(donorHair);
					}
					else
					{
						SetSelectedHairCostume(viewUseCase.SelectedHairCostume.SelectCostume.Id);
					}
				}
				else
				{
					SetSelectedHairCostume(viewUseCase.SelectedHairCostume.SelectCostume.Id);
				}
				InitialzeSelectedColors();
			}
			CreateListView();
		}

		private void RefreshScreen()
		{
			UpdateData();
			if (currentSelectMode != SelectMode.TryOn)
			{
				InitializeModelCostume();
			}
			RefreshList();
		}

		private void UpdateData()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CostumeSelectCell.ViewData> item in bodyAllMap)
			{
				item.Value.UpdateData();
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CostumeSelectCell.ViewData> item2 in accessoryAllMap)
			{
				item2.Value.UpdateData();
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CostumeSelectCell.ViewData> item3 in hairAllMap)
			{
				item3.Value.UpdateData();
			}
		}

		private void Setup(MasterGameCharacter master, UnitType unitType)
		{
			masterCharacter = master;
			selectUnitType = unitType;
			isClosing = false;
			defaultMotionUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(master.id, unitType);
			characterViewer.OnChangeModel = (CharacterModelRenderStudio studio) =>
			{
				if (isClosing || studio == null) return;
				previewStudio = studio;
				if (selectedPreviewMotion == null)
				{
					studio.PlayMotion(defaultMotionUnit, Model3dMotionType.Costume, resetSpringBone: true, forceUpdate: false);
				}
				else
				{
					ApplyPreviewMotion(selectedPreviewMotion, forceUpdate: true);
				}
			};
			// ReSekai: the preview's motions load synchronously (MotionController), so a motion bundle not on disk yet was
			// downloaded with the screen frozen. Fetch them in the background now, while the model's own bundles download.
			if (defaultMotionUnit != null)
			{
				AssetBundleManager bundles = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
				StartCoroutine(bundles.DownloadOnDemandAsync(AssetBundleNames.GetModel3DMotionBundleName(defaultMotionUnit, Model3dMotionType.Costume)));
				StartCoroutine(bundles.DownloadOnDemandAsync(AssetBundleNames.GetModel3DCommonMotionBundleName("default")));
			}
		}

		protected override void OnInitComponent()
		{
			UIParts3DCharacterViewer uIParts3DCharacterViewer = characterViewer;
			currentSelectMode = SelectMode.Wear;
			uIParts3DCharacterViewer.SetupExtentionColliderParent(extentionColliderParent);
			viewUseCase.ResetAll();
			InitializeModelCostume();
			CreateItemCostumeList();
			SelectDefaultCostume();
			SetSelectingCostume();
			if (HasActiveWorkingHairSwap)
			{
				CreateItemCostumeList();
				SelectDefaultCostume();
			}
			InitialzeSelectedColors();
			InitSelectView();
			CreateListView();
			SetCallback();
			UpdateDecideButtonView();
			UpdateTryOnButton();
			UpdateTryOnBackGround();
			UpdateSelectedCostumeInfo();
			MVPreviewMotionOverlay.Sync(this, masterCharacter != null ? masterCharacter.FullName : string.Empty, selectedPreviewMotion, motionStatusText, motionErrorText);
			SyncHairOverlay();
		}

		void MVPreviewMotionOverlay.IHost.OnMotionSelected(MVPreviewMotionSelection selection)
		{
			ApplyPreviewMotion(selection, forceUpdate: true, userRequest: true);
		}

		void MVPreviewMotionOverlay.IHost.OnMotionReset()
		{
			RestoreDefaultMotion();
		}

		void MVPreviewMotionOverlay.IHost.OnMotionReplay()
		{
			if (selectedPreviewMotion == null) RestoreDefaultMotion();
			else ApplyPreviewMotion(selectedPreviewMotion, forceUpdate: true, userRequest: true);
		}

		private void RestoreDefaultMotion()
		{
			if (isClosing) return;
			++motionRequestVersion;
			selectedPreviewMotion = null;
			if (previewStudio != null && defaultMotionUnit != null)
			{
				previewStudio.PlayMotion(defaultMotionUnit, Model3dMotionType.Costume, resetSpringBone: true, forceUpdate: true);
			}
			SetMotionStatus();
		}

		private void SetMotionStatus(string status = null, string error = null)
		{
			motionStatusText = status;
			motionErrorText = error;
			MVPreviewMotionOverlay.Sync(this, masterCharacter != null ? masterCharacter.FullName : string.Empty, selectedPreviewMotion, motionStatusText, motionErrorText);
		}

		private void ApplyPreviewMotion(MVPreviewMotionSelection selection, bool forceUpdate, bool userRequest = false)
		{
			if (isClosing) return;
			// A rebuild while another choice downloads must neither cancel that request nor replace its status.
			// Restore the last successful motion on the new model only if it is still ready to play.
			if (!userRequest && motionStatusText != null)
			{
				AssetBundleManager bundles = global::CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
				if (bundles.ExistsBundleFile(selection.BundleName) && bundles.GetOnDemandTargets(selection.BundleName).Count == 0
					&& bundles.GetDownloadedBundlePath(selection.BundleName) != null)
				{
					previewStudio.PlayMotionByBundleName(selection.BundleName, resetSpringBone: true, forceUpdate: forceUpdate);
				}
				return;
			}
			StartCoroutine(ApplyPreviewMotionRoutine(selection, ++motionRequestVersion, forceUpdate));
		}

		private IEnumerator ApplyPreviewMotionRoutine(MVPreviewMotionSelection selection, int version, bool forceUpdate)
		{
			AssetBundleManager bundles = global::CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			if (!bundles.ExistsBundleFile(selection.BundleName))
			{
				SetMotionStatus(error: "当前资源版本不包含该动作");
				yield break;
			}
			bool download = bundles.GetOnDemandTargets(selection.BundleName).Count > 0 || bundles.GetDownloadedBundlePath(selection.BundleName) == null;
			if (download || previewStudio == null) SetMotionStatus("正在加载动作…");
			if (download)
			{
				yield return StartCoroutine(bundles.DownloadOnDemandAsync(selection.BundleName));
				if (version != motionRequestVersion || isClosing) yield break;
				// GiveUpAfter can leave the target list empty even when the file was never downloaded.
				if (bundles.GetDownloadedBundlePath(selection.BundleName) == null || bundles.GetOnDemandTargets(selection.BundleName).Count > 0)
				{
					SetMotionStatus(error: "动作下载失败，请检查网络连接后重试");
					yield break;
				}
			}
			while (previewStudio == null && version == motionRequestVersion && !isClosing) yield return null;
			if (version != motionRequestVersion || isClosing) yield break;

			// Only commit a choice once it can actually replace the currently playing motion.
			previewStudio.PlayMotionByBundleName(selection.BundleName, resetSpringBone: true, forceUpdate: forceUpdate);
			selectedPreviewMotion = selection;
			SetMotionStatus();
		}

		private void SetCallback()
		{
			UIPartsSortOrder uIPartsSortOrder = sortOrder;
			uIPartsSortOrder.Setup(uIPartsSortOrder.SortOrderBy, OnClickSortOrder);
			sortDropdown.Setup(_sortKey, OnSortCallBack);
			tryOnToggle.OnToggleOn = SwitchTryOn;
			tryOnToggle.OnToggleOff = SwitchWear;
			decideButton.onClick.RemoveAllListeners();
			decideButton.onClick.AddListener(OnClickDecideButton);
			if (favoriteButton == null)
			{
				favoriteButton = global::Sekai.MVPlayer.CostumeFavorites.CreateButton(sortOrder, sortDropdown.transform as global::UnityEngine.RectTransform, GetPageCostume, OnClickFavorite);
			}
			serverFilter.Setup(sortDropdown, favoriteButton != null ? favoriteButton.transform as global::UnityEngine.RectTransform : null, () => GetPageList(_currentPage), CreateListView);
		}

		/// <summary>The costume selected on the page shown: what the star button stars.</summary>
		private CostumeSelectCell.ViewData GetPageCostume()
		{
			return _currentPage switch
			{
				CostumePage.Body => viewUseCase.SelectedBodyCostume,
				CostumePage.Accessory => viewUseCase.SelectedAccessoryCostume,
				CostumePage.Hair => viewUseCase.SelectedHairCostume,
				_ => null,
			};
		}

		/// <summary>
		/// Stars or unstars the selected costume and sorts the page again, so a starred one goes up at once (the list scrolls
		/// to the top to show it there). Only the order changes: cells keep their colours and selection.
		/// </summary>
		private void OnClickFavorite(CostumeSelectCell.ViewData data)
		{
			bool on = global::Sekai.MVPlayer.CostumeFavorites.Toggle(data);
			UserCharacterCostume3D worn = userCharacterCostume3D;
			SortOrderBy order = sortOrder.SortOrderBy;
			switch (_currentPage)
			{
			case CostumePage.Body:
				bodyList = _costumeSelectSortOrder.SortCostumes(_sortKey, bodyAllMap, CostumePartType.body, order, worn.bodyCostume3dId, _headCostume, _hairCostume);
				break;
			case CostumePage.Accessory:
				ApplySettingOverridesForAccessory();
				accessoryList = _costumeSelectSortOrder.SortCostumes(_sortKey, accessoryAllMap, CostumePartType.head, order, worn.headCostume3dId, _bodyCostume, _hairCostume);
				break;
			case CostumePage.Hair:
				ApplySettingOverridesForHair();
				hairList = _costumeSelectSortOrder.SortCostumes(_sortKey, hairAllMap, CostumePartType.hair, order, worn.hairCostume3dId, _bodyCostume, _headCostume);
				break;
			}
			costumeSelectView.RefreshScroller(resetContentPosition: on);
		}

		private void InitSelectView()
		{
			costumeSelectView.OnSelectedIndexChanged = OnTabSelectIndexChanged;
			global::Sekai.UI.CostumeSelectView.SelectViewData selectViewData = new global::Sekai.UI.CostumeSelectView.SelectViewData();
			selectViewData.CostumePage = _currentPage;
			costumeSelectView.OnInit(selectViewData);
		}

		private void SelectDefaultCostume()
		{
			SetSelectedBodyCostume(userCharacterCostume3D.bodyCostume3dId);
			if (HasActiveWorkingHairSwap && workingHairSwap.HasDedicatedHead)
			{
				CostumeSelectCell.ViewData donorHead = FindDonorDedicatedHeadViewData(workingHairSwap);
				if (donorHead != null)
				{
					viewUseCase.SetSelectedAccessoryCostume(donorHead);
					if (currentSelectMode == SelectMode.Wear) viewUseCase.SetSelectedAccessoryColor(null);
				}
				else
				{
					SetSelectedAccessoryCostume(userCharacterCostume3D.headCostume3dId);
				}
			}
			else
			{
				SetSelectedAccessoryCostume(userCharacterCostume3D.headCostume3dId);
			}
			if (HasActiveWorkingHairSwap)
			{
				CostumeSelectCell.ViewData donorHair = FindDonorHairViewData(workingHairSwap);
				if (donorHair != null)
				{
					viewUseCase.SetSelectedHairCostume(donorHair);
				}
				else
				{
					SetSelectedHairCostume(userCharacterCostume3D.hairCostume3dId);
				}
			}
			else
			{
				SetSelectedHairCostume(userCharacterCostume3D.hairCostume3dId);
			}
			viewUseCase.SetSelectedCostume(_currentPage);
		}

		private void SwitchTryOn()
		{
			currentSelectMode = SelectMode.TryOn;
			SetSelectingCostume();
			RefreshItemCostumeList(_currentPage);
			switch (_currentPage)
			{
			case CostumePage.Body:
				cachedTryOnBodyColorIndex = null;
				break;
			case CostumePage.Accessory:
				cachedTryOnHeadColorIndex = null;
				break;
			}
			costumeSelectView.RefreshScroller();
			UpdateTryOnButton();
			UpdateDecideButtonView();
			UpdateTryOnBackGround();
		}

		private void SwitchWear()
		{
			currentSelectMode = SelectMode.Wear;
			if (IsMVHairSwapSlot)
			{
				workingHairSwap = committedHairSwap != null ? committedHairSwap.Clone() : null;
				SyncDonorDedicatedHeadsInMap();
				SortHeadCostume(_sortKey, sortOrder.SortOrderBy);
				SortHairCostume(_sortKey, sortOrder.SortOrderBy);
			}
			SelectDefaultCostume();
			SetColorSelectDefault(viewUseCase.SelectedCostumeData);
			SetSelectingCostume();
			RefreshItemCostumeList(_currentPage);
			UpdateDecideButtonView();
			RefreshModel(RefreshType.ChangeParts);
			costumeSelectView.RefreshScroller(resetContentPosition: false);
			UpdateSelectedCostumeInfo();
			UpdateTryOnButton();
			UpdateTryOnBackGround();
			SyncHairOverlay();
		}

		public bool GetIgnoreFixCostumeAPI()
		{
			return mvSettings.IgnoreFixCostumeUserData;
		}

		private void OnSortCallBack(global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey sortKey)
		{
			if (_sortKey != sortKey)
			{
				_sortKey = sortKey;
				RefreshList();
			}
		}

		private void OnClickSortOrder(SortOrderBy sortOrderType)
		{
			RefreshList();
		}

		/// <summary>The costume saved for the slot, or the character's own when the slot has none.</summary>
		private UserCharacterCostume3D LoadWornCostume()
		{
			if (_bootData.IsMVOnlyDeckEdit)
			{
				UserCharacterCostume3D slot = GetMVOnlyCharacterCostume3D();
				if (slot != null && slot.bodyCostume3dId != 0 && slot.hairCostume3dId != 0)
				{
					return global::Sekai.MVPlayer.MVWardrobe.Wearable(slot.characterId, slot.unit, slot.headCostume3dId, slot.hairCostume3dId, slot.bodyCostume3dId);
				}
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(masterCharacter.id, selectUnitType);
		}

		private void InitializeModelCostume()
		{
			this.userCharacterCostume3D = LoadWornCostume();
			UserCharacterCostume3D userCharacterCostume3D2 = this.userCharacterCostume3D;
			if (userCharacterCostume3D2 != null)
			{
				int headCostume3dId = userCharacterCostume3D2.headCostume3dId;
				backupEditData.AccessoryLiveCostumeId = headCostume3dId;
				int hairCostume3dId = userCharacterCostume3D2.hairCostume3dId;
				int bodyCostume3dId = userCharacterCostume3D2.bodyCostume3dId;
				backupEditData.BodyLiveCostumeId = bodyCostume3dId;
				backupEditData.HairLiveCostumeId = hairCostume3dId;
				SetSelectingCostume();
			}
			else
			{
				global::CP.LogUtility.LogError("userCharacterLiveCostume is null");
			}
		}

		private UserCharacterCostume3D GetMVOnlyCharacterCostume3D()
		{
			UserCharacterCostume3D userCharacterCostume3D = new UserCharacterCostume3D();
			MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
			BootData bootData = _bootData;
			MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
			int mVOnlyDeckMemberIndex = bootData.MVOnlyDeckMemberIndex;
			if ((uint)mVOnlyDeckMemberIndex >= (uint)mVOnlyDeckCostumeDatas.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostume = mVOnlyDeckCacheData.MVOnlyDeckFixCostume;
			if (mVOnlyDeckFixCostume == null)
			{
				throw new global::System.NullReferenceException();
			}
			MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mVOnlyDeckCostumeDatas[mVOnlyDeckMemberIndex];
			if (mVOnlyDeckFixCostume.IsValid)
			{
				MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostume2 = mVOnlyDeckCacheData.MVOnlyDeckFixCostume;
				if (mVOnlyDeckCostumeLocalData.UnitType != mVOnlyDeckFixCostume2.UnitType)
				{
					BootData bootData2 = _bootData;
					if (mVOnlyDeckFixCostume2.characterId == bootData2.CharacterId)
					{
						UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
						BootData bootData3 = _bootData;
						return instance.GetCharacterCostume3D(bootData3.CharacterId, mVOnlyDeckCacheData.MVOnlyDeckFixCostume.UnitType);
					}
				}
			}
			userCharacterCostume3D.bodyCostume3dId = mVOnlyDeckCostumeLocalData.bodyCostume3dId;
			int headCostume3dId = mVOnlyDeckCostumeLocalData.headCostume3dId;
			int hairCostume3dId = mVOnlyDeckCostumeLocalData.hairCostume3dId;
			userCharacterCostume3D.headCostume3dId = headCostume3dId;
			userCharacterCostume3D.hairCostume3dId = hairCostume3dId;
			BootData bootData4 = _bootData;
			userCharacterCostume3D.characterId = bootData4.CharacterId;
			userCharacterCostume3D.unit = bootData4.UnitType.ToString();
			return userCharacterCostume3D;
		}

		private void SetSelectingCostume()
		{
			global::Sekai.UI.CostumeSelectViewUseCase costumeSelectViewUseCase = viewUseCase;
			ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect;
			MasterCostume3DDataModel masterCostume3DDataModel;
			if (costumeSelectViewUseCase == null)
			{
				screenLayerLiveCostumeSelect = this;
				masterCostume3DDataModel = new MasterCostume3DDataModel(userCharacterCostume3D.bodyCostume3dId);
			}
			else
			{
				CostumeSelectCell.ViewData selectedBodyCostume = costumeSelectViewUseCase.SelectedBodyCostume;
				if (selectedBodyCostume == null)
				{
					screenLayerLiveCostumeSelect = this;
					masterCostume3DDataModel = new MasterCostume3DDataModel(userCharacterCostume3D.bodyCostume3dId);
				}
				else
				{
					masterCostume3DDataModel = selectedBodyCostume.DefautCostume;
					if (masterCostume3DDataModel == null)
					{
						screenLayerLiveCostumeSelect = ((costumeSelectViewUseCase != null) ? this : null);
						masterCostume3DDataModel = new MasterCostume3DDataModel(userCharacterCostume3D.bodyCostume3dId);
					}
					else
					{
						screenLayerLiveCostumeSelect = ((costumeSelectViewUseCase != null) ? this : null);
					}
				}
			}
			screenLayerLiveCostumeSelect._bodyCostume = masterCostume3DDataModel;
			global::Sekai.UI.CostumeSelectViewUseCase costumeSelectViewUseCase2 = viewUseCase;
			ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect2;
			MasterCostume3DDataModel masterCostume3DDataModel2;
			if (costumeSelectViewUseCase2 == null)
			{
				screenLayerLiveCostumeSelect2 = this;
				masterCostume3DDataModel2 = new MasterCostume3DDataModel(userCharacterCostume3D.headCostume3dId);
			}
			else
			{
				CostumeSelectCell.ViewData selectedAccessoryCostume = costumeSelectViewUseCase2.SelectedAccessoryCostume;
				if (selectedAccessoryCostume == null)
				{
					screenLayerLiveCostumeSelect2 = this;
					masterCostume3DDataModel2 = new MasterCostume3DDataModel(userCharacterCostume3D.headCostume3dId);
				}
				else
				{
					masterCostume3DDataModel2 = selectedAccessoryCostume.DefautCostume;
					if (masterCostume3DDataModel2 == null)
					{
						screenLayerLiveCostumeSelect2 = ((costumeSelectViewUseCase2 != null) ? this : null);
						masterCostume3DDataModel2 = new MasterCostume3DDataModel(userCharacterCostume3D.headCostume3dId);
					}
					else
					{
						screenLayerLiveCostumeSelect2 = ((costumeSelectViewUseCase2 != null) ? this : null);
					}
				}
			}
			screenLayerLiveCostumeSelect2._headCostume = masterCostume3DDataModel2;
			global::Sekai.UI.CostumeSelectViewUseCase costumeSelectViewUseCase3 = viewUseCase;
			ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect3;
			MasterCostume3DDataModel masterCostume3DDataModel3;
			if (costumeSelectViewUseCase3 == null)
			{
				screenLayerLiveCostumeSelect3 = this;
				masterCostume3DDataModel3 = new MasterCostume3DDataModel(userCharacterCostume3D.hairCostume3dId);
			}
			else
			{
				CostumeSelectCell.ViewData selectedHairCostume = costumeSelectViewUseCase3.SelectedHairCostume;
				if (selectedHairCostume == null)
				{
					screenLayerLiveCostumeSelect3 = this;
					masterCostume3DDataModel3 = new MasterCostume3DDataModel(userCharacterCostume3D.hairCostume3dId);
				}
				else
				{
					masterCostume3DDataModel3 = selectedHairCostume.DefautCostume;
					if (masterCostume3DDataModel3 == null)
					{
						screenLayerLiveCostumeSelect3 = ((costumeSelectViewUseCase3 != null) ? this : null);
						masterCostume3DDataModel3 = new MasterCostume3DDataModel(userCharacterCostume3D.hairCostume3dId);
					}
					else
					{
						screenLayerLiveCostumeSelect3 = ((costumeSelectViewUseCase3 != null) ? this : null);
					}
				}
			}
			screenLayerLiveCostumeSelect3._hairCostume = masterCostume3DDataModel3;
		}

		private void CreateItemCostumeList()
		{
			SortBodyCostume(_sortKey, sortOrder.SortOrderBy);
			SortHeadCostume(_sortKey, sortOrder.SortOrderBy);
			SortHairCostume(_sortKey, sortOrder.SortOrderBy);
		}

		private void RefreshItemCostumeList(CostumePage currentPage)
		{
			switch (currentPage)
			{
			case CostumePage.Body:
				SortBodyCostume(_sortKey, sortOrder.SortOrderBy);
				return;
			case CostumePage.Accessory:
				SortHeadCostume(_sortKey, sortOrder.SortOrderBy);
				return;
			case CostumePage.Hair:
				SortHairCostume(_sortKey, sortOrder.SortOrderBy);
				return;
			}
			global::CP.LogUtility.LogError($"想定外のCostumePageです : {currentPage}");
		}

		private void SortBodyCostume(global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrder)
		{
			UserCharacterCostume3D userCharacterCostume3D = this.userCharacterCostume3D;
			bodyList = _costumeSelectSortOrder.SortCostumes(sortKey, bodyAllMap, CostumePartType.body, sortOrder, userCharacterCostume3D.bodyCostume3dId, _headCostume, _hairCostume);
			CreateBodyCostumeColorData();
		}

		private void CreateBodyCostumeColorData()
		{
			global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> list = bodyList;
			if (list.Count < 1)
			{
				return;
			}
			foreach (CostumeSelectCell.ViewData item in list)
			{
				global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell.ViewData> colors = item.Colors;
				int count = colors.Count;
				colors.Clear();
				foreach (MasterCostume3DDataModel item2 in item.Costumes.OrderBy((MasterCostume3DDataModel x) => x.ColorId))
				{
					global::Sekai.UI.CostumeSelectColorCell.ViewData viewData = new global::Sekai.UI.CostumeSelectColorCell.ViewData();
					viewData.MasterData = item2;
					viewData.UserData = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(item2.Id);
					item.Colors.Add(viewData);
				}
			}
		}

		private void SortHeadCostume(global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrder)
		{
			SyncDonorDedicatedHeadsInMap();
			ApplySettingOverridesForAccessory();
			UserCharacterCostume3D userCharacterCostume3D = this.userCharacterCostume3D;
			accessoryList = _costumeSelectSortOrder.SortCostumes(sortKey, accessoryAllMap, CostumePartType.head, sortOrder, userCharacterCostume3D.headCostume3dId, _bodyCostume, _hairCostume);
			CreateAccessoryCostumeColorData();
		}

		private void CreateAccessoryCostumeColorData()
		{
			global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> list = accessoryList;
			if (list.Count < 1)
			{
				return;
			}
			foreach (CostumeSelectCell.ViewData item in list)
			{
				global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell.ViewData> colors = item.Colors;
				int count = colors.Count;
				colors.Clear();
				foreach (MasterCostume3DDataModel item2 in item.Costumes.OrderBy((MasterCostume3DDataModel x) => x.ColorId))
				{
					global::Sekai.UI.CostumeSelectColorCell.ViewData viewData = new global::Sekai.UI.CostumeSelectColorCell.ViewData();
					viewData.MasterData = item2;
					viewData.UserData = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(item2.Id);
					item.Colors.Add(viewData);
				}
			}
		}

		private void SortHairCostume(global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrder)
		{
			ApplySettingOverridesForHair();
			UserCharacterCostume3D userCharacterCostume3D = this.userCharacterCostume3D;
			hairList = _costumeSelectSortOrder.SortCostumes(sortKey, hairAllMap, CostumePartType.hair, sortOrder, userCharacterCostume3D.hairCostume3dId, _bodyCostume, _headCostume);
		}

		private void SetCompatibleIds()
		{
			global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] masterCostume3dModelNotAvailablePatterns = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3dModelNotAvailablePatterns();
			if (masterCostume3dModelNotAvailablePatterns == null)
			{
				return;
			}
			foreach (CostumeSelectCell.ViewData value in accessoryAllMap.Values)
			{
				CostumeSelectCell.ViewData accessory = value;
				int[] accessoryIncompatibleHairIds = (from x in masterCostume3dModelNotAvailablePatterns.Where((global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern x) =>
					{
						MasterCostume3DDataModel defautCostume = accessory.DefautCostume;
						if (x.headCostume3dId == defautCostume.Id)
						{
							ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect = this;
							return x.Unit == screenLayerLiveCostumeSelect.selectUnitType;
						}
						return false;
					})
					select x.hairCostume3dId).ToArray();
				accessory.SetAccessoryIncompatibleHairIds(accessoryIncompatibleHairIds);
			}
			foreach (CostumeSelectCell.ViewData value2 in hairAllMap.Values)
			{
				CostumeSelectCell.ViewData hair = value2;
				int[] hairIncompatibleAccessoryIds = (from x in masterCostume3dModelNotAvailablePatterns.Where((global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern x) =>
					{
						MasterCostume3DDataModel defautCostume = hair.DefautCostume;
						if (x.hairCostume3dId == defautCostume.Id)
						{
							ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect = this;
							return x.Unit == screenLayerLiveCostumeSelect.selectUnitType;
						}
						return false;
					})
					select x.headCostume3dId).ToArray();
				hair.SetHairIncompatibleAccessoryIds(hairIncompatibleAccessoryIds);
			}
		}

		private void SetSelectedBodyCostume(int id)
		{
			global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> list = bodyList;
			if (list.Count < 1)
			{
				return;
			}
			viewUseCase.SetSelectedBodyCostume(list[0]);
			if (currentSelectMode == SelectMode.Wear)
			{
				viewUseCase.SetSelectedBodyColor(null);
			}
			foreach (CostumeSelectCell.ViewData body in bodyList)
			{
				if (body.FindAndSelect(id) == null)
				{
					continue;
				}
				viewUseCase.SetSelectedBodyCostume(body);
				break;
			}
		}

		private void SetSelectedAccessoryCostume(int id)
		{
			global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> list = accessoryList;
			if (list.Count < 1)
			{
				return;
			}
			viewUseCase.SetSelectedAccessoryCostume(list[0]);
			if (currentSelectMode == SelectMode.Wear)
			{
				viewUseCase.SetSelectedAccessoryColor(null);
			}
			foreach (CostumeSelectCell.ViewData accessory in accessoryList)
			{
				if (accessory.IsDonorDedicatedHead || accessory.FindAndSelect(id) == null)
				{
					continue;
				}
				viewUseCase.SetSelectedAccessoryCostume(accessory);
				break;
			}
		}

		private void SetSelectedHairCostume(int id)
		{
			global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> list = hairList;
			if (list.Count < 1)
			{
				return;
			}
			viewUseCase.SetSelectedHairCostume(list[0]);
			foreach (CostumeSelectCell.ViewData hair in hairList)
			{
				if (hair.IsDonorHair || hair.FindAndSelect(id) == null)
				{
					continue;
				}
				viewUseCase.SetSelectedHairCostume(hair);
				break;
			}
		}

		private void InitialzeSelectedColors()
		{
			global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> list = bodyList;
			if (list.Count >= 1)
			{
				foreach (CostumeSelectCell.ViewData item in list)
				{
					MasterCostume3DDataModel masterCostume3DDataModel = item.FindAndSelect(userCharacterCostume3D.bodyCostume3dId);
					global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell.ViewData> colors = item.Colors;
					if (masterCostume3DDataModel != null)
					{
						if (0 >= colors.Count)
						{
							continue;
						}
						int num = 0;
						while (true)
						{
							if (colors[num].MasterData != masterCostume3DDataModel)
							{
								colors = item.Colors;
								if (num + 1 >= colors.Count)
								{
									break;
								}
								num++;
								continue;
							}
							item.SelectColors(num);
							break;
						}
					}
					else
					{
						if (0 >= colors.Count)
						{
							continue;
						}
						int num2 = 0;
						while (true)
						{
							if (colors[num2].UserData.Status != CostumeStatus.available)
							{
								colors = item.Colors;
								if (num2 + 1 >= colors.Count)
								{
									break;
								}
								num2++;
								continue;
							}
							item.SelectColors(num2);
							break;
						}
					}
				}
			}
			global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> list2 = accessoryList;
			if (list2.Count <= 0)
			{
				return;
			}
			foreach (CostumeSelectCell.ViewData item2 in list2)
			{
				int targetAccId = item2.IsDonorDedicatedHead && HasActiveWorkingHairSwap && workingHairSwap.HasDedicatedHead
					? workingHairSwap.donorHeadCostume3dId
					: userCharacterCostume3D.headCostume3dId;
				MasterCostume3DDataModel masterCostume3DDataModel2 = item2.FindAndSelect(targetAccId);
				global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell.ViewData> colors2 = item2.Colors;
				if (masterCostume3DDataModel2 != null)
				{
					if (0 >= colors2.Count)
					{
						continue;
					}
					int num3 = 0;
					while (true)
					{
						if (colors2[num3].MasterData != masterCostume3DDataModel2)
						{
							colors2 = item2.Colors;
							if (num3 + 1 >= colors2.Count)
							{
								break;
							}
							num3++;
							continue;
						}
						item2.SelectColors(num3);
						break;
					}
				}
				else
				{
					if (0 >= colors2.Count)
					{
						continue;
					}
					int num4 = 0;
					while (true)
					{
						if (colors2[num4].UserData.Status != CostumeStatus.available)
						{
							colors2 = item2.Colors;
							if (num4 + 1 >= colors2.Count)
							{
								break;
							}
							num4++;
							continue;
						}
						item2.SelectColors(num4);
						break;
					}
				}
			}
		}

		private void CreateListView()
		{
			global::UnityEngine.Events.UnityAction<int, int, global::UnityEngine.GameObject> onCreateCell = _currentPage switch
			{
				CostumePage.Accessory => (global::UnityEngine.Events.UnityAction<int, int, global::UnityEngine.GameObject>)OnSetupAccessoryCell, 
				CostumePage.Hair => OnSetupHairCell, 
				CostumePage.Body => OnSetupBodyCell, 
				_ => null, 
			};
			CostumePage currentPage = _currentPage;
			costumeSelectView.CreateListView(onCreateCell, serverFilter.Of(GetPageList(currentPage)).Count);
		}

		private global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> GetPageList(CostumePage page)
		{
			return page switch
			{
				CostumePage.Body => bodyList,
				CostumePage.Accessory => accessoryList,
				CostumePage.Hair => hairList,
				_ => null,
			};
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.CostumeSelectCell.ViewData> GetViewDataList(CostumePage page)
		{
			return page switch
			{
				CostumePage.Body => (global::System.Collections.Generic.IEnumerable<global::Sekai.CostumeSelectCell.ViewData>)bodyList, 
				CostumePage.Accessory => accessoryList, 
				CostumePage.Hair => hairList, 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
		}

		private void OnSetupAccessoryCell(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			CostumeSelectCell cell = instance.GetComponent<CostumeSelectCell>();
			CostumeSelectCell.ViewData viewData = serverFilter.Of(accessoryList)[dataIndex];
			viewData.IsSelected = viewUseCase.SelectedAccessoryCostume.Equals(viewData);
			viewData.IsSettingUp = IsMVHairSwapSlot ? IsCommittedAccessoryCell(viewData) : (viewData.FindAndSelect(userCharacterCostume3D.headCostume3dId) != null);
			viewData.Icons = viewData.GetHeadIcons();
			viewData.IsTryOn = currentSelectMode == SelectMode.TryOn;
			cell.Setup(viewData, newIconMasterTween, selectUnitType);
			cell.OnClick = (CostumeSelectCell.ViewData x) =>
			{
				CostumeSelectCell costumeSelectCell = cell;
				ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect = this;
				global::UnityEngine.Transform transform = costumeSelectCell.transform;
				screenLayerLiveCostumeSelect.OnClickAccessoryCell(x, (transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			};
		}

		private void OnSetupBodyCell(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			CostumeSelectCell cell = instance.GetComponent<CostumeSelectCell>();
			CostumeSelectCell.ViewData viewData = serverFilter.Of(bodyList)[dataIndex];
			viewData.IsSelected = viewUseCase.SelectedBodyCostume.Equals(viewData);
			viewData.IsSettingUp = viewData.FindAndSelect(userCharacterCostume3D.bodyCostume3dId) != null;
			viewData.Icons = viewData.GetBodyIcons();
			viewData.IsTryOn = currentSelectMode == SelectMode.TryOn;
			cell.Setup(viewData, newIconMasterTween, selectUnitType);
			cell.OnClick = (CostumeSelectCell.ViewData x) =>
			{
				CostumeSelectCell costumeSelectCell = cell;
				ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect = this;
				global::UnityEngine.Transform transform = costumeSelectCell.transform;
				screenLayerLiveCostumeSelect.OnClickBodyCell(x, null);
			};
		}

		private void OnSetupHairCell(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			CostumeSelectCell component = instance.GetComponent<CostumeSelectCell>();
			CostumeSelectCell.ViewData viewData = serverFilter.Of(hairList)[dataIndex];
			viewData.IsSelected = viewUseCase.SelectedHairCostume.Equals(viewData);
			viewData.IsSettingUp = IsMVHairSwapSlot ? IsCommittedHairCell(viewData) : (viewData.FindAndSelect(userCharacterCostume3D.hairCostume3dId) != null);
			viewData.Icons = viewData.GetHairIcons();
			viewData.IsTryOn = currentSelectMode == SelectMode.TryOn;
			component.Setup(viewData, newIconMasterTween, selectUnitType);
			component.OnClick = OnClickHairCell;
		}

		private void OnTabSelectIndexChanged(int index)
		{
			SetSelectingCostume();
			switch (index)
			{
			case 0:
			{
				if (viewUseCase.SelectedBodyCostume == null)
				{
					return;
				}
				SortBodyCostume(_sortKey, sortOrder.SortOrderBy);
				CostumeSelectCell.ViewData selectedHairCostume = viewUseCase.SelectedBodyCostume;
				CostumePage currentPage = CostumePage.Body;
				UpdateCurrentCostumeInfo(selectedHairCostume);
				_currentPage = currentPage;
				break;
			}
			case 1:
			{
				if (viewUseCase.SelectedAccessoryCostume == null)
				{
					return;
				}
				SortHeadCostume(_sortKey, sortOrder.SortOrderBy);
				CostumeSelectCell.ViewData selectedHairCostume = viewUseCase.SelectedAccessoryCostume;
				CostumePage currentPage = CostumePage.Accessory;
				UpdateCurrentCostumeInfo(selectedHairCostume);
				_currentPage = currentPage;
				break;
			}
			case 2:
			{
				if (viewUseCase.SelectedHairCostume == null)
				{
					return;
				}
				SortHairCostume(_sortKey, sortOrder.SortOrderBy);
				CostumeSelectCell.ViewData selectedHairCostume = viewUseCase.SelectedHairCostume;
				CostumePage currentPage = CostumePage.Hair;
				UpdateCurrentCostumeInfo(selectedHairCostume);
				_currentPage = currentPage;
				break;
			}
			}
			CreateListView();
			SetColorSelectDefault(viewUseCase.SelectedCostumeData);
		}

		private void OnClickAccessoryCell(CostumeSelectCell.ViewData viewData, global::UnityEngine.RectTransform cellTransform)
		{
			global::UnityEngine.RectTransform cellTransform2 = cellTransform;
			bool isSelectable = viewData.IsSelectable;
			CostumeSelectCell.ViewData viewData2 = viewData;
			CostumeHairConfirmDialog costumeHairConfirmDialog;
			if (isSelectable)
			{
				if (!viewData2.IsSelected)
				{
					switch (_currentPage)
					{
					case CostumePage.Body:
						cachedTryOnBodyColorIndex = null;
						break;
					case CostumePage.Accessory:
						cachedTryOnHeadColorIndex = null;
						break;
					}
					SetColorSelectDefault(viewData);
					if (viewData.IsDonorDedicatedHead && HasActiveWorkingHairSwap)
					{
						UpdateWorkingDonorHeadFromCostume(viewData, viewData.SelectCostume);
						SelectingDownAll(CostumePage.Accessory);
						viewData.IsSelected = true;
						viewUseCase.SetSelectedAccessoryCostume(viewData);
						viewUseCase.SetSelectedAccessoryColor(viewData.SelectedColor);
						SetSelectingCostume();
						UpdateCurrentCostumeInfo(viewData);
						characterViewer.SetHairSwapAndParts(
							selectUnitType,
							workingHairSwap,
							null,
							null,
							new MasterCostume3DDataModel(GetDefaultNoneAccessoryId()),
							forceReload: true,
							playSe: true);
						costumeSelectView.RefreshScroller(resetContentPosition: false);
						SyncHairOverlay();
						ShowColorSelectBalloon(viewData, cellTransform);
						return;
					}
					if (!viewData.IsDonorDedicatedHead && HasActiveWorkingHairSwap
						&& (viewData.DefautCostume.IsUnset || !IsNativeDedicatedHead(viewData.SelectCostume.Id)))
					{
						bool wasDedicatedHead = workingHairSwap.HasDedicatedHead;
						workingHairSwap.ClearDedicatedHead();
						SelectingDownAll(CostumePage.Accessory);
						viewData.IsSelected = true;
						viewUseCase.SetSelectedAccessoryCostume(viewData);
						viewUseCase.SetSelectedAccessoryColor(viewData.SelectedColor);
						SetSelectingCostume();
						UpdateCurrentCostumeInfo(viewData);
						characterViewer.SetHairSwapAndParts(
							selectUnitType,
							workingHairSwap,
							null,
							null,
							viewData.SelectCostume,
							forceReload: wasDedicatedHead,
							playSe: true);
						costumeSelectView.RefreshScroller(resetContentPosition: false);
						SyncHairOverlay();
						ShowColorSelectBalloon(viewData, cellTransform);
						return;
					}
					int id = viewUseCase.SelectedHairCostume.SelectCostume.Id;
					int id2 = viewData.SelectCostume.Id;
					if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.AnyMasterCostume3dModelAvailablePatterns(id, id2, selectUnitType))
					{
						global::Sekai.ApiData.MasterCostume3dModelDefaultHair defaultPattern = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3dModelDefaultHair(id2, selectUnitType);
						if (defaultPattern != null)
						{
							UserCostume3DStatus costume3DStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(defaultPattern.hairCostume3dId);
							if (costume3DStatus != null && costume3DStatus.Status != CostumeStatus.available)
							{
								switch (currentSelectMode)
								{
								default:
									return;
								case SelectMode.Wear:
								{
									global::Sekai.UI.CostumeSelectReleaseConditionsContent.ViewData viewData3 = new global::Sekai.UI.CostumeSelectReleaseConditionsContent.ViewData();
									viewData3.Type = global::Sekai.UI.CostumeSelectReleaseConditionsContent.ViewType.Warning;
									viewData3.UserResource = viewData.UserResource;
									viewData3.cellData = viewData;
									viewData3.SelectUnitType = selectUnitType;
									global::Sekai.UI.CostumeSelectInfoView.ViewData viewData4 = new global::Sekai.UI.CostumeSelectInfoView.ViewData();
									viewData4.ContentData = viewData3;
									infoView.Setup(viewData4);
									return;
								}
								case SelectMode.TryOn:
									break;
								}
								costumeHairConfirmDialog = ShowConfirmDialog(() =>
								{
									global::Sekai.ApiData.MasterCostume3dModelDefaultHair masterCostume3dModelDefaultHair = defaultPattern;
									CostumeSelectCell.ViewData costumeSelectCell = GetCostumeSelectCell(CostumePage.Hair, masterCostume3dModelDefaultHair.hairCostume3dId);
									ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect = this;
									CostumeSelectCell.ViewData viewData5 = viewData;
									if (costumeSelectCell != null)
									{
										screenLayerLiveCostumeSelect.ChangeHairAndAccessorySelected(costumeSelectCell, viewData5);
									}
									else
									{
										screenLayerLiveCostumeSelect.ChangeAccessorySelected(viewData5);
									}
									screenLayerLiveCostumeSelect.ShowColorSelectBalloon(viewData5, null);
								});
								goto IL_03f7;
							}
						}
						costumeHairConfirmDialog = ShowConfirmDialog(() =>
						{
							global::Sekai.ApiData.MasterCostume3dModelDefaultHair masterCostume3dModelDefaultHair = defaultPattern;
							CostumeSelectCell.ViewData costumeSelectCell = GetCostumeSelectCell(CostumePage.Hair, masterCostume3dModelDefaultHair.hairCostume3dId);
							ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect = this;
							CostumeSelectCell.ViewData viewData5 = viewData;
							if (costumeSelectCell != null)
							{
								screenLayerLiveCostumeSelect.ChangeHairAndAccessorySelected(costumeSelectCell, viewData5);
							}
							else
							{
								screenLayerLiveCostumeSelect.ChangeAccessorySelected(viewData5);
							}
							screenLayerLiveCostumeSelect.ShowColorSelectBalloon(viewData5, null);
						});
						goto IL_03f7;
					}
					viewData2 = viewData;
					ChangeAccessorySelected(viewData2);
				}
				ShowColorSelectBalloon(viewData2, cellTransform);
			}
			else
			{
				ShowReleaseConditions(viewData2);
			}
			return;
			IL_03f7:
			if (costumeHairConfirmDialog != null)
			{
				costumeHairConfirmDialog.Setup(viewData.DefautCostume.Id, isHairChange: false, selectUnitType);
			}
		}

		private void ShowReleaseConditions(CostumeSelectCell.ViewData viewData)
		{
			global::Sekai.UI.CostumeSelectReleaseConditionsContent.ViewData viewData2 = new global::Sekai.UI.CostumeSelectReleaseConditionsContent.ViewData();
			viewData2.UserResource = viewData.UserResource;
			viewData2.cellData = viewData;
			viewData2.SelectUnitType = selectUnitType;
			global::Sekai.UI.CostumeSelectInfoView.ViewData viewData3 = new global::Sekai.UI.CostumeSelectInfoView.ViewData();
			viewData3.ContentData = viewData2;
			infoView.Setup(viewData3);
		}

		private CostumeHairConfirmDialog ShowConfirmDialog(global::System.Action onClickOK = null, global::System.Action OnClickCancele = null)
		{
			return ScreenManager.Instance.Show2ButtonDialog<CostumeHairConfirmDialog>(DialogType.CostumeHairConfirmDialog, onClickOK, OnClickCancele);
		}

		private void ChangeAccessorySelected(CostumeSelectCell.ViewData viewData)
		{
			SelectingDownAll(CostumePage.Accessory);
			viewData.IsSelected = true;
			viewUseCase.SetSelectedAccessoryCostume(viewData);
			UpdateCurrentCostumeInfo(viewData);
			characterViewer.ChangeCostumeParts(costume3D: viewData.SelectCostume, unitType: selectUnitType);
			costumeSelectView.RefreshScroller(resetContentPosition: false);
		}

		private void OnSelectedAccessory(CostumeSelectCell.ViewData accessoryViewData, global::UnityEngine.RectTransform cellTransform)
		{
			ChangeAccessorySelected(accessoryViewData);
			ShowColorSelectBalloon(accessoryViewData, cellTransform);
		}

		private void OnSelectedAccessory(CostumeSelectCell.ViewData hairViewData, CostumeSelectCell.ViewData accessoryViewData, global::UnityEngine.RectTransform cellTransform)
		{
			ChangeHairAndAccessorySelected(hairViewData, accessoryViewData);
			ShowColorSelectBalloon(accessoryViewData, cellTransform);
		}

		private void OnClickHairCell(CostumeSelectCell.ViewData viewData)
		{
			bool isSelectable = viewData.IsSelectable;
			CostumeSelectCell.ViewData viewData2 = viewData;
			if (isSelectable)
			{
				if (viewData2.IsSelected)
				{
					return;
				}
				if (viewData2.IsDonorHair && IsMVHairSwapSlot)
				{
					global::Sekai.MVPlayer.MVHairSwapSpec nextSwap = workingHairSwap != null ? workingHairSwap.Clone() : new global::Sekai.MVPlayer.MVHairSwapSpec();
					nextSwap.donorCharacterId = viewData2.DonorCharacterId;
					nextSwap.donorUnit = viewData2.DonorUnit.ToString();
					nextSwap.donorHairCostume3dId = viewData2.DefautCostume.Id;
					nextSwap.donorAssetbundleName = viewData2.DonorAssetbundleName ?? string.Empty;
					nextSwap.donorDisplayName = !string.IsNullOrEmpty(viewData2.DonorDisplayLabel) ? viewData2.DonorDisplayLabel : viewData2.DefautCostume.Name;
					nextSwap.ClearDedicatedHead();
					workingHairSwap = nextSwap;

					MasterCostume3DDataModel resetAccModel = null;
					CostumeSelectCell.ViewData curAcc = viewUseCase.SelectedAccessoryCostume;
					bool needResetAcc = curAcc != null && (curAcc.IsDonorDedicatedHead || (!curAcc.DefautCostume.IsUnset && IsNativeDedicatedHead(viewUseCase.GetSelectedCostumeAccessoryId())));
					SyncDonorDedicatedHeadsInMap();
					if (needResetAcc)
					{
						int noneId = GetDefaultNoneAccessoryId();
						CostumeSelectCell.ViewData noneCell = accessoryAllMap.Values.FirstOrDefault((CostumeSelectCell.ViewData x) => !x.IsDonorDedicatedHead && x.FindAndSelect(noneId) != null);
						if (noneCell != null)
						{
							SelectingDownAll(CostumePage.Accessory);
							noneCell.IsSelected = true;
							viewUseCase.SetSelectedAccessoryCostume(noneCell);
							viewUseCase.SetSelectedAccessoryColor(noneCell.Colors != null && noneCell.Colors.Count > 0 ? noneCell.SelectedColor : null);
							resetAccModel = noneCell.SelectCostume;
						}
						else
						{
							resetAccModel = new MasterCostume3DDataModel(noneId);
						}
					}

					SelectingDownAll(CostumePage.Hair);
					viewData2.IsSelected = true;
					viewUseCase.SetSelectedHairCostume(viewData2);
					SetSelectingCostume();
					SortHeadCostume(_sortKey, sortOrder.SortOrderBy);
					UpdateCurrentCostumeInfo(viewData2);
					characterViewer.SetHairSwapAndParts(
						selectUnitType,
						workingHairSwap,
						null,
						null,
						resetAccModel,
						forceReload: true,
						playSe: true);
					costumeSelectView.RefreshScroller(resetContentPosition: false);
					SyncHairOverlay();
					return;
				}

				bool wasSwapped = HasActiveWorkingHairSwap;
				if (wasSwapped)
				{
					workingHairSwap.ClearActiveHair();
					SyncDonorDedicatedHeadsInMap();
					if (viewUseCase.SelectedAccessoryCostume != null && viewUseCase.SelectedAccessoryCostume.IsDonorDedicatedHead)
					{
						int fallbackAccId = userCharacterCostume3D.headCostume3dId;
						CostumeSelectCell.ViewData nativeAcc = accessoryAllMap.Values.FirstOrDefault((CostumeSelectCell.ViewData x) => !x.IsDonorDedicatedHead && x.FindAndSelect(fallbackAccId) != null)
							?? accessoryAllMap.Values.FirstOrDefault((CostumeSelectCell.ViewData x) => !x.IsDonorDedicatedHead && x.DefautCostume != null && x.DefautCostume.IsUnset);
						if (nativeAcc != null)
						{
							SelectingDownAll(CostumePage.Accessory);
							nativeAcc.IsSelected = true;
							viewUseCase.SetSelectedAccessoryCostume(nativeAcc);
							viewUseCase.SetSelectedAccessoryColor(nativeAcc.Colors != null && nativeAcc.Colors.Count > 0 ? nativeAcc.SelectedColor : null);
						}
					}
					SortHeadCostume(_sortKey, sortOrder.SortOrderBy);
					SyncHairOverlay();
				}

				int id = viewData2.SelectCostume.Id;
				int selectedCostumeAccessoryId = viewUseCase.GetSelectedCostumeAccessoryId();
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.AnyMasterCostume3dModelAvailablePatterns(id, selectedCostumeAccessoryId, selectUnitType))
				{
					ChangeHairSelected(viewData, forceReload: wasSwapped);
					return;
				}
				CostumeHairConfirmDialog costumeHairConfirmDialog = ShowConfirmDialog(() =>
				{
					MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect = this;
					MasterGameCharacter masterGameCharacter = screenLayerLiveCostumeSelect.masterCharacter;
					MasterCostume3DModel masterCostume3DModel = instance.GetDefaultAccessory3dCostumeModel(masterGameCharacter.id, screenLayerLiveCostumeSelect.selectUnitType);
					MasterCostume3DModel masterCostume3DModel2 = masterCostume3DModel;
					if (masterCostume3DModel2 != null)
					{
						CostumeSelectCell.ViewData costumeSelectCell = GetCostumeSelectCell(CostumePage.Accessory, masterCostume3DModel2.costume3dId);
						ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect2 = this;
						if (costumeSelectCell != null)
						{
							screenLayerLiveCostumeSelect2.viewUseCase.SetSelectedAccessoryColor(costumeSelectCell.SelectedColor);
							ChangeHairAndAccessorySelected(viewData, costumeSelectCell);
						}
						else
						{
							CostumeSelectCell.ViewData viewData3 = screenLayerLiveCostumeSelect2.accessoryList.Find((CostumeSelectCell.ViewData x) => !x.IsDonorDedicatedHead && x.DefautCostume.Id == masterCostume3DModel.costume3dId);
							if (viewData3 != null)
							{
								SelectingDownAll(CostumePage.Accessory);
								viewUseCase.SetSelectedAccessoryCostume(viewData3);
								UpdateCurrentCostumeInfo(viewData3);
								ScreenLayerLiveCostumeSelect screenLayerLiveCostumeSelect3 = this;
								CostumeSelectCell.ViewData viewData4 = viewData;
								screenLayerLiveCostumeSelect3.characterViewer.SetHairSwapAndParts(screenLayerLiveCostumeSelect3.selectUnitType, null, hairCostume: viewData4.SelectCostume, bodyCostume: null, accessoryCostume: viewData3.SelectCostume, forceReload: true, playSe: true);
							}
							ChangeHairSelected(viewData, forceReload: true);
						}
					}
				});
				if (costumeHairConfirmDialog != null)
				{
					costumeHairConfirmDialog.Setup(viewData.DefautCostume.Id, isHairChange: true, selectUnitType);
				}
			}
			else
			{
				ShowReleaseConditions(viewData2);
			}
		}

		private void ChangeHairSelected(CostumeSelectCell.ViewData viewData, bool forceReload = false)
		{
			SelectingDownAll(CostumePage.Hair);
			viewData.IsSelected = true;
			viewUseCase.SetSelectedHairCostume(viewData);
			SetSelectingCostume();
			UpdateCurrentCostumeInfo(viewData);
			MasterCostume3DDataModel accModel = forceReload ? new MasterCostume3DDataModel(GetSafeNativeAccessoryIdForViewer()) : null;
			characterViewer.SetHairSwapAndParts(selectUnitType, null, hairCostume: viewData.SelectCostume, bodyCostume: null, accessoryCostume: accModel, forceReload: forceReload, playSe: true);
			costumeSelectView.RefreshScroller(resetContentPosition: false);
		}

		private void ChangeHairAndAccessorySelected(CostumeSelectCell.ViewData hairViewData, CostumeSelectCell.ViewData accessoryViewData)
		{
			bool wasSwapped = HasActiveWorkingHairSwap;
			if (wasSwapped && !hairViewData.IsDonorHair)
			{
				workingHairSwap.ClearActiveHair();
				SyncDonorDedicatedHeadsInMap();
				SyncHairOverlay();
			}
			SelectingDownAll(CostumePage.Hair);
			hairViewData.IsSelected = true;
			viewUseCase.SetSelectedHairCostume(hairViewData);
			SelectingDownAll(CostumePage.Accessory);
			accessoryViewData.IsSelected = true;
			viewUseCase.SetSelectedAccessoryCostume(accessoryViewData);
			switch (_currentPage)
			{
			case CostumePage.Accessory:
				UpdateCurrentCostumeInfo(accessoryViewData);
				break;
			case CostumePage.Hair:
				UpdateCurrentCostumeInfo(hairViewData);
				break;
			}
			characterViewer.SetHairSwapAndParts(selectUnitType, null, hairCostume: hairViewData.SelectCostume, bodyCostume: null, accessoryCostume: accessoryViewData.SelectCostume, forceReload: wasSwapped, playSe: true);
			SetSelectingCostume();
			RefreshItemCostumeList(_currentPage);
			costumeSelectView.RefreshScroller(resetContentPosition: false);
		}

		private void OnClickBodyCell(CostumeSelectCell.ViewData viewData, global::UnityEngine.RectTransform cellTransform)
		{
			if (viewData.IsSelectable)
			{
				if (!viewData.IsSelected)
				{
					switch (_currentPage)
					{
					case CostumePage.Body:
						cachedTryOnBodyColorIndex = null;
						break;
					case CostumePage.Accessory:
						cachedTryOnHeadColorIndex = null;
						break;
					}
					SetColorSelectDefault(viewData);
					SelectingDownAll(CostumePage.Body);
					viewData.IsSelected = true;
					viewUseCase.SetSelectedBodyCostume(viewData);
					UpdateCurrentCostumeInfo(viewData);
					characterViewer.ChangeCostumeParts(costume3D: viewData.SelectCostume, unitType: selectUnitType);
					costumeSelectView.RefreshScroller(resetContentPosition: false);
				}
				ShowColorSelectBalloon(viewData, cellTransform);
			}
			else
			{
				ShowReleaseConditions(viewData);
			}
		}

		private void ShowColorSelectBalloon(CostumeSelectCell.ViewData viewData, global::UnityEngine.RectTransform cellTransform)
		{
			ChangeStep(StepType.ColorSelect);
			if (viewData.IsEnabledCallback)
			{
				viewData.Colors.ForEach((global::Sekai.UI.CostumeSelectColorCell.ViewData x) =>
				{
					x.OnClick = OnClickColorItem;
				});
				global::Sekai.UI.CostumeSelectColorContent.ViewData viewData2 = new global::Sekai.UI.CostumeSelectColorContent.ViewData();
				viewData2.ViewDatas = viewData.Colors.ToArray();
				viewData2.SelectUnitType = viewData.IsDonorEntry ? viewData.DonorUnit : selectUnitType;
				viewData2.Mode = currentSelectMode;
				viewData2.OnClose = OnCloseColorSelectBalloon;
				global::Sekai.UI.CostumeSelectInfoView.ViewData viewData3 = new global::Sekai.UI.CostumeSelectInfoView.ViewData();
				viewData3.ContentData = viewData2;
				infoView.Setup(viewData3);
			}
			else
			{
				infoView.Close();
			}
		}

		private void OnCloseColorSelectBalloon()
		{
			MasterCostume3DDataModel costumeByStepType = GetCostumeByStepType(StepType.CostumeSelect);
			UpdateSelectedCostumeInfo();
		}

		private void SetColorSelectDefault(CostumeSelectCell.ViewData cellData)
		{
			switch (currentSelectMode)
			{
			case SelectMode.Wear:
			{
				MasterCostume3DDataModel masterCostume3DDataModel3 = cellData.FindAndSelect(cellData.DefautCostume.Id);
				foreach (global::Sekai.UI.CostumeSelectColorCell.ViewData color in cellData.Colors)
				{
					color.IsSelected = false;
				}
				UserCharacterCostume3D userCharacterCostume3D;
				if (_bootData.IsMVOnlyDeckEdit)
				{
					userCharacterCostume3D = GetMVOnlyCharacterCostume3D();
				}
				else
				{
					UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					MasterGameCharacter masterGameCharacter = masterCharacter;
					userCharacterCostume3D = instance.GetCharacterCostume3D(masterGameCharacter.id, selectUnitType);
				}
				this.userCharacterCostume3D = userCharacterCostume3D;
				UserCharacterCostume3D userCharacterCostume3D2 = this.userCharacterCostume3D;
				MasterCostume3DDataModel masterCostume3DDataModel4 = new MasterCostume3DDataModel(userCharacterCostume3D2.bodyCostume3dId);
				MasterCostume3DDataModel masterCostume3DDataModel5 = new MasterCostume3DDataModel(userCharacterCostume3D2.headCostume3dId);
				CostumePage currentPage = _currentPage;
				if (currentPage == CostumePage.Body)
				{
					if (masterCostume3DDataModel4.Costume3dGroupId == cellData.DefautCostume.Costume3dGroupId)
					{
						{
							foreach (global::Sekai.UI.CostumeSelectColorCell.ViewData color2 in cellData.Colors)
							{
								if (color2.MasterData.Id != userCharacterCostume3D2.bodyCostume3dId)
								{
									continue;
								}
								MasterCostume3DDataModel masterData = color2.MasterData;
								color2.IsSelected = true;
								MasterCostume3DDataModel masterCostume3DDataModel6 = cellData.FindAndSelect(masterData.Id);
								break;
							}
							break;
						}
					}
					currentPage = _currentPage;
				}
				if (currentPage == CostumePage.Accessory && cellData.IsDonorDedicatedHead && HasActiveWorkingHairSwap && workingHairSwap.HasDedicatedHead)
				{
					bool matchedDonorColor = false;
					foreach (global::Sekai.UI.CostumeSelectColorCell.ViewData color3 in cellData.Colors)
					{
						if (color3.MasterData.Id == workingHairSwap.donorHeadCostume3dId)
						{
							color3.IsSelected = true;
							cellData.FindAndSelect(color3.MasterData.Id);
							matchedDonorColor = true;
							break;
						}
					}
					if (matchedDonorColor) break;
				}
				if (currentPage == CostumePage.Accessory && !cellData.IsDonorDedicatedHead && masterCostume3DDataModel5.Costume3dGroupId == cellData.DefautCostume.Costume3dGroupId)
				{
					foreach (global::Sekai.UI.CostumeSelectColorCell.ViewData color3 in cellData.Colors)
					{
						if (color3.MasterData.Id == userCharacterCostume3D2.headCostume3dId)
						{
							MasterCostume3DDataModel masterData2 = color3.MasterData;
							color3.IsSelected = true;
							MasterCostume3DDataModel masterCostume3DDataModel7 = cellData.FindAndSelect(masterData2.Id);
							break;
						}
					}
					break;
				}
				{
					foreach (global::Sekai.UI.CostumeSelectColorCell.ViewData color4 in cellData.Colors)
					{
						if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(color4.MasterData.Id).Status != CostumeStatus.available)
						{
							continue;
						}
						MasterCostume3DDataModel masterData3 = color4.MasterData;
						color4.IsSelected = true;
						MasterCostume3DDataModel masterCostume3DDataModel8 = cellData.FindAndSelect(masterData3.Id);
						break;
					}
					break;
				}
			}
			case SelectMode.TryOn:
			{
				MasterCostume3DDataModel masterCostume3DDataModel = cellData.FindAndSelect(cellData.DefautCostume.Id);
				{
					foreach (global::Sekai.UI.CostumeSelectColorCell.ViewData color5 in cellData.Colors)
					{
						if (color5.MasterData.Costume3dGroupId == viewUseCase.SelectedCostumeData.SelectedColor.MasterData.Costume3dGroupId)
						{
							int colorId = color5.MasterData.ColorId;
							int colorId2 = viewUseCase.SelectedCostumeData.SelectedColor.MasterData.ColorId;
							color5.IsSelected = colorId == colorId2;
							if (colorId == colorId2)
							{
								MasterCostume3DDataModel masterCostume3DDataModel2 = cellData.FindAndSelect(color5.MasterData.Id);
							}
						}
						else
						{
							color5.IsSelected = false;
						}
					}
					break;
				}
			}
			}
		}

		private void SettingDownAll(CostumePage page, bool isRefresh = false)
		{
			foreach (CostumeSelectCell.ViewData viewData in GetViewDataList(page))
			{
				if (viewData.IsSettingUp)
				{
					viewData.IsSettingUp = false;
				}
			}
			if (isRefresh)
			{
				costumeSelectView.RefreshScroller();
			}
		}

		private void SelectingDownAll(CostumePage page, bool isRefresh = false)
		{
			foreach (CostumeSelectCell.ViewData viewData in GetViewDataList(page))
			{
				if (viewData.IsSelected)
				{
					viewData.IsSelected = false;
				}
			}
			if (isRefresh)
			{
				costumeSelectView.RefreshScroller();
			}
		}

		private CostumeSelectCell.ViewData GetCostumeSelectCell(CostumePage page, int id)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.CostumeSelectCell.ViewData> enumerator = GetViewDataList(page).GetEnumerator();
			CostumeSelectCell.ViewData viewData;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					viewData = enumerator.Current;
					if (!viewData.IsDonorEntry && viewData.DefautCostume.Id == id)
					{
						goto IL_009b;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00d1;
			}
			ex2 = null;
			IL_00d1:
			if (enumerator != null)
			{
				viewData = null;
				goto IL_00f3;
			}
			viewData = null;
			goto IL_0102;
			IL_009b:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00f3;
			}
			ex2 = null;
			IL_0102:
			if (ex2 == null)
			{
				return viewData;
			}
			throw ex2;
			IL_00f3:
			enumerator.Dispose();
			goto IL_0102;
		}

		private void UpdateCurrentCostumeInfo(CostumeSelectCell.ViewData data)
		{
			UpdateSelectedCostumeInfo();
			viewUseCase.SetSelectedCostume(data);
		}

		protected override void OnScreenStart()
		{
			CreateSlideAnimation(topContentRoot.gameObject, target: global::UnityEngine.Vector3.zero, start: new global::UnityEngine.Vector3
			{
				y = 384f
			}).Play(null);
			CreateSlideAnimation(bottomContentRoot.gameObject, target: global::UnityEngine.Vector3.zero, start: new global::UnityEngine.Vector3
			{
				y = -384f
			}).Play(null);
			CreateSlideAnimation(rightContentRoot.gameObject, target: global::UnityEngine.Vector3.zero, start: new global::UnityEngine.Vector3
			{
				x = 1500f
			}).Play(null);
		}

		protected override void OnFinishStartAnimation()
		{
			if (bodyList.Count >= 1 && accessoryList.Count >= 1)
			{
				MasterGameCharacter masterGameCharacter = masterCharacter;
				UserCharacterCostume3D userCharacterCostume3D = this.userCharacterCostume3D;
				int startAccId = (HasActiveWorkingHairSwap && workingHairSwap.HasDedicatedHead) ? GetDefaultNoneAccessoryId() : userCharacterCostume3D.headCostume3dId;
				characterViewer.SetupCurrentEquipCostume(masterGameCharacter.id, selectUnitType, userCharacterCostume3D.bodyCostume3dId, userCharacterCostume3D.hairCostume3dId, startAccId, workingHairSwap);
			}
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		private void ClosePreviewMotion()
		{
			if (isClosing) return;
			isClosing = true;
			++motionRequestVersion;
			if (characterViewer != null) characterViewer.OnChangeModel = null;
			previewStudio = null;
			defaultMotionUnit = null;
			selectedPreviewMotion = null;
			motionStatusText = null;
			motionErrorText = null;
			MVPreviewMotionOverlay.Close();
		}

		private void OnDestroy()
		{
			ClosePreviewMotion();
		}

		protected override void OnExitStart()
		{
			ScreenManager.Instance.OnBackUIScreenOverride = null;
			ClosePreviewMotion();
			global::Sekai.MVPlayer.MVHairLiveTweakOverlay.Close();
			mvSettings.Submit();
		}

		private void ExecuteChangeCostumeAPI()
		{
			if (userCharacterCostume3D != null && masterCharacter != null)
			{
				int selectedCostumeBodyId = viewUseCase.GetSelectedCostumeBodyId();
				int selectedCostumeAccessoryId = viewUseCase.GetSelectedCostumeAccessoryId();
				int selectedCostumeHeadId = viewUseCase.GetSelectedCostumeHeadId();
				if (((EditData)backupEditData).BodyLiveCostumeId != selectedCostumeBodyId || ((EditData)backupEditData).AccessoryLiveCostumeId != selectedCostumeAccessoryId || ((EditData)backupEditData).HairLiveCostumeId != selectedCostumeHeadId)
				{
					UserCharacterCostume3DRequest userCharacterCostume3DRequest = new UserCharacterCostume3DRequest();
					userCharacterCostume3DRequest.headCostume3dId = selectedCostumeAccessoryId;
					userCharacterCostume3DRequest.bodyCostume3dId = selectedCostumeBodyId;
					userCharacterCostume3DRequest.hairCostume3dId = selectedCostumeHeadId;
					// SekaiMV: no server. The game posts this request and takes the changed costume from the answer; here the
					// local wardrobe keeps it and updates UserDataManager, then the screen goes on as after a successful answer.
					global::Sekai.MVPlayer.MVWardrobe.Change(masterCharacter.id, selectUnitType, selectedCostumeAccessoryId, selectedCostumeHeadId, selectedCostumeBodyId);
					OnChangedCostume(userCharacterCostume3DRequest);
				}
			}
		}

		/// <summary>SekaiMV: what OnFinishAPI does after a successful answer.</summary>
		private void OnChangedCostume(UserCharacterCostume3DRequest request)
		{
			backupEditData.AccessoryLiveCostumeId = request.headCostume3dId;
			backupEditData.BodyLiveCostumeId = request.bodyCostume3dId;
			backupEditData.HairLiveCostumeId = request.hairCostume3dId;
			userCharacterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(masterCharacter.id, selectUnitType);
			global::System.Collections.IEnumerator enumerator = global::CP.SystemUtility.DelayCall(this, RefreshScreen, 0.01f);
			SetSelectedBodyCostume(request.bodyCostume3dId);
			SetSelectedAccessoryCostume(request.headCostume3dId);
			SetSelectedHairCostume(request.hairCostume3dId);
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_COSTUME_CHANGE_COMPLETE"));
		}

		private void OnFinishAPI(APICore<UserCharacterCostume3DRequest, SuiteUserCommonResponse> core)
		{
			if (core.CurrentState == APIState.SuccessComplete)
			{
				UserCharacterCostume3DRequest request = core.Request;
				int headCostume3dId = request.headCostume3dId;
				int bodyCostume3dId = request.bodyCostume3dId;
				backupEditData.AccessoryLiveCostumeId = headCostume3dId;
				backupEditData.BodyLiveCostumeId = bodyCostume3dId;
				int hairCostume3dId = request.hairCostume3dId;
				backupEditData.HairLiveCostumeId = hairCostume3dId;
				
				
				
				global::System.Collections.IEnumerator enumerator = global::CP.SystemUtility.DelayCall(this, RefreshScreen, 0.01f);
				SetSelectedBodyCostume(core.Request.bodyCostume3dId);
				SetSelectedAccessoryCostume(core.Request.headCostume3dId);
				SetSelectedHairCostume(core.Request.hairCostume3dId);
				ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_COSTUME_CHANGE_COMPLETE"));
			}
		}

		protected override async void OnExited()
		{
			ClosePreviewMotion();
			userCharacterCostume3D = null;
			await characterViewer.Destroy();
		}

		protected override void OnExitScene()
		{
			ClosePreviewMotion();
			userCharacterCostume3D = null;
		}

		private void OnClickDecideButton()
		{
			global::Sekai.UI.CostumeSelectViewUseCase costumeSelectViewUseCase = viewUseCase;
			if (_currentPage switch
			{
				CostumePage.Accessory => costumeSelectViewUseCase.SelectedAccessoryCostume, 
				CostumePage.Hair => costumeSelectViewUseCase.SelectedHairCostume, 
				_ => costumeSelectViewUseCase.SelectedBodyCostume, 
			} == null)
			{
				return;
			}
			BootData bootData = _bootData;
			if (bootData != null)
			{
				if (!bootData.IsMVOnlyDeckEdit)
				{
					ExecuteChangeCostumeAPI();
					return;
				}
				MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
				BootData bootData2 = _bootData;
				MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
				int mVOnlyDeckMemberIndex = bootData2.MVOnlyDeckMemberIndex;
				int num = mVOnlyDeckCostumeDatas.Length;
				global::Sekai.UI.CostumeSelectViewUseCase costumeSelectViewUseCase2 = viewUseCase;
				MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mVOnlyDeckCostumeDatas[mVOnlyDeckMemberIndex];
				mVOnlyDeckCostumeLocalData.bodyCostume3dId = costumeSelectViewUseCase2.GetSelectedCostumeBodyId();
				if (HasActiveWorkingHairSwap)
				{
					// Keep target character's own hair ID intact as Face B / Hair B dyeing reference.
					mVOnlyDeckCostumeLocalData.headCostume3dId = workingHairSwap.HasDedicatedHead
						? GetDefaultNoneAccessoryId()
						: GetSafeNativeAccessoryIdForViewer();
					global::Sekai.MVPlayer.MVHairSwapStore.SetSlot(mVOnlyDeckMemberIndex, workingHairSwap);
				}
				else
				{
					mVOnlyDeckCostumeLocalData.headCostume3dId = viewUseCase.GetSelectedCostumeAccessoryId();
					mVOnlyDeckCostumeLocalData.hairCostume3dId = viewUseCase.GetSelectedCostumeHeadId();
					if (workingHairSwap != null && workingHairSwap.HasDonorCharacter)
					{
						global::Sekai.MVPlayer.MVHairSwapStore.SetSlot(mVOnlyDeckMemberIndex, workingHairSwap);
					}
					else
					{
						global::Sekai.MVPlayer.MVHairSwapStore.ClearSlot(mVOnlyDeckMemberIndex);
					}
				}
				committedHairSwap = workingHairSwap != null ? workingHairSwap.Clone() : null;
				mVOnlyDeckCostumeLocalData.SetUnitType(selectUnitType);
				global::Sekai.MVPlayer.MVPresets.KeepSong();
				SubWindowDialog subWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_COSTUME_CHANGE_COMPLETE"));
				userCharacterCostume3D = GetMVOnlyCharacterCostume3D();
				global::System.Collections.IEnumerator enumerator = global::CP.SystemUtility.DelayCall(this, RefreshScreen, 0.01f);
				SetSelectedBodyCostume(userCharacterCostume3D.bodyCostume3dId);
				if (HasActiveWorkingHairSwap && workingHairSwap.HasDedicatedHead)
				{
					CostumeSelectCell.ViewData donorHead = FindDonorDedicatedHeadViewData(workingHairSwap);
					if (donorHead != null) viewUseCase.SetSelectedAccessoryCostume(donorHead);
				}
				else
				{
					SetSelectedAccessoryCostume(userCharacterCostume3D.headCostume3dId);
				}
				if (HasActiveWorkingHairSwap)
				{
					CostumeSelectCell.ViewData donorHair = FindDonorHairViewData(workingHairSwap);
					if (donorHair != null) viewUseCase.SetSelectedHairCostume(donorHair);
				}
				else
				{
					SetSelectedHairCostume(userCharacterCostume3D.hairCostume3dId);
				}
			}
			else
			{
				ExecuteChangeCostumeAPI();
			}
		}

		private void OnClickBackButtonForColorSelect(bool isWaitExitAnimation)
		{
			if (currentSelectMode == SelectMode.Wear)
			{
				viewUseCase.ResetSelectedColor(_currentPage);
			}
			RefreshList();
		}

		private void SetCachedTryOnColorIndex(int? nullableIndex)
		{
			switch (_currentPage)
			{
			case CostumePage.Body:
				cachedTryOnBodyColorIndex = nullableIndex;
				break;
			case CostumePage.Accessory:
				cachedTryOnHeadColorIndex = nullableIndex;
				break;
			}
		}

		private void ChangeStep(StepType nextStep)
		{
			MasterCostume3DDataModel costumeByStepType = GetCostumeByStepType(nextStep);
			if (nextStep == StepType.ColorSelect)
			{
				CreateColorList();
			}
			UpdateSelectedCostumeInfo();
		}

		private MasterCostume3DDataModel GetCostumeByStepType(StepType nextStep)
		{
			if (currentSelectMode == SelectMode.TryOn)
			{
				viewUseCase.SetSelectedCostume(_currentPage);
				if (nextStep != StepType.CostumeSelect)
				{
					CostumePage currentPage = _currentPage;
					global::Sekai.UI.CostumeSelectViewUseCase costumeSelectViewUseCase = viewUseCase;
					int? num = ((currentPage != CostumePage.Body) ? cachedTryOnHeadColorIndex : cachedTryOnBodyColorIndex);
					CostumeSelectCell.ViewData selectedCostumeData = costumeSelectViewUseCase.SelectedCostumeData;
					selectedCostumeData.SelectColors((!num.HasValue) ? selectedCostumeData.SelectedColorIndex : num.GetValueOrDefault());
				}
				else
				{
					int selectedColorIndex = viewUseCase.SelectedCostumeData.SelectedColorIndex;
					int? num2 = null;
					num2 = selectedColorIndex;
					switch (_currentPage)
					{
					case CostumePage.Body:
						cachedTryOnBodyColorIndex = num2;
						break;
					case CostumePage.Accessory:
						cachedTryOnHeadColorIndex = num2;
						break;
					}
				}
			}
			switch (_currentPage)
			{
			case CostumePage.Body:
				viewUseCase.SetSelectedBodyColor();
				break;
			case CostumePage.Accessory:
				viewUseCase.SetSelectedAccessoryColor();
				break;
			}
			return viewUseCase.SelectedCostumeData.SelectedColor.MasterData;
		}

		private void CreateColorList()
		{
			viewUseCase.SelectColors();
			switch (_currentPage)
			{
			case CostumePage.Body:
				viewUseCase.SetSelectedBodyColor();
				break;
			case CostumePage.Accessory:
				viewUseCase.SetSelectedAccessoryColor();
				break;
			}
			if (currentSelectMode == SelectMode.Wear)
			{
				viewUseCase.SetAvailable(_currentPage);
			}
		}

		private void UpdateSelectedCostumeInfo()
		{
			global::Sekai.UI.SelectedCostumeView.ViewModel viewModel = new global::Sekai.UI.SelectedCostumeView.ViewModel();
			viewModel.BodyId = viewUseCase.GetSelectedCostumeBodyId();
			viewModel.AccessoryId = viewUseCase.GetSelectedCostumeAccessoryId();
			viewModel.HairId = viewUseCase.GetSelectedCostumeHeadId();
			viewModel.SelectUnitType = selectUnitType;
			if (viewUseCase.SelectedAccessoryCostume != null && viewUseCase.SelectedAccessoryCostume.IsDonorEntry)
			{
				viewModel.HasAccessoryUnitOverride = true;
				viewModel.AccessoryUnitOverride = viewUseCase.SelectedAccessoryCostume.DonorUnit != UnitType.none
					? (UnitType?)viewUseCase.SelectedAccessoryCostume.DonorUnit
					: null;
			}
			if (viewUseCase.SelectedHairCostume != null && viewUseCase.SelectedHairCostume.IsDonorEntry)
			{
				viewModel.HasHairUnitOverride = true;
				viewModel.HairUnitOverride = viewUseCase.SelectedHairCostume.DonorUnit != UnitType.none
					? (UnitType?)viewUseCase.SelectedHairCostume.DonorUnit
					: null;
			}
			costumeSelectView.UpdateSelectedCostumeInfo(viewModel);
		}

		private void OnClickColorItem(global::Sekai.UI.CostumeSelectColorCell.ViewData viewData)
		{
			if (!viewData.IsLocked)
			{
				int num = ((!viewData.Equals(viewUseCase.SelectedBodyColor)) ? (((!viewData.Equals(viewUseCase.SelectedAccessoryColor)) ? 1 : 0) & 1) : 0);
				global::Sekai.UI.CostumeSelectViewUseCase costumeSelectViewUseCase = viewUseCase;
				if (_currentPage != CostumePage.Body)
				{
					costumeSelectViewUseCase.SetSelectedAccessoryColor(viewData);
				}
				else
				{
					costumeSelectViewUseCase.SetSelectedBodyColor(viewData);
				}
				UpdateSelectedCostumeInfo();
				if (num != 0)
				{
					if (_currentPage == CostumePage.Accessory
						&& viewUseCase.SelectedAccessoryCostume != null
						&& viewUseCase.SelectedAccessoryCostume.IsDonorDedicatedHead
						&& HasActiveWorkingHairSwap)
					{
						UpdateWorkingDonorHeadFromCostume(viewUseCase.SelectedAccessoryCostume, viewData.MasterData);
						SyncHairOverlay();
						characterViewer.SetHairSwap(workingHairSwap, forceReload: true, playSe: true);
						return;
					}
					RefreshModel(RefreshType.ChangeParts);
				}
			}
		}

		private void RefreshModel(RefreshType type)
		{
			int selectedCostumeBodyId = viewUseCase.GetSelectedCostumeBodyId();
			int safeHairId = GetSafeNativeHairIdForViewer();
			int safeAccId = GetSafeNativeAccessoryIdForViewer();
			UIParts3DCharacterViewer uIParts3DCharacterViewer = characterViewer;
			if (type != RefreshType.Initialize)
			{
				uIParts3DCharacterViewer.SetHairSwapAndParts(
					selectUnitType,
					HasActiveWorkingHairSwap ? workingHairSwap : null,
					new MasterCostume3DDataModel(safeHairId),
					new MasterCostume3DDataModel(selectedCostumeBodyId),
					new MasterCostume3DDataModel(safeAccId),
					forceReload: false,
					playSe: true);
			}
			else
			{
				MasterGameCharacter masterGameCharacter = masterCharacter;
				uIParts3DCharacterViewer.SetupCurrentEquipCostume(masterGameCharacter.id, selectUnitType, selectedCostumeBodyId, safeHairId, safeAccId, workingHairSwap);
			}
		}

		private void UpdateDecideButtonView()
		{
			global::Sekai.UI.CustomButton customButton;
			bool active;
			switch (currentSelectMode)
			{
			default:
				return;
			case SelectMode.Wear:
				customButton = decideButton;
				active = true;
				break;
			case SelectMode.TryOn:
				customButton = decideButton;
				active = false;
				break;
			}
			customButton.SetActive(active);
		}

		private void UpdateTryOnButton()
		{
			switch (currentSelectMode)
			{
			case SelectMode.Wear:
				tryOnToggle.Setup(UIPartsToggleBase.State.Off);
				break;
			case SelectMode.TryOn:
				tryOnToggle.Setup(UIPartsToggleBase.State.On);
				break;
			}
		}

		private void UpdateTryOnBackGround()
		{
			tryOnBackGround.SetActive(currentSelectMode == SelectMode.TryOn);
		}
	}
}
