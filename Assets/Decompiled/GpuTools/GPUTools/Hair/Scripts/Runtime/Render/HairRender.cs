using System;
using System.Collections.Generic;
using GPUTools.Hair.Scripts.Runtime.Data;
using GPUTools.Hair.Scripts.Utils;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GPUTools.Hair.Scripts.Runtime.Render
{
	public class HairRender : MonoBehaviour
	{
		private struct TopologyKey : IEquatable<TopologyKey>
		{
			public int PatchCount;
			public int Ribbons;
			public int Segments;

			public bool Equals(TopologyKey other)
			{
				return PatchCount == other.PatchCount && Ribbons == other.Ribbons && Segments == other.Segments;
			}

			public override bool Equals(object obj)
			{
				return obj is TopologyKey other && Equals(other);
			}

			public override int GetHashCode()
			{
				unchecked
				{
					int hash = PatchCount;
					hash = (hash * 397) ^ Ribbons;
					hash = (hash * 397) ^ Segments;
					return hash;
				}
			}
		}

		private sealed class PooledTopology
		{
			public Mesh Mesh;
			public int LastUsedFrame;
		}

		private const int HairSpineCoreStride = 32;
		private const int HairSpineShadeStride = 32;
		private const int HairSpineVelStride = 12;
		private const int MaxPooledMeshes = 24;

		public static int _LightCenter = Shader.PropertyToID("_LightCenter");
		public static int _TessFactor = Shader.PropertyToID("_TessFactor");
		public static int _StandWidth = Shader.PropertyToID("_StandWidth");
		public static int _WavinessAxis = Shader.PropertyToID("_WavinessAxis");
		public static int _Length = Shader.PropertyToID("_Length");
		public static int _Volume = Shader.PropertyToID("_Volume");
		public static int _Size = Shader.PropertyToID("_Size");
		public static int _Barycentrics = Shader.PropertyToID("_Barycentrics");
		public static int _Particles = Shader.PropertyToID("_Particles");
		public static int _HairClumpIds = Shader.PropertyToID("_HairClumpIds");

		private static readonly int s_hairGuideIndicesId = Shader.PropertyToID("_HairGuideIndices");
		private static readonly int s_hairSpineCoreId = Shader.PropertyToID("_HairSpineCore");
		private static readonly int s_hairSpineShadeId = Shader.PropertyToID("_HairSpineShade");
		private static readonly int s_hairSpineVelId = Shader.PropertyToID("_HairSpineVel");
		private static readonly int s_hairLodFracId = Shader.PropertyToID("_HairLodFrac");

		private static readonly int s_widthScaleId = Shader.PropertyToID("_WidthScale");
		private static readonly int s_densityMulId = Shader.PropertyToID("_DensityMul");
		private static readonly int s_detailMulId = Shader.PropertyToID("_DetailMul");
		private static readonly int s_strandWaveId = Shader.PropertyToID("_StrandWave");
		private static readonly int s_strandFrizzFreqId = Shader.PropertyToID("_StrandFrizzFreq");
		private static readonly int s_strandFrizzRootId = Shader.PropertyToID("_StrandFrizzRoot");
		private static readonly int s_splitMaxSpreadId = Shader.PropertyToID("_SplitMaxSpread");
		private static readonly int s_evenRootsId = Shader.PropertyToID("_EvenRoots");
		private static readonly int s_clumpAmountId = Shader.PropertyToID("_ClumpAmount");
		private static readonly int s_clumpCountId = Shader.PropertyToID("_ClumpCount");
		private static readonly int s_strayAmountId = Shader.PropertyToID("_StrayAmount");
		private static readonly int s_strayPushId = Shader.PropertyToID("_StrayPush");
		private static readonly int s_lengthJitterId = Shader.PropertyToID("_LengthJitter");
		private static readonly int s_edgeFuzzId = Shader.PropertyToID("_EdgeFuzz");
		private static readonly int s_naturalTipsId = Shader.PropertyToID("_NaturalTips");
		private static readonly int s_organicBendId = Shader.PropertyToID("_OrganicBend");
		private static readonly int s_rimNormalsUpId = Shader.PropertyToID("_RimNormalsUp");
		private static readonly int s_innerNormalWrapId = Shader.PropertyToID("_InnerNormalWrap");
		private static readonly int s_tavoInitThickStartId = Shader.PropertyToID("_TavoInitialThickCurveStart");
		private static readonly int s_tavoInitThickMinId = Shader.PropertyToID("_TavoInitialThickMinCurveValue");
		private static readonly int s_tavoInitCurvePowId = Shader.PropertyToID("_TavoInitialCurvePower");
		private static readonly int s_tavoEndCurvePowId = Shader.PropertyToID("_TavoEndCurvePower");
		private static readonly int s_tavoDefaultWidthId = Shader.PropertyToID("_TavoDefaultStandWidth");
		private static readonly int s_tavoNormalBlendEndId = Shader.PropertyToID("_TavoNormalBlendEnd");
		private static readonly int s_tavoWeightStaticNormalId = Shader.PropertyToID("_TavoWeightStaticNormal");
		private static readonly int s_tavoWeightToFaceCameraId = Shader.PropertyToID("_TavoWeightToFaceCamera");
		private static readonly int s_hairUseClumpLutId = Shader.PropertyToID("_HairUseClumpLut");
		private static readonly int s_lodFullPxId = Shader.PropertyToID("_LodFullPx");
		private static readonly int s_lodMinFracId = Shader.PropertyToID("_LodMinFrac");
		private static readonly int s_segLodMinId = Shader.PropertyToID("_SegLodMin");

		private static readonly int s_bakeFullRibbonsId = Shader.PropertyToID("_BakeFullRibbons");
		private static readonly int s_bakeRibbonsId = Shader.PropertyToID("_BakeRibbons");
		private static readonly int s_bakeSegmentsId = Shader.PropertyToID("_BakeSegments");
		private static readonly int s_bakePatchCountId = Shader.PropertyToID("_BakePatchCount");
		private static readonly int s_baryCountId = Shader.PropertyToID("_BaryCount");
		private static readonly int s_guideCountId = Shader.PropertyToID("_GuideCount");

		private static ComputeShader s_bakeCompute;
		private static int s_bakeKernel = -1;
		private static bool s_bakeChecked;
		private static readonly Dictionary<TopologyKey, PooledTopology> s_meshPool = new Dictionary<TopologyKey, PooledTopology>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStaticState()
		{
			s_bakeCompute = null;
			s_bakeKernel = -1;
			s_bakeChecked = false;
			s_meshPool.Clear();
		}

		private MeshFilter meshFilter;
		private HairDataFacade data;
		private MeshRenderer rend;
		private Material runtimeMaterial;

		private ComputeBuffer guideIndicesBuf;
		private ComputeBuffer spineCoreBuf;
		private ComputeBuffer spineShadeBuf;
		private ComputeBuffer spineVelBuf;

		private int patchCount;
		private int guideCount;
		private int currentRibbons;
		private int currentSegments;
		private int spineCapacityPts;
		private bool bakedOnce;

		public bool alwaysDraw;

		public MeshRenderer meshRenderer => rend;

		public bool IsVisible => rend != null && rend.isVisible;

		private void Awake()
		{
			rend = base.gameObject.AddComponent<MeshRenderer>();
			meshFilter = base.gameObject.AddComponent<MeshFilter>();
		}

		public void Initialize(HairDataFacade data)
		{
			this.data = data;
			bakedOnce = false;
			InitializeMaterial();
			InitializeGeometry();
		}

		private static bool EnsureBakeCompute()
		{
			if (!s_bakeChecked)
			{
				s_bakeChecked = true;
				s_bakeCompute = Resources.Load<ComputeShader>("compute/HairSpineBake");
				if (s_bakeCompute != null)
				{
					s_bakeKernel = s_bakeCompute.FindKernel("BakeHairSpines");
				}
				else
				{
					Debug.LogError("[HairRender] Missing ComputeShader at Resources/compute/HairSpineBake.compute");
				}
			}
			return s_bakeCompute != null && s_bakeKernel >= 0;
		}

		private void InitializeMaterial()
		{
			if (runtimeMaterial != null)
			{
				UnityEngine.Object.Destroy(runtimeMaterial);
				runtimeMaterial = null;
			}
			Material template = Resources.Load<Material>("Materials/Hair");
			rend.material = template;
			runtimeMaterial = rend.material;
			if (runtimeMaterial != null)
			{
				if (data.Barycentrics != null)
				{
					runtimeMaterial.SetBuffer(_Barycentrics, data.Barycentrics.ComputeBuffer);
				}
				if (data.TessRenderParticles != null)
				{
					runtimeMaterial.SetBuffer(_Particles, data.TessRenderParticles.ComputeBuffer);
				}
				if (data.HairClumpIds != null)
				{
					runtimeMaterial.SetBuffer(_HairClumpIds, data.HairClumpIds.ComputeBuffer);
				}
			}
		}

		private void InitializeGeometry()
		{
			ReleaseBuffers();
			int[] indices = data.Indices;
			guideCount = Mathf.Max((int)data.Size.x, 0);
			patchCount = indices != null ? indices.Length / 3 : 0;
			if (patchCount <= 0 || guideCount <= 0)
			{
				return;
			}

			uint[] guideUints = new uint[patchCount * 3];
			for (int i = 0; i < guideUints.Length; i++)
			{
				guideUints[i] = (uint)Mathf.Max(indices[i], 0);
			}
			guideIndicesBuf = new ComputeBuffer(guideUints.Length, sizeof(uint));
			guideIndicesBuf.SetData(guideUints);

			ComputeTargetTessellation(out int ribbons, out int segments, out _, out _);
			EnsureTopologyAndBuffers(ribbons, segments);

			if (alwaysDraw)
			{
				SetAlwaysDrawBounds();
			}
		}

		private float ReadFloat(Material mat, int propId, float fallback)
		{
			return mat != null && mat.HasProperty(propId) ? mat.GetFloat(propId) : fallback;
		}

		private void ComputeTargetTessellation(out int ribbons, out int segments, out float fullRibbons, out float lodFrac)
		{
			Vector3 tess = data.TessFactor;
			float detailMul = Mathf.Max(ReadFloat(runtimeMaterial, s_detailMulId, 9.2f), 0.01f);
			float densityMul = Mathf.Clamp(ReadFloat(runtimeMaterial, s_densityMulId, 1.6f), 0.01f, 2.25f);
			float lodFullPx = ReadFloat(runtimeMaterial, s_lodFullPxId, 0f);
			float lodMinFrac = Mathf.Clamp01(ReadFloat(runtimeMaterial, s_lodMinFracId, 0.35f));
			float segLodMin = ReadFloat(runtimeMaterial, s_segLodMinId, 0f);
			float evenRoots = ReadFloat(runtimeMaterial, s_evenRootsId, 1f);

			lodFrac = 1f;
			if (evenRoots >= 0.5f && lodFullPx > 0f)
			{
				Camera cam = Camera.main;
				if (cam != null)
				{
					float dist = Mathf.Max(Vector3.Distance(data.LightCenter, cam.transform.position), 0.05f);
					float projY = Mathf.Abs(cam.projectionMatrix.m11);
					float screenH = Mathf.Max(cam.pixelHeight, 1);
					float headPx = (screenH * 0.5f * projY) / dist;
					lodFrac = Mathf.Clamp(headPx / lodFullPx, lodMinFrac, 1f);
				}
			}

			float baseRibbons = Mathf.Clamp(tess.x * detailMul, 1f, 64f);
			fullRibbons = Mathf.Max(baseRibbons * lodFrac, 1f);
			ribbons = Mathf.Clamp(Mathf.CeilToInt(fullRibbons), 1, 64);

			float baseSegs = Mathf.Clamp(tess.y * densityMul, 1f, 32f);
			float effSegs = baseSegs;
			if (evenRoots >= 0.5f && lodFullPx > 0f && segLodMin > 0.5f)
			{
				float minS = Mathf.Min(baseSegs, segLodMin);
				effSegs = Mathf.Lerp(minS, baseSegs, Mathf.Sqrt(lodFrac));
			}
			segments = Mathf.Clamp(Mathf.RoundToInt(effSegs), 1, 32);
		}

		private void EnsureTopologyAndBuffers(int ribbons, int segments)
		{
			if (patchCount <= 0)
			{
				return;
			}

			int neededPts = patchCount * ribbons * (segments + 1);
			if (spineCoreBuf == null || spineCapacityPts < neededPts)
			{
				ReleaseSpineBuffers();
				spineCapacityPts = neededPts;
				spineCoreBuf = new ComputeBuffer(spineCapacityPts, HairSpineCoreStride);
				spineShadeBuf = new ComputeBuffer(spineCapacityPts, HairSpineShadeStride);
				spineVelBuf = new ComputeBuffer(spineCapacityPts, HairSpineVelStride);
			}

			if (currentRibbons != ribbons || currentSegments != segments || meshFilter.sharedMesh == null)
			{
				currentRibbons = ribbons;
				currentSegments = segments;
				meshFilter.sharedMesh = GetOrCreatePooledMesh(patchCount, ribbons, segments);
			}

			if (runtimeMaterial != null)
			{
				runtimeMaterial.SetBuffer(s_hairSpineCoreId, spineCoreBuf);
				runtimeMaterial.SetBuffer(s_hairSpineShadeId, spineShadeBuf);
				runtimeMaterial.SetBuffer(s_hairSpineVelId, spineVelBuf);
			}
		}

		private static Mesh GetOrCreatePooledMesh(int patches, int ribbons, int segments)
		{
			var key = new TopologyKey { PatchCount = patches, Ribbons = ribbons, Segments = segments };
			if (s_meshPool.TryGetValue(key, out PooledTopology cached) && cached.Mesh != null)
			{
				cached.LastUsedFrame = Time.frameCount;
				return cached.Mesh;
			}

			EvictUnusedPooledMeshes();

			int ptsPerRibbon = segments + 1;
			int totalRibbons = patches * ribbons;
			int vertexCount = totalRibbons * ptsPerRibbon * 2;
			int indexCount = totalRibbons * segments * 6;

			var mesh = new Mesh
			{
				name = $"HairBaked_{patches}_{ribbons}_{segments}",
				hideFlags = HideFlags.DontSave
			};

			// Minimal dummy vertex buffer so Unity binds the draw call; positions come from SV_VertexID + spine buffers.
			mesh.SetVertexBufferParams(vertexCount, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float16, 2));
			mesh.SetIndexBufferParams(indexCount, IndexFormat.UInt32);

			var indices = new NativeArray<uint>(indexCount, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
			int write = 0;
			for (int r = 0; r < totalRibbons; r++)
			{
				uint baseSpine = (uint)(r * ptsPerRibbon);
				for (int s = 0; s < segments; s++)
				{
					uint v0 = (baseSpine + (uint)s) * 2u;
					uint v1 = v0 + 1u;
					uint v2 = v0 + 2u;
					uint v3 = v0 + 3u;
					indices[write++] = v0;
					indices[write++] = v2;
					indices[write++] = v1;
					indices[write++] = v1;
					indices[write++] = v2;
					indices[write++] = v3;
				}
			}

			const MeshUpdateFlags flags = MeshUpdateFlags.DontValidateIndices
				| MeshUpdateFlags.DontResetBoneBounds
				| MeshUpdateFlags.DontNotifyMeshUsers
				| MeshUpdateFlags.DontRecalculateBounds;

			mesh.SetIndexBufferData(indices, 0, 0, indexCount, flags);
			indices.Dispose();

			mesh.SetSubMesh(0, new SubMeshDescriptor(0, indexCount, MeshTopology.Triangles)
			{
				vertexCount = vertexCount
			}, flags);

			mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 20f);
			mesh.UploadMeshData(markNoLongerReadable: true);

			s_meshPool[key] = new PooledTopology
			{
				Mesh = mesh,
				LastUsedFrame = Time.frameCount
			};
			return mesh;
		}

		private static void EvictUnusedPooledMeshes()
		{
			if (s_meshPool.Count < MaxPooledMeshes)
			{
				return;
			}
			TopologyKey oldestKey = default;
			int oldestFrame = int.MaxValue;
			bool found = false;
			foreach (var kvp in s_meshPool)
			{
				if (kvp.Value.LastUsedFrame < oldestFrame)
				{
					oldestFrame = kvp.Value.LastUsedFrame;
					oldestKey = kvp.Key;
					found = true;
				}
			}
			if (found && s_meshPool.TryGetValue(oldestKey, out PooledTopology victim))
			{
				if (victim.Mesh != null)
				{
					UnityEngine.Object.Destroy(victim.Mesh);
				}
				s_meshPool.Remove(oldestKey);
			}
		}

		private void SetAlwaysDrawBounds()
		{
			if (rend != null)
			{
				rend.allowOcclusionWhenDynamic = false;
				rend.localBounds = new Bounds(Vector3.zero, Vector3.one * 1000f);
			}
		}

		public void Dispatch()
		{
			if (data == null || rend == null)
			{
				return;
			}
			UpdateBounds();
			UpdateRenderer();
			UpdateMaterialAndBake();
		}

		private void UpdateBounds()
		{
			if (alwaysDraw)
			{
				SetAlwaysDrawBounds();
				return;
			}
			Bounds localBounds = base.transform.InverseTransformBounds(data.Bounds);
			// Expand slightly to cover 3D volume lofting, edge fuzz, and stray strands.
			localBounds.Expand(0.15f);
			rend.localBounds = localBounds;
		}

		private void UpdateMaterialAndBake()
		{
			Material mat = runtimeMaterial != null ? runtimeMaterial : rend.sharedMaterial;
			if (mat == null)
			{
				return;
			}
			runtimeMaterial = mat;

			Vector3 lightCenter = data.LightCenter;
			Vector3 tessFactor = data.TessFactor;
			float standWidth = data.StandWidth;
			Vector3 wavinessAxis = data.WavinessAxis;
			Vector3 length = data.Length;
			Vector4 size = data.Size;

			mat.SetVector(_LightCenter, lightCenter);
			mat.SetVector(_TessFactor, tessFactor);
			mat.SetFloat(_StandWidth, standWidth);
			mat.SetVector(_WavinessAxis, wavinessAxis);
			mat.SetVector(_Length, length);
			mat.SetVector(_Size, size);

			if (patchCount <= 0 || guideIndicesBuf == null || !EnsureBakeCompute())
			{
				return;
			}

			ComputeTargetTessellation(out int ribbons, out int segments, out float fullRibbons, out float lodFrac);
			EnsureTopologyAndBuffers(ribbons, segments);
			mat.SetFloat(s_hairLodFracId, lodFrac);

			if (!bakedOnce || IsVisible || alwaysDraw)
			{
				DispatchSpineBake(mat, lightCenter, tessFactor, standWidth, length, ribbons, segments, fullRibbons);
				bakedOnce = true;
			}
		}

		private void DispatchSpineBake(
			Material mat,
			Vector3 lightCenter,
			Vector3 tessFactor,
			float standWidth,
			Vector3 length,
			int ribbons,
			int segments,
			float fullRibbons)
		{
			if (data.TessRenderParticles == null || data.Barycentrics == null || data.HairClumpIds == null)
			{
				return;
			}

			ComputeShader cs = s_bakeCompute;
			int k = s_bakeKernel;

			cs.SetBuffer(k, _Particles, data.TessRenderParticles.ComputeBuffer);
			cs.SetBuffer(k, _Barycentrics, data.Barycentrics.ComputeBuffer);
			cs.SetBuffer(k, _HairClumpIds, data.HairClumpIds.ComputeBuffer);
			cs.SetBuffer(k, s_hairGuideIndicesId, guideIndicesBuf);
			cs.SetBuffer(k, s_hairSpineCoreId, spineCoreBuf);
			cs.SetBuffer(k, s_hairSpineShadeId, spineShadeBuf);
			cs.SetBuffer(k, s_hairSpineVelId, spineVelBuf);

			cs.SetVector(_LightCenter, lightCenter);
			cs.SetVector(_TessFactor, new Vector4(tessFactor.x, tessFactor.y, tessFactor.z, 0f));
			cs.SetVector(_Length, new Vector4(length.x, length.y, length.z, 0f));
			cs.SetFloat(_StandWidth, standWidth);

			float matVolume = ReadFloat(mat, _Volume, 0.0018f);
			float effVolume = data.Volume > 1e-5f ? data.Volume : matVolume;

			cs.SetFloat(s_widthScaleId, ReadFloat(mat, s_widthScaleId, 0.28f));
			cs.SetFloat(_Volume, effVolume);
			cs.SetFloat(s_strandWaveId, ReadFloat(mat, s_strandWaveId, 0f));
			cs.SetFloat(s_strandFrizzFreqId, ReadFloat(mat, s_strandFrizzFreqId, 2.5f));
			cs.SetFloat(s_strandFrizzRootId, ReadFloat(mat, s_strandFrizzRootId, 0.18f));
			cs.SetFloat(s_splitMaxSpreadId, ReadFloat(mat, s_splitMaxSpreadId, 0.02f));
			cs.SetFloat(s_evenRootsId, ReadFloat(mat, s_evenRootsId, 1f));
			cs.SetFloat(s_clumpAmountId, ReadFloat(mat, s_clumpAmountId, 0.45f));
			cs.SetFloat(s_clumpCountId, ReadFloat(mat, s_clumpCountId, 5f));
			cs.SetFloat(s_strayAmountId, ReadFloat(mat, s_strayAmountId, 0.05f));
			cs.SetFloat(s_strayPushId, ReadFloat(mat, s_strayPushId, 0.012f));
			cs.SetFloat(s_lengthJitterId, ReadFloat(mat, s_lengthJitterId, 0.12f));
			cs.SetFloat(s_edgeFuzzId, ReadFloat(mat, s_edgeFuzzId, 0.012f));
			cs.SetFloat(s_naturalTipsId, ReadFloat(mat, s_naturalTipsId, 1f));
			cs.SetFloat(s_organicBendId, ReadFloat(mat, s_organicBendId, 0.0022f));
			cs.SetFloat(s_rimNormalsUpId, ReadFloat(mat, s_rimNormalsUpId, 1f));
			cs.SetFloat(s_innerNormalWrapId, ReadFloat(mat, s_innerNormalWrapId, 0f));
			cs.SetFloat(s_tavoInitThickStartId, ReadFloat(mat, s_tavoInitThickStartId, 0.33f));
			cs.SetFloat(s_tavoInitThickMinId, ReadFloat(mat, s_tavoInitThickMinId, 0.48f));
			cs.SetFloat(s_tavoInitCurvePowId, ReadFloat(mat, s_tavoInitCurvePowId, 4f));
			cs.SetFloat(s_tavoEndCurvePowId, ReadFloat(mat, s_tavoEndCurvePowId, 6f));
			cs.SetFloat(s_tavoDefaultWidthId, ReadFloat(mat, s_tavoDefaultWidthId, 0.0008f));
			cs.SetFloat(s_tavoNormalBlendEndId, ReadFloat(mat, s_tavoNormalBlendEndId, 0.1f));
			cs.SetFloat(s_tavoWeightStaticNormalId, ReadFloat(mat, s_tavoWeightStaticNormalId, 0.99f));
			cs.SetFloat(s_tavoWeightToFaceCameraId, ReadFloat(mat, s_tavoWeightToFaceCameraId, 0.2f));
			cs.SetFloat(s_hairUseClumpLutId, ReadFloat(mat, s_hairUseClumpLutId, 1f));

			cs.SetFloat(s_bakeFullRibbonsId, fullRibbons);
			cs.SetInt(s_bakeRibbonsId, ribbons);
			cs.SetInt(s_bakeSegmentsId, segments);
			cs.SetInt(s_bakePatchCountId, patchCount);
			cs.SetInt(s_baryCountId, data.Barycentrics.Count);
			cs.SetInt(s_guideCountId, guideCount);

			int groupsX = (ribbons + 31) / 32;
			int groupsY = (segments + 1 + 7) / 8;
			cs.Dispatch(k, groupsX, groupsY, patchCount);
		}

		private void UpdateRenderer()
		{
			rend.shadowCastingMode = (data.CastShadows ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off);
			rend.receiveShadows = data.ReseiveShadows;
		}

		private void ReleaseSpineBuffers()
		{
			spineCoreBuf?.Release();
			spineCoreBuf = null;
			spineShadeBuf?.Release();
			spineShadeBuf = null;
			spineVelBuf?.Release();
			spineVelBuf = null;
			spineCapacityPts = 0;
		}

		private void ReleaseBuffers()
		{
			guideIndicesBuf?.Release();
			guideIndicesBuf = null;
			ReleaseSpineBuffers();
		}

		private void OnDestroy()
		{
			ReleaseBuffers();
			if (runtimeMaterial != null)
			{
				UnityEngine.Object.Destroy(runtimeMaterial);
				runtimeMaterial = null;
			}
		}
	}
}
