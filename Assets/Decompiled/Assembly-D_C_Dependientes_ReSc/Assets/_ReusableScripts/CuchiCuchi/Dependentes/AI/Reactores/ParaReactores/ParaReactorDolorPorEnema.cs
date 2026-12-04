using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ParaReactores
{
	public class ParaReactorDolorPorEnema : ParaReactor, ICalculadorDeEstimulo, IComponentAwakeable
	{
		public class CalculoInyectado : ICalculoDeEstimulo, ICalculoDeEstimuloBuffeador, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando
		{
			private ICalculadorDeEstimulo m_calculador;

			private ICalculadorDeEstimulo m_calculadorSec;

			public Emocion emocion;

			public double prioridad;

			public UmbralBasico.Estado estado;

			public bool causoMaxValue { get; set; }

			public bool canProduceBuff { get; set; }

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

			public bool esSingleEstado => true;

			public int cantidadDeEstados => 1;

			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public void Init(ICalculadorDeEstimulo Calculador)
			{
				if (Calculador == null)
				{
					throw new ArgumentNullException("Calculador", "Calculador null reference.");
				}
				m_calculador = Calculador;
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				if (index == 0)
				{
					estado = this.estado;
				}
				else
				{
					estado = default(UmbralBasico.Estado);
				}
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
				if (index == 0)
				{
					this.estado = estado;
				}
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				estado = masFuerte;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				this.estado = estado;
			}
		}

		private MainReactorGenerico m_MainReactorGenerico;

		private Dolor m_Dolor;

		[ReadOnlyUI]
		[SerializeField]
		private CalculoInyectado m_inyectado = new CalculoInyectado();

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastAcumulado;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_flagInyectar;

		private SemenParaAnus m_SemenParaAnus;

		private bool m_semenParaHoleInit;

		TipoDeCalculadorDeEstimulo ICalculadorDeEstimulo.tipo => TipoDeCalculadorDeEstimulo.frame;

		Emocion ICalculadorDeEstimulo.emo => m_Dolor;

		double ICalculadorDeEstimulo.prioridad => 9999.0 * Emocion.APrioridad(m_Dolor);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Dolor = this.GetComponentEnRoot<Dolor>();
			if (m_Dolor == null)
			{
				throw new ArgumentNullException("Dolor", "Dolor null reference.");
			}
			m_MainReactorGenerico = this.GetComponentEnRoot<MainReactorGenerico>();
			if (m_MainReactorGenerico == null)
			{
				throw new ArgumentNullException("MainReactorGenerico", "MainReactorGenerico null reference.");
			}
			m_inyectado.Init(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_MainReactorGenerico.reaccionando += M_MainReactorGenerico_reaccionando;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_MainReactorGenerico != null)
			{
				m_MainReactorGenerico.reaccionando -= M_MainReactorGenerico_reaccionando;
			}
		}

		protected override float ModificadorDeCoolDown(object arg)
		{
			return 1f;
		}

		protected override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			return 1f;
		}

		private void M_MainReactorGenerico_reaccionando(IList<ICalculoDeEstimulo> calculos, IReactorInyectable reactor)
		{
			if (!m_flagInyectar)
			{
				return;
			}
			try
			{
				m_inyectado.emocion = m_Dolor;
				m_inyectado.prioridad = 1000000000.0 / ((ICalculadorDeEstimulo)this).prioridad;
				calculos.Insert(0, m_inyectado);
			}
			finally
			{
				m_flagInyectar = false;
			}
		}

		protected override bool ReaccionarArgumento(object arg)
		{
			if (!m_semenParaHoleInit)
			{
				m_SemenParaAnus = this.GetComponentEnRoot<SemenParaAnus>();
				if (m_SemenParaAnus != null)
				{
					m_semenParaHoleInit = true;
				}
				return false;
			}
			m_SemenParaAnus.MililitrosAcumulados(TipoDeSemen.water, out var _, out var weight);
			try
			{
				float num = weight - m_lastAcumulado;
				if (num <= 0.0001f)
				{
					return false;
				}
				float num2 = num * 100f;
				m_Dolor.IncreaseValueNextUpdate(num2 * 0.25f);
				UmbralBasico.Estado estado = new UmbralBasico.Estado(ForcedUpdateId.current);
				estado.rango = UmbralBasico.RangoEstado.enRango;
				estado.SobreEscribirEstimulacionGeneradaEnFrame(num2, num2, 1f);
				estado.offsetMod = 1f;
				estado.spotScore = SpotScore.enSpot;
				estado.spotRango = UmbralBasico.RangoEstado.enRango;
				m_inyectado.estado = estado;
				m_flagInyectar = true;
				return true;
			}
			finally
			{
				m_lastAcumulado = weight;
			}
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
