using System;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	[Serializable]
	public class CalculoDeEstimuloPorPenetracionResultado : CalculoDeEstimuloPorPenetracionResultado<CalculoDeEstimuloPorPenetracionHoleResultado>
	{
		public sealed override void Clear()
		{
			base.Clear();
		}
	}
	public abstract class CalculoDeEstimuloPorPenetracionResultado<THoleResult> : ICalculoDeEstimuloCoital, ICalculoDeEstimulo, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, IClearable, ICalculoDeEstimuloBuffeador where THoleResult : CalculoDeEstimuloPorPenetracionHoleResultado, ICalculoDeEstimuloCoitalHole, IClearable, IConvinable, new()
	{
		public Emocion emocion;

		public THoleResult vaginal;

		public THoleResult anal;

		public THoleResult facial;

		public TipoDeCalculoDeEstimulo tipo;

		[SerializeField]
		private MonoBehaviour m_calculador;

		[SerializeField]
		private MonoBehaviour m_calculadorSec;

		public bool esSingleEstado => false;

		public float estimuloGeneradoEnFrame => (vaginal?.estimuloGeneradoEnFrame).GetValueOrDefault() + (anal?.estimuloGeneradoEnFrame).GetValueOrDefault() + (facial?.estimuloGeneradoEnFrame).GetValueOrDefault();

		public int cantidadDeEstados => (vaginal?.cantidadDeEstados).GetValueOrDefault() + (anal?.cantidadDeEstados).GetValueOrDefault() + (facial?.cantidadDeEstados).GetValueOrDefault();

		public bool causoMaxValue
		{
			get
			{
				if (vaginal?.causoMaxValue != true && anal?.causoMaxValue != true)
				{
					return facial?.causoMaxValue == true;
				}
				return true;
			}
			set
			{
				if (vaginal != null)
				{
					vaginal.causoMaxValue = value;
				}
				if (anal != null)
				{
					anal.causoMaxValue = value;
				}
				if (facial != null)
				{
					facial.causoMaxValue = value;
				}
			}
		}

		public bool canProduceBuff { get; set; } = true;

		[Obsolete("ahora todos los resultado y estados de resultados deben ser registrados", true)]
		public bool existeEstimulo
		{
			get
			{
				if (vaginal == null && anal == null)
				{
					return facial != null;
				}
				return true;
			}
		}

		ICalculadorDeEstimulo ICalculoDeEstimulo.producidoPor
		{
			get
			{
				return (ICalculadorDeEstimulo)m_calculador;
			}
			set
			{
				m_calculador = (MonoBehaviour)value;
			}
		}

		public ICalculadorDeEstimulo producidoPorSegundario
		{
			get
			{
				return (ICalculadorDeEstimulo)m_calculadorSec;
			}
			set
			{
				m_calculadorSec = (MonoBehaviour)value;
			}
		}

		ICalculoDeEstimuloCoitalHole ICalculoDeEstimuloCoital.vaginal => vaginal;

		ICalculoDeEstimuloCoitalHole ICalculoDeEstimuloCoital.anal => anal;

		ICalculoDeEstimuloCoitalHole ICalculoDeEstimuloCoital.facial => facial;

		string ICalculoDeEstimulo.tag
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		Emocion ICalculoDeEstimulo.emocion
		{
			get
			{
				return emocion;
			}
			set
			{
				emocion = value;
			}
		}

		TipoDeCalculoDeEstimulo ICalculoDeEstimulo.tipo
		{
			get
			{
				return tipo;
			}
			set
			{
				tipo = value;
			}
		}

		double ICalculoDeEstimulo.prioridad
		{
			get
			{
				if (anal != null)
				{
					return anal.prioridad * 1.5;
				}
				if (vaginal != null)
				{
					return vaginal.prioridad * 1.0;
				}
				if (facial != null)
				{
					return facial.prioridad * 0.66;
				}
				return 0.0;
			}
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
			this.GetEstado(index, out estado);
		}

		public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
		{
			this.SetEstado(index, ref estado);
		}

		public void Poblar(Emocion emo, ICalculadorDeEstimulo calculador, TipoDeCalculoDeEstimulo tipo)
		{
			if (emo == null)
			{
				throw new ArgumentNullException("emo", "emo null reference.");
			}
			emocion = emo;
			m_calculador = (MonoBehaviour)calculador;
			this.tipo = tipo;
		}

		public void PoblarAdd(THoleResult d, PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana)
		{
			if (d == null)
			{
				return;
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = d.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			switch (parteDelCuerpoHumano)
			{
			case ParteDelCuerpoHumano.vag:
				if (vaginal != null)
				{
					throw new NotSupportedException("data esta repetida, dos penetraciones por hole no es soportado (VAG)");
				}
				vaginal = d;
				break;
			case ParteDelCuerpoHumano.ano:
				if (anal != null)
				{
					throw new NotSupportedException("data esta repetida, dos penetraciones por hole no es soportado (ANA)");
				}
				anal = d;
				break;
			case ParteDelCuerpoHumano.bocaInterno:
				if (facial != null)
				{
					throw new NotSupportedException("data esta repetida, dos penetraciones por hole no es soportado (FACI)");
				}
				facial = d;
				break;
			default:
				throw new ArgumentOutOfRangeException(parteDelCuerpoHumano.ToString());
			}
		}

		public virtual void Clear()
		{
			tipo = TipoDeCalculoDeEstimulo.None;
			emocion = null;
			vaginal = null;
			anal = null;
			facial = null;
			m_calculador = null;
			m_calculadorSec = null;
		}

		[Obsolete("", true)]
		public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
		{
			throw new NotImplementedException();
		}

		[Obsolete("", true)]
		UmbralBasico.Estado ICalculoDeEstimuloConEstado.EstadoMasFuerte()
		{
			throw new NotImplementedException();
		}

		[Obsolete("", true)]
		public void GetEstadoReference(ref UmbralBasico.Estado estado)
		{
			throw new NotImplementedException();
		}
	}
}
