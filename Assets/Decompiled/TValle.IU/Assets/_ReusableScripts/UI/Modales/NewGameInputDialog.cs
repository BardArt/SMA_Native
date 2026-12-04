using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Modales
{
	public class NewGameInputDialog : CustomMonobehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_pregunta;

		[SerializeField]
		private Button m_aceptar;

		[SerializeField]
		private Button m_cancelar;

		[SerializeField]
		private TMP_InputField m_InputField;

		[SerializeField]
		private Slider m_Slider;

		public TextMeshProUGUI pregunta => m_pregunta;

		public Button aceptar => m_aceptar;

		public Button cancelar => m_cancelar;

		public TMP_InputField inputField => m_InputField;

		public Slider slider => m_Slider;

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
			if (inputField == null)
			{
				throw new ArgumentNullException("inputField", "inputField null reference.");
			}
			if (m_Slider == null)
			{
				throw new ArgumentNullException("m_Slider", "m_Slider null reference.");
			}
			m_InputField.onValueChanged.AddListener(OnValueChanged);
			m_InputField.onEndEdit.AddListener(OnEndEdit);
		}

		private void OnValueChanged(string value)
		{
			Check(value);
		}

		private void OnEndEdit(string value)
		{
			Check(value);
		}

		private void Check(string value)
		{
			aceptar.interactable = !string.IsNullOrWhiteSpace(value);
		}
	}
}
