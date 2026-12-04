using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	public interface IIKCustomEffector
	{
		IReadOnlyList<CustomBipedEffector> effectorsTypes { get; }

		bool IsEffectorOf(CustomBipedEffector effector);

		void SetRotationWeightOf(CustomBipedEffector effector, float weight);

		void SetRotationTargetOf(CustomBipedEffector effector, Quaternion rotation);

		float GetRotationWeightOf(CustomBipedEffector effector);

		Quaternion GetRotationTargetOf(CustomBipedEffector effector);
	}
}
