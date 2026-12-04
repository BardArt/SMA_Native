using System;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public class CalculoDeEstimuloPorPenetracionHoleResultado : ICalculoDeEstimuloCoitalHole, ICalculoDeEstimuloCoitalHoleSimple, ICalculoDeEstimulo<EstimuloPenetrante>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante, ICalculoDeEstimuloCoitalHoleConSubTipoSegundario, ICalculoDeEstimuloCoitalHoleProfundaV2, ICalculoDeEstimuloCoitalHoleAncha, ICopiableA, IConvinable, IEsConvinable, ICalculoDeEstimuloPrioridadModificable, ICalculoDeEstimuloBuffeador, ICalculoDeEstimuloCoitalHoleVeloz, IPoolableItem
	{
		[Serializable]
		public struct Data
		{
			public string tag;

			public Emocion emocion;

			public TipoDeCalculoDeEstimulo tipo;

			public UmbralBasico.Estado penetracion;

			public UmbralBasico.Estado apertura;

			public UmbralBasico.Estado movimiento;

			public UmbralBasico.Estado profundidad;

			public UmbralBasico.Estado anchura;

			public UmbralBasico.Estado? overriden;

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

		public bool esSingleEstado => false;

		public float estimuloGeneradoEnFrame => data.penetracion.estimulacionGeneradaEnFrame + data.apertura.estimulacionGeneradaEnFrame + data.movimiento.estimulacionGeneradaEnFrame + data.profundidad.estimulacionGeneradaEnFrame + data.anchura.estimulacionGeneradaEnFrame;

		public int cantidadDeEstados => 5;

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

		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.penetracion => data.penetracion;

		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.apertura => data.apertura;

		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.movimiento => data.movimiento;

		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.profundidad => data.profundidad;

		UmbralBasico.Estado ICalculoDeEstimuloCoitalHole.anchura => data.anchura;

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
				return this.PrioridadCoital(data.emocion?.owner, m_estimulo, data.penetracion, data.apertura, data.movimiento, data.profundidad, data.anchura, data.estimulanteParte, m_prioridadMod);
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

		public void SetEstado(TipoDeEstimuloCoitalSegundaria tipo, ref UmbralBasico.Estado estado)
		{
			switch (tipo)
			{
			case TipoDeEstimuloCoitalSegundaria.velocidad:
				data.penetracion = estado;
				break;
			case TipoDeEstimuloCoitalSegundaria.apertura:
				data.apertura = estado;
				break;
			case TipoDeEstimuloCoitalSegundaria.movimientoDeCentro:
				data.movimiento = estado;
				break;
			case TipoDeEstimuloCoitalSegundaria.profundidad:
				data.profundidad = estado;
				break;
			case TipoDeEstimuloCoitalSegundaria.anchura:
				data.anchura = estado;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public void SetEstadoAny(ref UmbralBasico.Estado estado)
		{
			data.penetracion = estado;
		}

		public void GetEstados(out UmbralBasico.Estado penetracion, out UmbralBasico.Estado apertura, out UmbralBasico.Estado movimiento, out UmbralBasico.Estado profundidad, out UmbralBasico.Estado anchura)
		{
			penetracion = data.penetracion;
			apertura = data.apertura;
			movimiento = data.movimiento;
			profundidad = data.profundidad;
			anchura = data.anchura;
		}

		public void GetEstadoProfundidadReference(out UmbralBasico.Estado profundidad)
		{
			profundidad = data.profundidad;
		}

		public void GetEstadoAnchuraReference(out UmbralBasico.Estado anchura)
		{
			anchura = data.anchura;
		}

		public void GetEstadoVelocidadReference(out UmbralBasico.Estado velocidad)
		{
			velocidad = data.penetracion;
		}

		public void GetSingleEstado(out UmbralBasico.Estado estado)
		{
			throw new NotImplementedException();
		}

		public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
		{
			throw new NotImplementedException();
		}

		public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
		{
			switch (index)
			{
			case 0:
				estado = data.penetracion;
				break;
			case 1:
				estado = data.apertura;
				break;
			case 2:
				estado = data.movimiento;
				break;
			case 3:
				estado = data.profundidad;
				break;
			case 4:
				estado = data.anchura;
				break;
			default:
				throw new ArgumentOutOfRangeException(index.ToString());
			}
		}

		public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
		{
			switch (index)
			{
			case 0:
				data.penetracion = estado;
				break;
			case 1:
				data.apertura = estado;
				break;
			case 2:
				data.movimiento = estado;
				break;
			case 3:
				data.profundidad = estado;
				break;
			case 4:
				data.anchura = estado;
				break;
			default:
				throw new ArgumentOutOfRangeException(index.ToString());
			}
		}

		public TipoDeEstimuloCoitalSegundaria GetTipoDeEstimuloCoitalSegundariaDeIndex(int estadoIndex)
		{
			return estadoIndex switch
			{
				0 => TipoDeEstimuloCoitalSegundaria.velocidad, 
				1 => TipoDeEstimuloCoitalSegundaria.apertura, 
				2 => TipoDeEstimuloCoitalSegundaria.movimientoDeCentro, 
				3 => TipoDeEstimuloCoitalSegundaria.profundidad, 
				4 => TipoDeEstimuloCoitalSegundaria.anchura, 
				_ => throw new ArgumentOutOfRangeException(estadoIndex.ToString()), 
			};
		}

		public void SetEstimuloInstance(EstimuloPenetrante instance, EstimuloPenetrante instanceInverted)
		{
			m_estimulo = instance;
			m_estimuloInverted = instanceInverted;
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
			if (result is CalculoDeEstimuloPorPenetracionHoleResultado calculoDeEstimuloPorPenetracionHoleResultado)
			{
				calculoDeEstimuloPorPenetracionHoleResultado.data = data;
				m_estimulo.CopiarA(calculoDeEstimuloPorPenetracionHoleResultado.m_estimulo, convinarPartesEstimuladas: false);
				if (m_estimulo.tieneCopiaInvertida && m_estimuloInverted != null && calculoDeEstimuloPorPenetracionHoleResultado.m_estimuloInverted != null)
				{
					m_estimuloInverted.CopiarA(calculoDeEstimuloPorPenetracionHoleResultado.m_estimuloInverted, convinarPartesEstimuladas: false);
				}
				else
				{
					calculoDeEstimuloPorPenetracionHoleResultado.m_estimuloInverted?.Clear();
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
			if (!(other is CalculoDeEstimuloPorPenetracionHoleResultado calculoDeEstimuloPorPenetracionHoleResultado))
			{
				return false;
			}
			if (calculoDeEstimuloPorPenetracionHoleResultado.data.emocion != data.emocion)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado de diferentes emociones");
				return false;
			}
			if (calculoDeEstimuloPorPenetracionHoleResultado.data.tag != data.tag)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado de diferentes tags");
				return false;
			}
			if (calculoDeEstimuloPorPenetracionHoleResultado.data.estimulanteParte != data.estimulanteParte)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado de diferentes estimulanteParte");
				return false;
			}
			if (calculoDeEstimuloPorPenetracionHoleResultado.m_estimulo.tipoDeEstimuloCoital != m_estimulo.tipoDeEstimuloCoital)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado de diferentes tipoDeEstimuloCoital");
				return false;
			}
			if (!m_estimulo.Convinable(calculoDeEstimuloPorPenetracionHoleResultado.m_estimulo))
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloPorPenetracionHoleResultado estimulo no es convinable");
				return false;
			}
			return true;
		}

		public void ConvinarInterval(object other, float cooldown)
		{
		}

		public void Convinar(object other)
		{
			if (other is CalculoDeEstimuloPorPenetracionHoleResultado calculoDeEstimuloPorPenetracionHoleResultado)
			{
				if (data.emocion == null)
				{
					data.emocion = calculoDeEstimuloPorPenetracionHoleResultado.data.emocion;
				}
				if (data.tag == null)
				{
					data.tag = calculoDeEstimuloPorPenetracionHoleResultado.data.tag;
				}
				if (data.estimulanteParte == ParteQuePuedeEstimular.None)
				{
					data.estimulanteParte = calculoDeEstimuloPorPenetracionHoleResultado.data.estimulanteParte;
				}
				if (data.estimulanteParteInvertido == ParteQuePuedeEstimular.None)
				{
					data.estimulanteParteInvertido = calculoDeEstimuloPorPenetracionHoleResultado.data.estimulanteParteInvertido;
				}
				data.penetracion.Convinar(ref calculoDeEstimuloPorPenetracionHoleResultado.data.penetracion);
				data.apertura.Convinar(ref calculoDeEstimuloPorPenetracionHoleResultado.data.apertura);
				data.movimiento.Convinar(ref calculoDeEstimuloPorPenetracionHoleResultado.data.movimiento);
				data.profundidad.Convinar(ref calculoDeEstimuloPorPenetracionHoleResultado.data.profundidad);
				data.anchura.Convinar(ref calculoDeEstimuloPorPenetracionHoleResultado.data.anchura);
			}
		}

		public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
		{
			data.overriden = masFuerte;
		}

		[Obsolete("", true)]
		UmbralBasico.Estado ICalculoDeEstimuloConEstado.EstadoMasFuerte()
		{
			if (data.overriden.HasValue)
			{
				return data.overriden.Value;
			}
			return this.GetMasFuerte();
		}
	}
}
