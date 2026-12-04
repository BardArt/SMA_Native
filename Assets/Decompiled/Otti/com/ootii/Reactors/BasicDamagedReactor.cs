using System;
using UnityEngine;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Actors.Combat;
using com.ootii.Actors.LifeCores;
using com.ootii.Base;
using com.ootii.Messages;

namespace com.ootii.Reactors
{
	[Serializable]
	[BaseName("Basic Damaged Reactor")]
	[BaseDescription("Basic reactor for handling messages of type DamageMessage. This is where damage is applied and any other effects or animations should be activated.")]
	public class BasicDamagedReactor : ReactorAction
	{
		public string _HealthID = "Health";

		public string _DamagedMotion = "BasicDamaged";

		[NonSerialized]
		protected ActorCore mActorCore;

		public string HealthID
		{
			get
			{
				return _HealthID;
			}
			set
			{
				_HealthID = value;
			}
		}

		public string DamagedMotion
		{
			get
			{
				return _DamagedMotion;
			}
			set
			{
				_DamagedMotion = value;
			}
		}

		public BasicDamagedReactor()
		{
			_ActivationType = 0;
		}

		public BasicDamagedReactor(GameObject rOwner)
			: base(rOwner)
		{
			_ActivationType = 0;
			mActorCore = rOwner.GetComponent<ActorCore>();
		}

		public override void Awake()
		{
			if (mOwner != null)
			{
				mActorCore = mOwner.GetComponent<ActorCore>();
			}
		}

		public override bool TestActivate(IMessage rMessage)
		{
			if (!base.TestActivate(rMessage))
			{
				return false;
			}
			if (mActorCore == null || !mActorCore.IsAlive)
			{
				return false;
			}
			if (!(rMessage is DamageMessage damageMessage))
			{
				return false;
			}
			if (damageMessage.Damage == 0f)
			{
				return false;
			}
			if (damageMessage.ID != 0)
			{
				if (damageMessage.ID == CombatMessage.MSG_DEFENDER_KILLED)
				{
					return false;
				}
				if (damageMessage.ID != CombatMessage.MSG_DEFENDER_ATTACKED)
				{
					return false;
				}
			}
			if (rMessage is CombatMessage combatMessage && combatMessage.Defender != mActorCore.gameObject)
			{
				return false;
			}
			mMessage = damageMessage;
			return true;
		}

		public override bool Activate()
		{
			base.Activate();
			float num = 0f;
			if (mActorCore.AttributeSource != null)
			{
				num = mActorCore.AttributeSource.GetAttributeValue(HealthID, 0f) - ((DamageMessage)mMessage).Damage;
				mActorCore.AttributeSource.SetAttributeValue(HealthID, num);
			}
			if (num <= 0f)
			{
				mMessage.ID = CombatMessage.MSG_DEFENDER_KILLED;
				mActorCore.SendMessage(mMessage);
			}
			else if (mMessage != null && ((DamageMessage)mMessage).AnimationEnabled)
			{
				MotionController component = mActorCore.gameObject.GetComponent<MotionController>();
				if (component != null)
				{
					mMessage.ID = CombatMessage.MSG_DEFENDER_DAMAGED;
					component.SendMessage(mMessage);
				}
				if (!mMessage.IsHandled && DamagedMotion.Length > 0)
				{
					MotionControllerMotion motionControllerMotion = null;
					if (component != null)
					{
						motionControllerMotion = component.GetMotion(DamagedMotion);
					}
					if (motionControllerMotion != null)
					{
						component.ActivateMotion(motionControllerMotion);
					}
					else if (Animator.StringToHash(DamagedMotion) != 0)
					{
						Animator component2 = mActorCore.gameObject.GetComponent<Animator>();
						if (component2 != null)
						{
							component2.CrossFade(DamagedMotion, 0.25f, 0);
						}
					}
				}
			}
			Deactivate();
			return true;
		}

		public override void Deactivate()
		{
			base.Deactivate();
			mMessage = null;
		}
	}
}
