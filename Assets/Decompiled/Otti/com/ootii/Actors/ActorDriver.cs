using UnityEngine;
using com.ootii.Helpers;
using com.ootii.Input;
using com.ootii.Timing;

namespace com.ootii.Actors
{
	[AddComponentMenu("ootii/Actor Drivers/Actor Driver")]
	public class ActorDriver : MonoBehaviour
	{
		public bool _IsEnabled = true;

		public GameObject _InputSourceOwner;

		public float _MovementSpeed = 5f;

		public float _RotationSpeed = 240f;

		public float _JumpForce = 10f;

		protected IInputSource mInputSource;

		protected ActorController mActorController;

		protected float mDegreesPer60FPSTick = 1f;

		public virtual bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
			}
		}

		public virtual GameObject InputSourceOwner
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

		public virtual float MovementSpeed
		{
			get
			{
				return _MovementSpeed;
			}
			set
			{
				_MovementSpeed = value;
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

		public virtual float JumpForce
		{
			get
			{
				return _JumpForce;
			}
			set
			{
				_JumpForce = value;
			}
		}

		protected virtual void Awake()
		{
			mActorController = base.gameObject.GetComponent<ActorController>();
			if (_InputSourceOwner != null)
			{
				mInputSource = InterfaceHelper.GetComponent<IInputSource>(_InputSourceOwner);
			}
			if (mInputSource == null)
			{
				mInputSource = InterfaceHelper.GetComponent<IInputSource>(base.gameObject);
			}
			if (mInputSource == null)
			{
				IInputSource[] components = InterfaceHelper.GetComponents<IInputSource>();
				for (int i = 0; i < components.Length; i++)
				{
					GameObject gameObject = ((MonoBehaviour)components[i]).gameObject;
					if (gameObject.activeSelf && components[i].IsEnabled)
					{
						mInputSource = components[i];
						_InputSourceOwner = gameObject;
					}
				}
			}
			mDegreesPer60FPSTick = _RotationSpeed / 60f;
		}

		protected virtual void Update()
		{
			if (_IsEnabled && !(mActorController == null) && mInputSource != null && mInputSource.IsEnabled)
			{
				float smoothedDeltaTime = TimeManager.SmoothedDeltaTime;
				if (mInputSource.IsViewingActivated)
				{
					float viewX = mInputSource.ViewX;
					Quaternion rYaw = Quaternion.Euler(0f, viewX * mDegreesPer60FPSTick, 0f);
					mActorController.Rotate(rYaw);
				}
				Vector3 rMovement = new Vector3(mInputSource.MovementX, 0f, mInputSource.MovementY) * _MovementSpeed * smoothedDeltaTime;
				if (rMovement.sqrMagnitude > 0f)
				{
					mActorController.RelativeMove(rMovement);
				}
				if (mInputSource.IsJustPressed("Jump") && mActorController.State.IsGrounded)
				{
					mActorController.AddImpulse(base.transform.up * _JumpForce);
				}
			}
		}
	}
}
