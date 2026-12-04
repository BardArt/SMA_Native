using com.ootii.Collections;
using com.ootii.Messages;

namespace com.ootii.Actors.Combat
{
	public class DamageMessage : Message
	{
		public float Damage;

		public int DamageType;

		public int ImpactType;

		public bool AnimationEnabled = true;

		private static ObjectPool<DamageMessage> sPool = new ObjectPool<DamageMessage>(10, 10);

		public override void Clear()
		{
			Damage = 0f;
			DamageType = 0;
			ImpactType = 0;
			AnimationEnabled = true;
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

		public new static DamageMessage Allocate()
		{
			DamageMessage damageMessage = sPool.Allocate();
			if (damageMessage == null)
			{
				damageMessage = new DamageMessage();
			}
			damageMessage.IsSent = false;
			damageMessage.IsHandled = false;
			return damageMessage;
		}

		public static DamageMessage Allocate(DamageMessage rSource)
		{
			DamageMessage damageMessage = sPool.Allocate();
			if (damageMessage == null)
			{
				damageMessage = new DamageMessage();
			}
			damageMessage.Damage = rSource.Damage;
			damageMessage.DamageType = rSource.DamageType;
			damageMessage.ImpactType = rSource.ImpactType;
			damageMessage.AnimationEnabled = rSource.AnimationEnabled;
			damageMessage.IsSent = false;
			damageMessage.IsHandled = false;
			return damageMessage;
		}

		public static void Release(DamageMessage rInstance)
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
				if (rInstance is DamageMessage)
				{
					sPool.Release((DamageMessage)rInstance);
				}
			}
		}
	}
}
