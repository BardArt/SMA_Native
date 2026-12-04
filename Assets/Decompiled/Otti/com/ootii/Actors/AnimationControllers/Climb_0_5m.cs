using UnityEngine;
using com.ootii.Actors.Navigation;
using com.ootii.Geometry;
using com.ootii.Messages;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Climb 0.5 Meters")]
	[MotionDescription("Allows for getting ontop of an object that's roughly 0.5 meter high.")]
	public class Climb_0_5m : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 900;

		public float _MinDistance = 0.2f;

		public float _MaxDistance = 0.65f;

		public float _MinHeight = 0.5f;

		public float _MaxHeight = 0.8f;

		public int _ClimbableLayers = 1;

		public float _ReachOffset1 = 0.02f;

		public float _ReachOffset2 = -0.05f;

		protected GameObject mClimbable;

		protected float mFaceClimbableNormalAngle;

		protected float mFaceClimbableNormalAngleUsed;

		protected bool mIsExitTriggered;

		protected RaycastHit mRaycastHitInfo = RaycastExt.EmptyHitInfo;

		public static int TRANS_EntryState_IdleClimbMid = -1;

		public static int TRANS_AnyState_IdleClimbMid = -1;

		public static int STATE_IdleClimbMid = -1;

		public static int TRANS_IdleClimbMid_ClimbRecoverIdle = -1;

		public static int TRANS_IdleClimbMid_IdlePose = -1;

		public static int STATE_ClimbRecoverIdle = -1;

		public static int STATE_IdlePose = -1;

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
				if (animatorStateID == STATE_IdleClimbMid)
				{
					return true;
				}
				if (animatorStateID == STATE_ClimbRecoverIdle)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleClimbMid)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleClimbMid)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleClimbMid_ClimbRecoverIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleClimbMid_IdlePose)
				{
					return true;
				}
				return false;
			}
		}

		public Climb_0_5m()
		{
			_Category = 5;
			_Priority = 30f;
			_ActionAlias = "Jump";
			_OverrideLayers = true;
			mIsStartable = true;
		}

		public Climb_0_5m(MotionController rController)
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
			motionReachData.StateID = STATE_IdleClimbMid;
			motionReachData.StartTime = 0.2f;
			motionReachData.EndTime = 0.6f;
			motionReachData.Power = 3;
			motionReachData.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * _ReachOffset1 + mRaycastHitInfo.normal * _ReachOffset2;
			motionReachData.ReachTargetGround = mActorController.State.Ground;
			mReachData.Add(motionReachData);
			mActorController.IsGravityEnabled = false;
			mActorController.ForceGrounding = false;
			mActorController.FixGroundPenetration = false;
			mActorController.SetGround(mClimbable.transform);
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 900, rAutoClear: true);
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
			if (animatorStateID == STATE_IdleClimbMid)
			{
				mRotation = GetReachRotation(0.3f, 0.6f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
				if (animatorStateNormalizedTime > 0.6f)
				{
					mActorController.IsCollsionEnabled = true;
				}
				else if (animatorStateNormalizedTime > 0f)
				{
					mActorController.IsCollsionEnabled = false;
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
			if (rStateID == STATE_IdleClimbMid)
			{
				return true;
			}
			if (rStateID == STATE_ClimbRecoverIdle)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_IdleClimbMid)
			{
				return true;
			}
			if (rStateID == STATE_ClimbRecoverIdle)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleClimbMid)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleClimbMid)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleClimbMid_ClimbRecoverIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleClimbMid_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_IdleClimbMid = mMotionController.AddAnimatorName("Entry -> Base Layer.Climb_0_5m-SM.IdleClimbMid");
			TRANS_AnyState_IdleClimbMid = mMotionController.AddAnimatorName("AnyState -> Base Layer.Climb_0_5m-SM.IdleClimbMid");
			STATE_IdleClimbMid = mMotionController.AddAnimatorName("Base Layer.Climb_0_5m-SM.IdleClimbMid");
			TRANS_IdleClimbMid_ClimbRecoverIdle = mMotionController.AddAnimatorName("Base Layer.Climb_0_5m-SM.IdleClimbMid -> Base Layer.Climb_0_5m-SM.ClimbRecoverIdle");
			TRANS_IdleClimbMid_IdlePose = mMotionController.AddAnimatorName("Base Layer.Climb_0_5m-SM.IdleClimbMid -> Base Layer.Climb_0_5m-SM.IdlePose");
			STATE_ClimbRecoverIdle = mMotionController.AddAnimatorName("Base Layer.Climb_0_5m-SM.ClimbRecoverIdle");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.Climb_0_5m-SM.IdlePose");
		}
	}
}
