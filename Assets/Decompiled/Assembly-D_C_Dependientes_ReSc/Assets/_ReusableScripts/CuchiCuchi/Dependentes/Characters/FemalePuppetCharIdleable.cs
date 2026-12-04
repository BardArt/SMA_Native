using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public sealed class FemalePuppetCharIdleable : CustomUpdatedMonobehaviourBase, IFemaleCharacterIdleable, ICharacterIdleable
	{
		[SerializeField]
		[ReadOnlyUI]
		private bool m_headAutoSex;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_pelvisAutoSex;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_handAutoSex;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_handMassage;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_desplazandose;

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
		private bool m_usaAutoSexController;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_charEsHablador;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_charEsConversador;

		private FemaleSimpleAi m_FemaleSimpleAi;

		private ControlladorDeAutoSexV2 m_ControlladorDeAutoSexV2;

		private ICharacterHablador m_ICharacterHablador;

		private ICharacterConversador m_ICharacterConversador;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public bool idle => m_idle;

		public float desarrollandoActividadPor => m_desarrollandoActividadPor;

		public float idlePor => m_idlePor;

		public bool headEsIdle
		{
			get
			{
				if (!m_usaAutoSexController)
				{
					return true;
				}
				return !m_headAutoSex;
			}
		}

		public bool pelvisEsIdle
		{
			get
			{
				if (!m_usaAutoSexController)
				{
					return true;
				}
				return !m_pelvisAutoSex;
			}
		}

		public bool handsEsIdle
		{
			get
			{
				if (!m_FemaleSimpleAi)
				{
					return true;
				}
				if (!m_handAutoSex)
				{
					return !m_handMassage;
				}
				return false;
			}
		}

		public bool enAutoInteraccionCoital
		{
			get
			{
				if (!m_headAutoSex && !m_pelvisAutoSex)
				{
					return m_handAutoSex;
				}
				return true;
			}
		}

		public bool enAutoInteraccionCoitalHead => m_headAutoSex;

		public bool enAutoInteraccionCoitalHips => m_pelvisAutoSex;

		public bool enAutoInteraccionCoitalHands => m_handAutoSex;

		public bool enAutoInteraccionMassage => m_handMassage;

		public bool enAutoInteraccion
		{
			get
			{
				if (!enAutoInteraccionCoital)
				{
					return enAutoInteraccionMassage;
				}
				return true;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_FemaleSimpleAi = this.GetComponentEnRoot<FemaleSimpleAi>();
			m_ControlladorDeAutoSexV2 = this.GetComponentEnRoot<ControlladorDeAutoSexV2>();
			m_ICharacterHablador = this.GetComponentEnRoot<ICharacterHablador>();
			m_ICharacterConversador = this.GetComponentEnRoot<ICharacterConversador>();
			m_usaAutoSexController = m_ControlladorDeAutoSexV2 != null;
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
			m_desplazandose = (m_pelvisAutoSex = (m_headAutoSex = (m_handAutoSex = false)));
			m_lastIdle = (m_idle = true);
		}

		public override void OnUpdateEvent1()
		{
			m_desplazandose = (m_pelvisAutoSex = (m_headAutoSex = (m_handAutoSex = false)));
			if (m_usaAutoSexController)
			{
				ControlladorDeAutoSexV2.Orden orden = m_ControlladorDeAutoSexV2.currentStado.FirstOrDefaultEjecutandose();
				if (orden == null)
				{
					orden = m_ControlladorDeAutoSexV2.currentStado.ObtenerLastOrdenesDeteniendose(0);
				}
				if (orden != null)
				{
					switch (orden.estimulado)
					{
					case ParteDelCuerpoHumano.bocaInterno:
						m_headAutoSex = true;
						break;
					case ParteDelCuerpoHumano.ano:
					case ParteDelCuerpoHumano.vag:
						m_pelvisAutoSex = true;
						break;
					default:
						throw new ArgumentOutOfRangeException(orden.estimulado.ToString());
					}
				}
			}
			if ((bool)m_FemaleSimpleAi)
			{
				m_handMassage = m_FemaleSimpleAi.GetIsInteractingWithHerHandsMassage(Side.R) || m_FemaleSimpleAi.GetIsInteractingWithHerHandsMassage(Side.L);
				m_handAutoSex = m_FemaleSimpleAi.GetIsInteractingWithHerHandsSex(Side.R) || m_FemaleSimpleAi.GetIsInteractingWithHerHandsSex(Side.L);
			}
			if (m_pelvisAutoSex || m_headAutoSex || m_handAutoSex || m_handMassage)
			{
				m_idle = false;
			}
			else if (m_desplazandose)
			{
				m_idle = false;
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
