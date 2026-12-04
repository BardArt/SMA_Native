using System;
using System.Collections;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Actors.Combat;
using com.ootii.Actors.LifeCores;
using com.ootii.Base;
using com.ootii.Messages;

namespace com.ootii.Reactors
{
	[Serializable]
	[BaseName("Basic Killed Reactor")]
	[BaseDescription("Basic reactor for handling messages of type DamageMessage where the owner is killed. This is activate the appropriate effects and animations.")]
	public class BasicKilledReactor : ReactorAction
	{
		public string _HealthID = "Health";

		public string _DeathMotion = "";

		public bool _DisableComponents = true;

		public bool _DisableColliders = true;

		public bool _RemoveBodyShapes = true;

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

		public string DeathMotion
		{
			get
			{
				return _DeathMotion;
			}
			set
			{
				_DeathMotion = value;
			}
		}

		public bool DisableComponents
		{
			get
			{
				return _DisableComponents;
			}
			set
			{
				_DisableComponents = value;
			}
		}

		public bool DisableColliders
		{
			get
			{
				return _DisableColliders;
			}
			set
			{
				_DisableColliders = value;
			}
		}

		public bool RemoveBodyShapes
		{
			get
			{
				return _RemoveBodyShapes;
			}
			set
			{
				_RemoveBodyShapes = value;
			}
		}

		public BasicKilledReactor()
		{
			_ActivationType = 0;
		}

		public BasicKilledReactor(GameObject rOwner)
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
			if (!mActorCore.IsAlive)
			{
				return false;
			}
			if (rMessage.ID != CombatMessage.MSG_DEFENDER_KILLED)
			{
				return false;
			}
			if (rMessage is CombatMessage combatMessage && combatMessage.Defender != mActorCore.gameObject)
			{
				return false;
			}
			mMessage = rMessage;
			return true;
		}

		public override bool Activate()
		{
			base.Activate();
			mActorCore.IsAlive = false;
			if (mActorCore.AttributeSource != null && HealthID.Length > 0)
			{
				mActorCore.AttributeSource.SetAttributeValue(HealthID, 0f);
			}
			mActorCore.StartCoroutine(InternalDeath(mMessage));
			return true;
		}

		public override void Deactivate()
		{
			base.Deactivate();
			mMessage = null;
		}

		protected virtual IEnumerator InternalDeath(IMessage rMessage)
		{
			ActorController lActorController = mActorCore.gameObject.GetComponent<ActorController>();
			MotionController lMotionController = mActorCore.gameObject.GetComponent<MotionController>();
			if (rMessage != null && lMotionController != null)
			{
				rMessage.ID = CombatMessage.MSG_DEFENDER_KILLED;
				if (DeathMotion.Length > 0)
				{
					MotionControllerMotion motion = lMotionController.GetMotion(DeathMotion);
					if (motion != null)
					{
						lMotionController.ActivateMotion(motion);
					}
					else if (Animator.StringToHash(DeathMotion) != 0)
					{
						Animator component = mActorCore.gameObject.GetComponent<Animator>();
						if (component != null)
						{
							try
							{
								component.CrossFade(DeathMotion, 0.25f, 0);
							}
							catch
							{
							}
						}
					}
				}
				else
				{
					lMotionController.SendMessage(rMessage);
				}
				yield return new WaitForSeconds(3f);
				if (_DisableComponents)
				{
					lMotionController.enabled = false;
					lMotionController.ActorController.enabled = false;
				}
			}
			if (_DisableColliders)
			{
				Collider[] components = mActorCore.gameObject.GetComponents<Collider>();
				for (int i = 0; i < components.Length; i++)
				{
					components[i].enabled = false;
				}
			}
			if (_RemoveBodyShapes && lActorController != null)
			{
				lActorController.RemoveBodyShapes();
			}
			Deactivate();
		}
	}
}
