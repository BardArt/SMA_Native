using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.SesionesCalculos
{
	public class SesionGeneralManipulacionDeBones : SessionGeneral<CalculoDeEmocionesPorManipulacionDeBones, CalculoDeEmocionesPorMovimientoDeBonesResultado, SesionGeneralManipulacionDeBones, SesionGeneralManipulacionDeBones.Resultado, EstimuloPorManipulacionDeBone, int>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		public override int tipoDeEstimuloEnumerableV2 => 0;

		public override DireccionDeEstimulo direccionDeEstimuloEnumerableV2 => DireccionDeEstimulo.recibida;

		protected override bool CalculoEsDeTipoEnumerable(int enumerable, DireccionDeEstimulo direccion, CalculoDeEmocionesPorMovimientoDeBonesResultado calculo)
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
