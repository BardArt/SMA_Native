using System;
using Assets.Base.Plugins.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[PanelLayout(alturaMinima = 160f, alturaPreferida = 160f)]
	[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft, fontSize = 15)]
	[LayoutConfigUI(height = 20)]
	[Modelo]
	[NestedInterpretacion]
	public struct FreeColorAlpha
	{
		[SerializeField]
		private Hue m_hue;

		[SerializeField]
		private Interpretacion.Capacidad m_saturation;

		[SerializeField]
		private Interpretacion.Capacidad m_brightness;

		[SerializeField]
		private Interpretacion.Capacidad m_opacity;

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

		[LabelLocalizado("Opacity", "US")]
		public Interpretacion.Capacidad opacity
		{
			get
			{
				return m_opacity;
			}
			set
			{
				m_opacity = value;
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

		public int opacityValor
		{
			get
			{
				return (int)m_opacity;
			}
			set
			{
				m_opacity = (Interpretacion.Capacidad)value;
			}
		}
	}
}
