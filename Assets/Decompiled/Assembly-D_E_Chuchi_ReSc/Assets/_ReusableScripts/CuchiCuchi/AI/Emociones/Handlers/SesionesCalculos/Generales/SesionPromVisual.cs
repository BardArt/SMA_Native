using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales
{
	public class SesionPromVisual : SessionGeneralProm<FearPorDesHielo, SesionPromVisual, SesionPromVisual.Resultado, TipoDeEstimuloVisual>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloVisual m_paraTipo;

		[SerializeField]
		private DireccionDeEstimulo m_direccion;

		public override DireccionDeEstimulo direccionDeEstimulo => m_direccion;

		public override TipoDeEstimuloVisual tipoDeEstimuloSegundario => m_paraTipo;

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
			return calculo is ICalculoDeEstimuloVisual;
		}

		protected override bool CalculoEsDeTipoEnumerable(TipoDeEstimuloVisual tipoDeEstimuloSegundario, ICalculoDeEstimulo calculo)
		{
			return (calculo as ICalculoDeEstimuloVisual).estimulo.tipoDeEstimuloVisual == tipoDeEstimuloSegundario;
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
