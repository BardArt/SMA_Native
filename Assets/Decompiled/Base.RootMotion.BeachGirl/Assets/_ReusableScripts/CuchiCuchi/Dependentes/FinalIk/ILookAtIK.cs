using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.IK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public interface ILookAtIK : ILookAtSolverIK, ILookAt, IComponentStartable
	{
		bool estaMirandoIzquierda { get; }

		bool estaMirandoDerecha { get; }

		bool estaMirando { get; }

		float weight { get; }

		ILookAtHeadTargets targets { get; }

		LookAtEstadisticas estadisticasHaciaTarget { get; }

		LookAtEstadisticas estadisticasHead { get; }

		Vector3 preUpdateHeadPosition { get; }

		Quaternion preUpdateHeadRotation { get; }

		Vector3 preUpdateSpinePosition { get; }

		Quaternion preUpdateSpineRotation { get; }

		Vector3 postUpdateHeadPosition { get; }

		Quaternion postUpdateHeadRotation { get; }

		Vector3 postUpdateSpinePosition { get; }

		Quaternion postUpdateSpineRotation { get; }

		event ILookAtHandlerHorizontalChange onCambioDeOrientacionHorizontal;

		event Action<ILookAtIK> updating;
	}
}
