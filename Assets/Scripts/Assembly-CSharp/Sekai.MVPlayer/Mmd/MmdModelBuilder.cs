using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UTJ;

namespace Sekai.MVPlayer.Mmd
{
	/// <summary>
	/// A PMX model turned into Unity objects: one transform per bone (rest rotation identity, as in MMD), one skinned mesh
	/// with a submesh per visible material and a blend shape per vertex or group morph, materials on the MMD toon shader,
	/// and the rigid bodies and joints as they are (see <see cref="MmdPhysics"/>).
	/// MMD space faces -Z; the model is turned half a turn about Y (x and z negated, no mirroring, so the winding stays) to
	/// face +Z like the game's characters.
	/// </summary>
	public sealed class MmdModel
	{
		public PmxModel pmx;
		public string folder;
		/// <summary>Metres per PMX unit.</summary>
		public float unit;
		public GameObject root;
		public Transform[] bones;
		public SkinnedMeshRenderer renderer;
		public MmdMesh shape;
		public Mesh mesh => shape.mesh;
		public Material[] materials;
		public MmdTextures textures;
		/// <summary>PMX morph index to blend shape index (-1 when the morph has no shape).</summary>
		public int[] morphShapes => shape.morphShapes;
		public MmdPhysics physics;
		public readonly List<string> problems = new List<string>();

		public Vector3 ToUnity(Vector3 mmd) => new Vector3(-mmd.x, mmd.y, -mmd.z) * unit;

		public Transform Bone(string name)
		{
			int i = pmx.FindBone(name);
			return i >= 0 ? bones[i] : null;
		}

		public void Destroy()
		{
			physics?.Dispose();
			if (root != null) UnityEngine.Object.Destroy(root);
			shape?.Release();
			if (materials != null)
			{
				foreach (Material m in materials)
				{
					if (m != null) UnityEngine.Object.Destroy(m);
				}
			}
			textures?.Release();
		}
	}

	/// <summary>
	/// The mesh of a model with its blend shapes, shared by all the stand-ins of a member (on stage, the doubles, in the
	/// cut-ins): making it takes most of the time a model needs. The weights of the shapes are the renderers' own.
	/// </summary>
	public sealed class MmdMesh
	{
		private static readonly List<MmdMesh> shared = new List<MmdMesh>();

		public readonly PmxModel pmx;
		public readonly float unit;
		public readonly Mesh mesh;
		public readonly int[] morphShapes;
		private int users = 1;

		public MmdMesh(PmxModel pmx, float unit, Mesh mesh, int[] morphShapes)
		{
			this.pmx = pmx;
			this.unit = unit;
			this.mesh = mesh;
			this.morphShapes = morphShapes;
			shared.Add(this);
		}

		/// <summary>The mesh of this model at this size when one is in use, else null; give back with <see cref="Release"/>.</summary>
		public static MmdMesh Acquire(PmxModel pmx, float unit)
		{
			MmdMesh found = shared.Find(m => m.pmx == pmx && m.unit == unit);
			if (found != null) found.users++;
			return found;
		}

		public void Release()
		{
			if (--users > 0) return;
			shared.Remove(this);
			if (mesh != null) UnityEngine.Object.Destroy(mesh);
		}
	}

	public static class MmdModelBuilder
	{
		/// <summary>MMD's light colour (154/255): the material colour is saturate(diffuse × light + ambient).</summary>
		private const float MmdLight = 0.604f;

		/// <summary>How much darker the shadow side is than the toon ramp alone says. MMD models paint most of their
		/// shading into the textures and keep the ramps near white; the game's shadow textures are darker.</summary>
		public const float ShadowDepth = 0.82f;

		private static Shader shader;

		public static Shader Shader => shader != null ? shader : (shader = Resources.Load<Shader>("resekai/mmd-toon"));

		/// <param name="unit">Metres per PMX unit (MMD's own scale is 0.08).</param>
		/// <param name="maxTexture">Textures larger than this are halved until they fit.</param>
		public static MmdModel Build(PmxModel pmx, string folder, float unit, int layer, int maxTexture)
		{
			if (Shader == null) throw new InvalidOperationException("缺少 MMD 着色器（resekai/mmd-toon）");
			var model = new MmdModel { pmx = pmx, folder = folder, unit = unit };
			model.root = new GameObject("MMD " + (string.IsNullOrEmpty(pmx.name) ? Path.GetFileName(folder) : pmx.name));
			model.root.SetActive(false);
			model.root.layer = layer;
			BuildBones(model, layer);
			model.textures = MmdTextures.Acquire(folder, maxTexture);
			BuildMesh(model, layer);
			model.problems.AddRange(model.textures.Problems);
			return model;
		}

		private static void BuildBones(MmdModel model, int layer)
		{
			PmxModel pmx = model.pmx;
			int count = pmx.bones.Length;
			model.bones = new Transform[count];
			for (int i = 0; i < count; i++)
			{
				var go = new GameObject(pmx.bones[i].name) { layer = layer };
				model.bones[i] = go.transform;
			}
			for (int i = 0; i < count; i++)
			{
				int parent = pmx.bones[i].parent;
				bool loops = false;
				for (int p = parent, guard = 0; p >= 0 && guard <= count; p = pmx.bones[p].parent, guard++)
				{
					if (p == i || guard == count)
					{
						loops = true;
						break;
					}
				}
				model.bones[i].SetParent(parent >= 0 && !loops ? model.bones[parent] : model.root.transform, false);
			}
			for (int i = 0; i < count; i++)
			{
				model.bones[i].position = model.ToUnity(pmx.bones[i].position);
				model.bones[i].rotation = Quaternion.identity;
			}
		}

		private static void BuildMesh(MmdModel model, int layer)
		{
			PmxModel pmx = model.pmx;
			// Materials whose colour alpha is 0 are switched off in the model (alternative parts shown by a material
			// morph); they are left out.
			var visible = new List<int>();
			var starts = new List<int>();
			int start = 0;
			for (int m = 0; m < pmx.materials.Length; m++)
			{
				PmxModel.Material mat = pmx.materials[m];
				if (mat.diffuse.a > 0.001f && mat.indexCount > 0)
				{
					visible.Add(m);
					starts.Add(start);
				}
				start += mat.indexCount;
			}

			HashSet<int> face = FaceMaterials(pmx);
			var materials = new List<Material>();
			for (int s = 0; s < visible.Count; s++) materials.Add(BuildMaterial(model, pmx.materials[visible[s]], s, visible.Count, face.Contains(visible[s])));
			// The see-through texels once more, on the same triangles, after everything solid.
			var parts = new List<int>();
			for (int s = 0; s < visible.Count; s++) parts.Add(s);
			for (int s = 0; s < visible.Count; s++)
			{
				if (materials[s].GetFloat(Part) < 0.5f) continue;
				parts.Add(s);
				materials.Add(new Material(materials[s]) { name = materials[s].name + " (see-through)", renderQueue = SeeThroughQueue + s });
				materials[materials.Count - 1].SetFloat(Part, 2f);
			}

			model.shape = MmdMesh.Acquire(pmx, model.unit);
			if (model.shape == null)
			{
				Mesh made = BuildVertices(model);
				made.subMeshCount = parts.Count;
				for (int i = 0; i < parts.Count; i++)
				{
					made.SetIndices(pmx.indices, starts[parts[i]], pmx.materials[visible[parts[i]]].indexCount, MeshTopology.Triangles, i, false);
				}
				made.RecalculateBounds();
				model.shape = new MmdMesh(pmx, model.unit, made, AddBlendShapes(model, made, pmx.positions.Length));
			}

			var go = new GameObject("Mesh") { layer = layer };
			go.transform.SetParent(model.root.transform, false);
			SkinnedMeshRenderer smr = go.AddComponent<SkinnedMeshRenderer>();
			smr.sharedMesh = model.mesh;
			smr.bones = model.bones;
			smr.sharedMaterials = materials.ToArray();
			smr.quality = SkinQuality.Bone4;
			smr.shadowCastingMode = ShadowCastingMode.Off;
			smr.receiveShadows = false;
			smr.lightProbeUsage = LightProbeUsage.Off;
			smr.reflectionProbeUsage = ReflectionProbeUsage.Off;
			smr.skinnedMotionVectors = false;
			// Bounds around the centre bone, wide enough for the arms and legs in any dance pose.
			Transform center = model.Bone("センター") ?? model.Bone("下半身") ?? model.root.transform;
			smr.rootBone = center;
			Bounds b = model.mesh.bounds;
			float reach = Mathf.Max(b.size.x, b.size.y, b.size.z);
			smr.localBounds = new Bounds(b.center - center.position, new Vector3(reach, reach, reach) * 1.6f);
			smr.updateWhenOffscreen = false;
			model.renderer = smr;
			model.materials = smr.sharedMaterials;
		}

		private static Mesh BuildVertices(MmdModel model)
		{
			PmxModel pmx = model.pmx;
			int vertexCount = pmx.positions.Length;
			var positions = new Vector3[vertexCount];
			var normals = new Vector3[vertexCount];
			var uvs = new Vector2[vertexCount];
			// Vertex colour R is the outline width factor, as in the game's characters.
			var colors = new Color[vertexCount];
			for (int i = 0; i < vertexCount; i++)
			{
				colors[i] = new Color(Mathf.Max(0f, pmx.edgeScales[i]), 1f, 1f, 1f);
				positions[i] = model.ToUnity(pmx.positions[i]);
				Vector3 n = pmx.normals[i];
				normals[i] = new Vector3(-n.x, n.y, -n.z).normalized;
				uvs[i] = new Vector2(pmx.uvs[i].x, 1f - pmx.uvs[i].y);
			}
			var mesh = new Mesh { name = pmx.name, indexFormat = vertexCount > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
			mesh.SetVertices(positions);
			mesh.SetNormals(normals);
			mesh.SetUVs(0, uvs);
			mesh.SetColors(colors);
			mesh.boneWeights = pmx.weights;
			var bindposes = new Matrix4x4[pmx.bones.Length];
			for (int i = 0; i < bindposes.Length; i++) bindposes[i] = Matrix4x4.Translate(-model.ToUnity(pmx.bones[i].position));
			mesh.bindposes = bindposes;
			return mesh;
		}

		/// <summary>Returns for each morph its blend shape (<see cref="MmdModel.morphShapes"/>).</summary>
		private static int[] AddBlendShapes(MmdModel model, Mesh mesh, int vertexCount)
		{
			PmxModel pmx = model.pmx;
			var morphShapes = new int[pmx.morphs.Length];
			var delta = new Vector3[vertexCount];
			var touched = new List<int>();
			var used = new HashSet<string>();
			int shapes = 0;
			for (int i = 0; i < pmx.morphs.Length; i++)
			{
				morphShapes[i] = -1;
				PmxModel.Morph morph = pmx.morphs[i];
				touched.Clear();
				if (morph.kind == 1)
				{
					AddVertexMorph(model, morph, 1f, delta, touched);
				}
				else if (morph.kind == 0 && morph.morphs != null)
				{
					for (int k = 0; k < morph.morphs.Length; k++)
					{
						int child = morph.morphs[k];
						if (child >= 0 && child < pmx.morphs.Length && pmx.morphs[child].kind == 1) AddVertexMorph(model, pmx.morphs[child], morph.weights[k], delta, touched);
					}
				}
				if (touched.Count == 0) continue;
				string name = string.IsNullOrEmpty(morph.name) ? "morph" + i : morph.name;
				while (!used.Add(name)) name += "_";
				mesh.AddBlendShapeFrame(name, 100f, delta, null, null);
				morphShapes[i] = shapes++;
				foreach (int v in touched) delta[v] = Vector3.zero;
			}
			return morphShapes;
		}

		private static void AddVertexMorph(MmdModel model, PmxModel.Morph morph, float weight, Vector3[] delta, List<int> touched)
		{
			for (int k = 0; k < morph.vertices.Length; k++)
			{
				int v = morph.vertices[k];
				if (v < 0 || v >= delta.Length) continue;
				if (delta[v] == Vector3.zero) touched.Add(v);
				delta[v] += model.ToUnity(morph.offsets[k]) * weight;
			}
		}

		/// <summary>The materials the blink and mouth morphs move: the face. The game's faces carry a shadow bias in their
		/// value texture that keeps the hard-edged toon shadow off them.</summary>
		private static HashSet<int> FaceMaterials(PmxModel pmx)
		{
			var moved = new HashSet<int>();
			foreach (string name in new[] { "まばたき", "笑い", "あ", "い", "う", "お" })
			{
				int i = pmx.FindMorph(name);
				if (i >= 0 && pmx.morphs[i].vertices != null) moved.UnionWith(pmx.morphs[i].vertices);
			}
			var face = new HashSet<int>();
			int start = 0;
			for (int m = 0; m < pmx.materials.Length; m++)
			{
				int end = start + pmx.materials[m].indexCount;
				for (int k = start; k < end; k++)
				{
					if (!moved.Contains(pmx.indices[k])) continue;
					face.Add(m);
					break;
				}
				start = end;
			}
			return face;
		}

		private const string Part = "_Part";

		/// <summary>Just after the stage's transparent things (3000).</summary>
		private const int SeeThroughQueue = 3001;

		private static Material BuildMaterial(MmdModel model, PmxModel.Material m, int order, int count, bool face)
		{
			PmxModel pmx = model.pmx;
			var mat = new Material(Shader) { name = m.name };
			MmdTextures.Entry texture = m.texture >= 0 && m.texture < pmx.textures.Length ? model.textures.Get(pmx.textures[m.texture]) : null;
			mat.SetTexture("_MainTex", texture?.texture != null ? (Texture)texture.texture : Texture2D.whiteTexture);
			var color = new Color(
				Mathf.Clamp01(m.diffuse.r * MmdLight + m.ambient.r),
				Mathf.Clamp01(m.diffuse.g * MmdLight + m.ambient.g),
				Mathf.Clamp01(m.diffuse.b * MmdLight + m.ambient.b),
				Mathf.Clamp01(m.diffuse.a));
			mat.SetColor("_Diffuse", color);
			mat.SetFloat("_ShadowBias", face ? 0.5f : 0f);
			mat.SetColor("_ToonShadow", ToonShadow(model, m) * ShadowDepth);
			bool blend = (texture != null && texture.hasAlpha) || m.diffuse.a < 0.999f;
			mat.SetFloat("_SrcBlend", (float)(blend ? BlendMode.SrcAlpha : BlendMode.One));
			mat.SetFloat("_DstBlend", (float)(blend ? BlendMode.OneMinusSrcAlpha : BlendMode.Zero));
			mat.SetFloat("_Cull", (float)(m.DoubleSided ? CullMode.Off : CullMode.Back));
			// MMD's edge (輪郭): drawn like the game's outline, only where the model asks for it.
			bool edge = m.Edge && m.edgeSize > 0.001f && m.edgeColor.a > 0.001f;
			mat.SetColor("_EdgeColor", m.edgeColor);
			mat.SetFloat("_EdgeSize", edge ? m.edgeSize : 0f);
			mat.SetShaderPassEnabled("SekaiOutline", edge);
			mat.SetFloat(Part, blend ? 1f : 0f);
			// MMD draws materials in file order: one queue each keeps that order. The game's characters are at 2450; 2500 is
			// the last opaque queue, so models with more than fifty materials start earlier.
			mat.renderQueue = Mathf.Min(2450, 2500 - count) + order;
			return mat;
		}

		/// <summary>The dark end of the material's toon ramp: MMD multiplies the colour by the ramp at 0.5 − N·L / 2, so
		/// the bottom row of the image is full shadow.</summary>
		private static Color ToonShadow(MmdModel model, PmxModel.Material m)
		{
			var grey = new Color(0.8f, 0.8f, 0.8f, 1f);
			if (m.sharedToon) return m.toon == 9 ? Color.white : grey;
			if (m.toon < 0 || m.toon >= model.pmx.textures.Length) return grey;
			MmdTextures.Entry toon = model.textures.Get(model.pmx.textures[m.toon], readable: true);
			if (toon?.texture == null || !toon.texture.isReadable) return grey;
			// Unity's row 0 is the image's bottom row.
			Color c = toon.texture.GetPixel(0, 0);
			c.a = 1f;
			return c;
		}
	}
}
