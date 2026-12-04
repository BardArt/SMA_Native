using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public class ResistenciaDeAlivioSegunBribery : CalculoDeEstimuloEnFrame<ResistenciaDeAlivioSegunBribery.Configuracion>
	{
		[Serializable]
		public class Configuracion
		{
			public float resistenciaDefectoMod = 0.1f;
		}

		private Dolor m_dolor;

		private Alivio m_alivio;

		private ConsentCorrupted m_ConsentForzado;

		[SerializeReference]
		private ModificadorDeFloat m_alivioDisMod;

		[SerializeReference]
		private ModificadorDeFloat m_alivioDisNextMod;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastAlivioMod;

		private bool m_existeEstimulo;

		private bool m_existeEstimuloForzado;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.None;

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI => false;

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentCorrupted", "m_ConsentCorrupted null reference.");
			}
			m_dolor = m_emocionesDeOwner.dolor;
			ICalculadorDeEstimuloOnCalculoCallback[] componentsInChildren = m_dolor.GetComponentsInChildren<ICalculadorDeEstimuloOnCalculoCallback>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] is ICalculadorDeEstimuloConCalculos)
				{
					componentsInChildren[i].generadoFrame += CambioDeDolor_calculadoTotalDeFrame;
				}
			}
			m_alivio = (Alivio)base.emo;
			m_alivioDisMod = m_alivio.multiplicadorDeDisminucion.ObtenerModificadorNotNull(this);
			m_alivioDisNextMod = m_alivio.multiplicadorDeDisminucionNext.ObtenerModificadorNotNull(this);
			m_alivio.afterUpdate += M_alivio_afterUpdate;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_lastAlivioMod = 1f;
			if (m_alivioDisMod != null)
			{
				m_alivioDisMod.valor.valor = 1f;
			}
			if (m_alivioDisNextMod != null)
			{
				m_alivioDisNextMod.valor.valor = 1f;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			ICalculadorDeEstimuloOnCalculoCallback[] array = m_dolor?.GetComponentsInChildren<ICalculadorDeEstimuloOnCalculoCallback>();
			if (array == null)
			{
				return;
			}
			foreach (ICalculadorDeEstimuloOnCalculoCallback calculadorDeEstimuloOnCalculoCallback in array)
			{
				if (calculadorDeEstimuloOnCalculoCallback != null)
				{
					calculadorDeEstimuloOnCalculoCallback.generadoFrame -= CambioDeDolor_calculadoTotalDeFrame;
				}
			}
		}

		private void CambioDeDolor_calculadoTotalDeFrame(float generadoNoLimitado, float generadoLimitado, ICalculadorDeEstimulo sender)
		{
			if (generadoNoLimitado > 0f)
			{
				ICalculadorDeEstimuloConCalculos calculadorDeEstimuloConCalculos = (ICalculadorDeEstimuloConCalculos)sender;
				if (calculadorDeEstimuloConCalculos.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil > 0)
				{
					ICalculoDeEstimulo calculoConEstimulosEnFrameMasFuerteAMasDebilBase = calculadorDeEstimuloConCalculos.GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(0);
					m_existeEstimuloForzado = m_existeEstimuloForzado || m_ConsentForzado.EsCorrupted(calculoConEstimulosEnFrameMasFuerteAMasDebilBase);
					m_existeEstimulo = true;
				}
			}
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Alivio;
		}

		protected sealed override void Updating(float deltaTime)
		{
		}

		protected sealed override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			if (m_existeEstimulo)
			{
				m_lastAlivioMod = config.resistenciaDefectoMod;
				if (m_existeEstimuloForzado)
				{
					m_alivioDisMod.valor.valor = m_lastAlivioMod;
					m_alivioDisNextMod.valor.valor = m_lastAlivioMod;
				}
			}
		}

		private void M_alivio_afterUpdate(Emocion obj)
		{
			m_existeEstimulo = false;
			m_existeEstimuloForzado = false;
			m_alivioDisMod.valor.valor = 1f;
			m_alivioDisNextMod.valor.valor = 1f;
		}
	}
}
