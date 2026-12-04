using System;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.UI.Globals
{
	public class UITextLocalizator : MonoBehaviour
	{
		private static UITextLocalizator m_instance;

		private IMainUILocalizador m_localizador;

		public static UITextLocalizator instance => m_instance;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Limpiar()
		{
			m_instance = null;
		}

		private void Awake()
		{
			m_localizador = GetComponent<IMainUILocalizador>();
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
