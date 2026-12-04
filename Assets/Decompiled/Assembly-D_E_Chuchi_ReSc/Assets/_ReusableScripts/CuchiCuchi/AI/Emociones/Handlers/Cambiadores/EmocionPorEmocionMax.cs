using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Buffers;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores
{
	public abstract class EmocionPorEmocionMax : CustomMonobehaviour, IBufferDeMaxValueListiner
	{
		[Serializable]
		public class Config
		{
			public float coolDownTime = 1f;

			public float aumento;

			public float aumentoVelocidad = 10f;

			public float modAumentoTemporal = 10f;

			public float tiempoParaReducirAumentoTemporalAprox = 15f;

			public float tiempoParaReducirAumentoTemporalOutPower = 3f;
		}

		public Config config = new Config();

		private CoolDown m_CoolDown = new CoolDown();

		[ReadOnlyUI]
		[SerializeField]
		private float m_targetAddingValue;

		[ReadOnlyUI]
		[SerializeField]
		private float m_addingValue;

		[SerializeField]
		private ModificadorDeFloat m_addingValueTemporal;

		[SerializeField]
		[ReadOnlyUI]
		private float m_reduciendoDesde;

		private BufferDeMaxEmocion m_buffer;

		protected abstract Emocion atMax { get; }

		protected abstract Emocion target { get; }

		protected abstract float aumentoMod { get; }

		protected abstract float aumentoTemporalMod { get; }

		protected abstract float tiempoParaReducirAumentoTemporalAproxMod { get; }

		protected override void AwakeUnityEvent()
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			SetManualStart();
			if (target.isStared)
			{
				ManualStart();
			}
			else
			{
				target.stared += Target_stared;
			}
		}

		private void Target_stared(object sender)
		{
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			if (atMax == null)
			{
				throw new ArgumentNullException("atMax", "atMax null reference.");
			}
			m_buffer = atMax.GetComponent<BufferDeMaxEmocion>();
			if (m_buffer == null)
			{
				throw new ArgumentNullException("m_buffer", "m_buffer null reference.");
			}
			m_buffer.Add(this);
			target.beforeUpdate += Target_updating;
			m_addingValueTemporal = target.sumadorDeValor.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			if (m_buffer != null)
			{
				m_buffer.Remove(this);
			}
			if (target != null)
			{
				target.beforeUpdate -= Target_updating;
			}
			m_addingValueTemporal?.TryRemoverDeOwner();
		}

		private void Target_updating(Emocion obj)
		{
			LerpAdding();
			LerpTemporalAddingToZero();
		}

		private void LerpAdding()
		{
			if (m_addingValue >= m_targetAddingValue)
			{
				m_addingValue = 0f;
				m_targetAddingValue = 0f;
			}
			else
			{
				float num = Mathf.MoveTowards(m_addingValue, m_targetAddingValue, Time.deltaTime * config.aumentoVelocidad);
				target.ChangeValueNextUpdateModified(num - m_addingValue);
				m_addingValue = num;
			}
		}

		private void LerpTemporalAddingToZero()
		{
			float valor = m_addingValueTemporal.valor.valor;
			if (valor != 0f)
			{
				if (valor < 0f)
				{
					valor = 0f;
					return;
				}
				float num = config.tiempoParaReducirAumentoTemporalAprox * tiempoParaReducirAumentoTemporalAproxMod;
				num *= 0.19f;
				num = ((num <= 0f) ? 1E-07f : num);
				float x = Mathf.InverseLerp(0f, m_reduciendoDesde, valor);
				x = x.OutPow(config.tiempoParaReducirAumentoTemporalOutPower);
				x = Mathf.Lerp(1f, 0.1f, x);
				m_addingValueTemporal.valor.valor = Mathf.MoveTowards(valor, 0f, m_reduciendoDesde * x * (Time.deltaTime / num));
			}
		}

		[Obsolete("usar buffer", true)]
		private void AtMax_onMaxValue(Emocion obj)
		{
		}

		void IBufferDeMaxValueListiner.OnEnqueue()
		{
		}

		bool IBufferDeMaxValueListiner.OnMaxValue()
		{
			if (m_CoolDown.isOn)
			{
				return false;
			}
			m_CoolDown.ApplyNext(config.coolDownTime);
			m_addingValue = 0f;
			float num = config.aumento * aumentoMod;
			m_targetAddingValue += num;
			float valor = num * config.modAumentoTemporal * aumentoTemporalMod;
			m_reduciendoDesde = (m_addingValueTemporal.valor.valor = valor);
			return true;
		}

		string IBufferDeMaxValueListiner.name => base.name;
	}
}
