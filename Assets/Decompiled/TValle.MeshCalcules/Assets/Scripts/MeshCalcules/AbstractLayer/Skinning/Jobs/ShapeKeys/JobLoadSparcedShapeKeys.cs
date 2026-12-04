using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys
{
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct JobLoadSparcedShapeKeys : IJob
	{
		[ReadOnly]
		public int currentShapeKeyIndex;

		[ReadOnly]
		public NativeArray<float3> shapeKeyOffsets;

		[WriteOnly]
		public NativeList<int> shapeKeyDeSparcedIndice;

		[WriteOnly]
		public NativeList<float3> sparcedOffsetsDeShapes;

		public NativeList<int> sparcedIndicesDeShapes;

		[WriteOnly]
		public NativeList<int2> startLargoIndexesDeShapeKeys_Sparced;

		public void Execute()
		{
			int length = sparcedIndicesDeShapes.Length;
			int num = 0;
			for (int i = 0; i < shapeKeyOffsets.Length; i++)
			{
				float3 value = shapeKeyOffsets[i];
				if (math.lengthsq(value) > 1.1754944E-38f)
				{
					shapeKeyDeSparcedIndice.Add(in currentShapeKeyIndex);
					sparcedIndicesDeShapes.Add(in i);
					sparcedOffsetsDeShapes.Add(in value);
					num++;
				}
			}
			startLargoIndexesDeShapeKeys_Sparced.Add(new int2(length, num));
		}
	}
}
