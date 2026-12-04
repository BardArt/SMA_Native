using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using TValleCustomClases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores.Abstracts
{
	public abstract class CalculadorDeCambioDeEmocionPorEstimulo : CustomMonobehaviour
	{
		public delegate void CalculadoHandler(float generadoNoLimitado, float generadoLimitado, CalculadorDeCambioDeEmocionPorEstimulo sender);

		[Serializable]
		public class CambioConfig
		{
			public float cooldown;

			public float cambiarValorDeEmocionDespuesDeTiempo;

			public float cambiarValorDeEmocionDespuesDeTiempoResetMod = 0.25f;
		}

		private CoolDown m_CoolDown = new CoolDown();

		private Emocion m_Emo;

		private CambioConfig m_CambioConfig = new CambioConfig();

		private float? tiempoDeComienzo;

		private float? tiempoDeTermiando;

		public Emocion emo => m_Emo;

		public abstract bool cambiosExisteEnFrame { get; }

		public event CalculadoHandler calculadoTotalDeFrame;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_Emo == null)
			{
				m_Emo = GetComponentInParent<Emocion>();
			}
			if (m_Emo == null)
			{
				throw new ArgumentNullException("m_Emo", "m_Emo null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Emo.updatingValue += Emo_updatingValue;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Emo.updatingValue -= Emo_updatingValue;
		}

		private void Emo_updatingValue(Emocion.EventValueData obj)
		{
			try
			{
				if (!base.isActiveAndEnabled || m_CoolDown.isOn)
				{
					return;
				}
			}
			finally
			{
				Updating(Time.deltaTime);
			}
			float generadoNoLimitado = 0f;
			float generadoLimitado = 0f;
			DoUpdate(ref generadoNoLimitado, ref generadoLimitado, Time.deltaTime);
			float num = generadoLimitado;
			obj.Add(num);
			if (num != 0f)
			{
				if (!tiempoDeComienzo.HasValue)
				{
					tiempoDeComienzo = Time.time;
				}
				if (Time.time - tiempoDeComienzo.Value >= m_CambioConfig.cambiarValorDeEmocionDespuesDeTiempo)
				{
					m_CoolDown.ApplyNext(GetNextCoolDown());
				}
				else
				{
					obj.Add(0f - num);
					num = 0f;
				}
				tiempoDeTermiando = null;
			}
			else
			{
				if (!tiempoDeTermiando.HasValue)
				{
					tiempoDeTermiando = Time.time;
				}
				if (Time.time - tiempoDeTermiando.Value >= m_CambioConfig.cambiarValorDeEmocionDespuesDeTiempo * m_CambioConfig.cambiarValorDeEmocionDespuesDeTiempoResetMod)
				{
					tiempoDeComienzo = null;
				}
			}
			this.calculadoTotalDeFrame?.Invoke(generadoNoLimitado, generadoLimitado, this);
		}

		protected virtual float GetNextCoolDown()
		{
			return m_CambioConfig.cooldown;
		}

		protected abstract void Updating(float deltaTime);

		protected abstract void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, float deltaTime);
	}
}
