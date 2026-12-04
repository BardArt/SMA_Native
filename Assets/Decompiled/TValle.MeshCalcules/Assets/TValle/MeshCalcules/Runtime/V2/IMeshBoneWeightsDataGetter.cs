using Unity.Collections;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IMeshBoneWeightsDataGetter : IMeshComponentInitializable
	{
		int boneWeightsCount { get; }

		NativeArray<Assets.Scripts.MeshCalcules.BoneWeight8>.ReadOnly boneWeights { get; }

		NativeParallelMultiHashMap<int, BoneWeight1> allBoneWeightsPerVertIndex { get; }
	}
}
