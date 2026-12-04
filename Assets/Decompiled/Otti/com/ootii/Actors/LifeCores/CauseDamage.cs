using com.ootii.Actors.Combat;
using com.ootii.Collections;

namespace com.ootii.Actors.LifeCores
{
	public class CauseDamage : ActorCoreEffect
	{
		protected DamageMessage mMessage;

		private static ObjectPool<CauseDamage> sPool = new ObjectPool<CauseDamage>(10, 10);

		public CauseDamage()
		{
		}

		public CauseDamage(ActorCore rActorCore)
			: base(rActorCore)
		{
			mActorCore = rActorCore;
		}

		public void Activate(float rTriggerDelay, float rMaxAge, DamageMessage rMessage)
		{
			mMessage = rMessage;
			base.Activate(rTriggerDelay, rMaxAge);
		}

		public override void Deactivate()
		{
			if (mMessage != null)
			{
				mMessage.Release();
				mMessage = null;
			}
			base.Deactivate();
		}

		public override void TriggerEffect()
		{
			base.TriggerEffect();
			if (mActorCore != null)
			{
				int iD = mMessage.ID;
				bool isHandled = mMessage.IsHandled;
				mActorCore.SendMessage(mMessage);
				mMessage.ID = iD;
				mMessage.IsHandled = isHandled;
			}
		}

		public override void Release()
		{
			Release(this);
		}

		public static CauseDamage Allocate()
		{
			return sPool.Allocate();
		}

		public static void Release(CauseDamage rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				sPool.Release(rInstance);
			}
		}
	}
}
