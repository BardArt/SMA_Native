using System;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	[Serializable]
	public class CalculoDeEstimuloPorCariciasResultado : ICalculoDeEstimuloTactil, ICalculoDeEstimulo<EstimuloTactil>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante, ICopiableA, IConvinable, IEsConvinable, ICalculoDeEstimuloPrioridadModificable, ICalculoDeEstimuloBuffeador, IPoolableItem
	{
		[Serializable]
		public struct Data
		{
			public TipoDeCalculoDeEstimulo tipo;

			public string tag;

			public Emocion emocion;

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
		private EstimuloTactil m_estimulo = new EstimuloTactil();

		[SerializeField]
		private EstimuloTactil m_estimuloInverted = new EstimuloTactil();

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

		public float estimuloGeneradoEnFrame => data.estado.estimulacionGeneradaEnFrame;

		public int cantidadDeEstados => 1;

		public bool esSingleEstado => true;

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

		public EstimuloTactil estimulo => m_estimulo;

		public EstimuloTactil estimuloInvertido => m_estimuloInverted;

		public InteracionEstimulanteBasica estimuloInvertidoBasico => m_estimuloInverted;

		ICalculadorDeEstimulo ICalculoDeEstimulo.producidoPor
		{
			get
			{
				return data.calculador as ICalculadorDeEstimulo;
			}
			set
			{
				data.calculador = value as MonoBehaviour;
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

		UmbralBasico.Estado ICalculoDeEstimuloTactil.estado => data.estado;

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

		EstimuloTactil ICalculoDeEstimulo<EstimuloTactil>.estimulo => estimulo;

		double ICalculoDeEstimulo.prioridad
		{
			get
			{
				if (m_estimulo == null)
				{
					return 0.0;
				}
				return this.PrioridadTactil(data.emocion?.owner, m_estimulo, data.estado, data.estimulanteParte, m_prioridadMod);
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

		public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
		{
			estado = default(UmbralBasico.Estado);
			if (index == 0)
			{
				estado = data.estado;
			}
		}

		public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
		{
			if (index == 0)
			{
				data.estado = estado;
			}
		}

		public void GetSingleEstado(out UmbralBasico.Estado estado)
		{
			estado = data.estado;
		}

		public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
		{
			data.estado = estado;
		}

		public void FixEstimuloInstanceTypes(EstimuloTactil instance, EstimuloTactil instanceInverted)
		{
			m_estimulo = instance;
			m_estimuloInverted = instanceInverted;
		}

		public void SetEstimuloInstance(EstimuloTactil instance, EstimuloTactil instanceInverted)
		{
			m_estimulo = instance;
			m_estimuloInverted = instanceInverted;
		}

		public void Poblar(Emocion emo, ICalculadorDeEstimuloTactil calculador, TipoDeCalculoDeEstimulo tipo)
		{
			if (emo == null)
			{
				throw new ArgumentNullException("emo", "emo null reference.");
			}
			data.emocion = emo;
			data.tipo = tipo;
			data.calculador = calculador as MonoBehaviour;
		}

		public virtual void CopiarA(object result)
		{
			if (result is CalculoDeEstimuloPorCariciasResultado calculoDeEstimuloPorCariciasResultado)
			{
				(data.calculador as ICalculadorDeEstimuloTactil)?.FixEstimulosInstancesTypes(this, calculoDeEstimuloPorCariciasResultado);
				(data.calculadorSec as ICalculadorDeEstimuloTactil)?.FixEstimulosInstancesTypes(this, calculoDeEstimuloPorCariciasResultado);
				calculoDeEstimuloPorCariciasResultado.data = data;
				m_estimulo.CopiarA(calculoDeEstimuloPorCariciasResultado.m_estimulo, convinarPartesEstimuladas: false);
				if (m_estimulo.tieneCopiaInvertida && m_estimuloInverted != null && calculoDeEstimuloPorCariciasResultado.m_estimuloInverted != null)
				{
					m_estimuloInverted.CopiarA(calculoDeEstimuloPorCariciasResultado.m_estimuloInverted, convinarPartesEstimuladas: false);
				}
				else
				{
					calculoDeEstimuloPorCariciasResultado.m_estimuloInverted?.Clear();
				}
			}
		}

		public void Clear()
		{
			data = default(Data);
			m_estimulo?.Clear();
			m_estimuloInverted?.Clear();
		}

		public bool Convinable(object other)
		{
			if (!(other is CalculoDeEstimuloPorCariciasResultado calculoDeEstimuloPorCariciasResultado))
			{
				return false;
			}
			if (calculoDeEstimuloPorCariciasResultado.data.emocion != data.emocion)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorCariciasResultado de diferentes emociones");
				return false;
			}
			if (calculoDeEstimuloPorCariciasResultado.data.tag != data.tag)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorCariciasResultado de diferentes tags");
				return false;
			}
			if (calculoDeEstimuloPorCariciasResultado.data.estimulanteParte != data.estimulanteParte)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorCariciasResultado de diferentes estimulanteParte");
				return false;
			}
			if (calculoDeEstimuloPorCariciasResultado.m_estimulo.tipoDeEstimuloTactil != m_estimulo.tipoDeEstimuloTactil)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorCariciasResultado de diferentes tipoDeEstimuloTactil");
				return false;
			}
			if (!m_estimulo.Convinable(calculoDeEstimuloPorCariciasResultado.m_estimulo))
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado estimulo no es convinable");
				return false;
			}
			return true;
		}

		public void Convinar(object other)
		{
			if (other is CalculoDeEstimuloPorCariciasResultado calculoDeEstimuloPorCariciasResultado)
			{
				if (data.emocion == null)
				{
					data.emocion = calculoDeEstimuloPorCariciasResultado.data.emocion;
				}
				if (data.tag == null)
				{
					data.tag = calculoDeEstimuloPorCariciasResultado.data.tag;
				}
				if (data.estimulanteParte == ParteQuePuedeEstimular.None)
				{
					data.estimulanteParte = calculoDeEstimuloPorCariciasResultado.data.estimulanteParte;
				}
				if (data.estimulanteParteInvertido == ParteQuePuedeEstimular.None)
				{
					data.estimulanteParteInvertido = calculoDeEstimuloPorCariciasResultado.data.estimulanteParteInvertido;
				}
				data.estado.Convinar(ref calculoDeEstimuloPorCariciasResultado.data.estado);
			}
		}

		public void GetEstadoReference(ref UmbralBasico.Estado estado)
		{
			estado = data.estado;
		}

		UmbralBasico.Estado ICalculoDeEstimuloConEstado.EstadoMasFuerte()
		{
			return data.estado;
		}

		public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
		{
			data.estado = masFuerte;
		}
	}
}
