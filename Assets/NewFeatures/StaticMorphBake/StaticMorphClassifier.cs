using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.NewFeatures.StaticMorphBake
{
	public static class StaticMorphClassifier
	{
		private static readonly string[] DynamicBodyTokens = new string[]
		{
			"VagLav_Close",
			"VagLav_Open",
			"VagHole_Abierto",
			"VagHole_Cerrado",
			"BreastQuiste",
			"Constipation",
			"ColonIrritado",
			"Open",
			"Close",
			"Abierto",
			"Cerrado",
			"Pull",
			"Push",
			"Undress",
			"Move",
			"Arousal",
			"Erect",
			"Breath",
			"Swelling",
			"Penetrat",
			"Gag",
			"Blink",
			"Smile",
			"Frown"
		};

		private static readonly HashSet<string> VagInternalStaticShapes = new HashSet<string>(StringComparer.Ordinal)
		{
			"CervixSize_P",
			"CervixSize_N",
			"CervixProyeccion_P",
			"CervixProyeccion_N",
			"UterusSize_P",
			"UterusSize_N",
			"PlieguesHorizontales1",
			"PlieguesHorizontales2",
			"PlieguesVerticales1",
			"PlieguesVerticales2",
			"Rugae1",
			"Rugae2",
			"CervixVariacion1",
			"CervixVariacion2",
			"CervixVariacion3",
			"CervixVariacion4"
		};

		private static readonly HashSet<string> AnusInternalStaticShapes = new HashSet<string>(StringComparer.Ordinal)
		{
			"AnusInternal.Shape1.In",
			"AnusInternal.Shape2.In",
			"AnusInternal.Shape3.In"
		};

		private static readonly HashSet<string> MaleBodyStaticShapes = new HashSet<string>(StringComparer.Ordinal)
		{
			"Fat",
			"Thin",
			"Muscle",
			"Old"
		};

		public static StaticMorphMeshRole ClassifyRendererName(string rendererName, int blendShapeCount, bool isGarment)
		{
			if (string.IsNullOrEmpty(rendererName) || blendShapeCount <= 0)
			{
				return StaticMorphMeshRole.Excluded;
			}
			if (string.Equals(rendererName, "CC_Base_Body"))
			{
				return (blendShapeCount >= 100) ? StaticMorphMeshRole.Body : StaticMorphMeshRole.MaleBody;
			}
			if (string.Equals(rendererName, "CC_Base_Body.Cejas"))
			{
				return StaticMorphMeshRole.Brows;
			}
			if (string.Equals(rendererName, "CC_Base_Scalp"))
			{
				return StaticMorphMeshRole.Scalp;
			}
			if (string.Equals(rendererName, "VagInternal"))
			{
				return StaticMorphMeshRole.VagInternal;
			}
			if (string.Equals(rendererName, "AnusInternal"))
			{
				return StaticMorphMeshRole.AnusInternal;
			}
			if (string.Equals(rendererName, "Amigdalas"))
			{
				return StaticMorphMeshRole.Amigdalas;
			}
			if (string.Equals(rendererName, "CC_Base_Pubes"))
			{
				return StaticMorphMeshRole.Pubes;
			}
			if (string.Equals(rendererName, "HitAnim.Head"))
			{
				return StaticMorphMeshRole.HitHead;
			}
			return isGarment ? StaticMorphMeshRole.Garment : StaticMorphMeshRole.Excluded;
		}

		public static bool IsGarmentTransform(SkinnedMeshRenderer smr)
		{
			if (smr == null)
			{
				return false;
			}
			Transform t = smr.transform;
			Transform p1 = (t != null) ? t.parent : null;
			Transform p2 = (p1 != null) ? p1.parent : null;
			Transform p3 = (p2 != null) ? p2.parent : null;
			return IsGarmentHierarchy(
				smr.name,
				(p1 != null) ? p1.name : null,
				(p2 != null) ? p2.name : null,
				(p3 != null) ? p3.name : null);
		}

		public static bool IsGarmentHierarchy(string rendererName, string parentName, string grandParentName, string greatGrandParentName)
		{
			if (string.IsNullOrEmpty(rendererName))
			{
				return false;
			}
			if (rendererName.IndexOf(".Hit", StringComparison.Ordinal) >= 0)
			{
				return false;
			}
			if (rendererName.IndexOf('[') >= 0)
			{
				return true;
			}
			if (!string.IsNullOrEmpty(parentName) && parentName.IndexOf('[') >= 0)
			{
				return true;
			}
			if (!string.IsNullOrEmpty(grandParentName) && grandParentName.IndexOf('[') >= 0)
			{
				return true;
			}
			if (!string.IsNullOrEmpty(greatGrandParentName) && greatGrandParentName.IndexOf('[') >= 0)
			{
				return true;
			}
			return false;
		}

		public static bool RequiresSkinLayer(StaticMorphMeshRole role)
		{
			switch (role)
			{
			case StaticMorphMeshRole.VagInternal:
			case StaticMorphMeshRole.AnusInternal:
			case StaticMorphMeshRole.Amigdalas:
			case StaticMorphMeshRole.MaleBody:
			case StaticMorphMeshRole.HitHead:
				return false;
			default:
				return true;
			}
		}

		public static bool AllowsIgnoreLayer(StaticMorphMeshRole role)
		{
			return role == StaticMorphMeshRole.HitHead;
		}

		public static bool IsRoleEnabled(StaticMorphMeshRole role)
		{
			switch (role)
			{
			case StaticMorphMeshRole.Body:
				return StaticMorphBakeConfig.BakeBody;
			case StaticMorphMeshRole.Brows:
				return StaticMorphBakeConfig.BakeBrows;
			case StaticMorphMeshRole.Scalp:
				return StaticMorphBakeConfig.BakeScalp;
			case StaticMorphMeshRole.Garment:
				return StaticMorphBakeConfig.BakeGarments;
			case StaticMorphMeshRole.VagInternal:
			case StaticMorphMeshRole.AnusInternal:
			case StaticMorphMeshRole.Amigdalas:
				return StaticMorphBakeConfig.BakeExtended && StaticMorphBakeConfig.BakeCavities;
			case StaticMorphMeshRole.Pubes:
				return StaticMorphBakeConfig.BakeExtended && StaticMorphBakeConfig.BakePubes;
			case StaticMorphMeshRole.MaleBody:
				return StaticMorphBakeConfig.BakeExtended && StaticMorphBakeConfig.BakeMaleBody;
			case StaticMorphMeshRole.HitHead:
				return StaticMorphBakeConfig.BakeExtended;
			default:
				return false;
			}
		}

		public static int GetMinActiveStaticShapes(StaticMorphMeshRole role)
		{
			switch (role)
			{
			case StaticMorphMeshRole.Garment:
			case StaticMorphMeshRole.VagInternal:
			case StaticMorphMeshRole.AnusInternal:
			case StaticMorphMeshRole.Amigdalas:
			case StaticMorphMeshRole.Pubes:
			case StaticMorphMeshRole.MaleBody:
			case StaticMorphMeshRole.HitHead:
				if (StaticMorphBakeConfig.BakeExtended)
				{
					return (StaticMorphBakeConfig.GarmentMinActiveStaticShapes >= 1) ? StaticMorphBakeConfig.GarmentMinActiveStaticShapes : 1;
				}
				return StaticMorphBakeConfig.MinActiveStaticShapes;
			default:
				return StaticMorphBakeConfig.MinActiveStaticShapes;
			}
		}

		public static bool IsStaticIdentityShape(string shapeName, StaticMorphMeshRole role)
		{
			if (role == StaticMorphMeshRole.Excluded || string.IsNullOrEmpty(shapeName))
			{
				return false;
			}
			if (role == StaticMorphMeshRole.VagInternal)
			{
				return VagInternalStaticShapes.Contains(shapeName);
			}
			if (role == StaticMorphMeshRole.AnusInternal)
			{
				return AnusInternalStaticShapes.Contains(shapeName);
			}
			if (role == StaticMorphMeshRole.MaleBody)
			{
				return MaleBodyStaticShapes.Contains(shapeName);
			}
			if (shapeName.IndexOf("$$RL_", StringComparison.Ordinal) >= 0)
			{
				return false;
			}
			if (shapeName.StartsWith("PEZON_", StringComparison.Ordinal))
			{
				return false;
			}
			if (shapeName.StartsWith("FACE_", StringComparison.Ordinal))
			{
				return !shapeName.StartsWith("FACE_AmigInfla", StringComparison.Ordinal);
			}
			if (shapeName.StartsWith("BODY_", StringComparison.Ordinal))
			{
				for (int i = 0; i < DynamicBodyTokens.Length; i++)
				{
					if (shapeName.IndexOf(DynamicBodyTokens[i], StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		public static int[] CollectStaticIndices(Mesh mesh, StaticMorphMeshRole role)
		{
			if (mesh == null || role == StaticMorphMeshRole.Excluded)
			{
				return Array.Empty<int>();
			}
			int count = mesh.blendShapeCount;
			if (count <= 0)
			{
				return Array.Empty<int>();
			}
			List<int> list = new List<int>(count);
			for (int i = 0; i < count; i++)
			{
				string name = mesh.GetBlendShapeName(i);
				if (IsStaticIdentityShape(name, role) && mesh.GetBlendShapeFrameCount(i) == 1)
				{
					float fw = mesh.GetBlendShapeFrameWeight(i, 0);
					if (!float.IsNaN(fw) && !float.IsInfinity(fw) && fw > 0f)
					{
						list.Add(i);
					}
				}
			}
			return (list.Count > 0) ? list.ToArray() : Array.Empty<int>();
		}

		public static int CountActiveShapes(float[] weights, int[] indices, float epsilon)
		{
			if (weights == null || indices == null)
			{
				return 0;
			}
			int active = 0;
			for (int i = 0; i < indices.Length; i++)
			{
				int idx = indices[i];
				if (idx >= 0 && idx < weights.Length && Mathf.Abs(weights[idx]) > epsilon)
				{
					active++;
				}
			}
			return active;
		}

		public static Mesh BuildBakedClone(Mesh source, float[] weights, int[] staticShapeIndices, float weightEpsilon, out int foldedActiveCount)
		{
			foldedActiveCount = 0;
			if (source == null)
			{
				throw new ArgumentNullException(nameof(source));
			}
			int shapeCount = source.blendShapeCount;
			if (weights == null || weights.Length != shapeCount)
			{
				throw new ArgumentException("weights length must match source.blendShapeCount", nameof(weights));
			}
			bool[] isFoldable = new bool[shapeCount];
			if (staticShapeIndices != null)
			{
				for (int i = 0; i < staticShapeIndices.Length; i++)
				{
					int idx = staticShapeIndices[i];
					if (idx >= 0 && idx < shapeCount && source.GetBlendShapeFrameCount(idx) == 1)
					{
						float fw = source.GetBlendShapeFrameWeight(idx, 0);
						if (!float.IsNaN(fw) && !float.IsInfinity(fw) && fw > 0f)
						{
							isFoldable[idx] = true;
						}
					}
				}
			}
			Mesh clone = UnityEngine.Object.Instantiate(source);
			clone.name = source.name + "_StaticMorphBaked";
			try
			{
				Vector3[] verts = source.vertices;
				Vector3[] norms = source.normals;
				Vector4[] tangs = source.tangents;
				int vCount = verts.Length;
				bool hasNorms = norms != null && norms.Length == vCount;
				bool hasTangs = tangs != null && tangs.Length == vCount;
				Vector3[] dVerts = new Vector3[vCount];
				Vector3[] dNorms = hasNorms ? new Vector3[vCount] : null;
				Vector3[] dTangs = hasTangs ? new Vector3[vCount] : null;
				if (staticShapeIndices != null)
				{
					for (int i = 0; i < staticShapeIndices.Length; i++)
					{
						int idx = staticShapeIndices[i];
						if (idx < 0 || idx >= shapeCount || !isFoldable[idx])
						{
							continue;
						}
						float w = weights[idx];
						if (float.IsNaN(w) || float.IsInfinity(w) || Mathf.Abs(w) <= weightEpsilon)
						{
							continue;
						}
						float scale = w / source.GetBlendShapeFrameWeight(idx, 0);
						source.GetBlendShapeFrameVertices(idx, 0, dVerts, dNorms, dTangs);
						for (int v = 0; v < vCount; v++)
						{
							verts[v] += dVerts[v] * scale;
							if (hasNorms)
							{
								norms[v] += dNorms[v] * scale;
							}
							if (hasTangs)
							{
								Vector4 t = tangs[v];
								Vector3 dt = dTangs[v] * scale;
								t.x += dt.x;
								t.y += dt.y;
								t.z += dt.z;
								tangs[v] = t;
							}
						}
						foldedActiveCount++;
					}
				}
				clone.vertices = verts;
				if (hasNorms)
				{
					clone.normals = norms;
				}
				if (hasTangs)
				{
					clone.tangents = tangs;
				}
				clone.ClearBlendShapes();
				Vector3[] zeroDelta = new Vector3[vCount];
				for (int s = 0; s < shapeCount; s++)
				{
					string shapeName = source.GetBlendShapeName(s);
					int frameCount = source.GetBlendShapeFrameCount(s);
					if (!isFoldable[s])
					{
						for (int f = 0; f < frameCount; f++)
						{
							source.GetBlendShapeFrameVertices(s, f, dVerts, dNorms, dTangs);
							float fw = source.GetBlendShapeFrameWeight(s, f);
							clone.AddBlendShapeFrame(shapeName, fw, dVerts, dNorms, dTangs);
						}
					}
					else
					{
						for (int f = 0; f < frameCount; f++)
						{
							float fw = source.GetBlendShapeFrameWeight(s, f);
							clone.AddBlendShapeFrame(shapeName, fw, zeroDelta, hasNorms ? zeroDelta : null, hasTangs ? zeroDelta : null);
						}
					}
				}
				clone.bounds = source.bounds;
				return clone;
			}
			catch
			{
				if (clone != null)
				{
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(clone);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(clone);
					}
				}
				throw;
			}
		}
	}
}
