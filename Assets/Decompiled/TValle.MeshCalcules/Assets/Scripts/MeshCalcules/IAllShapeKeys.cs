using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules
{
	public interface IAllShapeKeys
	{
		bool isInitiated { get; }

		IReadOnlyList<ShapeKey> todasLasShapeKeys { get; }

		IReadOnlyDictionary<string, int> shapeKeysNameToLocalIndex { get; }

		JobHandle UpdateShapesWeightsForThisFrame(IReadOnlyList<string> names, ref NativeArray<float> ShapesWeightsResult, JobHandle dependsOn = default(JobHandle));

		JobHandle UpdateShapesWeightsForThisFrame(ref NativeArray<int> hashCodes, ref NativeArray<float> ShapesWeightsResult, JobHandle dependsOn = default(JobHandle));

		JobHandle UpdateShapesWeightsForThisFrame(ref NativeArray<int> hashCodes, ref NativeArray<float> ShapesWeightsResult, ref FakeNativeList<int> changedIndexResult, ref FakeNativeList<float> changedWeightsResult, JobHandle dependsOn = default(JobHandle));
	}
}
