using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.DeDecepcion
{
	public sealed class SesionGeneralDeDecepcionTactil : SessionGeneral<DecepcionPorToques, CalculoDeEstimuloPorCariciasResultado, SesionGeneralDeDecepcionTactil, SesionGeneralDeDecepcionTactil.Resultado, EstimuloTactil, TipoDeEstimuloTactil>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloTactil m_paraTipo;

		public override DireccionDeEstimulo direccionDeEstimuloEnumerableV2 => DireccionDeEstimulo.recibida;

		public override TipoDeEstimuloTactil tipoDeEstimuloEnumerableV2 => m_paraTipo;

		protected override bool CalculoEsDeTipoEnumerable(TipoDeEstimuloTactil enumerable, DireccionDeEstimulo direccion, CalculoDeEstimuloPorCariciasResultado calculo)
		{
			if (calculo.estimulo.tipoDeEstimuloTactil == enumerable)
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
