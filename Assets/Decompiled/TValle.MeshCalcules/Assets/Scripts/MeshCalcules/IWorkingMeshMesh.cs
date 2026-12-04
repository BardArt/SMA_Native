using Assets.TValle.MeshCalcules.Runtime.V2;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	public interface IWorkingMeshMesh : IMeshComponentInitializable
	{
		Mesh workingMesh { get; }
	}
}
