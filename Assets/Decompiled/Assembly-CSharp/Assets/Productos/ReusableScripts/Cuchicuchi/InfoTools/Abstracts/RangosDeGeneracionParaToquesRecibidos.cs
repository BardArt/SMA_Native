using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts
{
	public abstract class RangosDeGeneracionParaToquesRecibidos<TCalculador> : RangosDeGeneracionPara where TCalculador : CalculoDeEstimuloPorTactilesRecibidos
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

		protected override void Simular(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, out float rangoMinimo, out float rangoMaximo, out float generacionMinima, out float generacionMaxima)
		{
			m_calculador.SimularGlobal(estimulante, estimulada, 1f, out var intervalo, out var minGenerado, out var maxGenerado, out var _, out var _, null);
			rangoMinimo = intervalo.min * 100f;
			rangoMaximo = intervalo.max * 100f;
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
