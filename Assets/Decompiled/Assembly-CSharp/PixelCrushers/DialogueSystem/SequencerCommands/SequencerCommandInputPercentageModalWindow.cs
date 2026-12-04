using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandInputPercentageModalWindow : SequencerCommand
	{
		private NumberInputDialog m_modal;

		private bool m_moneyWasInput;

		private UnityUIDialogueUI m_unityUIDialogueUI;

		public void Start()
		{
			string formatedTextAndModfied = Singleton<DialogueSystemCurrentLine>.instance.formatedTextAndModfied;
			m_unityUIDialogueUI = Singleton<MainDialogueSystemEvents>.instance.GetComponentInChildren<UnityUIDialogueUI>();
			string parameter = GetParameter(0);
			m_modal = Singleton<ModalWindow>.instance.MostrarNumberInputDialog();
			if (!string.IsNullOrWhiteSpace(formatedTextAndModfied))
			{
				m_modal.pregunta.text = formatedTextAndModfied;
			}
			m_modal.minValue = GetParameterAsFloat(2, 1f);
			m_modal.maxValue = GetParameterAsFloat(3, 100f);
			m_modal.incremento = GetParameterAsFloat(4, 1f);
			m_modal.decimalCount = GetParameterAsInt(5);
			m_modal.maxCoolDown = 0.666f;
			m_modal.minCoolDown = 0.05f;
			m_modal.coolDownChange = 0.2f;
			float num = m_modal.minValue;
			if (!string.IsNullOrWhiteSpace(parameter))
			{
				Lua.Result variable = DialogueLua.GetVariable(parameter);
				if (variable.HasReturnValue)
				{
					num = variable.AsFloat;
				}
				if (num < m_modal.minValue)
				{
					num = m_modal.minValue;
				}
			}
			if (num != 0f && num >= m_modal.minValue)
			{
				m_modal.SetValor(num);
			}
			SequencerCommandSetContinueModeTavo.SetContinueMode(@continue: false);
			m_moneyWasInput = false;
			if (m_unityUIDialogueUI != null)
			{
				m_unityUIDialogueUI.allowStealFocus = false;
			}
			m_modal.aceptar.onClick.AddListener(delegate
			{
				Singleton<ModalWindow>.instance.Clear(m_modal);
				float num2 = m_modal.ObtenerValor();
				string parameter2 = GetParameter(1);
				if (string.IsNullOrWhiteSpace(parameter2))
				{
					Debug.LogError("No variable for input percentage was set");
				}
				else
				{
					DialogueLua.SetVariable(parameter2, num2);
				}
				m_moneyWasInput = true;
			});
			m_modal.cancelar.interactable = false;
		}

		public void Update()
		{
			if (m_moneyWasInput)
			{
				if (m_modal != null)
				{
					Singleton<ModalWindow>.instance.Clear(m_modal);
				}
				m_modal = null;
				SequencerCommandSetContinueModeTavo.SetContinueMode(@continue: true);
				if (m_unityUIDialogueUI != null)
				{
					m_unityUIDialogueUI.allowStealFocus = true;
				}
				Stop();
			}
		}

		public void OnDestroy()
		{
			if (m_modal != null)
			{
				Singleton<ModalWindow>.instance.Clear(m_modal);
			}
			if (!SequencerCommandSetContinueModeTavo.GetContinueMode())
			{
				SequencerCommandSetContinueModeTavo.SetContinueMode(@continue: true);
			}
			if (m_unityUIDialogueUI != null)
			{
				m_unityUIDialogueUI.allowStealFocus = true;
			}
		}
	}
}
