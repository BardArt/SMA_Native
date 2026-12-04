using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public interface IMeshGetter : IMeshComponentInitializable
	{
		Mesh originalMesh { get; }

		Transform meshTransform { get; }
	}
}
