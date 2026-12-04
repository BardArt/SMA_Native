using com.ootii.Collections;
using com.ootii.Messages;

namespace com.ootii.Actors.AnimationControllers
{
	public class MotionMessage : Message
	{
		public static int MSG_UNKNOWN = 100;

		public static int MSG_MOTION_ACTIVATE = 101;

		public static int MSG_MOTION_CONTINUE = 102;

		public static int MSG_MOTION_DEACTIVATE = 103;

		public static int MSG_MOTION_TEST = 104;

		public static string[] Names = new string[5] { "Unknown", "Motion Activate", "Motion Continue", "Motion Deactivate", "Motion Test" };

		public MotionControllerMotion Motion;

		public int Form = -1;

		public bool Continue;

		private static ObjectPool<MotionMessage> sPool = new ObjectPool<MotionMessage>(10, 10);

		public override void Clear()
		{
			Motion = null;
			Continue = false;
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

		public new static MotionMessage Allocate()
		{
			MotionMessage motionMessage = sPool.Allocate();
			if (motionMessage == null)
			{
				motionMessage = new MotionMessage();
			}
			motionMessage.IsSent = false;
			motionMessage.IsHandled = false;
			return motionMessage;
		}

		public static MotionMessage Allocate(MotionMessage rSource)
		{
			MotionMessage motionMessage = sPool.Allocate();
			if (motionMessage == null)
			{
				motionMessage = new MotionMessage();
			}
			motionMessage.ID = rSource.ID;
			motionMessage.Motion = rSource.Motion;
			motionMessage.Continue = rSource.Continue;
			motionMessage.IsSent = false;
			motionMessage.IsHandled = false;
			return motionMessage;
		}

		public static void Release(MotionMessage rInstance)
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
				if (rInstance is MotionMessage)
				{
					sPool.Release((MotionMessage)rInstance);
				}
			}
		}
	}
}
