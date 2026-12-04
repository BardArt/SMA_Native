using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public sealed class SesionGeneralTactil : SessionGeneral<CalculoDeEstimuloPorTactilesRecibidos, CalculoDeEstimuloPorCariciasResultado, SesionGeneralTactil, SesionGeneralTactil.Resultado, EstimuloTactil, TipoDeEstimuloTactil>, ISesionGeneralTactil, ICalculadorDeSessionDeTipoConResultado<CalculoDeEstimuloPorCariciasResultado, EstimuloTactil, TipoDeEstimuloTactil, DireccionDeEstimulo>, ICalculadorDeSessionDeTipo<TipoDeEstimuloTactil, DireccionDeEstimulo>, ICalculadorDeSession, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeSessionConResultadoDeCalculosDeEstimulo<CalculoDeEstimuloPorCariciasResultado, EstimuloTactil>, ICalculadorDeSessionConResultado<CalculoDeEstimuloPorCariciasResultado, EstimuloTactil>, ICalculadorDeSessionDeCalculosDeEstimulo<EstimuloTactil>
	{
		[Serializable]
		public class Resultado : ResultadoDeSession
		{
		}

		[SerializeField]
		private TipoDeEstimuloTactil m_paraTipo;

		[SerializeField]
		private DireccionDeEstimulo m_paraDireccion;

		public override DireccionDeEstimulo direccionDeEstimuloEnumerableV2 => m_paraDireccion;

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
