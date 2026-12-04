using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Generales
{
	public class SesionGeneralVisual : SessionGeneral<CalculoDeEmocionesPorSerVisto, CalculoDeEstimuloVisualResultado, SesionGeneralVisual, SesionGeneralVisual.Resultado, EstimuloVisual, TipoDeEstimuloVisual>, ISesionGeneralVisual, ICalculadorDeSessionDeTipoConResultado<CalculoDeEstimuloVisualResultado, EstimuloVisual, TipoDeEstimuloVisual, DireccionDeEstimulo>, ICalculadorDeSessionDeTipo<TipoDeEstimuloVisual, DireccionDeEstimulo>, ICalculadorDeSession, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeSessionConResultadoDeCalculosDeEstimulo<CalculoDeEstimuloVisualResultado, EstimuloVisual>, ICalculadorDeSessionConResultado<CalculoDeEstimuloVisualResultado, EstimuloVisual>, ICalculadorDeSessionDeCalculosDeEstimulo<EstimuloVisual>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloVisual m_paraTipo;

		public override DireccionDeEstimulo direccionDeEstimuloEnumerableV2 => DireccionDeEstimulo.recibida;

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
