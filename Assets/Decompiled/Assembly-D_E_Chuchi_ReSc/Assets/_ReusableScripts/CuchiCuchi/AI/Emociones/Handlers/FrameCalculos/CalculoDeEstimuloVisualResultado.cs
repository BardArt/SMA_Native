using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	[Serializable]
	public class CalculoDeEstimuloVisualResultado : ICalculoDeEstimuloVisual, ICalculoDeEstimulo<EstimuloVisual>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante, ICopiableA, IConvinable, IEsConvinable, ICalculoDeEstimuloPrioridadModificable, ICalculoDeEstimuloReaccionable, ICalculoDeEstimuloBuffeador, IPoolableItem
	{
		[Serializable]
		public struct Data
		{
			public TipoDeCalculoDeEstimulo tipo;

			public string tag;

			public Emocion emocion;

			public ParteQuePuedeEstimular estimulanteParte;

			public UmbralBasico.Estado estado;

			public MonoBehaviour calculador;

			public MonoBehaviour calculadorSec;

			public bool causoMaxValue;
		}

		[NonSerialized]
		private Guid m_ownerPoolID;

		[ReadOnlyUI]
		[SerializeField]
		private double m_prioridadMod = 1.0;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_reaccionable = true;

		public Data data;

		[SerializeField]
		private EstimuloVisual m_estimulo = new EstimuloVisual();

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
				return ParteQuePuedeEstimular.None;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public ParteQuePuedeEstimular estimulanteParte => data.estimulanteParte;

		public ParteQuePuedeEstimular estimulanteParteInvertido => ParteQuePuedeEstimular.None;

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

		public bool reaccionable
		{
			get
			{
				if (m_reaccionable)
				{
					return m_estimulo?.outOfRange != true;
				}
				return false;
			}
			set
			{
				m_reaccionable = value;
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

		public EstimuloVisual estimulo => m_estimulo;

		public EstimuloVisual estimuloInvertido => null;

		public InteracionEstimulanteBasica estimuloInvertidoBasico => null;

		public Emocion emocion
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

		public InteracionEstimulanteBasica estimuloBasico => m_estimulo;

		public double prioridad
		{
			get
			{
				if (m_estimulo == null)
				{
					return 0.0;
				}
				return this.PrioridadVisual(data.emocion?.owner, m_estimulo, data.estado, data.estimulanteParte, m_prioridadMod);
			}
		}

		public ICalculadorDeEstimulo producidoPor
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

		public string tag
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

		public TipoDeCalculoDeEstimulo tipo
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

		EstimuloVisual ICalculoDeEstimulo<EstimuloVisual>.estimulo => m_estimulo;

		public bool ignorarCoolDown { get; set; }

		public bool ignorarProbabilidad { get; set; }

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

		public void Poblar(Emocion emo, ICalculadorDeEstimuloVisual calculador, TipoDeCalculoDeEstimulo tipo)
		{
			if (emo == null)
			{
				throw new ArgumentNullException("emo", "emo null reference.");
			}
			data.emocion = emo;
			data.tipo = tipo;
			data.calculador = (MonoBehaviour)calculador;
		}

		public void Clear()
		{
			data = default(Data);
			m_estimulo.Clear();
		}

		public void CopiarA(object result)
		{
			if (result is CalculoDeEstimuloVisualResultado calculoDeEstimuloVisualResultado)
			{
				calculoDeEstimuloVisualResultado.data = data;
				m_estimulo.CopiarA(calculoDeEstimuloVisualResultado.m_estimulo, convinarPartesEstimuladas: false);
			}
		}

		public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
		{
			data.estado = masFuerte;
		}

		public UmbralBasico.Estado EstadoMasFuerte()
		{
			return data.estado;
		}

		public void GetEstadoReference(ref UmbralBasico.Estado estado)
		{
			estado = data.estado;
		}

		public bool Convinable(object other)
		{
			if (!(other is CalculoDeEstimuloVisualResultado calculoDeEstimuloVisualResultado))
			{
				return false;
			}
			if (calculoDeEstimuloVisualResultado.data.emocion != data.emocion)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloVisualResultado de diferentes emociones");
				return false;
			}
			if (calculoDeEstimuloVisualResultado.data.tag != data.tag)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloVisualResultado de diferentes tags");
				return false;
			}
			if (calculoDeEstimuloVisualResultado.m_estimulo.tipoDeEstimuloVisual != m_estimulo.tipoDeEstimuloVisual)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloVisualResultado de diferentes tipoDeEstimuloVisual");
				return false;
			}
			if (calculoDeEstimuloVisualResultado.reaccionable != reaccionable)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloVisualResultado de diferentes reaccionables");
				return false;
			}
			return m_estimulo.Convinable(calculoDeEstimuloVisualResultado.m_estimulo);
		}

		public void Convinar(object other)
		{
			if (other is CalculoDeEstimuloVisualResultado calculoDeEstimuloVisualResultado)
			{
				if (data.emocion == null)
				{
					data.emocion = calculoDeEstimuloVisualResultado.data.emocion;
				}
				if (data.tag == null)
				{
					data.tag = calculoDeEstimuloVisualResultado.data.tag;
				}
				if (data.estimulanteParte == ParteQuePuedeEstimular.None)
				{
					data.estimulanteParte = calculoDeEstimuloVisualResultado.data.estimulanteParte;
				}
				data.estado.Convinar(ref calculoDeEstimuloVisualResultado.data.estado);
			}
		}

		public void SetEstimuloInstance(EstimuloVisual instance, EstimuloVisual instanceInveted)
		{
			m_estimulo = instance;
		}
	}
}
