using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Simple Motion")]
	[MotionDescription("Generic motion that can support any basic Mecanim animation. This is an easy way to associate simple animations with characters.")]
	public class SimpleMotion : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public int _PhaseID;

		public float _ExitTime = 1f;

		public string _ExitState = "";

		public bool _ExitOnRelease;

		public bool _DisableGravity;

		public bool _DisableRootMotionRotation;

		public bool _DisableRootMotionMovement;

		private int mExitStateID;

		private bool mHasEnteredAnimatorState;

		private bool mWasGravityEnabled = true;

		public override bool VerifyTransition => false;

		public int PhaseID
		{
			get
			{
				return _PhaseID;
			}
			set
			{
				_PhaseID = value;
			}
		}

		public float ExitTime
		{
			get
			{
				return _ExitTime;
			}
			set
			{
				_ExitTime = value;
			}
		}

		public string ExitState
		{
			get
			{
				return _ExitState;
			}
			set
			{
				_ExitState = value;
			}
		}

		public bool ExitOnRelease
		{
			get
			{
				return _ExitOnRelease;
			}
			set
			{
				_ExitOnRelease = value;
			}
		}

		public bool DisableGravity
		{
			get
			{
				return _DisableGravity;
			}
			set
			{
				_DisableGravity = value;
			}
		}

		public bool DisableRootMotionRotation
		{
			get
			{
				return _DisableRootMotionRotation;
			}
			set
			{
				_DisableRootMotionRotation = value;
			}
		}

		public bool DisableRootMotionMovement
		{
			get
			{
				return _DisableRootMotionMovement;
			}
			set
			{
				_DisableRootMotionMovement = value;
			}
		}

		public SimpleMotion()
		{
			_Priority = 10f;
			mIsStartable = true;
		}

		public SimpleMotion(MotionController rController)
			: base(rController)
		{
			_Priority = 10f;
			mIsStartable = true;
		}

		public override void LoadAnimatorData()
		{
			if (_ExitState.Length > 0)
			{
				mExitStateID = mMotionController.AddAnimatorName(_ExitState);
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
			if (_ActionAlias.Length > 0 && mMotionController.InputSource.IsJustPressed(_ActionAlias))
			{
				mHasEnteredAnimatorState = false;
				return true;
			}
			return false;
		}

		public override bool TestUpdate()
		{
			if (mIsAnimatorActive && mMotionLayer._AnimatorTransitionID == 0)
			{
				mHasEnteredAnimatorState = true;
			}
			if (mHasEnteredAnimatorState)
			{
				if ((mExitStateID == 0 || mMotionLayer._AnimatorStateID == mExitStateID) && _ExitTime > 0f && mMotionLayer._AnimatorStateNormalizedTime >= _ExitTime)
				{
					return false;
				}
				if (_ExitOnRelease && _ActionAlias.Length > 0 && mMotionController.InputSource.IsReleased(_ActionAlias))
				{
					return false;
				}
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			mHasEnteredAnimatorState = false;
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, _PhaseID, rAutoClear: true);
			if (_DisableGravity)
			{
				mWasGravityEnabled = mActorController._IsGravityEnabled;
				mActorController.IsGravityEnabled = false;
			}
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			if (_DisableGravity)
			{
				mActorController.IsGravityEnabled = mWasGravityEnabled;
			}
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
			if (_DisableRootMotionRotation)
			{
				rRotationDelta = Quaternion.identity;
			}
			if (_DisableRootMotionMovement)
			{
				rVelocityDelta = Vector3.zero;
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
		}
	}
}
