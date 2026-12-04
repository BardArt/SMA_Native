using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Modales
{
	public class InfoDialog : CustomMonobehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_pregunta;

		[SerializeField]
		private Button m_aceptar;

		public string accionName;

		public TextMeshProUGUI pregunta => m_pregunta;

		public Button aceptar => m_aceptar;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_pregunta == null)
			{
				throw new ArgumentNullException("m_pregunta", "m_pregunta null reference.");
			}
			if (aceptar == null)
			{
				throw new ArgumentNullException("aceptar", "aceptar null reference.");
			}
		}
	}
}
