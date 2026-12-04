using com.ootii.Collections;
using com.ootii.Messages;

namespace com.ootii.Actors.Attributes
{
	public class AttributeMessageOld : Message
	{
		public string AttributeID = "";

		public string MinAttributeID = "";

		public string MaxAttributeID = "";

		public float Value;

		private static ObjectPool<AttributeMessageOld> sPool = new ObjectPool<AttributeMessageOld>(10, 10);

		public override void Clear()
		{
			AttributeID = "";
			MinAttributeID = "";
			MaxAttributeID = "";
			Value = 0f;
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

		public new static AttributeMessageOld Allocate()
		{
			AttributeMessageOld attributeMessageOld = sPool.Allocate();
			if (attributeMessageOld == null)
			{
				attributeMessageOld = new AttributeMessageOld();
			}
			attributeMessageOld.IsSent = false;
			attributeMessageOld.IsHandled = false;
			return attributeMessageOld;
		}

		public static AttributeMessageOld Allocate(AttributeMessageOld rSource)
		{
			AttributeMessageOld attributeMessageOld = sPool.Allocate();
			if (attributeMessageOld == null)
			{
				attributeMessageOld = new AttributeMessageOld();
			}
			attributeMessageOld.AttributeID = rSource.AttributeID;
			attributeMessageOld.MinAttributeID = rSource.MinAttributeID;
			attributeMessageOld.MaxAttributeID = rSource.MaxAttributeID;
			attributeMessageOld.Value = rSource.Value;
			attributeMessageOld.IsSent = false;
			attributeMessageOld.IsHandled = false;
			return attributeMessageOld;
		}

		public static void Release(AttributeMessageOld rInstance)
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
				if (rInstance is AttributeMessageOld)
				{
					sPool.Release((AttributeMessageOld)rInstance);
				}
			}
		}
	}
}
