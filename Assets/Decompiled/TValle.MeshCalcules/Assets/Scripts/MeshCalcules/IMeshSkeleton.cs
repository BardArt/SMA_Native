using System.Collections.Generic;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	public interface IMeshSkeleton : IMeshComponentInitializable
	{
		IReadOnlyList<Transform> bones { get; }

		int IndexDeBone(Transform bone);

		int IndexDeBone(string name);

		Transform ObtenerBone(string name);

		string NameDeBone(int index);

		JobHandle CurrentLocalToWorldMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle));

		JobHandle CurrentDeformWorldMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle));

		JobHandle CurrentDeformMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle));

		JobHandle CurrentDeformMatrices(SkeletonContexto contexto, ref NativeArray<float4x4> result, NativeReference<float4x4>.ReadOnly meshLocalToWorld, JobHandle dependsOn = default(JobHandle));
	}
}
