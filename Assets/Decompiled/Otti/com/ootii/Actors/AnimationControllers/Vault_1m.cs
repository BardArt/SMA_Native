using UnityEngine;
using com.ootii.Actors.Navigation;
using com.ootii.Geometry;
using com.ootii.Messages;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Vault 1 Meter")]
	[MotionDescription("Walking/running value that allows us to go over a 1m high wall that is 0.2m or shallower in depth.")]
	public class Vault_1m : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 1300;

		public const int PHASE_START_RUN = 1305;

		public float _MinDistance = 0.2f;

		public float _MaxDistance = 1.5f;

		public float _MinHeight = 0.9f;

		public float _MaxHeight = 1f;

		public bool _AllowRunningVault;

		public int _ClimbableLayers = 1;

		public Vector3 _ReachOffset1 = new Vector3(0f, -0.9f, -0.6f);

		public Vector3 _ReachOffset2 = new Vector3(0.2f, 0f, 0.2f);

		protected GameObject mClimbable;

		protected bool mDefaultToRun;

		protected IWalkRunMotion mWalkRunMotion;

		protected bool mIsExitTriggered;

		protected Vector3 mStartPosition = Vector3.zero;

		protected RaycastHit mRaycastHitInfo = RaycastExt.EmptyHitInfo;

		public static int TRANS_EntryState_WalkVault_1m = -1;

		public static int TRANS_AnyState_WalkVault_1m = -1;

		public static int TRANS_EntryState_RunVault_1m = -1;

		public static int TRANS_AnyState_RunVault_1m = -1;

		public static int STATE_WalkVault_1m = -1;

		public static int TRANS_WalkVault_1m_WalkForward = -1;

		public static int STATE_WalkForward = -1;

		public static int STATE_RunVault_1m = -1;

		public static int TRANS_RunVault_1m_RunForward = -1;

		public static int STATE_RunForward = -1;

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

		public bool AllowRunningVault
		{
			get
			{
				return _AllowRunningVault;
			}
			set
			{
				_AllowRunningVault = value;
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

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_WalkVault_1m)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkForward)
				{
					return true;
				}
				if (animatorStateID == STATE_RunVault_1m)
				{
					return true;
				}
				if (animatorStateID == STATE_RunForward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_WalkVault_1m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_WalkVault_1m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_RunVault_1m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_RunVault_1m)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkVault_1m_WalkForward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunVault_1m_RunForward)
				{
					return true;
				}
				return false;
			}
		}

		public Vault_1m()
		{
			_Priority = 40f;
			_ActionAlias = "Jump";
			mIsStartable = true;
		}

		public Vault_1m(MotionController rController)
			: base(rController)
		{
			_Priority = 40f;
			_ActionAlias = "Jump";
			mIsStartable = true;
		}

		public override void Initialize()
		{
			if (mMotionController != null && mWalkRunMotion == null)
			{
				mWalkRunMotion = mMotionController.GetMotionInterface<IWalkRunMotion>();
			}
		}

		public override bool TestActivate()
		{
			if (!mIsStartable)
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
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			if (mRaycastHitInfo.collider == null)
			{
				return false;
			}
			mIsExitTriggered = false;
			mStartPosition = mActorController._Transform.position;
			mClimbable = mRaycastHitInfo.collider.gameObject;
			mActorController.IsGravityEnabled = false;
			mActorController.ForceGrounding = false;
			mActorController.FixGroundPenetration = false;
			mActorController.SetGround(mClimbable.transform);
			mDefaultToRun = false;
			if (_AllowRunningVault && rPrevMotion is IWalkRunMotion)
			{
				mDefaultToRun = ((IWalkRunMotion)rPrevMotion).IsRunActive;
			}
			ClearReachData();
			if (mDefaultToRun)
			{
				Quaternion rotation = mActorController._Transform.rotation;
				MotionReachData motionReachData = MotionReachData.Allocate();
				motionReachData.StateID = STATE_RunVault_1m;
				motionReachData.StartTime = 0f;
				motionReachData.EndTime = 0.25f;
				motionReachData.Power = 3;
				motionReachData.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.rotation * (_ReachOffset1 + new Vector3(0f, 0.3f, -0.5f)) + rotation * _ReachOffset2;
				motionReachData.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData);
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1305, rAutoClear: true);
			}
			else
			{
				Quaternion rotation2 = mActorController._Transform.rotation;
				MotionReachData motionReachData2 = MotionReachData.Allocate();
				motionReachData2.StateID = STATE_WalkVault_1m;
				motionReachData2.StartTime = 0f;
				motionReachData2.EndTime = 0.25f;
				motionReachData2.Power = 3;
				motionReachData2.ReachTarget = mRaycastHitInfo.point + mActorController._Transform.rotation * _ReachOffset1 + rotation2 * _ReachOffset2;
				motionReachData2.ReachTargetGround = mActorController.State.Ground;
				mReachData.Add(motionReachData2);
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 1300, rAutoClear: true);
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
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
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
			if (animatorStateID == STATE_WalkVault_1m || animatorStateID == STATE_RunVault_1m)
			{
				if (animatorStateNormalizedTime > 0.65f)
				{
					mActorController.IsGravityEnabled = true;
					mActorController.FixGroundPenetration = true;
				}
				else if (animatorStateNormalizedTime > 0.3f)
				{
					mActorController.IsCollsionEnabled = false;
				}
			}
			else
			{
				if (animatorStateID != STATE_WalkForward && animatorStateID != STATE_RunForward)
				{
					return;
				}
				mActorController.IsGravityEnabled = true;
				mActorController.IsCollsionEnabled = true;
				mActorController.FixGroundPenetration = true;
				mActorController.SetGround(null);
				if (!mIsExitTriggered)
				{
					mIsExitTriggered = true;
					if (mWalkRunMotion != null && mWalkRunMotion.IsEnabled)
					{
						mWalkRunMotion.StartInRun = mWalkRunMotion.IsRunActive;
						mWalkRunMotion.StartInWalk = !mWalkRunMotion.StartInRun;
						Deactivate();
					}
					else
					{
						Deactivate();
					}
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
			float maxDistance = _MaxDistance;
			Transform transform = mActorController._Transform;
			Vector3 rRayStart = transform.position + transform.up * _MinHeight;
			Vector3 forward = transform.forward;
			float maxDistance2 = _MaxDistance;
			if (!RaycastExt.SafeRaycast(rRayStart, forward, out mRaycastHitInfo, maxDistance2, _ClimbableLayers, transform))
			{
				return false;
			}
			float distance = mRaycastHitInfo.distance;
			if (distance < _MinDistance)
			{
				return false;
			}
			rRayStart = transform.position + transform.up * _MaxHeight;
			if (RaycastExt.SafeRaycast(rRayStart, forward, out mRaycastHitInfo, maxDistance2, _ClimbableLayers, transform))
			{
				return false;
			}
			rRayStart += transform.forward * (distance + 0.01f);
			forward = -transform.up;
			maxDistance2 = _MaxHeight;
			if (!RaycastExt.SafeRaycast(rRayStart, -mMotionController.transform.up, out mRaycastHitInfo, _MaxHeight - _MinHeight + 0.01f, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			Vector3 vector = transform.InverseTransformPoint(mRaycastHitInfo.point);
			rRayStart = transform.position + transform.up * (vector.y - 0.01f);
			forward = transform.forward;
			maxDistance2 = _MaxDistance;
			if (!RaycastExt.SafeRaycast(rRayStart, mMotionController.transform.forward, out mRaycastHitInfo, maxDistance, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			rRayStart = mRaycastHitInfo.point + mActorController.transform.forward * 0.3f + mActorController._Transform.up * 0.2f;
			if (RaycastExt.SafeRaycast(rRayStart, -mMotionController.transform.up, out var _, _MinHeight, _ClimbableLayers, mActorController._Transform))
			{
				return false;
			}
			return true;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_WalkVault_1m)
			{
				return true;
			}
			if (rStateID == STATE_WalkForward)
			{
				return true;
			}
			if (rStateID == STATE_RunVault_1m)
			{
				return true;
			}
			if (rStateID == STATE_RunForward)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_WalkVault_1m)
			{
				return true;
			}
			if (rStateID == STATE_WalkForward)
			{
				return true;
			}
			if (rStateID == STATE_RunVault_1m)
			{
				return true;
			}
			if (rStateID == STATE_RunForward)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_WalkVault_1m)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_WalkVault_1m)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_RunVault_1m)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_RunVault_1m)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkVault_1m_WalkForward)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunVault_1m_RunForward)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_WalkVault_1m = mMotionController.AddAnimatorName("Entry -> Base Layer.Vault_1m-SM.WalkVault_1m");
			TRANS_AnyState_WalkVault_1m = mMotionController.AddAnimatorName("AnyState -> Base Layer.Vault_1m-SM.WalkVault_1m");
			TRANS_EntryState_RunVault_1m = mMotionController.AddAnimatorName("Entry -> Base Layer.Vault_1m-SM.RunVault_1m");
			TRANS_AnyState_RunVault_1m = mMotionController.AddAnimatorName("AnyState -> Base Layer.Vault_1m-SM.RunVault_1m");
			STATE_WalkVault_1m = mMotionController.AddAnimatorName("Base Layer.Vault_1m-SM.WalkVault_1m");
			TRANS_WalkVault_1m_WalkForward = mMotionController.AddAnimatorName("Base Layer.Vault_1m-SM.WalkVault_1m -> Base Layer.Vault_1m-SM.WalkForward");
			STATE_WalkForward = mMotionController.AddAnimatorName("Base Layer.Vault_1m-SM.WalkForward");
			STATE_RunVault_1m = mMotionController.AddAnimatorName("Base Layer.Vault_1m-SM.RunVault_1m");
			TRANS_RunVault_1m_RunForward = mMotionController.AddAnimatorName("Base Layer.Vault_1m-SM.RunVault_1m -> Base Layer.Vault_1m-SM.RunForward");
			STATE_RunForward = mMotionController.AddAnimatorName("Base Layer.Vault_1m-SM.RunForward");
		}
	}
}
