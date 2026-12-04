using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using TMPro;

namespace Assets._ReusableScripts.UI
{
	public class ManualDisplayLangChange : CustomMonobehaviour
	{
		private TMP_Dropdown dropdown;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			dropdown = GetComponent<TMP_Dropdown>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			DisplayLocalizacion displayId = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId;
			switch (displayId)
			{
			case DisplayLocalizacion.None:
			case DisplayLocalizacion.US:
				dropdown.value = 0;
				break;
			case DisplayLocalizacion.ES:
				dropdown.value = 1;
				break;
			case DisplayLocalizacion.CH:
				dropdown.value = 2;
				break;
			case DisplayLocalizacion.TW:
				dropdown.value = 3;
				break;
			case DisplayLocalizacion.RU:
				dropdown.value = 4;
				break;
			default:
				throw new ArgumentOutOfRangeException(displayId.ToString());
			}
		}

		public void Change(int index)
		{
			switch (index)
			{
			case 0:
				Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.SetDiaplayLang(DisplayLocalizacion.US);
				break;
			case 1:
				Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.SetDiaplayLang(DisplayLocalizacion.ES);
				break;
			case 2:
				Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.SetDiaplayLang(DisplayLocalizacion.CH);
				break;
			case 3:
				Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.SetDiaplayLang(DisplayLocalizacion.TW);
				break;
			case 4:
				Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.SetDiaplayLang(DisplayLocalizacion.RU);
				break;
			default:
				throw new ArgumentOutOfRangeException(index.ToString());
			}
		}
	}
}
