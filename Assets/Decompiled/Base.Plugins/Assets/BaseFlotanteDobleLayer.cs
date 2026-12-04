using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public abstract class BaseFlotanteDobleLayer : BaseFlotanteSingleLayer
	{
		[SerializeField]
		protected float m_base2;

		[ReadOnlyUI]
		[SerializeField]
		protected float m_lastValorCalculado2;

		[NonSerialized]
		private bool m_initiated2;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initial2;

		public float base2 => m_base2;

		public float valorCalculado2
		{
			get
			{
				float num = m_base2;
				if (m_promediable.Count > 0)
				{
					num = m_promediable.PromediarConValor(num);
				}
				float num2 = 1f;
				if (m_modificable.Count > 0)
				{
					num2 = m_modificable.ModificarValor(num2);
				}
				m_lastValorCalculado2 = num * num2;
				if (m_minValorable.Count > 0)
				{
					m_lastValorCalculado2 = m_minValorable.MaximoValorIncluyendo(m_lastValorCalculado2);
				}
				m_lastValorCalculado2 = Clamp(m_lastValorCalculado2);
				return m_lastValorCalculado2;
			}
		}

		public float lastValor2 => m_lastValorCalculado2;

		public float weight2
		{
			get
			{
				if (base2 == 0f || !m_initiated2)
				{
					Debug.LogError("No se puede usar weight2 si la base2 es zero o nunca fue iniciada");
					return 0f;
				}
				return lastValor2 / base2;
			}
		}

		public float initial2 => m_initial2;

		protected abstract void LoadBase2(float val);

		public override void InitBaseTodas(float val)
		{
			InitBase(val, val);
		}

		public override float PromedioDeTodosLosLastValores()
		{
			float num = base.PromedioDeTodosLosLastValores();
			return (m_lastValorCalculado2 + num) / 2f;
		}

		public override float MayorDeTodosLosLastValores()
		{
			return Mathf.Max(base.PromedioDeTodosLosLastValores(), m_lastValorCalculado2);
		}

		public void InitBase(float val, float val2)
		{
			InitBase(val);
			InitBase2(val2);
		}

		public void InitBase2(float val2)
		{
			if (m_initiated2)
			{
				Debug.LogError("No se puede iniciar un valor mas de una vez");
				return;
			}
			m_initial2 = val2;
			m_initiated2 = true;
			LoadBase2(val2);
		}
	}
}
