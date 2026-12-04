using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using TValleCustomClases;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.AI.Reactores.Emociones
{
	public class ReactorMassageRelajante : ReactorACalculoDeEstimulo<ICalculoDeEstimuloTactil>, ICalculadorDeEstimulo, IComponentAwakeable
	{
		public enum EstadoDeAgaramiento
		{
			Suelto,
			Apretado
		}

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

		[ReadOnlyUI]
		[SerializeField]
		private CalculoInyectado m_inyectado = new CalculoInyectado();

		private Dolor m_Dolor;

		private MainReactorGenerico m_MainReactorGenerico;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_flagInyectar;

		[SerializeField]
		private float m_hombrosDuracionScore;

		[SerializeField]
		private float m_piesDuracionScore;

		[SerializeField]
		private bool m_activoEnHombros;

		[SerializeField]
		private bool m_activoEnPies;

		[SerializeField]
		private EstadoDeAgaramiento m_EstadoDeAgaramiento;

		private CoolDown m_coolDownDeExclamar = new CoolDown();

		TipoDeCalculadorDeEstimulo ICalculadorDeEstimulo.tipo => TipoDeCalculadorDeEstimulo.frame;

		Emocion ICalculadorDeEstimulo.emo => m_Dolor;

		double ICalculadorDeEstimulo.prioridad => 9999.0 * Emocion.APrioridad(m_Dolor);

		public float hombrosDuracionScore => m_hombrosDuracionScore;

		public float piesDuracionScore => m_piesDuracionScore;

		public bool activoEnHombros
		{
			get
			{
				return m_activoEnHombros;
			}
			set
			{
				m_activoEnHombros = value;
			}
		}

		public bool activoEnPies
		{
			get
			{
				return m_activoEnPies;
			}
			set
			{
				m_activoEnPies = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Dolor = this.GetComponentEnRoot<Dolor>();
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

		protected override bool CalculoEsValido(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.frame)
			{
				return false;
			}
			if (calculo.estimulanteParte != ParteQuePuedeEstimular.manos)
			{
				return false;
			}
			if (m_activoEnHombros && calculo.estimulo.ContineParte(ParteDelCuerpoHumano.hombros))
			{
				return true;
			}
			if (m_activoEnPies && calculo.estimulo.ContineParte(ParteDelCuerpoHumano.pies))
			{
				return true;
			}
			return false;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloTactil calculo)
		{
			bool flag = calculo.emocion.reaccion == ReaccionHumana.placer;
			if (calculo.estimulo.ContineParte(ParteDelCuerpoHumano.hombros))
			{
				m_hombrosDuracionScore += Time.deltaTime * 0.25f + (flag ? (calculo.estimuloGeneradoEnFrame * 5f) : 0f);
			}
			if (calculo.estimulo.ContineParte(ParteDelCuerpoHumano.pies))
			{
				m_piesDuracionScore += Time.deltaTime * 0.25f + (flag ? (calculo.estimuloGeneradoEnFrame * 5f) : 0f);
			}
			ManosAgarrantesDeMaleChar manosAgarrantesDeMaleChar = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<ManosAgarrantesDeMaleChar>(MainChar.current.ID_Unico, includeInactive: false);
			bool flag2 = false;
			for (int i = 0; i < manosAgarrantesDeMaleChar.manos.Count; i++)
			{
				flag2 |= manosAgarrantesDeMaleChar.manos[i].agarrando;
			}
			bool flag3 = false;
			switch (m_EstadoDeAgaramiento)
			{
			case EstadoDeAgaramiento.Suelto:
				if (flag2)
				{
					flag3 = true;
					m_EstadoDeAgaramiento = EstadoDeAgaramiento.Apretado;
				}
				else
				{
					flag3 = false;
					m_EstadoDeAgaramiento = EstadoDeAgaramiento.Suelto;
				}
				break;
			case EstadoDeAgaramiento.Apretado:
				if (flag2)
				{
					flag3 = false;
					m_EstadoDeAgaramiento = EstadoDeAgaramiento.Apretado;
				}
				else
				{
					flag3 = false;
					m_EstadoDeAgaramiento = EstadoDeAgaramiento.Suelto;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_EstadoDeAgaramiento.ToString());
			}
			bool flag4 = !m_coolDownDeExclamar.isOn;
			if (flag3 || flag4)
			{
				UmbralBasico.Estado estado = new UmbralBasico.Estado(ForcedUpdateId.current);
				estado.rango = UmbralBasico.RangoEstado.enRango;
				estado.SobreEscribirEstimulacionGeneradaEnFrame(10f, 10f, 1f);
				estado.offsetMod = 1f;
				estado.spotScore = SpotScore.enSpot;
				estado.spotRango = UmbralBasico.RangoEstado.enRango;
				m_inyectado.estado = estado;
				m_flagInyectar = true;
			}
			if (flag4)
			{
				m_coolDownDeExclamar.ApplyNext(3f.Random(0.25f));
			}
			return true;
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

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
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
