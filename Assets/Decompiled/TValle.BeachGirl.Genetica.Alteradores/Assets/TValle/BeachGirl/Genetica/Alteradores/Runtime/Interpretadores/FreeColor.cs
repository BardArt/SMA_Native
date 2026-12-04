using System;
using Assets.Base.Plugins.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[PanelLayout(alturaMinima = 130f, alturaPreferida = 130f)]
	[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft, fontSize = 15)]
	[LayoutConfigUI(height = 20)]
	[Modelo]
	[NestedInterpretacion]
	public struct FreeColor
	{
		[SerializeField]
		private Hue m_hue;

		[SerializeField]
		private Interpretacion.Capacidad m_saturation;

		[SerializeField]
		private Interpretacion.Capacidad m_brightness;

		[LabelLocalizado("Hue", "US")]
		public Hue hue
		{
			get
			{
				return m_hue;
			}
			set
			{
				m_hue = value;
			}
		}

		[LabelLocalizado("Saturation", "US")]
		public Interpretacion.Capacidad saturation
		{
			get
			{
				return m_saturation;
			}
			set
			{
				m_saturation = value;
			}
		}

		[LabelLocalizado("Brightness", "US")]
		public Interpretacion.Capacidad brightness
		{
			get
			{
				return m_brightness;
			}
			set
			{
				m_brightness = value;
			}
		}

		public int hueValor
		{
			get
			{
				return (int)m_hue;
			}
			set
			{
				m_hue = (Hue)value;
			}
		}

		public int saturationValor
		{
			get
			{
				return (int)m_saturation;
			}
			set
			{
				m_saturation = (Interpretacion.Capacidad)value;
			}
		}

		public int brightnessValor
		{
			get
			{
				return (int)m_brightness;
			}
			set
			{
				m_brightness = (Interpretacion.Capacidad)value;
			}
		}

		public FreeColorAlpha ConvertToAlpha()
		{
			return new FreeColorAlpha
			{
				hue = m_hue,
				saturation = m_saturation,
				brightness = m_brightness,
				opacity = Interpretacion.Capacidad.veryHigh
			};
		}
	}
}
