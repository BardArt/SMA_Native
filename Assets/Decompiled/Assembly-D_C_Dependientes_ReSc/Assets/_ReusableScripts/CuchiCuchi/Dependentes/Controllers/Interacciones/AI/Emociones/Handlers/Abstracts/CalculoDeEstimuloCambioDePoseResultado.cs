using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts
{
	[Serializable]
	public class CalculoDeEstimuloCambioDePoseResultado : ICalculoDeEstimuloPorCambioDePose, ICalculoDeEstimulo<EstimuloPorCambiarPose>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante, ICopiableA, IConvinable, IEsConvinable, ICalculoDeEstimuloPrioridadModificable, ICalculoDeEstimuloReaccionable, ICalculoDeEstimuloBuffeador, IPoolableItem
	{
		[Serializable]
		public struct Data
		{
			public TipoDeCalculoDeEstimulo tipo;

			public ParteQuePuedeEstimular estimulanteParte;

			public string tag;

			public Emocion emocion;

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

		public Data data;

		[SerializeField]
		private EstimuloPorCambiarPose m_estimulo = new EstimuloPorCambiarPose();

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

		public EstimuloPorCambiarPose estimulo => m_estimulo;

		public EstimuloPorCambiarPose estimuloInvertido => null;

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
				return this.Prioridad(data.emocion?.owner, m_estimulo, data.estado, ParteQuePuedeEstimular.ojos, 2.0 * m_prioridadMod);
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

		EstimuloPorCambiarPose ICalculoDeEstimulo<EstimuloPorCambiarPose>.estimulo => m_estimulo;

		public bool reaccionable { get; set; } = true;

		public bool canProduceBuff { get; set; } = true;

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

		public void SetEstimuloInstance(EstimuloPorCambiarPose instance, EstimuloPorCambiarPose instanceInveted)
		{
			m_estimulo = instance;
		}

		public void Poblar(Emocion emo, ICalculadorDeEstimuloDeCambioDePose calculador, TipoDeCalculoDeEstimulo tipo)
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
			if (result is CalculoDeEstimuloCambioDePoseResultado calculoDeEstimuloCambioDePoseResultado)
			{
				calculoDeEstimuloCambioDePoseResultado.data = data;
				m_estimulo.CopiarA(calculoDeEstimuloCambioDePoseResultado.m_estimulo, convinarPartesEstimuladas: false);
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

		public bool Convinable(object other)
		{
			if (!(other is CalculoDeEstimuloCambioDePoseResultado calculoDeEstimuloCambioDePoseResultado))
			{
				return false;
			}
			if (calculoDeEstimuloCambioDePoseResultado.data.emocion != data.emocion)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloDesvestidoResultado de diferentes emociones");
				return false;
			}
			if (calculoDeEstimuloCambioDePoseResultado.data.tag != data.tag)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloDesvestidoResultado de diferentes tags");
				return false;
			}
			if (calculoDeEstimuloCambioDePoseResultado.data.estimulanteParte != data.estimulanteParte)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloDesvestidoResultado de diferentes estimulanteParte");
				return false;
			}
			if (calculoDeEstimuloCambioDePoseResultado.reaccionable != reaccionable)
			{
				Debug.LogWarning("intentando convinar CalculoDeEstimuloDesvestidoResultado de diferentes reaccionables");
				return false;
			}
			return m_estimulo.Convinable(calculoDeEstimuloCambioDePoseResultado.m_estimulo);
		}

		public void Convinar(object other)
		{
			if (other is CalculoDeEstimuloCambioDePoseResultado calculoDeEstimuloCambioDePoseResultado)
			{
				if (data.emocion == null)
				{
					data.emocion = calculoDeEstimuloCambioDePoseResultado.data.emocion;
				}
				if (data.tag == null)
				{
					data.tag = calculoDeEstimuloCambioDePoseResultado.data.tag;
				}
				if (data.estimulanteParte == ParteQuePuedeEstimular.None)
				{
					data.estimulanteParte = calculoDeEstimuloCambioDePoseResultado.data.estimulanteParte;
				}
				data.estado.Convinar(ref calculoDeEstimuloCambioDePoseResultado.data.estado);
			}
		}
	}
}
