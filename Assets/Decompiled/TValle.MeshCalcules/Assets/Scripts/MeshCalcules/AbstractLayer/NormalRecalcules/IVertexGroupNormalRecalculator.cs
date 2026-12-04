using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules
{
	public interface IVertexGroupNormalRecalculator
	{
		bool initiated { get; }

		int vertexCount { get; }

		int vertexWithFantasmasCount { get; }

		int userBoneCount { get; }

		IReadOnlyList<int> vertexGroupsIndex { get; }

		IVertexGroupNormalRecalculatorLayoutProductor layoutProductor { get; }

		float offsetWeights { get; set; }

		JobHandle InyectVertexWithLayout(ref NativeArray<float3> verticesConMismaLayout, JobHandle inputDeps);

		JobHandle RecalculeAndInyect(JobHandle inputDeps);
	}
}
