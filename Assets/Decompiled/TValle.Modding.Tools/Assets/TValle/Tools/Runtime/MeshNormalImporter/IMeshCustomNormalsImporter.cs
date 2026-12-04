using Unity.Collections;

namespace Assets.TValle.Tools.Runtime.MeshNormalImporter
{
	public interface IMeshCustomNormalsImporter
	{
		void Import(NativeArray<Unity.Mathematics.float3>.ReadOnly CalculedNormals, NativeArray<Unity.Mathematics.float3>.ReadOnly CustomNormals);
	}
}
