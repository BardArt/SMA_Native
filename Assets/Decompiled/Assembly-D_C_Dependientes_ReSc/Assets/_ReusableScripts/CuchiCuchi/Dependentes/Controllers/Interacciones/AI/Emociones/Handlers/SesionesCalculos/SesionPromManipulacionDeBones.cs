using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.SesionesCalculos
{
	public class SesionPromManipulacionDeBones : SessionGeneralProm<FearPorDesHielo, SesionPromManipulacionDeBones, SesionPromManipulacionDeBones.Resultado, int>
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
			if (calculo is ICalculoDeEstimuloPorMovimientoDeBones)
			{
				return (calculo as ICalculoDeEstimuloPorMovimientoDeBones).estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.manipulandoBone;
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
