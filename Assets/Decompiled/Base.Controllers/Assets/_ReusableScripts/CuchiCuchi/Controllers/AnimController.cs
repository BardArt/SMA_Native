using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public abstract class AnimController : AplicableBehaviour
	{
		public static class AnimatorVariables
		{
			public static readonly int PelvisOffsetX = Animator.StringToHash("PelvisOffsetX");

			public static readonly int PelvisOffsetY = Animator.StringToHash("PelvisOffsetY");

			public static readonly int PelvisOffsetZ = Animator.StringToHash("PelvisOffsetZ");
		}

		public abstract bool forzandoPelvisAltura { get; }

		public abstract Animator animator { get; }

		public abstract ICharacter character { get; }

		public abstract bool conControlSobreElPersonaje { get; }

		public abstract TipoDePose currentPose { get; set; }

		public abstract event Action<AnimController> poseChanged;

		public abstract void OnPose();

		public abstract void LiberarAtaduras();

		public abstract void SetDefaultPose();

		public abstract void UpdatePoseConfig(bool force = false);
	}
}
