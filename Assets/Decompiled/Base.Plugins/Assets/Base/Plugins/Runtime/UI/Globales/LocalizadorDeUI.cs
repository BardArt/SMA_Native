using System;
using UnityEngine;

namespace Assets.Base.Plugins.Runtime.UI.Globales
{
	public class LocalizadorDeUI : MonoBehaviour
	{
		private static LocalizadorDeUI m_instance;

		private IUIMainLocalizador m_localizador;

		public static LocalizadorDeUI instance => m_instance;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Limpiar()
		{
			m_instance = null;
		}

		private void Awake()
		{
			m_localizador = GetComponent<IUIMainLocalizador>();
			if (m_localizador == null)
			{
				throw new ArgumentNullException("m_localizador", "m_localizador null reference.");
			}
			m_instance = this;
		}

		public string GetLocalizedText(string text)
		{
			return m_localizador.GetLocalizedText(text);
		}
	}
}
