using UnityEngine;
using com.ootii.Actors.Navigation;
using com.ootii.Geometry;
using com.ootii.Messages;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Climb 1.8 Meters")]
	[MotionDescription("Scaling climb that allows the actor to go up a 1.8m high wall.")]
	public class Climb_1_8m : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 1250;

		public float _MinDistance = 0.25f;

		public float _MaxDistance = 0.825f;

		public float _MinHeight = 1.4f;

		public float _MaxHeight = 2.4f;

		public float _HandGrabOffset = 0.13f;

		public int _ClimbableLayers = 1;

		public Vector3 _ReachOffset1 = new Vector3(0f, -1.6f, -0.1f);

		public Vector3 _ReachOffset2 = new Vector3(0f, 0f, -0.5f);

		public Vector3 _ReachOffset3 = new Vector3(-0.1f, -0.89f, -0.1f);

		public Vector3 _ReachOffset4 = new Vector3(-0.15f, 0.01f, 0.2f);

		protected GameObject mClimbable;

		protected float mFaceClimbableNormalAngle;

		protected float mFaceClimbableNormalAngleUsed;

		protected Vector3 mStartPosition = Vector3.zero;

		protected RaycastHit mRaycastHitInfo = RaycastExt.EmptyHitInfo;

		public static int TRANS_EntryState_LegUpToIdle = -1;

		public static int TRANS_AnyState_LegUpToIdle = -1;

		public static int STATE_IdlePose = -1;

		public static int STATE_LegUpToIdle = -1;

		public static int TRANS_LegUpToIdle_IdlePose = -1;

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

		public float HandGrabOffset
		{
			get
			{
				return _HandGrabOffset;
			}
			set
			{
				_HandGrabOffset = value;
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

		public Vector3 ReachOffset1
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

		public Vector3 ReachOffset2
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

		public Vector3 ReachOffset3
		{
			get
			{
				return _ReachOffset3;
			}
			set
			{
				_ReachOffset3 = value;
			}
		}

		public Vector3 ReachOffset4
		{
			get
			{
				return _ReachOffset4;
			}
			set
			{
				_ReachOffset4 = value;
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
				if (animatorStateID == STATE_LegUpToIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_LegUpToIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_LegUpToIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LegUpToIdle_IdlePose)
				{
					return true;
				}
				return false;
			}
		}

		public Climb_1_8m()
		{
			_Category = 5;
			_Priority = 30f;
			_ActionAlias = "Jump";
			_OverrideLayers = true;
			mIsStartable = true;
		}

		public Climb_1_8m(MotionController rController)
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
			bool result = false;
			if (_ActionAlias.Length == 0 || mMotionController.InputSource.IsJustPressed(_ActionAlias))
			{
				result = TestForClimbUp();
			}
			return result;
		}

		public override bool TestUpdate()
		{
			if ((mIsAnimatorActive && !IsInMotionState) || mMotionLayer._AnimatorStateID == STATE_IdlePose)
			{
				mActorController.IsGravityEnabled = true;
				mActorController.ForceGrounding = true;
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
			mStartPosition = mActorController._Transform.position;
			mClimbable = mRaycastHitInfo.collider.gameObject;
			mActorController.IsGravityEnabled = false;
			mActorController.ForceGrounding = false;
			mActorController.FixGroundPenetration = false;
			mActorController.SetGround(mClimbable.transform);
			Vector3 rTo = Quaternion.AngleAxis(180f, mActorController._Transform.up) * mRaycastHitInfo.normal;
			mFaceClimbableNormalAngle = mActorController._Transform.forward.HorizontalAngleTo(rTo, mActorController._Transform.up);
			mFaceClimbableNormalAngleUsed = 0f;
			ClearReachData();
			Quaternion rotation = mActorController._Transform.rotation;
			MotionReachData motionReachData = MotionReachData.Allocate();
			motionReachData.StateID = STATE_LegUpToIdle;
			motionReachData.StartTime = 0f;
			motionReachData.EndTime = 0.224f;
			motionReachData.Power = 2;
			motionReachData.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.rotation * _ReachOffset1 + rotation * _ReachOffset2;
			motionReachData.ReachTargetGround = mActorController.State.Ground;
			mReachData.Add(motionReachData);
			motionReachData = MotionReachData.Allocate();
			motionReachData.StateID = STATE_LegUpToIdle;
			motionReachData.StartTime = 0.35f;
			motionReachData.EndTime = 0.425f;
			motionReachData.Power = 4;
			motionReachData.ReachTarget = mRaycastHitInfo.point + rotation * _ReachOffset3;
			motionReachData.ReachTargetGround = mActorController.State.Ground;
			mReachData.Add(motionReachData);
			motionReachData = MotionReachData.Allocate();
			motionReachData.StateID = STATE_LegUpToIdle;
			motionReachData.StartTime = 0.625f;
			motionReachData.EndTime = 0.725f;
			motionReachData.Power = 4;
			motionReachData.ReachTarget = mRaycastHitInfo.point + rotation * _ReachOffset4;
			motionReachData.ReachTargetGround = mActorController.State.Ground;
			mReachData.Add(motionReachData);
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1250, rAutoClear: true);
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
			if (animatorStateID == STATE_LegUpToIdle)
			{
				mRotation = GetReachRotation(0.4f, 0.55f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
				if (animatorStateNormalizedTime > 0.6f)
				{
					mActorController.IsCollsionEnabled = true;
				}
				else if (animatorStateNormalizedTime > 0.3f)
				{
					mActorController.IsCollsionEnabled = false;
				}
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
			if (_HandGrabOffset > 0f)
			{
				if (!RaycastExt.SafeRaycast(mRaycastHitInfo.point + mRaycastHitInfo.normal * 1f + mActorController._Transform.rotation * new Vector3(_HandGrabOffset, 0f, 0f), -mRaycastHitInfo.normal, out var rHitInfo, 1.1f, _ClimbableLayers, mActorController._Transform))
				{
					return false;
				}
				if (!RaycastExt.SafeRaycast(mRaycastHitInfo.point + mRaycastHitInfo.normal * 1f + mActorController._Transform.rotation * new Vector3(0f - _HandGrabOffset, 0f, 0f), -mRaycastHitInfo.normal, out rHitInfo, 1.1f, _ClimbableLayers, mActorController._Transform))
				{
					return false;
				}
			}
			return true;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_LegUpToIdle)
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
			if (rStateID == STATE_LegUpToIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_LegUpToIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_LegUpToIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_LegUpToIdle_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_LegUpToIdle = mMotionController.AddAnimatorName("Entry -> Base Layer.Climb_1_8m-SM.LegUpToIdle");
			TRANS_AnyState_LegUpToIdle = mMotionController.AddAnimatorName("AnyState -> Base Layer.Climb_1_8m-SM.LegUpToIdle");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.Climb_1_8m-SM.IdlePose");
			STATE_LegUpToIdle = mMotionController.AddAnimatorName("Base Layer.Climb_1_8m-SM.LegUpToIdle");
			TRANS_LegUpToIdle_IdlePose = mMotionController.AddAnimatorName("Base Layer.Climb_1_8m-SM.LegUpToIdle -> Base Layer.Climb_1_8m-SM.IdlePose");
		}
	}
}
