using UnityEngine;
using com.ootii.Collections;
using com.ootii.Messages;

namespace com.ootii.Actors.Navigation
{
	public class NavigationMessage : Message
	{
		public static int MSG_UNKNOWN = 0;

		public static int MSG_NAVIGATE_ARRIVED = 1;

		public static int MSG_NAVIGATE_SLOW_ENTERED = 2;

		public static int MSG_NAVIGATE_WALK = 5;

		public static int MSG_NAVIGATE_JUMP = 10;

		public static int MSG_NAVIGATE_CLIMB = 15;

		public static int MSG_NAVIGATE_PUSHED_BACK = 20;

		public static int MSG_NAVIGATE_KNOCKED_DOWN = 25;

		public GameObject Owner;

		private static ObjectPool<NavigationMessage> sPool = new ObjectPool<NavigationMessage>(40, 10);

		public override void Clear()
		{
			Owner = null;
			base.Clear();
		}

		public new virtual void Release()
		{
			Clear();
			base.IsSent = true;
			base.IsHandled = true;
			if (this != null)
			{
				sPool.Release(this);
			}
		}

		public new static NavigationMessage Allocate()
		{
			NavigationMessage navigationMessage = sPool.Allocate();
			navigationMessage.IsSent = false;
			navigationMessage.IsHandled = false;
			if (navigationMessage == null)
			{
				navigationMessage = new NavigationMessage();
			}
			return navigationMessage;
		}

		public static void Release(NavigationMessage rInstance)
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
				if (rInstance is NavigationMessage)
				{
					sPool.Release((NavigationMessage)rInstance);
				}
			}
		}
	}
}
