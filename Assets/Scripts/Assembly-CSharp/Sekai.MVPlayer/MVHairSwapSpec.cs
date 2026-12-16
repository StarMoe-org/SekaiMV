using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Whose hair a stage slot borrows and how it is made to fit. Saved with the slots and with the presets: the field
	/// names are the file format.
	/// </summary>
	[Serializable]
	public class MVHairSwapSpec
	{
		public const string ForeheadRebake = "rebake";
		public const string ForeheadClean = "clean";
		public const string ForeheadRaw = "raw";

		/// <summary>Who wears it; the store fills this in (<see cref="MVHairSwapStore.SetSlot"/>).</summary>
		public int targetCharacterId;
		public string targetUnit = string.Empty;

		public int donorCharacterId;
		public string donorUnit = string.Empty;
		public int donorHairCostume3dId;
		public string donorAssetbundleName = string.Empty;
		public string donorDisplayName = string.Empty;

		/// <summary>Headgear made for the donor's hair (a head_and_hair costume), worn with it; 0 for none.</summary>
		public int donorHeadCostume3dId;
		public string donorHeadAssetbundleName = string.Empty;
		public string donorHeadDisplayName = string.Empty;

		/// <summary>The hair in the wearer's own hair colour.</summary>
		public bool matchTargetColor = true;

		/// <summary>Without the ribbons and clips that are part of the hair model.</summary>
		public bool stripBuiltInAccessory = true;

		/// <summary>Reshaped to the wearer's head.</summary>
		public bool autoFitHead = true;

		/// <summary>The bangs' shadow on the forehead: the new bangs', none, or the wearer's own as it was.</summary>
		public string foreheadMode = ForeheadRebake;

		// How the fit and the colours are computed.

		/// <summary>Least distance between hair and head, in millimetres.</summary>
		public float marginMm = 1.8f;
		public float eyeAlignWeight = 0.75f;
		public float spatialWeight = 1f;
		public float colorBlend = 1f;
		/// <summary>In turns, -0.5 to 0.5.</summary>
		public float hueShift;
		public float satScale = 1f;
		public float valOffset;

		// What only moves the finished hair (metres and factors): applied at once, without computing anything again.

		public float fitBlend = 1f;
		public float extraWidthScale = 1f;
		public float extraScaleY = 1f;
		public float extraScaleZ = 1f;
		public float extraOffsetY;
		public float extraOffsetZ;
		public float tipProtect = 1f;
		public float bangOffsetY;
		public float bangOffsetZ;

		[JsonIgnore]
		public bool HasDonorCharacter => donorCharacterId > 0;

		/// <summary>False while only the donor has been chosen, not yet a hairstyle.</summary>
		[JsonIgnore]
		public bool IsActive => donorCharacterId > 0 && !string.IsNullOrEmpty(donorAssetbundleName);

		[JsonIgnore]
		public bool HasDedicatedHead => donorHeadCostume3dId > 0 && !string.IsNullOrEmpty(donorHeadAssetbundleName);

		/// <summary>Chosen headgear is such a built-in ornament itself, so it stays.</summary>
		[JsonIgnore]
		public bool EffectiveStripBuiltInAccessory => stripBuiltInAccessory && !HasDedicatedHead;

		[JsonIgnore]
		public string EffectiveForeheadMode => foreheadMode == ForeheadClean || foreheadMode == ForeheadRaw ? foreheadMode : ForeheadRebake;

		[JsonIgnore]
		public bool HasManualGeometryTweaks => Mathf.Abs(fitBlend - 1f) > 0.005f || Mathf.Abs(extraWidthScale - 1f) > 0.005f
			|| Mathf.Abs(extraScaleY - 1f) > 0.005f || Mathf.Abs(extraScaleZ - 1f) > 0.005f || Mathf.Abs(extraOffsetY) > 0.0001f
			|| Mathf.Abs(extraOffsetZ) > 0.0001f || Mathf.Abs(bangOffsetY) > 0.0001f || Mathf.Abs(bangOffsetZ) > 0.0001f;

		[JsonIgnore]
		public UnitType DonorUnitType => string.IsNullOrEmpty(donorUnit) ? UnitType.none : CP.TextUtility.StringToEnum(donorUnit, UnitType.none);

		public MVHairSwapSpec Clone() => (MVHairSwapSpec)MemberwiseClone();

		/// <summary>The same hair and headgear, whatever the adjustments.</summary>
		public bool SameHair(MVHairSwapSpec other)
		{
			return other != null && donorCharacterId == other.donorCharacterId && donorHairCostume3dId == other.donorHairCostume3dId
				&& donorHeadCostume3dId == other.donorHeadCostume3dId && donorAssetbundleName == other.donorAssetbundleName;
		}

		/// <summary>Compare the effective fit and colour, not display names or the slot binding.</summary>
		public bool SameSettings(MVHairSwapSpec other)
		{
			bool Close(float a, float b) => Mathf.Abs(a - b) <= 1e-5f;
			return SameHair(other) && donorUnit == other.donorUnit && donorHeadAssetbundleName == other.donorHeadAssetbundleName
				&& matchTargetColor == other.matchTargetColor && EffectiveStripBuiltInAccessory == other.EffectiveStripBuiltInAccessory
				&& autoFitHead == other.autoFitHead && EffectiveForeheadMode == other.EffectiveForeheadMode
				&& Close(marginMm, other.marginMm) && Close(eyeAlignWeight, other.eyeAlignWeight) && Close(spatialWeight, other.spatialWeight)
				&& Close(colorBlend, other.colorBlend) && Close(hueShift, other.hueShift) && Close(satScale, other.satScale) && Close(valOffset, other.valOffset)
				&& Close(fitBlend, other.fitBlend) && Close(extraWidthScale, other.extraWidthScale)
				&& Close(extraScaleY, other.extraScaleY) && Close(extraScaleZ, other.extraScaleZ)
				&& Close(extraOffsetY, other.extraOffsetY) && Close(extraOffsetZ, other.extraOffsetZ)
				&& Close(tipProtect, other.tipProtect) && Close(bangOffsetY, other.bangOffsetY) && Close(bangOffsetZ, other.bangOffsetZ);
		}

		public void ClearDedicatedHead()
		{
			donorHeadCostume3dId = 0;
			donorHeadAssetbundleName = string.Empty;
			donorHeadDisplayName = string.Empty;
		}

		/// <summary>No hairstyle, but still the same donor and settings.</summary>
		public void ClearActiveHair()
		{
			donorHairCostume3dId = 0;
			donorAssetbundleName = string.Empty;
			donorDisplayName = string.Empty;
			donorUnit = string.Empty;
			ClearDedicatedHead();
		}

		public void ResetLiveTweaks()
		{
			fitBlend = 1f;
			extraWidthScale = 1f;
			extraScaleY = 1f;
			extraScaleZ = 1f;
			extraOffsetY = 0f;
			extraOffsetZ = 0f;
			tipProtect = 1f;
			bangOffsetY = 0f;
			bangOffsetZ = 0f;
		}

		/// <summary>Everything but which hair and headgear it is.</summary>
		public void ResetAll()
		{
			ResetLiveTweaks();
			matchTargetColor = true;
			stripBuiltInAccessory = true;
			autoFitHead = true;
			foreheadMode = ForeheadRebake;
			marginMm = 1.8f;
			eyeAlignWeight = 0.75f;
			spatialWeight = 1f;
			colorBlend = 1f;
			hueShift = 0f;
			satScale = 1f;
			valOffset = 0f;
		}

		/// <summary>The face bundle the hair is taken from: the headgear's, which has the hair in it, when there is one.</summary>
		public string ResolveDonorFaceBundleName()
		{
			if (!IsActive) return string.Empty;
			if (HasDedicatedHead)
			{
				string head = AssetBundleNames.GetLiveCharacterFaceModelName(donorHeadAssetbundleName, HeadCostume3dAssetbundleType.head_and_hair);
				if (CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(head)) return head;
			}
			return AssetBundleNames.GetLiveCharacterFaceModelName(donorAssetbundleName, HeadCostume3dAssetbundleType.none);
		}
	}
}
