using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt.Transformadores
{
	public interface ILookAtIKTargetTransformer
	{
		bool isActiveAndEnabled { get; }

		int order { get; }

		Vector3 Transformar(Vector3 position, Quaternion rotation, Vector3 targetPosition);
	}
}
