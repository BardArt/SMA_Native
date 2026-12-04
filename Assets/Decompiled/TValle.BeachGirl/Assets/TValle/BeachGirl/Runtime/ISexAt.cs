using System;
using Assets.TValle.BeachGirl.Runtime.IK;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime
{
	public interface ISexAt : IComponentStartable
	{
		TipoDeSexIK tipo { get; set; }

		Transform mainBone { get; }

		float ikWeight { get; }

		Vector3 ikTarget { get; }

		float weight { get; set; }

		Vector3 target { get; set; }

		float proyeccionWeight { get; set; }

		float proyeccionBaseWorldDistance { get; }

		Vector3 anglesOffset { get; set; }

		bool doSmoothTarget { get; set; }

		float smoothTargetVelocityMod { get; set; }

		LookAtEstadisticas estadisticasHaciaTarget { get; }

		LookAtEstadisticas estadisticasHead { get; }

		event Action<ISexAt> updating;

		event Action<ISexAt> updated;

		void SetIKTarget(Vector3 target);
	}
}
