using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public sealed class DisminucionPorAumentoDeRageODolor : CalculoDeEstimuloEnFrame<DisminucionPorAumentoDeRageODolor.Configuracion>
	{
		[Serializable]
		public class Configuracion
		{
			public float disminucionPorDolor = 0.15f;

			public float disminucionPorRage = 0.25f;
		}

		private Rage m_rage;

		private Dolor m_dolor;

		[ReadOnlyUI]
		[SerializeField]
		private float m_calculadoresEnFrameConvinado_Rage;

		[ReadOnlyUI]
		[SerializeField]
		private float m_calculadoresEnFrameConvinado_Dolor;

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
			m_rage = m_emocionesDeOwner.rage;
			m_dolor = m_emocionesDeOwner.dolor;
			ICalculadorDeEstimuloOnCalculoCallback[] componentsInChildren = m_rage.GetComponentsInChildren<ICalculadorDeEstimuloOnCalculoCallback>();
			ICalculadorDeEstimuloOnCalculoCallback[] componentsInChildren2 = m_dolor.GetComponentsInChildren<ICalculadorDeEstimuloOnCalculoCallback>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].generadoFrame += DisminucionPorAumentoDeRage_calculadoTotalDeFrame;
			}
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].generadoFrame += DisminucionPorAumentoDeDolor_calculadoTotalDeFrame;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			ICalculadorDeEstimuloOnCalculoCallback[] array = m_rage?.GetComponentsInChildren<ICalculadorDeEstimuloOnCalculoCallback>();
			ICalculadorDeEstimuloOnCalculoCallback[] array2 = m_dolor?.GetComponentsInChildren<ICalculadorDeEstimuloOnCalculoCallback>();
			if (array != null)
			{
				foreach (ICalculadorDeEstimuloOnCalculoCallback calculadorDeEstimuloOnCalculoCallback in array)
				{
					if (calculadorDeEstimuloOnCalculoCallback != null)
					{
						calculadorDeEstimuloOnCalculoCallback.generadoFrame -= DisminucionPorAumentoDeRage_calculadoTotalDeFrame;
					}
				}
			}
			if (array2 == null)
			{
				return;
			}
			foreach (ICalculadorDeEstimuloOnCalculoCallback calculadorDeEstimuloOnCalculoCallback2 in array2)
			{
				if (calculadorDeEstimuloOnCalculoCallback2 != null)
				{
					calculadorDeEstimuloOnCalculoCallback2.generadoFrame -= DisminucionPorAumentoDeDolor_calculadoTotalDeFrame;
				}
			}
		}

		private void DisminucionPorAumentoDeRage_calculadoTotalDeFrame(float generadoNoLimitado, float generadoLimitado, ICalculadorDeEstimulo sender)
		{
			m_calculadoresEnFrameConvinado_Rage += generadoNoLimitado;
		}

		private void DisminucionPorAumentoDeDolor_calculadoTotalDeFrame(float generadoNoLimitado, float generadoLimitado, ICalculadorDeEstimulo sender)
		{
			m_calculadoresEnFrameConvinado_Dolor += generadoNoLimitado;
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
				if (!(base.emo.value.total <= 0f))
				{
					float a = m_emocionesDeOwner.dolor.valueChangedAmountMayorAZero * config.disminucionPorDolor + m_emocionesDeOwner.rage.valueChangedAmountMayorAZero * config.disminucionPorRage;
					float b = m_calculadoresEnFrameConvinado_Dolor * config.disminucionPorDolor + m_calculadoresEnFrameConvinado_Rage * config.disminucionPorRage;
					generadoNoLimitado = (generadoLimitado = 0f - Mathf.Max(a, b));
				}
			}
			finally
			{
				m_calculadoresEnFrameConvinado_Rage = (m_calculadoresEnFrameConvinado_Dolor = 0f);
			}
		}
	}
}
