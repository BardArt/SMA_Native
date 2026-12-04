using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingMeshUpdate : IMeshComponentInitializable
	{
		JobHandle PrepareModifications(JobHandle dependOn);

		void ModifyMesh();
	}
}
