using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	public interface ICoverMotion : IMotionControllerMotion
	{
		bool IsExiting { get; }

		void ExitCover(bool rExtrapolatePosition = false, bool rUseCameraRotation = false);

		void ExitCover(Vector3 rPosition, Quaternion rRotation);
	}
}
