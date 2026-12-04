using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public interface ILookAtIKOjos
	{
		ILookAtOjosTargets targets { get; }

		Vector3 postUpdateCenterPosition { get; }

		event Action<ILookAtIKOjos> updating;
	}
}
