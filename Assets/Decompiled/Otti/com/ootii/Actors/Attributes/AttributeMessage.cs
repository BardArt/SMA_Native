using com.ootii.Collections;
using com.ootii.Messages;

namespace com.ootii.Actors.Attributes
{
	public class AttributeMessage : Message
	{
		public static int MSG_VALUE_CHANGED = 5200;

		public BasicAttribute Attribute;

		public object Value;

		private static ObjectPool<AttributeMessage> sPool = new ObjectPool<AttributeMessage>(10, 10);

		public override void Clear()
		{
			Attribute = null;
			Value = null;
			base.Clear();
		}

		public override void Release()
		{
			Clear();
			base.IsSent = true;
			base.IsHandled = true;
			if (this != null)
			{
				sPool.Release(this);
			}
		}

		public new static AttributeMessage Allocate()
		{
			AttributeMessage attributeMessage = sPool.Allocate();
			if (attributeMessage == null)
			{
				attributeMessage = new AttributeMessage();
			}
			attributeMessage.IsSent = false;
			attributeMessage.IsHandled = false;
			return attributeMessage;
		}

		public static AttributeMessage Allocate(AttributeMessage rSource)
		{
			AttributeMessage attributeMessage = sPool.Allocate();
			if (attributeMessage == null)
			{
				attributeMessage = new AttributeMessage();
			}
			attributeMessage.Attribute = rSource.Attribute;
			attributeMessage.Value = rSource.Value;
			attributeMessage.IsSent = false;
			attributeMessage.IsHandled = false;
			return attributeMessage;
		}

		public static void Release(AttributeMessage rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				rInstance.IsSent = true;
				rInstance.IsHandled = true;
				sPool.Release(rInstance);
			}
		}

		public new static void Release(IMessage rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				rInstance.IsSent = true;
				rInstance.IsHandled = true;
				if (rInstance is AttributeMessage)
				{
					sPool.Release((AttributeMessage)rInstance);
				}
			}
		}
	}
}
