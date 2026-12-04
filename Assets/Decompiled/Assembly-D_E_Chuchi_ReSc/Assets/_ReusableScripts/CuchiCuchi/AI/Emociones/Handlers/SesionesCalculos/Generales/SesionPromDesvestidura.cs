using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales
{
	public class SesionPromDesvestidura : SessionGeneralProm<FearPorDesHielo, SesionPromDesvestidura, SesionPromDesvestidura.Resultado, int>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		public override int tipoDeEstimuloSegundario => 0;

		protected override double ObtenerPrioridad()
		{
			return 2.0;
		}

		protected override bool EsAcumulable(ICalculoDeEstimulo calculo)
		{
			if (!base.EsAcumulable(calculo))
			{
				return false;
			}
			if (calculo is ICalculoDeEstimuloPorDesvestir)
			{
				return (calculo as ICalculoDeEstimuloPorDesvestir).estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.desvestidura;
			}
			return false;
		}

		protected override bool CalculoEsDeTipoEnumerable(int tipoDeEstimuloSegundario, ICalculoDeEstimulo calculo)
		{
			return true;
		}

		protected override void OnSesionEnded()
		{
		}

		protected override void OnSesionStarted()
		{
		}

		protected override void OnSesionStayed()
		{
		}
	}
}
