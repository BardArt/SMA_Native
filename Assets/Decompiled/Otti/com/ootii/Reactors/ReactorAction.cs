using System;
using UnityEngine;
using com.ootii.Data.Serializers;
using com.ootii.Messages;

namespace com.ootii.Reactors
{
	[Serializable]
	public abstract class ReactorAction
	{
		public static string[] ACTIVATION_STYLES = new string[3] { "Message Received", "State Set", "State Changed" };

		[NonSerialized]
		protected GameObject mOwner;

		public int _ActivationType;

		public string _ActivationStateName = "";

		public int _ActivationValue;

		public bool _IsEnabled = true;

		public bool _IsActive = true;

		public float _Priority;

		public string _Name = "";

		[NonSerialized]
		protected IMessage mMessage;

		public virtual GameObject Owner
		{
			get
			{
				return mOwner;
			}
			set
			{
				mOwner = value;
			}
		}

		public int ActivationType
		{
			get
			{
				return _ActivationType;
			}
			set
			{
				_ActivationType = value;
			}
		}

		public string ActivationStateName
		{
			get
			{
				return _ActivationStateName;
			}
			set
			{
				_ActivationStateName = value;
			}
		}

		public int ActivationValue
		{
			get
			{
				return _ActivationValue;
			}
			set
			{
				_ActivationValue = value;
			}
		}

		public bool IsEnabled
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

		public bool IsActive
		{
			get
			{
				return _IsActive;
			}
			set
			{
				_IsActive = value;
			}
		}

		public float Priority
		{
			get
			{
				return _Priority;
			}
			set
			{
				_Priority = value;
			}
		}

		public virtual string Name
		{
			get
			{
				return _Name;
			}
			set
			{
				_Name = value;
			}
		}

		public IMessage Message
		{
			get
			{
				return mMessage;
			}
			set
			{
				mMessage = value;
			}
		}

		public ReactorAction()
		{
		}

		public ReactorAction(GameObject rOwner)
		{
			mOwner = rOwner;
		}

		public virtual void Awake()
		{
		}

		public virtual void Clear()
		{
			mOwner = null;
		}

		public virtual bool TestActivate(int rOldState, int rNewState)
		{
			if (mOwner == null)
			{
				return false;
			}
			if (rOldState == rNewState)
			{
				return false;
			}
			if (_ActivationType == 1)
			{
				if (_ActivationValue == 0 || rNewState == _ActivationValue)
				{
					return true;
				}
			}
			else if (_ActivationType == 2 && (_ActivationValue == 0 || rOldState == _ActivationValue))
			{
				return true;
			}
			return false;
		}

		public virtual bool TestActivate(IMessage rMessage)
		{
			if (rMessage == null)
			{
				return false;
			}
			if (mOwner == null)
			{
				return false;
			}
			if (_ActivationType != 0)
			{
				return false;
			}
			if (_ActivationValue > 0 && _ActivationValue != rMessage.ID)
			{
				return false;
			}
			mMessage = rMessage;
			return true;
		}

		public virtual bool Activate()
		{
			_IsActive = true;
			return true;
		}

		public virtual void Deactivate()
		{
			_IsActive = false;
		}

		public virtual void Update()
		{
		}

		public virtual string Serialize()
		{
			return JSONSerializer.Serialize(this, rIncludeProperties: false);
		}

		public virtual void Deserialize(string rDefinition)
		{
			object rObject = this;
			JSONSerializer.DeserializeInto(rDefinition, ref rObject);
		}
	}
}
