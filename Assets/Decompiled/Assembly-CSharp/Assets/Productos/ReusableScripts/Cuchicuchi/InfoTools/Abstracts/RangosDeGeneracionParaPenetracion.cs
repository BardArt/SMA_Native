using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts
{
	public abstract class RangosDeGeneracionParaPenetracion<TCalculador> : RangosDeGeneracionPara where TCalculador : CalculoDeEstimuloPorPenetracionRecibida
	{
		private TCalculador m_calculador;

		protected override UnidadDeRango display => UnidadDeRango.centimetroPorSegundo;

		public override void Actualizar()
		{
			m_calculador = this.GetComponentEnRoot<TCalculador>();
			if (m_calculador == null)
			{
				throw new ArgumentNullException("m_calculador", "m_calculador null reference.");
			}
			base.Actualizar();
		}

		protected override bool Ignorando(ParteDelCuerpoHumano estimulada)
		{
			if (estimulada == ParteDelCuerpoHumano.bocaInterno || (uint)(estimulada - 31) <= 1u)
			{
				return false;
			}
			return true;
		}

		protected override void Simular(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, out float rangoMinimo, out float rangoMaximo, out float generacionMinima, out float generacionMaxima)
		{
			FemalePenetracionTipo tipo = estimulada switch
			{
				ParteDelCuerpoHumano.ano => FemalePenetracionTipo.anus, 
				ParteDelCuerpoHumano.vag => FemalePenetracionTipo.vag, 
				ParteDelCuerpoHumano.bocaInterno => FemalePenetracionTipo.facial, 
				_ => throw new ArgumentOutOfRangeException(estimulada.ToString()), 
			};
			EmocionesFemeninasValues emocionesValoresMods = default(EmocionesFemeninasValues);
			m_calculador.SimularPenetracion(estimulante, tipo, 1f, out var intervalo, out var minGenerado, out var maxGenerado, out var _, ref emocionesValoresMods);
			rangoMinimo = intervalo.min * 100f * base.character.escala;
			rangoMaximo = intervalo.max * 100f * base.character.escala;
			generacionMinima = minGenerado.estimulacionGeneradaEnFrame;
			generacionMaxima = maxGenerado.estimulacionGeneradaEnFrame;
		}

		public override void Clear()
		{
			base.Clear();
			m_calculador = null;
		}
	}
}
