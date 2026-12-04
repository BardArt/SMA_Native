using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using com.ootii.Actors.AnimationControllers;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii.Inputs
{
	public class PausePlayerInputs : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private ModificableDeBool m_puedeMoverseModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private bool m_puedeMoverse = true;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_Blockeando;

		private bool? m_lastBlockeando;

		private Character m_character;

		private MotionController motionController;

		private MotionAndActorControllerActivable m_controllerActivable;

		private ModificadorDeBool m_MotionAndActorEstanDesactivos;

		public override int updateEvent1Index => 0;

		public ModificableDeBool puedeMoverseModificable => m_puedeMoverseModificable;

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
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_MotionAndActorEstanDesactivos?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			bool flag = m_puedeMoverseModificable.And(m_puedeMoverse);
			m_Blockeando = !flag;
			if (!m_lastBlockeando.HasValue || m_Blockeando != m_lastBlockeando)
			{
				m_lastBlockeando = m_Blockeando;
				if (m_Blockeando)
				{
					onBlockeandoStart();
				}
				else
				{
					onBlockeandoEnds();
				}
			}
		}

		private void onBlockeandoStart()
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

		private void onBlockeandoEnds()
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
