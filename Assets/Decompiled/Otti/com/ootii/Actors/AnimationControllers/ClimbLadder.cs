using UnityEngine;
using com.ootii.Geometry;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Climb Ladder")]
	[MotionDescription("Allows for climbing up and down ladders. Looks good for a basic wall climb too. The default spacing for rungs is 0.32.")]
	public class ClimbLadder : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 1500;

		public const int PHASE_START_JUMP = 1504;

		public const int PHASE_START_TOP = 1505;

		public const int PHASE_START_TOP_TURN = 1506;

		public const int PHASE_EXIT_TOP = 1520;

		public const int PHASE_EXIT_BOTTOM = 1510;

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

		protected int mStartState = 1500;

		protected GameObject mClimbable;

		protected Vector3 mLocalClimbableNormal = Vector3.zero;

		protected float mFaceClimbableNormalAngle;

		protected float mFaceClimbableNormalAngleUsed;

		protected Vector3 mLastGrabPoint = Vector3.zero;

		protected bool mIsExitTriggered;

		protected int mStoredStance;

		protected RaycastHit mRaycastHitInfo = RaycastExt.EmptyHitInfo;

		public static int TRANS_EntryState_LadderBottomOn = -1;

		public static int TRANS_AnyState_LadderBottomOn = -1;

		public static int TRANS_EntryState_IdleTurn180L = -1;

		public static int TRANS_AnyState_IdleTurn180L = -1;

		public static int TRANS_EntryState_LadderTopOn = -1;

		public static int TRANS_AnyState_LadderTopOn = -1;

		public static int TRANS_EntryState_JumpToClimb = -1;

		public static int TRANS_AnyState_JumpToClimb = -1;

		public static int STATE_LadderBottomOn = -1;

		public static int TRANS_LadderBottomOn_LadderUp = -1;

		public static int STATE_LadderUp = -1;

		public static int TRANS_LadderUp_LadderDown = -1;

		public static int TRANS_LadderUp_LadderPose = -1;

		public static int TRANS_LadderUp_ClimbToIdle = -1;

		public static int STATE_LadderDown = -1;

		public static int TRANS_LadderDown_LadderBottomOff = -1;

		public static int TRANS_LadderDown_LadderUp = -1;

		public static int TRANS_LadderDown_LadderPose = -1;

		public static int STATE_LadderBottomOff = -1;

		public static int TRANS_LadderBottomOff_IdlePose = -1;

		public static int STATE_LadderPose = -1;

		public static int TRANS_LadderPose_LadderDown = -1;

		public static int TRANS_LadderPose_LadderUp = -1;

		public static int STATE_IdlePose = -1;

		public static int STATE_ClimbToIdle = -1;

		public static int TRANS_ClimbToIdle_IdlePose = -1;

		public static int STATE_LadderTopOn = -1;

		public static int TRANS_LadderTopOn_LadderDown = -1;

		public static int STATE_IdleTurn180L = -1;

		public static int TRANS_IdleTurn180L_LadderTopOn = -1;

		public static int STATE_JumpToClimb = -1;

		public static int TRANS_JumpToClimb_LadderPose = -1;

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
				if (animatorStateID == STATE_LadderBottomOn)
				{
					return true;
				}
				if (animatorStateID == STATE_LadderUp)
				{
					return true;
				}
				if (animatorStateID == STATE_LadderDown)
				{
					return true;
				}
				if (animatorStateID == STATE_LadderBottomOff)
				{
					return true;
				}
				if (animatorStateID == STATE_LadderPose)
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
				if (animatorStateID == STATE_LadderTopOn)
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
				if (animatorTransitionID == TRANS_EntryState_LadderBottomOn)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_LadderBottomOn)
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
				if (animatorTransitionID == TRANS_EntryState_LadderTopOn)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_LadderTopOn)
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
				if (animatorTransitionID == TRANS_LadderBottomOn_LadderUp)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderUp_LadderDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderUp_LadderPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderUp_ClimbToIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderDown_LadderBottomOff)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderDown_LadderUp)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderDown_LadderPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderBottomOff_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderPose_LadderDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderPose_LadderUp)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbToIdle_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_LadderTopOn_LadderDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180L_LadderTopOn)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpToClimb_LadderPose)
				{
					return true;
				}
				return false;
			}
		}

		public ClimbLadder()
		{
			_Category = 11;
			_Priority = 40f;
			_ActionAlias = "Jump";
			_OverrideLayers = true;
			mIsStartable = true;
		}

		public ClimbLadder(MotionController rController)
			: base(rController)
		{
			_Category = 11;
			_Priority = 40f;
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
						mStartState = 1500;
						return true;
					}
					if (TestForClimbDownBack())
					{
						mStartState = 1505;
						return true;
					}
					if (TestForClimbDownForward())
					{
						mStartState = 1506;
						return true;
					}
				}
			}
			else if (TestForClimbInAir())
			{
				mStartState = 1504;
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
			mActorController.State.Stance = 6;
			mClimbable = mRaycastHitInfo.collider.gameObject;
			mLocalClimbableNormal = mClimbable.transform.InverseTransformDirection(mRaycastHitInfo.normal);
			Vector3 rTo = Quaternion.AngleAxis(180f, mActorController._Transform.up) * mRaycastHitInfo.normal;
			mFaceClimbableNormalAngle = mActorController._Transform.forward.HorizontalAngleTo(rTo, mActorController._Transform.up);
			mFaceClimbableNormalAngleUsed = 0f;
			ClearReachData();
			if (mStartState == 1500)
			{
				MotionReachData motionReachData = MotionReachData.Allocate();
				motionReachData.StateID = STATE_LadderBottomOn;
				motionReachData.StartTime = 0f;
				motionReachData.EndTime = 0.9f;
				motionReachData.Power = 3;
				motionReachData.ReachTarget = mRaycastHitInfo.point - mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * 0f + mRaycastHitInfo.normal * _ReachOffset1;
				motionReachData.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData);
			}
			else if (mStartState == 1505)
			{
				MotionReachData motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_LadderTopOn;
				motionReachData2.StartTime = 0.5f;
				motionReachData2.EndTime = 0.7f;
				motionReachData2.Power = 4;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * _ReachOffset2 + mRaycastHitInfo.normal * _ReachOffset3;
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
				motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_LadderTopOn;
				motionReachData2.StartTime = 0.75f;
				motionReachData2.EndTime = 0.95f;
				motionReachData2.Power = 3;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * _ReachOffset4 + mRaycastHitInfo.normal * _ReachOffset5;
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
			}
			else if (mStartState == 1506)
			{
				MotionReachData motionReachData3 = MotionReachData.Allocate();
				motionReachData3.StateID = STATE_LadderTopOn;
				motionReachData3.StartTime = 0.5f;
				motionReachData3.EndTime = 0.7f;
				motionReachData3.Power = 4;
				motionReachData3.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * _ReachOffset2 + mRaycastHitInfo.normal * _ReachOffset3;
				motionReachData3.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData3);
				motionReachData3 = MotionReachData.Allocate();
				motionReachData3.StateID = STATE_LadderTopOn;
				motionReachData3.StartTime = 0.75f;
				motionReachData3.EndTime = 0.95f;
				motionReachData3.Power = 3;
				motionReachData3.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * mActorController._MaxStepHeight + mActorController._Transform.up * _ReachOffset4 + mRaycastHitInfo.normal * _ReachOffset5;
				motionReachData3.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData3);
			}
			else if (mStartState == 1504)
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
			if (mActorController.State.Stance == 6)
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
			if ((animatorStateID == STATE_LadderPose || animatorStateID == STATE_LadderUp || animatorStateID == STATE_LadderDown) && _ActionAlias.Length > 0 && mMotionController._InputSource.IsJustPressed(_ActionAlias))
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
			else if (animatorStateID == STATE_LadderTopOn)
			{
				mRotation = GetReachRotation(0.6f, 0.9f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
				if (animatorStateNormalizedTime > 0.4f)
				{
					mActorController.IsCollsionEnabled = false;
				}
			}
			else if (animatorStateID == STATE_LadderBottomOn)
			{
				mRotation = GetReachRotation(0.2f, 0.8f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
			}
			else if (animatorStateID == STATE_LadderUp)
			{
				if (!mIsExitTriggered && TestForTopExit())
				{
					mIsExitTriggered = true;
					MotionReachData motionReachData = MotionReachData.Allocate();
					motionReachData.StateID = STATE_ClimbToIdle;
					motionReachData.StartTime = 0.4f;
					motionReachData.EndTime = 0.55f;
					motionReachData.Power = 3;
					motionReachData.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.up * _ReachOffset6 + mActorController._Transform.forward * _ReachOffset7;
					motionReachData.ReachTargetGround = mActorController.State.Ground;
					mReachData.Add(motionReachData);
					mActorController.IsCollsionEnabled = false;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1520, rAutoClear: true);
				}
				if (!mIsExitTriggered)
				{
					mActorController.IsCollsionEnabled = true;
					if (!RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.up * _DetachTestHeight, mActorController._Transform.forward, out mRaycastHitInfo, _MaxDistance, _ClimbableLayers, mActorController._Transform))
					{
						Deactivate();
					}
				}
			}
			else if (animatorStateID == STATE_LadderDown)
			{
				mActorController.IsCollsionEnabled = true;
				if (!mIsExitTriggered && mActorController.State.Ground != null && mActorController.State.GroundSurfaceDirectDistance > 0f && mActorController.State.GroundSurfaceDirectDistance < 0.2f)
				{
					mIsExitTriggered = true;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1510, rAutoClear: true);
				}
				if (!mIsExitTriggered)
				{
					Vector3 rRayStart = mActorController._Transform.position + mActorController._Transform.up * _DetachTestHeight;
					if (!RaycastExt.SafeRaycast(rRayStart, mActorController._Transform.forward, out mRaycastHitInfo, _MaxDistance, _ClimbableLayers, mActorController._Transform))
					{
						RaycastExt.SafeRaycast(rRayStart, mActorController._Transform.forward, out mRaycastHitInfo, _MaxDistance, _ClimbableLayers, mActorController._Transform);
						Deactivate();
					}
				}
			}
			else if (animatorStateID == STATE_IdlePose)
			{
				Deactivate();
			}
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
			if (!RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.up * mActorController._MaxStepHeight, mMotionController._Transform.forward, rDistance: _MaxDistance, rHitInfo: out mRaycastHitInfo, rLayerMask: _ClimbableLayers, rIgnore: mActorController._Transform))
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

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_LadderBottomOn)
			{
				return true;
			}
			if (rStateID == STATE_LadderUp)
			{
				return true;
			}
			if (rStateID == STATE_LadderDown)
			{
				return true;
			}
			if (rStateID == STATE_LadderBottomOff)
			{
				return true;
			}
			if (rStateID == STATE_LadderPose)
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
			if (rStateID == STATE_LadderTopOn)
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
			if (rStateID == STATE_LadderBottomOn)
			{
				return true;
			}
			if (rStateID == STATE_LadderUp)
			{
				return true;
			}
			if (rStateID == STATE_LadderDown)
			{
				return true;
			}
			if (rStateID == STATE_LadderBottomOff)
			{
				return true;
			}
			if (rStateID == STATE_LadderPose)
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
			if (rStateID == STATE_LadderTopOn)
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
			if (rTransitionID == TRANS_EntryState_LadderBottomOn)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_LadderBottomOn)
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
			if (rTransitionID == TRANS_EntryState_LadderTopOn)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_LadderTopOn)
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
			if (rTransitionID == TRANS_LadderBottomOn_LadderUp)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderUp_LadderDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderUp_LadderPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderUp_ClimbToIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderDown_LadderBottomOff)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderDown_LadderUp)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderDown_LadderPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderBottomOff_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderPose_LadderDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderPose_LadderUp)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbToIdle_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_LadderTopOn_LadderDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180L_LadderTopOn)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpToClimb_LadderPose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_LadderBottomOn = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbLadder-SM.LadderBottomOn");
			TRANS_AnyState_LadderBottomOn = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbLadder-SM.LadderBottomOn");
			TRANS_EntryState_IdleTurn180L = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbLadder-SM.IdleTurn180L");
			TRANS_AnyState_IdleTurn180L = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbLadder-SM.IdleTurn180L");
			TRANS_EntryState_LadderTopOn = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbLadder-SM.LadderTopOn");
			TRANS_AnyState_LadderTopOn = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbLadder-SM.LadderTopOn");
			TRANS_EntryState_JumpToClimb = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbLadder-SM.JumpToClimb");
			TRANS_AnyState_JumpToClimb = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbLadder-SM.JumpToClimb");
			STATE_LadderBottomOn = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderBottomOn");
			TRANS_LadderBottomOn_LadderUp = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderBottomOn -> Base Layer.ClimbLadder-SM.LadderUp");
			STATE_LadderUp = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderUp");
			TRANS_LadderUp_LadderDown = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderUp -> Base Layer.ClimbLadder-SM.LadderDown");
			TRANS_LadderUp_LadderPose = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderUp -> Base Layer.ClimbLadder-SM.LadderPose");
			TRANS_LadderUp_ClimbToIdle = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderUp -> Base Layer.ClimbLadder-SM.ClimbToIdle");
			STATE_LadderDown = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderDown");
			TRANS_LadderDown_LadderBottomOff = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderDown -> Base Layer.ClimbLadder-SM.LadderBottomOff");
			TRANS_LadderDown_LadderUp = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderDown -> Base Layer.ClimbLadder-SM.LadderUp");
			TRANS_LadderDown_LadderPose = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderDown -> Base Layer.ClimbLadder-SM.LadderPose");
			STATE_LadderBottomOff = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderBottomOff");
			TRANS_LadderBottomOff_IdlePose = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderBottomOff -> Base Layer.ClimbLadder-SM.IdlePose");
			STATE_LadderPose = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderPose");
			TRANS_LadderPose_LadderDown = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderPose -> Base Layer.ClimbLadder-SM.LadderDown");
			TRANS_LadderPose_LadderUp = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderPose -> Base Layer.ClimbLadder-SM.LadderUp");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.IdlePose");
			STATE_ClimbToIdle = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.ClimbToIdle");
			TRANS_ClimbToIdle_IdlePose = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.ClimbToIdle -> Base Layer.ClimbLadder-SM.IdlePose");
			STATE_LadderTopOn = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderTopOn");
			TRANS_LadderTopOn_LadderDown = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.LadderTopOn -> Base Layer.ClimbLadder-SM.LadderDown");
			STATE_IdleTurn180L = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.IdleTurn180L");
			TRANS_IdleTurn180L_LadderTopOn = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.IdleTurn180L -> Base Layer.ClimbLadder-SM.LadderTopOn");
			STATE_JumpToClimb = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.JumpToClimb");
			TRANS_JumpToClimb_LadderPose = mMotionController.AddAnimatorName("Base Layer.ClimbLadder-SM.JumpToClimb -> Base Layer.ClimbLadder-SM.LadderPose");
		}
	}
}
