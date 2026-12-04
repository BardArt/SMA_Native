using System.Collections.Generic;
using Assets.Scripts.MeshCalcules;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules
{
	public class MeshSkeletonProxy : MonoBehaviour, IMeshSkeleton, IMeshComponentInitializable
	{
		[SerializeField]
		private MeshSkeleton m_MeshSkeletonProxy;

		public IReadOnlyList<Transform> bones => ((IMeshSkeleton)m_MeshSkeletonProxy).bones;

		public bool isInitiated => ((IMeshComponentInitializable)m_MeshSkeletonProxy).isInitiated;

		public JobHandle CurrentDeformMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
		{
			return ((IMeshSkeleton)m_MeshSkeletonProxy).CurrentDeformMatrices(contexto, ref result, dependsOn);
		}

		public JobHandle CurrentDeformMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, NativeReference<float4x4>.ReadOnly meshLocalToWorld, JobHandle dependsOn = default(JobHandle))
		{
			return ((IMeshSkeleton)m_MeshSkeletonProxy).CurrentDeformMatrices(contexto, ref result, meshLocalToWorld, dependsOn);
		}

		public JobHandle CurrentDeformWorldMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
		{
			return ((IMeshSkeleton)m_MeshSkeletonProxy).CurrentDeformWorldMatrices(contexto, ref result, dependsOn);
		}

		public JobHandle CurrentLocalToWorldMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
		{
			return ((IMeshSkeleton)m_MeshSkeletonProxy).CurrentLocalToWorldMatrices(contexto, ref result, dependsOn);
		}

		public int IndexDeBone(Transform bone)
		{
			return ((IMeshSkeleton)m_MeshSkeletonProxy).IndexDeBone(bone);
		}

		public int IndexDeBone(string name)
		{
			return ((IMeshSkeleton)m_MeshSkeletonProxy).IndexDeBone(name);
		}

		public void Initiate()
		{
			((IMeshComponentInitializable)m_MeshSkeletonProxy).Initiate();
		}

		public string NameDeBone(int index)
		{
			return ((IMeshSkeleton)m_MeshSkeletonProxy).NameDeBone(index);
		}

		public Transform ObtenerBone(string name)
		{
			return ((IMeshSkeleton)m_MeshSkeletonProxy).ObtenerBone(name);
		}
	}
}
