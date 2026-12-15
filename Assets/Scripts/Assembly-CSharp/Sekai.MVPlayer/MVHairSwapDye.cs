using System;
using System.Collections.Generic;
using UnityEngine;
using static Sekai.MVPlayer.MVHairSwapFit;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The colours of a hair swap: the donor hair's textures in the target's hair colour, and the target's forehead with
	/// the shadow of the new bangs instead of the old ones. Pixel arrays in and out, so it runs on a worker thread:
	/// nothing here may touch a Unity object.
	/// </summary>
	internal static class MVHairSwapDye
	{
		private struct OKLab
		{
			public float L;
			public float A;
			public float B;

			public OKLab(float l, float a, float b)
			{
				L = l;
				A = a;
				B = b;
			}

			public static OKLab Lerp(OKLab x, OKLab y, float t)
			{
				return new OKLab(
					x.L + (y.L - x.L) * t,
					x.A + (y.A - x.A) * t,
					x.B + (y.B - x.B) * t);
			}

			public static float Distance(OKLab x, OKLab y)
			{
				float dl = x.L - y.L;
				float da = x.A - y.A;
				float db = x.B - y.B;
				return Mathf.Sqrt(dl * dl + da * da + db * db);
			}
		}

		private struct HairAnchors
		{
			public OKLab Dark;
			public OKLab Base;
			public OKLab Hi;
			public bool Valid;
		}

		private sealed class SpatialHairProfile
		{
			public HairAnchors Global;
			public bool IsSplitLR;
			public HairAnchors NegX;
			public HairAnchors PosX;
			public bool IsGradientY;
			public readonly float[] BandCenters = { 0.08f, 0.30f, 0.52f, 0.74f, 0.92f };
			public readonly OKLab[] BandDeltas = new OKLab[5];
			public readonly float[] BandBaseL = new float[5];
		}

		private enum ForceTargetSide
		{
			None,
			NegX,
			PosX
		}

		private static readonly float[] LinearOfByte = MakeLinearTable();

		/// <summary>A donor hair texture, read once; the two sides of a split are both made from it.</summary>
		private sealed class HairSource
		{
			public MVHairPixels Pixels;
			/// <summary>Pixels the hair's UVs cover, with a small margin: only these are recoloured.</summary>
			public bool[] Apply;
			/// <summary>Set where <see cref="Apply"/> is.</summary>
			public OKLab[] Lab;
			public float[] XMap;
			public float[] TyMap;
			public SpatialHairProfile Profile;
			public int ContactVertices;
		}

		// ==================================================================
		// Hair
		// ==================================================================

		public static bool IsNeeded(MVHairSwapSpec spec, bool hasTargetHair, bool hasStrippedAccessory)
		{
			return hasStrippedAccessory || HasManualColour(spec) || (hasTargetHair && spec.matchTargetColor && spec.colorBlend > 0.001f);
		}

		private static bool HasManualColour(MVHairSwapSpec spec)
		{
			return Mathf.Abs(spec.hueShift) > 0.001f || Mathf.Abs(spec.satScale - 1f) > 0.005f || Mathf.Abs(spec.valOffset) > 0.002f;
		}

		/// <summary>
		/// Recolours the donor hair's textures. A target whose left and right hair differ gets two sets of textures, and the
		/// hair's triangles are split into a left and a right half to use them.
		/// </summary>
		public static void Hair(MVHairSwapJob job, MVHairSwapResult result)
		{
			MVHairSwapSpec spec = job.Spec;
			SpatialHairProfile targetMain = null, targetShadow = null;
			if (spec.matchTargetColor && spec.colorBlend > 0.001f && job.TargetHairMaterial?.Main != null)
			{
				targetMain = ReadProfile(job.TargetHairMaterial.Main, job.TargetHair);
				targetShadow = job.TargetHairMaterial.Shadow != null ? ReadProfile(job.TargetHairMaterial.Shadow, job.TargetHair) : null;
				if (targetShadow == null || !targetShadow.Global.Valid) targetShadow = targetMain;
			}
			bool split = targetMain != null && targetMain.Global.Valid && targetMain.IsSplitLR && spec.spatialWeight > 0.05f;

			result.Hair = new MVHairMaterial[job.HairMaterials.Length];
			for (int i = 0; i < job.HairMaterials.Length; i++)
			{
				MVHairMaterial source = job.HairMaterials[i];
				if (source?.Main == null) continue;
				var output = result.Hair[i] = new MVHairMaterial();
				bool both = split && i == 0;
				var right = both ? new MVHairMaterial() : null;

				HairSource main = ReadSource(source.Main, job.Hair, job.StrippedAccessory);
				if (main != null)
				{
					output.Main = Recolour(main, targetMain, both ? ForceTargetSide.NegX : ForceTargetSide.None, spec);
					if (both) right.Main = Recolour(main, targetMain, ForceTargetSide.PosX, spec);
					if (i == 0)
					{
						result.Metrics.AccContactVerts = main.ContactVertices;
						result.Metrics.ColorModeLabel = Describe(main, targetMain, spec);
					}
				}
				HairSource shadow = source.Shadow != null ? ReadSource(source.Shadow, job.Hair, job.StrippedAccessory) : null;
				if (shadow != null)
				{
					bool bothShadow = both && targetShadow.IsSplitLR;
					output.Shadow = Recolour(shadow, targetShadow, bothShadow ? ForceTargetSide.NegX : ForceTargetSide.None, spec);
					if (bothShadow) right.Shadow = Recolour(shadow, targetShadow, ForceTargetSide.PosX, spec);
				}
				if (both && right.Main != null)
				{
					right.Shadow ??= output.Shadow;
					result.HairRight = right;
					SplitTriangles(job.Hair, result);
				}
			}
		}

		/// <summary>The first submesh in a left and a right half, by the side its triangles' centres are on; the others whole.</summary>
		private static void SplitTriangles(MVHairMesh hair, MVHairSwapResult result)
		{
			var left = new List<int>();
			var right = new List<int>();
			int[] tris = hair.Triangles[0];
			for (int i = 0; i + 2 < tris.Length; i += 3)
			{
				float x = (hair.Vertices[tris[i]].x + hair.Vertices[tris[i + 1]].x + hair.Vertices[tris[i + 2]].x) * (1f / 3f);
				List<int> side = x < 0f ? left : right;
				side.Add(tris[i]);
				side.Add(tris[i + 1]);
				side.Add(tris[i + 2]);
			}
			var parts = new List<MVHairSubmesh> { new MVHairSubmesh { Triangles = left.ToArray() }, new MVHairSubmesh { Right = true, Triangles = right.ToArray() } };
			for (int s = 1; s < hair.Triangles.Length; s++) parts.Add(new MVHairSubmesh { Material = s, Triangles = hair.Triangles[s] });
			result.HairSplit = parts.ToArray();
		}

		private static string Describe(HairSource source, SpatialHairProfile target, MVHairSwapSpec spec)
		{
			if (target == null || !target.Global.Valid || !source.Profile.Global.Valid) return HasManualColour(spec) ? "原发色，已微调" : "原发色";
			return target.IsSplitLR ? "左右两色" : target.IsGradientY ? "从发根到发尾渐变" : "单色";
		}

		private static HairSource ReadSource(MVHairPixels pixels, MVHairMesh hair, MVHairMesh stripped)
		{
			int w = pixels.Width, h = pixels.Height;
			ExtractHairRegionMasks(pixels.Data, w, h, hair, out bool[] sample, out bool[] apply, out int count);
			if (count < 32) return null;
			RasterizeHairSpatialMaps(hair, w, h, out float[] xMap, out float[] tyMap);
			var source = new HairSource
			{
				Pixels = pixels, Apply = apply, XMap = xMap, TyMap = tyMap,
				Profile = AnalyzeSpatialProfile(pixels.Data, w, h, sample, hair, xMap, tyMap), Lab = new OKLab[w * h]
			};
			for (int i = 0; i < source.Lab.Length; i++)
			{
				if (apply[i]) source.Lab[i] = ToLab(pixels.Data[i]);
			}
			if (stripped != null && source.Profile.Global.Valid)
			{
				source.ContactVertices = CleanupAccContactShadowInPlace(source.Lab, w, h, hair, stripped, source.Profile.Global.Base.L);
			}
			return source;
		}

		private static SpatialHairProfile ReadProfile(MVHairPixels pixels, MVHairMesh hair)
		{
			int w = pixels.Width, h = pixels.Height;
			ExtractHairRegionMasks(pixels.Data, w, h, hair, out bool[] sample, out _, out int count);
			if (count < 32) return new SpatialHairProfile();
			RasterizeHairSpatialMaps(hair, w, h, out float[] xMap, out float[] tyMap);
			return AnalyzeSpatialProfile(pixels.Data, w, h, sample, hair, xMap, tyMap);
		}

		/// <summary>
		/// Moves the hair's shades (dark, middle, highlight) onto the target's, keeping the strands' contrast. Null when the
		/// texture stays as it is.
		/// </summary>
		private static MVHairPixels Recolour(HairSource source, SpatialHairProfile profT, ForceTargetSide forceTargetSide, MVHairSwapSpec spec)
		{
			SpatialHairProfile profS = source.Profile;
			float[] srcXMap = source.XMap;
			float[] srcTyMap = source.TyMap;
			bool doTransfer = profT != null && profT.Global.Valid && profS.Global.Valid;
			float blend = Mathf.Clamp01(spec.colorBlend);
			float hueRad = spec.hueShift * (Mathf.PI * 2f);
			float hueCos = Mathf.Cos(hueRad);
			float hueSin = Mathf.Sin(hueRad);
			float satScale = Mathf.Clamp(spec.satScale, 0.25f, 2.0f);
			float valOffset = Mathf.Clamp(spec.valOffset, -0.35f, 0.35f);
			bool hasManual = Mathf.Abs(hueRad) > 1e-4f || Mathf.Abs(satScale - 1f) > 1e-3f || Mathf.Abs(valOffset) > 1e-3f;

			if (!doTransfer && !hasManual && source.ContactVertices == 0) return null;

			float sp = Mathf.Clamp(spec.spatialWeight, 0f, 1.5f);
			float kSp = Mathf.Min(1f, sp);
			float srcChroma = doTransfer ? Mathf.Sqrt(profS.Global.Base.A * profS.Global.Base.A + profS.Global.Base.B * profS.Global.Base.B) : 0f;
			float tgtChroma = doTransfer ? Mathf.Sqrt(profT.Global.Base.A * profT.Global.Base.A + profT.Global.Base.B * profT.Global.Base.B) : 0f;
			float resScale = doTransfer ? Mathf.Min(0.16f, 0.16f * (tgtChroma + 0.015f) / (srcChroma + 0.04f)) : 0f;

			bool useSourceSplit = doTransfer && profS.IsSplitLR && srcXMap != null;
			bool useSourceGradNorm = doTransfer && !useSourceSplit && profS.IsGradientY && srcTyMap != null && !profT.IsGradientY;
			bool useTargetForceSide = doTransfer && forceTargetSide != ForceTargetSide.None && profT.IsSplitLR && sp > 0.01f;
			bool useTargetSplitMap = doTransfer && !useTargetForceSide && profT.IsSplitLR && srcXMap != null && sp > 0.01f;
			bool useTargetGrad = doTransfer && profT.IsGradientY && srcTyMap != null && sp > 0.01f;

			HairAnchors forcedTargetAnc = default;
			if (useTargetForceSide)
			{
				HairAnchors sideAnc = forceTargetSide == ForceTargetSide.NegX ? profT.NegX : profT.PosX;
				forcedTargetAnc = new HairAnchors
				{
					Dark = OKLab.Lerp(profT.Global.Dark, sideAnc.Dark, kSp),
					Base = OKLab.Lerp(profT.Global.Base, sideAnc.Base, kSp),
					Hi = OKLab.Lerp(profT.Global.Hi, sideAnc.Hi, kSp),
					Valid = true
				};
			}

			Color32[] srcPixels = source.Pixels.Data;
			OKLab[] srcLab = source.Lab;
			bool[] applyMask = source.Apply;
			int total = srcPixels.Length;
			var dstPixels = new Color32[total];
			for (int i = 0; i < total; i++)
			{
				Color32 c = srcPixels[i];
				if (!applyMask[i] || c.a == 0)
				{
					dstPixels[i] = c;
					continue;
				}

				OKLab lab = srcLab[i];
				OKLab outLab = lab;

				if (doTransfer)
				{
					OKLab sDark = profS.Global.Dark;
					OKLab sBase = profS.Global.Base;
					OKLab sHi = profS.Global.Hi;

					if (useSourceSplit)
					{
						float wxS = SmoothStep(-0.012f, 0.012f, srcXMap[i]);
						sDark = OKLab.Lerp(profS.NegX.Dark, profS.PosX.Dark, wxS);
						sBase = OKLab.Lerp(profS.NegX.Base, profS.PosX.Base, wxS);
						sHi = OKLab.Lerp(profS.NegX.Hi, profS.PosX.Hi, wxS);
					}
					else if (useSourceGradNorm)
					{
						float sBandL = Interp5(srcTyMap[i], profS.BandCenters, profS.BandBaseL);
						float deltaSL = Mathf.Clamp(sBandL - profS.Global.Base.L, -0.10f, 0.10f) * 0.65f;
						sBase.L = Mathf.Clamp(sBase.L + deltaSL, 0.08f, 0.94f);
					}

					OKLab tDark, tBase, tHi;
					if (useTargetForceSide)
					{
						tDark = forcedTargetAnc.Dark;
						tBase = forcedTargetAnc.Base;
						tHi = forcedTargetAnc.Hi;
					}
					else if (useTargetSplitMap)
					{
						float wxT = SmoothStep(-0.012f, 0.012f, srcXMap[i]);
						OKLab spDark = OKLab.Lerp(profT.NegX.Dark, profT.PosX.Dark, wxT);
						OKLab spBase = OKLab.Lerp(profT.NegX.Base, profT.PosX.Base, wxT);
						OKLab spHi = OKLab.Lerp(profT.NegX.Hi, profT.PosX.Hi, wxT);
						tDark = OKLab.Lerp(profT.Global.Dark, spDark, kSp);
						tBase = OKLab.Lerp(profT.Global.Base, spBase, kSp);
						tHi = OKLab.Lerp(profT.Global.Hi, spHi, kSp);
					}
					else
					{
						tDark = profT.Global.Dark;
						tBase = profT.Global.Base;
						tHi = profT.Global.Hi;
					}

					if (useTargetGrad)
					{
						OKLab gs = Interp5Lab(srcTyMap[i], profT.BandCenters, profT.BandDeltas, sp);
						tBase = new OKLab(tBase.L + gs.L, tBase.A + gs.A, tBase.B + gs.B);
						tDark = new OKLab(tDark.L + gs.L * 0.80f, tDark.A + gs.A * 0.90f, tDark.B + gs.B * 0.90f);
						tHi = new OKLab(tHi.L + gs.L * 0.55f, tHi.A + gs.A * 0.70f, tHi.B + gs.B * 0.70f);
					}

					float newL, refA, refB, srcRefA, srcRefB;
					if (lab.L <= sBase.L)
					{
						float tLo = Mathf.Clamp((lab.L - sBase.L) / Mathf.Max(sBase.L - sDark.L, 0.04f), -1.6f, 0f);
						float wd = Mathf.Clamp01(-tLo);
						newL = tBase.L + tLo * Mathf.Max(tBase.L - tDark.L, 0.015f);
						refA = tBase.A + wd * (tDark.A - tBase.A);
						refB = tBase.B + wd * (tDark.B - tBase.B);
						srcRefA = sBase.A + wd * (sDark.A - sBase.A);
						srcRefB = sBase.B + wd * (sDark.B - sBase.B);
					}
					else
					{
						float tHiC = Mathf.Clamp((lab.L - sBase.L) / Mathf.Max(sHi.L - sBase.L, 0.04f), 0f, 1.5f);
						float wh = Mathf.Clamp01(tHiC);
						newL = tBase.L + tHiC * Mathf.Max(tHi.L - tBase.L, 0.015f);
						refA = tBase.A + wh * (tHi.A - tBase.A);
						refB = tBase.B + wh * (tHi.B - tBase.B);
						srcRefA = sBase.A + wh * (sHi.A - sBase.A);
						srcRefB = sBase.B + wh * (sHi.B - sBase.B);
					}

					float newA = refA + (lab.A - srcRefA) * resScale;
					float newB = refB + (lab.B - srcRefB) * resScale;
					outLab = new OKLab(Mathf.Clamp(newL, 0.02f, 0.99f), newA, newB);

					if (blend < 0.999f)
					{
						outLab = OKLab.Lerp(lab, outLab, blend);
					}
				}

				if (hasManual)
				{
					float aRot = (outLab.A * hueCos - outLab.B * hueSin) * satScale;
					float bRot = (outLab.A * hueSin + outLab.B * hueCos) * satScale;
					outLab = new OKLab(Mathf.Clamp(outLab.L + valOffset, 0.01f, 0.995f), aRot, bRot);
				}

				OKLabToSrgb(outLab, out float or_, out float og, out float ob);
				dstPixels[i] = new Color32(
					(byte)Mathf.Clamp(Mathf.RoundToInt(or_ * 255f), 0, 255),
					(byte)Mathf.Clamp(Mathf.RoundToInt(og * 255f), 0, 255),
					(byte)Mathf.Clamp(Mathf.RoundToInt(ob * 255f), 0, 255),
					c.a);
			}
			return source.Pixels.With(dstPixels, forceTargetSide == ForceTargetSide.PosX ? "_MVDyedRight" : "_MVDyed");
		}

		// ==================================================================
		// Forehead
		// ==================================================================

		private const int ProjSize = 256;
		private const float ProjMinX = -0.075f, ProjMaxX = 0.075f;
		private const float InvProjX = 1f / (ProjMaxX - ProjMinX);

		/// <summary>The target's skin, once for all its textures.</summary>
		private sealed class Skin
		{
			public FaceAnatomy Anatomy;
			public Vector3[] Vertices;
			public Vector2[] Uv;
			public int[] Triangles;
			/// <summary>Just below the brows, where no hair casts a shadow: the skin's own colour.</summary>
			public List<int> CleanVerts;
			/// <summary>Where the new bangs shade the face, seen from the front; null when no new shadow is wanted.</summary>
			public float[] Bangs;
			public float ProjMinY;
			public float InvProjY;
		}

		/// <summary>Cleans the old bangs' shadow off the forehead and, unless only that is wanted, paints the new ones'.</summary>
		public static void Forehead(MVHairSwapJob job, MVHairSwapResult result, FaceAnatomy anatomy, Vector3[] fitted)
		{
			string mode = job.Spec.EffectiveForeheadMode;
			MVHairMesh face = job.TargetFace;
			if (mode == MVHairSwapSpec.ForeheadRaw || face.Uv == null) return;
			var tris = new List<int>();
			for (int s = 0; s < face.Triangles.Length; s++)
			{
				if (face.Kind(s) == MaterialKind.Face) tris.AddRange(face.Triangles[s]);
			}
			if (tris.Count < 3) return;
			var skin = new Skin
			{
				Anatomy = anatomy, Vertices = face.Vertices, Uv = face.Uv, Triangles = tris.ToArray(), CleanVerts = new List<int>(),
				ProjMinY = anatomy.EyeY - 0.006f
			};
			skin.InvProjY = 1f / Mathf.Max(anatomy.YMax + 0.025f - skin.ProjMinY, 1e-4f);
			foreach (int vi in new HashSet<int>(skin.Triangles))
			{
				Vector3 p = skin.Vertices[vi];
				if (p.y >= anatomy.BrowY - 0.014f && p.y <= anatomy.BrowY - 0.001f && Mathf.Abs(p.x) <= 0.018f && p.z >= 0.035f) skin.CleanVerts.Add(vi);
			}
			if (mode == MVHairSwapSpec.ForeheadRebake) skin.Bangs = ProjectBangs(job.Hair, fitted, anatomy, skin.ProjMinY, skin.InvProjY);

			result.Face = new MVHairMaterial[job.FaceMaterials.Length];
			for (int i = 0; i < job.FaceMaterials.Length; i++)
			{
				MVHairMaterial source = job.FaceMaterials[i];
				if (source == null) continue;
				result.Face[i] = new MVHairMaterial
				{
					Main = source.Main != null ? PaintForehead(source.Main, skin, job.ShadowTint) : null,
					Shadow = source.Shadow != null ? PaintForehead(source.Shadow, skin, job.ShadowTint) : null
				};
			}
		}

		private static float[] ProjectBangs(MVHairMesh hair, Vector3[] fitted, FaceAnatomy anat, float yMinP, float invYSpan)
		{
			const float shiftX = 0.0018f;
			const float shiftY = -0.0050f;
			var map = new float[ProjSize * ProjSize];

			for (int s = 0; s < hair.Triangles.Length; s++)
			{
				int[] hTris = hair.Triangles[s];
				for (int i = 0; i + 2 < hTris.Length; i += 3)
				{
					int i0 = hTris[i], i1 = hTris[i + 1], i2 = hTris[i + 2];
					float zMean = (fitted[i0].z + fitted[i1].z + fitted[i2].z) * (1f / 3f);
					float yMean = (fitted[i0].y + fitted[i1].y + fitted[i2].y) * (1f / 3f);
					if (zMean < 0.018f || yMean < anat.EyeY - 0.005f) continue;

					float x0 = (fitted[i0].x + shiftX - ProjMinX) * InvProjX * ProjSize;
					float y0 = (fitted[i0].y + shiftY - yMinP) * invYSpan * ProjSize;
					float x1 = (fitted[i1].x + shiftX - ProjMinX) * InvProjX * ProjSize;
					float y1 = (fitted[i1].y + shiftY - yMinP) * invYSpan * ProjSize;
					float x2 = (fitted[i2].x + shiftX - ProjMinX) * InvProjX * ProjSize;
					float y2 = (fitted[i2].y + shiftY - yMinP) * invYSpan * ProjSize;
					RasterizeTriangleMax(map, ProjSize, ProjSize, x0, y0, x1, y1, x2, y2, 1f);
				}
			}
			GaussianBlurFloat(map, ProjSize, ProjSize, 5.5f);
			return map;
		}

		private static MVHairPixels PaintForehead(MVHairPixels source, Skin skin, Color skinShadowColor)
		{
			Color32[] pixels = source.Data;
			int w = source.Width, h = source.Height;

			// 1. Sample clean skin color just below eyebrows (or fallback to bottom-left skin region).
			float cleanR, cleanG, cleanB;
			if (skin.CleanVerts.Count >= 4)
			{
				var rs = new List<float>(skin.CleanVerts.Count);
				var gs = new List<float>(skin.CleanVerts.Count);
				var bs = new List<float>(skin.CleanVerts.Count);
				var lumas = new float[skin.CleanVerts.Count];
				var rawColors = new Vector3[skin.CleanVerts.Count];

				for (int i = 0; i < skin.CleanVerts.Count; i++)
				{
					int vi = skin.CleanVerts[i];
					int px = Mathf.Clamp(Mathf.FloorToInt(Wrap01(skin.Uv[vi].x) * w), 0, w - 1);
					int py = Mathf.Clamp(Mathf.FloorToInt(Wrap01(skin.Uv[vi].y) * h), 0, h - 1);
					Color32 c = pixels[py * w + px];
					rawColors[i] = new Vector3(c.r, c.g, c.b);
					lumas[i] = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
				}
				float p55 = Percentile(lumas, 55f);
				for (int i = 0; i < skin.CleanVerts.Count; i++)
				{
					if (lumas[i] >= p55)
					{
						rs.Add(rawColors[i].x);
						gs.Add(rawColors[i].y);
						bs.Add(rawColors[i].z);
					}
				}
				if (rs.Count == 0)
				{
					for (int i = 0; i < skin.CleanVerts.Count; i++)
					{
						rs.Add(rawColors[i].x);
						gs.Add(rawColors[i].y);
						bs.Add(rawColors[i].z);
					}
				}
				cleanR = MedianList(rs);
				cleanG = MedianList(gs);
				cleanB = MedianList(bs);
			}
			else
			{
				// Bottom-up equivalent of PIL top-down rows [0.76h..0.84h], cols [0.20w..0.30w].
				int y0 = Mathf.Clamp((int)(0.16f * h), 0, h - 1);
				int y1 = Mathf.Clamp((int)(0.24f * h), y0 + 1, h);
				int x0 = Mathf.Clamp((int)(0.20f * w), 0, w - 1);
				int x1 = Mathf.Clamp((int)(0.30f * w), x0 + 1, w);
				var rs = new List<float>((y1 - y0) * (x1 - x0));
				var gs = new List<float>(rs.Capacity);
				var bs = new List<float>(rs.Capacity);
				for (int py = y0; py < y1; py++)
				{
					for (int px = x0; px < x1; px++)
					{
						Color32 c = pixels[py * w + px];
						rs.Add(c.r);
						gs.Add(c.g);
						bs.Add(c.b);
					}
				}
				cleanR = rs.Count > 0 ? MedianList(rs) : 245f;
				cleanG = gs.Count > 0 ? MedianList(gs) : 225f;
				cleanB = bs.Count > 0 ? MedianList(bs) : 215f;
			}

			// 2. Rasterize forehead mask in UV space (yMean > browY + 1.5mm && zMean >= -0.005).
			var wMap = new float[w * h];
			for (int i = 0; i + 2 < skin.Triangles.Length; i += 3)
			{
				int i0 = skin.Triangles[i], i1 = skin.Triangles[i + 1], i2 = skin.Triangles[i + 2];
				float yMean = (skin.Vertices[i0].y + skin.Vertices[i1].y + skin.Vertices[i2].y) * (1f / 3f);
				float zMean = (skin.Vertices[i0].z + skin.Vertices[i1].z + skin.Vertices[i2].z) * (1f / 3f);
				if (yMean <= skin.Anatomy.BrowY + 0.0015f || zMean < -0.005f) continue;

				float t = Mathf.Clamp01((yMean - (skin.Anatomy.BrowY + 0.0015f)) / 0.011f);
				float val = t * t * (3f - 2f * t);
				if (val <= 0.004f) continue;

				float u0 = Wrap01(skin.Uv[i0].x), v0 = Wrap01(skin.Uv[i0].y);
				float u1 = Wrap01(skin.Uv[i1].x), v1 = Wrap01(skin.Uv[i1].y);
				float u2 = Wrap01(skin.Uv[i2].x), v2 = Wrap01(skin.Uv[i2].y);
				if (Mathf.Max(Mathf.Abs(u0 - u1), Mathf.Max(Mathf.Abs(u1 - u2), Mathf.Abs(u0 - u2))) > 0.35f) continue;

				RasterizeTriangleMax(wMap, w, h, u0 * w, v0 * h, u1 * w, v1 * h, u2 * w, v2 * h, val);
			}
			GaussianBlurFloat(wMap, w, h, Mathf.Max(3.0f, w * 0.008f));

			// 3. The shadow of the new bangs.
			int total = w * h;
			float[] shade = null;
			float tintR = skinShadowColor.r * 255f;
			float tintG = skinShadowColor.g * 255f;
			float tintB = skinShadowColor.b * 255f;
			if (skin.Bangs != null)
			{
				shade = ShadeUnderBangs(skin, w, h);
				float cleanLuma = cleanR * 0.299f + cleanG * 0.587f + cleanB * 0.114f;
				float tintLuma = tintR * 0.299f + tintG * 0.587f + tintB * 0.114f;
				if (cleanLuma < tintLuma * 0.96f)
				{
					float scale = (cleanLuma / Mathf.Max(tintLuma, 1f)) * 0.90f;
					tintR *= scale;
					tintG *= scale;
					tintB *= scale;
				}
			}

			// 4. The old shadow towards the clean skin, then the new one over it.
			var outPixels = new Color32[total];
			for (int p = 0; p < total; p++)
			{
				Color32 c = pixels[p];
				float r = c.r, g = c.g, b = c.b;
				float wm = wMap[p];
				if (wm > 1e-4f)
				{
					float dr = r - cleanR;
					float dg = g - cleanG;
					float db = b - cleanB;
					float diff = Mathf.Sqrt(dr * dr + dg * dg + db * db);
					float shadowStrength = Mathf.Clamp01((diff - 4.0f) / 18.0f);
					float blend = wm * shadowStrength * 0.94f;
					r = r * (1f - blend) + cleanR * blend;
					g = g * (1f - blend) + cleanG * blend;
					b = b * (1f - blend) + cleanB * blend;
				}
				if (shade != null)
				{
					float s = shade[p] * 0.44f;
					r = r * (1f - s) + tintR * s;
					g = g * (1f - s) + tintG * s;
					b = b * (1f - s) + tintB * s;
				}
				outPixels[p] = new Color32(ToByte(r), ToByte(g), ToByte(b), c.a);
			}
			return source.With(outPixels, "_MVForehead");
		}

		private static float[] ShadeUnderBangs(Skin skin, int w, int h)
		{
			var shadUv = new float[w * h];
			for (int i = 0; i + 2 < skin.Triangles.Length; i += 3)
			{
				int i0 = skin.Triangles[i], i1 = skin.Triangles[i + 1], i2 = skin.Triangles[i + 2];
				float yMean = (skin.Vertices[i0].y + skin.Vertices[i1].y + skin.Vertices[i2].y) * (1f / 3f);
				float zMean = (skin.Vertices[i0].z + skin.Vertices[i1].z + skin.Vertices[i2].z) * (1f / 3f);
				if (yMean < skin.Anatomy.BrowY - 0.004f || zMean < 0.012f) continue;

				float xMean = (skin.Vertices[i0].x + skin.Vertices[i1].x + skin.Vertices[i2].x) * (1f / 3f);
				int pxF = Mathf.Clamp(Mathf.FloorToInt((xMean - ProjMinX) * InvProjX * ProjSize), 0, ProjSize - 1);
				int pyF = Mathf.Clamp(Mathf.FloorToInt((yMean - skin.ProjMinY) * skin.InvProjY * ProjSize), 0, ProjSize - 1);
				float occ = skin.Bangs[pyF * ProjSize + pxF];
				if (occ <= 0.02f) continue;

				float vFade = Mathf.Clamp01((yMean - (skin.Anatomy.BrowY - 0.004f)) / 0.012f);
				float val = occ * vFade;
				if (val <= 0.008f) continue;

				float u0 = Wrap01(skin.Uv[i0].x), v0 = Wrap01(skin.Uv[i0].y);
				float u1 = Wrap01(skin.Uv[i1].x), v1 = Wrap01(skin.Uv[i1].y);
				float u2 = Wrap01(skin.Uv[i2].x), v2 = Wrap01(skin.Uv[i2].y);
				if (Mathf.Max(Mathf.Abs(u0 - u1), Mathf.Max(Mathf.Abs(u1 - u2), Mathf.Abs(u0 - u2))) > 0.35f) continue;

				RasterizeTriangleMax(shadUv, w, h, u0 * w, v0 * h, u1 * w, v1 * h, u2 * w, v2 * h, val);
			}

			GaussianBlurFloat(shadUv, w, h, Mathf.Max(4.0f, w * 0.007f));
			return shadUv;
		}

		private static byte ToByte(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v), 0, 255);

		// ==================================================================
		// Colour profile of a hair texture
		// ==================================================================

		private static SpatialHairProfile AnalyzeSpatialProfile(
			Color32[] pixels, int w, int h, bool[] sampleMask, MVHairMesh hairMesh, float[] xMap, float[] tyMap)
		{
			var globalSamples = new List<OKLab>(4096);
			int step = Mathf.Max(1, (w * h) / 32768);
			for (int i = 0; i < pixels.Length; i += step)
			{
				if (sampleMask[i]) globalSamples.Add(ToLab(pixels[i]));
			}
			if (globalSamples.Count < 32)
			{
				globalSamples.Clear();
				for (int i = 0; i < pixels.Length; i++)
				{
					if (sampleMask[i]) globalSamples.Add(ToLab(pixels[i]));
				}
			}

			HairAnchors globalAnc = ComputeOklabAnchors(globalSamples);
			var prof = new SpatialHairProfile
			{
				Global = globalAnc,
				NegX = globalAnc,
				PosX = globalAnc
			};
			for (int k = 0; k < 5; k++) prof.BandBaseL[k] = globalAnc.Base.L;
			if (!globalAnc.Valid) return prof;

			// 1. Detect left/right split two-tone hair from Hair vertex 3D X coordinates.
			if (hairMesh != null && hairMesh.Vertices.Length > 30)
			{
				Vector3[] verts = hairMesh.Vertices;
				Vector2[] uvs = hairMesh.Uv;
				if (uvs != null && uvs.Length == verts.Length)
				{
					var negSamples = new List<OKLab>(verts.Length / 2);
					var posSamples = new List<OKLab>(verts.Length / 2);
					for (int i = 0; i < verts.Length; i++)
					{
						float x = verts[i].x;
						if (x >= -0.015f && x <= 0.015f) continue;
						int px = Mathf.Clamp(Mathf.FloorToInt(Wrap01(uvs[i].x) * w), 0, w - 1);
						int py = Mathf.Clamp(Mathf.FloorToInt(Wrap01(uvs[i].y) * h), 0, h - 1);
						OKLab sample = ToLab(pixels[py * w + px]);
						if (x < -0.015f) negSamples.Add(sample);
						else posSamples.Add(sample);
					}
					if (negSamples.Count >= 30 && posSamples.Count >= 30)
					{
						HairAnchors ancN = ComputeOklabAnchors(negSamples);
						HairAnchors ancP = ComputeOklabAnchors(posSamples);
						if (ancN.Valid && ancP.Valid && OKLab.Distance(ancN.Base, ancP.Base) > 0.14f)
						{
							prof.IsSplitLR = true;
							prof.NegX = ancN;
							prof.PosX = ancP;
						}
					}
				}
			}

			// 2. Detect 5-band root->tip vertical gradient.
			if (xMap == null || tyMap == null) return prof;
			float[] loEdges = { 0.0f, 0.20f, 0.40f, 0.62f, 0.80f };
			float[] hiEdges = { 0.22f, 0.42f, 0.64f, 0.84f, 1.01f };
			var bandBuckets = new List<OKLab>[5];
			for (int k = 0; k < 5; k++) bandBuckets[k] = new List<OKLab>(1024);

			for (int i = 0; i < pixels.Length; i += step)
			{
				if (!sampleMask[i]) continue;
				float ty = tyMap[i];
				OKLab lab = ToLab(pixels[i]);
				for (int k = 0; k < 5; k++)
				{
					if (ty >= loEdges[k] && ty < hiEdges[k]) bandBuckets[k].Add(lab);
				}
			}

			var bandBases = new OKLab[5];
			for (int k = 0; k < 5; k++)
			{
				if (bandBuckets[k].Count >= 40)
				{
					HairAnchors ba = ComputeOklabAnchors(bandBuckets[k]);
					bandBases[k] = ba.Valid ? ba.Base : globalAnc.Base;
				}
				else
				{
					bandBases[k] = globalAnc.Base;
				}
				prof.BandBaseL[k] = bandBases[k].L;
			}

			float deY = OKLab.Distance(bandBases[0], bandBases[4]);
			float daY = bandBases[0].A - bandBases[4].A;
			float dbY = bandBases[0].B - bandBases[4].B;
			float chromaDeY = Mathf.Sqrt(daY * daY + dbY * dbY);
			if ((deY > 0.065f || chromaDeY > 0.032f) && !prof.IsSplitLR)
			{
				prof.IsGradientY = true;
				for (int k = 0; k < 5; k++)
				{
					prof.BandDeltas[k] = new OKLab(
						Mathf.Clamp(bandBases[k].L - globalAnc.Base.L, -0.14f, 0.11f),
						bandBases[k].A - globalAnc.Base.A,
						bandBases[k].B - globalAnc.Base.B);
				}
			}

			return prof;
		}

		private static HairAnchors ComputeOklabAnchors(List<OKLab> samples)
		{
			if (samples == null || samples.Count < 8) return default;
			const int Bins = 64;
			var hist = new int[Bins];
			for (int i = 0; i < samples.Count; i++)
			{
				int b = Mathf.Clamp((int)(samples[i].L * Bins), 0, Bins - 1);
				hist[b]++;
			}

			// Smooth with [1, 2, 3, 2, 1] kernel and find peak in [4..61]
			int peakIdx = 4;
			float bestScore = -1f;
			for (int b = 4; b < 62; b++)
			{
				float score =
					(b >= 2 ? hist[b - 2] : 0) * 1f
					+ (b >= 1 ? hist[b - 1] : 0) * 2f
					+ hist[b] * 3f
					+ (b + 1 < Bins ? hist[b + 1] : 0) * 2f
					+ (b + 2 < Bins ? hist[b + 2] : 0) * 1f;
				if (score > bestScore)
				{
					bestScore = score;
					peakIdx = b;
				}
			}
			float baseLEst = (peakIdx + 0.5f) / Bins;

			var band = new List<OKLab>(samples.Count / 3);
			var allL = new float[samples.Count];
			for (int i = 0; i < samples.Count; i++)
			{
				allL[i] = samples[i].L;
				if (Mathf.Abs(samples[i].L - baseLEst) <= 0.045f) band.Add(samples[i]);
			}
			OKLab baseLab = band.Count >= 40 ? MedianOKLab(band) : MedianOKLab(samples);

			float p12 = Percentile(allL, 12f);
			float p90 = Percentile(allL, 90f);
			var darkList = new List<OKLab>();
			var hiList = new List<OKLab>();
			for (int i = 0; i < samples.Count; i++)
			{
				if (samples[i].L <= p12) darkList.Add(samples[i]);
				if (samples[i].L >= p90) hiList.Add(samples[i]);
			}
			OKLab darkLab = darkList.Count >= 10 ? MedianOKLab(darkList) : baseLab;
			OKLab hiLab = hiList.Count >= 10 ? MedianOKLab(hiList) : baseLab;

			darkLab.L = Mathf.Min(darkLab.L, baseLab.L - 0.015f);
			hiLab.L = Mathf.Max(hiLab.L, baseLab.L + 0.015f);

			return new HairAnchors { Dark = darkLab, Base = baseLab, Hi = hiLab, Valid = true };
		}

		private static int CleanupAccContactShadowInPlace(OKLab[] labAll, int w, int h, MVHairMesh hairMesh, MVHairMesh accMesh, float baseL)
		{
			Vector3[] hv = hairMesh.Vertices;
			Vector3[] av = accMesh.Vertices;
			Vector2[] uv = hairMesh.Uv;
			if (hv == null || av == null || uv == null || hv.Length == 0 || av.Length == 0 || uv.Length != hv.Length) return 0;

			// Compute Acc AABB expanded by 8.5mm for fast pre-filtering
			Bounds accBounds = accMesh.Bounds;
			accBounds.Expand(0.017f);
			const float thresh2 = 0.0085f * 0.0085f;

			var contactV = new bool[hv.Length];
			int nContact = 0;
			for (int hi = 0; hi < hv.Length; hi++)
			{
				Vector3 hp = hv[hi];
				if (!accBounds.Contains(hp)) continue;
				for (int ai = 0; ai < av.Length; ai++)
				{
					Vector3 d = hp - av[ai];
					if (d.x * d.x + d.y * d.y + d.z * d.z < thresh2)
					{
						contactV[hi] = true;
						nContact++;
						break;
					}
				}
			}
			if (nContact == 0) return 0;

			var cMask = new float[w * h];
			for (int s = 0; s < hairMesh.Triangles.Length; s++)
			{
				int[] tris = hairMesh.Triangles[s];
				for (int i = 0; i + 2 < tris.Length; i += 3)
				{
					int i0 = tris[i], i1 = tris[i + 1], i2 = tris[i + 2];
					if (!contactV[i0] && !contactV[i1] && !contactV[i2]) continue;
					float u0 = Wrap01(uv[i0].x), v0 = Wrap01(uv[i0].y);
					float u1 = Wrap01(uv[i1].x), v1 = Wrap01(uv[i1].y);
					float u2 = Wrap01(uv[i2].x), v2 = Wrap01(uv[i2].y);
					if (Mathf.Max(Mathf.Abs(u0 - u1), Mathf.Max(Mathf.Abs(u1 - u2), Mathf.Abs(u0 - u2))) > 0.45f) continue;
					RasterizeTriangleMax(cMask, w, h, u0 * w, v0 * h, u1 * w, v1 * h, u2 * w, v2 * h, 1f);
				}
			}

			GaussianBlurFloat(cMask, w, h, 4.0f);
			float darkThresh = baseL - 0.10f;
			for (int p = 0; p < labAll.Length; p++)
			{
				float cm = cMask[p];
				if (cm <= 1e-4f) continue;
				float deficit = Mathf.Clamp(darkThresh - labAll[p].L, 0f, 0.25f);
				if (deficit > 0f)
				{
					labAll[p].L = Mathf.Clamp(labAll[p].L + deficit * cm * 0.72f, 0.02f, 0.99f);
				}
			}
			return nContact;
		}

		private static void ExtractHairRegionMasks(
			Color32[] pixels, int w, int h, MVHairMesh hairMesh,
			out bool[] sampleMask, out bool[] applyMask, out int sampleCount)
		{
			int total = w * h;
			sampleMask = new bool[total];
			applyMask = new bool[total];
			sampleCount = 0;

			bool[] uvExact = RasterizeMeshUvMask(hairMesh, w, h, dilatePx: 0);
			if (uvExact != null)
			{
				bool[] uvDilated = DilateMask(uvExact, w, h, 6);
				for (int i = 0; i < total; i++)
				{
					Color32 c = pixels[i];
					applyMask[i] = uvDilated[i];
					if (uvExact[i] && c.a > 20 && (c.r + c.g + c.b) > 12)
					{
						sampleMask[i] = true;
						sampleCount++;
					}
				}
				if (sampleCount >= 32) return;
			}

			// The UVs gave nothing: the right half of the game's characterv2 atlas is hair only.
			sampleCount = 0;
			int xMid = w / 2;
			for (int py = 0; py < h; py++)
			{
				int row = py * w;
				for (int px = xMid; px < w; px++)
				{
					int idx = row + px;
					applyMask[idx] = true;
					Color32 c = pixels[idx];
					if (c.a > 20 && (c.r + c.g + c.b) > 12)
					{
						sampleMask[idx] = true;
						sampleCount++;
					}
				}
			}
		}

		private static bool[] RasterizeMeshUvMask(MVHairMesh mesh, int w, int h, int dilatePx)
		{
			if (mesh == null) return null;
			Vector2[] uv = mesh.Uv;
			if (uv == null || uv.Length == 0 || mesh.Triangles.Length == 0) return null;

			var buf = new float[w * h];
			for (int s = 0; s < mesh.Triangles.Length; s++)
			{
				int[] tris = mesh.Triangles[s];
				for (int i = 0; i + 2 < tris.Length; i += 3)
				{
					int i0 = tris[i], i1 = tris[i + 1], i2 = tris[i + 2];
					float u0 = Wrap01(uv[i0].x), v0 = Wrap01(uv[i0].y);
					float u1 = Wrap01(uv[i1].x), v1 = Wrap01(uv[i1].y);
					float u2 = Wrap01(uv[i2].x), v2 = Wrap01(uv[i2].y);
					if (Mathf.Max(Mathf.Abs(u0 - u1), Mathf.Max(Mathf.Abs(u1 - u2), Mathf.Abs(u0 - u2))) > 0.45f) continue;
					if (Mathf.Max(Mathf.Abs(v0 - v1), Mathf.Max(Mathf.Abs(v1 - v2), Mathf.Abs(v0 - v2))) > 0.45f) continue;
					RasterizeTriangleMax(buf, w, h, u0 * w, v0 * h, u1 * w, v1 * h, u2 * w, v2 * h, 1f);
				}
			}

			var mask = new bool[w * h];
			int hits = 0;
			for (int i = 0; i < buf.Length; i++)
			{
				if (buf[i] > 0.5f) { mask[i] = true; hits++; }
			}
			if (hits < 50) return null;
			return dilatePx > 0 ? DilateMask(mask, w, h, dilatePx) : mask;
		}

		private static void RasterizeHairSpatialMaps(MVHairMesh mesh, int w, int h, out float[] xMap, out float[] tyMap)
		{
			xMap = null;
			tyMap = null;
			if (mesh == null || mesh.Triangles.Length == 0) return;
			Vector3[] v = mesh.Vertices;
			Vector2[] uv = mesh.Uv;
			if (v == null || uv == null || v.Length == 0 || uv.Length != v.Length) return;

			const int sw = 256;
			const int sh = 256;
			var xSmall = new float[sw * sh];
			var tySmall = new float[sw * sh];
			for (int i = 0; i < xSmall.Length; i++)
			{
				xSmall[i] = 0.5f;
				tySmall[i] = 0.5f;
			}

			var ys = new float[v.Length];
			for (int i = 0; i < v.Length; i++) ys[i] = v[i].y;
			float yMax = Percentile(ys, 98.0f);
			float yMin = Percentile(ys, 2.0f);
			float ySpan = Mathf.Max(yMax - yMin, 0.08f);

			for (int s = 0; s < mesh.Triangles.Length; s++)
			{
				int[] tris = mesh.Triangles[s];
				for (int i = 0; i + 2 < tris.Length; i += 3)
				{
					int i0 = tris[i], i1 = tris[i + 1], i2 = tris[i + 2];
					float u0 = Wrap01(uv[i0].x), v0 = Wrap01(uv[i0].y);
					float u1 = Wrap01(uv[i1].x), v1 = Wrap01(uv[i1].y);
					float u2 = Wrap01(uv[i2].x), v2 = Wrap01(uv[i2].y);
					if (Mathf.Max(Mathf.Abs(u0 - u1), Mathf.Max(Mathf.Abs(u1 - u2), Mathf.Abs(u0 - u2))) > 0.45f) continue;
					if (Mathf.Max(Mathf.Abs(v0 - v1), Mathf.Max(Mathf.Abs(v1 - v2), Mathf.Abs(v0 - v2))) > 0.45f) continue;

					float xm = (v[i0].x + v[i1].x + v[i2].x) * (1f / 3f);
					float ym = (v[i0].y + v[i1].y + v[i2].y) * (1f / 3f);
					float xNorm = Mathf.Clamp01(xm / 0.15f * 0.5f + 0.5f);
					float tyNorm = Mathf.Clamp01((yMax - ym) / ySpan);

					RasterizeTriangleSet(xSmall, sw, sh, u0 * sw, v0 * sh, u1 * sw, v1 * sh, u2 * sw, v2 * sh, xNorm);
					RasterizeTriangleSet(tySmall, sw, sh, u0 * sw, v0 * sh, u1 * sw, v1 * sh, u2 * sw, v2 * sh, tyNorm);
				}
			}

			GaussianBlurFloat(xSmall, sw, sh, 1.5f);
			GaussianBlurFloat(tySmall, sw, sh, 1.8f);

			xMap = UpsampleBilinear(xSmall, sw, sh, w, h, 0.5f, 0.30f);
			tyMap = UpsampleBilinear(tySmall, sw, sh, w, h, 0f, 1f);
		}

		private static float[] UpsampleBilinear(float[] src, int sw, int sh, int dw, int dh, float bias, float scale)
		{
			var dst = new float[dw * dh];
			float scaleX = sw / (float)dw;
			float scaleY = sh / (float)dh;
			for (int y = 0; y < dh; y++)
			{
				float fy = (y + 0.5f) * scaleY - 0.5f;
				int y0 = Mathf.Clamp(Mathf.FloorToInt(fy), 0, sh - 1);
				int y1 = Mathf.Min(y0 + 1, sh - 1);
				float wy = Mathf.Clamp01(fy - y0);
				int r0 = y0 * sw;
				int r1 = y1 * sw;
				int dRow = y * dw;

				for (int x = 0; x < dw; x++)
				{
					float fx = (x + 0.5f) * scaleX - 0.5f;
					int x0 = Mathf.Clamp(Mathf.FloorToInt(fx), 0, sw - 1);
					int x1 = Mathf.Min(x0 + 1, sw - 1);
					float wx = Mathf.Clamp01(fx - x0);

					float top = src[r0 + x0] * (1f - wx) + src[r0 + x1] * wx;
					float bot = src[r1 + x0] * (1f - wx) + src[r1 + x1] * wx;
					dst[dRow + x] = (top * (1f - wy) + bot * wy - bias) * scale;
				}
			}
			return dst;
		}

		private static void RasterizeTriangleMax(float[] buf, int w, int h, float x0, float y0, float x1, float y1, float x2, float y2, float val)
		{
			RasterizeTriangleCore(buf, w, h, x0, y0, x1, y1, x2, y2, val, useMax: true);
		}

		private static void RasterizeTriangleSet(float[] buf, int w, int h, float x0, float y0, float x1, float y1, float x2, float y2, float val)
		{
			RasterizeTriangleCore(buf, w, h, x0, y0, x1, y1, x2, y2, val, useMax: false);
		}

		private static void RasterizeTriangleCore(float[] buf, int w, int h, float x0, float y0, float x1, float y1, float x2, float y2, float val, bool useMax)
		{
			int minX = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(x0, Mathf.Min(x1, x2))), 0, w - 1);
			int maxX = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(x0, Mathf.Max(x1, x2))), 0, w - 1);
			int minY = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(y0, Mathf.Min(y1, y2))), 0, h - 1);
			int maxY = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(y0, Mathf.Max(y1, y2))), 0, h - 1);

			float area = (x1 - x0) * (y2 - y0) - (y1 - y0) * (x2 - x0);
			if (Mathf.Abs(area) < 1e-5f) return;
			float sign = area > 0f ? 1f : -1f;

			for (int py = minY; py <= maxY; py++)
			{
				float fy = py + 0.5f;
				int row = py * w;
				for (int px = minX; px <= maxX; px++)
				{
					float fx = px + 0.5f;
					float e0 = ((x1 - x0) * (fy - y0) - (y1 - y0) * (fx - x0)) * sign;
					if (e0 < -1e-4f) continue;
					float e1 = ((x2 - x1) * (fy - y1) - (y2 - y1) * (fx - x1)) * sign;
					if (e1 < -1e-4f) continue;
					float e2 = ((x0 - x2) * (fy - y2) - (y0 - y2) * (fx - x2)) * sign;
					if (e2 < -1e-4f) continue;

					int idx = row + px;
					if (useMax)
					{
						if (val > buf[idx]) buf[idx] = val;
					}
					else
					{
						buf[idx] = val;
					}
				}
			}
		}

		private static bool[] DilateMask(bool[] src, int w, int h, int radius)
		{
			if (radius <= 0) return (bool[])src.Clone();
			var tmp = new bool[w * h];
			var dst = new bool[w * h];

			// Horizontal pass using running count
			for (int y = 0; y < h; y++)
			{
				int row = y * w;
				int count = 0;
				int initEnd = Mathf.Min(w - 1, radius);
				for (int x = 0; x <= initEnd; x++)
				{
					if (src[row + x]) count++;
				}
				for (int x = 0; x < w; x++)
				{
					tmp[row + x] = count > 0;
					int leave = x - radius;
					int enter = x + radius + 1;
					if (leave >= 0 && src[row + leave]) count--;
					if (enter < w && src[row + enter]) count++;
				}
			}

			// Vertical pass using running count
			for (int x = 0; x < w; x++)
			{
				int count = 0;
				int initEnd = Mathf.Min(h - 1, radius);
				for (int y = 0; y <= initEnd; y++)
				{
					if (tmp[y * w + x]) count++;
				}
				for (int y = 0; y < h; y++)
				{
					dst[y * w + x] = count > 0;
					int leave = y - radius;
					int enter = y + radius + 1;
					if (leave >= 0 && tmp[leave * w + x]) count--;
					if (enter < h && tmp[enter * w + x]) count++;
				}
			}
			return dst;
		}

		/// <summary>Fast O(W*H) 3-pass separable box approximation to Gaussian blur with standard deviation <paramref name="sigma"/>.</summary>
		private static void GaussianBlurFloat(float[] data, int w, int h, float sigma)
		{
			if (sigma <= 0.25f || w <= 1 || h <= 1) return;
			const int passes = 3;
			float wIdeal = Mathf.Sqrt((12f * sigma * sigma / passes) + 1f);
			int wl = Mathf.FloorToInt(wIdeal);
			if ((wl & 1) == 0) wl--;
			int wu = wl + 2;
			float mIdeal = (12f * sigma * sigma - passes * wl * wl - 4 * passes * wl - 3 * passes) / (-4f * wl - 4f);
			int m = Mathf.RoundToInt(mIdeal);

			var tmp = new float[w * h];
			for (int p = 0; p < passes; p++)
			{
				int r = ((p < m ? wl : wu) - 1) / 2;
				if (r <= 0) continue;
				BoxBlurH(data, tmp, w, h, r);
				BoxBlurV(tmp, data, w, h, r);
			}
		}

		private static void BoxBlurH(float[] src, float[] dst, int w, int h, int r)
		{
			if (r <= 0 || r >= w)
			{
				Array.Copy(src, dst, w * h);
				return;
			}
			float inv = 1f / (r + r + 1);
			for (int y = 0; y < h; y++)
			{
				int row = y * w;
				float first = src[row];
				float last = src[row + w - 1];
				float val = (r + 1) * first;
				for (int x = 0; x < r; x++) val += src[row + Mathf.Min(x, w - 1)];
				for (int x = 0; x <= r && x < w; x++)
				{
					val += src[row + Mathf.Min(x + r, w - 1)] - first;
					dst[row + x] = val * inv;
				}
				for (int x = r + 1; x < w - r; x++)
				{
					val += src[row + x + r] - src[row + x - r - 1];
					dst[row + x] = val * inv;
				}
				for (int x = Mathf.Max(r + 1, w - r); x < w; x++)
				{
					val += last - src[row + Mathf.Max(0, x - r - 1)];
					dst[row + x] = val * inv;
				}
			}
		}

		private static void BoxBlurV(float[] src, float[] dst, int w, int h, int r)
		{
			if (r <= 0 || r >= h)
			{
				Array.Copy(src, dst, w * h);
				return;
			}
			float inv = 1f / (r + r + 1);
			for (int x = 0; x < w; x++)
			{
				float first = src[x];
				float last = src[(h - 1) * w + x];
				float val = (r + 1) * first;
				for (int y = 0; y < r; y++) val += src[Mathf.Min(y, h - 1) * w + x];
				for (int y = 0; y <= r && y < h; y++)
				{
					val += src[Mathf.Min(y + r, h - 1) * w + x] - first;
					dst[y * w + x] = val * inv;
				}
				for (int y = r + 1; y < h - r; y++)
				{
					val += src[(y + r) * w + x] - src[(y - r - 1) * w + x];
					dst[y * w + x] = val * inv;
				}
				for (int y = Mathf.Max(r + 1, h - r); y < h; y++)
				{
					val += last - src[Mathf.Max(0, y - r - 1) * w + x];
					dst[y * w + x] = val * inv;
				}
			}
		}

		// ==================================================================
		// OKLab
		// ==================================================================

		private static float[] MakeLinearTable()
		{
			var table = new float[256];
			for (int i = 0; i < table.Length; i++) table[i] = SrgbToLinear(i * (1f / 255f));
			return table;
		}

		private static OKLab ToLab(Color32 c) => LinearToOKLab(LinearOfByte[c.r], LinearOfByte[c.g], LinearOfByte[c.b]);

		private static float Interp5(float x, float[] xs, float[] ys)
		{
			if (x <= xs[0]) return ys[0];
			if (x >= xs[4]) return ys[4];
			for (int k = 0; k < 4; k++)
			{
				if (x <= xs[k + 1])
				{
					float t = (x - xs[k]) / Mathf.Max(xs[k + 1] - xs[k], 1e-5f);
					return ys[k] + (ys[k + 1] - ys[k]) * t;
				}
			}
			return ys[4];
		}

		private static OKLab Interp5Lab(float x, float[] xs, OKLab[] ys, float scale)
		{
			if (x <= xs[0]) return new OKLab(ys[0].L * scale, ys[0].A * scale, ys[0].B * scale);
			if (x >= xs[4]) return new OKLab(ys[4].L * scale, ys[4].A * scale, ys[4].B * scale);
			for (int k = 0; k < 4; k++)
			{
				if (x <= xs[k + 1])
				{
					float t = (x - xs[k]) / Mathf.Max(xs[k + 1] - xs[k], 1e-5f);
					OKLab v = OKLab.Lerp(ys[k], ys[k + 1], t);
					return new OKLab(v.L * scale, v.A * scale, v.B * scale);
				}
			}
			return new OKLab(ys[4].L * scale, ys[4].A * scale, ys[4].B * scale);
		}

		private static float MedianList(List<float> vals)
		{
			vals.Sort();
			return vals[vals.Count / 2];
		}

		private static OKLab MedianOKLab(List<OKLab> list)
		{
			int n = list.Count;
			var ls = new float[n];
			var aas = new float[n];
			var bs = new float[n];
			for (int i = 0; i < n; i++)
			{
				ls[i] = list[i].L;
				aas[i] = list[i].A;
				bs[i] = list[i].B;
			}
			Array.Sort(ls);
			Array.Sort(aas);
			Array.Sort(bs);
			int mid = n / 2;
			return new OKLab(ls[mid], aas[mid], bs[mid]);
		}

		private static float SrgbToLinear(float c)
		{
			return c <= 0.04045f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);
		}

		private static float LinearToSrgb(float c)
		{
			c = Mathf.Clamp01(c);
			return c <= 0.0031308f ? c * 12.92f : 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f;
		}

		private static float Cbrt(float x)
		{
			return x <= 0f ? 0f : Mathf.Pow(x, 1f / 3f);
		}

		private static OKLab LinearToOKLab(float lr, float lg, float lb)
		{
			float l = Cbrt(0.4122214708f * lr + 0.5363325363f * lg + 0.0514459929f * lb);
			float m = Cbrt(0.2119034982f * lr + 0.6806995451f * lg + 0.1073969566f * lb);
			float s = Cbrt(0.0883024619f * lr + 0.2817188376f * lg + 0.6299787005f * lb);
			return new OKLab(
				0.2104542553f * l + 0.7936177850f * m - 0.0040720468f * s,
				1.9779984951f * l - 2.4285922050f * m + 0.4505937099f * s,
				0.0259040371f * l + 0.7827717662f * m - 0.8086757660f * s);
		}

		private static void OKLabToSrgb(OKLab lab, out float r, out float g, out float b)
		{
			float l_ = lab.L + 0.3963377774f * lab.A + 0.2158037573f * lab.B;
			float m_ = lab.L - 0.1055613458f * lab.A - 0.0638541728f * lab.B;
			float s_ = lab.L - 0.0894841775f * lab.A - 1.2914855480f * lab.B;
			float l = l_ * l_ * l_;
			float m = m_ * m_ * m_;
			float s = s_ * s_ * s_;
			r = LinearToSrgb(+4.0767416621f * l - 3.3077115913f * m + 0.2309699292f * s);
			g = LinearToSrgb(-1.2684380046f * l + 2.6097574011f * m - 0.3413193965f * s);
			b = LinearToSrgb(-0.0041960863f * l - 0.7034186147f * m + 1.7076147010f * s);
		}
	}
}
