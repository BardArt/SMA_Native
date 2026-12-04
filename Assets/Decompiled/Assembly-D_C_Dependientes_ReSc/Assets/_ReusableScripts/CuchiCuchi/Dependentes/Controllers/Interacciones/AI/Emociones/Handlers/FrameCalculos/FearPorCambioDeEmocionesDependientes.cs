using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.FrameCalculos
{
	[Obsolete("fear es igual q rage", true)]
	[RequireComponent(typeof(FearPorCambioDeEmociones))]
	public class FearPorCambioDeEmocionesDependientes : CalculoDeEstimuloEnFrame<FearPorCambioDeEmociones.Configuracion>
	{
		private DesHielo m_DesHielo;

		private Fear m_fear;

		private ConsentCorrupted m_ConsentForzado;

		private FearPorCambioDeEmociones m_FearPorCambioDeEmociones;

		private List<ICalculadorDeEstimuloDeCambioDePose> m_calculadoresCambioDePose;

		private List<ICalculadorDeEstimuloDeMovimientoDeBones> m_calculadoresMovimientoDeBone;

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresCambioDePoseDEbug;

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresMovimientoDeBoneDEbug;

		private Dictionary<ICalculadorDeEstimulo, ICalculoDeEstimulo> m_resultadosSegunCalculadores = new Dictionary<ICalculadorDeEstimulo, ICalculoDeEstimulo>();

		private List<(ICalculoDeEstimulo, float)> m_resultados = new List<(ICalculoDeEstimulo, float)>();

		private ICalculoDeEstimulo m_masFuerte;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.None;

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI => true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FearPorCambioDeEmociones = GetComponent<FearPorCambioDeEmociones>();
			m_DesHielo = this.GetComponentEnRoot<DesHielo>();
			m_fear = this.GetComponentEnRoot<Fear>();
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_DesHielo == null)
			{
				throw new ArgumentNullException("m_DesHielo", "m_DesHielo null reference.");
			}
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
			}
			if (m_fear == null)
			{
				throw new ArgumentNullException("m_fear", "m_fear null reference.");
			}
			FearPorCambioDeEmociones.LoadLista(ref m_calculadoresCambioDePose, m_emocionesDeOwner, ref m_calculadoresCambioDePoseDEbug);
			FearPorCambioDeEmociones.LoadLista(ref m_calculadoresMovimientoDeBone, m_emocionesDeOwner, ref m_calculadoresMovimientoDeBoneDEbug);
			foreach (ICalculadorDeEstimuloDeCambioDePose item in m_calculadoresCambioDePose)
			{
				if (item.TryInstantiateCalculo(out var calculo) && calculo is ICopiableA && calculo != null && calculo != null)
				{
					m_resultadosSegunCalculadores.Add(item, calculo);
					calculo.Clear();
				}
			}
			foreach (ICalculadorDeEstimuloDeMovimientoDeBones item2 in m_calculadoresMovimientoDeBone)
			{
				if (item2.TryInstantiateCalculo(out var calculo2) && calculo2 is ICopiableA && calculo2 != null && calculo2 != null)
				{
					m_resultadosSegunCalculadores.Add(item2, calculo2);
					calculo2.Clear();
				}
			}
			config = m_FearPorCambioDeEmociones.config;
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Fear;
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override void Updating(float deltaTime)
		{
		}

		protected override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			for (int i = 0; i < m_resultados.Count; i++)
			{
				(m_resultados[i].Item1 as IClearable)?.Clear();
			}
			m_resultados.Clear();
			m_masFuerte = null;
			float generadoNoLimitadoNested = 0f;
			float generadoLimitadoNested = 0f;
			FearPorCambioDeEmociones.ProcesarCalculadores<ICalculadorDeEstimuloDeCambioDePose, ICalculoDeEstimuloPorCambioDePose, EstimuloPorCambiarPose>(m_calculadoresCambioDePose, m_ConsentForzado, m_DesHielo, m_FearPorCambioDeEmociones.config, m_resultadosSegunCalculadores, m_fear, m_resultados, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			FearPorCambioDeEmociones.ProcesarCalculadores<ICalculadorDeEstimuloDeMovimientoDeBones, ICalculoDeEstimuloPorMovimientoDeBones, EstimuloPorManipulacionDeBone>(m_calculadoresMovimientoDeBone, m_ConsentForzado, m_DesHielo, m_FearPorCambioDeEmociones.config, m_resultadosSegunCalculadores, m_fear, m_resultados, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			if (m_fear.value.total >= 100f)
			{
				generadoLimitadoNested = 0f;
			}
			generadoNoLimitado = generadoNoLimitadoNested;
			generadoLimitado = generadoLimitadoNested;
			float num = 0f;
			ICalculoDeEstimulo calculoDeEstimulo = null;
			for (int j = 0; j < m_resultados.Count; j++)
			{
				(ICalculoDeEstimulo, float) tuple = m_resultados[j];
				float item = tuple.Item2;
				if (item > num)
				{
					calculoDeEstimulo = tuple.Item1;
					num = item;
				}
			}
			if (num > 0f && calculoDeEstimulo != null)
			{
				m_masFuerte = calculoDeEstimulo;
			}
		}
	}
}
