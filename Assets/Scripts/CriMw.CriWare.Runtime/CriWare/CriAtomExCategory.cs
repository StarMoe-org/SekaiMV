#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExCategory
	{
		public enum ReactType
		{
			Ducker,
			AisacModulationTrigger
		}

		public enum ReactDuckerTargetType
		{
			Volume,
			AisacControlValue
		}

		[global::System.ObsoleteAttribute("Use CriWare.CriAtomEx.CurveType instead")]
		public enum ReactDuckerCurveType
		{
			Linear,
			Square,
			SquareReverse,
			SCurve,
			FlatAtHalf
		}

		public struct ReactFadeParameter
		{
			public CriAtomEx.CurveType curveType;

			public float curveStrength;

			public ushort fadeTimeMs;
		}

		public enum ReactHoldType
		{
			WhilePlaying,
			FixedTime
		}

		[StructLayout((LayoutKind)2)]
		public struct ReactDuckerParameter
		{
			public struct Volume
			{
				public float level;
			}

			public struct AisacControl
			{
				public uint id;

				public float value;
			}

			[StructLayout((LayoutKind)2)]
			public struct Target
			{
				[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
				public Volume volume;

				[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
				public AisacControl aisacControl;
			}

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
			public Target target;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(8)]
			public ReactDuckerTargetType targetType;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(12)]
			public ReactFadeParameter entry;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(24)]
			public ReactFadeParameter exit;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(36)]
			public ReactHoldType holdType;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(40)]
			public ushort holdTimeMs;
		}

		public struct ReactAisacModulationParameter
		{
			private int _enableDecrementAisacModulationKey;

			public uint decrementAisacModulationKey;

			private int _enableIncrementAisacModulationKey;

			public uint incrementAisacModulationKey;

			public bool enableDecrementAisacModulationKey => _enableDecrementAisacModulationKey != 0;

			public bool enableIncrementAisacModulationKey => _enableIncrementAisacModulationKey != 0;
		}

		[StructLayout((LayoutKind)2)]
		public struct ReactParameter
		{
			[StructLayout((LayoutKind)2)]
			public struct Parameter
			{
				[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
				public ReactDuckerParameter ducker;

				[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
				public ReactAisacModulationParameter aisacModulation;
			}

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
			public Parameter parameter;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(44)]
			public ReactType type;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(48)]
			public bool enablePausingCue;
		}

		public enum ReactStatus
		{
			Stop,
			FadeOut,
			Hold,
			FadeIn,
			Error
		}

		public static void SetVolume(string name, float volume)
		{
			criAtomExCategory_SetVolumeByName(name, volume);
		}

		public static void SetVolume(int id, float volume)
		{
			criAtomExCategory_SetVolumeById(id, volume);
		}

		public static float GetVolume(string name)
		{
			return criAtomExCategory_GetVolumeByName(name);
		}

		public static float GetVolume(int id)
		{
			return criAtomExCategory_GetVolumeById(id);
		}

		public static void Mute(string name, bool mute)
		{
			criAtomExCategory_MuteByName(name, mute);
		}

		public static void Mute(int id, bool mute)
		{
			criAtomExCategory_MuteById(id, mute);
		}

		public static bool IsMuted(string name)
		{
			return criAtomExCategory_IsMutedByName(name);
		}

		public static bool IsMuted(int id)
		{
			return criAtomExCategory_IsMutedById(id);
		}

		public static void Solo(string name, bool solo, float muteVolume)
		{
			criAtomExCategory_SoloByName(name, solo, muteVolume);
		}

		public static void Solo(int id, bool solo, float muteVolume)
		{
			criAtomExCategory_SoloById(id, solo, muteVolume);
		}

		public static bool IsSoloed(string name)
		{
			return criAtomExCategory_IsSoloedByName(name);
		}

		public static bool IsSoloed(int id)
		{
			return criAtomExCategory_IsSoloedById(id);
		}

		public static void Pause(string name, bool pause)
		{
			criAtomExCategory_PauseByName(name, pause);
		}

		public static void Pause(int id, bool pause)
		{
			criAtomExCategory_PauseById(id, pause);
		}

		public static bool IsPaused(string name)
		{
			return criAtomExCategory_IsPausedByName(name);
		}

		public static bool IsPaused(int id)
		{
			return criAtomExCategory_IsPausedById(id);
		}

		public static void SetAisacControl(string name, string controlName, float value)
		{
			criAtomExCategory_SetAisacControlByName(name, controlName, value);
		}

		[global::System.ObsoleteAttribute("Use CriAtomExCategory.SetAisacControl")]
		public static void SetAisac(string name, string controlName, float value)
		{
			criAtomExCategory_SetAisacControlByName(name, controlName, value);
		}

		public static void SetAisacControl(int id, int controlId, float value)
		{
			criAtomExCategory_SetAisacControlById(id, (ushort)(controlId & 0xFFFF), value);
		}

		[global::System.ObsoleteAttribute("Use CriAtomExCategory.SetAisacControl")]
		public static void SetAisac(int id, int controlId, float value)
		{
			criAtomExCategory_SetAisacControlById(id, (ushort)(controlId & 0xFFFF), value);
		}

		public static void SetReactParameter(string name, ReactParameter parameter)
		{
			ReactParameter parameter2 = parameter;
			criAtomExCategory_SetReactParameter(name, ref parameter2);
		}

		public static bool GetReactParameter(string name, out ReactParameter parameter)
		{
			return criAtomExCategory_GetReactParameter(name, out parameter);
		}

		public static bool GetAttachedAisacInfoById(uint id, int aisacAttachedIndex, out CriAtomEx.AisacInfo aisacInfo)
		{
			aisacInfo = default;
			CriStructMemory<CriAtomEx.AisacInfo> criStructMemory = new CriStructMemory<CriAtomEx.AisacInfo>();
			global::System.Exception ex2;
			bool result;
			try
			{
				if (criAtomExCategory_GetAttachedAisacInfoById(id, aisacAttachedIndex, criStructMemory.ptr))
				{
					byte[] bytes = criStructMemory.bytes;
					CriAtomEx.AisacInfo aisacInfo2 = default;
					aisacInfo = new CriAtomEx.AisacInfo(bytes, 0);
					ex2 = null;
					result = true;
					goto IL_00f6;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00f6;
				}
				result = false;
				goto IL_0105;
			}
			aisacInfo = default;
			ex2 = null;
			result = false;
			goto IL_00f6;
			IL_0105:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00f6:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_0105;
		}

		public static bool GetAttachedAisacInfoByName(string name, int aisacAttachedIndex, out CriAtomEx.AisacInfo aisacInfo)
		{
			aisacInfo = default;
			CriStructMemory<CriAtomEx.AisacInfo> criStructMemory = new CriStructMemory<CriAtomEx.AisacInfo>();
			global::System.Exception ex2;
			bool result;
			try
			{
				if (criAtomExCategory_GetAttachedAisacInfoByName(name, aisacAttachedIndex, criStructMemory.ptr))
				{
					byte[] bytes = criStructMemory.bytes;
					CriAtomEx.AisacInfo aisacInfo2 = default;
					aisacInfo = new CriAtomEx.AisacInfo(bytes, 0);
					ex2 = null;
					result = true;
					goto IL_00f6;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00f6;
				}
				result = false;
				goto IL_0105;
			}
			aisacInfo = default;
			ex2 = null;
			result = false;
			goto IL_00f6;
			IL_0105:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00f6:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_0105;
		}

		public static bool GetCurrentAisacControlValue(string categoryName, string aisacControlName, out float controlValue)
		{
			return criAtomExCategory_GetCurrentAisacControlValueByName(categoryName, aisacControlName, out controlValue);
		}

		public static ReactStatus GetReactStatus(string reactName)
		{
			return criAtomExCategory_GetReactStatus(reactName);
		}

		public static void Stop(int id)
		{
			criAtomExCategory_StopById(id);
		}

		public static void Stop(string name)
		{
			criAtomExCategory_StopByName(name);
		}

		public static void StopWithoutReleaseTime(int id)
		{
			criAtomExCategory_StopWithoutReleaseTimeById(id);
		}

		public static void StopWithoutReleaseTime(string name)
		{
			criAtomExCategory_StopWithoutReleaseTimeByName(name);
		}

		public static float GetTotalVolume(int id)
		{
			return criAtomExCategory_GetTotalVolumeById(id);
		}

		public static float GetTotalVolume(string name)
		{
			return criAtomExCategory_GetTotalVolumeByName(name);
		}

		public static void SetFadeInTime(int id, ushort ms)
		{
			criAtomExCategory_SetFadeInTimeById(id, ms);
		}

		public static void SetFadeInTime(string name, ushort ms)
		{
			criAtomExCategory_SetFadeInTimeByName(name, ms);
		}

		public static void SetFadeOutTime(int id, ushort ms)
		{
			criAtomExCategory_SetFadeOutTimeById(id, ms);
		}

		public static void SetFadeOutTime(string name, ushort ms)
		{
			criAtomExCategory_SetFadeOutTimeByName(name, ms);
		}

		public static bool ResetAllAisacControl(int id)
		{
			return criAtomExCategory_ResetAllAisacControlById(id);
		}

		public static bool ResetAllAisacControl(string name)
		{
			return criAtomExCategory_ResetAllAisacControlByName(name);
		}

		public static void AttachAisac(int id, string globalAisacName)
		{
			criAtomExCategory_AttachAisacById(id, globalAisacName);
		}

		public static void AttachAisac(string name, string globalAisacName)
		{
			criAtomExCategory_AttachAisacByName(name, globalAisacName);
		}

		public static void DetachAisac(int id, string globalAisacName)
		{
			criAtomExCategory_DetachAisacById(id, globalAisacName);
		}

		public static void DetachAisac(string name, string globalAisacName)
		{
			criAtomExCategory_DetachAisacByName(name, globalAisacName);
		}

		public static void DetachAisacAll(int id)
		{
			criAtomExCategory_DetachAisacAllById(id);
		}

		public static void DetachAisacAll(string name)
		{
			criAtomExCategory_DetachAisacAllByName(name);
		}

		public static int GetNumAttachedAisacs(int id)
		{
			return criAtomExCategory_GetNumAttachedAisacsById(id);
		}

		public static int GetNumAttachedAisacs(string name)
		{
			return criAtomExCategory_GetNumAttachedAisacsByName(name);
		}

		public static int GetNumCuePlayingCount(int id)
		{
			return criAtomExCategory_GetNumCuePlayingCountById(id);
		}

		public static int GetNumCuePlayingCount(string name)
		{
			return criAtomExCategory_GetNumCuePlayingCountByName(name);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern void criAtomExCategory_SetVolumeByName(string name, float volume);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern float criAtomExCategory_GetVolumeByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern void criAtomExCategory_SetVolumeById(int id, float volume);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern float criAtomExCategory_GetVolumeById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_MuteById(int id, bool mute);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_IsMutedById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_MuteByName(string name, bool mute);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_IsMutedByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SoloById(int id, bool solo, float volume);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_IsSoloedById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SoloByName(string name, bool solo, float volume);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_IsSoloedByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_PauseById(int id, bool pause);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_IsPausedById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_PauseByName(string name, bool pause);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_IsPausedByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SetAisacControlById(int id, ushort controlId, float value);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SetAisacControlByName(string name, string controlName, float value);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SetReactParameter(string react_name, ref ReactParameter parameter);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_GetReactParameter(string react_name, out ReactParameter parameter);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_GetAttachedAisacInfoById(uint id, int aisacAttachedIndex, global::System.IntPtr aisacInfo);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_GetAttachedAisacInfoByName(string name, int aisacAttachedIndex, global::System.IntPtr aisacInfo);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_GetCurrentAisacControlValueByName(string category_name, string aisac_control_name, out float control_value);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern ReactStatus criAtomExCategory_GetReactStatus(string react_name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern float criAtomExCategory_GetTotalVolumeById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern float criAtomExCategory_GetTotalVolumeByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SetFadeInTimeById(int id, ushort ms);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SetFadeInTimeByName(string name, ushort ms);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SetFadeOutTimeById(int id, ushort ms);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_SetFadeOutTimeByName(string name, ushort ms);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_ResetAllAisacControlById(int category_id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExCategory_ResetAllAisacControlByName(string category_name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_AttachAisacById(int id, string global_aisac_name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_AttachAisacByName(string name, string global_aisac_name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_DetachAisacById(int id, string global_aisac_name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_DetachAisacByName(string name, string global_aisac_name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_DetachAisacAllById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_DetachAisacAllByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExCategory_GetNumAttachedAisacsById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExCategory_GetNumAttachedAisacsByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExCategory_GetNumCuePlayingCountById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExCategory_GetNumCuePlayingCountByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_StopById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_StopByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_StopWithoutReleaseTimeById(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExCategory_StopWithoutReleaseTimeByName(string name);
	}
}

#endif
