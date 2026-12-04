using UnityEngine;
using com.ootii.Actors.Navigation;
using com.ootii.Geometry;
using com.ootii.Messages;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Climb 1.0 Meters")]
	[MotionDescription("Allows for getting ontop of an object that's roughly 1 meter high.")]
	public class Climb_1m : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 950;

		public float _MinDistance = 0.2f;

		public float _MaxDistance = 0.825f;

		public float _MinHeight = 0.8f;

		public float _MaxHeight = 1.4f;

		public int _ClimbableLayers = 1;

		public float _ReachOffset1 = 0.02f;

		public float _ReachOffset2 = -0.1f;

		protected GameObject mClimbable;

		protected float mFaceClimbableNormalAngle;

		protected float mFaceClimbableNormalAngleUsed;

		protected bool mIsExitTriggered;

		protected RaycastHit mRaycastHitInfo = RaycastExt.EmptyHitInfo;

		public static int TRANS_EntryState_IdleStart = -1;

		public static int TRANS_AnyState_IdleStart = -1;

		public static int STATE_IdlePose = -1;

		public static int STATE_Climb_1m = -1;

		public static int TRANS_Climb_1m_IdlePose = -1;

		public static int STATE_IdleStart = -1;

		public static int TRANS_IdleStart_Climb_1m = -1;

		public float MinDistance
		{
			get
			{
				return _MinDistance;
			}
			set
			{
				_MinDistance = value;
			}
		}

		public float MaxDistance
		{
			get
			{
				return _MaxDistance;
			}
			set
			{
				_MaxDistance = value;
			}
		}

		public float MinHeight
		{
			get
			{
				return _MinHeight;
			}
			set
			{
				_MinHeight = value;
			}
		}

		public float MaxHeight
		{
			get
			{
				return _MaxHeight;
			}
			set
			{
				_MaxHeight = value;
			}
		}

		public int ClimbableLayers
		{
			get
			{
				return _ClimbableLayers;
			}
			set
			{
				_ClimbableLayers = value;
			}
		}

		public float ReachOffset1
		{
			get
			{
				return _ReachOffset1;
			}
			set
			{
				_ReachOffset1 = value;
			}
		}

		public float ReachOffset2
		{
			get
			{
				return _ReachOffset2;
			}
			set
			{
				_ReachOffset2 = value;
			}
		}

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorStateID == STATE_Climb_1m)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleStart)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleStart)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleStart)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_Climb_1m_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleStart_Climb_1m)
				{
					return true;
				}
				return false;
			}
		}

		public Climb_1m()
		{
			_Category = 5;
			_Priority = 30f;
			_ActionAlias = "Jump";
			_OverrideLayers = true;
			mIsStartable = true;
		}

		public Climb_1m(MotionController rController)
			: base(rController)
		{
			_Category = 5;
			_Priority = 30f;
			_ActionAlias = "Jump";
			_OverrideLayers = true;
			mIsStartable = true;
		}

		public override bool TestActivate()
		{
			if (!mIsStartable)
			{
				return false;
			}
			if (mMotionLayer.ActiveMotion != null && (mMotionLayer.ActiveMotion._Category == 5 || mMotionLayer.ActiveMotion._Category == 10 || mMotionLayer.ActiveMotion._Category == 11))
			{
				return false;
			}
			if (!mMotionController.IsGrounded)
			{
				return false;
			}
			if (mMotionController.InputSource == null)
			{
				return false;
			}
			if ((_ActionAlias.Length == 0 || mMotionController._InputSource.IsJustPressed(_ActionAlias)) && TestForClimbUp())
			{
				return true;
			}
			return false;
		}

		public override bool TestUpdate()
		{
			if (mIsAnimatorActive && !IsInMotionState)
			{
				mActorController.IsGravityEnabled = true;
				mActorController.ForceGrounding = true;
				mActorController.IsCollsionEnabled = true;
				mActorController.FixGroundPenetration = true;
				mActorController.SetGround(null);
				return false;
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			if (mRaycastHitInfo.collider == null)
			{
				return false;
			}
			mIsExitTriggered = false;
			mClimbable = mRaycastHitInfo.collider.gameObject;
			Vector3 rTo = Quaternion.AngleAxis(180f, mActorController._Transform.up) * mRaycastHitInfo.normal;
			mFaceClimbableNormalAngle = mActorController._Transform.forward.HorizontalAngleTo(rTo, mActorController._Transform.up);
			mFaceClimbableNormalAngleUsed = 0f;
			ClearReachData();
			MotionReachData motionReachData = MotionReachData.Allocate();
			motionReachData.StateID = STATE_Climb_1m;
			motionReachData.StartTime = 0.1f;
			motionReachData.EndTime = 0.2f;
			motionReachData.Power = 3;
			motionReachData.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * _ReachOffset1 + mRaycastHitInfo.normal * _ReachOffset2;
			motionReachData.ReachTargetGround = mActorController.State.Ground;
			mReachData.Add(motionReachData);
			mActorController.IsGravityEnabled = false;
			mActorController.ForceGrounding = false;
			mActorController.FixGroundPenetration = false;
			mActorController.SetGround(mClimbable.transform);
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 950, rAutoClear: true);
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			mClimbable = null;
			mActorController.IsGravityEnabled = true;
			mActorController.ForceGrounding = true;
			mActorController.IsCollsionEnabled = true;
			mActorController.FixGroundPenetration = true;
			mActorController.SetGround(null);
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
			rRotationDelta = Quaternion.identity;
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mVelocity = Vector3.zero;
			mMovement = Vector3.zero;
			mAngularVelocity = Vector3.zero;
			mRotation = Quaternion.identity;
			if (mClimbable == null)
			{
				return;
			}
			int animatorStateID = mMotionLayer._AnimatorStateID;
			float animatorStateNormalizedTime = mMotionLayer._AnimatorStateNormalizedTime;
			mMovement = GetReachMovement();
			if (animatorStateID == STATE_IdleStart)
			{
				mRotation = GetReachRotation(0.6f, 0.9f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
				mActorController.IsCollsionEnabled = false;
			}
			else if (animatorStateID == STATE_Climb_1m)
			{
				mRotation = GetReachRotation(0.4f, 0.55f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
				if (animatorStateNormalizedTime > 2f)
				{
					mActorController.IsCollsionEnabled = true;
				}
			}
			else if (animatorStateID == STATE_IdlePose)
			{
				Deactivate();
			}
		}

		public override void OnMessageReceived(IMessage rMessage)
		{
			if (rMessage != null && rMessage is NavigationMessage && rMessage.ID == NavigationMessage.MSG_NAVIGATE_CLIMB && !mIsActive && mMotionController.IsGrounded && TestForClimbUp())
			{
				rMessage.Recipient = this;
				rMessage.IsHandled = true;
				mMotionController.ActivateMotion(this);
			}
		}

		public virtual bool TestForClimbUp()
		{
			if (mMotionController._InputSource != null && Mathf.Abs(mMotionController._InputSource.InputFromAvatarAngle) > 100f)
			{
				return false;
			}
			if (!RaycastExt.GetForwardEdge(mActorController._Transform, _MaxDistance, _MaxHeight, _ClimbableLayers, out mRaycastHitInfo))
			{
				return false;
			}
			Vector3 vector = mActorController._Transform.InverseTransformPoint(mRaycastHitInfo.point);
			if (vector.y + mActorController.State.GroundSurfaceDistance < _MinHeight - 0.01f)
			{
				return false;
			}
			if (vector.z < _MinDistance)
			{
				return false;
			}
			return true;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_Climb_1m)
			{
				return true;
			}
			if (rStateID == STATE_IdleStart)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_Climb_1m)
			{
				return true;
			}
			if (rStateID == STATE_IdleStart)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleStart)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleStart)
			{
				return true;
			}
			if (rTransitionID == TRANS_Climb_1m_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleStart_Climb_1m)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_IdleStart = mMotionController.AddAnimatorName("Entry -> Base Layer.Climb_1m-SM.IdleStart");
			TRANS_AnyState_IdleStart = mMotionController.AddAnimatorName("AnyState -> Base Layer.Climb_1m-SM.IdleStart");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.Climb_1m-SM.IdlePose");
			STATE_Climb_1m = mMotionController.AddAnimatorName("Base Layer.Climb_1m-SM.Climb_1m");
			TRANS_Climb_1m_IdlePose = mMotionController.AddAnimatorName("Base Layer.Climb_1m-SM.Climb_1m -> Base Layer.Climb_1m-SM.IdlePose");
			STATE_IdleStart = mMotionController.AddAnimatorName("Base Layer.Climb_1m-SM.IdleStart");
			TRANS_IdleStart_Climb_1m = mMotionController.AddAnimatorName("Base Layer.Climb_1m-SM.IdleStart -> Base Layer.Climb_1m-SM.Climb_1m");
		}
	}
}
