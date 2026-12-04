using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases
{
	[Serializable]
	public class MusclePropsConfig : ConfiguracionParaTarget<Muscle.Props>
	{
		[Tooltip("The weight (multiplier) of mapping this muscle's target to the muscle.")]
		[Range(0f, 1f)]
		public float mappingWeight = 1f;

		[Tooltip("The weight (multiplier) of pinning this muscle to it's target's position using a simple AddForce command.")]
		[Range(0f, 1f)]
		public float pinWeight = 1f;

		[Tooltip("The muscle strength (multiplier).")]
		[Range(0f, 5f)]
		public float muscleWeight = 1f;

		[Tooltip("Multiplier of the positionDamper of the ConfigurableJoints' Slerp Drive.")]
		[Range(0f, 5f)]
		public float muscleDamper = 1f;

		[Header("OJO puede causar problemas, es mejor q las extremidades NO lo tengan activado")]
		[Tooltip("If true, will map the target to the world space position of the muscle. Normally this should be true for only the root muscle (the hips).")]
		public bool mapPosition = true;

		protected override void OnAplicarOnFemale(Muscle.Props target, FemaleAnimController controller)
		{
			target.mappingWeight = mappingWeight;
			target.pinWeight = pinWeight;
			target.muscleWeight = muscleWeight;
			target.muscleDamper = muscleDamper;
			target.mapPosition = mapPosition;
		}

		public void CopiarDesde(MusclePropsConfig other)
		{
			mappingWeight = other.mappingWeight;
			pinWeight = other.pinWeight;
			muscleWeight = other.muscleWeight;
			muscleDamper = other.muscleDamper;
			mapPosition = other.mapPosition;
		}
	}
}
