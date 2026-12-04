using Unity.Collections;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IMeshSkinningDataGetter : IMeshComponentInitializable
	{
		int binePosesCount { get; }

		NativeArray<Unity.Mathematics.float4x4>.ReadOnly binePoses { get; }
	}
}
