using System;
using Assets.TValle.IU.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Modales
{
	public class ConfirmacionResolutionMiembros : CustomMonobehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_pregunta;

		[SerializeField]
		private TextCountDown m_TextCountDown;

		[SerializeField]
		private Button m_aceptar;

		[SerializeField]
		private Button m_cancelar;

		public TextMeshProUGUI pregunta => m_pregunta;

		public Button aceptar => m_aceptar;

		public Button cancelar => m_cancelar;

		public TextCountDown textCountDown => m_TextCountDown;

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
			if (cancelar == null)
			{
				throw new ArgumentNullException("cancelar", "cancelar null reference.");
			}
			if (m_TextCountDown == null)
			{
				throw new ArgumentNullException("m_TextCountDown", "m_TextCountDown null reference.");
			}
		}
	}
}
