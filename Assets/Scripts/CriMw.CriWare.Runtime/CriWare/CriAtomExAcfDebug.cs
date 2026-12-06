#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;
using CriWare.CriAtomDebugDetail;

namespace CriWare
{
	public static class CriAtomExAcfDebug
	{
		public struct CategoryInfo
		{
			public uint groupNo;

			public uint id;

			public string name;

			public uint numCueLimits;

			public float volume;
		}

		public struct DspBusInfo
		{
			public string name;

			public float volume;

			public float pan3dVolume;

			public float pan3dAngle;

			public float pan3dDistance;

			public float pan3dSpread;

			public float pan3dWideness;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 8)]
			public ushort[] fxIndexes;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 64)]
			public ushort[] busLinkIndexes;

			public ushort busNo;

			public byte numFxes;

			public byte numBusLinks;
		}

		public struct AisacControlInfo
		{
			public string name;

			public uint id;
		}

		public enum AisacType
		{
			Normal,
			AutoModulation
		}

		public struct GlobalAisacInfo
		{
			public string name;

			public ushort index;

			public ushort numGraphs;

			public AisacType type;

			public float randomRange;

			public ushort controlId;
		}

		public struct SelectorInfo
		{
			public string name;

			public ushort index;

			public ushort numLabels;

			public ushort globalLabelIndex;
		}

		public struct SelectorLabelInfo
		{
			public string selectorName;

			public string labelName;
		}

		private struct CategoryInfoForMarshaling
		{
			public uint groupNo;

			public uint id;

			public global::System.IntPtr namePtr;

			public uint numCueLimits;

			public float volume;

			public void Convert(out CategoryInfo x)
			{
				x = default;
				uint num = groupNo;
				uint num2 = id;
				x.groupNo = num;
				x.id = num2;
				x.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(namePtr);
				x.numCueLimits = numCueLimits;
				x.volume = volume;
			}
		}

		private struct DspBusInfoForMarshaling
		{
			public global::System.IntPtr namePtr;

			public float volume;

			public float pan3dVolume;

			public float pan3dAngle;

			public float pan3dDistance;

			public float pan3dSpread;

			public float pan3dWideness;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 8)]
			public ushort[] fxIndexes;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 64)]
			public ushort[] busLinkIndexes;

			public ushort busNo;

			public byte numFxes;

			public byte numBusLinks;

			public void Convert(out DspBusInfo x)
			{
				x = default;
				x.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(namePtr);
				float num = volume;
				float num2 = pan3dVolume;
				float num3 = pan3dAngle;
				float num4 = pan3dDistance;
				x.volume = num;
				x.pan3dVolume = num2;
				x.pan3dAngle = num3;
				x.pan3dDistance = num4;
				float num5 = pan3dSpread;
				float num6 = pan3dWideness;
				x.pan3dSpread = num5;
				x.pan3dWideness = num6;
				x.fxIndexes = fxIndexes;
				x.busLinkIndexes = busLinkIndexes;
				x.busNo = busNo;
				x.numFxes = numFxes;
				x.numBusLinks = numBusLinks;
			}
		}

		private struct AisacControlInfoForMarshaling
		{
			public global::System.IntPtr namePtr;

			public uint id;

			public void Convert(out AisacControlInfo x)
			{
				x = default;
				x.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(namePtr);
				x.id = id;
			}
		}

		private struct GlobalAisacInfoForMarshaling
		{
			public global::System.IntPtr namePtr;

			public ushort index;

			public ushort numGraphs;

			public uint type;

			public float randomRange;

			public ushort controlId;

			public ushort dummy;

			public void Convert(out GlobalAisacInfo x)
			{
				x = default;
				x.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(namePtr);
				x.index = index;
				x.numGraphs = numGraphs;
				x.type = (AisacType)type;
				x.randomRange = randomRange;
				x.controlId = controlId;
			}
		}

		private struct SelectorInfoForMarshaling
		{
			public global::System.IntPtr namePtr;

			public ushort index;

			public ushort numLabels;

			public ushort globalLabelIndex;

			public void Convert(out SelectorInfo x)
			{
				x = default;
				x.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(namePtr);
				x.index = index;
				x.numLabels = numLabels;
				x.globalLabelIndex = globalLabelIndex;
			}
		}

		private struct SelectorLabelInfoForMarshaling
		{
			public global::System.IntPtr selectorNamePtr;

			public global::System.IntPtr labelNamePtr;

			public void Convert(out SelectorLabelInfo x)
			{
				x = default;
				x.selectorName = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(selectorNamePtr);
				x.labelName = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(labelNamePtr);
			}
		}

		public static int GetNumCategories()
		{
			return criAtomExAcf_GetNumCategories();
		}

		public static bool GetCategoryInfoByIndex(ushort index, out CategoryInfo categoryInfo)
		{
			categoryInfo = default;
			int num = criAtomExAcf_GetCategoryInfo(index, out var categoryInfo2);
			categoryInfo.groupNo = categoryInfo2.groupNo;
			categoryInfo.id = categoryInfo2.id;
			categoryInfo.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(categoryInfo2.namePtr);
			categoryInfo.numCueLimits = categoryInfo2.numCueLimits;
			categoryInfo.volume = categoryInfo2.volume;
			return num != 0;
		}

		public static bool GetCategoryInfoByName(string name, out CategoryInfo categoryInfo)
		{
			categoryInfo = default;
			int num = criAtomExAcf_GetCategoryInfoByName(name, out var categoryInfo2);
			categoryInfo.groupNo = categoryInfo2.groupNo;
			categoryInfo.id = categoryInfo2.id;
			categoryInfo.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(categoryInfo2.namePtr);
			categoryInfo.numCueLimits = categoryInfo2.numCueLimits;
			categoryInfo.volume = categoryInfo2.volume;
			return num != 0;
		}

		public static bool GetCategoryInfoById(uint id, out CategoryInfo categoryInfo)
		{
			categoryInfo = default;
			int num = criAtomExAcf_GetCategoryInfoById(id, out var categoryInfo2);
			categoryInfo.groupNo = categoryInfo2.groupNo;
			categoryInfo.id = categoryInfo2.id;
			categoryInfo.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(categoryInfo2.namePtr);
			categoryInfo.numCueLimits = categoryInfo2.numCueLimits;
			categoryInfo.volume = categoryInfo2.volume;
			return num != 0;
		}

		public static int GetNumBuses()
		{
			return criAtomExAcf_GetNumBuses();
		}

		public static bool GetDspBusInformation(ushort index, out DspBusInfo dspBusInfo)
		{
			int num = criAtomExAcf_GetDspBusInformation(index, out var dspBusInfo2);
			((DspBusInfoForMarshaling)dspBusInfo2).Convert(out dspBusInfo);
			return num != 0;
		}

		public static int GetNumAisacControls()
		{
			return criAtomExAcf_GetNumAisacControls();
		}

		public static bool GetAisacControlInfo(ushort index, out AisacControlInfo info)
		{
			info = default;
			int num = criAtomExAcf_GetAisacControlInfo(index, out var info2);
			info.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(info2.namePtr);
			info.id = info2.id;
			return num != 0;
		}

		public static uint GetAisacControlIdByName(string name)
		{
			return criAtomExAcf_GetAisacControlIdByName(name);
		}

		public static string GetAisacControlNameById(uint id)
		{
			return global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(criAtomExAcf_GetAisacControlNameById(id));
		}

		public static int GetNumGlobalAisacs()
		{
			return criAtomExAcf_GetNumGlobalAisacs();
		}

		public static bool GetGlobalAisacInfo(ushort index, out GlobalAisacInfo info)
		{
			info = default;
			int num = criAtomExAcf_GetGlobalAisacInfo(index, out var info2);
			info.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(info2.namePtr);
			info.index = info2.index;
			info.numGraphs = info2.numGraphs;
			info.type = (AisacType)info2.type;
			info.randomRange = info2.randomRange;
			info.controlId = info2.controlId;
			return num != 0;
		}

		public static bool GetGlobalAisacInfoByName(string name, out GlobalAisacInfo info)
		{
			info = default;
			int num = criAtomExAcf_GetGlobalAisacInfoByName(name, out var info2);
			info.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(info2.namePtr);
			info.index = info2.index;
			info.numGraphs = info2.numGraphs;
			info.type = (AisacType)info2.type;
			info.randomRange = info2.randomRange;
			info.controlId = info2.controlId;
			return num != 0;
		}

		public static int GetNumSelectors()
		{
			return criAtomExAcf_GetNumSelectors();
		}

		public static bool GetSelectorInfoByIndex(ushort index, out SelectorInfo info)
		{
			info = default;
			int num = criAtomExAcf_GetSelectorInfoByIndex(index, out var info2);
			info.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(info2.namePtr);
			info.index = info2.index;
			info.numLabels = info2.numLabels;
			info.globalLabelIndex = info2.globalLabelIndex;
			return num != 0;
		}

		public static bool GetSelectorInfoByName(string name, out SelectorInfo info)
		{
			info = default;
			int num = criAtomExAcf_GetSelectorInfoByName(name, out var info2);
			info.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(info2.namePtr);
			info.index = info2.index;
			info.numLabels = info2.numLabels;
			info.globalLabelIndex = info2.globalLabelIndex;
			return num != 0;
		}

		public static bool GetSelectorLabelInfo(ref SelectorInfo selectorInfo, ushort index, out SelectorLabelInfo labelInfo)
		{
			ushort index2 = selectorInfo.index;
			ushort numLabels = selectorInfo.numLabels;
			SelectorInfoForMarshaling info = new SelectorInfoForMarshaling
			{
				index = index2,
				numLabels = numLabels
			};
			int num = criAtomExAcf_GetSelectorLabelInfo(ref info, index, out var label_info);
			((SelectorLabelInfoForMarshaling)label_info).Convert(out labelInfo);
			return num != 0;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumCategories();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetCategoryInfo(ushort index, out CategoryInfoForMarshaling categoryInfo);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetCategoryInfoByName(string name, out CategoryInfoForMarshaling categoryInfo);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetCategoryInfoById(uint id, out CategoryInfoForMarshaling categoryInfo);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumBuses();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetDspBusInformation(ushort index, out DspBusInfoForMarshaling dspBusInfo);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumAisacControls();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetAisacControlInfo(ushort index, out AisacControlInfoForMarshaling info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criAtomExAcf_GetAisacControlIdByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern global::System.IntPtr criAtomExAcf_GetAisacControlNameById(uint id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumGlobalAisacs();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetGlobalAisacInfo(ushort index, out GlobalAisacInfoForMarshaling info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetGlobalAisacInfoByName(string name, out GlobalAisacInfoForMarshaling info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumSelectors();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetSelectorInfoByIndex(ushort index, out SelectorInfoForMarshaling info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetSelectorInfoByName(string name, out SelectorInfoForMarshaling info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetSelectorLabelInfo(ref SelectorInfoForMarshaling info, ushort labelIndex, out SelectorLabelInfoForMarshaling label_info);
	}
}

#endif
