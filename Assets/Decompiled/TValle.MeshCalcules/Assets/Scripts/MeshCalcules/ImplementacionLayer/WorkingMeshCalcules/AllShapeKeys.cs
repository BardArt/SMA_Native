using System;
using System.Collections.Generic;
using Assets.Scripts.MeshCalcules.AbstractLayer.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Shapes;
using Unity.Collections;
using Unity.Jobs;
using Unity.Profiling;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules
{
	[Obsolete("", true)]
	public class AllShapeKeys : MonoBehaviour, IAllShapeKeys, IAllShapeKeysInitialize
	{
		[Header("Para obtener los Weights (Organizadas de mas prioridad a menos prioridad)")]
		public SkinnedMeshRenderer[] toGetShapeKeys;

		private bool m_initiated;

		private int m_Frame = -1;

		private ShapeKey[] m_shapes;

		private Dictionary<string, int> m_nameToLocalIndex;

		private NativeHashMap<int, int> m_hashToLocalIndex;

		private NativeArray<float> m_weights;

		private NativeArray<float> m_lastWeights;

		private JobHandle? m_lastCopyWeights;

		private static ProfilerMarker UpdateShapesWeightsForThisFramePROF = new ProfilerMarker("AllShapeKeys.UpdateShapesWeightsForThisFrame");

		private static ProfilerMarker UpdateWeightsPROF = new ProfilerMarker("AllShapeKeys.UpdateWeights");

		public IReadOnlyList<ShapeKey> todasLasShapeKeys => m_shapes;

		public IReadOnlyDictionary<string, int> shapeKeysNameToLocalIndex => m_nameToLocalIndex;

		public bool isInitiated => m_initiated;

		void IAllShapeKeysInitialize.Init()
		{
			Debug.LogError("Este componente es obsoleto, No usar en produccion", this);
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			int num = 0;
			List<ShapeKey> list = new List<ShapeKey>();
			m_nameToLocalIndex = new Dictionary<string, int>();
			for (int i = 0; i < toGetShapeKeys.Length; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = toGetShapeKeys[i];
				Mesh sharedMesh = skinnedMeshRenderer.sharedMesh;
				for (int j = 0; j < sharedMesh.blendShapeCount; j++)
				{
					string blendShapeName = sharedMesh.GetBlendShapeName(j);
					if (!m_nameToLocalIndex.ContainsKey(blendShapeName))
					{
						m_nameToLocalIndex.Add(blendShapeName, num);
						list.Add(new ShapeKey(skinnedMeshRenderer, blendShapeName));
						num++;
					}
				}
			}
			m_hashToLocalIndex = new NativeHashMap<int, int>(m_nameToLocalIndex.Count, Allocator.Persistent);
			foreach (KeyValuePair<string, int> item in m_nameToLocalIndex)
			{
				m_hashToLocalIndex.Add(item.Key.GetHashCode(), item.Value);
			}
			m_lastWeights = new NativeArray<float>(m_nameToLocalIndex.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_weights = new NativeArray<float>(m_nameToLocalIndex.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_shapes = list.ToArray();
			m_initiated = true;
		}

		private void OnDestroy()
		{
			m_lastCopyWeights?.Complete();
			if (m_weights.IsCreated)
			{
				m_weights.Dispose();
			}
			if (m_lastWeights.IsCreated)
			{
				m_lastWeights.Dispose();
			}
			if (m_hashToLocalIndex.IsCreated)
			{
				m_hashToLocalIndex.Dispose();
			}
		}

		public JobHandle UpdateShapesWeightsForThisFrame(IReadOnlyList<string> names, ref NativeArray<float> ShapesWeightsResult, JobHandle dependsOn = default(JobHandle))
		{
			if (Time.frameCount > m_Frame)
			{
				UpdateWeights();
				m_Frame = Time.frameCount;
			}
			NativeArray<int> indices = new NativeArray<int>(names.Count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < names.Count; i++)
			{
				if (!m_nameToLocalIndex.TryGetValue(names[i], out var value))
				{
					Debug.LogError("No se encontro shape con nombre: " + names[i], this);
				}
				indices[i] = value;
			}
			JobHandle jobHandle = new JobCopyDataEnIndices<float>
			{
				data = m_weights,
				indices = indices,
				result = ShapesWeightsResult
			}.Schedule(dependsOn);
			m_lastCopyWeights = JobHandle.CombineDependencies(jobHandle, m_lastCopyWeights.GetValueOrDefault());
			indices.Dispose(jobHandle);
			return jobHandle;
		}

		public JobHandle UpdateShapesWeightsForThisFrame(ref NativeArray<int> hashCodes, ref NativeArray<float> shapesWeightsResult, JobHandle dependsOn = default(JobHandle))
		{
			if (Time.frameCount > m_Frame)
			{
				UpdateWeights();
				m_Frame = Time.frameCount;
			}
			JobHandle jobHandle = IJobParallelForExtensions.Schedule(new JobGetShapeWDeHashes
			{
				weights = m_weights,
				hashToLocalIndex = m_hashToLocalIndex,
				hashCodes = hashCodes,
				shapesWeightsResult = shapesWeightsResult
			}, hashCodes.Length, hashCodes.Length.BatchCountASYNC(), dependsOn);
			if (m_lastCopyWeights.HasValue)
			{
				m_lastCopyWeights = JobHandle.CombineDependencies(jobHandle, m_lastCopyWeights.Value);
			}
			else
			{
				m_lastCopyWeights = jobHandle;
			}
			return jobHandle;
		}

		public JobHandle UpdateShapesWeightsForThisFrame(ref NativeArray<int> hashCodes, ref NativeArray<float> shapesWeightsResult, ref FakeNativeList<int> changedIndexResult, ref FakeNativeList<float> changedWeightsResult, JobHandle dependsOn = default(JobHandle))
		{
			if (Time.frameCount > m_Frame)
			{
				UpdateWeights();
				m_Frame = Time.frameCount;
			}
			JobHandle jobHandle = new JobGetShapeWDeHashesChanged
			{
				currentWeights = m_weights,
				lastWeights = m_lastWeights,
				hashToLocalIndex = m_hashToLocalIndex,
				requiredByUserHashCodes = hashCodes,
				shapesWeightsResult = shapesWeightsResult,
				changedIndexesResult = changedIndexResult.items,
				changedIndexesResultCount = changedIndexResult.count,
				changedWeightsResult = changedWeightsResult.items,
				changedWeightsResultCount = changedWeightsResult.count
			}.Schedule(dependsOn);
			if (m_lastCopyWeights.HasValue)
			{
				m_lastCopyWeights = JobHandle.CombineDependencies(jobHandle, m_lastCopyWeights.Value);
			}
			else
			{
				m_lastCopyWeights = jobHandle;
			}
			return jobHandle;
		}

		private void UpdateWeights()
		{
			m_lastCopyWeights?.Complete();
			m_lastCopyWeights = null;
			for (int i = 0; i < m_shapes.Length; i++)
			{
				float value = m_weights[i];
				float weight = m_shapes[i].weight;
				m_lastWeights[i] = value;
				m_weights[i] = weight;
			}
		}
	}
}
