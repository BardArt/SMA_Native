using System.Collections.Generic;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	public interface ISkeletonGeneral : IMeshComponentInitializable
	{
		string name { get; }

		Transform skeletonRoot { get; }

		IReadOnlyList<Transform> todosLosBones { get; }

		NativeArray<float4x4>.ReadOnly todosLasBindPoses { get; }

		int IndexDeBoneEnSkeletonGeneral(string name);

		int IndexDeBoneEnSkeletonGeneral(Transform bone);

		NativeArray<int> MeshBoneToAllBonesGenerator(Allocator allocator, IMeshSkeleton meshSkeleton);

		JobHandle SelectCurrentLocalToWorldMatrices(SkeletonContexto contexto, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle));

		JobHandle SelectCurrentDeformMatrices(SkeletonContexto contexto, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle));

		JobHandle SelectCurrentDeformMatrices(SkeletonContexto contexto, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, NativeReference<float4x4>.ReadOnly meshLocalToWorld, JobHandle dependsOn = default(JobHandle));
	}
}
