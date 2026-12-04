using UnityEngine;
using com.ootii.Actors.AnimationControllers;

namespace com.ootii.Actors.LifeCores
{
	public interface IInteractableCore : ILifeCore
	{
		bool IsEnabled { get; set; }

		int Form { get; set; }

		bool ForcePosition { get; set; }

		bool ForceRotation { get; set; }

		float TargetDistance { get; set; }

		Transform TargetLocation { get; set; }

		bool UseRaycast { get; set; }

		Collider RaycastCollider { get; set; }

		bool TestActivator(Transform rTransform);

		void StartFocus();

		void StopFocus();

		void OnActivated(BasicInteraction rMotion);
	}
}
