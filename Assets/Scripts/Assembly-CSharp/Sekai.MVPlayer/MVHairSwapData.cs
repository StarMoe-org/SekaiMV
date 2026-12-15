using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>How a fit went, for the adjustment panel and the log.</summary>
	public sealed class MVHairFitMetrics
	{
		public float WidthRatio = 1f;
		public float ForeheadDeltaMm;
		public float EyeDeltaMm;
		public float ClipBeforeMaxMm;
		public int ClipBeforeCount;
		public float ClipAfterMaxMm;
		public int ClipAfterCount;
		public int ClipExtraCount;
		public float ClipExtraMaxMm;
		public int EarSeamSnapped;
		public float EarSeamMaxMm = -1f;
		public bool EarSeamProjected;
		public int VertexCount;
		public int AccContactVerts;
		public string ColorModeLabel = string.Empty;
		public bool Fitted;
	}

	/// <summary>A skinned mesh copied out of Unity, in the mesh's own space.</summary>
	internal sealed class MVHairMesh
	{
		public string Name;
		public string[] Materials;
		public Vector3[] Vertices;
		/// <summary>Null when the mesh has none.</summary>
		public Vector2[] Uv;
		public int[][] Triangles;
		public Bounds Bounds;
		private BoneWeight[] weights;
		private bool[] headBones;

		/// <summary>Main thread. Null when the mesh is missing or scripts may not read it.</summary>
		public static MVHairMesh Read(SkinnedMeshRenderer renderer)
		{
			Mesh mesh = renderer != null ? renderer.sharedMesh : null;
			if (mesh == null || !mesh.isReadable || mesh.vertexCount == 0) return null;
			Material[] materials = renderer.sharedMaterials;
			Vector2[] uv = mesh.uv;
			var copy = new MVHairMesh
			{
				Name = renderer.name, Vertices = mesh.vertices, Bounds = mesh.bounds, weights = mesh.boneWeights,
				Uv = uv != null && uv.Length == mesh.vertexCount ? uv : null,
				Triangles = new int[mesh.subMeshCount][], Materials = new string[mesh.subMeshCount]
			};
			for (int s = 0; s < copy.Triangles.Length; s++)
			{
				copy.Triangles[s] = mesh.GetTriangles(s);
				copy.Materials[s] = s < materials.Length && materials[s] != null ? materials[s].name : string.Empty;
			}
			Transform[] bones = renderer.bones;
			copy.headBones = new bool[bones.Length];
			for (int i = 0; i < bones.Length; i++) copy.headBones[i] = bones[i] != null && (bones[i].name == "Head" || bones[i].name == "Neck");
			return copy;
		}

		public MVHairSwapFit.MaterialKind Kind(int submesh) => MVHairSwapFit.Classify(Materials[submesh], Name);

		/// <summary>How much each vertex follows the head rather than the hair's own bones; null when the mesh does not say.</summary>
		private float[] ReadHeadWeights()
		{
			if (weights == null || weights.Length != Vertices.Length || Array.IndexOf(headBones, true) < 0) return null;
			var result = new float[Vertices.Length];
			for (int i = 0; i < result.Length; i++)
			{
				BoneWeight w = weights[i];
				result[i] = Mathf.Clamp01(Weight(w.boneIndex0, w.weight0) + Weight(w.boneIndex1, w.weight1) + Weight(w.boneIndex2, w.weight2) + Weight(w.boneIndex3, w.weight3));
			}
			return result;
		}

		private float Weight(int bone, float weight) => (uint)bone < (uint)headBones.Length && headBones[bone] ? weight : 0f;

		public float[] HeadWeights()
		{
			float[] result = ReadHeadWeights();
			if (result != null) return result;
			result = new float[Vertices.Length];
			for (int i = 0; i < result.Length; i++) result[i] = 1f;
			return result;
		}

		/// <summary>For every vertex: x how much the tip protection holds it, y how much it belongs to the bangs.</summary>
		public Vector2[] Regions()
		{
			float[] head = ReadHeadWeights();
			var result = new Vector2[Vertices.Length];
			for (int i = 0; i < result.Length; i++) result[i] = MVHairSwapFit.RegionWeights(Vertices[i], head != null ? head[i] : 0f);
			return result;
		}
	}

	/// <summary>A texture's pixels (bottom row first) with the settings a replacement has to take over.</summary>
	internal sealed class MVHairPixels
	{
		public Color32[] Data;
		public int Width;
		public int Height;
		private string name;
		private TextureWrapMode wrap;
		private FilterMode filter;
		private int aniso;

		/// <summary>Main thread. The game's textures are not readable, so the graphics card draws a copy that is.</summary>
		public static MVHairPixels Read(Texture source)
		{
			if (source == null || source.width <= 0 || source.height <= 0) return null;
			RenderTexture before = RenderTexture.active;
			RenderTexture target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
			Texture2D copy = null;
			try
			{
				Graphics.Blit(source, target);
				RenderTexture.active = target;
				copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, mipChain: false, linear: false);
				copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0, false);
				return new MVHairPixels
				{
					Data = copy.GetPixels32(), Width = source.width, Height = source.height,
					name = source.name, wrap = source.wrapMode, filter = source.filterMode, aniso = source.anisoLevel
				};
			}
			finally
			{
				RenderTexture.active = before;
				RenderTexture.ReleaseTemporary(target);
				if (copy != null) UnityEngine.Object.DestroyImmediate(copy);
			}
		}

		public MVHairPixels With(Color32[] data, string suffix)
		{
			return new MVHairPixels { Data = data, Width = Width, Height = Height, name = name + suffix, wrap = wrap, filter = filter, aniso = aniso };
		}

		/// <summary>Main thread. Hands the pixels to the graphics card; they are gone from here afterwards.</summary>
		public Texture2D Upload()
		{
			var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, mipChain: true, linear: false)
			{
				name = name, wrapMode = wrap, filterMode = filter, anisoLevel = aniso
			};
			texture.SetPixels32(Data);
			texture.Apply(updateMipmaps: true, makeNoLongerReadable: true);
			Data = null;
			return texture;
		}
	}

	/// <summary>The colour and the shadow texture of a material; either may be missing.</summary>
	internal sealed class MVHairMaterial
	{
		public MVHairPixels Main;
		public MVHairPixels Shadow;
		public Texture2D MainTexture;
		public Texture2D ShadowTexture;
	}

	internal sealed class MVHairSubmesh
	{
		/// <summary>The submesh it was cut from, whose material it takes.</summary>
		public int Material;
		public bool Right;
		public int[] Triangles;
	}

	/// <summary>An accessory that stays on the hair: which hair vertices carry each of its own.</summary>
	internal sealed class MVHairAccessory
	{
		/// <summary>Its place among the donor prefab's skinned renderers.</summary>
		public int Renderer;
		public MVHairMesh Mesh;
		public int[] Samples;
		public float[] Weights;
	}

	/// <summary>Everything one hair swap is computed from, read on the main thread.</summary>
	internal sealed class MVHairSwapJob
	{
		public string Key;
		public MVHairSwapSpec Spec;
		public MVHairMesh Hair;
		public MVHairMesh DonorFace;
		public MVHairMesh TargetFace;
		public MVHairMesh TargetHair;
		/// <summary>The ornament that is taken off; its imprint is cleaned from the hair. Null when it stays.</summary>
		public MVHairMesh StrippedAccessory;
		public List<MVHairAccessory> Accessories = new List<MVHairAccessory>();
		/// <summary>One per material; null where nothing is read.</summary>
		public MVHairMaterial[] HairMaterials;
		public MVHairMaterial[] FaceMaterials;
		public MVHairMaterial TargetHairMaterial;
		public Color ShadowTint;

		/// <summary>Any thread.</summary>
		public MVHairSwapResult Compute()
		{
			var result = new MVHairSwapResult { Key = Key, Vertices = Hair.Vertices, Accessories = Accessories };
			result.Metrics.VertexCount = Hair.Vertices.Length;
			MVHairSwapFit.FaceAnatomy anatomy = MVHairSwapFit.ReadAnatomy(TargetFace);
			Vector3[] fitted = Hair.Vertices;
			if (Spec.autoFitHead)
			{
				result.Deltas = MVHairSwapFit.Fit(Hair, DonorFace, TargetFace, anatomy, Spec, result.Metrics);
				result.Pivot = MVHairSwapFit.FitAnchor;
				result.Metrics.Fitted = true;
				fitted = new Vector3[Hair.Vertices.Length];
				for (int i = 0; i < fitted.Length; i++) fitted[i] = Hair.Vertices[i] + result.Deltas[i];
			}
			else
			{
				result.Pivot = MVHairSwapFit.DefaultPivot(Hair.Vertices);
			}
			result.Regions = Hair.Regions();
			foreach (MVHairAccessory accessory in Accessories)
			{
				MVHairSwapFit.BindAccessory(accessory.Mesh.Vertices, Hair.Vertices, out accessory.Samples, out accessory.Weights);
			}
			if (HairMaterials != null) MVHairSwapDye.Hair(this, result);
			if (FaceMaterials != null) MVHairSwapDye.Forehead(this, result, anatomy, fitted);
			return result;
		}
	}

	/// <summary>
	/// A computed hair swap. The models that wear it share its textures, which are destroyed when the last of them and
	/// the preparation that made it have let go.
	/// </summary>
	internal sealed class MVHairSwapResult
	{
		public string Key;
		public readonly MVHairFitMetrics Metrics = new MVHairFitMetrics();
		public Vector3[] Vertices;
		/// <summary>Null when the hair keeps its own shape.</summary>
		public Vector3[] Deltas;
		public Vector2[] Regions;
		public Vector3 Pivot;
		public List<MVHairAccessory> Accessories;
		/// <summary>Null, or null entries, where a material keeps its textures.</summary>
		public MVHairMaterial[] Hair;
		public MVHairMaterial[] Face;
		/// <summary>For hair in two colours: the right half's textures and all submeshes cut in two.</summary>
		public MVHairMaterial HairRight;
		public MVHairSubmesh[] HairSplit;

		private readonly List<Texture2D> textures = new List<Texture2D>();
		private int users = 1;

		public MVHairSwapResult Share()
		{
			users++;
			return this;
		}

		public void Release()
		{
			if (--users > 0) return;
			foreach (Texture2D texture in textures)
			{
				if (texture != null) UnityEngine.Object.Destroy(texture);
			}
			textures.Clear();
		}

		/// <summary>Main thread. Turns the pixels into textures, one per step: a big one takes several milliseconds.</summary>
		public IEnumerable<bool> Upload()
		{
			var all = new List<MVHairMaterial>();
			if (Hair != null) all.AddRange(Hair);
			if (Face != null) all.AddRange(Face);
			all.Add(HairRight);
			foreach (MVHairMaterial material in all)
			{
				if (material == null) continue;
				if (material.Main?.Data != null)
				{
					textures.Add(material.MainTexture = material.Main.Upload());
					yield return true;
				}
				if (material.Shadow?.Data != null)
				{
					// Both halves of split hair may share one shadow texture.
					textures.Add(material.ShadowTexture = material.Shadow.Upload());
					yield return true;
				}
			}
			if (HairRight != null && HairRight.ShadowTexture == null) HairRight.ShadowTexture = Hair[0].ShadowTexture;
		}
	}
}
