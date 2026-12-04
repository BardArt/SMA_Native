using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous.Checkers;
using Assets._ReusableScripts.PhysicsScripts;
using RootMotion.Dynamics;
using TValleCustomClases;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	[RequireComponent(typeof(EmulatedSphereTrigger))]
	public abstract class InteraccionAdderOnRangeBase<T_Interactable> : CustomUpdatedMonobehaviourBase where T_Interactable : class
	{
		public enum TriggerAgaints
		{
			characterController,
			ragdoll,
			touchingHand
		}

		[Header("EmulatedSphereTrigger Layer Es Automatico")]
		[Header("Para")]
		public TriggerAgaints againts;

		public TriggerRanges.Mode mode = TriggerRanges.Mode.or;

		public Sexo para = Sexo.femenino;

		[Header("Para Muscle (optional)")]
		public bool usarMusculo;

		public Muscle.GroupCompleto paraMusculoGrupo;

		public Side paraMusculoSide;

		public Vector3 localMuscleOffset;

		[Header("Config")]
		public float coolDown = 0.2f;

		[SerializeField]
		protected TriggerRanges[] m_TriggerRanges;

		private EmulatedSphereTrigger m_EmulatedSphereTrigger;

		private CoolDown m_CoolDown = new CoolDown();

		private HashSet<ICharacterRoot> m_Temp = new HashSet<ICharacterRoot>();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.fixedUpdate1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_EmulatedSphereTrigger = GetComponent<EmulatedSphereTrigger>();
			if (m_EmulatedSphereTrigger == null)
			{
				throw new ArgumentNullException("m_EmulatedSphereTrigger", "m_EmulatedSphereTrigger null reference.");
			}
			if (m_TriggerRanges == null || m_TriggerRanges.Length == 0 || m_TriggerRanges[0] == null)
			{
				throw new ArgumentNullException("m_TriggerRanges", "m_TriggerRanges null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_EmulatedSphereTrigger.onEnter += M_EmulatedSphereTrigger_onEnter;
			m_EmulatedSphereTrigger.onStay += M_EmulatedSphereTrigger_onStay;
			m_EmulatedSphereTrigger.onExit += M_EmulatedSphereTrigger_onExit;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_EmulatedSphereTrigger.onEnter -= M_EmulatedSphereTrigger_onEnter;
			m_EmulatedSphereTrigger.onStay -= M_EmulatedSphereTrigger_onStay;
			m_EmulatedSphereTrigger.onExit -= M_EmulatedSphereTrigger_onExit;
		}

		public override void OnUpdateEvent1()
		{
			if (!m_CoolDown.isOn)
			{
				m_CoolDown.ApplyNextRandomMod(coolDown, 0.1f);
				DoUpdate();
			}
		}

		public virtual void DoUpdate()
		{
			ConfiguracionGlobal.Layers layers = Singleton<ConfiguracionGeneral>.instance.layers;
			int num = againts switch
			{
				TriggerAgaints.characterController => layers.characterController.ToLayerMask(), 
				TriggerAgaints.ragdoll => layers.ragdoll.ToLayerMask(), 
				TriggerAgaints.touchingHand => layers.touchingHand.ToLayerMask(), 
				_ => throw new ArgumentOutOfRangeException(againts.ToString()), 
			};
			m_EmulatedSphereTrigger.layerMask = num;
			try
			{
				m_EmulatedSphereTrigger.DoUpdate();
			}
			finally
			{
				m_Temp.Clear();
			}
		}

		private void M_EmulatedSphereTrigger_onEnter(Collider obj)
		{
			OnTigger(obj);
		}

		private void M_EmulatedSphereTrigger_onStay(Collider obj)
		{
			OnTigger(obj);
		}

		private void M_EmulatedSphereTrigger_onExit(Collider obj)
		{
			T_Interactable val = ObtenerInteractable(obj);
			ICharacter character = GetCharacter(val);
			if (val != null && character != null && character.sexo == para)
			{
				Remove(val);
			}
		}

		protected virtual void OnTigger(Collider obj)
		{
			T_Interactable val = ObtenerInteractable(obj);
			ICharacter character = GetCharacter(val);
			if (val == null || character == null || character.sexo != para)
			{
				return;
			}
			Vector3 localOffset;
			Transform transformToCheck = GetTransformToCheck(obj, character, out localOffset);
			if (!(transformToCheck == null))
			{
				if (InRange(transformToCheck, localOffset))
				{
					Add(val);
				}
				else
				{
					Remove(val);
				}
			}
		}

		protected abstract ICharacter GetCharacter(T_Interactable interactable);

		protected virtual T_Interactable ObtenerInteractable(Collider col)
		{
			if (col == null)
			{
				return null;
			}
			ICharacterRoot root = col.GetRoot();
			if (root == null)
			{
				return null;
			}
			if (m_Temp.Contains(root))
			{
				return null;
			}
			m_Temp.Add(root);
			return root.GetComponentInChildren<T_Interactable>(includeInactive: false);
		}

		protected Transform GetTransformToCheck(Collider obj, ICharacter character, out Vector3 localOffset)
		{
			localOffset = Vector3.zero;
			Transform animatorRootMotionTransform = character.animatorRootMotionTransform;
			if (!usarMusculo)
			{
				return animatorRootMotionTransform;
			}
			PuppetMaster componentInChildren = character.GetComponentInChildren<PuppetMaster>();
			if (componentInChildren == null)
			{
				return animatorRootMotionTransform;
			}
			Muscle muscle = componentInChildren.GetMuscle(paraMusculoSide, Muscle.GroupCompleto.Hand);
			if (muscle == null)
			{
				return animatorRootMotionTransform;
			}
			localOffset = localMuscleOffset;
			return muscle.rigidbody.transform;
		}

		protected abstract void Add(T_Interactable interactable);

		protected abstract void Remove(T_Interactable interactable);

		private bool InRange(Transform target, Vector3 targetLocalOffset)
		{
			bool flag;
			if (mode == TriggerRanges.Mode.and)
			{
				flag = true;
			}
			else
			{
				if (mode != TriggerRanges.Mode.or)
				{
					throw new ArgumentOutOfRangeException();
				}
				flag = false;
			}
			for (int i = 0; i < m_TriggerRanges.Length; i++)
			{
				TriggerRanges triggerRanges = m_TriggerRanges[i];
				if (!(triggerRanges == null) && triggerRanges.isActiveAndEnabled)
				{
					bool flag2 = triggerRanges.IsCharacterInRange(target, targetLocalOffset, useTriggerScale: true);
					if (!flag2 && mode == TriggerRanges.Mode.and)
					{
						return false;
					}
					if (flag2 && mode == TriggerRanges.Mode.or)
					{
						return true;
					}
					if (mode == TriggerRanges.Mode.and)
					{
						flag = flag && flag2;
					}
					else if (mode == TriggerRanges.Mode.or)
					{
						flag = flag || flag2;
					}
				}
			}
			return flag;
		}
	}
}
