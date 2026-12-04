using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Flight")]
	[MotionDescription("Flight using the InvertRotationOrder.")]
	public class Flight : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 30800;

		public float _HorizontalFlySpeed = 10f;

		public float _HorizontalHoverSpeed = 3f;

		public float _VerticalSpeed = 5f;

		public float _RotationSpeed = 120f;

		public float _RotationSmoothing = 0.1f;

		protected float mYaw;

		protected float mYawTarget;

		protected float mYawVelocity;

		private bool mIsGravityEnabled = true;

		private bool mIsOrientationEnabled;

		private bool mIsGroundingLayersEnabled;

		private int mGroundLayers;

		public static int TRANS_EntryState_float = -1;

		public static int TRANS_AnyState_float = -1;

		public static int STATE_float = -1;

		public static int TRANS_float_flying = -1;

		public static int STATE_flying = -1;

		public static int TRANS_flying_float = -1;

		public float HorizontalFlySpeed
		{
			get
			{
				return _HorizontalFlySpeed;
			}
			set
			{
				_HorizontalFlySpeed = value;
			}
		}

		public float HorizontalHoverSpeed
		{
			get
			{
				return _HorizontalHoverSpeed;
			}
			set
			{
				_HorizontalHoverSpeed = value;
			}
		}

		public float VerticalSpeed
		{
			get
			{
				return _VerticalSpeed;
			}
			set
			{
				_VerticalSpeed = value;
			}
		}

		public float RotationSpeed
		{
			get
			{
				return _RotationSpeed;
			}
			set
			{
				_RotationSpeed = value;
			}
		}

		public virtual float RotationSmoothing
		{
			get
			{
				return _RotationSmoothing;
			}
			set
			{
				_RotationSmoothing = value;
			}
		}

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_float)
				{
					return true;
				}
				if (animatorStateID == STATE_flying)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_float)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_float)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_float_flying)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_flying_float)
				{
					return true;
				}
				return false;
			}
		}

		public Flight()
		{
			_Priority = 30f;
			_ActionAlias = "Jump";
		}

		public Flight(MotionController rController)
			: base(rController)
		{
			_Priority = 30f;
			_ActionAlias = "Jump";
		}

		public override void Initialize()
		{
		}

		public override bool TestActivate()
		{
			if (!mIsStartable)
			{
				return false;
			}
			if (mMotionController._InputSource != null && mMotionController._InputSource.IsJustPressed(_ActionAlias))
			{
				return true;
			}
			return false;
		}

		public override bool TestUpdate()
		{
			if (mIsActivatedFrame)
			{
				return true;
			}
			if (mMotionController._InputSource != null && mMotionController._InputSource.IsJustPressed(_ActionAlias))
			{
				return false;
			}
			return true;
		}

		public override bool TestInterruption(MotionControllerMotion rMotion)
		{
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			mYaw = 0f;
			mYawTarget = 0f;
			mYawVelocity = 0f;
			mIsGravityEnabled = mActorController.IsGravityEnabled;
			mActorController.IsGravityEnabled = false;
			mIsOrientationEnabled = mActorController.OrientToGround;
			mActorController.OrientToGround = false;
			mActorController.FixGroundPenetration = false;
			mIsGroundingLayersEnabled = mActorController.IsGroundingLayersEnabled;
			mActorController.IsGroundingLayersEnabled = true;
			mGroundLayers = mActorController.GroundingLayers;
			mActorController.GroundingLayers = 0;
			mActorController.InvertRotationOrder = true;
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			mActorController.InvertRotationOrder = false;
			mActorController.IsGravityEnabled = mIsGravityEnabled;
			mActorController.OrientToGround = mIsOrientationEnabled;
			mActorController.FixGroundPenetration = true;
			mActorController.IsGroundingLayersEnabled = mIsGroundingLayersEnabled;
			mActorController.GroundingLayers = mGroundLayers;
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
			rVelocityDelta = Vector3.zero;
			rRotationDelta = Quaternion.identity;
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			float viewX = mMotionController._InputSource.ViewX;
			float viewY = mMotionController._InputSource.ViewY;
			mRotation = Quaternion.Euler(0f, viewX, 0f);
			mTilt = Quaternion.Euler(viewY, 0f, 0f);
			mMovement = Vector3.zero;
			mMovement.x = mMotionController.State.InputX;
			mMovement.z = mMotionController.State.InputY;
			mMovement = mMovement.normalized * _HorizontalFlySpeed;
			if (mMotionController._InputSource.IsPressed(KeyCode.Q))
			{
				mMovement.y += 0f - _VerticalSpeed;
			}
			if (mMotionController._InputSource.IsPressed(KeyCode.E))
			{
				mMovement.y += _VerticalSpeed;
			}
			mMovement = mMotionController._Transform.rotation * (mRotation * mTilt) * (mMovement * rDeltaTime);
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_float)
			{
				return true;
			}
			if (rStateID == STATE_flying)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_float)
			{
				return true;
			}
			if (rStateID == STATE_flying)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_float)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_float)
			{
				return true;
			}
			if (rTransitionID == TRANS_float_flying)
			{
				return true;
			}
			if (rTransitionID == TRANS_flying_float)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_float = mMotionController.AddAnimatorName("Entry -> Base Layer.Fly-SM.float");
			TRANS_AnyState_float = mMotionController.AddAnimatorName("AnyState -> Base Layer.Fly-SM.float");
			STATE_float = mMotionController.AddAnimatorName("Base Layer.Fly-SM.float");
			TRANS_float_flying = mMotionController.AddAnimatorName("Base Layer.Fly-SM.float -> Base Layer.Fly-SM.flying");
			STATE_flying = mMotionController.AddAnimatorName("Base Layer.Fly-SM.flying");
			TRANS_flying_float = mMotionController.AddAnimatorName("Base Layer.Fly-SM.flying -> Base Layer.Fly-SM.float");
		}
	}
}
