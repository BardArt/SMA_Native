using UnityEngine;
using com.ootii.Geometry;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Climb Crouch")]
	[MotionDescription("Allows the avatar to move into a 'cat grab' parkour style position. When jumping or falling the avatar will attempt to grab a ledge. From there, this motions will allow them to move left or right or climb to the top of the ledge.")]
	public class ClimbCrouch : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 300;

		public const int PHASE_FROM_IDLE = 300;

		public const int PHASE_FROM_JUMP_RISE = 301;

		public const int PHASE_FROM_JUMP_TOP = 302;

		public const int PHASE_FROM_JUMP_FALL = 303;

		public const int PHASE_FROM_JUMP_IMPACT = 304;

		public const int PHASE_IDLE = 320;

		public const int PHASE_TO_TOP = 350;

		public const int PHASE_TO_FALL = 370;

		public const int PHASE_SHIMMY_LEFT = 380;

		public const int PHASE_SHIMMY_RIGHT = 385;

		private static RaycastHit sCollisionUpdateInfo = default(RaycastHit);

		public float _MinGroundDistance = 0.3f;

		public float _MinRegrabDistance = 1f;

		public float _HandGrabOffset = 0.13f;

		public Vector3 _BodyTargetOffset = new Vector3(0f, -1.35f, -0.6f);

		public Vector3 _ExitPositionOffset = new Vector3(0f, 0.015f, 0f);

		public Vector3 _ToTopVelocity = Vector3.zero;

		public int _ClimbableLayers = 1;

		public float _MinSideSpaceForMove = 0.6f;

		protected GameObject mClimbable;

		protected float mFaceClimbableNormalAngle;

		protected float mFaceClimbableNormalAngleUsed;

		protected RaycastHit mRaycastHitInfo = RaycastExt.EmptyHitInfo;

		protected Vector3 mGrabPosition = Vector3.zero;

		protected Vector3 mLocalGrabPosition = Vector3.zero;

		protected Vector3 mAvatarContactPosition = Vector3.zero;

		protected Vector3 mGrabPositionNormal = Vector3.zero;

		protected Vector3 mTargetPosition = Vector3.zero;

		protected Vector3 mRightHandTargetPosition = Vector3.zero;

		protected Vector3 mLeftHandTargetPosition = Vector3.zero;

		protected bool mHasArrived;

		protected float mArrivalLerp = 0.25f;

		protected int mGrabMotion;

		protected int mStoredStance;

		public static int TRANS_EntryState_IdleToClimbCrouch = -1;

		public static int TRANS_AnyState_IdleToClimbCrouch = -1;

		public static int TRANS_EntryState_JumpRiseToClimbCrouch = -1;

		public static int TRANS_AnyState_JumpRiseToClimbCrouch = -1;

		public static int TRANS_EntryState_JumpTopToClimbCrouch = -1;

		public static int TRANS_AnyState_JumpTopToClimbCrouch = -1;

		public static int TRANS_EntryState_JumpFallToClimbCrouch = -1;

		public static int TRANS_AnyState_JumpFallToClimbCrouch = -1;

		public static int STATE_ClimbCrouchPose = -1;

		public static int TRANS_ClimbCrouchPose_ClimbCrouchToTop = -1;

		public static int TRANS_ClimbCrouchPose_ClimbCrouchToJumpFall = -1;

		public static int TRANS_ClimbCrouchPose_ClimbCrouchShimmyRight = -1;

		public static int TRANS_ClimbCrouchPose_ClimbCrouchShimmyLeft = -1;

		public static int STATE_IdleToClimbCrouch = -1;

		public static int TRANS_IdleToClimbCrouch_ClimbCrouchToTop = -1;

		public static int TRANS_IdleToClimbCrouch_ClimbCrouchPose = -1;

		public static int STATE_ClimbCrouchToTop = -1;

		public static int TRANS_ClimbCrouchToTop_ClimbCrouchRecoverIdle = -1;

		public static int STATE_JumpRiseToClimbCrouch = -1;

		public static int TRANS_JumpRiseToClimbCrouch_ClimbCrouchPose = -1;

		public static int TRANS_JumpRiseToClimbCrouch_ClimbCrouchToTop = -1;

		public static int STATE_JumpFallToClimbCrouch = -1;

		public static int TRANS_JumpFallToClimbCrouch_ClimbCrouchPose = -1;

		public static int TRANS_JumpFallToClimbCrouch_ClimbCrouchToTop = -1;

		public static int STATE_ClimbCrouchToJumpFall = -1;

		public static int STATE_JumpTopToClimbCrouch = -1;

		public static int TRANS_JumpTopToClimbCrouch_ClimbCrouchPose = -1;

		public static int TRANS_JumpTopToClimbCrouch_ClimbCrouchToTop = -1;

		public static int STATE_ClimbCrouchRecoverIdle = -1;

		public static int TRANS_ClimbCrouchRecoverIdle_IdlePose = -1;

		public static int STATE_ClimbCrouchShimmyRight = -1;

		public static int TRANS_ClimbCrouchShimmyRight_ClimbCrouchPose = -1;

		public static int TRANS_ClimbCrouchShimmyRight_ClimbCrouchToJumpFall = -1;

		public static int STATE_ClimbCrouchShimmyLeft = -1;

		public static int TRANS_ClimbCrouchShimmyLeft_ClimbCrouchPose = -1;

		public static int TRANS_ClimbCrouchShimmyLeft_ClimbCrouchToJumpFall = -1;

		public static int STATE_IdlePose = -1;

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

		public Vector3 BodyTargetOffset
		{
			get
			{
				return _BodyTargetOffset;
			}
			set
			{
				_BodyTargetOffset = value;
			}
		}

		public Vector3 ExitPositionOffset
		{
			get
			{
				return _ExitPositionOffset;
			}
			set
			{
				_ExitPositionOffset = value;
			}
		}

		public Vector3 ToTopVelocity
		{
			get
			{
				return _ToTopVelocity;
			}
			set
			{
				_ToTopVelocity = value;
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

		[MotionDescription("Minimum space required for the avatar to shimmy to the left or right.")]
		public float MinSideSpaceForMove
		{
			get
			{
				return _MinSideSpaceForMove;
			}
			set
			{
				_MinSideSpaceForMove = value;
			}
		}

		protected bool IsInClimbUpState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorTransitionID == TRANS_EntryState_JumpRiseToClimbCrouch || animatorTransitionID == TRANS_AnyState_JumpRiseToClimbCrouch || animatorStateID == STATE_IdleToClimbCrouch || animatorStateID == STATE_JumpRiseToClimbCrouch || animatorStateID == STATE_JumpTopToClimbCrouch || animatorStateID == STATE_JumpFallToClimbCrouch)
				{
					return true;
				}
				return false;
			}
		}

		protected bool IsInClimbIdleState
		{
			get
			{
				if (mMotionLayer._AnimatorStateID == STATE_ClimbCrouchPose)
				{
					return true;
				}
				return false;
			}
		}

		protected bool IsInClimbState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorTransitionID == TRANS_EntryState_JumpRiseToClimbCrouch || animatorTransitionID == TRANS_EntryState_IdleToClimbCrouch || animatorTransitionID == TRANS_EntryState_JumpTopToClimbCrouch || animatorTransitionID == TRANS_EntryState_JumpFallToClimbCrouch || animatorTransitionID == TRANS_AnyState_JumpRiseToClimbCrouch || animatorTransitionID == TRANS_AnyState_IdleToClimbCrouch || animatorTransitionID == TRANS_AnyState_JumpTopToClimbCrouch || animatorTransitionID == TRANS_AnyState_JumpFallToClimbCrouch || animatorStateID == STATE_IdleToClimbCrouch || animatorStateID == STATE_JumpRiseToClimbCrouch || animatorStateID == STATE_JumpTopToClimbCrouch || animatorStateID == STATE_JumpFallToClimbCrouch || animatorStateID == STATE_ClimbCrouchPose || animatorStateID == STATE_ClimbCrouchToTop || animatorStateID == STATE_ClimbCrouchRecoverIdle || animatorStateID == STATE_ClimbCrouchToJumpFall || animatorStateID == STATE_ClimbCrouchShimmyLeft || animatorStateID == STATE_ClimbCrouchShimmyRight || animatorTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchShimmyLeft || animatorTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchShimmyRight || animatorTransitionID == TRANS_ClimbCrouchShimmyLeft_ClimbCrouchPose || animatorTransitionID == TRANS_ClimbCrouchShimmyRight_ClimbCrouchPose)
				{
					return true;
				}
				return false;
			}
		}

		protected bool IsInClimbShimmy
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_ClimbCrouchShimmyLeft || animatorStateID == STATE_ClimbCrouchShimmyRight || animatorTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchShimmyLeft || animatorTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchShimmyRight || animatorTransitionID == TRANS_ClimbCrouchShimmyLeft_ClimbCrouchPose || animatorTransitionID == TRANS_ClimbCrouchShimmyRight_ClimbCrouchPose)
				{
					return true;
				}
				return false;
			}
		}

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_ClimbCrouchPose)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleToClimbCrouch)
				{
					return true;
				}
				if (animatorStateID == STATE_ClimbCrouchToTop)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpRiseToClimbCrouch)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpFallToClimbCrouch)
				{
					return true;
				}
				if (animatorStateID == STATE_ClimbCrouchToJumpFall)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpTopToClimbCrouch)
				{
					return true;
				}
				if (animatorStateID == STATE_ClimbCrouchRecoverIdle)
				{
					return true;
				}
				if (animatorStateID == STATE_ClimbCrouchShimmyRight)
				{
					return true;
				}
				if (animatorStateID == STATE_ClimbCrouchShimmyLeft)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToClimbCrouch)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToClimbCrouch)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_JumpRiseToClimbCrouch)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_JumpRiseToClimbCrouch)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_JumpTopToClimbCrouch)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_JumpTopToClimbCrouch)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_JumpFallToClimbCrouch)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_JumpFallToClimbCrouch)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchToTop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchToJumpFall)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchShimmyRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchShimmyLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToClimbCrouch_ClimbCrouchToTop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToClimbCrouch_ClimbCrouchPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchToTop_ClimbCrouchRecoverIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRiseToClimbCrouch_ClimbCrouchPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRiseToClimbCrouch_ClimbCrouchToTop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpFallToClimbCrouch_ClimbCrouchPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpFallToClimbCrouch_ClimbCrouchToTop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpTopToClimbCrouch_ClimbCrouchPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpTopToClimbCrouch_ClimbCrouchToTop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchRecoverIdle_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchShimmyRight_ClimbCrouchPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchShimmyRight_ClimbCrouchToJumpFall)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchShimmyLeft_ClimbCrouchPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_ClimbCrouchShimmyLeft_ClimbCrouchToJumpFall)
				{
					return true;
				}
				return false;
			}
		}

		public ClimbCrouch()
		{
			_Category = 5;
			_Priority = 20f;
			_ActionAlias = "Jump";
			_OverrideLayers = true;
			mIsStartable = true;
		}

		public ClimbCrouch(MotionController rController)
			: base(rController)
		{
			_Category = 5;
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
			bool flag = false;
			if (mMotionController.IsGrounded)
			{
				if (mGrabPosition.sqrMagnitude > 0f)
				{
					mGrabPosition = Vector3.zero;
				}
			}
			else
			{
				if (mActorController.State.Velocity.y > 2f)
				{
					mGrabMotion = 1;
					flag = TestGrab(mMotionController.transform.position, mMotionController.transform.rotation, mMotionController.transform.forward, mActorController.BaseRadius, 1.2f, 1.35f);
				}
				else if (mActorController.State.Velocity.y > -2f)
				{
					mGrabMotion = 2;
					flag = TestGrab(mMotionController.transform.position, mMotionController.transform.rotation, mMotionController.transform.forward, mActorController.BaseRadius, 1f, 1.2f);
				}
				else
				{
					mGrabMotion = 3;
					flag = TestGrab(mMotionController.transform.position, mMotionController.transform.rotation, mMotionController.transform.forward, mActorController.BaseRadius, 1f, 1.42f);
				}
				if (flag && mActorController.State.GroundSurfaceDistance < _MinGroundDistance)
				{
					flag = false;
				}
			}
			if (flag && Vector3.Distance(mRaycastHitInfo.point, mGrabPosition) < _MinRegrabDistance)
			{
				flag = false;
			}
			return flag;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			if (mRaycastHitInfo.collider == null)
			{
				return false;
			}
			mIsActive = true;
			mIsActivatedFrame = true;
			mIsStartable = false;
			mHasArrived = false;
			mArrivalLerp = 0.25f;
			mMotionController.AccumulatedVelocity = Vector3.zero;
			mStoredStance = mActorController.State.Stance;
			mActorController.State.Stance = 5;
			MotionState state = mMotionController.State;
			if (mGrabMotion == 1)
			{
				mPhase = 301;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 301, rAutoClear: true);
			}
			else if (mGrabMotion == 2)
			{
				mPhase = 302;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 302, rAutoClear: true);
			}
			else if (mGrabMotion == 3)
			{
				mPhase = 303;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 303, rAutoClear: true);
			}
			mMotionController.State = state;
			mClimbable = mRaycastHitInfo.collider.gameObject;
			Vector3 rTo = Quaternion.AngleAxis(180f, mActorController._Transform.up) * mRaycastHitInfo.normal;
			mFaceClimbableNormalAngle = mActorController._Transform.forward.HorizontalAngleTo(rTo, mActorController._Transform.up);
			mFaceClimbableNormalAngleUsed = 0f;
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
			mGrabPosition = mRaycastHitInfo.point;
			mLocalGrabPosition = Quaternion.Inverse(mClimbable.transform.rotation) * (mRaycastHitInfo.point - mClimbable.transform.position);
			mGrabPositionNormal = mRaycastHitInfo.normal;
			mTargetPosition = DetermineTargetPositions(ref mGrabPosition, ref mGrabPositionNormal);
			mAvatarContactPosition = Vector3.zero;
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			mIsActive = false;
			mIsStartable = true;
			mDeactivationTime = Time.time;
			mVelocity = Vector3.zero;
			mAngularVelocity = Vector3.zero;
			mGrabMotion = 0;
			mClimbable = null;
			if (mActorController.State.Stance == 5)
			{
				mActorController.State.Stance = mStoredStance;
			}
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
			if (mPhase == 320)
			{
				mPhase = 0;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 0);
			}
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
			int animatorStateID = mMotionLayer._AnimatorStateID;
			int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
			if (animatorTransitionID == TRANS_EntryState_JumpRiseToClimbCrouch || animatorTransitionID == TRANS_AnyState_JumpRiseToClimbCrouch || animatorStateID == STATE_JumpFallToClimbCrouch || animatorStateID == STATE_JumpTopToClimbCrouch || animatorStateID == STATE_ClimbCrouchRecoverIdle)
			{
				rVelocityDelta.x = 0f;
				rVelocityDelta.z = 0f;
			}
			else if (IsInClimbShimmy)
			{
				rVelocityDelta.z = 0f;
				rVelocityDelta.y = 0f;
			}
			else
			{
				rVelocityDelta.x = 0f;
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mVelocity = Vector3.zero;
			mMovement = Vector3.zero;
			mAngularVelocity = Vector3.zero;
			mRotation = Quaternion.identity;
			if (Time.deltaTime == 0f)
			{
				return;
			}
			int animatorStateID = mMotionLayer._AnimatorStateID;
			float normalizedTime = mMotionController.State.AnimatorStates[mMotionLayer._AnimatorLayerIndex].StateInfo.normalizedTime;
			if (animatorStateID == STATE_IdleToClimbCrouch || animatorStateID == STATE_JumpFallToClimbCrouch || animatorStateID == STATE_JumpRiseToClimbCrouch || animatorStateID == STATE_JumpTopToClimbCrouch)
			{
				mRotation = GetReachRotation(0f, 0.5f, mFaceClimbableNormalAngle, ref mFaceClimbableNormalAngleUsed);
			}
			if (!mHasArrived)
			{
				float num = Vector3.Distance(mMotionController.transform.position, mTargetPosition);
				if (!mHasArrived && num < 0.03f)
				{
					mHasArrived = true;
				}
			}
			if (!mHasArrived)
			{
				Vector3 vector = Vector3.Lerp(mMotionController.transform.position, mTargetPosition, mArrivalLerp);
				mVelocity = (vector - mMotionController.transform.position) / Time.fixedDeltaTime;
				mVelocity.y = Mathf.Min(mVelocity.y, 5.5f);
				if (mVelocity.y == 0f && (mVelocity.x != 0f || mVelocity.z != 0f))
				{
					if (Vector3.Distance(mMotionController.transform.position, mTargetPosition) < 0.1f)
					{
						mTargetPosition = mMotionController.transform.position;
						return;
					}
					mHasArrived = true;
					mPhase = 370;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 370);
				}
			}
			else if (animatorStateID == STATE_JumpFallToClimbCrouch)
			{
				if (mHasArrived)
				{
					mPhase = 320;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 320);
				}
			}
			else if (animatorStateID == STATE_ClimbCrouchPose)
			{
				if (mMotionController.State.InputFromAvatarAngle < -80f && mMotionController.State.InputFromAvatarAngle > -100f)
				{
					if (TestShimmy(0f - _MinSideSpaceForMove))
					{
						mPhase = 380;
						mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 380, rAutoClear: true);
					}
				}
				else if (mMotionController.State.InputFromAvatarAngle > 80f && mMotionController.State.InputFromAvatarAngle < 100f)
				{
					if (TestShimmy(_MinSideSpaceForMove))
					{
						mPhase = 385;
						mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 385, rAutoClear: true);
					}
				}
				else if ((mMotionController._InputSource != null && mMotionController._InputSource.IsJustPressed(_ActionAlias)) || (mMotionController.State.InputMagnitudeTrend.Value > 0.1f && mMotionController.State.InputFromAvatarAngle > -10f && mMotionController.State.InputFromAvatarAngle < 10f))
				{
					mActorController.IsCollsionEnabled = false;
					mPhase = 350;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 350);
				}
				else if (mMotionController.State.InputY > 0f)
				{
					mActorController.IsCollsionEnabled = false;
					mPhase = 350;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 350);
				}
				else if (mActorController.State.GroundSurfaceDistance < _MinGroundDistance || mMotionController.State.InputFromAvatarAngle < -170f || mMotionController.State.InputFromAvatarAngle > 170f)
				{
					mPhase = 370;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 370);
				}
			}
			else if (IsInClimbShimmy)
			{
				float angle = Vector3Ext.SignedAngle(mGrabPositionNormal, -mActorController._Transform.forward);
				mRotation = Quaternion.AngleAxis(angle, Vector3.up);
				float num2 = Mathf.Abs(_BodyTargetOffset.z);
				mVelocity = Vector3.zero;
				if (RaycastExt.SafeRaycast(mMotionController.transform.position, mMotionController.transform.forward, out sCollisionUpdateInfo, num2 * 1.5f, _ClimbableLayers, mActorController._Transform))
				{
					mVelocity = mMotionController.transform.forward * (sCollisionUpdateInfo.distance - num2) / Time.deltaTime;
				}
				mAvatarContactPosition = Quaternion.Inverse(mClimbable.transform.rotation) * (mMotionController.transform.position - mClimbable.transform.position);
			}
			else if (animatorStateID == STATE_ClimbCrouchToTop)
			{
				mVelocity = _ToTopVelocity;
				if (normalizedTime > 0.9f)
				{
					mActorController.IsCollsionEnabled = true;
				}
				mAvatarContactPosition = Quaternion.Inverse(mClimbable.transform.rotation) * (mMotionController.transform.position - mClimbable.transform.position);
			}
			else if (animatorStateID == STATE_ClimbCrouchRecoverIdle)
			{
				mActorController.IsCollsionEnabled = true;
				Vector3 a = mMotionController.transform.position + mMotionController.transform.rotation * _ExitPositionOffset;
				a.y = mGrabPosition.y + _ExitPositionOffset.y;
				if (Vector3.Distance(a, mMotionController.transform.position) > 0.01f)
				{
					mTargetPosition = a;
					Vector3 vector2 = Vector3.Lerp(mMotionController.transform.position, mTargetPosition, 0.25f);
					mVelocity = (vector2 - mMotionController.transform.position) / Time.fixedDeltaTime;
				}
				if (mAvatarContactPosition.sqrMagnitude == 0f)
				{
					mAvatarContactPosition = Quaternion.Inverse(mClimbable.transform.rotation) * (mTargetPosition - mClimbable.transform.position);
				}
			}
			else if (animatorStateID == STATE_ClimbCrouchToJumpFall)
			{
				if (normalizedTime > 0.5f && mPhase != 0)
				{
					Deactivate();
					mPhase = 0;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 0);
				}
			}
			else if (animatorStateID == STATE_IdlePose)
			{
				Deactivate();
				mPhase = 0;
			}
		}

		public virtual bool TestGrab(Vector3 rPosition, Quaternion rRotation, Vector3 rForward, float rRadius, float rBottom, float rTop)
		{
			Vector3 zero = Vector3.zero;
			float rDistance = (0f - _BodyTargetOffset.z) * 1.5f;
			zero = rPosition + mActorController._Transform.up * rTop;
			if (RaycastExt.SafeRaycast(zero, rForward, out mRaycastHitInfo, rDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			zero = rPosition + mActorController._Transform.up * rBottom;
			if (!RaycastExt.SafeRaycast(zero, rForward, out mRaycastHitInfo, rDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			zero = mRaycastHitInfo.point + mActorController._Transform.up * (rTop - rBottom) + rForward * 0.01f;
			if (!RaycastExt.SafeRaycast(zero, -mActorController._Transform.up, out mRaycastHitInfo, rTop, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			Vector3 vector = mActorController._Transform.InverseTransformPoint(mRaycastHitInfo.point);
			zero = rPosition + mActorController._Transform.up * (vector.y - 0.01f);
			if (!RaycastExt.SafeRaycast(zero, rForward, out mRaycastHitInfo, rDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			if (RaycastExt.SafeRaycast(mRaycastHitInfo.point - mActorController._Transform.up, mRaycastHitInfo.normal, out var _, rRadius * 3f, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			if (_HandGrabOffset > 0f)
			{
				if (!RaycastExt.SafeRaycast(zero + rRotation * new Vector3(_HandGrabOffset, 0f, 0f), rForward, out var rHitInfo2, rDistance, _ClimbableLayers, mActorController._Transform))
				{
					return false;
				}
				if (!RaycastExt.SafeRaycast(zero + rRotation * new Vector3(0f - _HandGrabOffset, 0f, 0f), rForward, out rHitInfo2, rDistance, _ClimbableLayers, mActorController._Transform))
				{
					return false;
				}
			}
			return true;
		}

		private bool TestShimmy(float rOffset)
		{
			float rDistance = Mathf.Abs(rOffset);
			Transform transform = mMotionController.transform;
			Vector3 position = transform.position;
			Vector3 rRayDirection = transform.rotation * new Vector3((!(rOffset < 0f)) ? 1 : (-1), 0f, 0f);
			if (RaycastExt.SafeRaycast(position, rRayDirection, rDistance))
			{
				return false;
			}
			Vector3 rPosition = transform.position + transform.rotation * new Vector3(rOffset, 0f, 0f);
			if (!TestGrab(rPosition, mMotionController.transform.rotation, mMotionController.transform.forward, mActorController.BaseRadius, 1f, 1.5f))
			{
				return false;
			}
			mClimbable = mRaycastHitInfo.collider.gameObject;
			mGrabPosition = mRaycastHitInfo.point;
			mLocalGrabPosition = Quaternion.Inverse(mClimbable.transform.rotation) * (mRaycastHitInfo.point - mClimbable.transform.position);
			mGrabPositionNormal = mRaycastHitInfo.normal;
			mTargetPosition = DetermineTargetPositions(ref mGrabPosition, ref mGrabPositionNormal);
			return true;
		}

		public override void OnAnimatorStateChange(int rLastStateID, int rNewStateID)
		{
			if (rNewStateID == STATE_JumpRiseToClimbCrouch || rNewStateID == STATE_JumpTopToClimbCrouch)
			{
				mPhase = 320;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 320);
			}
			if (rLastStateID == STATE_ClimbCrouchRecoverIdle)
			{
				Deactivate();
				mGrabPosition = Vector3.zero;
				mPhase = 0;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 0);
			}
		}

		private Vector3 DetermineTargetPositions(ref Vector3 rGrabPosition, ref Vector3 rGrabNormal)
		{
			if (mActorController.State.Ground != null && mActorController.State.Ground == mActorController.PrevState.Ground && Quaternion.Angle(mActorController.State.GroundRotation, mActorController.PrevState.GroundRotation) != 0f)
			{
				Quaternion quaternion = mActorController.PrevState.GroundRotation.RotationTo(mActorController.State.GroundRotation);
				rGrabNormal = quaternion * rGrabNormal;
			}
			if (_HandGrabOffset > 0f)
			{
				mLeftHandTargetPosition = rGrabPosition - Quaternion.AngleAxis(-90f, Vector3.up) * rGrabNormal * _HandGrabOffset;
				mRightHandTargetPosition = rGrabPosition - Quaternion.AngleAxis(90f, Vector3.up) * rGrabNormal * _HandGrabOffset;
			}
			return rGrabPosition + mActorController._Transform.rotation * _BodyTargetOffset;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_ClimbCrouchPose)
			{
				return true;
			}
			if (rStateID == STATE_IdleToClimbCrouch)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchToTop)
			{
				return true;
			}
			if (rStateID == STATE_JumpRiseToClimbCrouch)
			{
				return true;
			}
			if (rStateID == STATE_JumpFallToClimbCrouch)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchToJumpFall)
			{
				return true;
			}
			if (rStateID == STATE_JumpTopToClimbCrouch)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchRecoverIdle)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchShimmyRight)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchShimmyLeft)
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
			if (rStateID == STATE_ClimbCrouchPose)
			{
				return true;
			}
			if (rStateID == STATE_IdleToClimbCrouch)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchToTop)
			{
				return true;
			}
			if (rStateID == STATE_JumpRiseToClimbCrouch)
			{
				return true;
			}
			if (rStateID == STATE_JumpFallToClimbCrouch)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchToJumpFall)
			{
				return true;
			}
			if (rStateID == STATE_JumpTopToClimbCrouch)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchRecoverIdle)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchShimmyRight)
			{
				return true;
			}
			if (rStateID == STATE_ClimbCrouchShimmyLeft)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToClimbCrouch)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToClimbCrouch)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_JumpRiseToClimbCrouch)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_JumpRiseToClimbCrouch)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_JumpTopToClimbCrouch)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_JumpTopToClimbCrouch)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_JumpFallToClimbCrouch)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_JumpFallToClimbCrouch)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchToTop)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchToJumpFall)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchShimmyRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchPose_ClimbCrouchShimmyLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToClimbCrouch_ClimbCrouchToTop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToClimbCrouch_ClimbCrouchPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchToTop_ClimbCrouchRecoverIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRiseToClimbCrouch_ClimbCrouchPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRiseToClimbCrouch_ClimbCrouchToTop)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpFallToClimbCrouch_ClimbCrouchPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpFallToClimbCrouch_ClimbCrouchToTop)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpTopToClimbCrouch_ClimbCrouchPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpTopToClimbCrouch_ClimbCrouchToTop)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchRecoverIdle_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchShimmyRight_ClimbCrouchPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchShimmyRight_ClimbCrouchToJumpFall)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchShimmyLeft_ClimbCrouchPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_ClimbCrouchShimmyLeft_ClimbCrouchToJumpFall)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_IdleToClimbCrouch = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbCrouch-SM.IdleToClimbCrouch");
			TRANS_AnyState_IdleToClimbCrouch = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbCrouch-SM.IdleToClimbCrouch");
			TRANS_EntryState_JumpRiseToClimbCrouch = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbCrouch-SM.JumpRiseToClimbCrouch");
			TRANS_AnyState_JumpRiseToClimbCrouch = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbCrouch-SM.JumpRiseToClimbCrouch");
			TRANS_EntryState_JumpTopToClimbCrouch = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbCrouch-SM.JumpTopToClimbCrouch");
			TRANS_AnyState_JumpTopToClimbCrouch = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbCrouch-SM.JumpTopToClimbCrouch");
			TRANS_EntryState_JumpFallToClimbCrouch = mMotionController.AddAnimatorName("Entry -> Base Layer.ClimbCrouch-SM.JumpFallToClimbCrouch");
			TRANS_AnyState_JumpFallToClimbCrouch = mMotionController.AddAnimatorName("AnyState -> Base Layer.ClimbCrouch-SM.JumpFallToClimbCrouch");
			STATE_ClimbCrouchPose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchPose");
			TRANS_ClimbCrouchPose_ClimbCrouchToTop = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchPose -> Base Layer.ClimbCrouch-SM.ClimbCrouchToTop");
			TRANS_ClimbCrouchPose_ClimbCrouchToJumpFall = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchPose -> Base Layer.ClimbCrouch-SM.ClimbCrouchToJumpFall");
			TRANS_ClimbCrouchPose_ClimbCrouchShimmyRight = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchPose -> Base Layer.ClimbCrouch-SM.ClimbCrouchShimmyRight");
			TRANS_ClimbCrouchPose_ClimbCrouchShimmyLeft = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchPose -> Base Layer.ClimbCrouch-SM.ClimbCrouchShimmyLeft");
			STATE_IdleToClimbCrouch = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.IdleToClimbCrouch");
			TRANS_IdleToClimbCrouch_ClimbCrouchToTop = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.IdleToClimbCrouch -> Base Layer.ClimbCrouch-SM.ClimbCrouchToTop");
			TRANS_IdleToClimbCrouch_ClimbCrouchPose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.IdleToClimbCrouch -> Base Layer.ClimbCrouch-SM.ClimbCrouchPose");
			STATE_ClimbCrouchToTop = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchToTop");
			TRANS_ClimbCrouchToTop_ClimbCrouchRecoverIdle = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchToTop -> Base Layer.ClimbCrouch-SM.ClimbCrouchRecoverIdle");
			STATE_JumpRiseToClimbCrouch = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpRiseToClimbCrouch");
			TRANS_JumpRiseToClimbCrouch_ClimbCrouchPose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpRiseToClimbCrouch -> Base Layer.ClimbCrouch-SM.ClimbCrouchPose");
			TRANS_JumpRiseToClimbCrouch_ClimbCrouchToTop = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpRiseToClimbCrouch -> Base Layer.ClimbCrouch-SM.ClimbCrouchToTop");
			STATE_JumpFallToClimbCrouch = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpFallToClimbCrouch");
			TRANS_JumpFallToClimbCrouch_ClimbCrouchPose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpFallToClimbCrouch -> Base Layer.ClimbCrouch-SM.ClimbCrouchPose");
			TRANS_JumpFallToClimbCrouch_ClimbCrouchToTop = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpFallToClimbCrouch -> Base Layer.ClimbCrouch-SM.ClimbCrouchToTop");
			STATE_ClimbCrouchToJumpFall = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchToJumpFall");
			STATE_JumpTopToClimbCrouch = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpTopToClimbCrouch");
			TRANS_JumpTopToClimbCrouch_ClimbCrouchPose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpTopToClimbCrouch -> Base Layer.ClimbCrouch-SM.ClimbCrouchPose");
			TRANS_JumpTopToClimbCrouch_ClimbCrouchToTop = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.JumpTopToClimbCrouch -> Base Layer.ClimbCrouch-SM.ClimbCrouchToTop");
			STATE_ClimbCrouchRecoverIdle = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchRecoverIdle");
			TRANS_ClimbCrouchRecoverIdle_IdlePose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchRecoverIdle -> Base Layer.ClimbCrouch-SM.IdlePose");
			STATE_ClimbCrouchShimmyRight = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchShimmyRight");
			TRANS_ClimbCrouchShimmyRight_ClimbCrouchPose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchShimmyRight -> Base Layer.ClimbCrouch-SM.ClimbCrouchPose");
			TRANS_ClimbCrouchShimmyRight_ClimbCrouchToJumpFall = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchShimmyRight -> Base Layer.ClimbCrouch-SM.ClimbCrouchToJumpFall");
			STATE_ClimbCrouchShimmyLeft = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchShimmyLeft");
			TRANS_ClimbCrouchShimmyLeft_ClimbCrouchPose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchShimmyLeft -> Base Layer.ClimbCrouch-SM.ClimbCrouchPose");
			TRANS_ClimbCrouchShimmyLeft_ClimbCrouchToJumpFall = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.ClimbCrouchShimmyLeft -> Base Layer.ClimbCrouch-SM.ClimbCrouchToJumpFall");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.ClimbCrouch-SM.IdlePose");
		}
	}
}
