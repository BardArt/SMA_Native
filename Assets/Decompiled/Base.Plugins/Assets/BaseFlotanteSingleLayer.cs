using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public abstract class BaseFlotanteSingleLayer : BaseFlotante
	{
		[SerializeField]
		protected float m_base;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastValorCalculadoV2;

		private UpdateAutoId m_lastValorCalculadoID;

		[NonSerialized]
		private bool m_initiated;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initial;

		[Obsolete]
		public float valorMidifcado => Clamp(m_modificable.ModificarValor(m_base));

		[Obsolete]
		public float valorPromediado => Clamp(m_modificable.PromediarConValor(m_base));

		[Obsolete("", true)]
		public float baseMidifcada => Clamp(m_modificable.ModificarValor(m_base));

		[Obsolete("", true)]
		public float basePromediada => Clamp(m_modificable.PromediarConValor(m_base));

		[Obsolete("", true)]
		public float promediadoOrBase
		{
			get
			{
				if (m_modificable.Count == 0)
				{
					return m_base;
				}
				return Clamp(m_modificable.PromediarSinValor());
			}
		}

		public float valorCalculadoFast
		{
			get
			{
				if (m_lastValorCalculadoID.IsCurrent())
				{
					return m_lastValorCalculadoV2;
				}
				return valorCalculado;
			}
		}

		public float valorCalculado
		{
			get
			{
				float num = m_base;
				if (m_adicionable.Count > 0)
				{
					num = m_adicionable.AdicinarValorIncluyendo(num);
				}
				if (m_promediable.Count > 0)
				{
					num = m_promediable.PromediarConValor(num);
				}
				float num2 = 1f;
				if (m_modificable.Count > 0)
				{
					num2 = m_modificable.ModificarValor(num2);
				}
				float valor = num * num2;
				if (m_minValorable.Count > 0)
				{
					valor = m_minValorable.MaximoValorIncluyendo(valor);
				}
				if (m_maxValorable.Count > 0)
				{
					valor = m_maxValorable.MinimoValorIncluyendo(valor);
				}
				valor = Clamp(valor);
				SetLastValorCalculado(valor);
				return valor;
			}
		}

		public float valorCalculadoSinModificaciones
		{
			get
			{
				float valor = m_base;
				valor = Clamp(valor);
				SetLastValorCalculado(valor);
				return valor;
			}
		}

		public float lastValor => m_lastValorCalculadoV2;

		public float @base => m_base;

		public float weight
		{
			get
			{
				if (@base == 0f || !m_initiated)
				{
					Debug.LogError("No se puede usar weight si la base es zero o nunca fue iniciada");
					return 0f;
				}
				return lastValor / @base;
			}
		}

		public float initial => m_initial;

		public bool initiated => m_initiated;

		protected void SetLastValorCalculado(float lastValorCalculado)
		{
			m_lastValorCalculadoV2 = lastValorCalculado;
			m_lastValorCalculadoID = UpdateAutoId.current;
		}

		protected abstract void LoadBase(float val);

		public override void InitBaseTodas(float val)
		{
			InitBase(val);
		}

		public override float PromedioDeTodosLosLastValores()
		{
			return m_lastValorCalculadoV2;
		}

		public override float MayorDeTodosLosLastValores()
		{
			return m_lastValorCalculadoV2;
		}

		public void InitBase(float val)
		{
			if (m_initiated)
			{
				Debug.LogError("No se puede iniciar un valor mas de una vez");
				return;
			}
			m_initial = val;
			m_initiated = true;
			LoadBase(val);
		}

		public void ForceNewValue(float val, bool normalizar)
		{
			if (!m_initiated)
			{
				InitBase(val);
			}
			if (normalizar)
			{
				LoadBase(Mathf.Lerp(Range.minValue, Range.maxValue, val));
			}
			else
			{
				LoadBase(val);
			}
		}
	}
}
