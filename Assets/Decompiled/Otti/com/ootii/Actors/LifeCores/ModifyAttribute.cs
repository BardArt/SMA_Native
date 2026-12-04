using UnityEngine;
using com.ootii.Actors.Attributes;
using com.ootii.Collections;

namespace com.ootii.Actors.LifeCores
{
	public class ModifyAttribute : ActorCoreEffect
	{
		public bool _ResetOnDeactivate;

		protected AttributeMessageOld mMessage;

		protected float mChange;

		private static ObjectPool<ModifyAttribute> sPool = new ObjectPool<ModifyAttribute>(10, 10);

		public bool ResetOnDeactivate
		{
			get
			{
				return _ResetOnDeactivate;
			}
			set
			{
				_ResetOnDeactivate = value;
			}
		}

		public ModifyAttribute()
		{
		}

		public ModifyAttribute(ActorCore rActorCore)
			: base(rActorCore)
		{
			mActorCore = rActorCore;
		}

		public void Activate(float rTriggerDelay, float rMaxAge, AttributeMessageOld rMessage)
		{
			mChange = 0f;
			mMessage = rMessage;
			base.Activate(rTriggerDelay, rMaxAge);
		}

		public override void Deactivate()
		{
			if (mMessage != null)
			{
				if (ResetOnDeactivate)
				{
					float attributeValue = mActorCore.AttributeSource.GetAttributeValue(mMessage.AttributeID, 0f);
					mActorCore.AttributeSource.SetAttributeValue(mMessage.AttributeID, attributeValue - mChange);
				}
				mMessage.Release();
				mMessage = null;
			}
			base.Deactivate();
		}

		public override void TriggerEffect()
		{
			base.TriggerEffect();
			if (mActorCore == null || mActorCore.AttributeSource == null)
			{
				return;
			}
			bool flag = false;
			try
			{
				flag = mActorCore.AttributeSource.AttributeExists(mMessage.AttributeID);
			}
			catch
			{
				flag = false;
			}
			if (!flag)
			{
				return;
			}
			float attributeValue = mActorCore.AttributeSource.GetAttributeValue(mMessage.AttributeID, 0f);
			float num = attributeValue + mMessage.Value;
			if (mMessage.MinAttributeID.Length > 0)
			{
				float rDefault = 0f;
				try
				{
					rDefault = float.Parse(mMessage.MinAttributeID);
				}
				catch
				{
				}
				float attributeValue2 = mActorCore.AttributeSource.GetAttributeValue(mMessage.MinAttributeID, rDefault);
				num = Mathf.Max(num, attributeValue2);
			}
			if (mMessage.MaxAttributeID.Length > 0)
			{
				float rDefault2 = num;
				try
				{
					rDefault2 = float.Parse(mMessage.MaxAttributeID);
				}
				catch
				{
				}
				float attributeValue3 = mActorCore.AttributeSource.GetAttributeValue(mMessage.MaxAttributeID, rDefault2);
				num = Mathf.Min(num, attributeValue3);
			}
			mChange += num - attributeValue;
			mActorCore.AttributeSource.SetAttributeValue(mMessage.AttributeID, num);
		}

		public override void Release()
		{
			Release(this);
		}

		public static ModifyAttribute Allocate()
		{
			return sPool.Allocate();
		}

		public static void Release(ModifyAttribute rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				sPool.Release(rInstance);
			}
		}
	}
}
