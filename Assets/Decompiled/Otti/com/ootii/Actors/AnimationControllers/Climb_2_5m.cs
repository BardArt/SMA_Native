using UnityEngine;
using com.ootii.Actors.Navigation;
using com.ootii.Geometry;
using com.ootii.Messages;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Climb 2.5 Meters")]
	[MotionDescription("Scaling climb that allows the actor to go up a 2.5m high wall. The best distance from the wall is 1.32m")]
	public class Climb_2_5m : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 1200;

		public const int PHASE_START_CLOSE = 1205;

		public const int PHASE_TO_TOP = 1210;

		public float _MinDistance = 0.25f;

		public float _MaxDistance = 0.85f;

		public float _MinHeight = 2.4f;

		public float _MaxHeight = 3.1f;

		public float _HandGrabOffset = 0.13f;

		public int _ClimbableLayers = 1;

		public Vector3 _ReachOffset1 = new Vector3(0f, -2f, -0.3f);

		public Vector3 _ReachOffset2 = new Vector3(0.1f, 0f, 0f);

		public Vector3 _ReachOffset3 = new Vector3(0f, -0.85f, -0.1f);

		public Vector3 _ReachOffset4 = new Vector3(0.1f, 0f, 0.1f);

		public Vector3 _ReachOffset5 = new Vector3(0f, -2.1f, -0.7f);

		public Vector3 _ReachOffset6 = new Vector3(0f, -1.672f, -0.389f);

		public Vector3 _ReachOffset7 = new Vector3(0f, -0.85f, -0.15f);

		public Vector3 _ReachOffset8 = new Vector3(0f, 0f, 0.1f);

		protected GameObject mClimbable;

		protected float mFaceClimbableNormalAngle;

		protected float mFaceClimbableNormalAngleUsed;

		protected Vector3 mStartPosition = Vector3.zero;

		protected RaycastHit mRaycastHitInfo = RaycastExt.EmptyHitInfo;

		public static int TRANS_EntryState_Climb_2_5m = -1;

		public static int TRANS_AnyState_Climb_2_5m = -1;

		public static int TRANS_EntryState_StandClimb_2_5m = -1;

		public static int TRANS_AnyState_StandClimb_2_5m = -1;

		public static int STATE_IdlePose = -1;

		public static int STATE_Climb_2_5m = -1;

		public static int TRANS_Climb_2_5m_ClimbToIdle = -1;

		public static int STATE_ClimbToIdle = -1;

		public static int TRANS_ClimbToIdle_IdlePose = -1;

		public static int STATE_StandClimb_2_5m = -1;

		public static int TRANS_StandClimb_2_5m_ClimbToIdle = -1;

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

		public Vector3 ReachOffset5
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

		public Vector3 ReachOffset6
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

		public Vector3 ReachOffset7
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

		public Vector3 ReachOffset8
		{
			get
			{
				return _ReachOffset8;
			}
			set
			{
				_ReachOffset8 = value;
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
				if (animatorStateID == STATE_Climb_2_5m)
				{
					return true;
				}
				if (animatorStateID == STATE_ClimbToIdle)
				{
					return true;
				}
				if (animatorStateID == STATE_StandClimb_2_5m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_Climb_2_5m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_Climb_2_5m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_StandClimb_2_5m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_StandClimb_2_5m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_Climb_2_5m_ClimbToIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbToIdle_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_StandClimb_2_5m_ClimbToIdle)
				{
					return true;
				}
				return false;
			}
		}

		public Climb_2_5m()
		{
			_Category = 5;
			_Priority = 30f;
			_ActionAlias = "Jump";
			_OverrideLayers = true;
			mIsStartable = true;
		}

		public Climb_2_5m(MotionController rController)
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
			BodyShape bodyShape = mActorController.GetBodyShape("Combatant Shape");
			if (bodyShape != null)
			{
				bodyShape.IsEnabledOnGround = false;
				bodyShape.IsEnabledOnSlope = false;
				bodyShape.IsEnabledAboveGround = false;
			}
			Vector3 rTo = Quaternion.AngleAxis(180f, mActorController._Transform.up) * mRaycastHitInfo.normal;
			mFaceClimbableNormalAngle = mActorController._Transform.forward.HorizontalAngleTo(rTo, mActorController._Transform.up);
			mFaceClimbableNormalAngleUsed = 0f;
			ClearReachData();
			if (mRaycastHitInfo.distance < 1f)
			{
				Quaternion rotation = mActorController._Transform.rotation;
				MotionReachData motionReachData = MotionReachData.Allocate();
				motionReachData.StateID = STATE_StandClimb_2_5m;
				motionReachData.StartTime = 0.445f;
				motionReachData.EndTime = 0.524f;
				motionReachData.Power = 4;
				motionReachData.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.rotation * _ReachOffset1 + rotation * _ReachOffset2;
				motionReachData.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData);
				motionReachData = MotionReachData.Allocate();
				motionReachData.StateID = STATE_StandClimb_2_5m;
				motionReachData.StartTime = 0.6f;
				motionReachData.EndTime = 0.8f;
				motionReachData.Power = 4;
				motionReachData.ReachTarget = mRaycastHitInfo.point + rotation * _ReachOffset3;
				motionReachData.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData);
				motionReachData = MotionReachData.Allocate();
				motionReachData.StateID = STATE_ClimbToIdle;
				motionReachData.StartTime = 0f;
				motionReachData.EndTime = 0.5f;
				motionReachData.Power = 4;
				motionReachData.ReachTarget = mRaycastHitInfo.point + rotation * _ReachOffset4;
				motionReachData.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData);
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1205, rAutoClear: true);
			}
			else
			{
				Quaternion rotation2 = mActorController._Transform.rotation;
				MotionReachData motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_Climb_2_5m;
				motionReachData2.StartTime = 0f;
				motionReachData2.EndTime = 0.1f;
				motionReachData2.Power = 3;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.rotation * _ReachOffset5 + rotation2 * new Vector3(0f, 0f, 0f);
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
				motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_Climb_2_5m;
				motionReachData2.StartTime = 0.1f;
				motionReachData2.EndTime = 0.216f;
				motionReachData2.Power = 3;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.rotation * _ReachOffset6 + rotation2 * new Vector3(0f, 0f, 0f);
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
				motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_Climb_2_5m;
				motionReachData2.StartTime = 0.24f;
				motionReachData2.EndTime = 0.42f;
				motionReachData2.Power = 4;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.rotation * _ReachOffset7;
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
				motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_ClimbToIdle;
				motionReachData2.StartTime = 0f;
				motionReachData2.EndTime = 0.5f;
				motionReachData2.Power = 4;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + rotation2 * _ReachOffset8;
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1200, rAutoClear: true);
			}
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
			BodyShape bodyShape = mActorController.GetBodyShape("Combatant Shape");
			if (bodyShape != null)
			{
				bodyShape.IsEnabledOnGround = true;
				bodyShape.IsEnabledOnSlope = true;
				bodyShape.IsEnabledAboveGround = true;
			}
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
			if (animatorStateID == STATE_StandClimb_2_5m)
			{
				mRotation = GetReachRotation(0.4f, 0.55f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
				if (animatorStateNormalizedTime > 0.97f)
				{
					mActorController.IsCollsionEnabled = true;
				}
				else if (animatorStateNormalizedTime > 0.6f)
				{
					mActorController.IsCollsionEnabled = false;
				}
			}
			else if (animatorStateID == STATE_Climb_2_5m)
			{
				mRotation = GetReachRotation(0.1f, 0.21f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
				if (animatorStateNormalizedTime > 0.65f)
				{
					mActorController.IsCollsionEnabled = true;
				}
				else if (animatorStateNormalizedTime > 0.25f)
				{
					mActorController.IsCollsionEnabled = false;
				}
			}
			else if (animatorStateID == STATE_ClimbToIdle)
			{
				mActorController.IsCollsionEnabled = true;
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
			if (!RaycastExt.SafeRaycast(mActorController._Transform.position + mActorController._Transform.up * _MinHeight, mActorController._Transform.forward, out var _, _MaxDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			if (_HandGrabOffset > 0f)
			{
				if (!RaycastExt.SafeRaycast(mRaycastHitInfo.point + mRaycastHitInfo.normal * 1f + mActorController._Transform.rotation * new Vector3(_HandGrabOffset, 0f, 0f), -mRaycastHitInfo.normal, out var rHitInfo2, 1.1f, _ClimbableLayers, mActorController._Transform))
				{
					return false;
				}
				if (!RaycastExt.SafeRaycast(mRaycastHitInfo.point + mRaycastHitInfo.normal * 1f + mActorController._Transform.rotation * new Vector3(0f - _HandGrabOffset, 0f, 0f), -mRaycastHitInfo.normal, out rHitInfo2, 1.1f, _ClimbableLayers, mActorController._Transform))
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
			if (rStateID == STATE_Climb_2_5m)
			{
				return true;
			}
			if (rStateID == STATE_ClimbToIdle)
			{
				return true;
			}
			if (rStateID == STATE_StandClimb_2_5m)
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
			if (rStateID == STATE_Climb_2_5m)
			{
				return true;
			}
			if (rStateID == STATE_ClimbToIdle)
			{
				return true;
			}
			if (rStateID == STATE_StandClimb_2_5m)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_Climb_2_5m)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_Climb_2_5m)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_StandClimb_2_5m)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_StandClimb_2_5m)
			{
				return true;
			}
			if (rTransitionID == TRANS_Climb_2_5m_ClimbToIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbToIdle_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_StandClimb_2_5m_ClimbToIdle)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_Climb_2_5m = mMotionController.AddAnimatorName("Entry -> Base Layer.Climb_2_5m-SM.Climb_2_5m");
			TRANS_AnyState_Climb_2_5m = mMotionController.AddAnimatorName("AnyState -> Base Layer.Climb_2_5m-SM.Climb_2_5m");
			TRANS_EntryState_StandClimb_2_5m = mMotionController.AddAnimatorName("Entry -> Base Layer.Climb_2_5m-SM.StandClimb_2_5m");
			TRANS_AnyState_StandClimb_2_5m = mMotionController.AddAnimatorName("AnyState -> Base Layer.Climb_2_5m-SM.StandClimb_2_5m");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.Climb_2_5m-SM.IdlePose");
			STATE_Climb_2_5m = mMotionController.AddAnimatorName("Base Layer.Climb_2_5m-SM.Climb_2_5m");
			TRANS_Climb_2_5m_ClimbToIdle = mMotionController.AddAnimatorName("Base Layer.Climb_2_5m-SM.Climb_2_5m -> Base Layer.Climb_2_5m-SM.ClimbToIdle");
			STATE_ClimbToIdle = mMotionController.AddAnimatorName("Base Layer.Climb_2_5m-SM.ClimbToIdle");
			TRANS_ClimbToIdle_IdlePose = mMotionController.AddAnimatorName("Base Layer.Climb_2_5m-SM.ClimbToIdle -> Base Layer.Climb_2_5m-SM.IdlePose");
			STATE_StandClimb_2_5m = mMotionController.AddAnimatorName("Base Layer.Climb_2_5m-SM.StandClimb_2_5m");
			TRANS_StandClimb_2_5m_ClimbToIdle = mMotionController.AddAnimatorName("Base Layer.Climb_2_5m-SM.StandClimb_2_5m -> Base Layer.Climb_2_5m-SM.ClimbToIdle");
		}
	}
}
