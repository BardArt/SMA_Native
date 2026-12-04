using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales
{
	public class SesionGeneralCoital : SessionGeneral<CalculoDeEstimuloPorPenetracionRecibida, CalculoDeEstimuloPorPenetracionHoleResultado, SesionGeneralCoital, SesionGeneralCoital.Resultado, EstimuloPenetrante, TipoDeEstimuloCoital>, ISesionGeneralCoital, ICalculadorDeSessionDeTipoConResultado<CalculoDeEstimuloPorPenetracionHoleResultado, EstimuloPenetrante, TipoDeEstimuloCoital, DireccionDeEstimulo>, ICalculadorDeSessionDeTipo<TipoDeEstimuloCoital, DireccionDeEstimulo>, ICalculadorDeSession, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeSessionConResultadoDeCalculosDeEstimulo<CalculoDeEstimuloPorPenetracionHoleResultado, EstimuloPenetrante>, ICalculadorDeSessionConResultado<CalculoDeEstimuloPorPenetracionHoleResultado, EstimuloPenetrante>, ICalculadorDeSessionDeCalculosDeEstimulo<EstimuloPenetrante>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloCoital m_paraTipo;

		[SerializeField]
		private DireccionDeEstimulo m_paraDireccion;

		public override TipoDeEstimuloCoital tipoDeEstimuloEnumerableV2 => m_paraTipo;

		public override DireccionDeEstimulo direccionDeEstimuloEnumerableV2 => m_paraDireccion;

		protected override bool CalculoEsDeTipoEnumerable(TipoDeEstimuloCoital enumerable, DireccionDeEstimulo direccion, CalculoDeEstimuloPorPenetracionHoleResultado calculo)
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

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
