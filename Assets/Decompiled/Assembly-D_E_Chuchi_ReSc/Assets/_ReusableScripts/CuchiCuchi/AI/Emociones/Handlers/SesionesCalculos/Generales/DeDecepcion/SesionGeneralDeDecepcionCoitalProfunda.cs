using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales.DeDecepcion
{
	public class SesionGeneralDeDecepcionCoitalProfunda : SessionGeneral<DecepcionPorPenetracionProfundidad, CalculoDeEstimuloPorPenetracionHoleResultadoProfunda, SesionGeneralDeDecepcionCoitalProfunda, SesionGeneralDeDecepcionCoitalProfunda.Resultado, EstimuloPenetrante, TipoDeEstimuloCoital>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloCoital m_paraTipo;

		public override DireccionDeEstimulo direccionDeEstimuloEnumerableV2 => DireccionDeEstimulo.recibida;

		public override TipoDeEstimuloCoital tipoDeEstimuloEnumerableV2 => m_paraTipo;

		protected override bool CalculoEsDeTipoEnumerable(TipoDeEstimuloCoital enumerable, DireccionDeEstimulo direccion, CalculoDeEstimuloPorPenetracionHoleResultadoProfunda calculo)
		{
			if (calculo.estimulo.tipoDeEstimuloCoital == enumerable)
			{
				return calculo.estimulo.tipo == direccion;
			}
			return false;
		}

		protected override double ObtenerPrioridad()
		{
			return m_paraTipo.Prioridad();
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
