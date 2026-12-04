using System;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Helpers;

namespace com.ootii.Cameras
{
	[AddComponentMenu("ootii/Camera Rigs/Follow Rig")]
	public class FollowRig : BaseCameraRig
	{
		public Vector3 _AnchorOffset = new Vector3(0f, 2f, -3f);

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

		protected override void Awake_Camera()
		{
			base.Awake_Camera();
			if (!(_Anchor != null) || !base.enabled)
			{
				return;
			}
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
			rRotation = _Transform.rotation;
			rPosition = _Transform.position - Quaternion.Inverse(rRotation) * _AnchorOffset;
		}

		public override void RigLateUpdate(float rDeltaTime, int rUpdateIndex)
		{
			Vector3 position = _Anchor.position + _Anchor.rotation * _AnchorOffset;
			_Transform.position = position;
			_Transform.rotation = _Anchor.rotation;
		}

		private void OnControllerLateUpdate(ICharacterController rController, float rDeltaTime, int rUpdateIndex)
		{
			RigLateUpdate(rDeltaTime, rUpdateIndex);
			if (mOnPostLateUpdate != null)
			{
				mOnPostLateUpdate(rDeltaTime, mUpdateIndex, this);
			}
		}
	}
}
