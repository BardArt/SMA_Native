using System;
using System.Collections.Generic;
using Assets.Scripts.MeshCalcules;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules
{
	[RequireComponent(typeof(SkinnedMeshRenderer))]
	public class MeshSkeleton : MonoBehaviour, IMeshSkeleton, IMeshComponentInitializable
	{
		private bool m_isInitiated;

		private bool m_isPostInitiated;

		private Transform[] m_bones;

		private Dictionary<Transform, int> m_referenciaAIndex = new Dictionary<Transform, int>();

		private Dictionary<string, int> m_nameAIndex = new Dictionary<string, int>();

		private Dictionary<int, string> m_IndexAName = new Dictionary<int, string>();

		private IWorkingMesh m_WorkingMesh;

		private NativeArray<int> m_MeshBoneToAllBones;

		private NativeReference<float4x4> m_meshLocalToWorldMatrix;

		private JobHandle? m_lastUpdatePosesJob;

		public IReadOnlyList<Transform> bones => m_bones;

		public bool isInitiated => m_isInitiated;

		private void Awake()
		{
			Initiate();
		}

		private void Start()
		{
			PostInitiate();
		}

		public void PostInitiate()
		{
			Initiate();
			if (!m_isPostInitiated)
			{
				m_WorkingMesh = GetComponent<IWorkingMesh>();
				if (m_WorkingMesh == null)
				{
					throw new ArgumentNullException("m_WorkingMesh", "m_WorkingMesh null reference.");
				}
				if (!m_WorkingMesh.isInitiated)
				{
					m_WorkingMesh.Initiate();
				}
				if (m_WorkingMesh.skeleton == null)
				{
					throw new ArgumentNullException("m_WorkingMesh.skeleton", "m_WorkingMesh.skeleton null reference.");
				}
				if (!m_WorkingMesh.skeleton.isInitiated)
				{
					throw new InvalidOperationException("Skeleton debe inicializarse antes q meshSkeleton");
				}
				m_MeshBoneToAllBones = m_WorkingMesh.skeleton.MeshBoneToAllBonesGenerator(Allocator.Persistent, this);
				m_isPostInitiated = true;
			}
		}

		public void Initiate()
		{
			if (m_isInitiated)
			{
				return;
			}
			SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
			m_bones = component.bones;
			m_meshLocalToWorldMatrix = new NativeReference<float4x4>(Allocator.Persistent);
			try
			{
				for (int i = 0; i < m_bones.Length; i++)
				{
					Transform transform = m_bones[i];
					m_referenciaAIndex.Add(transform, i);
					m_nameAIndex.Add(transform.name, i);
					m_IndexAName.Add(i, transform.name);
				}
			}
			catch (ArgumentException ex)
			{
				Debug.LogError("bones tienen nombres repetidos, y no es compatible");
				throw ex;
			}
			catch (Exception)
			{
				throw;
			}
			m_isInitiated = true;
		}

		private void OnDestroy()
		{
			if (m_isInitiated)
			{
				m_meshLocalToWorldMatrix.Dispose();
			}
			if (m_isPostInitiated)
			{
				m_MeshBoneToAllBones.Dispose();
			}
		}

		public int IndexDeBone(Transform bone)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			if (m_referenciaAIndex.TryGetValue(bone, out var value))
			{
				return value;
			}
			return -1;
		}

		public int IndexDeBone(string name)
		{
			if (m_nameAIndex.TryGetValue(name, out var value))
			{
				return value;
			}
			return -1;
		}

		public string NameDeBone(int index)
		{
			if (m_IndexAName.TryGetValue(index, out var value))
			{
				return value;
			}
			return null;
		}

		public Transform ObtenerBone(string name)
		{
			int num = IndexDeBone(name);
			if (num < 0)
			{
				return null;
			}
			return m_bones[num];
		}

		public JobHandle CurrentLocalToWorldMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
		{
			if (!m_isPostInitiated)
			{
				return dependsOn;
			}
			m_lastUpdatePosesJob?.Complete();
			m_lastUpdatePosesJob = null;
			m_lastUpdatePosesJob = m_WorkingMesh.skeleton.SelectCurrentLocalToWorldMatrices(contexto, m_MeshBoneToAllBones.AsReadOnly(), ref result, dependsOn);
			return m_lastUpdatePosesJob.Value;
		}

		public JobHandle CurrentDeformMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
		{
			if (!m_isPostInitiated)
			{
				return dependsOn;
			}
			m_lastUpdatePosesJob?.Complete();
			m_lastUpdatePosesJob = null;
			m_meshLocalToWorldMatrix.Value = m_WorkingMesh.meshTransform.localToWorldMatrix;
			m_lastUpdatePosesJob = m_WorkingMesh.skeleton.SelectCurrentDeformMatrices(contexto, m_MeshBoneToAllBones.AsReadOnly(), ref result, m_meshLocalToWorldMatrix.AsReadOnly(), dependsOn);
			return m_lastUpdatePosesJob.Value;
		}

		public JobHandle CurrentDeformWorldMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
		{
			if (!m_isPostInitiated)
			{
				return dependsOn;
			}
			m_lastUpdatePosesJob?.Complete();
			m_lastUpdatePosesJob = null;
			m_lastUpdatePosesJob = m_WorkingMesh.skeleton.SelectCurrentDeformMatrices(contexto, m_MeshBoneToAllBones.AsReadOnly(), ref result, dependsOn);
			return m_lastUpdatePosesJob.Value;
		}

		public JobHandle CurrentDeformMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, NativeReference<float4x4>.ReadOnly meshLocalToWorld, JobHandle dependsOn = default(JobHandle))
		{
			if (!m_isPostInitiated)
			{
				return dependsOn;
			}
			m_lastUpdatePosesJob?.Complete();
			m_lastUpdatePosesJob = null;
			m_lastUpdatePosesJob = m_WorkingMesh.skeleton.SelectCurrentDeformMatrices(contexto, m_MeshBoneToAllBones.AsReadOnly(), ref result, meshLocalToWorld, dependsOn);
			return m_lastUpdatePosesJob.Value;
		}
	}
}
