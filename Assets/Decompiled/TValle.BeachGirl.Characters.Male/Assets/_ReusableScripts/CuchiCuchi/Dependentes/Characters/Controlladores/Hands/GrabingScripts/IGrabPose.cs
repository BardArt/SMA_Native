using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands.GrabingScripts
{
	public interface IGrabPose
	{
		bool isGrabing { get; }

		event Action<IGrabPose> grabUpdated;

		event Action<IGrabPose> grabStared;

		event Action<IGrabPose> grabEnded;

		void OnStart(out float timeToReachFinalPose);

		void ObtenerPose(out HumanHandBones<Transform> poseBones);

		void OnEnd();
	}
}
