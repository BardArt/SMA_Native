using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Ropa.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales
{
	public class SesionGeneralDesvestidura : SessionGeneral<CalculoDeEmocionesPorSerDesvestido, CalculoDeEstimuloDesvestidoResultado, SesionGeneralDesvestidura, SesionGeneralDesvestidura.Resultado, EstimuloPorDesvestir, int>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		public override DireccionDeEstimulo direccionDeEstimuloEnumerableV2 => DireccionDeEstimulo.recibida;

		public override int tipoDeEstimuloEnumerableV2 => 0;

		protected override bool CalculoEsDeTipoEnumerable(int enumerable, DireccionDeEstimulo direccion, CalculoDeEstimuloDesvestidoResultado calculo)
		{
			if (enumerable == 0)
			{
				return calculo.estimuloBasico.tipo == direccion;
			}
			return false;
		}

		protected override double ObtenerPrioridad()
		{
			return 2.0;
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
