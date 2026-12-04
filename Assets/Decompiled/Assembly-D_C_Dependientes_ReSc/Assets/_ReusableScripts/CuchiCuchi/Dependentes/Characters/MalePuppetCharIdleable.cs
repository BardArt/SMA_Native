using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public sealed class MalePuppetCharIdleable : CustomUpdatedMonobehaviourBase, IMaleCharacterIdleable, ICharacterIdleable
	{
		[SerializeField]
		[ReadOnlyUI]
		private bool m_handEsIdle = true;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_pelvisEsIdle = true;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_idle = true;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_lastIdle = true;

		[SerializeField]
		[ReadOnlyUI]
		private float m_desarrollandoActividadPor;

		[SerializeField]
		[ReadOnlyUI]
		private float m_idlePor;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_usaHandController;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_usaPelvisController;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_charEsHablador;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_charEsConversador;

		private HandControllerV2 m_HandController;

		private PelvisMovementController m_PelvisMovementController;

		private ICharacterHablador m_ICharacterHablador;

		private ICharacterConversador m_ICharacterConversador;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public bool idle => m_idle;

		public float desarrollandoActividadPor => m_desarrollandoActividadPor;

		public float idlePor => m_idlePor;

		public bool handEsIdle
		{
			get
			{
				if (!m_usaHandController)
				{
					return true;
				}
				return m_handEsIdle;
			}
		}

		public bool pelvisEsIdle
		{
			get
			{
				if (!m_usaPelvisController)
				{
					return true;
				}
				return m_pelvisEsIdle;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_HandController = this.GetComponentEnRoot<HandControllerV2>();
			m_PelvisMovementController = this.GetComponentEnRoot<PelvisMovementController>();
			m_ICharacterHablador = this.GetComponentEnRoot<ICharacterHablador>();
			m_ICharacterConversador = this.GetComponentEnRoot<ICharacterConversador>();
			m_usaHandController = m_HandController != null;
			m_usaPelvisController = m_PelvisMovementController != null;
			m_charEsHablador = m_ICharacterHablador != null;
			m_charEsConversador = m_ICharacterConversador != null;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Clear();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Clear();
		}

		private void Clear()
		{
			m_idlePor = 0f;
			m_desarrollandoActividadPor = 0f;
			m_pelvisEsIdle = (m_handEsIdle = (m_lastIdle = (m_idle = true)));
		}

		public override void OnUpdateEvent1()
		{
			InputProxyVirtualesV2 characterMovement = Singleton<PlayerInputProxy>.instance.characterMovement;
			m_handEsIdle = (m_pelvisEsIdle = true);
			if (m_usaHandController && m_HandController.isMovingHand)
			{
				m_handEsIdle = false;
			}
			if (m_usaPelvisController && m_PelvisMovementController.isMovingPelvis)
			{
				m_pelvisEsIdle = false;
			}
			if (!m_handEsIdle || !m_pelvisEsIdle)
			{
				m_idle = false;
			}
			else if (characterMovement.isTraslating)
			{
				m_pelvisEsIdle = (m_idle = false);
			}
			else if (m_charEsHablador && m_ICharacterHablador.estaHablando)
			{
				m_idle = false;
			}
			else if (m_charEsConversador && m_ICharacterConversador.estaConversando)
			{
				m_idle = false;
			}
			else
			{
				m_idle = true;
			}
			if (m_idle != m_lastIdle)
			{
				if (m_idle)
				{
					m_desarrollandoActividadPor = 0f;
				}
				else
				{
					m_idlePor = 0f;
				}
				m_lastIdle = m_idle;
			}
			else if (m_idle)
			{
				m_idlePor += Time.deltaTime;
			}
			else
			{
				m_desarrollandoActividadPor += Time.deltaTime;
			}
		}
	}
}
