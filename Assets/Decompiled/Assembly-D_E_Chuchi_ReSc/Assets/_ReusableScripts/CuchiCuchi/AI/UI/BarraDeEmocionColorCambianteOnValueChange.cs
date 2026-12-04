using System;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	[RequireComponent(typeof(Image))]
	public class BarraDeEmocionColorCambianteOnValueChange : BarraDeEmocion
	{
		public enum ValueChangeTipe
		{
			total,
			valorNoLimitado
		}

		public ValueChangeTipe valueChangeTipe;

		public Color colorAlteradoPositivamente;

		public Color colorAlteradoNegativamente;

		public float velocidad = 60f;

		public float duracion = 3f;

		public bool forceAlterarPositivamente;

		public bool forceAlterarNegativamente;

		[ReadOnlyUI]
		[SerializeField]
		private Color m_defaultColor;

		[ReadOnlyUI]
		[SerializeField]
		private Color m_currentTarget;

		[ReadOnlyUI]
		[SerializeField]
		private int m_targetColor;

		private CoolDown m_duracionDeAlteracion = new CoolDown();

		[SerializeField]
		private Image m_upIcon;

		[SerializeField]
		private Image m_downIcon;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_defaultColor = m_Image.color;
			m_currentTarget = m_defaultColor;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_upIcon)
			{
				m_upIcon.enabled = false;
			}
			if ((bool)m_downIcon)
			{
				m_downIcon.enabled = false;
			}
		}

		protected override void LateUpdate()
		{
			base.LateUpdate();
			if (m_emo == null)
			{
				if ((bool)m_upIcon)
				{
					m_upIcon.enabled = false;
				}
				if ((bool)m_downIcon)
				{
					m_downIcon.enabled = false;
				}
				return;
			}
			float num = valueChangeTipe switch
			{
				ValueChangeTipe.total => m_emo.valueChangedAmount, 
				ValueChangeTipe.valorNoLimitado => m_emo.clampedValorChangedAmount, 
				_ => throw new ArgumentOutOfRangeException(valueChangeTipe.ToString()), 
			};
			if (forceAlterarPositivamente || num > 0f)
			{
				m_targetColor = 1;
				m_duracionDeAlteracion.ApplyNext(duracion);
			}
			else if (forceAlterarNegativamente || (num < 0f && m_emo.value.value < 100f))
			{
				m_targetColor = -1;
				m_duracionDeAlteracion.ApplyNext(duracion);
			}
			if (!m_duracionDeAlteracion.isOn)
			{
				if ((bool)m_upIcon)
				{
					m_upIcon.enabled = false;
				}
				if ((bool)m_downIcon)
				{
					m_downIcon.enabled = false;
				}
				m_targetColor = 0;
			}
			Color color = m_Image.color;
			if (m_duracionDeAlteracion.isOn && m_targetColor > 0)
			{
				if ((bool)m_upIcon)
				{
					m_upIcon.enabled = true;
				}
				if ((bool)m_downIcon)
				{
					m_downIcon.enabled = false;
				}
				if (color == m_defaultColor)
				{
					m_currentTarget = colorAlteradoPositivamente;
				}
				else
				{
					m_currentTarget = m_defaultColor;
				}
			}
			else if (m_duracionDeAlteracion.isOn && m_targetColor < 0)
			{
				if ((bool)m_downIcon)
				{
					m_downIcon.enabled = true;
				}
				if ((bool)m_upIcon)
				{
					m_upIcon.enabled = false;
				}
				if (color == m_defaultColor)
				{
					m_currentTarget = colorAlteradoNegativamente;
				}
				else
				{
					m_currentTarget = m_defaultColor;
				}
			}
			else
			{
				m_currentTarget = m_defaultColor;
			}
			if (!(color == m_currentTarget))
			{
				Color color2 = color;
				float maxDelta = velocidad * Time.deltaTime;
				color2.a = Mathf.MoveTowards(color2.a, m_currentTarget.a, maxDelta);
				color2.b = Mathf.MoveTowards(color2.b, m_currentTarget.b, maxDelta);
				color2.g = Mathf.MoveTowards(color2.g, m_currentTarget.g, maxDelta);
				color2.r = Mathf.MoveTowards(color2.r, m_currentTarget.r, maxDelta);
				m_Image.color = color2;
			}
		}
	}
}
