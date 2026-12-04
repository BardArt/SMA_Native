using UnityEngine;
using com.ootii.Geometry;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Climb Wall")]
	[MotionDescription("Allows for climbing up and down walls.")]
	public class ClimbWall : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 1600;

		public const int PHASE_START_JUMP = 1604;

		public const int PHASE_START_TOP = 1605;

		public const int PHASE_START_TOP_TURN = 1606;

		public const int PHASE_EXIT_TOP = 1620;

		public const int PHASE_EXIT_BOTTOM = 1610;

		public float _MinHeight = 2f;

		public float _MinDistance = 0.2f;

		public float _MaxDistance = 0.75f;

		public float _TopExitTestHeight = 1.6f;

		public float _DetachTestHeight = 1f;

		public float _MinGroundDistance = 1.3f;

		public float _MinRegrabDistance = 2f;

		public int _ClimbableLayers = 1;

		public float _ReachOffset1 = 0.35f;

		public float _ReachOffset2 = -0.8f;

		public float _ReachOffset3 = 0.25f;

		public float _ReachOffset4 = -1.55f;

		public float _ReachOffset5 = 0.3f;

		public float _ReachOffset6 = 0.02f;

		public float _ReachOffset7 = 0.3f;

		protected int mStartState = 1600;

		protected GameObject mClimbable;

		protected Vector3 mLocalClimbableNormal = Vector3.zero;

		protected float mFaceClimbableNormalAngle;

		protected float mFaceClimbableNormalAngleUsed;

		protected Vector3 mLastGrabPoint = Vector3.zero;

		protected bool mIsExitTriggered;

		protected int mStoredStance;

		protected RaycastHit mRaycastHitInfo = RaycastExt.EmptyHitInfo;

		public static int TRANS_EntryState_ScaleWallBottomOn = -1;

		public static int TRANS_AnyState_ScaleWallBottomOn = -1;

		public static int TRANS_EntryState_ScaleWallTopOn = -1;

		public static int TRANS_AnyState_ScaleWallTopOn = -1;

		public static int TRANS_EntryState_IdleTurn180L = -1;

		public static int TRANS_AnyState_IdleTurn180L = -1;

		public static int TRANS_EntryState_JumpToClimb = -1;

		public static int TRANS_AnyState_JumpToClimb = -1;

		public static int STATE_ScaleWallBottomOn = -1;

		public static int TRANS_ScaleWallBottomOn_ScaleWallUp = -1;

		public static int STATE_ScaleWallUp = -1;

		public static int TRANS_ScaleWallUp_ScaleWallDown = -1;

		public static int TRANS_ScaleWallUp_ScaleWallPose = -1;

		public static int TRANS_ScaleWallUp_ClimbToIdle = -1;

		public static int STATE_ScaleWallDown = -1;

		public static int TRANS_ScaleWallDown_ScaleWallBottomOff = -1;

		public static int TRANS_ScaleWallDown_ScaleWallUp = -1;

		public static int TRANS_ScaleWallDown_ScaleWallPose = -1;

		public static int STATE_ScaleWallBottomOff = -1;

		public static int TRANS_ScaleWallBottomOff_IdlePose = -1;

		public static int STATE_ScaleWallPose = -1;

		public static int TRANS_ScaleWallPose_ScaleWallDown = -1;

		public static int TRANS_ScaleWallPose_ScaleWallUp = -1;

		public static int STATE_IdlePose = -1;

		public static int STATE_ClimbToIdle = -1;

		public static int TRANS_ClimbToIdle_IdlePose = -1;

		public static int STATE_ScaleWallTopOn = -1;

		public static int TRANS_ScaleWallTopOn_ScaleWallDown = -1;

		public static int STATE_IdleTurn180L = -1;

		public static int TRANS_IdleTurn180L_ScaleWallTopOn = -1;

		public static int STATE_JumpToClimb = -1;

		public static int TRANS_JumpToClimb_ScaleWallPose = -1;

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

		public float TopExitTestHeight
		{
			get
			{
				return _TopExitTestHeight;
			}
			set
			{
				_TopExitTestHeight = value;
			}
		}

		public float DetachTestHeight
		{
			get
			{
				return _DetachTestHeight;
			}
			set
			{
				_DetachTestHeight = value;
			}
		}

		public float MinGroundDistance
		{
			get
			{
				return _MinGroundDistance;
			}
			set
			{
				_MinGroundDistance = value;
			}
		}

		public float MinRegrabDistance
		{
			get
			{
				return _MinRegrabDistance;
			}
			set
			{
				_MinRegrabDistance = value;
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

		public float ReachOffset3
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

		public float ReachOffset4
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

		public float ReachOffset5
		{
			get
			{
				return _ReachOffset5;
			}
			set
			{
				_ReachOffset5 = value;
			}
		}

		public float ReachOffset6
		{
			get
			{
				return _ReachOffset6;
			}
			set
			{
				_ReachOffset6 = value;
			}
		}

		public float ReachOffset7
		{
			get
			{
				return _ReachOffset7;
			}
			set
			{
				_ReachOffset7 = value;
			}
		}

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_ScaleWallBottomOn)
				{
					return true;
				}
				if (animatorStateID == STATE_ScaleWallUp)
				{
					return true;
				}
				if (animatorStateID == STATE_ScaleWallDown)
				{
					return true;
				}
				if (animatorStateID == STATE_ScaleWallBottomOff)
				{
					return true;
				}
				if (animatorStateID == STATE_ScaleWallPose)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorStateID == STATE_ClimbToIdle)
				{
					return true;
				}
				if (animatorStateID == STATE_ScaleWallTopOn)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleTurn180L)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpToClimb)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_ScaleWallBottomOn)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_ScaleWallBottomOn)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_ScaleWallTopOn)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_ScaleWallTopOn)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_JumpToClimb)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_JumpToClimb)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallBottomOn_ScaleWallUp)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallUp_ScaleWallDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallUp_ScaleWallPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallUp_ClimbToIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallDown_ScaleWallBottomOff)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallDown_ScaleWallUp)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallDown_ScaleWallPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallBottomOff_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallPose_ScaleWallDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallPose_ScaleWallUp)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbToIdle_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ScaleWallTopOn_ScaleWallDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180L_ScaleWallTopOn)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpToClimb_ScaleWallPose)
				{
					return true;
				}
				return false;
			}
		}

		public ClimbWall()
		{
			_Category = 10;
			_Priority = 20f;
			_ActionAlias = "Jump";
			_OverrideLayers = true;
			mIsStartable = true;
		}

		public ClimbWall(MotionController rController)
			: base(rController)
		{
			_Category = 10;
			_Priority = 20f;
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
			if (mMotionController.IsGrounded)
			{
				if (_ActionAlias.Length == 0 || (mMotionController._InputSource != null && mMotionController._InputSource.IsJustPressed(_ActionAlias)))
				{
					mLastGrabPoint = Vector3.zero;
					if (TestForClimbUp())
					{
						mStartState = 1600;
						return true;
					}
					if (TestForClimbDownBack())
					{
						mStartState = 1605;
						return true;
					}
					if (TestForClimbDownForward())
					{
						mStartState = 1606;
						return true;
					}
				}
			}
			else if (TestForClimbInAir())
			{
				mStartState = 1604;
				return true;
			}
			return false;
		}

		public override bool TestUpdate()
		{
			if (mIsAnimatorActive && !IsInMotionState)
			{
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
			mStoredStance = mActorController.State.Stance;
			mActorController.State.Stance = 7;
			mClimbable = mRaycastHitInfo.collider.gameObject;
			mLocalClimbableNormal = mClimbable.transform.InverseTransformDirection(mRaycastHitInfo.normal);
			Vector3 rTo = Quaternion.AngleAxis(180f, mActorController._Transform.up) * mRaycastHitInfo.normal;
			mFaceClimbableNormalAngle = mActorController._Transform.forward.HorizontalAngleTo(rTo, mActorController._Transform.up);
			mFaceClimbableNormalAngleUsed = 0f;
			ClearReachData();
			if (mStartState == 1600)
			{
				MotionReachData motionReachData = MotionReachData.Allocate();
				motionReachData.StateID = STATE_ScaleWallBottomOn;
				motionReachData.StartTime = 0f;
				motionReachData.EndTime = 0.9f;
				motionReachData.Power = 3;
				motionReachData.ReachTarget = mRaycastHitInfo.point - mActorController._Transform.up * _MinHeight + mRaycastHitInfo.normal * _ReachOffset1;
				motionReachData.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData);
			}
			else if (mStartState == 1605)
			{
				MotionReachData motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_ScaleWallTopOn;
				motionReachData2.StartTime = 0.4f;
				motionReachData2.EndTime = 0.7f;
				motionReachData2.Power = 4;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * _ReachOffset2 + mRaycastHitInfo.normal * _ReachOffset3;
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
				motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_ScaleWallTopOn;
				motionReachData2.StartTime = 0.75f;
				motionReachData2.EndTime = 0.9f;
				motionReachData2.Power = 3;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * _ReachOffset4 + mRaycastHitInfo.normal * _ReachOffset5;
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
			}
			else if (mStartState == 1606)
			{
				MotionReachData motionReachData3 = MotionReachData.Allocate();
				motionReachData3.StateID = STATE_ScaleWallTopOn;
				motionReachData3.StartTime = 0.5f;
				motionReachData3.EndTime = 0.7f;
				motionReachData3.Power = 4;
				motionReachData3.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * _ReachOffset2 + mRaycastHitInfo.normal * _ReachOffset3;
				motionReachData3.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData3);
				motionReachData3 = MotionReachData.Allocate();
				motionReachData3.StateID = STATE_ScaleWallTopOn;
				motionReachData3.StartTime = 0.75f;
				motionReachData3.EndTime = 0.9f;
				motionReachData3.Power = 3;
				motionReachData3.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * _ReachOffset4 + mRaycastHitInfo.normal * _ReachOffset5;
				motionReachData3.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData3);
			}
			else if (mStartState == 1604)
			{
				MotionReachData motionReachData4 = MotionReachData.Allocate();
				motionReachData4.TransitionID = TRANS_EntryState_JumpToClimb;
				motionReachData4.StartTime = 0f;
				motionReachData4.EndTime = 0.95f;
				motionReachData4.Power = 2;
				motionReachData4.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mRaycastHitInfo.normal * 0.55f + mActorController._Transform.up * -0.7f;
				motionReachData4.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData4);
				motionReachData4 = MotionReachData.Allocate();
				motionReachData4.StateID = STATE_JumpToClimb;
				motionReachData4.StartTime = 0f;
				motionReachData4.EndTime = 0.4f;
				motionReachData4.Power = 2;
				motionReachData4.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mRaycastHitInfo.normal * 0.55f + mActorController._Transform.up * -0.65f;
				motionReachData4.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData4);
				motionReachData4 = MotionReachData.Allocate();
				motionReachData4.StateID = STATE_JumpToClimb;
				motionReachData4.StartTime = 0.5f;
				motionReachData4.EndTime = 0.7f;
				motionReachData4.Power = 4;
				motionReachData4.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mRaycastHitInfo.normal * 0.55f + mActorController._Transform.up * -0.65f;
				motionReachData4.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData4);
				motionReachData4 = MotionReachData.Allocate();
				motionReachData4.StateID = STATE_JumpToClimb;
				motionReachData4.StartTime = 0.8f;
				motionReachData4.EndTime = 1.2f;
				motionReachData4.Power = 2;
				motionReachData4.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mRaycastHitInfo.normal * 0.35f + mActorController._Transform.up * -0.65f;
				motionReachData4.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData4);
			}
			mActorController.IsGravityEnabled = false;
			mActorController.ForceGrounding = false;
			mActorController.FixGroundPenetration = false;
			mActorController.SetGround(mClimbable.transform);
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, mStartState, rAutoClear: true);
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			mClimbable = null;
			if (mActorController.State.Stance == 7)
			{
				mActorController.State.Stance = mStoredStance;
			}
			mActorController.IsGravityEnabled = true;
			mActorController.ForceGrounding = true;
			mActorController.IsCollsionEnabled = true;
			mActorController.FixGroundPenetration = true;
			mActorController.SetGround(null);
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
			if (mMotionLayer._AnimatorStateID != STATE_IdleTurn180L)
			{
				rRotationDelta = Quaternion.identity;
			}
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
			if ((animatorStateID == STATE_ScaleWallPose || animatorStateID == STATE_ScaleWallUp || animatorStateID == STATE_ScaleWallDown) && ((_ActionAlias.Length > 0 && mMotionController._InputSource.IsJustPressed(_ActionAlias)) || mMotionController._InputSource.IsJustPressed("Jump")))
			{
				mLastGrabPoint = mActorController._Transform.position;
				Deactivate();
			}
			else if (animatorStateID == STATE_IdleTurn180L)
			{
				if (animatorStateNormalizedTime > 0.7f)
				{
					Vector3 vector = mClimbable.transform.TransformDirection(mLocalClimbableNormal);
					Vector3 rTo = Quaternion.AngleAxis(180f, mActorController._Transform.up) * vector;
					mFaceClimbableNormalAngle = mActorController._Transform.forward.HorizontalAngleTo(rTo, mActorController._Transform.up);
					mFaceClimbableNormalAngleUsed = 0f;
				}
			}
			else if (animatorStateID == STATE_JumpToClimb)
			{
				mRotation = GetReachRotation(0.6f, 0.9f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
			}
			else if (animatorStateID == STATE_ScaleWallTopOn)
			{
				mRotation = GetReachRotation(0.6f, 0.9f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
				if (animatorStateNormalizedTime > 0.4f)
				{
					mActorController.IsCollsionEnabled = false;
				}
			}
			else if (animatorStateID == STATE_ScaleWallBottomOn)
			{
				mRotation = GetReachRotation(0.2f, 0.8f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
			}
			else if (animatorStateID == STATE_ScaleWallUp)
			{
				if (!mIsExitTriggered && TestForTopExit())
				{
					mIsExitTriggered = true;
					MotionReachData motionReachData = MotionReachData.Allocate();
					motionReachData = MotionReachData.Allocate();
					motionReachData.StateID = STATE_ClimbToIdle;
					motionReachData.StartTime = 0.4f;
					motionReachData.EndTime = 0.55f;
					motionReachData.Power = 4;
					motionReachData.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * _ReachOffset6 + mActorController._Transform.forward * _ReachOffset7;
					motionReachData.ReachTargetGround = mActorController.State.Ground;
					mReachData.Add(motionReachData);
					mActorController.IsCollsionEnabled = false;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1620, rAutoClear: true);
				}
				if (!mIsExitTriggered)
				{
					mActorController.IsCollsionEnabled = true;
					if (!RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.up * _DetachTestHeight, mMotionController._Transform.forward, out mRaycastHitInfo, _MaxDistance, _ClimbableLayers, mActorController._Transform))
					{
						Deactivate();
					}
				}
			}
			else if (animatorStateID == STATE_ScaleWallDown)
			{
				mActorController.IsCollsionEnabled = true;
				if (!mIsExitTriggered && mActorController.State.Ground != null && mActorController.State.GroundSurfaceDirectDistance > 0f && mActorController.State.GroundSurfaceDirectDistance < 0.2f)
				{
					mIsExitTriggered = true;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1610, rAutoClear: true);
				}
				if (!mIsExitTriggered && !RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.up * _DetachTestHeight, mMotionController._Transform.forward, out mRaycastHitInfo, _MaxDistance, _ClimbableLayers, mActorController._Transform))
				{
					Deactivate();
				}
			}
			else if (animatorStateID == STATE_IdlePose)
			{
				Deactivate();
			}
		}

		public virtual bool TestForClimbInAir()
		{
			if (mActorController.State.GroundSurfaceDirectDistance > 0f && mActorController.State.GroundSurfaceDirectDistance < _MinGroundDistance)
			{
				return false;
			}
			Vector3 rRayStart = mActorController._Transform.position + mActorController._Transform.up * mActorController._MaxStepHeight;
			Vector3 forward = mMotionController._Transform.forward;
			float maxDistance = _MaxDistance;
			if (!RaycastExt.SafeRaycast(rRayStart, forward, out mRaycastHitInfo, maxDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			if (!RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.up * mActorController.Height, forward, maxDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			if (Vector3.Distance(mActorController._Transform.position, mLastGrabPoint) < _MinRegrabDistance)
			{
				return false;
			}
			return true;
		}

		public virtual bool TestForClimbUp()
		{
			if (Mathf.Abs(mMotionController._InputSource.InputFromAvatarAngle) > 100f)
			{
				return false;
			}
			Vector3 rRayStart = mActorController._Transform.position + mActorController._Transform.up * mActorController._MaxStepHeight;
			Vector3 forward = mMotionController._Transform.forward;
			float maxDistance = _MaxDistance;
			if (!RaycastExt.SafeRaycast(rRayStart, forward, out mRaycastHitInfo, maxDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			if (!RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.up * _MinHeight, forward, out mRaycastHitInfo, maxDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			if (mRaycastHitInfo.distance < _MinDistance || mRaycastHitInfo.distance > _MaxDistance)
			{
				return false;
			}
			return true;
		}

		public virtual bool TestForClimbDownBack()
		{
			if (RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.rotation * new Vector3(0f, mActorController._MaxStepHeight, 0f), -mMotionController._Transform.forward, rDistance: _MaxDistance, rHitInfo: out mRaycastHitInfo, rLayerMask: mActorController._CollisionLayers, rIgnore: mActorController._Transform))
			{
				return false;
			}
			if (RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.rotation * new Vector3(0f, mActorController._MaxStepHeight, 0f - _MaxDistance), -mMotionController._Transform.up, rDistance: mActorController._MaxStepHeight + 0.1f, rHitInfo: out mRaycastHitInfo, rLayerMask: mActorController._CollisionLayers, rIgnore: mActorController._Transform))
			{
				return false;
			}
			if (!RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.rotation * new Vector3(0f, 0f - mActorController._MaxStepHeight, 0f - _MaxDistance), mMotionController._Transform.forward, rDistance: _MaxDistance, rHitInfo: out mRaycastHitInfo, rLayerMask: _ClimbableLayers, rIgnore: mActorController._Transform))
			{
				return false;
			}
			if (mRaycastHitInfo.distance > _MaxDistance)
			{
				return false;
			}
			return true;
		}

		public virtual bool TestForClimbDownForward()
		{
			if (RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.rotation * new Vector3(0f, mActorController._MaxStepHeight, 0f), mMotionController._Transform.forward, rDistance: _MaxDistance, rHitInfo: out mRaycastHitInfo, rLayerMask: mActorController._CollisionLayers, rIgnore: mActorController._Transform))
			{
				return false;
			}
			if (RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.rotation * new Vector3(0f, mActorController._MaxStepHeight, _MaxDistance), -mMotionController._Transform.up, rDistance: mActorController._MaxStepHeight + 0.1f, rHitInfo: out mRaycastHitInfo, rLayerMask: mActorController._CollisionLayers, rIgnore: mActorController._Transform))
			{
				return false;
			}
			if (!RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.rotation * new Vector3(0f, 0f - mActorController._MaxStepHeight, _MaxDistance), -mMotionController._Transform.forward, rDistance: _MaxDistance, rHitInfo: out mRaycastHitInfo, rLayerMask: _ClimbableLayers, rIgnore: mActorController._Transform))
			{
				return false;
			}
			if (mRaycastHitInfo.distance > _MaxDistance)
			{
				return false;
			}
			return true;
		}

		public virtual bool TestForTopExit()
		{
			Vector3 rRayStart = mActorController._Transform.position + mActorController._Transform.up * _TopExitTestHeight;
			Vector3 forward = mActorController._Transform.forward;
			float rDistance = 1f;
			if (RaycastExt.SafeRaycast(rRayStart, forward, out mRaycastHitInfo, rDistance, -1, mActorController._Transform))
			{
				return false;
			}
			if (RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.up * _TopExitTestHeight + mActorController._Transform.forward * 1f, -mActorController._Transform.up, rDistance: _TopExitTestHeight, rHitInfo: out mRaycastHitInfo, rLayerMask: -1, rIgnore: mActorController._Transform))
			{
				Vector3 rRayStart2 = mRaycastHitInfo.point - mActorController._Transform.up * 0.01f - mActorController._Transform.forward * 1f;
				forward = mActorController._Transform.forward;
				rDistance = 1.1f;
				if (RaycastExt.SafeRaycast(rRayStart2, forward, out mRaycastHitInfo, rDistance, -1, mActorController._Transform))
				{
					return true;
				}
			}
			return false;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_ScaleWallBottomOn)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallUp)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallDown)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallBottomOff)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallPose)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_ClimbToIdle)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallTopOn)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn180L)
			{
				return true;
			}
			if (rStateID == STATE_JumpToClimb)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_ScaleWallBottomOn)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallUp)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallDown)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallBottomOff)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallPose)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_ClimbToIdle)
			{
				return true;
			}
			if (rStateID == STATE_ScaleWallTopOn)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn180L)
			{
				return true;
			}
			if (rStateID == STATE_JumpToClimb)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_ScaleWallBottomOn)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_ScaleWallBottomOn)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_ScaleWallTopOn)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_ScaleWallTopOn)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_JumpToClimb)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_JumpToClimb)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallBottomOn_ScaleWallUp)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallUp_ScaleWallDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallUp_ScaleWallPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallUp_ClimbToIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallDown_ScaleWallBottomOff)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallDown_ScaleWallUp)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallDown_ScaleWallPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallBottomOff_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallPose_ScaleWallDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallPose_ScaleWallUp)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbToIdle_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_ScaleWallTopOn_ScaleWallDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180L_ScaleWallTopOn)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpToClimb_ScaleWallPose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_ScaleWallBottomOn = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbWall-SM.ScaleWallBottomOn");
			TRANS_AnyState_ScaleWallBottomOn = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbWall-SM.ScaleWallBottomOn");
			TRANS_EntryState_ScaleWallTopOn = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbWall-SM.ScaleWallTopOn");
			TRANS_AnyState_ScaleWallTopOn = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbWall-SM.ScaleWallTopOn");
			TRANS_EntryState_IdleTurn180L = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbWall-SM.IdleTurn180L");
			TRANS_AnyState_IdleTurn180L = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbWall-SM.IdleTurn180L");
			TRANS_EntryState_JumpToClimb = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbWall-SM.JumpToClimb");
			TRANS_AnyState_JumpToClimb = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbWall-SM.JumpToClimb");
			STATE_ScaleWallBottomOn = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallBottomOn");
			TRANS_ScaleWallBottomOn_ScaleWallUp = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallBottomOn -> Base Layer.ClimbWall-SM.ScaleWallUp");
			STATE_ScaleWallUp = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallUp");
			TRANS_ScaleWallUp_ScaleWallDown = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallUp -> Base Layer.ClimbWall-SM.ScaleWallDown");
			TRANS_ScaleWallUp_ScaleWallPose = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallUp -> Base Layer.ClimbWall-SM.ScaleWallPose");
			TRANS_ScaleWallUp_ClimbToIdle = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallUp -> Base Layer.ClimbWall-SM.ClimbToIdle");
			STATE_ScaleWallDown = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallDown");
			TRANS_ScaleWallDown_ScaleWallBottomOff = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallDown -> Base Layer.ClimbWall-SM.ScaleWallBottomOff");
			TRANS_ScaleWallDown_ScaleWallUp = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallDown -> Base Layer.ClimbWall-SM.ScaleWallUp");
			TRANS_ScaleWallDown_ScaleWallPose = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallDown -> Base Layer.ClimbWall-SM.ScaleWallPose");
			STATE_ScaleWallBottomOff = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallBottomOff");
			TRANS_ScaleWallBottomOff_IdlePose = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallBottomOff -> Base Layer.ClimbWall-SM.IdlePose");
			STATE_ScaleWallPose = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallPose");
			TRANS_ScaleWallPose_ScaleWallDown = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallPose -> Base Layer.ClimbWall-SM.ScaleWallDown");
			TRANS_ScaleWallPose_ScaleWallUp = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallPose -> Base Layer.ClimbWall-SM.ScaleWallUp");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.IdlePose");
			STATE_ClimbToIdle = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ClimbToIdle");
			TRANS_ClimbToIdle_IdlePose = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ClimbToIdle -> Base Layer.ClimbWall-SM.IdlePose");
			STATE_ScaleWallTopOn = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallTopOn");
			TRANS_ScaleWallTopOn_ScaleWallDown = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.ScaleWallTopOn -> Base Layer.ClimbWall-SM.ScaleWallDown");
			STATE_IdleTurn180L = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.IdleTurn180L");
			TRANS_IdleTurn180L_ScaleWallTopOn = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.IdleTurn180L -> Base Layer.ClimbWall-SM.ScaleWallTopOn");
			STATE_JumpToClimb = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.JumpToClimb");
			TRANS_JumpToClimb_ScaleWallPose = mMotionController.AddAnimatorName("Base Layer.ClimbWall-SM.JumpToClimb -> Base Layer.ClimbWall-SM.ScaleWallPose");
		}
	}
}
