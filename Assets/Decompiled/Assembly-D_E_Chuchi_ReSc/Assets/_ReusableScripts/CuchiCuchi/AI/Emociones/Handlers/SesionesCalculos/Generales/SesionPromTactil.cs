using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales
{
	public class SesionPromTactil : SessionGeneralProm<FearPorDesHielo, SesionPromTactil, SesionPromTactil.Resultado, TipoDeEstimuloTactil>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloTactil m_paraTipo;

		public override TipoDeEstimuloTactil tipoDeEstimuloSegundario => m_paraTipo;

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
			return calculo is ICalculoDeEstimuloTactil;
		}

		protected override bool CalculoEsDeTipoEnumerable(TipoDeEstimuloTactil tipoDeEstimuloSegundario, ICalculoDeEstimulo calculo)
		{
			return (calculo as ICalculoDeEstimuloTactil).estimulo.tipoDeEstimuloTactil == tipoDeEstimuloSegundario;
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
