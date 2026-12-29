using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Sekai.MVPlayer.Mmd
{
	/// <summary>
	/// A PMX 2.0 / 2.1 model as stored in the file (MMD units and axes: 1 unit = 8 cm, the model faces -Z). Only what the
	/// stand-in needs is kept: soft bodies (2.1) and display frames are skipped, SDEF and QDEF skin as BDEF2 and BDEF4.
	/// </summary>
	public sealed class PmxModel
	{
		public sealed class Material
		{
			public string name;
			public Color diffuse;
			public Color specular;
			public float specularPower;
			public Color ambient;
			public byte flags;
			public Color edgeColor;
			public float edgeSize;
			public int texture = -1;
			public int sphere = -1;
			public byte sphereMode;
			/// <summary>-1: none, 0..9: MMD's shared toon01..toon10 (see <see cref="sharedToon"/>), else a texture.</summary>
			public int toon = -1;
			public bool sharedToon;
			public int indexCount;

			public bool DoubleSided => (flags & 0x01) != 0;
			public bool Edge => (flags & 0x10) != 0;
		}

		public sealed class Bone
		{
			public string name;
			public string nameEn;
			public Vector3 position;
			public int parent = -1;
			public int layer;
			public ushort flags;
			public int tailBone = -1;
			public Vector3 tailOffset;
			public int appendParent = -1;
			public float appendRate;
			public int ikTarget = -1;
			public int ikLoops;
			/// <summary>Most a link turns per pass, radians.</summary>
			public float ikStep;
			public IkLink[] ikLinks;

			public bool TailIsBone => (flags & 0x0001) != 0;
			public bool AppendRotate => (flags & 0x0100) != 0;
			public bool AppendMove => (flags & 0x0200) != 0;
			public bool AppendLocal => (flags & 0x0080) != 0;
			public bool IsIk => (flags & 0x0020) != 0;
			public bool AfterPhysics => (flags & 0x1000) != 0;
		}

		public struct IkLink
		{
			public int bone;
			public bool limited;
			/// <summary>Turn limits about the model's axes, radians.</summary>
			public Vector3 min, max;
		}

		public sealed class Morph
		{
			public string name;
			public string nameEn;
			public byte panel;
			public byte kind;
			/// <summary>Vertex morphs: the vertices and their offsets.</summary>
			public int[] vertices;
			public Vector3[] offsets;
			/// <summary>Group morphs: the morphs and their weights.</summary>
			public int[] morphs;
			public float[] weights;
		}

		public sealed class RigidBody
		{
			public string name;
			public int bone = -1;
			public byte group;
			public ushort mask;
			/// <summary>0 sphere, 1 box, 2 capsule.</summary>
			public byte shape;
			public Vector3 size;
			public Vector3 position;
			public Vector3 rotation;
			public float mass;
			public float linearDamping;
			public float angularDamping;
			public float restitution;
			public float friction;
			/// <summary>0 follows its bone, 1 physics, 2 physics with the bone's position.</summary>
			public byte mode;
		}

		public sealed class Joint
		{
			public string name;
			public int bodyA = -1;
			public int bodyB = -1;
			public Vector3 position;
			public Vector3 rotation;
			public Vector3 moveMin, moveMax, rotateMin, rotateMax;
			public Vector3 moveSpring, rotateSpring;
		}

		public float version;
		public string name;
		public string nameEn;
		public string comment;

		public Vector3[] positions;
		public Vector3[] normals;
		public Vector2[] uvs;
		public BoneWeight[] weights;
		/// <summary>Per-vertex outline width factor (PMX "edge scale", normally 1).</summary>
		public float[] edgeScales;
		public int[] indices;
		public string[] textures;
		public Material[] materials;
		public Bone[] bones;
		public Morph[] morphs;
		public RigidBody[] bodies;
		public Joint[] joints;

		public int FindBone(string boneName)
		{
			for (int i = 0; i < bones.Length; i++)
			{
				if (bones[i].name == boneName) return i;
			}
			return -1;
		}

		public int FindMorph(string morphName)
		{
			for (int i = 0; i < morphs.Length; i++)
			{
				if (morphs[i].name == morphName) return i;
			}
			return -1;
		}

		public static PmxModel Load(string path) => Read(File.ReadAllBytes(path));

		public static PmxModel Read(byte[] data)
		{
			var r = new Reader(data);
			if (Encoding.ASCII.GetString(r.Bytes(4)) != "PMX ") throw new InvalidDataException("不是 PMX 文件（PMD 请先用 PMXEditor 转成 PMX）");
			var m = new PmxModel { version = r.Float() };
			int globals = r.Byte();
			byte[] g = r.Bytes(globals);
			if (globals < 8) throw new InvalidDataException("PMX 文件头不完整");
			r.utf8 = g[0] == 1;
			int extraUv = g[1];
			int vertexIndex = g[2], textureIndex = g[3], materialIndex = g[4], boneIndex = g[5], morphIndex = g[6], bodyIndex = g[7];
			m.name = r.Text();
			m.nameEn = r.Text();
			m.comment = r.Text();
			r.Text();

			int vertexCount = r.Int();
			m.positions = new Vector3[vertexCount];
			m.normals = new Vector3[vertexCount];
			m.uvs = new Vector2[vertexCount];
			m.weights = new BoneWeight[vertexCount];
			m.edgeScales = new float[vertexCount];
			for (int i = 0; i < vertexCount; i++)
			{
				m.positions[i] = r.Vector3();
				m.normals[i] = r.Vector3();
				m.uvs[i] = new Vector2(r.Float(), r.Float());
				r.Skip(16 * extraUv);
				var w = new BoneWeight();
				byte deform = r.Byte();
				switch (deform)
				{
					case 0:
						w.boneIndex0 = r.Index(boneIndex);
						w.weight0 = 1f;
						break;
					case 1:
					case 3:
						w.boneIndex0 = r.Index(boneIndex);
						w.boneIndex1 = r.Index(boneIndex);
						w.weight0 = r.Float();
						w.weight1 = 1f - w.weight0;
						break;
					case 2:
					case 4:
						w.boneIndex0 = r.Index(boneIndex);
						w.boneIndex1 = r.Index(boneIndex);
						w.boneIndex2 = r.Index(boneIndex);
						w.boneIndex3 = r.Index(boneIndex);
						w.weight0 = r.Float();
						w.weight1 = r.Float();
						w.weight2 = r.Float();
						w.weight3 = r.Float();
						break;
					default:
						throw new InvalidDataException($"第 {i} 个顶点的蒙皮类型不认识");
				}
				// SDEF's C, R0, R1 (the skin falls back to BDEF2).
				if (deform == 3) r.Skip(36);
				m.weights[i] = Normalize(w);
				m.edgeScales[i] = r.Float();
			}

			int indexCount = r.Int();
			m.indices = new int[indexCount];
			for (int i = 0; i < indexCount; i++) m.indices[i] = r.VertexIndex(vertexIndex);

			m.textures = new string[r.Int()];
			for (int i = 0; i < m.textures.Length; i++) m.textures[i] = r.Text();

			m.materials = new Material[r.Int()];
			for (int i = 0; i < m.materials.Length; i++)
			{
				var mat = new Material { name = r.Text() };
				r.Text();
				mat.diffuse = r.Color4();
				mat.specular = r.Color3();
				mat.specularPower = r.Float();
				mat.ambient = r.Color3();
				mat.flags = r.Byte();
				mat.edgeColor = r.Color4();
				mat.edgeSize = r.Float();
				mat.texture = r.Index(textureIndex);
				mat.sphere = r.Index(textureIndex);
				mat.sphereMode = r.Byte();
				mat.sharedToon = r.Byte() != 0;
				mat.toon = mat.sharedToon ? r.Byte() : r.Index(textureIndex);
				r.Text();
				mat.indexCount = r.Int();
				m.materials[i] = mat;
			}

			m.bones = new Bone[r.Int()];
			for (int i = 0; i < m.bones.Length; i++)
			{
				var b = new Bone { name = r.Text(), nameEn = r.Text(), position = r.Vector3(), parent = r.Index(boneIndex), layer = r.Int(), flags = r.UShort() };
				if (b.TailIsBone) b.tailBone = r.Index(boneIndex);
				else b.tailOffset = r.Vector3();
				if ((b.flags & 0x0300) != 0)
				{
					b.appendParent = r.Index(boneIndex);
					b.appendRate = r.Float();
				}
				if ((b.flags & 0x0400) != 0) r.Skip(12);
				if ((b.flags & 0x0800) != 0) r.Skip(24);
				if ((b.flags & 0x2000) != 0) r.Skip(4);
				if (b.IsIk)
				{
					b.ikTarget = r.Index(boneIndex);
					b.ikLoops = r.Int();
					b.ikStep = r.Float();
					b.ikLinks = new IkLink[r.Int()];
					for (int k = 0; k < b.ikLinks.Length; k++)
					{
						var link = new IkLink { bone = r.Index(boneIndex), limited = r.Byte() != 0 };
						if (link.limited)
						{
							link.min = r.Vector3();
							link.max = r.Vector3();
						}
						b.ikLinks[k] = link;
					}
				}
				m.bones[i] = b;
			}

			m.morphs = new Morph[r.Int()];
			for (int i = 0; i < m.morphs.Length; i++)
			{
				var morph = new Morph { name = r.Text(), nameEn = r.Text(), panel = r.Byte(), kind = r.Byte() };
				int count = r.Int();
				switch (morph.kind)
				{
					case 0:
					case 9:
						morph.morphs = new int[count];
						morph.weights = new float[count];
						for (int k = 0; k < count; k++)
						{
							morph.morphs[k] = r.Index(morphIndex);
							morph.weights[k] = r.Float();
						}
						break;
					case 1:
						morph.vertices = new int[count];
						morph.offsets = new Vector3[count];
						for (int k = 0; k < count; k++)
						{
							morph.vertices[k] = r.VertexIndex(vertexIndex);
							morph.offsets[k] = r.Vector3();
						}
						break;
					case 2:
						r.Skip(count * (boneIndex + 28));
						break;
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
						r.Skip(count * (vertexIndex + 16));
						break;
					case 8:
						r.Skip(count * (materialIndex + 113));
						break;
					case 10:
						r.Skip(count * (bodyIndex + 25));
						break;
					default:
						throw new InvalidDataException($"表情 {morph.name} 的类型 {morph.kind} 不认识");
				}
				m.morphs[i] = morph;
			}

			int frames = r.Int();
			for (int i = 0; i < frames; i++)
			{
				r.Text();
				r.Text();
				r.Byte();
				int count = r.Int();
				for (int k = 0; k < count; k++) r.Skip(r.Byte() == 0 ? boneIndex : morphIndex);
			}

			m.bodies = new RigidBody[r.Int()];
			for (int i = 0; i < m.bodies.Length; i++)
			{
				var b = new RigidBody { name = r.Text() };
				r.Text();
				b.bone = r.Index(boneIndex);
				b.group = r.Byte();
				b.mask = r.UShort();
				b.shape = r.Byte();
				b.size = r.Vector3();
				b.position = r.Vector3();
				b.rotation = r.Vector3();
				b.mass = r.Float();
				b.linearDamping = r.Float();
				b.angularDamping = r.Float();
				b.restitution = r.Float();
				b.friction = r.Float();
				b.mode = r.Byte();
				m.bodies[i] = b;
			}

			m.joints = new Joint[r.Int()];
			for (int i = 0; i < m.joints.Length; i++)
			{
				var j = new Joint { name = r.Text() };
				r.Text();
				r.Byte();
				j.bodyA = r.Index(bodyIndex);
				j.bodyB = r.Index(bodyIndex);
				j.position = r.Vector3();
				j.rotation = r.Vector3();
				j.moveMin = r.Vector3();
				j.moveMax = r.Vector3();
				j.rotateMin = r.Vector3();
				j.rotateMax = r.Vector3();
				j.moveSpring = r.Vector3();
				j.rotateSpring = r.Vector3();
				m.joints[i] = j;
			}
			m.Validate();
			return m;
		}

		private static BoneWeight Normalize(BoneWeight w)
		{
			if (w.boneIndex0 < 0) w.weight0 = 0f;
			if (w.boneIndex1 < 0) w.weight1 = 0f;
			if (w.boneIndex2 < 0) w.weight2 = 0f;
			if (w.boneIndex3 < 0) w.weight3 = 0f;
			w.boneIndex0 = Mathf.Max(0, w.boneIndex0);
			w.boneIndex1 = Mathf.Max(0, w.boneIndex1);
			w.boneIndex2 = Mathf.Max(0, w.boneIndex2);
			w.boneIndex3 = Mathf.Max(0, w.boneIndex3);
			float sum = w.weight0 + w.weight1 + w.weight2 + w.weight3;
			if (sum <= 1e-6f) return new BoneWeight { boneIndex0 = w.boneIndex0, weight0 = 1f };
			// Largest first: a lower skin-weights quality setting keeps the first ones.
			int[] bone = { w.boneIndex0, w.boneIndex1, w.boneIndex2, w.boneIndex3 };
			float[] weight = { w.weight0 / sum, w.weight1 / sum, w.weight2 / sum, w.weight3 / sum };
			for (int a = 1; a < 4; a++)
			{
				for (int b = a; b > 0 && weight[b] > weight[b - 1]; b--)
				{
					(weight[b], weight[b - 1]) = (weight[b - 1], weight[b]);
					(bone[b], bone[b - 1]) = (bone[b - 1], bone[b]);
				}
			}
			return new BoneWeight
			{
				boneIndex0 = bone[0], weight0 = weight[0], boneIndex1 = bone[1], weight1 = weight[1],
				boneIndex2 = bone[2], weight2 = weight[2], boneIndex3 = bone[3], weight3 = weight[3]
			};
		}

		/// <summary>Indices past the end of their tables (broken exports) would crash the mesh build later.</summary>
		private void Validate()
		{
			int boneCount = bones.Length;
			for (int i = 0; i < weights.Length; i++)
			{
				BoneWeight w = weights[i];
				if (w.boneIndex0 >= boneCount || w.boneIndex1 >= boneCount || w.boneIndex2 >= boneCount || w.boneIndex3 >= boneCount)
				{
					throw new InvalidDataException($"第 {i} 个顶点绑定了不存在的骨骼");
				}
			}
			foreach (int index in indices)
			{
				if (index < 0 || index >= positions.Length) throw new InvalidDataException("面引用了不存在的顶点");
			}
			int total = 0;
			foreach (Material mat in materials) total += mat.indexCount;
			if (total > indices.Length) throw new InvalidDataException("材质的面数加起来超过了模型的面数");
			for (int i = 0; i < boneCount; i++)
			{
				if (bones[i].parent >= boneCount) bones[i].parent = -1;
				if (bones[i].appendParent >= boneCount) bones[i].appendParent = -1;
			}
		}

		private sealed class Reader
		{
			private readonly byte[] data;
			private int position;
			public bool utf8;

			public Reader(byte[] data)
			{
				this.data = data;
			}

			private void Need(int count)
			{
				if (count < 0 || position + count > data.Length) throw new InvalidDataException("PMX 文件不完整（提前结束）");
			}

			public void Skip(int count)
			{
				Need(count);
				position += count;
			}

			public byte[] Bytes(int count)
			{
				Need(count);
				var b = new byte[count];
				Buffer.BlockCopy(data, position, b, 0, count);
				position += count;
				return b;
			}

			public byte Byte()
			{
				Need(1);
				return data[position++];
			}

			public ushort UShort()
			{
				Need(2);
				ushort v = BitConverter.ToUInt16(data, position);
				position += 2;
				return v;
			}

			public int Int()
			{
				Need(4);
				int v = BitConverter.ToInt32(data, position);
				position += 4;
				return v;
			}

			public float Float()
			{
				Need(4);
				float v = BitConverter.ToSingle(data, position);
				position += 4;
				return v;
			}

			public Vector3 Vector3() => new Vector3(Float(), Float(), Float());

			public Color Color3() => new Color(Float(), Float(), Float(), 1f);

			public Color Color4() => new Color(Float(), Float(), Float(), Float());

			public string Text()
			{
				int length = Int();
				Need(length);
				string s = (utf8 ? Encoding.UTF8 : Encoding.Unicode).GetString(data, position, length);
				position += length;
				return s;
			}

			/// <summary>Bone, texture, material, morph and body indices: signed, -1 = none.</summary>
			public int Index(int size)
			{
				switch (size)
				{
					case 1:
						return (sbyte)Byte();
					case 2:
						Need(2);
						short s = BitConverter.ToInt16(data, position);
						position += 2;
						return s;
					default:
						return Int();
				}
			}

			/// <summary>Vertex indices are unsigned at 1 and 2 bytes.</summary>
			public int VertexIndex(int size)
			{
				switch (size)
				{
					case 1:
						return Byte();
					case 2:
						return UShort();
					default:
						return Int();
				}
			}
		}
	}
}
