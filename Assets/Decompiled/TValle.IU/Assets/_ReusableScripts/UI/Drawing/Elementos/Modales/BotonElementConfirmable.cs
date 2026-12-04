using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using TMPro;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Modales
{
	public class BotonElementConfirmable : BotonElementBase, IUIElementoConAccionName, IUIElemento, IUIElementoConfirmable, IUIElementoConLabel
	{
		public TextMeshProUGUI labelV2;

		public bool confirmableV2;

		public string confirmableText;

		public string confirmableAccionName;

		[SerializeField]
		[ReadOnlyUI]
		private ConfirmacionMiembros m_confirmancoPanel;

		private ConfirmacionHandler m_confirmacionDelegado;

		TextMeshProUGUI IUIElementoConLabel.label => labelV2;

		string IUIElementoConAccionName.accionName
		{
			get
			{
				return confirmableAccionName;
			}
			set
			{
				confirmableAccionName = value;
			}
		}

		bool IUIElementoConfirmable.confirmar
		{
			get
			{
				return confirmableV2;
			}
			set
			{
				confirmableV2 = value;
			}
		}

		string IUIElementoConfirmable.confirmarText
		{
			get
			{
				return confirmableText;
			}
			set
			{
				confirmableText = value;
			}
		}

		ConfirmacionHandler IUIElementoConfirmable.confirmarDelegate
		{
			get
			{
				return m_confirmacionDelegado;
			}
			set
			{
				m_confirmacionDelegado = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (labelV2 == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Clear();
		}

		private void Clear()
		{
			if (Singleton<ModalWindow>.IsInScene)
			{
				Singleton<ModalWindow>.instance.Clear(m_confirmancoPanel);
			}
			m_confirmancoPanel = null;
		}

		private void OnConfirmado(bool eraConfirmable)
		{
			if (eraConfirmable)
			{
				Clear();
			}
			if (m_confirmancoPanel != null && m_confirmancoPanel.userNoQuiereVerNuevamente)
			{
				Singleton<ModalWindow>.instance.IgnorandoConfirmacion(confirmableAccionName);
			}
			CallEvents();
		}

		protected override void OnElementoClicked()
		{
			try
			{
				string msg = null;
				bool flag = confirmableV2 && Singleton<ModalWindow>.IsInScene && !Singleton<ModalWindow>.instance.EstaIgnorandoConfirmacion(confirmableAccionName) && (m_confirmacionDelegado == null || m_confirmacionDelegado(out msg));
				if (flag)
				{
					Clear();
					m_confirmancoPanel = Singleton<ModalWindow>.instance.MostrarConfirmacion();
					if (!string.IsNullOrWhiteSpace(msg))
					{
						m_confirmancoPanel.pregunta.text = msg;
					}
					else if (!string.IsNullOrWhiteSpace(confirmableText))
					{
						m_confirmancoPanel.pregunta.text = confirmableText;
					}
					m_confirmancoPanel.accionName = confirmableAccionName;
					m_confirmancoPanel.aceptar.onClick.AddListener(delegate
					{
						OnConfirmado(eraConfirmable: true);
					});
					m_confirmancoPanel.cancelar.onClick.AddListener(delegate
					{
						Clear();
					});
					if (string.IsNullOrWhiteSpace(confirmableAccionName))
					{
						m_confirmancoPanel.noMostrarOtraVezToggle.interactable = false;
					}
				}
				else
				{
					OnConfirmado(flag);
				}
			}
			catch (Exception exception)
			{
				Singleton<ModalWindow>.instance.Clear<ConfirmacionMiembros>();
				Debug.LogException(exception, this);
				Clear();
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
