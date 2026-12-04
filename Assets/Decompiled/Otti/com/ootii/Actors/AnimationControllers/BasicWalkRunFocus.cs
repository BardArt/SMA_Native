using System;
using UnityEngine;
using com.ootii.Graphics;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Basic Walk Run Focus")]
	[MotionDescription("Top down game style movement where the character focus on a mouse, input direction, target position, or target.")]
	public class BasicWalkRunFocus : BasicWalkRunStrafe
	{
		public int _TargetIndex = -1;

		[NonSerialized]
		protected GameObject mTarget;

		public Vector3 _TargetPosition = Vector3.zero;

		public bool _RotateToMouse = true;

		public bool _RotateToInput;

		public bool _MoveRelativeToCamera = true;

		public bool _MoveRelativeToActor;

		protected Vector3 mStoredInputForward = Vector3.zero;

		public int TargetIndex
		{
			get
			{
				return _TargetIndex;
			}
			set
			{
				_TargetIndex = value;
				mTarget = mMotionController.GetStoredGameObject(ref _TargetIndex);
			}
		}

		public GameObject Target
		{
			get
			{
				return mTarget;
			}
			set
			{
				mTarget = value;
				if (mTarget != null)
				{
					_TargetPosition = Vector3.zero;
					_RotateToInput = false;
					_RotateToMouse = false;
				}
			}
		}

		public Vector3 TargetPosition
		{
			get
			{
				return _TargetPosition;
			}
			set
			{
				_TargetPosition = value;
				if (_TargetPosition.sqrMagnitude > 0f)
				{
					Target = null;
					_RotateToInput = false;
					_RotateToMouse = false;
				}
			}
		}

		public bool RotateToMouse
		{
			get
			{
				return _RotateToMouse;
			}
			set
			{
				_RotateToMouse = value;
				if (_RotateToMouse)
				{
					Target = null;
					_TargetPosition = Vector3.zero;
					_RotateToInput = false;
				}
			}
		}

		public bool RotateToInput
		{
			get
			{
				return _RotateToInput;
			}
			set
			{
				_RotateToInput = value;
				if (_RotateToInput)
				{
					Target = null;
					_TargetPosition = Vector3.zero;
					_RotateToMouse = false;
				}
			}
		}

		public bool MoveRelativeToCamera
		{
			get
			{
				return _MoveRelativeToCamera;
			}
			set
			{
				_MoveRelativeToCamera = value;
				if (_MoveRelativeToCamera)
				{
					_MoveRelativeToActor = false;
				}
			}
		}

		public bool MoveRelativeToActor
		{
			get
			{
				return _MoveRelativeToActor;
			}
			set
			{
				_MoveRelativeToActor = value;
				if (_MoveRelativeToActor)
				{
					_MoveRelativeToCamera = false;
				}
			}
		}

		public BasicWalkRunFocus()
		{
			_RequireTarget = false;
			_RotateWithCamera = false;
		}

		public BasicWalkRunFocus(MotionController rController)
			: base(rController)
		{
			_RequireTarget = false;
			_RotateWithCamera = false;
		}

		public override void Awake()
		{
			base.Awake();
			TargetIndex = _TargetIndex;
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			rRotation = Quaternion.identity;
			float num = (IsRunActive ? _RunSpeed : _WalkSpeed);
			if (num > 0f)
			{
				if (_RotateToMouse || mTarget != null || _TargetPosition.sqrMagnitude > 0f)
				{
					rMovement = rMovement.normalized;
				}
				else if (_RotateToInput)
				{
					rMovement = Vector3.forward;
				}
				rMovement = rMovement.normalized * (num * rDeltaTime);
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mMovement = Vector3.zero;
			mRotation = Quaternion.identity;
			SmoothInput();
			Quaternion quaternion = mMotionController._Transform.rotation;
			Vector3 vector = mMotionController._Transform.forward;
			if (mTarget != null)
			{
				vector = (mTarget.transform.position - mMotionController._Transform.position).normalized;
				quaternion = Quaternion.LookRotation(vector, mMotionController._Transform.up);
			}
			else if (_TargetPosition.sqrMagnitude > 0f)
			{
				vector = (_TargetPosition - mMotionController._Transform.position).normalized;
				quaternion = Quaternion.LookRotation(vector, mMotionController._Transform.up);
			}
			else if (_RotateToMouse)
			{
				Vector2 vector2 = Camera.main.WorldToScreenPoint(mMotionController._Transform.position);
				Vector2 normalized = ((Vector2)UnityEngine.Input.mousePosition - vector2).normalized;
				vector = new Vector3(normalized.x, 0f, normalized.y);
				if (Camera.main != null)
				{
					vector = Quaternion.AngleAxis(Camera.main.transform.rotation.eulerAngles.y, Vector3.up) * vector;
				}
				quaternion = Quaternion.LookRotation(vector, mMotionController._Transform.up);
			}
			else if (_RotateToInput)
			{
				Vector3 position = mMotionController._Transform.position;
				Vector3 vector3 = mMotionController.State.InputForward;
				if (vector3.sqrMagnitude == 0f)
				{
					vector3 = mStoredInputForward;
				}
				else
				{
					mStoredInputForward = vector3.normalized;
				}
				if (_MoveRelativeToCamera)
				{
					vector3 = Quaternion.AngleAxis(Camera.main.transform.rotation.eulerAngles.y, Vector3.up) * vector3;
				}
				Vector3 vector4 = position;
				vector4.x += vector3.x;
				vector4.z += vector3.z;
				vector = (vector4 - mMotionController._Transform.position).normalized;
				if (vector.sqrMagnitude > 0f)
				{
					quaternion = Quaternion.LookRotation(vector, mMotionController._Transform.up);
				}
			}
			RotateToDirection(vector, _RotationSpeed, rDeltaTime, ref mRotation);
			if (base.ShowDebug)
			{
				GraphicsManager.DrawLine(mMotionController._Transform.position, mMotionController._Transform.position + vector, Color.blue);
			}
			Vector3 vector5 = new Vector3(mInputX.Average, 0f, mInputY.Average);
			if (_RotateToMouse || mTarget != null || _TargetPosition.sqrMagnitude > 0f)
			{
				if (_MoveRelativeToCamera)
				{
					vector5 = Camera.main.transform.rotation * vector5;
				}
				if (_MoveRelativeToActor)
				{
					vector5 = quaternion * vector5;
				}
				vector5 = Quaternion.Inverse(quaternion) * vector5;
			}
			else if (_RotateToInput)
			{
				vector5 = Vector3.forward;
			}
			else
			{
				if (_MoveRelativeToCamera)
				{
					vector5 = Camera.main.transform.rotation * vector5;
				}
				if (_MoveRelativeToActor)
				{
					vector5 = quaternion * vector5;
				}
				vector5 = Quaternion.Inverse(quaternion) * vector5;
			}
			mMotionController.State.InputX = vector5.x;
			mMotionController.State.InputY = vector5.z;
			mMotionController.State.InputForward = vector5;
			if (_Form <= 0 && mActiveForm != mMotionController.CurrentForm)
			{
				mActiveForm = mMotionController.CurrentForm;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, PHASE_START, mActiveForm, 0, rAutoClear: true);
			}
		}

		private float ScreenAngle(Vector2 rFrom, Vector2 rTo)
		{
			return Mathf.Atan2(rFrom.y - rTo.y, rFrom.x - rTo.x) * 57.29578f + 90f;
		}
	}
}
