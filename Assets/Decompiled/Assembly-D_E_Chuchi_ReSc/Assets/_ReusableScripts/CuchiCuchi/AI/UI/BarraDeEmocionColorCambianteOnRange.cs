using TValleCustomClases;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	[RequireComponent(typeof(Image))]
	public sealed class BarraDeEmocionColorCambianteOnRange : BarraDeEmocion
	{
		public Color maxColor;

		[Range(0f, 100f)]
		public float min = 100f;

		[Range(0f, 100f)]
		public float max = 100f;

		public float velocidad = 60f;

		public bool forceChange;

		public float duracion = 3f;

		[ReadOnlyUI]
		[SerializeField]
		private Color m_defaultColor;

		[ReadOnlyUI]
		[SerializeField]
		private Color m_currentTarget;

		public bool forceAlterarPositivamente;

		public bool forceAlterarNegativamente;

		public float valueChagedThresholdPerSecond = 0.5f;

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
			Color color = m_Image.color;
			float total = m_emo.value.total;
			if (forceChange || (total >= min && total <= max))
			{
				if (color == m_defaultColor)
				{
					m_currentTarget = maxColor;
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
			bool flag = m_emo.valueChangedAmount > 0f;
			bool flag2 = m_emo.valueChangedAmount < 0f;
			if ((flag || flag2) && Mathf.Abs(m_emo.valueChangedAmount) / Mathf.Clamp(Time.deltaTime, 1E-07f, float.MaxValue) < valueChagedThresholdPerSecond)
			{
				flag2 = (flag = false);
			}
			if (forceAlterarPositivamente || flag)
			{
				m_duracionDeAlteracion.ApplyNext(duracion);
			}
			else if (forceAlterarNegativamente || flag2)
			{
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
			}
			if (m_duracionDeAlteracion.isOn && flag)
			{
				if ((bool)m_upIcon)
				{
					m_upIcon.enabled = true;
				}
				if ((bool)m_downIcon)
				{
					m_downIcon.enabled = false;
				}
			}
			else if (m_duracionDeAlteracion.isOn && flag2)
			{
				if ((bool)m_downIcon)
				{
					m_downIcon.enabled = true;
				}
				if ((bool)m_upIcon)
				{
					m_upIcon.enabled = false;
				}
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
