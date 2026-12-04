using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public sealed class GeneracionPorCambioDeEmocion : CalculoDeEstimuloEnFrame<GeneracionPorCambioDeEmocion.Configuracion>
	{
		[Serializable]
		public class Configuracion
		{
			public float cambioPorCambio;

			[Header("Limites")]
			public bool usarLimites = true;

			[Range(0f, 100f)]
			public float limiteMinimo;

			[Range(0f, 100f)]
			public float limiteMaximo = 100f;
		}

		[SerializeField]
		private ReaccionHumana m_reaccionTarget;

		private Emocion m_emocionTarget;

		private float m_calculadoresEnFrameConvinado;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastChange;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.None;

		[Obsolete("", true)]
		public ICalculoDeEstimulo calculoMasFuerteBase => null;

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI => false;

		[Obsolete("", true)]
		public bool estimuloExisteEnFrame => false;

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_reaccionTarget == ReaccionHumana.None)
			{
				throw new InvalidOperationException();
			}
			m_emocionTarget = m_emocionesDeOwner.ObtenerEmocion(m_reaccionTarget);
			ICalculadorDeEstimuloOnCalculoCallback[] componentsInChildren = m_emocionTarget.GetComponentsInChildren<ICalculadorDeEstimuloOnCalculoCallback>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].generadoFrame += DisminucionPorAumento_calculadoTotalDeFrame;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			ICalculadorDeEstimuloOnCalculoCallback[] array = m_emocionTarget?.GetComponentsInChildren<ICalculadorDeEstimuloOnCalculoCallback>();
			if (array == null)
			{
				return;
			}
			foreach (ICalculadorDeEstimuloOnCalculoCallback calculadorDeEstimuloOnCalculoCallback in array)
			{
				if (calculadorDeEstimuloOnCalculoCallback != null)
				{
					calculadorDeEstimuloOnCalculoCallback.generadoFrame -= DisminucionPorAumento_calculadoTotalDeFrame;
				}
			}
		}

		private void DisminucionPorAumento_calculadoTotalDeFrame(float generadoNoLimitado, float generadoLimitado, ICalculadorDeEstimulo sender)
		{
			m_calculadoresEnFrameConvinado += generadoNoLimitado;
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return true;
		}

		protected sealed override void Updating(float deltaTime)
		{
		}

		protected sealed override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			try
			{
				float num = m_emocionTarget.valueChangedAmountMayorAZero * config.cambioPorCambio;
				float num2 = m_calculadoresEnFrameConvinado * config.cambioPorCambio;
				generadoNoLimitado = (generadoLimitado = (m_lastChange = num + num2));
				if (config.usarLimites)
				{
					float total = m_emocionTarget.value.total;
					if (total >= config.limiteMaximo || total <= config.limiteMinimo)
					{
						generadoLimitado = 0f;
					}
				}
			}
			finally
			{
				m_calculadoresEnFrameConvinado = 0f;
			}
		}
	}
}
