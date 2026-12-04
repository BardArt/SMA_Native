using System;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	[Serializable]
	public abstract class CalculoDeEstimuloPorPenetracionHoleResultadoSimpleBase : ICalculoDeEstimulo<EstimuloPenetrante>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloDeParteEstimulante, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICopiableA, IConvinable, IEsConvinable, ICalculoDeEstimuloPrioridadModificable, ICalculoDeEstimuloBuffeador, IPoolableItem
	{
		[Serializable]
		public struct Data
		{
			public string tag;

			public Emocion emocion;

			public TipoDeCalculoDeEstimulo tipo;

			public UmbralBasico.Estado estado;

			public MonoBehaviour calculador;

			public MonoBehaviour calculadorSec;

			public bool causoMaxValue;

			[SerializeField]
			private ParteQuePuedeEstimular m_estimulanteParte;

			[SerializeField]
			private ParteQuePuedeEstimular m_estimulanteParteInvertido;

			public ParteQuePuedeEstimular estimulanteParte
			{
				get
				{
					return m_estimulanteParte;
				}
				set
				{
					m_estimulanteParte = value;
				}
			}

			public ParteQuePuedeEstimular estimulanteParteInvertido
			{
				get
				{
					return m_estimulanteParteInvertido;
				}
				set
				{
					m_estimulanteParteInvertido = value;
				}
			}
		}

		[NonSerialized]
		private Guid m_ownerPoolID;

		[ReadOnlyUI]
		[SerializeField]
		private double m_prioridadMod = 1.0;

		public Data data;

		[SerializeField]
		private EstimuloPenetrante m_estimulo = new EstimuloPenetrante();

		[SerializeField]
		private EstimuloPenetrante m_estimuloInverted = new EstimuloPenetrante();

		Guid IPoolableItem.poolOwner => m_ownerPoolID;

		ParteQuePuedeEstimular ICalculoDeEstimuloDeParteEstimulante.estimulanteParte
		{
			get
			{
				return data.estimulanteParte;
			}
			set
			{
				data.estimulanteParte = value;
			}
		}

		ParteQuePuedeEstimular ICalculoDeEstimuloDeParteEstimulante.estimulanteParteInvertido
		{
			get
			{
				return data.estimulanteParteInvertido;
			}
			set
			{
				data.estimulanteParteInvertido = value;
			}
		}

		public ParteQuePuedeEstimular estimulanteParte => data.estimulanteParte;

		public ParteQuePuedeEstimular estimulanteParteInvertido => data.estimulanteParteInvertido;

		public abstract float estimuloGeneradoEnFrame { get; }

		public abstract bool esSingleEstado { get; }

		public abstract int cantidadDeEstados { get; }

		public bool causoMaxValue
		{
			get
			{
				return data.causoMaxValue;
			}
			set
			{
				data.causoMaxValue = value;
			}
		}

		public bool canProduceBuff { get; set; } = true;

		double ICalculoDeEstimuloPrioridadModificable.prioridadMod
		{
			get
			{
				return m_prioridadMod;
			}
			set
			{
				m_prioridadMod = value;
			}
		}

		public EstimuloPenetrante estimulo => m_estimulo;

		public EstimuloPenetrante estimuloInvertido => m_estimuloInverted;

		public InteracionEstimulanteBasica estimuloInvertidoBasico => m_estimuloInverted;

		ICalculadorDeEstimulo ICalculoDeEstimulo.producidoPor
		{
			get
			{
				return (ICalculadorDeEstimulo)data.calculador;
			}
			set
			{
				data.calculador = (MonoBehaviour)value;
			}
		}

		public ICalculadorDeEstimulo producidoPorSegundario
		{
			get
			{
				return (ICalculadorDeEstimulo)data.calculadorSec;
			}
			set
			{
				data.calculadorSec = (MonoBehaviour)value;
			}
		}

		Emocion ICalculoDeEstimulo.emocion
		{
			get
			{
				return data.emocion;
			}
			set
			{
				data.emocion = value;
			}
		}

		string ICalculoDeEstimulo.tag
		{
			get
			{
				return data.tag;
			}
			set
			{
				data.tag = value;
			}
		}

		TipoDeCalculoDeEstimulo ICalculoDeEstimulo.tipo
		{
			get
			{
				return data.tipo;
			}
			set
			{
				data.tipo = value;
			}
		}

		EstimuloPenetrante ICalculoDeEstimulo<EstimuloPenetrante>.estimulo => estimulo;

		public double prioridad
		{
			get
			{
				if (m_estimulo == null)
				{
					return 0.0;
				}
				return this.PrioridadCoitalSimple(data.emocion?.owner, m_estimulo, data.estado, data.estimulanteParte, (double)m_estimulo.tipoDeEstimuloCoital.Prioridad() * m_prioridadMod);
			}
		}

		InteracionEstimulanteBasica ICalculoDeInteracionEstimulante.estimuloBasico => estimulo;

		void IPoolableItem.SetOwner(ref Guid id)
		{
			m_ownerPoolID = id;
		}

		bool IPoolableItem.Compare(ref Guid id)
		{
			return m_ownerPoolID == id;
		}

		public abstract void GetEstadoCopia(int index, out UmbralBasico.Estado estado);

		public abstract void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado);

		public abstract void GetSingleEstado(out UmbralBasico.Estado estado);

		public abstract void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado);

		[Obsolete("", true)]
		public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
		{
			data.estado = masFuerte;
		}

		[Obsolete("", true)]
		public void GetEstadoReference(ref UmbralBasico.Estado estado)
		{
			estado = data.estado;
		}

		[Obsolete("", true)]
		public UmbralBasico.Estado EstadoMasFuerte()
		{
			return data.estado;
		}

		public void SetEstimuloInstance(EstimuloPenetrante instance, EstimuloPenetrante instanceInveted)
		{
			m_estimulo = instance;
			m_estimuloInverted = instanceInveted;
		}

		public void Poblar(Emocion emo, ICalculadorDeEstimulo calculador)
		{
			if (emo == null)
			{
				throw new ArgumentNullException("emo", "emo null reference.");
			}
			data.emocion = emo;
			data.calculador = (MonoBehaviour)calculador;
		}

		public virtual void CopiarA(object result)
		{
			if (result is CalculoDeEstimuloPorPenetracionHoleResultadoSimpleBase calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase)
			{
				calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data = data;
				m_estimulo.CopiarA(calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.m_estimulo, convinarPartesEstimuladas: false);
				if (m_estimulo.tieneCopiaInvertida && m_estimuloInverted != null && calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.m_estimuloInverted != null)
				{
					m_estimuloInverted.CopiarA(calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.m_estimuloInverted, convinarPartesEstimuladas: false);
				}
				else
				{
					calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.m_estimuloInverted?.Clear();
				}
			}
		}

		public virtual void Clear()
		{
			data = default(Data);
			m_estimulo.Clear();
			m_estimuloInverted?.Clear();
		}

		public bool Convinable(object other)
		{
			if (!(other is CalculoDeEstimuloPorPenetracionHoleResultadoSimpleBase calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase))
			{
				return false;
			}
			if (calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data.emocion != data.emocion)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado de diferentes emociones");
				return false;
			}
			if (calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data.tag != data.tag)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado de diferentes tags");
				return false;
			}
			if (calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data.estimulanteParte != data.estimulanteParte)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado de diferentes estimulanteParte");
				return false;
			}
			if (calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.m_estimulo.tipoDeEstimuloCoital != m_estimulo.tipoDeEstimuloCoital)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado de diferentes tipoDeEstimuloCoital");
				return false;
			}
			if (!m_estimulo.Convinable(calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.m_estimulo))
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado estimulo no es convinable");
				return false;
			}
			return true;
		}

		public void Convinar(object other)
		{
			if (other is CalculoDeEstimuloPorPenetracionHoleResultadoSimpleBase calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase)
			{
				if (data.emocion == null)
				{
					data.emocion = calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data.emocion;
				}
				if (data.tag == null)
				{
					data.tag = calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data.tag;
				}
				if (data.estimulanteParte == ParteQuePuedeEstimular.None)
				{
					data.estimulanteParte = calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data.estimulanteParte;
				}
				if (data.estimulanteParteInvertido == ParteQuePuedeEstimular.None)
				{
					data.estimulanteParteInvertido = calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data.estimulanteParteInvertido;
				}
				data.estado.Convinar(ref calculoDeEstimuloPorPenetracionHoleResultadoSimpleBase.data.estado);
			}
		}

		[Obsolete("", true)]
		UmbralBasico.Estado ICalculoDeEstimuloConEstado.EstadoMasFuerte()
		{
			return EstadoMasFuerte();
		}
	}
}
