using System;
using UnityEngine;
using com.ootii.Timing;

namespace com.ootii.Actors
{
	[AddComponentMenu("ootii/Actor Drivers/Animator Driver")]
	public class AnimatorDriver : ActorDriver
	{
		protected Animator mAnimator;

		protected Vector3 mRootMotionMovement = Vector3.zero;

		protected Quaternion mRootMotionRotation = Quaternion.identity;

		public virtual Vector3 RootMotionMovement
		{
			get
			{
				return mRootMotionMovement;
			}
			set
			{
				mRootMotionMovement = value;
			}
		}

		public virtual Quaternion RootMotionRotation
		{
			get
			{
				return mRootMotionRotation;
			}
			set
			{
				mRootMotionRotation = value;
			}
		}

		protected override void Awake()
		{
			mAnimator = base.gameObject.GetComponent<Animator>();
			base.Awake();
			if (mActorController != null && base.enabled)
			{
				ActorController actorController = mActorController;
				actorController.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(actorController.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
		}

		protected void OnEnable()
		{
			if (mActorController != null)
			{
				if (mActorController.OnControllerPreLateUpdate != null)
				{
					ActorController actorController = mActorController;
					actorController.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(actorController.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
				ActorController actorController2 = mActorController;
				actorController2.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(actorController2.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
		}

		protected void OnDisable()
		{
			if (mActorController != null && mActorController.OnControllerPreLateUpdate != null)
			{
				ActorController actorController = mActorController;
				actorController.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(actorController.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
		}

		protected virtual void OnAnimatorMove()
		{
			if (Time.deltaTime != 0f)
			{
				if (mAnimator == null)
				{
					mRootMotionMovement = Vector3.zero;
					mRootMotionRotation = Quaternion.identity;
				}
				else
				{
					mRootMotionMovement = Quaternion.Inverse(base.transform.rotation) * mAnimator.deltaPosition;
					mRootMotionRotation = mAnimator.deltaRotation;
				}
			}
		}

		public virtual void OnControllerLateUpdate(ICharacterController rController, float rDeltaTime, int rUpdateIndex)
		{
			if (_IsEnabled && !(mAnimator == null) && !(mActorController == null) && mInputSource != null && mInputSource.IsEnabled)
			{
				float smoothedDeltaTime = TimeManager.SmoothedDeltaTime;
				Quaternion quaternion = Quaternion.identity;
				if (mInputSource.IsViewingActivated)
				{
					float viewX = mInputSource.ViewX;
					quaternion = Quaternion.Euler(0f, viewX * mDegreesPer60FPSTick, 0f);
				}
				Quaternion quaternion2 = mRootMotionRotation * quaternion;
				mActorController.Rotate(quaternion2);
				Vector3 vector = new Vector3(mInputSource.MovementX, 0f, mInputSource.MovementY);
				Vector3 rMovement = vector * MovementSpeed * smoothedDeltaTime;
				if (mRootMotionMovement.sqrMagnitude > 0f)
				{
					rMovement = mRootMotionMovement;
				}
				mActorController.RelativeMove(rMovement);
				SetAnimatorProperties(vector, rMovement, quaternion2);
			}
		}

		protected virtual void SetAnimatorProperties(Vector3 rInput, Vector3 rMovement, Quaternion rRotation)
		{
		}
	}
}
