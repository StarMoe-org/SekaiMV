using System;
using ReSekai.Decompiler;
using Unity.Mathematics;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class ExtraBone : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Transform referenceBone;

		[global::UnityEngine.SerializeField]
		public global::Unity.Mathematics.math.RotationOrder rotationOrder;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		public float coefficient;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Vector3 defaultEulerAngles;

		[global::UnityEngine.SerializeField]
		public bool axisX;

		[global::UnityEngine.SerializeField]
		public bool axisY;

		[global::UnityEngine.SerializeField]
		public bool axisZ;

		private global::UnityEngine.Quaternion defaultRotation;

		private void Start()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				if (!(referenceBone == null))
				{
					Initialize();
					return;
				}
				global::UnityEngine.Debug.LogError("Reference Boneが指定されていません");
				enabled = false;
			}
			Initialize();
		}

		private void Initialize()
		{
			float x = defaultEulerAngles.x;
			float y = defaultEulerAngles.y;
			float z = defaultEulerAngles.z;
			defaultRotation = global::UnityEngine.Quaternion.Euler(x, y, z);
		}

		private void LateUpdate()
		{
			global::UnityEngine.Vector3 vector = referenceBone.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			bool flag = axisX;
			bool flag2 = axisY;
			float num = coefficient;
			bool flag3 = axisZ;
			global::Unity.Mathematics.float3 float5 = new global::UnityEngine.Vector3
			{
				x = (flag ? vector2.x : 0f) * -(((!(num > 0f)) ? 0f : 1f) - ((!(num < 0f)) ? 0f : 1f)),
				y = (flag2 ? vector2.y : 0f) * -(((!(num > 0f)) ? 0f : 1f) - ((!(num < 0f)) ? 0f : 1f)),
				z = (flag3 ? vector2.z : 0f) * -(((!(num > 0f)) ? 0f : 1f) - ((!(num < 0f)) ? 0f : 1f))
			};
			global::UnityEngine.Quaternion b = ConvertEulerToQuaternion(rotationOrder: rotationOrder, euler: new global::Unity.Mathematics.float3
			{
				x = float5.x * ((float)3.141592653589793 / 180f),
				y = float5.y * ((float)3.141592653589793 / 180f),
				z = float5.z * ((float)3.141592653589793 / 180f)
			});
			transform.localRotation = global::UnityEngine.Quaternion.Lerp(defaultRotation, b, global::System.Math.Abs(coefficient));
		}

		private (global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3) EulerToRotationMatrix(global::Unity.Mathematics.float3 euler)
		{
			double num = global::ReSekai.Decompiler.NativeImports.cos(euler.x);
			double num2 = global::ReSekai.Decompiler.NativeImports.sin(euler.x);
			double num3 = global::ReSekai.Decompiler.NativeImports.cos(euler.y);
			double num4 = global::ReSekai.Decompiler.NativeImports.sin(euler.y);
			double num5 = global::ReSekai.Decompiler.NativeImports.cos(euler.z);
			double num6 = global::ReSekai.Decompiler.NativeImports.sin(euler.z);
			(global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3) result = default;
			result = (new global::Unity.Mathematics.float3x3
			{
				c0 = 
				{
					x = 1f
				},
				c1 = 
				{
					y = (float)num,
					z = (float)num2
				},
				c2 = 
				{
					y = -(float)num2,
					z = (float)num
				}
			}, new global::Unity.Mathematics.float3x3
			{
				c0 = 
				{
					x = (float)num3,
					z = -(float)num4
				},
				c1 = 
				{
					y = 1f
				},
				c2 = 
				{
					x = (float)num4,
					z = (float)num3
				}
			}, new global::Unity.Mathematics.float3x3
			{
				c0 = 
				{
					x = (float)num5,
					y = (float)num6
				},
				c1 = 
				{
					x = -(float)num6,
					y = (float)num5
				},
				c2 = 
				{
					z = 1f
				}
			});
			return result;
		}

		/// <summary>
		/// The rotation of euler angles (radians) with the axes applied in <paramref name="rotationOrder"/>'s order, read left to
		/// right as matrix products ((first × second) × third); a value outside the enum is taken as ZXY. Rewritten from the
		/// decompiled form, where each order's products were expanded element by element (IL2CPP spent over ten minutes on the
		/// C++ of that one method); checked bit for bit against it on all orders (a NaN result may differ in its sign bit only).
		/// </summary>
		private global::UnityEngine.Quaternion ConvertEulerToQuaternion(global::Unity.Mathematics.float3 euler, global::Unity.Mathematics.math.RotationOrder rotationOrder)
		{
			(global::Unity.Mathematics.float3x3 x, global::Unity.Mathematics.float3x3 y, global::Unity.Mathematics.float3x3 z) = EulerToRotationMatrix(euler);
			switch (rotationOrder)
			{
				case global::Unity.Mathematics.math.RotationOrder.XYZ: return QuaternionFromMatrix(Mul(Mul(x, y), z));
				case global::Unity.Mathematics.math.RotationOrder.XZY: return QuaternionFromMatrix(Mul(Mul(x, z), y));
				case global::Unity.Mathematics.math.RotationOrder.YXZ: return QuaternionFromMatrix(Mul(Mul(y, x), z));
				case global::Unity.Mathematics.math.RotationOrder.YZX: return QuaternionFromMatrix(Mul(Mul(y, z), x));
				case global::Unity.Mathematics.math.RotationOrder.ZYX: return QuaternionFromMatrix(Mul(Mul(z, y), x));
				default: return QuaternionFromMatrix(Mul(Mul(z, x), y));
			}
		}

		/// <summary>math.mul: each column of the product is a.c0 * b.x + a.c1 * b.y + a.c2 * b.z, summed left to right.</summary>
		private static global::Unity.Mathematics.float3x3 Mul(global::Unity.Mathematics.float3x3 a, global::Unity.Mathematics.float3x3 b)
		{
			return new global::Unity.Mathematics.float3x3 { c0 = Mul(a, b.c0), c1 = Mul(a, b.c1), c2 = Mul(a, b.c2) };
		}

		private static global::Unity.Mathematics.float3 Mul(global::Unity.Mathematics.float3x3 a, global::Unity.Mathematics.float3 b)
		{
			return new global::Unity.Mathematics.float3
			{
				x = a.c0.x * b.x + a.c1.x * b.y + a.c2.x * b.z,
				y = a.c0.y * b.x + a.c1.y * b.y + a.c2.y * b.z,
				z = a.c0.z * b.x + a.c1.z * b.y + a.c2.z * b.z
			};
		}

		/// <summary>
		/// Each component from the diagonal, its sign from the matching off-diagonal pair. Rewritten from the decompiled form
		/// (the clamp below was inlined twice per component); checked bit for bit against it (a NaN result may differ in its sign
		/// bit only).
		/// </summary>
		public static global::Unity.Mathematics.quaternion QuaternionFromMatrix(global::Unity.Mathematics.float3x3 m)
		{
			float x = HalfRoot(m.c0.x + 1f - m.c1.y - m.c2.z);
			float y = HalfRoot(1f - m.c0.x + m.c1.y - m.c2.z);
			float z = HalfRoot(1f - m.c0.x - m.c1.y + m.c2.z);
			float w = HalfRoot(m.c0.x + 1f + m.c1.y + m.c2.z);
			global::Unity.Mathematics.quaternion result = default;
			result.value.x = (m.c2.y - m.c1.z) * x >= 0f ? x : -x;
			result.value.y = y * (m.c0.z - m.c2.x) >= 0f ? y : -y;
			result.value.z = z * (m.c1.x - m.c0.y) >= 0f ? z : -z;
			result.value.w = w;
			return result;
		}

		/// <summary>sqrt(max(v, 0)) / 2, the max as the game's build has it: 0 and -0 give +0, a NaN stays NaN (quieted).</summary>
		private static float HalfRoot(float v)
		{
			int bits = global::System.BitConverter.SingleToInt32Bits(v);
			float clamped = v == 0f ? 0f : (bits & 0x7FFFFFFF) > 0x7F800000 ? global::System.BitConverter.Int32BitsToSingle(bits | 0x400000) : v > 0f ? v : 0f;
			return (float)global::System.Math.Sqrt(clamped) * 0.5f;
		}
	}
}
