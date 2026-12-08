using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using GPUTools.Skinner.Scripts.Kernels;
using UnityEngine;
using UnityEngine.Profiling;

namespace Assets.NewFeatures.StaticMorphBake
{
	public sealed class StaticMorphBaker : MonoBehaviour
	{
		private sealed class TrackedEntry
		{
			public SkinnedMeshRenderer smr;

			public Mesh sourceMesh;

			public StaticMorphMeshRole role;

			public int[] staticIndices;

			public float[] snapshotWeights;

			public float stableSince;

			public StaticMorphBakeOwner owner;
		}

		private static StaticMorphBaker s_instance;

		private static readonly Dictionary<Mesh, Mesh> s_cloneToSource = new Dictionary<Mesh, Mesh>();

		private static readonly Dictionary<EntityId, TrackedEntry> s_tracked = new Dictionary<EntityId, TrackedEntry>();

		private static readonly Dictionary<EntityId, Mesh> s_ignoredSmrMesh = new Dictionary<EntityId, Mesh>();

		private static readonly List<SkinnedMeshRenderer> s_smrScratch = new List<SkinnedMeshRenderer>(128);

		private static readonly List<SkinnedMeshRenderer> s_femaleSearchScratch = new List<SkinnedMeshRenderer>(64);

		private static readonly List<SkinnedMeshRenderer> s_maleSearchScratch = new List<SkinnedMeshRenderer>(32);

		private static readonly HashSet<EntityId> s_seenSmrIds = new HashSet<EntityId>();

		private static readonly List<EntityId> s_deadKeys = new List<EntityId>(32);

		private static Character s_cachedMaleChar;

		private static SkinnedMeshRenderer s_cachedMaleBodySmr;

		private static float s_nextMaleFallbackLookup;

		private float m_nextTick;

		public static int TotalBakes { get; private set; }

		public static int TotalInvalidations { get; private set; }

		public static int ActiveBakedMeshes { get; private set; }

		public static int ActiveFoldedShapes { get; private set; }

		public static long ActiveClonedBytes { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			s_instance = null;
			s_cloneToSource.Clear();
			s_tracked.Clear();
			s_ignoredSmrMesh.Clear();
			s_smrScratch.Clear();
			s_femaleSearchScratch.Clear();
			s_maleSearchScratch.Clear();
			s_seenSmrIds.Clear();
			s_deadKeys.Clear();
			s_cachedMaleChar = null;
			s_cachedMaleBodySmr = null;
			s_nextMaleFallbackLookup = 0f;
			TotalBakes = 0;
			TotalInvalidations = 0;
			ActiveBakedMeshes = 0;
			ActiveFoldedShapes = 0;
			ActiveClonedBytes = 0L;
			GPUBlendShapePlayer.ClaudeResolveOriginalMesh = ResolveOriginalMesh;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			GPUBlendShapePlayer.ClaudeResolveOriginalMesh = ResolveOriginalMesh;
			if (s_instance != null)
			{
				return;
			}
			GameObject go = new GameObject("StaticMorphBaker");
			UnityEngine.Object.DontDestroyOnLoad(go);
			s_instance = go.AddComponent<StaticMorphBaker>();
		}

		public static Mesh ResolveOriginalMesh(Mesh mesh)
		{
			if (mesh != null && s_cloneToSource.TryGetValue(mesh, out var original) && original != null)
			{
				return original;
			}
			return mesh;
		}

		internal static void UnregisterClone(Mesh clone)
		{
			if (clone != null)
			{
				s_cloneToSource.Remove(clone);
			}
		}

		public static void RestoreAll()
		{
			foreach (KeyValuePair<EntityId, TrackedEntry> kvp in s_tracked)
			{
				TrackedEntry entry = kvp.Value;
				if (entry != null && entry.owner != null && entry.owner.active)
				{
					entry.owner.Restore(destroyClone: true);
				}
			}
			s_tracked.Clear();
			s_ignoredSmrMesh.Clear();
			s_cloneToSource.Clear();
			RecomputeStats();
		}

		public static void InvalidateAll()
		{
			s_ignoredSmrMesh.Clear();
			float now = Time.unscaledTime;
			foreach (KeyValuePair<EntityId, TrackedEntry> kvp in s_tracked)
			{
				TrackedEntry entry = kvp.Value;
				if (entry == null)
				{
					continue;
				}
				if (entry.owner != null && entry.owner.active)
				{
					entry.owner.Restore(destroyClone: true);
					TotalInvalidations++;
				}
				entry.stableSince = now;
			}
			RecomputeStats();
		}

		internal static void ReevaluateEligibility()
		{
			s_ignoredSmrMesh.Clear();
			float now = Time.unscaledTime;
			foreach (KeyValuePair<EntityId, TrackedEntry> kvp in s_tracked)
			{
				TrackedEntry entry = kvp.Value;
				if (entry != null && float.IsPositiveInfinity(entry.stableSince))
				{
					entry.stableSince = now;
				}
			}
		}

		public static void InvalidateUnder(Transform root)
		{
			if (root == null)
			{
				return;
			}
			float now = Time.unscaledTime;
			foreach (KeyValuePair<EntityId, TrackedEntry> kvp in s_tracked)
			{
				TrackedEntry entry = kvp.Value;
				if (entry == null || entry.smr == null || !entry.smr.transform.IsChildOf(root))
				{
					continue;
				}
				if (entry.owner != null && entry.owner.active)
				{
					entry.owner.Restore(destroyClone: true);
					TotalInvalidations++;
				}
				entry.stableSince = now;
			}
			RecomputeStats();
		}

		private void Update()
		{
			if (!StaticMorphBakeConfig.Enabled)
			{
				if (ActiveBakedMeshes > 0 || s_tracked.Count > 0)
				{
					RestoreAll();
				}
				return;
			}
			float now = Time.unscaledTime;
			if (now < m_nextTick)
			{
				return;
			}
			m_nextTick = now + StaticMorphBakeConfig.MonitorIntervalSeconds;
			try
			{
				TickBakeAndMonitor(now);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		private static void CollectActiveFemaleRenderers(List<SkinnedMeshRenderer> into)
		{
			into.Clear();
			s_seenSmrIds.Clear();
			bool foundFromRoster = false;
			if (Singleton<CharacteresActivos>.IsInScene && Singleton<CharacteresActivos>.instance != null)
			{
				IReadOnlyList<ICharacterUnico> chars = Singleton<CharacteresActivos>.instance.characteres;
				if (chars != null)
				{
					for (int i = 0; i < chars.Count; i++)
					{
						if (chars[i] is FemaleChar fc && fc != null && fc.gameObject.activeInHierarchy)
						{
							foundFromRoster = true;
							CollectRenderersUnder(fc.transform.root, into);
						}
					}
				}
			}
			if (!foundFromRoster)
			{
				FemaleChar[] females = UnityEngine.Object.FindObjectsByType<FemaleChar>(FindObjectsInactive.Exclude);
				for (int i = 0; i < females.Length; i++)
				{
					FemaleChar fc = females[i];
					if (fc != null && fc.gameObject.activeInHierarchy)
					{
						CollectRenderersUnder(fc.transform.root, into);
					}
				}
			}
			s_seenSmrIds.Clear();
		}

		private static void CollectRenderersUnder(Transform root, List<SkinnedMeshRenderer> into)
		{
			if (root == null)
			{
				return;
			}
			s_femaleSearchScratch.Clear();
			root.GetComponentsInChildren(includeInactive: false, s_femaleSearchScratch);
			for (int i = 0; i < s_femaleSearchScratch.Count; i++)
			{
				SkinnedMeshRenderer smr = s_femaleSearchScratch[i];
				if (smr != null && s_seenSmrIds.Add(smr.GetEntityId()))
				{
					into.Add(smr);
				}
			}
			s_femaleSearchScratch.Clear();
		}

		internal static void AppendMaleBodyRenderer(List<SkinnedMeshRenderer> into, float now, bool forceIncludeForAudit = false)
		{
			if (!forceIncludeForAudit && !(StaticMorphBakeConfig.BakeExtended && StaticMorphBakeConfig.BakeMaleBody))
			{
				if (s_cachedMaleBodySmr != null && s_tracked.ContainsKey(s_cachedMaleBodySmr.GetEntityId()))
				{
					if (s_cachedMaleBodySmr.gameObject.activeInHierarchy && !into.Contains(s_cachedMaleBodySmr))
					{
						into.Add(s_cachedMaleBodySmr);
					}
				}
				return;
			}
			Character main = MainChar.current;
			if (main != null)
			{
				if (s_cachedMaleChar != main || s_cachedMaleBodySmr == null)
				{
					s_cachedMaleChar = main;
					s_cachedMaleBodySmr = FindMaleBodySmrUnder(main.transform.root);
				}
			}
			else if (s_cachedMaleBodySmr == null && now >= s_nextMaleFallbackLookup)
			{
				s_nextMaleFallbackLookup = now + 5f;
				if (Singleton<CharacteresActivos>.IsInScene && Singleton<CharacteresActivos>.instance != null)
				{
					IReadOnlyList<ICharacterUnico> chars = Singleton<CharacteresActivos>.instance.characteres;
					if (chars != null)
					{
						for (int i = 0; i < chars.Count; i++)
						{
							if (chars[i] is Character ch && ch != null && !(ch is FemaleChar))
							{
								SkinnedMeshRenderer found = FindMaleBodySmrUnder(ch.transform.root);
								if (found != null)
								{
									s_cachedMaleChar = ch;
									s_cachedMaleBodySmr = found;
									break;
								}
							}
						}
					}
				}
			}
			if (s_cachedMaleBodySmr != null && s_cachedMaleBodySmr.enabled && s_cachedMaleBodySmr.gameObject.activeInHierarchy && !into.Contains(s_cachedMaleBodySmr))
			{
				into.Add(s_cachedMaleBodySmr);
			}
		}

		private static SkinnedMeshRenderer FindMaleBodySmrUnder(Transform root)
		{
			if (root == null)
			{
				return null;
			}
			ConfiguracionGlobal.Layers layers = ConfiguracionGlobal.layersStatic;
			int xRayLayer = (layers != null) ? layers.xRaySkinsRenders : 3;
			int ignoreLayer = (layers != null) ? layers.ignoreAll : 31;
			s_maleSearchScratch.Clear();
			root.GetComponentsInChildren(includeInactive: false, s_maleSearchScratch);
			SkinnedMeshRenderer found = null;
			for (int i = 0; i < s_maleSearchScratch.Count; i++)
			{
				SkinnedMeshRenderer smr = s_maleSearchScratch[i];
				if (smr == null || !smr.enabled)
				{
					continue;
				}
				Mesh m = smr.sharedMesh;
				if (m == null)
				{
					continue;
				}
				int layer = smr.gameObject.layer;
				if (layer == xRayLayer || layer == ignoreLayer)
				{
					continue;
				}
				if (string.Equals(smr.name, "CC_Base_Body"))
				{
					int bsCount = m.blendShapeCount;
					if (bsCount > 0 && bsCount < 100)
					{
						found = smr;
						break;
					}
				}
			}
			s_maleSearchScratch.Clear();
			return found;
		}

		private static void TickBakeAndMonitor(float now)
		{
			ConfiguracionGlobal.Layers layers = ConfiguracionGlobal.layersStatic;
			int skinLayer = (layers != null) ? layers.skinsRenders : 30;
			int xRayLayer = (layers != null) ? layers.xRaySkinsRenders : 3;
			int ignoreLayer = (layers != null) ? layers.ignoreAll : 31;

			CollectActiveFemaleRenderers(s_smrScratch);
			AppendMaleBodyRenderer(s_smrScratch, now);
			if (s_smrScratch.Count == 0)
			{
				CleanDeadEntries();
				RecomputeStats();
				return;
			}

			float eps = StaticMorphBakeConfig.WeightEpsilon;
			float settle = StaticMorphBakeConfig.SettleSeconds;
			int bakesThisTick = 0;

			for (int i = 0; i < s_smrScratch.Count; i++)
			{
				SkinnedMeshRenderer smr = s_smrScratch[i];
				if (smr == null || !smr.enabled || !smr.gameObject.activeInHierarchy)
				{
					continue;
				}
				int layer = smr.gameObject.layer;
				if (layer == xRayLayer)
				{
					continue;
				}
				Mesh shared = smr.sharedMesh;
				if (shared == null || shared.blendShapeCount <= 0)
				{
					continue;
				}
				EntityId id = smr.GetEntityId();
				if (s_ignoredSmrMesh.TryGetValue(id, out var ignoredMesh) && ignoredMesh == shared)
				{
					continue;
				}
				if (layer == ignoreLayer)
				{
					StaticMorphMeshRole ignoreRole = StaticMorphClassifier.ClassifyRendererName(smr.name, shared.blendShapeCount, isGarment: false);
					if (!StaticMorphClassifier.AllowsIgnoreLayer(ignoreRole))
					{
						s_ignoredSmrMesh[id] = shared;
						continue;
					}
				}
				if (!shared.isReadable)
				{
					if (s_tracked.TryGetValue(id, out var nonReadableEntry))
					{
						if (nonReadableEntry.owner != null && nonReadableEntry.owner.active)
						{
							nonReadableEntry.owner.Restore(destroyClone: true);
							TotalInvalidations++;
						}
						s_tracked.Remove(id);
					}
					s_ignoredSmrMesh[id] = shared;
					continue;
				}

				if (s_tracked.TryGetValue(id, out var entry))
				{
					if (StaticMorphClassifier.RequiresSkinLayer(entry.role) && layer != skinLayer)
					{
						continue;
					}
					int minActive = StaticMorphClassifier.GetMinActiveStaticShapes(entry.role);
					if (!StaticMorphClassifier.IsRoleEnabled(entry.role))
					{
						if (entry.owner != null && entry.owner.active)
						{
							entry.owner.Restore(destroyClone: true);
						}
						continue;
					}
					if (entry.owner != null && entry.owner.active)
					{
						if (entry.owner.foldedActiveCount < minActive)
						{
							entry.owner.Restore(destroyClone: true);
							TotalInvalidations++;
							entry.stableSince = now;
							continue;
						}
						if (shared != entry.owner.bakedClone)
						{
							entry.owner.Restore(destroyClone: true);
							TotalInvalidations++;
							Mesh orig = ResolveOriginalMesh(shared);
							if (orig == null || !orig.isReadable)
							{
								s_tracked.Remove(id);
								s_ignoredSmrMesh[id] = shared;
								continue;
							}
							entry.sourceMesh = orig;
							entry.staticIndices = StaticMorphClassifier.CollectStaticIndices(orig, entry.role);
							entry.snapshotWeights = new float[entry.staticIndices.Length];
							SnapshotStaticWeights(smr, entry.staticIndices, entry.snapshotWeights);
							entry.stableSince = now;
							continue;
						}
						if (HaveBakedWeightsChanged(smr, entry.owner.bakedIndices, entry.owner.bakedWeights, eps))
						{
							entry.owner.Restore(destroyClone: true);
							TotalInvalidations++;
							SnapshotStaticWeights(smr, entry.staticIndices, entry.snapshotWeights);
							entry.stableSince = now;
						}
						continue;
					}

					if (shared != entry.sourceMesh)
					{
						Mesh orig = ResolveOriginalMesh(shared);
						if (orig == null || !orig.isReadable)
						{
							s_tracked.Remove(id);
							s_ignoredSmrMesh[id] = shared;
							continue;
						}
						entry.sourceMesh = orig;
						entry.staticIndices = StaticMorphClassifier.CollectStaticIndices(orig, entry.role);
						entry.snapshotWeights = new float[entry.staticIndices.Length];
						SnapshotStaticWeights(smr, entry.staticIndices, entry.snapshotWeights);
						entry.stableSince = now;
						continue;
					}
					if (HaveBakedWeightsChanged(smr, entry.staticIndices, entry.snapshotWeights, eps))
					{
						SnapshotStaticWeights(smr, entry.staticIndices, entry.snapshotWeights);
						entry.stableSince = now;
						continue;
					}
					if (now - entry.stableSince >= settle && bakesThisTick < StaticMorphBakeConfig.MaxBakesPerFrame)
					{
						if (TryBakeEntry(entry, minActive, eps))
						{
							bakesThisTick++;
						}
					}
					continue;
				}

				bool isGarment = StaticMorphClassifier.IsGarmentTransform(smr);
				StaticMorphMeshRole role = StaticMorphClassifier.ClassifyRendererName(smr.name, shared.blendShapeCount, isGarment);
				if (role == StaticMorphMeshRole.Excluded)
				{
					s_ignoredSmrMesh[id] = shared;
					continue;
				}
				if (StaticMorphClassifier.RequiresSkinLayer(role) && layer != skinLayer)
				{
					continue;
				}
				if (!StaticMorphClassifier.IsRoleEnabled(role))
				{
					continue;
				}
				int minReq = StaticMorphClassifier.GetMinActiveStaticShapes(role);
				Mesh source = ResolveOriginalMesh(shared);
				if (source == null || !source.isReadable)
				{
					s_ignoredSmrMesh[id] = shared;
					continue;
				}
				int[] staticIndices = StaticMorphClassifier.CollectStaticIndices(source, role);
				if (staticIndices.Length < minReq)
				{
					s_ignoredSmrMesh[id] = shared;
					continue;
				}
				TrackedEntry newEntry = new TrackedEntry
				{
					smr = smr,
					sourceMesh = source,
					role = role,
					staticIndices = staticIndices,
					snapshotWeights = new float[staticIndices.Length],
					stableSince = now,
					owner = smr.GetComponent<StaticMorphBakeOwner>()
				};
				SnapshotStaticWeights(smr, staticIndices, newEntry.snapshotWeights);
				s_tracked[id] = newEntry;
			}

			s_smrScratch.Clear();
			CleanDeadEntries();
			RecomputeStats();
		}

		private static bool TryBakeEntry(TrackedEntry entry, int minActive, float eps)
		{
			if (entry == null || entry.smr == null || entry.sourceMesh == null)
			{
				return false;
			}
			Mesh source = entry.sourceMesh;
			if (!source.isReadable)
			{
				entry.stableSince = float.PositiveInfinity;
				return false;
			}
			int shapeCount = source.blendShapeCount;
			float[] weights = new float[shapeCount];
			for (int i = 0; i < shapeCount; i++)
			{
				weights[i] = entry.smr.GetBlendShapeWeight(i);
			}
			int activeCount = StaticMorphClassifier.CountActiveShapes(weights, entry.staticIndices, eps);
			if (activeCount < minActive)
			{
				entry.stableSince = float.PositiveInfinity;
				return false;
			}
			Mesh clone = StaticMorphClassifier.BuildBakedClone(source, weights, entry.staticIndices, eps, out int folded);
			if (folded < minActive)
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
				entry.stableSince = float.PositiveInfinity;
				return false;
			}
			StaticMorphBakeOwner owner = entry.owner;
			if (owner == null)
			{
				owner = entry.smr.gameObject.AddComponent<StaticMorphBakeOwner>();
				entry.owner = owner;
			}
			owner.Restore(destroyClone: true);
			Bounds savedBounds = entry.smr.localBounds;
			s_cloneToSource[clone] = source;
			entry.smr.sharedMesh = clone;
			for (int i = 0; i < shapeCount; i++)
			{
				entry.smr.SetBlendShapeWeight(i, weights[i]);
			}
			entry.smr.localBounds = savedBounds;
			owner.rendererRef = entry.smr;
			owner.sourceMesh = source;
			owner.bakedClone = clone;
			owner.role = entry.role;
			owner.bakedIndices = entry.staticIndices;
			owner.bakedWeights = new float[entry.staticIndices.Length];
			SnapshotStaticWeights(entry.smr, entry.staticIndices, owner.bakedWeights);
			owner.foldedActiveCount = folded;
			owner.totalStaticSlots = entry.staticIndices.Length;
			owner.clonedBytes = Profiler.GetRuntimeMemorySizeLong(clone);
			owner.active = true;
			TotalBakes++;
			return true;
		}

		private static void SnapshotStaticWeights(SkinnedMeshRenderer smr, int[] indices, float[] dst)
		{
			for (int i = 0; i < indices.Length; i++)
			{
				dst[i] = smr.GetBlendShapeWeight(indices[i]);
			}
		}

		private static bool HaveBakedWeightsChanged(SkinnedMeshRenderer smr, int[] indices, float[] expected, float eps)
		{
			if (indices == null || expected == null || indices.Length != expected.Length)
			{
				return true;
			}
			for (int i = 0; i < indices.Length; i++)
			{
				float current = smr.GetBlendShapeWeight(indices[i]);
				if (Mathf.Abs(current - expected[i]) > eps)
				{
					return true;
				}
			}
			return false;
		}

		private static void CleanDeadEntries()
		{
			s_deadKeys.Clear();
			foreach (KeyValuePair<EntityId, TrackedEntry> kvp in s_tracked)
			{
				if (kvp.Value == null || kvp.Value.smr == null)
				{
					s_deadKeys.Add(kvp.Key);
				}
			}
			for (int i = 0; i < s_deadKeys.Count; i++)
			{
				s_tracked.Remove(s_deadKeys[i]);
			}
			s_deadKeys.Clear();
			if (s_ignoredSmrMesh.Count > 128)
			{
				s_ignoredSmrMesh.Clear();
			}
		}

		private static void RecomputeStats()
		{
			int meshes = 0;
			int folded = 0;
			long bytes = 0L;
			foreach (KeyValuePair<EntityId, TrackedEntry> kvp in s_tracked)
			{
				StaticMorphBakeOwner owner = kvp.Value?.owner;
				if (owner != null && owner.active && owner.bakedClone != null)
				{
					meshes++;
					folded += owner.foldedActiveCount;
					bytes += owner.clonedBytes;
				}
			}
			ActiveBakedMeshes = meshes;
			ActiveFoldedShapes = folded;
			ActiveClonedBytes = bytes;
		}

		internal static List<StaticMorphBakeOwner> SnapshotOwners()
		{
			List<StaticMorphBakeOwner> list = new List<StaticMorphBakeOwner>(s_tracked.Count);
			foreach (KeyValuePair<EntityId, TrackedEntry> kvp in s_tracked)
			{
				TrackedEntry entry = kvp.Value;
				if (entry != null && entry.owner != null && entry.smr != null)
				{
					list.Add(entry.owner);
				}
			}
			return list;
		}
	}
}
