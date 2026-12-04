using System;
using System.Collections.Generic;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	[Obsolete("todos los bones se va na considerar deform bones o los elegidos por el usuario", true)]
	public interface IDeformSkeleton : ISkeletonGeneral, IMeshComponentInitializable
	{
		[Obsolete("", true)]
		IReadOnlyList<Transform> deformBones { get; }

		[Obsolete("", true)]
		NativeArray<int> deformBoneIndexToBoneIndex { get; }

		[Obsolete("se requiere los indices de bones a obtener", true)]
		JobHandle UpdateDeformLocalToWorldMatricesForThisFrame(ref NativeArray<float4x4> updatedBindToWorldMatricesResult, JobHandle dependsOn = default(JobHandle));
	}
}
