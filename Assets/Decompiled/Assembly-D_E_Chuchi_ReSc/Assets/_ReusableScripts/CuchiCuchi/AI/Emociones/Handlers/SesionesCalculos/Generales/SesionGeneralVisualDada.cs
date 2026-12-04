using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales
{
	public class SesionGeneralVisualDada : SessionGeneral<CalculoDeEstimuloPorVerPartesMasculinas<CalculoDeEstimuloVisualResultado>, CalculoDeEstimuloVisualResultado, SesionGeneralVisualDada, SesionGeneralVisualDada.Resultado, EstimuloVisual, TipoDeEstimuloVisual>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloVisual m_paraTipo;

		public override DireccionDeEstimulo direccionDeEstimuloEnumerableV2 => DireccionDeEstimulo.dada;

		public override TipoDeEstimuloVisual tipoDeEstimuloEnumerableV2 => m_paraTipo;

		protected override bool CalculoEsDeTipoEnumerable(TipoDeEstimuloVisual enumerable, DireccionDeEstimulo direccion, CalculoDeEstimuloVisualResultado calculo)
		{
			if (calculo.estimulo.tipoDeEstimuloVisual == enumerable)
			{
				return calculo.estimuloBasico.tipo == direccion;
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
