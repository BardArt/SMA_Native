using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Actors.Attributes
{
	[Serializable]
	public abstract class BasicAttributeTyped<T> : BasicAttribute
	{
		protected Type mValueType;

		public T _Value;

		public override Type ValueType => mValueType;

		public virtual T Value
		{
			get
			{
				return _Value;
			}
			set
			{
				T value2 = _Value;
				_Value = value;
				if (Application.isPlaying && mAttributes != null && !EqualityComparer<T>.Default.Equals(value2, _Value))
				{
					if (mAttributes.OnAttributeValueChangedEvent != null)
					{
						mAttributes.OnAttributeValueChangedEvent(this, value2);
					}
					AttributeMessage attributeMessage = AttributeMessage.Allocate();
					attributeMessage.ID = AttributeMessage.MSG_VALUE_CHANGED;
					attributeMessage.Attribute = this;
					attributeMessage.Value = value2;
					if (mAttributes.AttributeValueChangedEvent != null)
					{
						mAttributes.AttributeValueChangedEvent.Invoke(attributeMessage);
					}
					AttributeMessage.Release(attributeMessage);
				}
			}
		}

		public BasicAttributeTyped()
		{
			mValueType = typeof(T);
		}

		public override T1 GetValue<T1>()
		{
			if (typeof(T1) == mValueType)
			{
				return (T1)(object)Value;
			}
			throw new Exception("BasicAttributeType.GetValue() - Requested type does not match attribute type.");
		}

		public override void SetValue<T1>(T1 rValue)
		{
			if (typeof(T1) == mValueType)
			{
				Value = (T)(object)rValue;
				return;
			}
			throw new Exception("BasicAttributeTyped.SetValue() - Requested type does not match attribute type.");
		}
	}
}
