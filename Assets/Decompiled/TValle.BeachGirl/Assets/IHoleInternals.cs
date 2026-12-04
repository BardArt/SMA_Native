using UnityEngine;

namespace Assets
{
	public interface IHoleInternals
	{
		SkinnedMeshRenderer skinnedMeshRenderer { get; }

		Transform root { get; }

		float worldScale { get; }

		ModificableDeFloat scaleModificador { get; }

		Vector3 ProyectTo(Vector3 worldPosition);
	}
}
