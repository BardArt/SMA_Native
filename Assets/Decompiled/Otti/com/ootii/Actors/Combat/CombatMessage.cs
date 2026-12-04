using UnityEngine;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Actors.LifeCores;
using com.ootii.Collections;
using com.ootii.Messages;

namespace com.ootii.Actors.Combat
{
	public class CombatMessage : DamageMessage
	{
		public static int MSG_UNKNOWN = 1000;

		public static int MSG_COMBATANT_CANCEL = 1001;

		public static int MSG_COMBATANT_ATTACK = 1002;

		public static int MSG_COMBATANT_BLOCK = 1003;

		public static int MSG_COMBATANT_PARRY = 1004;

		public static int MSG_COMBATANT_EVADE = 1005;

		public static int MSG_ATTACKER_PRE_ATTACK = 1100;

		public static int MSG_ATTACKER_ATTACKED = 1101;

		public static int MSG_DEFENDER_ATTACKED = 1150;

		public static int MSG_DEFENDER_ATTACKED_IGNORED = 1102;

		public static int MSG_DEFENDER_ATTACKED_BLOCKED = 1103;

		public static int MSG_DEFENDER_ATTACKED_PARRIED = 1104;

		public static int MSG_DEFENDER_ATTACKED_EVADED = 1105;

		public static int MSG_DEFENDER_DAMAGED = 1107;

		public static int MSG_DEFENDER_KILLED = 1108;

		public static int MSG_ATTACKER_POST_ATTACK = 1149;

		public static int MSG_ATTACKER_TARGET_LOCKED = 1150;

		public static int MSG_ATTACKER_TARGET_UNLOCKED = 1151;

		public GameObject Attacker;

		public GameObject Defender;

		public IWeaponCore Weapon;

		public int AttackIndex;

		public int StyleIndex = -1;

		public ICombatStyle CombatStyle;

		public IMotionControllerMotion CombatMotion;

		public float ImpactPower;

		public Transform HitTransform;

		public Vector3 HitPoint = Vector3.zero;

		public Vector3 HitNormal = Vector3.zero;

		public Vector3 HitVector = Vector3.zero;

		public Vector3 HitDirection = Vector3.zero;

		private static ObjectPool<CombatMessage> sPool = new ObjectPool<CombatMessage>(10, 10);

		public override void Clear()
		{
			Attacker = null;
			Defender = null;
			Weapon = null;
			AttackIndex = 0;
			StyleIndex = -1;
			CombatStyle = null;
			HitTransform = null;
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

		public new static CombatMessage Allocate()
		{
			CombatMessage combatMessage = sPool.Allocate();
			if (combatMessage == null)
			{
				combatMessage = new CombatMessage();
			}
			combatMessage.IsSent = false;
			combatMessage.IsHandled = false;
			return combatMessage;
		}

		public static CombatMessage Allocate(CombatMessage rSource)
		{
			CombatMessage combatMessage = sPool.Allocate();
			if (combatMessage == null)
			{
				combatMessage = new CombatMessage();
			}
			combatMessage.Attacker = rSource.Attacker;
			combatMessage.Defender = rSource.Defender;
			combatMessage.Weapon = rSource.Weapon;
			combatMessage.AttackIndex = rSource.AttackIndex;
			combatMessage.StyleIndex = rSource.StyleIndex;
			combatMessage.CombatStyle = rSource.CombatStyle;
			combatMessage.Damage = rSource.Damage;
			combatMessage.DamageType = rSource.DamageType;
			combatMessage.ImpactPower = rSource.ImpactPower;
			combatMessage.HitVector = rSource.HitVector;
			combatMessage.HitTransform = rSource.HitTransform;
			combatMessage.HitPoint = rSource.HitPoint;
			combatMessage.HitDirection = rSource.HitDirection;
			combatMessage.IsSent = false;
			combatMessage.IsHandled = false;
			return combatMessage;
		}

		public static void Release(CombatMessage rInstance)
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
				if (rInstance is CombatMessage)
				{
					sPool.Release((CombatMessage)rInstance);
				}
			}
		}
	}
}
