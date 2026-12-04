using System;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Helpers;

namespace com.ootii.Cameras
{
	[AddComponentMenu("ootii/Camera Rigs/Scroller Rig")]
	public class ScrollerRig : BaseCameraRig
	{
		public Vector3 _AnchorOffset = new Vector3(0f, 1f, -3f);

		public Vector3 _LookDirection = new Vector3(0f, 0f, 1f);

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
				if (_Anchor != null && base.enabled)
				{
					ICharacterController component2 = InterfaceHelper.GetComponent<ICharacterController>(_Anchor.gameObject);
					if (component2 != null)
					{
						base.IsInternalUpdateEnabled = false;
						IsFixedUpdateEnabled = false;
						component2.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(component2.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
					}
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

		public Vector3 LookDirection
		{
			get
			{
				return _LookDirection;
			}
			set
			{
				_LookDirection = value;
				if (_Transform != null)
				{
					_Transform.rotation = Quaternion.LookRotation(_LookDirection);
				}
			}
		}

		protected override void Awake_Camera()
		{
			base.Awake_Camera();
			if (_Anchor != null && base.enabled)
			{
				ICharacterController component = InterfaceHelper.GetComponent<ICharacterController>(_Anchor.gameObject);
				if (component != null)
				{
					base.IsInternalUpdateEnabled = false;
					IsFixedUpdateEnabled = false;
					component.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(component.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
			}
			_Transform.rotation = Quaternion.LookRotation(_LookDirection);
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
			}
		}

		protected void OnDisable()
		{
			if (_Anchor != null)
			{
				ICharacterController component = InterfaceHelper.GetComponent<ICharacterController>(_Anchor.gameObject);
				if (component != null && component.OnControllerPostLateUpdate != null)
				{
					component.OnControllerPostLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(component.OnControllerPostLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
			}
		}

		public override void RigLateUpdate(float rDeltaTime, int rUpdateIndex)
		{
			Vector3 position = _Anchor.position + _AnchorOffset;
			_Transform.position = position;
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
