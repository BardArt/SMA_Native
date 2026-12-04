using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales
{
	public class SesionPromCoital : SessionGeneralProm<FearPorDesHielo, SesionPromCoital, SesionPromCoital.Resultado, TipoDeEstimuloCoital>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloCoital m_paraTipo;

		public override TipoDeEstimuloCoital tipoDeEstimuloSegundario => m_paraTipo;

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
			return calculo is ICalculoDeEstimuloCoitalHole;
		}

		protected override bool CalculoEsDeTipoEnumerable(TipoDeEstimuloCoital tipoDeEstimuloSegundario, ICalculoDeEstimulo calculo)
		{
			return (calculo as ICalculoDeEstimuloCoitalHole).estimulo.tipoDeEstimuloCoital == tipoDeEstimuloSegundario;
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
