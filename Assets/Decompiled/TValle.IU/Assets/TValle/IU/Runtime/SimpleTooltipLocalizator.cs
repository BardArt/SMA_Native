using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.IU.Runtime
{
	[RequireComponent(typeof(SimpleTooltip))]
	public class SimpleTooltipLocalizator : AplicableCustomMonobehaviour
	{
		private SimpleTooltip m_SimpleTooltip;

		private string m_original;

		[NonReorderable]
		[SerializeField]
		private List<NombrableV2.ItemArea> m_Localizados = new List<NombrableV2.ItemArea>();

		[NonSerialized]
		private DiccionaryEnum<DisplayLocalizacion, NombrableV2.ItemArea> m_iniciadoDicc;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SimpleTooltip = GetComponent<SimpleTooltip>();
			m_original = m_SimpleTooltip.infoLeft;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_SimpleTooltip.onShowing += M_SimpleTooltip_onShowing;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_SimpleTooltip != null)
			{
				m_SimpleTooltip.onShowing -= M_SimpleTooltip_onShowing;
			}
		}

		private void M_SimpleTooltip_onShowing(ref string infoLeft, ref string infoRight)
		{
			if (TryGetNombre(out var nombre))
			{
				infoLeft = nombre;
			}
			else
			{
				infoLeft = m_original;
			}
		}

		private bool TryGetNombre(out string nombre)
		{
			CheckInit();
			DisplayLocalizacion key = ((!Singleton<ConfiguracionGeneralDeIdioma>.IsInScene) ? DisplayLocalizacion.US : Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
			if (!m_iniciadoDicc.TryGetValue(key, out var value))
			{
				nombre = string.Empty;
				return false;
			}
			nombre = value.original;
			return true;
		}

		private void CheckInit()
		{
			if (m_iniciadoDicc != null)
			{
				return;
			}
			m_iniciadoDicc = new DiccionaryEnum<DisplayLocalizacion, NombrableV2.ItemArea>(m_Localizados.Count, (DisplayLocalizacion x) => (int)x);
			foreach (NombrableV2.ItemArea localizado in m_Localizados)
			{
				if (m_iniciadoDicc.ContainsKey(localizado.para))
				{
					Debug.LogError("Localizacion repetida", this);
				}
				else
				{
					m_iniciadoDicc.Add(localizado.para, localizado);
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				playTimeVisible = false,
				text = "Add Missing Locals"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			if (m_Localizados.FirstOrDefault((NombrableV2.ItemArea item) => item.para == DisplayLocalizacion.ES) == null)
			{
				m_Localizados.Add(new NombrableV2.ItemArea
				{
					m_para = DisplayLocalizacion.ES
				});
			}
			if (m_Localizados.FirstOrDefault((NombrableV2.ItemArea item) => item.para == DisplayLocalizacion.CH) == null)
			{
				m_Localizados.Add(new NombrableV2.ItemArea
				{
					m_para = DisplayLocalizacion.CH
				});
			}
			if (m_Localizados.FirstOrDefault((NombrableV2.ItemArea item) => item.para == DisplayLocalizacion.TW) == null)
			{
				m_Localizados.Add(new NombrableV2.ItemArea
				{
					m_para = DisplayLocalizacion.TW
				});
			}
			if (m_Localizados.FirstOrDefault((NombrableV2.ItemArea item) => item.para == DisplayLocalizacion.RU) == null)
			{
				m_Localizados.Add(new NombrableV2.ItemArea
				{
					m_para = DisplayLocalizacion.RU
				});
			}
			if (m_Localizados.FirstOrDefault((NombrableV2.ItemArea item) => item.para == DisplayLocalizacion.PT) == null)
			{
				m_Localizados.Add(new NombrableV2.ItemArea
				{
					m_para = DisplayLocalizacion.PT
				});
			}
			if (m_Localizados.FirstOrDefault((NombrableV2.ItemArea item) => item.para == DisplayLocalizacion.KO) == null)
			{
				m_Localizados.Add(new NombrableV2.ItemArea
				{
					m_para = DisplayLocalizacion.KO
				});
			}
		}
	}
}
