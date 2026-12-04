using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	[RequireComponent(typeof(IReactorInyectable))]
	public class InyectorDeCalculoDeOrgasmo : CustomMonobehaviour, ICalculadorDeEstimulo, IComponentAwakeable
	{
		public class OrgasmoCalculoInyectado : ICalculoDeEstimulo, ICalculoDeEstimuloBuffeador
		{
			private ICalculadorDeEstimulo m_calculador;

			private ICalculadorDeEstimulo m_calculadorSec;

			public Emocion emocion;

			public double prioridad;

			public bool causoMaxValue { get; set; } = true;

			public bool canProduceBuff { get; set; } = true;

			Emocion ICalculoDeEstimulo.emocion
			{
				get
				{
					return emocion;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			double ICalculoDeEstimulo.prioridad => prioridad;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return m_calculador;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					return m_calculadorSec;
				}
				set
				{
					m_calculadorSec = value;
				}
			}

			public void Init(ICalculadorDeEstimulo Calculador)
			{
				if (Calculador == null)
				{
					throw new ArgumentNullException("Calculador", "Calculador null reference.");
				}
				m_calculador = Calculador;
			}
		}

		private IReactorInyectable m_IReactorInyectable;

		private Placer m_placer;

		[ReadOnlyUI]
		[SerializeField]
		private OrgasmoCalculoInyectado m_inyectado = new OrgasmoCalculoInyectado();

		[ReadOnlyUI]
		[SerializeField]
		private bool m_estimuloExisteEnFrame;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_flagForzedToInyect;

		public TipoDeCalculadorDeEstimulo tipo => TipoDeCalculadorDeEstimulo.frame;

		public Emocion emo => m_placer;

		public bool estimuloExisteEnFrame => m_estimuloExisteEnFrame;

		public ICalculoDeEstimulo calculoMasFuerteBase => m_inyectado;

		public double prioridad => 9999.0 * Emocion.APrioridad(m_placer);

		public int cantidadDeCalculosConEstimulosEnFrame
		{
			get
			{
				if (!m_estimuloExisteEnFrame)
				{
					return 0;
				}
				return 1;
			}
		}

		public int cantidadDeCalculosEnFrame
		{
			get
			{
				if (!m_estimuloExisteEnFrame)
				{
					return 0;
				}
				return 1;
			}
		}

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			if (!m_estimuloExisteEnFrame)
			{
				return null;
			}
			if (index == 0)
			{
				return m_inyectado;
			}
			return null;
		}

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			if (!m_estimuloExisteEnFrame)
			{
				return null;
			}
			if (index == 0)
			{
				return m_inyectado;
			}
			return null;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IReactorInyectable = GetComponent<IReactorInyectable>();
			m_placer = this.GetComponentEnRoot<Placer>();
			m_inyectado.Init(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IReactorInyectable.reaccionando += M_IReactorInyectable_reaccionando;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_IReactorInyectable != null)
			{
				m_IReactorInyectable.reaccionando -= M_IReactorInyectable_reaccionando;
			}
		}

		private void M_IReactorInyectable_reaccionando(IList<ICalculoDeEstimulo> calculos, IReactorInyectable reactor)
		{
			m_estimuloExisteEnFrame = false;
			if (!m_flagForzedToInyect)
			{
				if (!m_placer.currentFrameIsValueAtMax)
				{
					return;
				}
				for (int i = 0; i < calculos.Count; i++)
				{
					if (calculos[i].EsOrgasmo())
					{
						return;
					}
				}
			}
			m_inyectado.emocion = m_placer;
			m_inyectado.prioridad = 1000000000.0 / prioridad;
			calculos.Insert(0, m_inyectado);
			m_estimuloExisteEnFrame = true;
			m_flagForzedToInyect = false;
		}

		public void ForzeOrgasmReaction()
		{
			m_flagForzedToInyect = true;
		}

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
