using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Modales
{
	public class ConfirmacionMiembros : CustomMonobehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_pregunta;

		[SerializeField]
		private Toggle m_noMostrarOtraVez;

		[SerializeField]
		private Button m_aceptar;

		[SerializeField]
		private Button m_cancelar;

		public string accionName;

		public TextMeshProUGUI pregunta => m_pregunta;

		public Button aceptar => m_aceptar;

		public Button cancelar => m_cancelar;

		public Toggle noMostrarOtraVezToggle => m_noMostrarOtraVez;

		public bool userNoQuiereVerNuevamente => m_noMostrarOtraVez?.isOn == true;

		public void SetPreguntaText(string text)
		{
			m_pregunta.text = text;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_noMostrarOtraVez == null)
			{
				throw new ArgumentNullException("m_noMostrarOtraVez", "m_noMostrarOtraVez null reference.");
			}
			if (m_pregunta == null)
			{
				throw new ArgumentNullException("m_pregunta", "m_pregunta null reference.");
			}
			if (aceptar == null)
			{
				throw new ArgumentNullException("aceptar", "aceptar null reference.");
			}
			if (cancelar == null)
			{
				throw new ArgumentNullException("cancelar", "cancelar null reference.");
			}
		}
	}
}
