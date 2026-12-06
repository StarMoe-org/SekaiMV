#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

#if UNITY_EDITOR_WIN || UNITY_EDITOR_OSX || UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_IOS || UNITY_TVOS || UNITY_ANDROID || UNITY_PS4 || UNITY_PS5 || UNITY_GAMECORE_XBOXONE || UNITY_GAMECORE_SCARLETT || UNITY_SWITCH || UNITY_SWITCH2
    #define CRIWARE_SUPPORTS_CRIATOMEXMONITOR
#endif

using System;
using System.Runtime.InteropServices;
using UnityEngine;

/*==========================================================================
 *      CRI Atom Native Wrapper
 *=========================================================================*/
/**
 * \addtogroup CRIATOM_NATIVE_WRAPPER
 * @{
 */

namespace CriWare {

/**
 * <summary>ACF data</summary>
 * <remarks>
 * <para header='Description'>A class which manages the project settings set on CRI Atom Craft.<br/>
 * Acquires various information described in the ACF file.</para>
 * </remarks>
 */
public class CriAtomExAcf
{
    #region Native Struct Definition

    /**
     * <summary>A structure for getting the DSP bus setting information</summary>
     * <remarks>
     * <para header='Description'>A structure for getting the DSP bus setting information.<br/>
	 * Passed to the CriAtomExAcf::GetDSPSettingInformation function as an argument.<br/></para>
     * </remarks>
     * <seealso cref='CriAtomExAcf::GetDspSettingInformation'/>
     */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct AcfDspSettingInfo
    {
        [MarshalAs(UnmanagedType.LPStr)]
        public string name;                     /**< Setting name */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public ushort[] busIndexes;             /**< DSP bus index array */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public ushort[] extendBusIndexes;       /**< DSP extended bus index array */
        public ushort snapshotStartIndex;       /**< Snapshot start index */
        public byte numBuses;                   /**< The number of effective DSP buses */
        public byte numExtendBuses;             /**< The number of effective extended DSP buses */
        public ushort numSnapshots;             /**< The number of snapshots */
        public ushort snapshotWorkSize;         /**< Snapshot start index */
        public ushort numMixerAisacs;           /**< Number of mixer AISACs */
        public ushort mixerAisacStartIndex;     /**< Mixer AISAC start index */

        public AcfDspSettingInfo(byte[] data, int startIndex)
        {
            if (IntPtr.Size == 4)
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 0)));
                this.busIndexes = new ushort[64];
                for (int i = 0; i < 64; ++i)
                {
                    busIndexes[i] = BitConverter.ToUInt16(data, startIndex + 4 + (2 * i));
                }
                this.extendBusIndexes = new ushort[64];
                for (int i = 0; i < 64; ++i)
                {
                    extendBusIndexes[i] = BitConverter.ToUInt16(data, startIndex + 132 + (2 * i));
                }
                this.snapshotStartIndex = BitConverter.ToUInt16(data, startIndex + 260);
                this.numBuses = data[startIndex + 262];
                this.numExtendBuses = data[startIndex + 263];
                this.numSnapshots = BitConverter.ToUInt16(data, startIndex + 264);
                this.snapshotWorkSize = BitConverter.ToUInt16(data, startIndex + 266);
                this.numMixerAisacs = BitConverter.ToUInt16(data, startIndex + 268);
                this.mixerAisacStartIndex = BitConverter.ToUInt16(data, startIndex + 270);
            }
            else
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 0)));
                this.busIndexes = new ushort[64];
                for (int i = 0; i < 64; ++i)
                {
                    busIndexes[i] = BitConverter.ToUInt16(data, startIndex + 8 + (2 * i));
                }
                this.extendBusIndexes = new ushort[64];
                for (int i = 0; i < 64; ++i)
                {
                    extendBusIndexes[i] = BitConverter.ToUInt16(data, startIndex + 136 + (2 * i));
                }
                this.snapshotStartIndex = BitConverter.ToUInt16(data, startIndex + 264);
                this.numBuses = data[startIndex + 265];
                this.numExtendBuses = data[startIndex + 266];
                this.numSnapshots = BitConverter.ToUInt16(data, startIndex + 268);
                this.snapshotWorkSize = BitConverter.ToUInt16(data, startIndex + 270);
                this.numMixerAisacs = BitConverter.ToUInt16(data, startIndex + 272);
                this.mixerAisacStartIndex = BitConverter.ToUInt16(data, startIndex + 274);
            }
        }
    }

    /**
	 * <summary>A structure for getting the DSP bus setting snapshot information</summary>
	 * <remarks>
	 * <para header='Description'>A structure for getting the snapshot information of the DSP bus settings.<br/>
	 * Passed to the CriAtomExAcf::GetDSPSettingSnapshotInformation function as an argument.<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtomExAcf::GetDspSettingSnapshotInformation'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct AcfDspSettingSnapshotInfo
    {
        [MarshalAs(UnmanagedType.LPStr)]
        public string name;                         /**< Snapshot name */
        public byte numBuses;                       /**< The number of effective DSP buses */
        public byte numExtendBuses;                 /**< The number of effective extended DSP buses */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] reserved;                     /**< Reserved area */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public ushort[] busIndexes;                 /**< DSP bus index array */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public ushort[] extendBusIndexes;           /**< DSP extended bus index array */

        public AcfDspSettingSnapshotInfo(byte[] data, int startIndex)
        {
            if (IntPtr.Size == 4)
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 0)));
                this.numBuses = data[startIndex + 4];
                this.numExtendBuses = data[startIndex + 5];
                this.reserved = new byte[2];
                for (int i = 0; i < 2; ++i)
                {
                    reserved[i] = data[startIndex + 6 + i];
                }
                this.busIndexes = new ushort[64];
                for (int i = 0; i < 64; ++i)
                {
                    busIndexes[i] = BitConverter.ToUInt16(data, startIndex + 8 + (2 * i));
                }
                this.extendBusIndexes = new ushort[64];
                for (int i = 0; i < 64; ++i)
                {
                    extendBusIndexes[i] = BitConverter.ToUInt16(data, startIndex + 136 + (2 * i));
                }
            }
            else
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 0)));
                this.numBuses = data[startIndex + 8];
                this.numExtendBuses = data[startIndex + 9];
                this.reserved = new byte[2];
                for (int i = 0; i < 2; ++i)
                {
                    reserved[i] = data[startIndex + 10 + i];
                }
                this.busIndexes = new ushort[64];
                for (int i = 0; i < 64; ++i)
                {
                    busIndexes[i] = BitConverter.ToUInt16(data, startIndex + 12 + (2 * i));
                }
                this.extendBusIndexes = new ushort[64];
                for (int i = 0; i < 64; ++i)
                {
                    extendBusIndexes[i] = BitConverter.ToUInt16(data, startIndex + 140 + (2 * i));
                }
            }
        }
    }

    /**
	 * <summary>A structure for getting the DSP bus setting information</summary>
	 * <remarks>
	 * <para header='Description'>A structure for getting the DSP bus setting information.<br/>
	 * Passed to the CriAtomExAcf::GetDSPBusInformation function as an argument.<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtomExAcf::GetDspBusInformation'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct AcfDspBusInfo
    {
		public IntPtr namePointer;				/**< String pointer to name */
        public float volume;                    /**< Volume */
        public float pan3dVolume;               /**< Pan3D volume */
        public float pan3dAngle;                /**< Pan3D Angle */
        public float pan3dDistance;             /**< Pan3D interior distance */
        public float pan3dSpread;               /**< Pan3D spread */
        public float pan3dWideness;             /**< Pan3D spread (old) */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public ushort[] fxIndexes;              /**< DSP FX index array */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public ushort[] busLinkIndexes;         /**< DSP bus link index array */
        public ushort busNo;                    /**< DSP bus number in setting */
        public byte numFxes;                    /**< The number of DSP FXs */
        public byte numBusLinks;                /**< Number of DSP bus links */
        /// <summaryスピーカーマッピング></summary>
        public CriAtom.SpeakerMapping speakerMapping;
        /// <summary>出力タイプ</summary>
        public CriAtomExAcf.DspBusOutputType outputType;
        /// <summary>出力オプション</summary>
        public Byte outputOptions;

		/**
		 * <summary>Name</summary>
		 */
		public string name { get {
			return Marshal.PtrToStringAnsi(namePointer);
		} }
    }

    /// <summary>バス出力タイプ </summary>
    /// <remarks>
    /// <para header='説明'>
    /// ツールで設定したバスの出力タイプです。
    ///  パッド出力や個人出力は、プラットフォーム機能に依存します。
    ///  対応状況については、各種プラットフォーム向けのマニュアルを参照してください。
    /// </para>
    /// </remarks>
    /// <seealso cref="CriAtomExAcf.DspBusInfo"/>
    public enum DspBusOutputType
    {
        /// <summary>ルーティングバス</summary>
        None = 0,
        /// <summary>メインスピーカー出力</summary>
        Main = 1,
        /// <summary>メインパススルー出力</summary>
        MainPassthrough = 2,
        /// <summary>パッド音声振動出力</summary>
        PadHaptic = 3,
        /// <summary>パッドスピーカー出力</summary>
        PadSpeaker = 4,
        /// <summary>個人出力</summary>
        Personal = 5,
        /// <summary>個人出力パススルー</summary>
        PersonalPassthrough = 6,
    }


    /**
	 * <summary>DSP bus link type</summary>
	 * <seealso cref='CriAtomExAcf::AcfDspBusLinkInfo'/>
	 */
    public enum AcfDspBusLinkType : uint
    {
        preVolume = 0,      /**< Pre-volume type */
        postVolume,         /**< Post volume type */
        postPan,            /**< Post Panning type */
    }

    /**
	 * <summary>A structure for getting the DSP bus link information</summary>
	 * <remarks>
	 * <para header='Description'>A structure for getting the DSP bus link information.<br/>
	 * Passed to the CriAtomExAcf::GetDSPBusLinkInformation function as an argument.<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtomExAcf::GetDspBusLinkInformation'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct AcfDspBusLinkInfo
    {
        public AcfDspBusLinkType type;          /**< Type */
        public float sendLevel;                 /**< Send level */
        public ushort busNo;                    /**< DSP bus number in the destination setting */
        public ushort busId;                    /**< DSP bus ID in the destination setting */

        public AcfDspBusLinkInfo(byte[] data, int startIndex)
        {
            {
                this.type = (AcfDspBusLinkType)Enum.ToObject(typeof(AcfDspBusLinkType), BitConverter.ToUInt32(data, startIndex + 0));
                this.sendLevel = BitConverter.ToSingle(data, startIndex + 4);
                this.busNo = BitConverter.ToUInt16(data, startIndex + 8);
                this.busId = BitConverter.ToUInt16(data, startIndex + 10);
            }
        }
    }

    /**
	 * <summary>A structure for getting the Category information</summary>
	 * <remarks>
	 * <para header='Description'>A structure for getting the Category information.<br/>
	 * Passed to the CriAtomExAcf::GetCategoryInfo function as an argument.<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtomExAcf::GetCategoryInfo'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct CategoryInfo
    {
        public uint groupNo;                /**< Group number */
        public uint id;                     /**< Category ID */
        [MarshalAs(UnmanagedType.LPStr)]
        public string name;                 /**< Category name */
        public uint numCueLimits;           /**< Cue limit count */
        public float volume;                /**< Volume */

        public CategoryInfo(byte[] data, int startIndex)
        {
            if (IntPtr.Size == 4)
            {
                this.groupNo = BitConverter.ToUInt16(data, startIndex + 0);
                this.id = BitConverter.ToUInt16(data, startIndex + 4);
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 8)));
                this.numCueLimits = BitConverter.ToUInt16(data, startIndex + 12);
                this.volume = BitConverter.ToSingle(data, startIndex + 16);
            }
            else
            {
                this.groupNo = BitConverter.ToUInt16(data, startIndex + 0);
                this.id = BitConverter.ToUInt16(data, startIndex + 4);
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 8)));
                this.numCueLimits = BitConverter.ToUInt16(data, startIndex + 16);
                this.volume = BitConverter.ToSingle(data, startIndex + 20);
            }
        }
    }

    /**
	 * <summary>AISAC type</summary>
	 * <seealso cref='CriAtomExAcf::GlobalAisacInfo'/>
	 */
    public enum AcfAisacType : uint
    {
        normal = 0,             /**< Normal type */
        autoModulation,         /**< Auto modulation type */
    }

    /**
	 * <summary>A structure for getting the AISAC information</summary>
	 * <remarks>
	 * <para header='Description'>A structure for acquiring Global AISAC information. <br/>
	 * Can be used as an argument of the CriAtomExAcf::GetGlobalAisacInfo function. <br/></para>
	 * </remarks>
	 * <seealso cref='CriAtomExAcf::GetGlobalAisacInfo'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct GlobalAisacInfo
    {
        [MarshalAs(UnmanagedType.LPStr)]
        public string name;             /**< Global AISAC name */
        public ushort index;            /**< Data index */
        public ushort numGraphs;        /**< Number of graphs */
        public AcfAisacType type;       /**< AISAC type */
        public float randomRange;       /**< Random range */
        public ushort controlId;        /**< Control Id */
        public ushort dummy;            /**< Unused */

        public GlobalAisacInfo(byte[] data, int startIndex)
        {
            if (IntPtr.Size == 4)
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 0)));
                this.index = BitConverter.ToUInt16(data, startIndex + 4);
                this.numGraphs = BitConverter.ToUInt16(data, startIndex + 6);
                this.type = (AcfAisacType)Enum.ToObject(typeof(AcfAisacType), BitConverter.ToUInt32(data, startIndex + 8));
                this.randomRange = BitConverter.ToSingle(data, startIndex + 12);
                this.controlId = BitConverter.ToUInt16(data, startIndex + 16);
                this.dummy = BitConverter.ToUInt16(data, startIndex + 18);
            }
            else
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 0)));
                this.index = BitConverter.ToUInt16(data, startIndex + 8);
                this.numGraphs = BitConverter.ToUInt16(data, startIndex + 10);
                this.type = (AcfAisacType)Enum.ToObject(typeof(AcfAisacType), BitConverter.ToUInt32(data, startIndex + 12));
                this.randomRange = BitConverter.ToSingle(data, startIndex + 16);
                this.controlId = BitConverter.ToUInt16(data, startIndex + 20);
                this.dummy = BitConverter.ToUInt16(data, startIndex + 22);
            }
        }
    }

    /**
	 * <summary>AISAC graph type</summary>
	 * <seealso cref='CriAtomExAcf::AisacGraphInfo'/>
	 */
    public enum AisacGraphType : int
    {
        none = 0,               /**< Unused */
        volume,                 /**< Volume */
        pitch,                  /**< Pitch */
        bandpassHigh,           /**< High cutoff frequency of the BandPass Filter */
        bandpassLow,            /**< Low cutoff frequency of the BandPass Filter */
        biquadFreq,             /**< Biquad Filter frequency */
        biquadQ,                /**< Q value of the Biquad Filter */
        busSend0,               /**< Bus Send Level 0 */
        busSend1,               /**< Bus Send Level 1 */
        busSend2,               /**< Bus Send Level 2 */
        busSend3,               /**< Bus Send Level 3 */
        busSend4,               /**< Bus Send Level 4 */
        busSend5,               /**< Bus Send Level 5 */
        busSend6,               /**< Bus Send Level 6 */
        busSend7,               /**< Bus Send Level 7 */
        pan3dAngel,             /**< Panning 3D angle */
        pan3dVolume,            /**< Panning 3D volume */
        pan3dInteriorDistance,  /**< Panning 3D distance */
        pan3dCenter,            /**< Not used in ACB Ver.0.11.00 and later. */
        pan3dLfe,               /**< Not used in ACB Ver.0.11.00 and later. */
        aisac0,                 /**< AISAC control ID 0 */
        aisac1,                 /**< AISAC control ID 1 */
        aisac2,                 /**< AISAC control ID 2 */
        aisac3,                 /**< AISAC control ID 3 */
        aisac4,                 /**< AISAC control ID 4 */
        aisac5,                 /**< AISAC control ID 5 */
        aisac6,                 /**< AISAC control ID 6 */
        aisac7,                 /**< AISAC control ID 7 */
        aisac8,                 /**< AISAC control ID 8 */
        aisac9,                 /**< AISAC control ID 9 */
        aisac10,                /**< AISAC control ID 10 */
        aisac11,                /**< AISAC control ID 11 */
        aisac12,                /**< AISAC control ID 12 */
        aisac13,                /**< AISAC control ID 13 */
        aisac14,                /**< AISAC control ID 14 */
        aisac15,                /**< AISAC control ID 15 */
        priority,               /**< Voice Priority */
        preDelayTime,           /**< Pre-delay */
        biquadGain,             /**< Biquad Filter gain */
        pan3dMixdownCenter,     /**< Panning 3D center level */
        pan3dMixdownLfe,        /**< Panning 3D LFE level */
        egAttack,               /**< Envelope Attack */
        egRelease,              /**< Envelope Release */
        playbackRatio,          /**< Sequence playback ratio */
        drySendL,               /**< L ch dry send */
        drySendR,               /**< R ch dry send */
        drySendCenter,          /**< Center ch dry send */
        drySendLfe,             /**< LFE ch dry send */
        drySendSl,              /**< Surround L ch dry send */
        drySendSr,              /**< Surround R ch dry send */
        drySendEx1,             /**< Ex1 ch dry send */
        drySendEx2,             /**< Ex2 ch dry send */
        panSpread,              /**< Panning spread */
    }

    /**
	 * <summary>A structure for getting the AISAC Graph information</summary>
	 * <remarks>
	 * <para header='Description'>A structure for getting the Global AISAC Graph information.<br/>
	 * Passed to the CriWare.CriAtomExAcf::GetGlobalAisacGraphInfo function as an argument.<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtomExAcf::GetGlobalAisacGraphInfo'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct AisacGraphInfo
    {
        public AisacGraphType type;     /**< Graph type */

        public AisacGraphInfo(byte[] data, int startIndex)
        {
            this.type = (AisacGraphType)Enum.ToObject(typeof(AisacGraphType), BitConverter.ToInt32(data, startIndex + 0));
        }
    }

    /**
	 * <summary>Character code</summary>
	 * <remarks>
	 * <para header='Description'>Indicates the character code (character encoding method).<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtomExAcf::AcfInfo'/>
	 */
    public enum CharacterEncoding : uint
    {
        utf8 = 0,  /**< UTF-8 */
        sjis = 1,  /**< Shift_JIS */
    }

    /**
	 * <summary>ACF information</summary>
	 * <remarks>
	 * <para header='Description'>Detailed information of the ACF data.<br/>
	 * Passed to the CriWare.CriAtomExAcf::GetAcfInfo function as an argument.<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtomExAcf::GetAcfInfo'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct AcfInfo
    {
        [MarshalAs(UnmanagedType.LPStr)]
        public string name;                             /**< Name */
        public uint size;                               /**< Size */
        public uint version;                            /**< ACB version */
        [MarshalAs(UnmanagedType.LPStr)]
        public string userData;                         /**< User data */
        public CharacterEncoding characterEncoding;     /**< Character code */
        public int numDspSettings;                      /**< The number of DSP settings */
        public int numCategories;                       /**< The number of Categories */
        public int numCategoriesPerPlayback;            /**< The number of Category references per playback */
        public int numReacts;                           /**< The number of  REACTs */
        public int numAisacControls;                    /**< The number of AISAC controls */
        public int numGlobalAisacs;                     /**< The number of global AISACs */
        public int numGameVariables;                    /**< The number of game variables */
        public int maxBusesOfDspBusSettings;            /**< Maximum number of buses in the DSP setting */
        public int numBuses;                            /**< The number of buses */
        public int numVoiceLimitGroups;                 /**< The number of Voice limit groups */
        public int numOutputPorts;                      /**< Number of output ports */

        public AcfInfo(byte[] data, int startIndex)
        {
            if (IntPtr.Size == 4)
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 0)));
                this.size = BitConverter.ToUInt32(data, startIndex + 4);
                this.version = BitConverter.ToUInt32(data, startIndex + 8);
                this.userData = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 12)));
                this.characterEncoding = (CharacterEncoding)Enum.ToObject(typeof(CharacterEncoding), BitConverter.ToUInt32(data, startIndex + 16));
                this.numDspSettings = BitConverter.ToInt32(data, startIndex + 20);
                this.numCategories = BitConverter.ToInt32(data, startIndex + 24);
                this.numCategoriesPerPlayback = BitConverter.ToInt32(data, startIndex + 28);
                this.numReacts = BitConverter.ToInt32(data, startIndex + 32);
                this.numAisacControls = BitConverter.ToInt32(data, startIndex + 36);
                this.numGlobalAisacs = BitConverter.ToInt32(data, startIndex + 40);
                this.numGameVariables = BitConverter.ToInt32(data, startIndex + 44);
                this.maxBusesOfDspBusSettings = BitConverter.ToInt32(data, startIndex + 48);
                this.numBuses = BitConverter.ToInt32(data, startIndex + 52);
                this.numVoiceLimitGroups = BitConverter.ToInt32(data, startIndex + 56);
                this.numOutputPorts = BitConverter.ToInt32(data, startIndex + 60);
            }
            else
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 0)));
                this.size = BitConverter.ToUInt32(data, startIndex + 8);
                this.version = BitConverter.ToUInt32(data, startIndex + 12);
                this.userData = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 16)));
                this.characterEncoding = (CharacterEncoding)Enum.ToObject(typeof(CharacterEncoding), BitConverter.ToUInt32(data, startIndex + 24));
                this.numDspSettings = BitConverter.ToInt32(data, startIndex + 28);
                this.numCategories = BitConverter.ToInt32(data, startIndex + 32);
                this.numCategoriesPerPlayback = BitConverter.ToInt32(data, startIndex + 36);
                this.numReacts = BitConverter.ToInt32(data, startIndex + 40);
                this.numAisacControls = BitConverter.ToInt32(data, startIndex + 44);
                this.numGlobalAisacs = BitConverter.ToInt32(data, startIndex + 48);
                this.numGameVariables = BitConverter.ToInt32(data, startIndex + 52);
                this.maxBusesOfDspBusSettings = BitConverter.ToInt32(data, startIndex + 56);
                this.numBuses = BitConverter.ToInt32(data, startIndex + 60);
                this.numVoiceLimitGroups = BitConverter.ToInt32(data, startIndex + 64);
                this.numOutputPorts = BitConverter.ToInt32(data, startIndex + 68);
            }
        }
    }

    /**
	 * <summary>A structure for getting the selector information</summary>
	 * <remarks>
	 * <para header='Description'>Structure to retrieve the Selector information.<br/>
	 * To be passed as an argument to the functions below: <br/>
	 * - <see cref='GetSelectorInfoByIndex'/><br/>
	 * - <see cref='GetSelectorInfoByName'/><br/></para>
	 * </remarks>
	 * <seealso cref='CriWare.CriAtomExAcf.GetSelectorInfoByIndex'/>
	 * <seealso cref='CriWare.CriAtomExAcf.GetSelectorInfoByName'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct SelectorInfo
    {
        [MarshalAs(UnmanagedType.LPStr)]
        public string name;                     /**< Selector name */
        public ushort index;                    /**< Data index */
        public ushort numLabels;                /**< The number of labels */
        public ushort globalLabelIndex;         /**< Global reference label index */

        public SelectorInfo(byte[] data, int startIndex)
        {
            if (IntPtr.Size == 4)
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 0)));
                this.index = BitConverter.ToUInt16(data, startIndex + 4);
                this.numLabels = BitConverter.ToUInt16(data, startIndex + 6);
                this.globalLabelIndex = BitConverter.ToUInt16(data, startIndex + 8);
            }
            else
            {
                this.name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 0)));
                this.index = BitConverter.ToUInt16(data, startIndex + 8);
                this.numLabels = BitConverter.ToUInt16(data, startIndex + 10);
                this.globalLabelIndex = BitConverter.ToUInt16(data, startIndex + 12);
            }
        }
    }

    /**
	 * <summary>A structure for getting the Selector Label information</summary>
	 * <remarks>
	 * <para header='Description'>Structure to retrieve the Selector Label information.<br/>
	 * Passed to the CriWare.CriAtomExAcf::GetSelectorLabelInfo function as an argument.<br/></para>
	 * </remarks>
	 * <seealso cref='CriWare.CriAtomExAcf.GetSelectorLabelInfo'/>
	 */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct SelectorLabelInfo
    {
        [MarshalAs(UnmanagedType.LPStr)]
        public string selectorName;         /**< Selector name */
        [MarshalAs(UnmanagedType.LPStr)]
        public string labelName;            /**< Selector Label name */

        public SelectorLabelInfo(byte[] data, int startIndex)
        {
            if (IntPtr.Size == 4)
            {
                this.selectorName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 0)));
                this.labelName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 4)));
            }
            else
            {
                this.selectorName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 0)));
                this.labelName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 8)));
            }
        }
    }
    #endregion

    #region Exported API
    /**
     * <summary>Gets the number of AISAC controls</summary>
     * <returns>The number of AISAC controls</returns>
     * <remarks>
     * <para header='Description'>Gets the number of AISAC controls contained in the registered ACF.<br/>
	 * Returns -1 if no ACF file is registered.</para>
     * </remarks>
     */
    public static int GetNumAisacControls()
    {
        return criAtomExAcf_GetNumAisacControls();
    }

    /**
     * <summary>Gets the AISAC control information</summary>
     * <param name='index'>AISAC control index</param>
     * <param name='info'>AISAC control information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the AISAC control information from the AISAC control index.<br/>
	 * Returns False if there is no AISAC control with the specified index.</para>
     * </remarks>
     */
    public static bool GetAisacControlInfo(ushort index, out CriAtomEx.AisacControlInfo info)
    {
        using (var mem = new CriStructMemory<CriAtomEx.AisacControlInfo>())
        {
            bool result = criAtomExAcf_GetAisacControlInfo(index, mem.ptr);
            info = new CriAtomEx.AisacControlInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the number of DSP bus settings</summary>
     * <returns>The number of DSP bus settings</returns>
     * <remarks>
     * <para header='Description'>Gets the number of DSP bus settings included in the ACF data registered with the library.<br/>
	 * This function returns -1 when ACF data is not registered.<br/></para>
     * </remarks>
     */
    public static int GetNumDspSettings()
    {
        return criAtomExAcf_GetNumDspSettings();
    }
	
	/**
     * <summary>Acquiring the DSP bus setting (from the specified ACF data)</summary>
	 * <param name='acfData'>ACF data pointer</param>
     * <param name='size'>ACF data size</param>
     * <returns>The number of DSP bus settings</returns>
     * <remarks>
     * <para header='Description'>Gets the number of DSP bus settings contained in the specified ACF data.<br/>
	 * This function can be called before the ACF data is registered.<br/></para>
     * </remarks>
     */
	public static int GetNumDspSettings(IntPtr acfData, int size)
    {
        return criAtomExAcf_GetNumDspSettingsFromAcfData(acfData, size);
    }
	
	/**
     * <summary>Acquiring the DSP bus setting's name</summary>
	 * <param name='index'>DSP bus setting index</param>
     * <returns>DSP bus setting name</returns>
     * <remarks>
     * <para header='Description'>Obtains the DSP bus setting name from the ACF data registered with the library.<br/>
	 * Returns null if no ACF data is registered or the DSP bus setting with the specified index does not exist.<br/></para>
     * </remarks>
     */
	public static string GetDspSettingNameByIndex(ushort index)
	{
		var ptr = criAtomExAcf_GetDspSettingNameByIndex(index);
		if (ptr == IntPtr.Zero) return null;
		return Marshal.PtrToStringAnsi(ptr);
	}
	
	/**
     * <summary>Acquiring the DSP bus setting's name (from the specified ACF data)</summary>
	 * <param name='acfData'>ACF data pointer</param>
     * <param name='size'>ACF data size</param>
	 * <param name='index'>DSP bus setting index</param>
     * <returns>DSP bus setting name</returns>
     * <remarks>
     * <para header='Description'>Obtains the DSP bus setting name from the ACF data registered with the library.<br/>
	 * This function can be called before the ACF data is registered.<br/></para>
     * </remarks>
     */
	public static string GetDspSettingNameByIndex(IntPtr acfData, int size, ushort index)
	{
		var ptr = criAtomExAcf_GetDspSettingNameByIndexFromAcfData(acfData, size, index);
		if (ptr == IntPtr.Zero) return null;
		return Marshal.PtrToStringAnsi(ptr);
	}

    /**
     * <summary>Gets the DSP bus setting information</summary>
     * <param name='name'>Setting name</param>
     * <param name='info'>Setting information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the setting information by specifying the setting name.<br/>
	 * Returns false if there is no DSP setting with the specified setting name.<br/></para>
     * </remarks>
     */
    public static bool GetDspSettingInformation(string name, out AcfDspSettingInfo info)
    {
        using (var mem = new CriStructMemory<AcfDspSettingInfo>())
        {
            bool result = criAtomExAcf_GetDspSettingInformation(name, mem.ptr);
            info = new AcfDspSettingInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the DSP bus setting snapshot information</summary>
     * <param name='index'>Snapshot index</param>
     * <param name='info'>Snapshot information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the snapshot information by specifying the snapshot index.<br/>
	 * Returns FALSE if there is no snapshot with the specified setting name.<br/>
	 * For the snapshot index, calculate an appropriate value based on the snapshotStartIndex and numSnapshots members
	 * in the CriAtomExAcf::AcfDspSettingInfo structure of the parent DSP bus setting information.</para>
     * </remarks>
     */
    public static bool GetDspSettingSnapshotInformation(ushort index, out AcfDspSettingSnapshotInfo info)
    {
        using (var mem = new CriStructMemory<AcfDspSettingSnapshotInfo>())
        {
            bool result = criAtomExAcf_GetDspSettingSnapshotInformation(index, mem.ptr);
            info = new AcfDspSettingSnapshotInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the DSP bus</summary>
     * <param name='index'>Bus index</param>
     * <param name='info'>Bus information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the DSP bus information by specifying the index.<br/>
	 * Returns False if there is no DSP bus with the specified index name.<br/></para>
     * </remarks>
     */
    public static bool GetDspBusInformation(ushort index, out AcfDspBusInfo info)
    {
        return criAtomExAcf_GetDspBusInformation(index, out info);
    }

    /**
     * <summary>Gets the DSP bus link</summary>
     * <param name='index'>DSP bus link index</param>
     * <param name='info'>DSP bus link information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the bus link information by specifying the index.<br/>
	 * Returns False if there is no DSP bus link with the specified index name.<br/></para>
     * </remarks>
     */
    public static bool GetDspBusLinkInformation(ushort index, out AcfDspBusLinkInfo info)
    {
        using (var mem = new CriStructMemory<AcfDspBusLinkInfo>())
        {
            bool result = criAtomExAcf_GetDspBusLinkInformation(index, mem.ptr);
            info = new AcfDspBusLinkInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the number of Categories</summary>
     * <returns>The number of Categories</returns>
     * <remarks>
     * <para header='Description'>Gets the number of Categories contained in the registered ACF.</para>
     * </remarks>
     */
    public static int GetNumCategories()
    {
        return criAtomExAcf_GetNumCategories();
    }

    /**
     * <summary>Gets the number of Category references per playback</summary>
     * <returns>The number of Category references per playback</returns>
     * <remarks>
     * <para header='Description'>Gets the number of Category references by playback contained in the registered ACF.</para>
     * </remarks>
     */
    public static int GetNumCategoriesPerPlayback()
    {
        return criAtomExAcf_GetNumCategoriesPerPlayback();
    }

    /**
     * <summary>Gets the Category information (index specified)</summary>
     * <param name='index'>Category index</param>
     * <param name='info'>Category information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the Category information from the Category index.<br/>
	 * Returns False if there is no Category with the specified index.</para>
     * </remarks>
     */
    public static bool GetCategoryInfoByIndex(ushort index, out CategoryInfo info)
    {
        using (var mem = new CriStructMemory<CategoryInfo>())
        {
            bool result = criAtomExAcf_GetCategoryInfo(index, mem.ptr);
            info = new CategoryInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the Category information (Category name specified)</summary>
     * <param name='name'>Specify Category name</param>
     * <param name='info'>Category information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets Category information from the Category name.<br/>
	 * Returns False if there is no Category with the specified Category name.</para>
     * </remarks>
     */
    public static bool GetCategoryInfoByName(string name, out CategoryInfo info)
    {
        using (var mem = new CriStructMemory<CategoryInfo>())
        {
            bool result = criAtomExAcf_GetCategoryInfoByName(name, mem.ptr);
            info = new CategoryInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the Category information (Category ID specified)</summary>
     * <param name='id'>Category ID</param>
     * <param name='info'>Category information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the Category information from the Category ID.<br/>
	 * Returns False if there is no category with the specified category ID.</para>
     * </remarks>
     */
    public static bool GetCategoryInfoById(uint id, out CategoryInfo info)
    {
        using (var mem = new CriStructMemory<CategoryInfo>())
        {
            bool result = criAtomExAcf_GetCategoryInfoById(id, mem.ptr);
            info = new CategoryInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the number of Global AISACs</summary>
     * <returns>The number of Global AISACs</returns>
     * <remarks>
     * <para header='Description'>Gets the number of Global AISAC contained in the registered ACF.</para>
     * </remarks>
     */
    public static int GetNumGlobalAisacs()
    {
        return criAtomExAcf_GetNumGlobalAisacs();
    }

    /**
     * <summary>Gets the Global AISAC information (index specified)</summary>
     * <param name='index'>Global AISAC index</param>
     * <param name='info'>Global AISAC information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets AISAC information from the Global AISAC index.<br/>
	 * Returns False if there is no Global AISAC with the specified index.</para>
     * </remarks>
     */
    public static bool GetGlobalAisacInfoByIndex(ushort index, out GlobalAisacInfo info)
    {
        using (var mem = new CriStructMemory<GlobalAisacInfo>())
        {
            bool result = criAtomExAcf_GetGlobalAisacInfo(index, mem.ptr);
            info = new GlobalAisacInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the Global AISAC information (name specified)</summary>
     * <param name='name'>Global AISAC name</param>
     * <param name='info'>Global AISAC information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the AISAC information from the Global AISAC name<br/>
	 * Returns False if there is no Global AISAC with the specified name.</para>
     * </remarks>
     */
    public static bool GetGlobalAisacInfoByName(string name, out GlobalAisacInfo info)
    {
        using (var mem = new CriStructMemory<GlobalAisacInfo>())
        {
            bool result = criAtomExAcf_GetGlobalAisacInfoByName(name, mem.ptr);
            info = new GlobalAisacInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the Global AISAC Graph information</summary>
     * <param name='aisacInfo'>Global AISAC information</param>
     * <param name='graphIndex'>Global AISAC graph index</param>
     * <param name='graphInfo'>AISAC graph information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the graph information from the Global AISAC information and graph index.<br/>
	 * Returns False if there is no Global AISAC with the specified index.</para>
     * </remarks>
     */
    public static bool GetGlobalAisacGraphInfo(GlobalAisacInfo aisacInfo, ushort graphIndex, out AisacGraphInfo graphInfo)
    {
        bool result = false;
        IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GlobalAisacInfo)));
        Marshal.StructureToPtr(aisacInfo, ptr, false);
        using (var mem = new CriStructMemory<AisacGraphInfo>())
        {
            result = criAtomExAcf_GetGlobalAisacGraphInfo(ptr, graphIndex, mem.ptr);
            graphInfo = new AisacGraphInfo(mem.bytes, 0);
        }
        Marshal.FreeHGlobal(ptr);
        return result;
    }

    /**
     * <summary>Gets the  Global AISAC value</summary>
     * <param name='aisacInfo'>Global AISAC information</param>
     * <param name='control'>AISAC control value</param>
     * <param name='type'>Graph type</param>
     * <param name='value'>AISAC value</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the AISAC value by specifying Global AISAC information, control value and graph type.<br/>
	 * Returns False if there is no Global AISAC with the specified index or there is no graph.</para>
     * </remarks>
     */
    public static bool GetGlobalAisacValue(GlobalAisacInfo aisacInfo, float control, AisacGraphType type, out float value)
    {
        IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GlobalAisacInfo)));
        Marshal.StructureToPtr(aisacInfo, ptr, false);
        bool result = criAtomExAcf_GetGlobalAisacValue(ptr, control, type, out value);
        Marshal.FreeHGlobal(ptr);
        return result;
    }

    /**
     * <summary>Gets the ACF information</summary>
     * <param name='acfInfo'>ACF information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets various information on the ACF data registered with the library.<br/>
	 * Returns False if acquisition of the ACF information failed.</para>
     * </remarks>
     */
    public static bool GetAcfInfo(out AcfInfo acfInfo)
    {
        using (var mem = new CriStructMemory<AcfInfo>())
        {
            bool result = criAtomExAcf_GetAcfInfo(mem.ptr);
            acfInfo = new AcfInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the number of selectors</summary>
     * <returns>The number of selectors</returns>
     * <remarks>
     * <para header='Description'>Gets the number of selectors contained in the registered ACF.</para>
     * </remarks>
     */
    public static int GetNumSelectors()
    {
        return criAtomExAcf_GetNumSelectors();
    }

    /**
     * <summary>Gets the selector information (index specified)</summary>
     * <param name='index'>Selector index</param>
     * <param name='info'>Selector information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the selector information from the selector index.<br/>
	 * Returns False if there is no selector with the specified index.</para>
     * </remarks>
     */
    public static bool GetSelectorInfoByIndex(ushort index, out SelectorInfo info)
    {
        using (var mem = new CriStructMemory<SelectorInfo>())
        {
            bool result = criAtomExAcf_GetSelectorInfoByIndex(index, mem.ptr);
            info = new SelectorInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the selector information (name specified)</summary>
     * <param name='name'>Selector name</param>
     * <param name='info'>Selector information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Get the selector information from the selector name.<br/>
	 * Returns False if there is no selector with the specified name.</para>
     * </remarks>
     */
    public static bool GetSelectorInfoByName(string name, out SelectorInfo info)
    {
        using (var mem = new CriStructMemory<SelectorInfo>())
        {
            bool result = criAtomExAcf_GetSelectorInfoByName(name, mem.ptr);
            info = new SelectorInfo(mem.bytes, 0);
            return result;
        }
    }

    /**
     * <summary>Gets the Selector Label information</summary>
     * <param name='selectorInfo'>Selector information</param>
     * <param name='labelIndex'>Label index</param>
     * <param name='info'>Selector Label information</param>
     * <returns>Whether the information can be acquired. (Could be acquired: True / could not be acquired: False)</returns>
     * <remarks>
     * <para header='Description'>Gets the Selector Label information from the selector information and Selector Label index.<br/>
	 * Returns False if there is no Selector Label with the specified index.</para>
     * </remarks>
     */
    public static bool GetSelectorLabelInfo(SelectorInfo selectorInfo, ushort labelIndex, out SelectorLabelInfo info)
    {
        bool result = false;
        IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SelectorInfo)));
        Marshal.StructureToPtr(selectorInfo, ptr, false);
        using (var mem = new CriStructMemory<SelectorLabelInfo>())
        {
            result = criAtomExAcf_GetSelectorLabelInfo(ptr, labelIndex, mem.ptr);
            info = new SelectorLabelInfo(mem.bytes, 0);
        }
        Marshal.FreeHGlobal(ptr);
        return result;
    }

    /**
     * <summary>Gets the number of buses</summary>
     * <returns>The number of buses</returns>
     * <remarks>
     * <para header='Description'>Gets the number of buses contained in the registered ACF.</para>
     * </remarks>
     */
    public static int GetNumBuses()
    {
        return criAtomExAcf_GetNumBuses();
    }

    /**
     * <summary>Gets the maximum number of buses in the DSP bus settings</summary>
     * <returns>Maximum number of buses in the DSP bus settings</returns>
     * <remarks>
     * <para header='Description'>Gets the maximum number of buses in the DSP bus settings contained in the registered ACF.</para>
     * </remarks>
     */
    public static int GetMaxBusesOfDspBusSettings()
    {
        return criAtomExAcf_GetMaxBusesOfDspBusSettings();
    }

    /**
     * <summary>Gets the bus name in ACF</summary>
     * <param name='busName'>Bus name</param>
     * <returns>Bus name in ACF</returns>
     * <remarks>
     * <para header='Description'>Gets the string in the ACF for the specified bus name.<br/>
	 * Returns NULL if you specify a bus name that does not exist.<br/></para>
     * </remarks>
     */
    public static string FindBusName(string busName)
    {
        return criAtomExAcf_FindBusName(busName);
    }

    /**
     * <summary>Get the output port object from the ACF by name</summary>
     * <param name='name'>Output port name</param>
     * <returns>Output port object</returns>
     * <remarks>
     * <para header='Description'>Gets the output port object with the specified name from the output ports defined in the ACF.<br/>
	 * Output port objects in the ACF are generated when the ACF is registered.<br/>
	 * The output port names registered in the ACF are listed in its header.<br/>
	 * Since the default ASR Rack is set for the output port object after it is generated,<br/>
	 * the appropriate ASR Rack must be specified with <see cref='CriWare.CriAtomExOutputPort.SetAsrRackId'/> for the object returned by this function.<br/></para>
     * </remarks>
     * <seealso cref='CriWare.CriAtomEx.RegisterAcf'/>
     * <seealso cref='CriWare.CriAtomExOutputPort.SetAsrRackId'/>
     */
    public static CriAtomExOutputPort GetOutputPort(string name)
    {
        var nativeHn = criAtomExAcf_GetOutputPortHnByName(name);
        return new CriAtomExOutputPort(nativeHn);
    }

    /**
     * <summary>Get the size of the additional work area required for in-game preview using on-memory ACB data</summary>
     * <returns>Additional Work Area Size</returns>
     * <remarks>
     * <para header='Description'>Gets the size of the additional work area required for in-game preview using on-memory ACB data. <br/>
	 * To start in-game preview using on-memory ACB data, add a free work area of the size
	 * obtained by this function to the end of the ACB data area passed to
	 * <see cref='CriWare.CriAtomExAcb.LoadAcbData(IntPtr, int, CriWare.CriFsBinder, string)'/>. <br/></para>
     * <para header='Note'>Call this function before allocating a memory area to load ACB data and secure the necessary additional work area. <br/>
	 * For the dataSize argument of <see cref='CriWare.CriAtomExAcb.LoadAcbData(IntPtr, int, CriWare.CriFsBinder, string)'/>,
	 * specify the sum of the ACB data size and the free work area size. <br/></para>
     * <para header='Note'>The size of the additional work area is obtained from the ACF data registered in the library. <br/>
	 * If no ACF data is registered, a fixed value is returned. <br/></para>
     * </remarks>
     * <seealso cref='CriWare.CriAtomExAcb.LoadAcbData(IntPtr, int, CriWare.CriFsBinder, string)'/>
     */
    public static int GetExtraWorkSizeForLoadAcbData()
    {
#if CRIWARE_SUPPORTS_CRIATOMEXMONITOR
        return criAtomExAcf_GetExtraWorkSizeForLoadAcbData();
#else
        return 0;
#endif
    }
    #endregion

    #region DLL Import
#if !CRIWARE_ENABLE_HEADLESS_MODE
    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumAisacControls();

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetAisacControlInfo(ushort index, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern uint criAtomExAcf_GetAisacControlIdByName(string name);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern string criAtomExAcf_GetAisacControlNameById(uint id);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumDspSettings();

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumDspSettingsFromAcfData(IntPtr acf_data, int acf_data_size);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern IntPtr criAtomExAcf_GetDspSettingNameByIndex(ushort index);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern IntPtr criAtomExAcf_GetDspSettingNameByIndexFromAcfData(IntPtr acf_data, int acf_data_size, ushort index);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetDspSettingInformation(string name, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetDspSettingSnapshotInformation(ushort index, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetDspBusInformation(ushort index, out AcfDspBusInfo info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetDspFxType(ushort index);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern string criAtomExAcf_GetDspFxName(ushort index);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetDspFxParameters(ushort index, IntPtr parameters, int size);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetDspBusLinkInformation(ushort index, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumCategoriesFromAcfData(IntPtr acf_data, int acf_data_size);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumCategories();

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumCategoriesPerPlaybackFromAcfData(IntPtr acf_data, int acf_data_size);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumCategoriesPerPlayback();

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetCategoryInfo(ushort index, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetCategoryInfoByName(string name, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetCategoryInfoById(uint id, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumGlobalAisacs();

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetGlobalAisacInfo(ushort index, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetGlobalAisacInfoByName(string name, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetGlobalAisacGraphInfo(IntPtr aisac_info, ushort graph_index, IntPtr graph_info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetGlobalAisacValue(IntPtr aisac_info, float control, AisacGraphType type, out float value);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetAcfInfo(IntPtr acf_info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetAcfInfoFromAcfData(IntPtr acf_data, int acf_data_size, IntPtr acf_info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumSelectors();

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetSelectorInfoByIndex(ushort index, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetSelectorInfoByName(string name, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern bool criAtomExAcf_GetSelectorLabelInfo(IntPtr selector_info, ushort label_index, IntPtr info);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumBusesFromAcfData(IntPtr acf_data, int acf_data_size);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetNumBuses();

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetMaxBusesOfDspBusSettingsFromAcfData(IntPtr acf_data, int acf_data_size);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetMaxBusesOfDspBusSettings();

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern string criAtomExAcf_FindBusName(string bus_name);

    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern IntPtr criAtomExAcf_GetOutputPortHnByName(string name);
#if CRIWARE_SUPPORTS_CRIATOMEXMONITOR
    [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
    private static extern int criAtomExAcf_GetExtraWorkSizeForLoadAcbData();
#endif //CRIWARE_SUPPORTS_CRIATOMEXMONITOR
#else
    private static int criAtomExAcf_GetNumAisacControls() { return 0; }
    private static bool criAtomExAcf_GetAisacControlInfo(ushort index, IntPtr info) { return false; }
    private static uint criAtomExAcf_GetAisacControlIdByName(string name) { return 0; }
    private static string criAtomExAcf_GetAisacControlNameById(uint id) { return null; }
    private static int criAtomExAcf_GetNumDspSettings() { return 0; }
    private static int criAtomExAcf_GetNumDspSettingsFromAcfData(IntPtr acf_data, int acf_data_size) { return 0; }
    private static IntPtr criAtomExAcf_GetDspSettingNameByIndex(ushort index) { return IntPtr.Zero; }
    private static IntPtr criAtomExAcf_GetDspSettingNameByIndexFromAcfData(IntPtr acf_data, int acf_data_size, ushort index) { return IntPtr.Zero; }
    private static bool criAtomExAcf_GetDspSettingInformation(string name, IntPtr info) { return false; }
    private static bool criAtomExAcf_GetDspSettingSnapshotInformation(ushort index, IntPtr info) { return false; }
    private static bool criAtomExAcf_GetDspBusInformation(ushort index, out AcfDspBusInfo info) { info = new AcfDspBusInfo(); return false; }
    private static int criAtomExAcf_GetDspFxType(ushort index) { return 0; }
    private static string criAtomExAcf_GetDspFxName(ushort index) { return null; }
    private static bool criAtomExAcf_GetDspFxParameters(ushort index, IntPtr parameters, int size) { return false; }
    private static bool criAtomExAcf_GetDspBusLinkInformation(ushort index, IntPtr info) { return false; }
    private static int criAtomExAcf_GetNumCategoriesFromAcfData(IntPtr acf_data, int acf_data_size) { return 0; }
    private static int criAtomExAcf_GetNumCategories() { return 0; }
    private static int criAtomExAcf_GetNumCategoriesPerPlaybackFromAcfData(IntPtr acf_data, int acf_data_size) { return 0; }
    private static int criAtomExAcf_GetNumCategoriesPerPlayback() { return 0; }
    private static bool criAtomExAcf_GetCategoryInfo(ushort index, IntPtr info) { return false; }
    private static bool criAtomExAcf_GetCategoryInfoByName(string name, IntPtr info) { return false; }
    private static bool criAtomExAcf_GetCategoryInfoById(uint id, IntPtr info) { return false; }
    private static int criAtomExAcf_GetNumGlobalAisacs() { return 0; }
    private static bool criAtomExAcf_GetGlobalAisacInfo(ushort index, IntPtr info) { return false; }
    private static bool criAtomExAcf_GetGlobalAisacInfoByName(string name, IntPtr info) { return false; }
    private static bool criAtomExAcf_GetGlobalAisacGraphInfo(IntPtr aisac_info, ushort graph_index, IntPtr graph_info) { return false; }
    private static bool criAtomExAcf_GetGlobalAisacValue(IntPtr aisac_info, float control, AisacGraphType type, out float value) { value = 0.0f; return false; }
    private static bool criAtomExAcf_GetAcfInfo(IntPtr acf_info) { return false; }
    private static bool criAtomExAcf_GetAcfInfoFromAcfData(IntPtr acf_data, int acf_data_size, IntPtr acf_info) { return false; }
    private static int criAtomExAcf_GetNumSelectors() { return 0; }
    private static bool criAtomExAcf_GetSelectorInfoByIndex(ushort index, IntPtr info) { return false; }
    private static bool criAtomExAcf_GetSelectorInfoByName(string name, IntPtr info) { return false; }
    private static bool criAtomExAcf_GetSelectorLabelInfo(IntPtr selector_info, ushort label_index, IntPtr info) { return false; }
    private static int criAtomExAcf_GetNumBusesFromAcfData(IntPtr acf_data, int acf_data_size) { return 0; }
    private static int criAtomExAcf_GetNumBuses() { return 0; }
    private static int criAtomExAcf_GetMaxBusesOfDspBusSettingsFromAcfData(IntPtr acf_data, int acf_data_size) { return 0; }
    private static int criAtomExAcf_GetMaxBusesOfDspBusSettings() { return 0; }
    private static string criAtomExAcf_FindBusName(string bus_name) { return null; }
    private static IntPtr criAtomExAcf_GetOutputPortHnByName(string name) { return IntPtr.Zero; }
#if CRIWARE_SUPPORTS_CRIATOMEXMONITOR
    private static int criAtomExAcf_GetExtraWorkSizeForLoadAcbData() { return 0; }
#endif //CRIWARE_SUPPORTS_CRIATOMEXMONITOR
#endif
    #endregion
}

} //namespace CriWare
/**
 * @}
 */

/* --- end of file --- */

#else
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExAcf
	{
		public struct AcfDspSettingInfo
		{
			public string name;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 64)]
			public ushort[] busIndexes;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 64)]
			public ushort[] extendBusIndexes;

			public ushort snapshotStartIndex;

			public byte numBuses;

			public byte numExtendBuses;

			public ushort numSnapshots;

			public ushort snapshotWorkSize;

			public ushort numMixerAisacs;

			public ushort mixerAisacStartIndex;

			public AcfDspSettingInfo(byte[] data, int startIndex)
			{
				this = default;
				long num7;
				int num8;
				int num9;
				int num10;
				int num11;
				if (global::System.IntPtr.Size == 4)
				{
					int value = global::System.BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value));
					busIndexes = new ushort[64];
					int num2 = startIndex + 4;
					long num3 = 0L;
					while (true)
					{
						busIndexes[(nint)num3] = global::System.BitConverter.ToUInt16(data, num2);
						if (num3 + 1L == 64L)
						{
							break;
						}
						num2 += 2;
						num3++;
					}
					extendBusIndexes = new ushort[64];
					int num4 = startIndex + 132;
					long num5 = 0L;
					while (true)
					{
						extendBusIndexes[(nint)num5] = global::System.BitConverter.ToUInt16(data, num4);
						if (num5 + 1L == 64L)
						{
							break;
						}
						num4 += 2;
						num5++;
					}
					snapshotStartIndex = global::System.BitConverter.ToUInt16(data, startIndex + 260);
					int num6 = data.Length;
					numBuses = data[startIndex + 262];
					if ((uint)(startIndex + 263) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num7 = (uint)(startIndex + 263);
					num8 = 264;
					num9 = 266;
					num10 = 268;
					num11 = 270;
				}
				else
				{
					long value2 = global::System.BitConverter.ToInt64(data, startIndex);
					nint num12 = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value2));
					busIndexes = new ushort[64];
					int num13 = startIndex + 8;
					long num14 = 0L;
					while (true)
					{
						busIndexes[(nint)num14] = global::System.BitConverter.ToUInt16(data, num13);
						if (num14 + 1L == 64L)
						{
							break;
						}
						num13 += 2;
						num14++;
					}
					extendBusIndexes = new ushort[64];
					int num15 = startIndex + 136;
					long num16 = 0L;
					while (true)
					{
						extendBusIndexes[(nint)num16] = global::System.BitConverter.ToUInt16(data, num15);
						if (num16 + 1L == 64L)
						{
							break;
						}
						num15 += 2;
						num16++;
					}
					snapshotStartIndex = global::System.BitConverter.ToUInt16(data, startIndex + 264);
					int num17 = data.Length;
					numBuses = data[startIndex + 265];
					if ((uint)(startIndex + 266) >= (uint)num17)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num7 = (uint)(startIndex + 266);
					num8 = 268;
					num9 = 270;
					num10 = 272;
					num11 = 274;
				}
				numExtendBuses = data[(nint)num7];
				numSnapshots = global::System.BitConverter.ToUInt16(data, num8 + startIndex);
				snapshotWorkSize = global::System.BitConverter.ToUInt16(data, num9 + startIndex);
				numMixerAisacs = global::System.BitConverter.ToUInt16(data, num10 + startIndex);
				mixerAisacStartIndex = global::System.BitConverter.ToUInt16(data, num11 + startIndex);
			}
		}

		public struct AcfDspSettingSnapshotInfo
		{
			public string name;

			public byte numBuses;

			public byte numExtendBuses;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] reserved;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 64)]
			public ushort[] busIndexes;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 64)]
			public ushort[] extendBusIndexes;

			public AcfDspSettingSnapshotInfo(byte[] data, int startIndex)
			{
				if (global::System.IntPtr.Size == 4)
				{
					int value = global::System.BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value));
					numBuses = data[startIndex + 4];
					numExtendBuses = data[startIndex + 5];
					reserved = new byte[2];
					int num2 = 0;
					int num3 = 0;
					bool flag = true;
					while (true)
					{
						if ((uint)(startIndex + 6 + num2) >= (uint)data.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						byte[] array = reserved;
						if ((uint)num3 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[num3] = data[startIndex + 6 + num2];
						if (!flag)
						{
							break;
						}
						num2 = 1;
						num3 = 1;
						flag = false;
					}
					busIndexes = new ushort[64];
					int num4 = startIndex + 8;
					long num5 = 0L;
					while (true)
					{
						busIndexes[(nint)num5] = global::System.BitConverter.ToUInt16(data, num4);
						if (num5 + 1L == 64L)
						{
							break;
						}
						num4 += 2;
						num5++;
					}
					extendBusIndexes = new ushort[64];
					int num6 = startIndex + 136;
					long num7 = 0L;
					while (true)
					{
						extendBusIndexes[(nint)num7] = global::System.BitConverter.ToUInt16(data, num6);
						if (num7 + 1L == 64L)
						{
							break;
						}
						num6 += 2;
						num7++;
					}
					return;
				}
				long value2 = global::System.BitConverter.ToInt64(data, startIndex);
				nint num8 = 0;
				name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value2));
				numBuses = data[startIndex + 8];
				numExtendBuses = data[startIndex + 9];
				reserved = new byte[2];
				int num9 = 0;
				int num10 = 0;
				bool flag2 = true;
				while (true)
				{
					if ((uint)(startIndex + 10 + num9) >= (uint)data.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte[] array2 = reserved;
					if ((uint)num10 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[num10] = data[startIndex + 10 + num9];
					if (!flag2)
					{
						break;
					}
					num9 = 1;
					num10 = 1;
					flag2 = false;
				}
				busIndexes = new ushort[64];
				int num11 = startIndex + 12;
				long num12 = 0L;
				while (true)
				{
					busIndexes[(nint)num12] = global::System.BitConverter.ToUInt16(data, num11);
					if (num12 + 1L == 64L)
					{
						break;
					}
					num11 += 2;
					num12++;
				}
				extendBusIndexes = new ushort[64];
				int num13 = startIndex + 140;
				long num14 = 0L;
				while (true)
				{
					extendBusIndexes[(nint)num14] = global::System.BitConverter.ToUInt16(data, num13);
					if (num14 + 1L == 64L)
					{
						break;
					}
					num13 += 2;
					num14++;
				}
			}
		}

		public struct AcfDspBusInfo
		{
			public global::System.IntPtr namePointer;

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

			public string name => global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(namePointer);
		}

		public enum AcfDspBusLinkType : uint
		{
			preVolume,
			postVolume,
			postPan
		}

		public struct AcfDspBusLinkInfo
		{
			public AcfDspBusLinkType type;

			public float sendLevel;

			public ushort busNo;

			public ushort busId;

			public AcfDspBusLinkInfo(byte[] data, int startIndex)
			{
				object obj = global::System.Enum.ToObject(typeof(AcfDspBusLinkType), global::System.BitConverter.ToUInt32(data, startIndex));
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				type = (AcfDspBusLinkType)obj;
				sendLevel = global::System.BitConverter.ToSingle(data, startIndex + 4);
				busNo = global::System.BitConverter.ToUInt16(data, startIndex + 8);
				busId = global::System.BitConverter.ToUInt16(data, startIndex + 10);
			}
		}

		public struct CategoryInfo
		{
			public uint groupNo;

			public uint id;

			public string name;

			public uint numCueLimits;

			public float volume;

			public CategoryInfo(byte[] data, int startIndex)
			{
				this = default;
				int size = global::System.IntPtr.Size;
				groupNo = global::System.BitConverter.ToUInt16(data, startIndex);
				id = global::System.BitConverter.ToUInt16(data, startIndex + 4);
				int startIndex2;
				if (size == 4)
				{
					int value = global::System.BitConverter.ToInt32(data, startIndex + 8);
					nint num = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value));
					numCueLimits = global::System.BitConverter.ToUInt16(data, startIndex + 12);
					startIndex2 = startIndex + 16;
				}
				else
				{
					long value2 = global::System.BitConverter.ToInt64(data, startIndex + 8);
					nint num2 = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value2));
					numCueLimits = global::System.BitConverter.ToUInt16(data, startIndex + 16);
					startIndex2 = startIndex + 20;
				}
				volume = global::System.BitConverter.ToSingle(data, startIndex2);
			}
		}

		public enum AcfAisacType : uint
		{
			normal,
			autoModulation
		}

		public struct GlobalAisacInfo
		{
			public string name;

			public ushort index;

			public ushort numGraphs;

			public AcfAisacType type;

			public float randomRange;

			public ushort controlId;

			public ushort dummy;

			public GlobalAisacInfo(byte[] data, int startIndex)
			{
				this = default;
				int startIndex2;
				if (global::System.IntPtr.Size == 4)
				{
					int value = global::System.BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value));
					index = global::System.BitConverter.ToUInt16(data, startIndex + 4);
					numGraphs = global::System.BitConverter.ToUInt16(data, startIndex + 6);
					object obj = global::System.Enum.ToObject(typeof(AcfAisacType), global::System.BitConverter.ToUInt32(data, startIndex + 8));
					if (obj == null)
					{
						throw new global::System.NullReferenceException();
					}
					type = (AcfAisacType)obj;
					randomRange = global::System.BitConverter.ToSingle(data, startIndex + 12);
					controlId = global::System.BitConverter.ToUInt16(data, startIndex + 16);
					startIndex2 = startIndex + 18;
				}
				else
				{
					long value2 = global::System.BitConverter.ToInt64(data, startIndex);
					nint num2 = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value2));
					index = global::System.BitConverter.ToUInt16(data, startIndex + 8);
					numGraphs = global::System.BitConverter.ToUInt16(data, startIndex + 10);
					object obj2 = global::System.Enum.ToObject(typeof(AcfAisacType), global::System.BitConverter.ToUInt32(data, startIndex + 12));
					if (obj2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					type = (AcfAisacType)obj2;
					randomRange = global::System.BitConverter.ToSingle(data, startIndex + 16);
					controlId = global::System.BitConverter.ToUInt16(data, startIndex + 20);
					startIndex2 = startIndex + 22;
				}
				dummy = global::System.BitConverter.ToUInt16(data, startIndex2);
			}
		}

		public enum AisacGraphType
		{
			none,
			volume,
			pitch,
			bandpassHigh,
			bandpassLow,
			biquadFreq,
			biquadQ,
			busSend0,
			busSend1,
			busSend2,
			busSend3,
			busSend4,
			busSend5,
			busSend6,
			busSend7,
			pan3dAngel,
			pan3dVolume,
			pan3dInteriorDistance,
			pan3dCenter,
			pan3dLfe,
			aisac0,
			aisac1,
			aisac2,
			aisac3,
			aisac4,
			aisac5,
			aisac6,
			aisac7,
			aisac8,
			aisac9,
			aisac10,
			aisac11,
			aisac12,
			aisac13,
			aisac14,
			aisac15,
			priority,
			preDelayTime,
			biquadGain,
			pan3dMixdownCenter,
			pan3dMixdownLfe,
			egAttack,
			egRelease,
			playbackRatio,
			drySendL,
			drySendR,
			drySendCenter,
			drySendLfe,
			drySendSl,
			drySendSr,
			drySendEx1,
			drySendEx2,
			panSpread
		}

		public struct AisacGraphInfo
		{
			public AisacGraphType type;

			public AisacGraphInfo(byte[] data, int startIndex)
			{
				object obj = global::System.Enum.ToObject(typeof(AisacGraphType), global::System.BitConverter.ToInt32(data, startIndex));
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				type = (AisacGraphType)obj;
			}
		}

		public enum CharacterEncoding : uint
		{
			utf8,
			sjis
		}

		public struct AcfInfo
		{
			public string name;

			public uint size;

			public uint version;

			public CharacterEncoding characterEncoding;

			public int numDspSettings;

			public int numCategories;

			public int numCategoriesPerPlayback;

			public int numReacts;

			public int numAisacControls;

			public int numGlobalAisacs;

			public int numGameVariables;

			public int maxBusesOfDspBusSettings;

			public int numBuses;

			public int numVoiceLimitGroups;

			public int numOutputPorts;

			public AcfInfo(byte[] data, int startIndex)
			{
				this = default;
				int startIndex2;
				if (global::System.IntPtr.Size == 4)
				{
					int value = global::System.BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value));
					size = global::System.BitConverter.ToUInt32(data, startIndex + 4);
					version = global::System.BitConverter.ToUInt32(data, startIndex + 8);
					object obj = global::System.Enum.ToObject(typeof(CharacterEncoding), global::System.BitConverter.ToUInt32(data, startIndex + 12));
					if (obj == null)
					{
						throw new global::System.NullReferenceException();
					}
					characterEncoding = (CharacterEncoding)obj;
					numDspSettings = global::System.BitConverter.ToInt32(data, startIndex + 16);
					numCategories = global::System.BitConverter.ToInt32(data, startIndex + 20);
					numCategoriesPerPlayback = global::System.BitConverter.ToInt32(data, startIndex + 24);
					numReacts = global::System.BitConverter.ToInt32(data, startIndex + 28);
					numAisacControls = global::System.BitConverter.ToInt32(data, startIndex + 32);
					numGlobalAisacs = global::System.BitConverter.ToInt32(data, startIndex + 36);
					numGameVariables = global::System.BitConverter.ToInt32(data, startIndex + 40);
					maxBusesOfDspBusSettings = global::System.BitConverter.ToInt32(data, startIndex + 44);
					numBuses = global::System.BitConverter.ToInt32(data, startIndex + 48);
					numVoiceLimitGroups = global::System.BitConverter.ToInt32(data, startIndex + 52);
					startIndex2 = startIndex + 56;
				}
				else
				{
					long value2 = global::System.BitConverter.ToInt64(data, startIndex);
					nint num2 = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value2));
					size = global::System.BitConverter.ToUInt32(data, startIndex + 8);
					version = global::System.BitConverter.ToUInt32(data, startIndex + 12);
					object obj2 = global::System.Enum.ToObject(typeof(CharacterEncoding), global::System.BitConverter.ToUInt32(data, startIndex + 16));
					if (obj2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					characterEncoding = (CharacterEncoding)obj2;
					numDspSettings = global::System.BitConverter.ToInt32(data, startIndex + 20);
					numCategories = global::System.BitConverter.ToInt32(data, startIndex + 24);
					numCategoriesPerPlayback = global::System.BitConverter.ToInt32(data, startIndex + 28);
					numReacts = global::System.BitConverter.ToInt32(data, startIndex + 32);
					numAisacControls = global::System.BitConverter.ToInt32(data, startIndex + 36);
					numGlobalAisacs = global::System.BitConverter.ToInt32(data, startIndex + 40);
					numGameVariables = global::System.BitConverter.ToInt32(data, startIndex + 44);
					maxBusesOfDspBusSettings = global::System.BitConverter.ToInt32(data, startIndex + 48);
					numBuses = global::System.BitConverter.ToInt32(data, startIndex + 52);
					numVoiceLimitGroups = global::System.BitConverter.ToInt32(data, startIndex + 56);
					startIndex2 = startIndex + 60;
				}
				numOutputPorts = global::System.BitConverter.ToInt32(data, startIndex2);
			}
		}

		public struct SelectorInfo
		{
			public string name;

			public ushort index;

			public ushort numLabels;

			public ushort globalLabelIndex;

			public SelectorInfo(byte[] data, int startIndex)
			{
				this = default;
				int startIndex2;
				if (global::System.IntPtr.Size == 4)
				{
					int value = global::System.BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value));
					index = global::System.BitConverter.ToUInt16(data, startIndex + 4);
					numLabels = global::System.BitConverter.ToUInt16(data, startIndex + 6);
					startIndex2 = startIndex + 8;
				}
				else
				{
					long value2 = global::System.BitConverter.ToInt64(data, startIndex);
					nint num2 = 0;
					name = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value2));
					index = global::System.BitConverter.ToUInt16(data, startIndex + 8);
					numLabels = global::System.BitConverter.ToUInt16(data, startIndex + 10);
					startIndex2 = startIndex + 12;
				}
				globalLabelIndex = global::System.BitConverter.ToUInt16(data, startIndex2);
			}
		}

		public struct SelectorLabelInfo
		{
			public string selectorName;

			public string labelName;

			public SelectorLabelInfo(byte[] data, int startIndex)
			{
				this = default;
				nint num2;
				if (global::System.IntPtr.Size == 4)
				{
					int value = global::System.BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					selectorName = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value));
					int value2 = global::System.BitConverter.ToInt32(data, startIndex + 4);
					num2 = 0;
					num2 = new global::System.IntPtr(value2);
				}
				else
				{
					long value3 = global::System.BitConverter.ToInt64(data, startIndex);
					nint num3 = 0;
					selectorName = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value3));
					long value4 = global::System.BitConverter.ToInt64(data, startIndex + 8);
					num2 = 0;
					num2 = new global::System.IntPtr(value4);
				}
				labelName = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(num2);
			}
		}

		public static int GetNumAisacControls()
		{
			return criAtomExAcf_GetNumAisacControls();
		}

		public static bool GetAisacControlInfo(ushort index, out CriAtomEx.AisacControlInfo info)
		{
			info = default;
			CriStructMemory<CriAtomEx.AisacControlInfo> criStructMemory = new CriStructMemory<CriAtomEx.AisacControlInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetAisacControlInfo(index, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				CriAtomEx.AisacControlInfo aisacControlInfo = default;
				info = new CriAtomEx.AisacControlInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static int GetNumDspSettings()
		{
			return criAtomExAcf_GetNumDspSettings();
		}

		public static int GetNumDspSettings(global::System.IntPtr acfData, int size)
		{
			return criAtomExAcf_GetNumDspSettingsFromAcfData(acfData, size);
		}

		public static string GetDspSettingNameByIndex(ushort index)
		{
			global::System.IntPtr intPtr = criAtomExAcf_GetDspSettingNameByIndex(index);
			if (intPtr == (nint)0)
			{
				return null;
			}
			return global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(intPtr);
		}

		public static string GetDspSettingNameByIndex(global::System.IntPtr acfData, int size, ushort index)
		{
			global::System.IntPtr intPtr = criAtomExAcf_GetDspSettingNameByIndexFromAcfData(acfData, size, index);
			if (intPtr == (nint)0)
			{
				return null;
			}
			return global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(intPtr);
		}

		public static bool GetDspSettingInformation(string name, out AcfDspSettingInfo info)
		{
			info = default;
			CriStructMemory<AcfDspSettingInfo> criStructMemory = new CriStructMemory<AcfDspSettingInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetDspSettingInformation(name, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				AcfDspSettingInfo acfDspSettingInfo = default;
				info = new AcfDspSettingInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static bool GetDspSettingSnapshotInformation(ushort index, out AcfDspSettingSnapshotInfo info)
		{
			info = default;
			CriStructMemory<AcfDspSettingSnapshotInfo> criStructMemory = new CriStructMemory<AcfDspSettingSnapshotInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetDspSettingSnapshotInformation(index, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				AcfDspSettingSnapshotInfo acfDspSettingSnapshotInfo = default;
				info = new AcfDspSettingSnapshotInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static bool GetDspBusInformation(ushort index, out AcfDspBusInfo info)
		{
			return criAtomExAcf_GetDspBusInformation(index, out info);
		}

		public static bool GetDspBusLinkInformation(ushort index, out AcfDspBusLinkInfo info)
		{
			info = default;
			CriStructMemory<AcfDspBusLinkInfo> criStructMemory = new CriStructMemory<AcfDspBusLinkInfo>();
			bool result;
			AcfDspBusLinkInfo acfDspBusLinkInfo;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetDspBusLinkInformation(index, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				acfDspBusLinkInfo = default;
				acfDspBusLinkInfo = new AcfDspBusLinkInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			info = acfDspBusLinkInfo;
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static int GetNumCategories()
		{
			return criAtomExAcf_GetNumCategories();
		}

		public static int GetNumCategoriesPerPlayback()
		{
			return criAtomExAcf_GetNumCategoriesPerPlayback();
		}

		public static bool GetCategoryInfoByIndex(ushort index, out CategoryInfo info)
		{
			info = default;
			CriStructMemory<CategoryInfo> criStructMemory = new CriStructMemory<CategoryInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetCategoryInfo(index, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				CategoryInfo categoryInfo = default;
				info = new CategoryInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static bool GetCategoryInfoByName(string name, out CategoryInfo info)
		{
			info = default;
			CriStructMemory<CategoryInfo> criStructMemory = new CriStructMemory<CategoryInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetCategoryInfoByName(name, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				CategoryInfo categoryInfo = default;
				info = new CategoryInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static bool GetCategoryInfoById(uint id, out CategoryInfo info)
		{
			info = default;
			CriStructMemory<CategoryInfo> criStructMemory = new CriStructMemory<CategoryInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetCategoryInfoById(id, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				CategoryInfo categoryInfo = default;
				info = new CategoryInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static int GetNumGlobalAisacs()
		{
			return criAtomExAcf_GetNumGlobalAisacs();
		}

		public static bool GetGlobalAisacInfoByIndex(ushort index, out GlobalAisacInfo info)
		{
			info = default;
			CriStructMemory<GlobalAisacInfo> criStructMemory = new CriStructMemory<GlobalAisacInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetGlobalAisacInfo(index, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				GlobalAisacInfo globalAisacInfo = default;
				info = new GlobalAisacInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static bool GetGlobalAisacInfoByName(string name, out GlobalAisacInfo info)
		{
			info = default;
			CriStructMemory<GlobalAisacInfo> criStructMemory = new CriStructMemory<GlobalAisacInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetGlobalAisacInfoByName(name, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				GlobalAisacInfo globalAisacInfo = default;
				info = new GlobalAisacInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static bool GetGlobalAisacGraphInfo(GlobalAisacInfo aisacInfo, ushort graphIndex, out AisacGraphInfo graphInfo)
		{
			graphInfo = default;
			global::System.IntPtr intPtr = global::System.Runtime.InteropServices.Marshal.AllocHGlobal(global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(GlobalAisacInfo)));
			global::System.Runtime.InteropServices.Marshal.StructureToPtr(aisacInfo, intPtr, false);
			CriStructMemory<AisacGraphInfo> criStructMemory = new CriStructMemory<AisacGraphInfo>();
			bool result = default;
			bool flag;
			AisacGraphInfo aisacGraphInfo;
			global::System.Exception ex2;
			try
			{
				result = false;
				result = false;
				global::System.IntPtr ptr = criStructMemory.ptr;
				result = false;
				flag = criAtomExAcf_GetGlobalAisacGraphInfo(intPtr, graphIndex, ptr);
				byte[] bytes = criStructMemory.bytes;
				aisacGraphInfo = default;
				result = flag;
				aisacGraphInfo = new AisacGraphInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory == null)
				{
					goto IL_0119;
				}
				goto IL_010a;
			}
			graphInfo = aisacGraphInfo;
			ex2 = null;
			result = flag;
			goto IL_010a;
			IL_0119:
			if (ex2 == null)
			{
				global::System.Runtime.InteropServices.Marshal.FreeHGlobal(intPtr);
				return result;
			}
			throw ex2;
			IL_010a:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_0119;
		}

		public static bool GetGlobalAisacValue(GlobalAisacInfo aisacInfo, float control, AisacGraphType type, out float value)
		{
			global::System.IntPtr intPtr = global::System.Runtime.InteropServices.Marshal.AllocHGlobal(global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(GlobalAisacInfo)));
			global::System.Runtime.InteropServices.Marshal.StructureToPtr(aisacInfo, intPtr, false);
			bool result = criAtomExAcf_GetGlobalAisacValue(intPtr, control, type, out value);
			global::System.Runtime.InteropServices.Marshal.FreeHGlobal(intPtr);
			return result;
		}

		public static bool GetAcfInfo(out AcfInfo acfInfo)
		{
			acfInfo = default;
			CriStructMemory<AcfInfo> criStructMemory = new CriStructMemory<AcfInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetAcfInfo(criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				AcfInfo acfInfo2 = default;
				acfInfo = new AcfInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00af;
				}
				result = false;
				goto IL_00be;
			}
			ex2 = null;
			goto IL_00af;
			IL_00be:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00af:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00be;
		}

		public static int GetNumSelectors()
		{
			return criAtomExAcf_GetNumSelectors();
		}

		public static bool GetSelectorInfoByIndex(ushort index, out SelectorInfo info)
		{
			info = default;
			CriStructMemory<SelectorInfo> criStructMemory = new CriStructMemory<SelectorInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetSelectorInfoByIndex(index, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				SelectorInfo selectorInfo = default;
				info = new SelectorInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static bool GetSelectorInfoByName(string name, out SelectorInfo info)
		{
			info = default;
			CriStructMemory<SelectorInfo> criStructMemory = new CriStructMemory<SelectorInfo>();
			bool result;
			global::System.Exception ex2;
			try
			{
				result = criAtomExAcf_GetSelectorInfoByName(name, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				SelectorInfo selectorInfo = default;
				info = new SelectorInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00b3;
				}
				result = false;
				goto IL_00c2;
			}
			ex2 = null;
			goto IL_00b3;
			IL_00c2:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00b3:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00c2;
		}

		public static bool GetSelectorLabelInfo(SelectorInfo selectorInfo, ushort labelIndex, out SelectorLabelInfo info)
		{
			info = default;
			global::System.IntPtr intPtr = global::System.Runtime.InteropServices.Marshal.AllocHGlobal(global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(SelectorInfo)));
			global::System.Runtime.InteropServices.Marshal.StructureToPtr(selectorInfo, intPtr, false);
			CriStructMemory<SelectorLabelInfo> criStructMemory = new CriStructMemory<SelectorLabelInfo>();
			bool result = default;
			bool flag;
			global::System.Exception ex2;
			try
			{
				result = false;
				result = false;
				global::System.IntPtr ptr = criStructMemory.ptr;
				result = false;
				flag = criAtomExAcf_GetSelectorLabelInfo(intPtr, labelIndex, ptr);
				byte[] bytes = criStructMemory.bytes;
				SelectorLabelInfo selectorLabelInfo = default;
				result = flag;
				info = new SelectorLabelInfo(bytes, 0);
				result = flag;
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory == null)
				{
					goto IL_0121;
				}
				goto IL_0112;
			}
			ex2 = null;
			result = flag;
			goto IL_0112;
			IL_0121:
			if (ex2 == null)
			{
				global::System.Runtime.InteropServices.Marshal.FreeHGlobal(intPtr);
				return result;
			}
			throw ex2;
			IL_0112:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_0121;
		}

		public static int GetNumBuses()
		{
			return criAtomExAcf_GetNumBuses();
		}

		public static int GetMaxBusesOfDspBusSettings()
		{
			return criAtomExAcf_GetMaxBusesOfDspBusSettings();
		}

		public static string FindBusName(string busName)
		{
			return criAtomExAcf_FindBusName(busName);
		}

		public static CriAtomExOutputPort GetOutputPort(string name)
		{
			return new CriAtomExOutputPort(criAtomExAcf_GetOutputPortHnByName(name));
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumAisacControls();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetAisacControlInfo(ushort index, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criAtomExAcf_GetAisacControlIdByName(string name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern string criAtomExAcf_GetAisacControlNameById(uint id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumDspSettings();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumDspSettingsFromAcfData(global::System.IntPtr acf_data, int acf_data_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern global::System.IntPtr criAtomExAcf_GetDspSettingNameByIndex(ushort index);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern global::System.IntPtr criAtomExAcf_GetDspSettingNameByIndexFromAcfData(global::System.IntPtr acf_data, int acf_data_size, ushort index);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetDspSettingInformation(string name, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetDspSettingSnapshotInformation(ushort index, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetDspBusInformation(ushort index, out AcfDspBusInfo info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetDspFxType(ushort index);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern string criAtomExAcf_GetDspFxName(ushort index);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetDspFxParameters(ushort index, global::System.IntPtr parameters, int size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetDspBusLinkInformation(ushort index, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumCategoriesFromAcfData(global::System.IntPtr acf_data, int acf_data_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumCategories();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumCategoriesPerPlaybackFromAcfData(global::System.IntPtr acf_data, int acf_data_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumCategoriesPerPlayback();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetCategoryInfo(ushort index, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetCategoryInfoByName(string name, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetCategoryInfoById(uint id, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumGlobalAisacs();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetGlobalAisacInfo(ushort index, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetGlobalAisacInfoByName(string name, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetGlobalAisacGraphInfo(global::System.IntPtr aisac_info, ushort graph_index, global::System.IntPtr graph_info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetGlobalAisacValue(global::System.IntPtr aisac_info, float control, AisacGraphType type, out float value);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetAcfInfo(global::System.IntPtr acf_info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetAcfInfoFromAcfData(global::System.IntPtr acf_data, int acf_data_size, global::System.IntPtr acf_info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumSelectors();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetSelectorInfoByIndex(ushort index, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetSelectorInfoByName(string name, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcf_GetSelectorLabelInfo(global::System.IntPtr selector_info, ushort label_index, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumBusesFromAcfData(global::System.IntPtr acf_data, int acf_data_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetNumBuses();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetMaxBusesOfDspBusSettingsFromAcfData(global::System.IntPtr acf_data, int acf_data_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcf_GetMaxBusesOfDspBusSettings();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern string criAtomExAcf_FindBusName(string bus_name);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern global::System.IntPtr criAtomExAcf_GetOutputPortHnByName(string name);
	}
}

#endif
