using System;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules
{
	[RequireComponent(typeof(SkinnedMeshRenderer))]
	public class ShapeKeysWeightsGetter : MonoBehaviour, IShapeKeys, IMeshComponentInitializable
	{
		private bool m_initiated;

		private int m_Frame = -1;

		private int m_initialShapeCount;

		private SkinnedMeshRenderer m_target;

		private NativeArray<float> m_weights;

		private NativeHashMap<int, float> m_shapeWeight;

		private JobHandle? m_lastCopyWeights;

		public int shapeOriginalCount => m_initialShapeCount;

		public bool isInitiated => m_initiated;

		private void Awake()
		{
			Initiate();
		}

		public void Initiate()
		{
			if (!m_initiated)
			{
				m_target = GetComponent<SkinnedMeshRenderer>();
				m_initialShapeCount = m_target.sharedMesh.blendShapeCount;
				m_weights = new NativeArray<float>(m_initialShapeCount, Allocator.Persistent);
				m_shapeWeight = new NativeHashMap<int, float>(m_target.sharedMesh.blendShapeCount, Allocator.Persistent);
				m_initiated = true;
			}
		}

		private void OnDestroy()
		{
			m_lastCopyWeights?.Complete();
			m_weights.Dispose();
			m_shapeWeight.Dispose();
		}

		public void GetWeights(ref NativeArray<float> result)
		{
			if (result.Length != m_weights.Length)
			{
				throw new InvalidOperationException();
			}
			CheckUpdateWeights();
			result.CopyFrom(m_weights);
		}

		private bool CheckUpdateWeights()
		{
			if (m_Frame == Time.frameCount)
			{
				return false;
			}
			m_lastCopyWeights?.Complete();
			m_lastCopyWeights = null;
			m_Frame = Time.frameCount;
			UpdateWeights();
			return true;
		}

		public void UpdateWeights()
		{
			for (int i = 0; i < m_weights.Length; i++)
			{
				m_weights[i] = m_target.GetBlendShapeWeight(i) / 100f;
			}
		}
	}
}
