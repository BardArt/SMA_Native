using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class ToggleColorElement : ToggleElementSinDescripcion, IUIElementoConExtraData, IUIElemento
	{
		private List<Func<object>> m_extradata;

		[SerializeField]
		private Hue m_Hue;

		[SerializeField]
		private Image m_ColorImage;

		[SerializeField]
		private Sprite m_Red;

		[SerializeField]
		private Sprite m_Orange;

		[SerializeField]
		private Sprite m_Yellow;

		[SerializeField]
		private Sprite m_Chartreuse;

		[SerializeField]
		private Sprite m_Green;

		[SerializeField]
		private Sprite m_Aquamarine;

		[SerializeField]
		private Sprite m_AquaBlue;

		[SerializeField]
		private Sprite m_Cobalt;

		[SerializeField]
		private Sprite m_Blue;

		[SerializeField]
		private Sprite m_Violet;

		[SerializeField]
		private Sprite m_Purple;

		[SerializeField]
		private Sprite m_Magenta;

		public IReadOnlyList<Func<object>> extradata
		{
			get
			{
				return m_extradata;
			}
			set
			{
				m_extradata = (List<Func<object>>)value;
			}
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			m_Hue = (Hue)m_extradata[0]();
			SetColor();
		}

		public override void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, initialValue, isListItem);
			m_Hue = (Hue)m_extradata[0]();
			SetColor();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!base.isBinded)
			{
				SetColor();
			}
		}

		private void SetColor()
		{
			Sprite sprite = m_Hue switch
			{
				Hue.rojo => m_Red, 
				Hue.naranja => m_Orange, 
				Hue.amarillo => m_Yellow, 
				Hue.chartreuse => m_Chartreuse, 
				Hue.verde => m_Green, 
				Hue.acuamarino => m_Aquamarine, 
				Hue.aquaBlue => m_AquaBlue, 
				Hue.cobalt => m_Cobalt, 
				Hue.azul => m_Blue, 
				Hue.violeta => m_Violet, 
				Hue.morado => m_Purple, 
				Hue.magenta => m_Magenta, 
				_ => throw new ArgumentOutOfRangeException(m_Hue.ToString()), 
			};
			m_ColorImage.sprite = sprite;
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
