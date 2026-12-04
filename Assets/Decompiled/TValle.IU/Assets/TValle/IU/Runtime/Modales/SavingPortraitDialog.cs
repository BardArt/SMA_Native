using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Modales
{
	public class SavingPortraitDialog : CustomMonobehaviour
	{
		[SerializeField]
		private RawImage m_Portrait;

		[SerializeField]
		private TextMeshProUGUI m_pregunta;

		[SerializeField]
		private TMP_InputField m_InputField;

		[SerializeField]
		private Button m_aceptar;

		[SerializeField]
		private Button m_cancelar;

		public string nameDeCosaGuardando = string.Empty;

		public string preguntaString = "The {0} will be saved to disk using this portrait and name. ¿Are you sure?";

		public RawImage portrait => m_Portrait;

		public TextMeshProUGUI pregunta => m_pregunta;

		public Button aceptar => m_aceptar;

		public Button cancelar => m_cancelar;

		public TMP_InputField inputField => m_InputField;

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
			if (m_InputField != null)
			{
				m_InputField.onValueChanged.AddListener(OnValueChanged);
				m_InputField.onEndEdit.AddListener(OnEndEdit);
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (preguntaString.HasPlaceholder())
			{
				m_pregunta.text = string.Format(preguntaString, nameDeCosaGuardando);
			}
			else
			{
				m_pregunta.text = preguntaString;
			}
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
