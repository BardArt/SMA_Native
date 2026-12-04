using System;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Geometry;
using com.ootii.Helpers;
using com.ootii.Input;

namespace com.ootii.Cameras
{
	[AddComponentMenu("ootii/Camera Rigs/Orbit Rig")]
	public class OrbitRig : BaseCameraRig
	{
		private const float MIN_PITCH = 10f;

		private const float MAX_PITCH = 170f;

		public GameObject _InputSourceOwner;

		public Vector3 _AnchorOffset = new Vector3(0f, 2f, 0f);

		public float _Radius = 4f;

		public float _RotationSpeed = 120f;

		public bool _InvertPitch = true;

		protected float mDegreesPer60FPSTick = 1f;

		protected Vector3 mToCameraDirection = Vector3.back;

		protected Quaternion mTilt = Quaternion.identity;

		protected IInputSource mInputSource;

		public GameObject InputSourceOwner
		{
			get
			{
				return _InputSourceOwner;
			}
			set
			{
				_InputSourceOwner = value;
				if (_InputSourceOwner != null)
				{
					mInputSource = InterfaceHelper.GetComponent<IInputSource>(_InputSourceOwner);
				}
			}
		}

		public override Transform Anchor
		{
			get
			{
				return _Anchor;
			}
			set
			{
				if (_Anchor != null)
				{
					ICharacterController component = InterfaceHelper.GetComponent<ICharacterController>(_Anchor.gameObject);
					if (component != null)
					{
						component.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(component.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
					}
				}
				_Anchor = value;
				if (!(_Anchor != null) || !base.enabled)
				{
					return;
				}
				ICharacterController component2 = InterfaceHelper.GetComponent<ICharacterController>(_Anchor.gameObject);
				if (component2 == null)
				{
					IBaseCameraAnchor component3 = _Anchor.GetComponent<IBaseCameraAnchor>();
					if (component3 != null)
					{
						base.IsInternalUpdateEnabled = false;
						IsFixedUpdateEnabled = false;
						component3.OnAnchorPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(component3.OnAnchorPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
					}
					else
					{
						base.IsInternalUpdateEnabled = true;
					}
				}
				else
				{
					base.IsInternalUpdateEnabled = false;
					IsFixedUpdateEnabled = false;
					component2.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(component2.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
			}
		}

		public Vector3 AnchorOffset
		{
			get
			{
				return _AnchorOffset;
			}
			set
			{
				_AnchorOffset = value;
			}
		}

		public float Radius
		{
			get
			{
				return _Radius;
			}
			set
			{
				_Radius = value;
			}
		}

		public virtual float RotationSpeed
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

		public virtual bool InvertPitch
		{
			get
			{
				return _InvertPitch;
			}
			set
			{
				_InvertPitch = value;
			}
		}

		public virtual float LocalYaw
		{
			get
			{
				float num = 0f;
				Transform anchor = _Anchor;
				num = ((!(anchor == null)) ? (Quaternion.Inverse(anchor.rotation) * _Transform.rotation).eulerAngles.y : _Transform.rotation.eulerAngles.y);
				if (num > 180f)
				{
					num -= 360f;
				}
				else if (num < -180f)
				{
					num += 360f;
				}
				return num;
			}
		}

		public virtual float LocalPitch
		{
			get
			{
				float num = 0f;
				Transform anchor = _Anchor;
				num = ((!(anchor == null)) ? (Quaternion.Inverse(anchor.rotation) * _Transform.rotation).eulerAngles.x : _Transform.rotation.eulerAngles.x);
				if (num > 180f)
				{
					num -= 360f;
				}
				else if (num < -180f)
				{
					num += 360f;
				}
				return num;
			}
		}

		protected override void Awake_Camera()
		{
			base.Awake_Camera();
			if (_Anchor != null && base.enabled)
			{
				ICharacterController component = InterfaceHelper.GetComponent<ICharacterController>(_Anchor.gameObject);
				if (component == null)
				{
					IBaseCameraAnchor component2 = _Anchor.GetComponent<IBaseCameraAnchor>();
					if (component2 != null)
					{
						base.IsInternalUpdateEnabled = false;
						IsFixedUpdateEnabled = false;
						component2.OnAnchorPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(component2.OnAnchorPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
					}
					else
					{
						base.IsInternalUpdateEnabled = true;
					}
				}
				else
				{
					base.IsInternalUpdateEnabled = false;
					IsFixedUpdateEnabled = false;
					component.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(component.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
				mTilt = QuaternionExt.FromToRotation(_Transform.up, _Anchor.up);
				mToCameraDirection = _Transform.position - _Anchor.position;
				mToCameraDirection.y = 0f;
				mToCameraDirection.Normalize();
				if (mToCameraDirection.sqrMagnitude == 0f)
				{
					mToCameraDirection = -_Anchor.forward;
				}
			}
			if (_InputSourceOwner != null)
			{
				mInputSource = InterfaceHelper.GetComponent<IInputSource>(_InputSourceOwner);
			}
			mDegreesPer60FPSTick = _RotationSpeed / 60f;
		}

		protected void OnEnable()
		{
			if (!(_Anchor != null))
			{
				return;
			}
			ICharacterController component = InterfaceHelper.GetComponent<ICharacterController>(_Anchor.gameObject);
			if (component != null)
			{
				if (component.OnControllerPostLateUpdate != null)
				{
					component.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(component.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
				component.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(component.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				return;
			}
			IBaseCameraAnchor component2 = _Anchor.GetComponent<IBaseCameraAnchor>();
			if (component2 != null)
			{
				if (component2.OnAnchorPostLateUpdate != null)
				{
					component2.OnAnchorPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(component2.OnAnchorPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
				component2.OnAnchorPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(component2.OnAnchorPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
		}

		protected void OnDisable()
		{
			if (!(_Anchor != null))
			{
				return;
			}
			ICharacterController component = InterfaceHelper.GetComponent<ICharacterController>(_Anchor.gameObject);
			if (component != null && component.OnControllerPostLateUpdate != null)
			{
				component.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(component.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				return;
			}
			IBaseCameraAnchor component2 = _Anchor.GetComponent<IBaseCameraAnchor>();
			if (component2 != null)
			{
				component2.OnAnchorPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(component2.OnAnchorPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
		}

		public override void ExtrapolateAnchorPosition(out Vector3 rPosition, out Quaternion rRotation)
		{
			rPosition = _Anchor.position;
			rRotation = _Anchor.rotation;
			Vector3 vector = _Transform.position + _Transform.forward * _Radius;
			Quaternion quaternion = _Transform.rotation * Quaternion.Inverse(Quaternion.Euler(LocalPitch, LocalYaw, 0f));
			Vector3 vector2 = vector - quaternion * AnchorOffset;
			rPosition = vector2;
			rRotation = quaternion;
		}

		public override void RigLateUpdate(float rDeltaTime, int rUpdateIndex)
		{
			Vector3 vector = _Anchor.position + _Anchor.rotation * _AnchorOffset;
			Vector3 vector2 = _Transform.position;
			Quaternion rotation = _Transform.rotation;
			if (mFrameLockForward)
			{
				mFrameLockForward = false;
			}
			else if (_FrameForceToFollowAnchor)
			{
				Quaternion quaternion = QuaternionExt.FromToRotation(_Anchor.up, Vector3.up);
				Quaternion quaternion2 = Quaternion.AngleAxis(NumberHelper.GetHorizontalAngle(_Transform.forward, _Anchor.forward, _Anchor.up), quaternion * _Anchor.up);
				Quaternion quaternion3 = Quaternion.identity;
				if (mInputSource.IsViewingActivated)
				{
					float num = Vector3.Angle(mToCameraDirection, quaternion * _Anchor.up);
					float num2 = (_InvertPitch ? (-1f) : 1f) * mInputSource.ViewY;
					if (num < 10f && num2 > 0f)
					{
						num2 = 0f;
					}
					else if (num > 170f && num2 < 0f)
					{
						num2 = 0f;
					}
					quaternion3 = Quaternion.AngleAxis(num2, quaternion * _Transform.right);
				}
				mToCameraDirection = quaternion3 * quaternion2 * mToCameraDirection;
				mTilt = QuaternionExt.FromToRotation(mTilt.Up(), _Anchor.up) * mTilt;
				Vector3 vector3 = mTilt * mToCameraDirection;
				if (vector3.sqrMagnitude == 0f)
				{
					vector3 = -_Anchor.forward;
				}
				vector2 = vector + vector3.normalized * _Radius;
				rotation = Quaternion.LookRotation(vector - vector2, _Anchor.up);
				_FrameForceToFollowAnchor = false;
			}
			else
			{
				if (mInputSource.IsViewingActivated)
				{
					Quaternion quaternion4 = QuaternionExt.FromToRotation(_Anchor.up, Vector3.up);
					Quaternion quaternion5 = Quaternion.AngleAxis(mInputSource.ViewX * mDegreesPer60FPSTick, quaternion4 * _Transform.up);
					float num3 = Vector3.Angle(mToCameraDirection, quaternion4 * _Anchor.up);
					float num4 = (_InvertPitch ? (-1f) : 1f) * mInputSource.ViewY;
					if (num3 < 10f && num4 > 0f)
					{
						num4 = 0f;
					}
					else if (num3 > 170f && num4 < 0f)
					{
						num4 = 0f;
					}
					Quaternion quaternion6 = Quaternion.AngleAxis(num4, quaternion4 * _Transform.right);
					mToCameraDirection = quaternion6 * quaternion5 * mToCameraDirection;
				}
				mTilt = QuaternionExt.FromToRotation(mTilt.Up(), _Anchor.up) * mTilt;
				Vector3 vector4 = mTilt * mToCameraDirection;
				if (vector4.sqrMagnitude == 0f)
				{
					vector4 = -_Anchor.forward;
				}
				vector2 = vector + vector4.normalized * _Radius;
				rotation = Quaternion.LookRotation(vector - vector2, _Anchor.up);
			}
			_Transform.position = vector2;
			_Transform.rotation = rotation;
		}

		private void OnControllerLateUpdate(ICharacterController rController, float rDeltaTime, int rUpdateIndex)
		{
			RigLateUpdate(rDeltaTime, rUpdateIndex);
			if (mOnPostLateUpdate != null)
			{
				mOnPostLateUpdate(rDeltaTime, mUpdateIndex, this);
			}
		}

		public override void ClearTargetForward()
		{
			mFrameLockForward = false;
		}

		public override void SetTargetYawPitch(float rYaw, float rPitch, float rSpeed = -1f, bool rAutoClearTarget = true)
		{
			Vector3 vector = _Anchor.position + _Anchor.rotation * _AnchorOffset;
			Quaternion quaternion = QuaternionExt.FromToRotation(_Anchor.up, Vector3.up);
			Quaternion quaternion2 = Quaternion.AngleAxis(rYaw - LocalYaw, quaternion * _Transform.up);
			float num = Vector3.Angle(mToCameraDirection, quaternion * _Anchor.up);
			float num2 = rPitch - LocalPitch;
			if (num < 10f && num2 > 0f)
			{
				num2 = 0f;
			}
			else if (num > 170f && num2 < 0f)
			{
				num2 = 0f;
			}
			Quaternion quaternion3 = Quaternion.AngleAxis(num2, quaternion * _Transform.right);
			mToCameraDirection = quaternion3 * quaternion2 * mToCameraDirection;
			mTilt = QuaternionExt.FromToRotation(mTilt.Up(), _Anchor.up) * mTilt;
			Vector3 vector2 = mTilt * mToCameraDirection;
			if (vector2.sqrMagnitude == 0f)
			{
				vector2 = -_Anchor.forward;
			}
			Vector3 vector3 = vector + vector2.normalized * _Radius;
			Quaternion rotation = Quaternion.LookRotation(vector - vector3, _Anchor.up);
			_Transform.position = vector3;
			_Transform.rotation = rotation;
		}

		public override void SetTargetForward(Vector3 rForward, float rSpeed = -1f, bool rAutoClearTarget = true)
		{
			mFrameLockForward = true;
			Vector3 vector = _Anchor.position + _Anchor.rotation * _AnchorOffset;
			_Transform.position = vector - rForward * _Radius;
			_Transform.rotation = Quaternion.LookRotation(rForward, _Anchor.up);
			mToCameraDirection = -rForward;
		}
	}
}
