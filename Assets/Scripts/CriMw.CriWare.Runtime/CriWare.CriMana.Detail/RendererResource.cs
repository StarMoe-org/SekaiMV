#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2015-2018 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare {

namespace CriMana.Detail
{
	public abstract class RendererResource : System.IDisposable
	{
		private bool disposed = false;
		protected Shader shader;
		protected Material currentMaterial;
		protected bool hasAlpha;
		protected bool additive;
		protected bool applyTargetAlpha;
		protected bool ui;

		~RendererResource()
		{
			Dispose(false);
		}

		public void Dispose()
		{
			this.Dispose(true);
			System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (disposed) {
				return;
			}
			if (disposing) {
				OnDisposeManaged();
			}
			OnDisposeUnmanaged();
			disposed = true;
		}

		public int GetNumberOfFrameBeforeDestroy(int playerId)
		{
			return CRIWARE6349A829(playerId);
		}

		protected void SetupStaticMaterialProperties()
		{
			if (currentMaterial == null) {
				return;
			}

			int srcBlendMode, dstBlendMode;
			GetBlendModes(out srcBlendMode, out dstBlendMode);

			if (currentMaterial.shader != shader) {
				currentMaterial.shader = shader;
			}
			currentMaterial.SetInt("_SrcBlendMode", srcBlendMode);
			currentMaterial.SetInt("_DstBlendMode", dstBlendMode);
			currentMaterial.SetInt("_CullMode", ui ? 0 : 2);
			currentMaterial.SetInt("_ZWriteMode", ui ? 0 : 1);
			SetKeyword(currentMaterial, "CRI_ALPHA_MOVIE", hasAlpha);
			SetKeyword(currentMaterial, "CRI_APPLY_TARGET_ALPHA", applyTargetAlpha);
			SetKeyword(currentMaterial, "CRI_LINEAR_COLORSPACE", (QualitySettings.activeColorSpace == ColorSpace.Linear));
		}

		private void GetBlendModes(out int srcBlendMode, out int dstBlendMode)
		{
			srcBlendMode = additive ? (int)UnityEngine.Rendering.BlendMode.One : (int)UnityEngine.Rendering.BlendMode.SrcAlpha;
			dstBlendMode = (additive && !hasAlpha) ? (int)UnityEngine.Rendering.BlendMode.One : (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha;
		}

		public virtual void SetApplyTargetAlpha(bool flag)
		{
			applyTargetAlpha = flag;
			SetupStaticMaterialProperties();
		}

		public virtual void SetUiRenderMode(bool flag)
		{
			ui = flag;
			SetupStaticMaterialProperties();
		}

		protected abstract void OnDisposeManaged();

		protected abstract void OnDisposeUnmanaged();

		public abstract bool IsPrepared();

		public abstract bool ContinuePreparing();

		public abstract void AttachToPlayer(int playerId);

		public abstract bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop);

		public abstract bool UpdateMaterial(UnityEngine.Material material);

		public abstract void UpdateTextures();

		public abstract bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, UnityEngine.Shader userShader);

		public virtual void OnPlayerPause(bool pauseStatus, bool triggredFromApplciationPause) {}

		public virtual void OnPlayerStop() { }

		public virtual bool OnPlayerStopForSeek() { return false; }

		public virtual void OnPlayerStart() { }

		public virtual bool ShouldSkipDestroyOnStopForSeek() { return false; }

		public virtual bool HasRenderedNewFrame() { return true; }

		public virtual int GetDisplayedFrameNo() { return -1; }

		public static uint NextPowerOfTwo(uint x)
		{
			x = x - 1;
			x = x | (x >> 1);
			x = x | (x >> 2);
			x = x | (x >> 4);
			x = x | (x >> 8);
			x = x | (x >>16);
			return x + 1;
		}

		public static int NextPowerOfTwo(int x)
		{
			return (int)NextPowerOfTwo((uint)x);
		}

		public static int CeilingWith(int x, int ceilingValue)
		{
			return (x+ceilingValue-1) & -ceilingValue;
		}

		public static int Ceiling16(int x)
		{
			return (x+15)& -16;
		}

		public static int Ceiling32(int x)
		{
			return (x+31)& -32;
		}

		public static int Ceiling64(int x)
		{
			return (x+63)& -64;
		}

		public static int Ceiling256(int x)
		{
			return (x+255)& -256;
		}

		protected static void DisposeTextures(Texture[] textures)
		{
			if (textures == null) {
				return;
			}

			for (int i = 0; i < textures.Length; i++) {
				if (textures[i] != null) {
#if UNITY_EDITOR
					if (UnityEditor.EditorApplication.isPlaying == false) {
						Texture2D.DestroyImmediate(textures[i]);
					} else {
						Texture2D.Destroy(textures[i]);
					}
#else
					Texture2D.Destroy(textures[i]);
#endif
					textures[i] = null;
				}
			}
		}

		protected static void SetKeyword(Material material, string keyword, bool flag)
		{
			if (flag) {
				material.EnableKeyword(keyword);
			} else {
				material.DisableKeyword(keyword);
			}
		}

		#region DLL Import
		#if !CRIWARE_ENABLE_HEADLESS_MODE
		[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
		protected static extern bool CRIWAREDCA79991(
			int player_id,
			int num_textures,
			System.IntPtr[] tex_ptrs,
			[In, Out] FrameInfo frame_info,
            ref bool frame_drop // in -> Can drop a frame?, out -> Is Frame dropped?
		);

		[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
		protected static extern bool CRIWARE197CA6FD(
			int player_id,
			int num_textures,
			[In, Out] System.IntPtr[] tex_ptrs
		);

        [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
        protected static extern bool CRIWARE025F7B72(
            int player_id,
            int num_textures,
            [In, Out] System.IntPtr[] tex_ptrs
        );

        [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
        protected static extern bool CRIWARE83C2C2D1(
            int player_id,
            int num_textures,
            [In, Out] System.IntPtr[] tex_ptrs
        );

        [DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
        protected static extern sbyte CRIWARE6349A829(
            int player_id
        );
		#else
		protected static bool CRIWAREDCA79991(
			int player_id,
			int num_textures,
			System.IntPtr[] tex_ptrs,
			[In, Out] FrameInfo frame_info,
			ref bool frame_drop
		) { return true; }

		protected static bool CRIWARE197CA6FD(
			int player_id,
			int num_textures,
			[In, Out] System.IntPtr[] tex_ptrs
		) { return true; }

		protected static bool CRIWARE025F7B72(
			int player_id,
			int num_textures,
			[In, Out] System.IntPtr[] tex_ptrs
		) { return true; }

		protected static bool CRIWARE83C2C2D1(
			int player_id,
			int num_textures,
			[In, Out] System.IntPtr[] tex_ptrs
		) { return true; }

        protected static sbyte CRIWARE6349A829(
            int player_id
        ) { return 0; }
		#endif
		#endregion
    }




	public abstract class RendererResourceFactory : System.IDisposable
	{
		#region Static
		static private SortedList<int, RendererResourceFactory> factoryList = new SortedList<int, RendererResourceFactory>();

		static public void RegisterFactory(RendererResourceFactory factory, int priority)
		{
			factoryList.Add(priority, factory);
		}

		static public void DisposeAllFactories()
		{
			foreach (var factoryWithPriority in factoryList) {
				factoryWithPriority.Value.Dispose();
			}
			factoryList.Clear();
		}

		static public RendererResource DispatchAndCreate(int playerId, MovieInfo movieInfo, bool additive, UnityEngine.Shader userShader)
		{
			RendererResource    rendererResource    = null;

			foreach (var factoryWithPriority in factoryList) {
				rendererResource = factoryWithPriority.Value.CreateRendererResource(playerId, movieInfo, additive, userShader);
				if (rendererResource != null) {
					return rendererResource;
				}
			}

			UnityEngine.Debug.LogError("[CRIWARE] unsupported movie.");
			return null;
		}
		#endregion


		#region Instance
		private bool disposed = false;

		~RendererResourceFactory()
		{
			Dispose(false);
		}

		public void Dispose()
		{
			this.Dispose(true);
			System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (disposed) {
				return;
			}
			if (disposing) {
				OnDisposeManaged();
			}
			OnDisposeUnmanaged();
			disposed = true;
		}

		protected abstract void OnDisposeManaged();

		protected abstract void OnDisposeUnmanaged();

		public abstract RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, UnityEngine.Shader userShader);
		#endregion
	}




	[System.AttributeUsage(System.AttributeTargets.Class)]
	public class RendererResourceFactoryPriorityAttribute : System.Attribute
	{
		public readonly int priority;
		public RendererResourceFactoryPriorityAttribute(int priority)
		{
			this.priority = priority;
		}
	}




	public static partial class AutoResisterRendererResourceFactories
	{
		public static void InvokeAutoRegister()
		{
			var factoryTypes = typeof(AutoResisterRendererResourceFactories).GetNestedTypes(BindingFlags.Public);
			foreach (var factoryType in factoryTypes) {
#if !UNITY_EDITOR && (ENABLE_DOTNET || (UNITY_WINRT && !ENABLE_IL2CPP))
				if (!factoryType.GetTypeInfo().IsSubclassOf(typeof(RendererResourceFactory))) {
#else
				if (!factoryType.IsSubclassOf(typeof(RendererResourceFactory))) {
#endif
					UnityEngine.Debug.LogError("[CRIWARE] internal logic error. " + factoryType.Name + " is required to be a subclass of RendererResourceFactory.");
					continue;
				}
#if !UNITY_EDITOR && (ENABLE_DOTNET || (UNITY_WINRT && !ENABLE_IL2CPP))
				var priorityAttribute = (RendererResourceFactoryPriorityAttribute)CustomAttributeExtensions.GetCustomAttribute(
					factoryType.GetTypeInfo(),
					typeof(RendererResourceFactoryPriorityAttribute)
					);
#else
				var priorityAttribute = (RendererResourceFactoryPriorityAttribute)System.Attribute.GetCustomAttribute(
					factoryType,
					typeof(RendererResourceFactoryPriorityAttribute)
					);
#endif
				if (priorityAttribute == null) {
					UnityEngine.Debug.LogError("[CRIWARE] internal logic error. need priority attribute. (" + factoryType.Name + ")");
					continue;
				}
				RendererResourceFactory.RegisterFactory(
					(RendererResourceFactory)System.Activator.CreateInstance(factoryType),
					priorityAttribute.priority
					);
			}
		}
	}

#if CRIWARE_ENABLE_HEADLESS_MODE
	public static partial class AutoResisterRendererResourceFactories
	{
		[RendererResourceFactoryPriority(4000)]
		public class RendererResourceFactoryDummy : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, UnityEngine.Shader userShader)
			{
				return new RendererResourceDummy(playerId, movieInfo, additive, userShader);
			}
			protected override void OnDisposeManaged() { }
			protected override void OnDisposeUnmanaged() { }
		}
	}

	public class RendererResourceDummy : RendererResource
	{
		public RendererResourceDummy(int playerId, MovieInfo movieInfo, bool additive, UnityEngine.Shader userShader) { }
		protected override void OnDisposeManaged() { }
		protected override void OnDisposeUnmanaged() { }
		public override bool IsPrepared() { return true; }
		public override bool ContinuePreparing() { return true; }
		public override bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, UnityEngine.Shader userShader) { return true; }
		public override void SetApplyTargetAlpha(bool flag) { }
		public override void AttachToPlayer(int playerId) { }
		public override bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop) { return true; }
		public override bool UpdateMaterial(UnityEngine.Material material) { return true; }
		private void UpdateMovieTextureST(System.UInt32 dispWidth, System.UInt32 dispHeight) { }
		public override void UpdateTextures(){ }
	}
#endif
}

} //namespace CriWare
#else
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public abstract class RendererResource : global::System.IDisposable
	{
		private bool disposed;

		protected global::UnityEngine.Shader shader;

		protected global::UnityEngine.Material currentMaterial;

		protected bool hasAlpha;

		protected bool additive;

		protected bool applyTargetAlpha;

		protected bool ui;

		~RendererResource()
		{
			if (!disposed)
			{
				try
				{
					OnDisposeUnmanaged();
					disposed = true;
					return;
				}
				finally
				{
				}
			}
		}

		public void Dispose()
		{
			if (!disposed)
			{
				OnDisposeManaged();
				OnDisposeUnmanaged();
				disposed = true;
			}
			global::System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (!disposed)
			{
				if (disposing)
				{
					OnDisposeManaged();
				}
				OnDisposeUnmanaged();
				disposed = true;
			}
		}

		public int GetNumberOfFrameBeforeDestroy(int playerId)
		{
			return CRIWARE412BF0B2(playerId);
		}

		protected void SetupStaticMaterialProperties()
		{
			if (!(currentMaterial == null))
			{
				bool flag = additive;
				int value = (flag ? ((!hasAlpha) ? 1 : 10) : 10);
				if (currentMaterial.shader != shader)
				{
					currentMaterial.shader = shader;
				}
				currentMaterial.SetInt("_SrcBlendMode", flag ? 1 : 5);
				currentMaterial.SetInt("_DstBlendMode", value);
				currentMaterial.SetInt("_CullMode", (((!ui) ? 1 : 0) & 1) << 1);
				currentMaterial.SetInt("_ZWriteMode", (ui ? 1 : 0) ^ 1);
				SetKeyword(currentMaterial, "CRI_ALPHA_MOVIE", hasAlpha);
				SetKeyword(currentMaterial, "CRI_APPLY_TARGET_ALPHA", applyTargetAlpha);
				SetKeyword(currentMaterial, "CRI_LINEAR_COLORSPACE", global::UnityEngine.QualitySettings.activeColorSpace == global::UnityEngine.ColorSpace.Linear);
			}
		}

		private void GetBlendModes(out int srcBlendMode, out int dstBlendMode)
		{
			bool flag = additive;
			srcBlendMode = (flag ? 1 : 5);
			dstBlendMode = (flag ? ((!hasAlpha) ? 1 : 10) : 10);
		}

		public virtual void SetApplyTargetAlpha(bool flag)
		{
			applyTargetAlpha = flag;
			SetupStaticMaterialProperties();
		}

		public virtual void SetUiRenderMode(bool flag)
		{
			ui = flag;
			SetupStaticMaterialProperties();
		}

		protected abstract void OnDisposeManaged();

		protected abstract void OnDisposeUnmanaged();

		public abstract bool IsPrepared();

		public abstract bool ContinuePreparing();

		public abstract void AttachToPlayer(int playerId);

		public abstract bool UpdateFrame(int playerId, global::CriWare.CriMana.FrameInfo frameInfo, ref bool frameDrop);

		public abstract bool UpdateMaterial(global::UnityEngine.Material material);

		public abstract void UpdateTextures();

		public abstract bool IsSuitable(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader);

		public virtual void OnPlayerPause(bool pauseStatus, bool triggredFromApplciationPause)
		{
		}

		public virtual void OnPlayerStop()
		{
		}

		public virtual bool OnPlayerStopForSeek()
		{
			return false;
		}

		public virtual void OnPlayerStart()
		{
		}

		public virtual bool ShouldSkipDestroyOnStopForSeek()
		{
			return false;
		}

		public virtual bool HasRenderedNewFrame()
		{
			return true;
		}

		public virtual int GetDisplayedFrameNo()
		{
			return -1;
		}

		public static uint NextPowerOfTwo(uint x)
		{
			return (uint)((((int)x + -1) | (int)((uint)((int)x + -1) >> 1) | (int)((((uint)((int)x + -1) >> 2) | ((uint)((int)x + -1) >> 3)) & 0x3FFFFFFF) | (int)((((((uint)((int)x + -1) >> 4) | ((uint)((int)x + -1) >> 5)) & 0xFFFFFFF) | ((((uint)((int)x + -1) >> 6) | ((uint)((int)x + -1) >> 7)) & 0x3FFFFFF)) & 0xFFFFFFF) | (int)((((((((uint)((int)x + -1) >> 8) | ((uint)((int)x + -1) >> 9)) & 0xFFFFFF) | ((((uint)((int)x + -1) >> 10) | ((uint)((int)x + -1) >> 11)) & 0x3FFFFF)) & 0xFFFFFF) | ((((((uint)((int)x + -1) >> 12) | ((uint)((int)x + -1) >> 13)) & 0xFFFFF) | ((((uint)((int)x + -1) >> 14) | ((uint)((int)x + -1) >> 15)) & 0x3FFFF)) & 0xFFFFF)) & 0xFFFFFF) | (ushort)((ushort)((ushort)((ushort)((ushort)((uint)((int)x + -1) >> 16) | (ushort)((uint)((int)x + -1) >> 17)) | (ushort)((((uint)((int)x + -1) >> 18) | ((uint)((int)x + -1) >> 19)) & 0x3FFF)) | (ushort)((((((uint)((int)x + -1) >> 20) | ((uint)((int)x + -1) >> 21)) & 0xFFF) | ((((uint)((int)x + -1) >> 22) | ((uint)((int)x + -1) >> 23)) & 0x3FF)) & 0xFFF)) | (byte)((byte)((byte)((byte)((uint)((int)x + -1) >> 24) | (byte)((uint)((int)x + -1) >> 25)) | (byte)((((uint)((int)x + -1) >> 26) | ((uint)((int)x + -1) >> 27)) & 0x3F)) | (byte)((((((uint)((int)x + -1) >> 28) | ((uint)((int)x + -1) >> 29)) & 0xF) | ((((uint)((int)x + -1) >> 30) | ((uint)((int)x + -1) >> 31)) & 3)) & 0xF)))) + 1);
		}

		public static int NextPowerOfTwo(int x)
		{
			return ((x + -1) | (int)((uint)(x + -1) >> 1) | (int)((((uint)(x + -1) >> 2) | ((uint)(x + -1) >> 3)) & 0x3FFFFFFF) | (int)((((((uint)(x + -1) >> 4) | ((uint)(x + -1) >> 5)) & 0xFFFFFFF) | ((((uint)(x + -1) >> 6) | ((uint)(x + -1) >> 7)) & 0x3FFFFFF)) & 0xFFFFFFF) | (int)((((((((uint)(x + -1) >> 8) | ((uint)(x + -1) >> 9)) & 0xFFFFFF) | ((((uint)(x + -1) >> 10) | ((uint)(x + -1) >> 11)) & 0x3FFFFF)) & 0xFFFFFF) | ((((((uint)(x + -1) >> 12) | ((uint)(x + -1) >> 13)) & 0xFFFFF) | ((((uint)(x + -1) >> 14) | ((uint)(x + -1) >> 15)) & 0x3FFFF)) & 0xFFFFF)) & 0xFFFFFF) | (ushort)((ushort)((ushort)((ushort)((ushort)((uint)(x + -1) >> 16) | (ushort)((uint)(x + -1) >> 17)) | (ushort)((((uint)(x + -1) >> 18) | ((uint)(x + -1) >> 19)) & 0x3FFF)) | (ushort)((((((uint)(x + -1) >> 20) | ((uint)(x + -1) >> 21)) & 0xFFF) | ((((uint)(x + -1) >> 22) | ((uint)(x + -1) >> 23)) & 0x3FF)) & 0xFFF)) | (byte)((byte)((byte)((byte)((uint)(x + -1) >> 24) | (byte)((uint)(x + -1) >> 25)) | (byte)((((uint)(x + -1) >> 26) | ((uint)(x + -1) >> 27)) & 0x3F)) | (byte)((((((uint)(x + -1) >> 28) | ((uint)(x + -1) >> 29)) & 0xF) | ((((uint)(x + -1) >> 30) | ((uint)(x + -1) >> 31)) & 3)) & 0xF)))) + 1;
		}

		public static int CeilingWith(int x, int ceilingValue)
		{
			return (x + ceilingValue + -1) & (0 - ceilingValue);
		}

		public static int Ceiling16(int x)
		{
			return (int)((uint)(x + 15) >> 4 << 4);
		}

		public static int Ceiling32(int x)
		{
			return (int)((uint)(x + 31) >> 5 << 5);
		}

		public static int Ceiling64(int x)
		{
			return (int)((uint)(x + 63) >> 6 << 6);
		}

		public static int Ceiling256(int x)
		{
			return (int)((uint)(x + 255) >> 8 << 8);
		}

		protected static void DisposeTextures(global::UnityEngine.Texture[] textures)
		{
			if (textures == null || textures.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				if (textures[(nint)num] != null)
				{
					UnityEngine.Object.Destroy(textures[(nint)num]);
					textures[(nint)num] = null;
				}
				if (num + 1L >= textures.Length)
				{
					break;
				}
				num++;
			}
		}

		protected static void SetKeyword(global::UnityEngine.Material material, string keyword, bool flag)
		{
			if (flag)
			{
				material.EnableKeyword(keyword);
			}
			else
			{
				material.DisableKeyword(keyword);
			}
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		protected static extern bool CRIWARE9F502893(int player_id, int num_textures, global::System.IntPtr[] tex_ptrs, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] global::CriWare.CriMana.FrameInfo frame_info, ref bool frame_drop);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		protected static extern bool CRIWARE1A1436DD(int player_id, int num_textures, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] global::System.IntPtr[] tex_ptrs);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		protected static extern bool CRIWAREDEF25F94(int player_id, int num_textures, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] global::System.IntPtr[] tex_ptrs);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		protected static extern bool CRIWARE5F215F75(int player_id, int num_textures, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] global::System.IntPtr[] tex_ptrs);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		protected internal static extern sbyte CRIWARE412BF0B2(int player_id);
	}
}

#endif
