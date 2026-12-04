using UnityEngine;
using com.ootii.Geometry;
using com.ootii.Helpers;
using com.ootii.Timing;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Balance Walk")]
	[MotionDescription("Slow walk for balance beams and tight ropes.")]
	public class BalanceWalk : MotionControllerMotion
	{
		private const float EPSILON = 0.01f;

		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 1400;

		public const int PHASE_FALL = 1405;

		public const int PHASE_END = 1410;

		public float _MinBeamWidth = 0.05f;

		public float _MaxBeamWidth = 0.1f;

		public bool _RotateWithInput = true;

		public bool _RotateWithView;

		public float _RotationSpeed = 120f;

		public bool _ActivateUsingRaycasts = true;

		public bool _ActivateUsingLayers;

		public int _BalanceLayers;

		protected float mDegreesPer60FPSTick = 1f;

		protected bool mIsFalling;

		protected Vector3 mPushDirection = Vector3.zero;

		public static int TRANS_EntryState_BalanceIdlePose = -1;

		public static int TRANS_AnyState_BalanceIdlePose = -1;

		public static int STATE_BalanceForward = -1;

		public static int TRANS_BalanceForward_BalanceBackward = -1;

		public static int TRANS_BalanceForward_BalanceIdlePose = -1;

		public static int TRANS_BalanceForward_IdlePose = -1;

		public static int TRANS_BalanceForward_BalanceFallLeft = -1;

		public static int STATE_BalanceBackward = -1;

		public static int TRANS_BalanceBackward_BalanceForward = -1;

		public static int TRANS_BalanceBackward_BalanceIdlePose = -1;

		public static int TRANS_BalanceBackward_IdlePose = -1;

		public static int TRANS_BalanceBackward_BalanceFallLeft = -1;

		public static int STATE_BalanceIdlePose = -1;

		public static int TRANS_BalanceIdlePose_BalanceForward = -1;

		public static int TRANS_BalanceIdlePose_BalanceBackward = -1;

		public static int TRANS_BalanceIdlePose_IdlePose = -1;

		public static int TRANS_BalanceIdlePose_BalanceFallLeft = -1;

		public static int STATE_IdlePose = -1;

		public static int TRANS_IdlePose_BalanceIdlePose = -1;

		public static int STATE_BalanceFallLeft = -1;

		public float MinBeamWidth
		{
			get
			{
				return _MinBeamWidth;
			}
			set
			{
				_MinBeamWidth = value;
			}
		}

		public float MaxBeamWidth
		{
			get
			{
				return _MaxBeamWidth;
			}
			set
			{
				_MaxBeamWidth = value;
			}
		}

		public bool RotateWithInput
		{
			get
			{
				return _RotateWithInput;
			}
			set
			{
				_RotateWithInput = value;
				if (_RotateWithInput)
				{
					_RotateWithView = false;
				}
			}
		}

		public bool RotateWithView
		{
			get
			{
				return _RotateWithView;
			}
			set
			{
				_RotateWithView = value;
				if (_RotateWithView)
				{
					_RotateWithInput = false;
				}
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
				mDegreesPer60FPSTick = _RotationSpeed / 60f;
			}
		}

		public bool ActivateUsingRaycasts
		{
			get
			{
				return _ActivateUsingRaycasts;
			}
			set
			{
				_ActivateUsingRaycasts = value;
			}
		}

		public bool ActivateUsingLayers
		{
			get
			{
				return _ActivateUsingLayers;
			}
			set
			{
				_ActivateUsingLayers = value;
			}
		}

		public int BalanceLayers
		{
			get
			{
				return _BalanceLayers;
			}
			set
			{
				_BalanceLayers = value;
			}
		}

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_BalanceForward)
				{
					return true;
				}
				if (animatorStateID == STATE_BalanceBackward)
				{
					return true;
				}
				if (animatorStateID == STATE_BalanceIdlePose)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorStateID == STATE_BalanceFallLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_BalanceIdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_BalanceIdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceForward_BalanceBackward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceForward_BalanceIdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceForward_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceForward_BalanceFallLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceBackward_BalanceForward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceBackward_BalanceIdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceBackward_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceBackward_BalanceFallLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceIdlePose_BalanceForward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceIdlePose_BalanceBackward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceIdlePose_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_BalanceIdlePose_BalanceFallLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_BalanceIdlePose)
				{
					return true;
				}
				return false;
			}
		}

		public BalanceWalk()
		{
			_Priority = 15f;
			mIsStartable = true;
		}

		public BalanceWalk(MotionController rController)
			: base(rController)
		{
			_Priority = 15f;
			mIsStartable = true;
		}

		public override void Awake()
		{
			base.Awake();
			mDegreesPer60FPSTick = _RotationSpeed / 60f;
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
			if (!TestBeamWidth(_MinBeamWidth, _MaxBeamWidth))
			{
				return false;
			}
			return true;
		}

		public override bool TestUpdate()
		{
			if (mIsActivatedFrame)
			{
				return true;
			}
			if (mIsAnimatorActive && !IsInMotionState)
			{
				return false;
			}
			if (mMotionController.IsGrounded && mIsFalling)
			{
				return false;
			}
			if (mMotionLayer._AnimatorStateID == STATE_BalanceFallLeft && mMotionLayer._AnimatorStateNormalizedTime > 0.3f)
			{
				return false;
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			mIsFalling = false;
			mPushDirection = Vector3.zero;
			mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1400, rAutoClear: true);
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			rRotation = Quaternion.identity;
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mMovement = Vector3.zero;
			if (_RotateWithInput)
			{
				mRotation = Quaternion.identity;
				GetRotationVelocityWithInput(rDeltaTime, ref mRotation);
			}
			else if (_RotateWithView)
			{
				mAngularVelocity = Vector3.zero;
				GetRotationVelocityWithView(rDeltaTime, ref mAngularVelocity);
			}
			if (!mActorController.State.IsGrounded)
			{
				if (!mIsFalling || mMotionLayer._AnimatorStateID != STATE_BalanceFallLeft)
				{
					mIsFalling = true;
					mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1405, rAutoClear: true);
				}
				if (RaycastExt.SafeSphereCast(mActorController._Transform.position + mActorController._Transform.up * mActorController._BaseRadius, -mActorController._Transform.up, mActorController._BaseRadius, out var rHitInfo, mActorController._BaseRadius * 2f, -1, mActorController._Transform))
				{
					Vector3 normalized = (rHitInfo.point - mActorController._Transform.position).normalized;
					if (normalized != -mActorController._Transform.up)
					{
						mPushDirection = -(normalized - Vector3.Project(normalized, mActorController._Transform.up));
					}
				}
				mMovement = mPushDirection * rDeltaTime;
			}
			if (mIsFalling)
			{
				return;
			}
			bool flag = TestBeamWidth(_MinBeamWidth, _MaxBeamWidth);
			if (mMotionLayer._AnimatorStateID == STATE_IdlePose)
			{
				if (flag)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1400, rAutoClear: true);
				}
				else if (mActorController.State.IsGrounded)
				{
					if (mMotionLayer._AnimatorStateNormalizedTime > 1f)
					{
						Deactivate();
					}
				}
				else
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1410, rAutoClear: true);
				}
			}
			else if (!flag)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1410, rAutoClear: true);
			}
		}

		private void GetRotationVelocityWithInput(float rDeltaTime, ref Quaternion rRotation)
		{
			if (mMotionController._InputSource != null && mMotionController._InputSource.IsViewingActivated)
			{
				float viewX = mMotionController._InputSource.ViewX;
				rRotation = Quaternion.Euler(0f, viewX * mDegreesPer60FPSTick, 0f);
			}
		}

		private void GetRotationVelocityWithView(float rDeltaTime, ref Vector3 rRotationalVelocity)
		{
			if (mMotionController._CameraTransform == null)
			{
				return;
			}
			float num = 0f;
			float smoothedDeltaTime = TimeManager.SmoothedDeltaTime;
			float horizontalAngle = NumberHelper.GetHorizontalAngle(mMotionController._Transform.forward, mMotionController._CameraTransform.forward);
			if (horizontalAngle > 0f)
			{
				if (_RotationSpeed == 0f)
				{
					num = horizontalAngle / smoothedDeltaTime;
				}
				else
				{
					num = ((!(_RotationSpeed < 0f)) ? _RotationSpeed : mMotionController._RotationSpeed);
					if (num * smoothedDeltaTime > horizontalAngle)
					{
						num = horizontalAngle / smoothedDeltaTime;
					}
				}
			}
			else if (horizontalAngle < 0f)
			{
				if (_RotationSpeed == 0f)
				{
					num = horizontalAngle / smoothedDeltaTime;
				}
				else
				{
					num = ((!(_RotationSpeed < 0f)) ? (0f - _RotationSpeed) : (0f - mMotionController._RotationSpeed));
					if (num * smoothedDeltaTime < horizontalAngle)
					{
						num = horizontalAngle / smoothedDeltaTime;
					}
				}
			}
			rRotationalVelocity = mMotionController._Transform.up * num;
		}

		private bool TestBeamWidth(float rMinWidth, float rMaxWidth)
		{
			if (_ActivateUsingLayers && mActorController.State.Ground != null)
			{
				GameObject gameObject = mActorController.State.Ground.gameObject;
				int num = 1 << gameObject.layer;
				if ((_BalanceLayers & num) > 0)
				{
					return true;
				}
			}
			if (_ActivateUsingRaycasts)
			{
				Vector3 vector = mActorController._Transform.position - mActorController._Transform.up * (mActorController._SkinWidth * 2f);
				float num2 = rMaxWidth * 3f;
				float num3 = num2 * 0.5f;
				Vector3 right = mActorController._Transform.right;
				RaycastHit rHitInfo2;
				if (RaycastExt.SafeRaycast(vector - right * num3, right, out var rHitInfo, num2, -1, mActorController._Transform))
				{
					right = -right;
					if (RaycastExt.SafeRaycast(vector - right * num3, right, out rHitInfo2, num2, -1, mActorController._Transform) && rHitInfo.collider == rHitInfo2.collider)
					{
						float num4 = Vector3.Distance(rHitInfo.point, rHitInfo2.point);
						if (num4 > rMinWidth && num4 - 0.01f < rMaxWidth && Vector3.Angle(rHitInfo.normal, rHitInfo2.normal) > 170f)
						{
							return true;
						}
					}
				}
				right = mActorController._Transform.forward;
				if (RaycastExt.SafeRaycast(vector - right * num3, right, out rHitInfo, num2, -1, mActorController._Transform))
				{
					right = -right;
					if (RaycastExt.SafeRaycast(vector - right * num3, right, out rHitInfo2, num2, -1, mActorController._Transform) && rHitInfo.collider == rHitInfo2.collider)
					{
						float num5 = Vector3.Distance(rHitInfo.point, rHitInfo2.point);
						if (num5 > rMinWidth && num5 - 0.01f < rMaxWidth && Vector3.Angle(rHitInfo.normal, rHitInfo2.normal) > 170f)
						{
							return true;
						}
					}
				}
				right = (mActorController._Transform.forward + mActorController._Transform.right).normalized;
				if (RaycastExt.SafeRaycast(vector - right * num3, right, out rHitInfo, num2, -1, mActorController._Transform))
				{
					right = -right;
					if (RaycastExt.SafeRaycast(vector - right * num3, right, out rHitInfo2, num2, -1, mActorController._Transform) && rHitInfo.collider == rHitInfo2.collider)
					{
						float num6 = Vector3.Distance(rHitInfo.point, rHitInfo2.point);
						if (num6 > rMinWidth && num6 - 0.01f < rMaxWidth && Vector3.Angle(rHitInfo.normal, rHitInfo2.normal) > 170f)
						{
							return true;
						}
					}
				}
				right = (mActorController._Transform.forward - mActorController._Transform.right).normalized;
				if (RaycastExt.SafeRaycast(vector - right * num3, right, out rHitInfo, num2, -1, mActorController._Transform))
				{
					right = -right;
					if (RaycastExt.SafeRaycast(vector - right * num3, right, out rHitInfo2, num2, -1, mActorController._Transform) && rHitInfo.collider == rHitInfo2.collider)
					{
						float num7 = Vector3.Distance(rHitInfo.point, rHitInfo2.point);
						if (num7 > rMinWidth && num7 - 0.01f < rMaxWidth && Vector3.Angle(rHitInfo.normal, rHitInfo2.normal) > 170f)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_BalanceForward)
			{
				return true;
			}
			if (rStateID == STATE_BalanceBackward)
			{
				return true;
			}
			if (rStateID == STATE_BalanceIdlePose)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_BalanceFallLeft)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_BalanceForward)
			{
				return true;
			}
			if (rStateID == STATE_BalanceBackward)
			{
				return true;
			}
			if (rStateID == STATE_BalanceIdlePose)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_BalanceFallLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_BalanceIdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_BalanceIdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceForward_BalanceBackward)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceForward_BalanceIdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceForward_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceForward_BalanceFallLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceBackward_BalanceForward)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceBackward_BalanceIdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceBackward_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceBackward_BalanceFallLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceIdlePose_BalanceForward)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceIdlePose_BalanceBackward)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceIdlePose_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_BalanceIdlePose_BalanceFallLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_BalanceIdlePose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_BalanceIdlePose = mMotionController.AddAnimatorName("Entry -> Base Layer.BalanceWalk-SM.BalanceIdlePose");
			TRANS_AnyState_BalanceIdlePose = mMotionController.AddAnimatorName("AnyState -> Base Layer.BalanceWalk-SM.BalanceIdlePose");
			STATE_BalanceForward = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceForward");
			TRANS_BalanceForward_BalanceBackward = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceForward -> Base Layer.BalanceWalk-SM.BalanceBackward");
			TRANS_BalanceForward_BalanceIdlePose = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceForward -> Base Layer.BalanceWalk-SM.BalanceIdlePose");
			TRANS_BalanceForward_IdlePose = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceForward -> Base Layer.BalanceWalk-SM.IdlePose");
			TRANS_BalanceForward_BalanceFallLeft = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceForward -> Base Layer.BalanceWalk-SM.BalanceFallLeft");
			STATE_BalanceBackward = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceBackward");
			TRANS_BalanceBackward_BalanceForward = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceBackward -> Base Layer.BalanceWalk-SM.BalanceForward");
			TRANS_BalanceBackward_BalanceIdlePose = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceBackward -> Base Layer.BalanceWalk-SM.BalanceIdlePose");
			TRANS_BalanceBackward_IdlePose = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceBackward -> Base Layer.BalanceWalk-SM.IdlePose");
			TRANS_BalanceBackward_BalanceFallLeft = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceBackward -> Base Layer.BalanceWalk-SM.BalanceFallLeft");
			STATE_BalanceIdlePose = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceIdlePose");
			TRANS_BalanceIdlePose_BalanceForward = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceIdlePose -> Base Layer.BalanceWalk-SM.BalanceForward");
			TRANS_BalanceIdlePose_BalanceBackward = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceIdlePose -> Base Layer.BalanceWalk-SM.BalanceBackward");
			TRANS_BalanceIdlePose_IdlePose = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceIdlePose -> Base Layer.BalanceWalk-SM.IdlePose");
			TRANS_BalanceIdlePose_BalanceFallLeft = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceIdlePose -> Base Layer.BalanceWalk-SM.BalanceFallLeft");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.IdlePose");
			TRANS_IdlePose_BalanceIdlePose = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.IdlePose -> Base Layer.BalanceWalk-SM.BalanceIdlePose");
			STATE_BalanceFallLeft = mMotionController.AddAnimatorName("Base Layer.BalanceWalk-SM.BalanceFallLeft");
		}
	}
}
