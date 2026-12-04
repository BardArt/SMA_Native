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
	[BaseName("Basic Attacked Reactor")]
	[BaseDescription("Basic reactor for handling messages where the owner has been attacked. Typically this is used to determine if we can avoid or block the attack.")]
	public class BasicAttackedReactor : ReactorAction
	{
		public bool _LimitToActiveMotions;

		[NonSerialized]
		protected ActorCore mActorCore;

		public bool LimitToActiveMotions
		{
			get
			{
				return _LimitToActiveMotions;
			}
			set
			{
				_LimitToActiveMotions = value;
			}
		}

		public BasicAttackedReactor()
		{
			_ActivationType = 0;
		}

		public BasicAttackedReactor(GameObject rOwner)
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
			if (rMessage.ID != CombatMessage.MSG_DEFENDER_ATTACKED)
			{
				return false;
			}
			CombatMessage combatMessage = rMessage as CombatMessage;
			if (combatMessage != null && combatMessage.Defender != mActorCore.gameObject)
			{
				return false;
			}
			mMessage = combatMessage;
			return true;
		}

		public override bool Activate()
		{
			base.Activate();
			MotionController component = mActorCore.gameObject.GetComponent<MotionController>();
			for (int i = 0; i < component.MotionLayers.Count; i++)
			{
				if (component.MotionLayers[i].ActiveMotion != null)
				{
					component.MotionLayers[i].ActiveMotion.OnMessageReceived(mMessage);
					if (mMessage.IsHandled)
					{
						break;
					}
				}
			}
			if (!_LimitToActiveMotions && !mMessage.IsHandled)
			{
				component.SendMessage(mMessage);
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
