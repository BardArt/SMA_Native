using Unity.Collections;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning
{
	public interface IJobCalculeBlendMatrices
	{
		NativeArray<float4x4> boneMatrices { set; }

		NativeArray<BoneWeight8>.ReadOnly deformBoneWeights { set; }

		NativeArray<float4x4> blendMatricesResult { get; set; }
	}
}
