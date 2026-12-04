using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using com.ootii.Actors.AnimationControllers;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public sealed class PauseInputsOnConversation : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private ModificableDeBool m_puedeMoverseEnConversacionModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private bool m_puedeMoverseEnConversacion;

		[Obsolete("", true)]
		public bool ignorarEnConversacion;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_Blockeando;

		private bool? m_lastBlockeando;

		private Character m_character;

		private MotionController motionController;

		private MotionAndActorControllerActivable m_controllerActivable;

		private ModificadorDeBool m_MotionAndActorEstanDesactivos;

		public override int updateEvent1Index => 0;

		public ModificableDeBool puedeMoverseEnConversacionModificable => m_puedeMoverseEnConversacionModificable;

		[Obsolete("", true)]
		public bool blockeando
		{
			get
			{
				if (ignorarEnConversacion)
				{
					return false;
				}
				return conversando;
			}
		}

		public bool conversando
		{
			get
			{
				if (DialogueManager.IsConversationActive)
				{
					Transform currentActor = DialogueManager.CurrentActor;
					Transform currentConversant = DialogueManager.CurrentConversant;
					if ((currentConversant != null && currentConversant.IsChildOf(m_character.transform)) || (currentActor != null && currentActor.IsChildOf(m_character.transform)))
					{
						return true;
					}
				}
				return false;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_character = GetComponentInParent<Character>();
			motionController = m_character.GetComponentInChildren<MotionController>();
			m_controllerActivable = m_character.GetComponentInChildren<MotionAndActorControllerActivable>();
			if (m_controllerActivable == null)
			{
				throw new ArgumentNullException("m_controllerActivable", "m_controllerActivable null reference.");
			}
			m_MotionAndActorEstanDesactivos = m_controllerActivable.estanDesactivadosModificable.ObtenerModificadorNotNull(this);
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			onConversationEnds();
			m_lastBlockeando = null;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_MotionAndActorEstanDesactivos?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			bool flag = m_puedeMoverseEnConversacionModificable.Or(m_puedeMoverseEnConversacion);
			m_Blockeando = !flag && conversando;
			if (!m_lastBlockeando.HasValue || m_Blockeando != m_lastBlockeando)
			{
				m_lastBlockeando = m_Blockeando;
				if (m_Blockeando)
				{
					onConversationStart();
				}
				else
				{
					onConversationEnds();
				}
			}
		}

		private void onConversationStart()
		{
			if (Singleton<PlayerInputProxy>.IsInScene)
			{
				Singleton<PlayerInputProxy>.instance.activoMovement = false;
				Singleton<PlayerInputProxy>.instance.activoAction = false;
			}
			m_MotionAndActorEstanDesactivos.valor.valor = true;
			m_controllerActivable.Actualizar();
			motionController.Animator.SetFloat("InputY", 0f);
			motionController.Animator.SetFloat("InputMagnitude", 0f);
			motionController.Animator.SetFloat("InputMagnitudeAvg", 0f);
		}

		private void onConversationEnds()
		{
			if (Singleton<PlayerInputProxy>.IsInScene)
			{
				Singleton<PlayerInputProxy>.instance.activoMovement = true;
				Singleton<PlayerInputProxy>.instance.activoAction = true;
			}
			m_MotionAndActorEstanDesactivos.valor.valor = false;
		}
	}
}
