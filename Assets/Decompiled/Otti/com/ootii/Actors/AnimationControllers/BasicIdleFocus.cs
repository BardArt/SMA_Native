using System;
using UnityEngine;
using com.ootii.Geometry;
using com.ootii.Graphics;
using com.ootii.Helpers;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Basic Idle Focus")]
	[MotionDescription("Top down game style idle where the character focuses on a mouse, input direction, target position, or target.")]
	public class BasicIdleFocus : BasicIdle
	{
		public int _TargetIndex = -1;

		[NonSerialized]
		protected GameObject mTarget;

		public Vector3 _TargetPosition = Vector3.zero;

		public bool _RotateToMouse = true;

		public bool _RotateToInput;

		public bool _RotateRelativeToCamera = true;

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

		public bool RotateRelativeToCamera
		{
			get
			{
				return _RotateRelativeToCamera;
			}
			set
			{
				_RotateRelativeToCamera = value;
			}
		}

		public BasicIdleFocus()
		{
			_RotationSpeed = 360f;
			_RotateWithCamera = false;
		}

		public BasicIdleFocus(MotionController rController)
			: base(rController)
		{
			_RotationSpeed = 360f;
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
			rMovement = Vector3.zero;
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mMovement = Vector3.zero;
			mRotation = Quaternion.identity;
			_ = mMotionController._Transform.rotation;
			Vector3 vector = mMotionController._Transform.forward;
			if (mTarget != null)
			{
				vector = (mTarget.transform.position - mMotionController._Transform.position).normalized;
				Quaternion.LookRotation(vector, mMotionController._Transform.up);
			}
			else if (_TargetPosition.sqrMagnitude > 0f)
			{
				vector = (_TargetPosition - mMotionController._Transform.position).normalized;
				Quaternion.LookRotation(vector, mMotionController._Transform.up);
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
				Quaternion.LookRotation(vector, mMotionController._Transform.up);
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
				if (_RotateRelativeToCamera)
				{
					vector3 = Quaternion.AngleAxis(Camera.main.transform.rotation.eulerAngles.y, Vector3.up) * vector3;
				}
				Vector3 vector4 = position;
				vector4.x += vector3.x;
				vector4.z += vector3.z;
				vector = (vector4 - mMotionController._Transform.position).normalized;
				if (vector.sqrMagnitude > 0f)
				{
					Quaternion.LookRotation(vector, mMotionController._Transform.up);
				}
			}
			RotateToDirection(vector, _RotationSpeed, rDeltaTime, ref mRotation);
			if (base.ShowDebug)
			{
				GraphicsManager.DrawLine(mMotionController._Transform.position, mMotionController._Transform.position + vector, Color.blue);
			}
			if (_Form <= 0 && mActiveForm != mMotionController.CurrentForm)
			{
				mActiveForm = mMotionController.CurrentForm;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, PHASE_START, mActiveForm, 0, rAutoClear: true);
			}
		}

		protected void RotateToDirection(Vector3 rForward, float rSpeed, float rDeltaTime, ref Quaternion rRotation)
		{
			Quaternion quaternion = QuaternionExt.FromToRotation(mMotionController._Transform.up, Vector3.up);
			Vector3 rFrom = quaternion * mMotionController._Transform.forward;
			Vector3 rTo = quaternion * rForward;
			float num = NumberHelper.GetHorizontalAngle(rFrom, rTo);
			if (rSpeed > 0f && Mathf.Abs(num) > rSpeed * rDeltaTime)
			{
				num = Mathf.Sign(num) * rSpeed * rDeltaTime;
			}
			rRotation = Quaternion.AngleAxis(num, Vector3.up);
		}

		private float ScreenAngle(Vector2 rFrom, Vector2 rTo)
		{
			return Mathf.Atan2(rFrom.y - rTo.y, rFrom.x - rTo.x) * 57.29578f + 90f;
		}
	}
}
