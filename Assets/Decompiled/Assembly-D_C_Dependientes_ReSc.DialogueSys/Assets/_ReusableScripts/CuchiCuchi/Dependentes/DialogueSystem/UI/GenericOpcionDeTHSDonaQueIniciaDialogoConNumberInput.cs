using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.UI
{
	public class GenericOpcionDeTHSDonaQueIniciaDialogoConNumberInput : GenericOpcionDeTHSDona
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversation;

		[SerializeField]
		private string m_cantidadVariableName;

		[SerializeField]
		private string m_preguntaText;

		private Character m_owner;

		public RequiereNumberInputEvent mostrarNumberHandlers = new RequiereNumberInputEvent();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_owner = this.GetComponentEnRoot<Character>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
			if (string.IsNullOrWhiteSpace(m_cantidadVariableName))
			{
				throw new ArgumentNullException("m_cantidadVariableName", "m_cantidadVariableName null reference.");
			}
		}

		protected override void OnClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			base.OnClicked(currentUserData, dona, sender);
			if (!DialogueManager.IsConversationActive)
			{
				RequiereNumberInputEventArgs e = new RequiereNumberInputEventArgs();
				e.requerido = true;
				mostrarNumberHandlers?.Invoke(e);
				if (!e.requerido)
				{
					m_owner.TrySerConversarzado(MainChar.current, m_conversation);
				}
				else
				{
					NumberInputDialog input = Singleton<ModalWindow>.instance.MostrarNumberInputDialog();
					if (!string.IsNullOrWhiteSpace(m_preguntaText))
					{
						input.pregunta.text = m_preguntaText;
					}
					input.decimalCount = 0;
					input.incremento = 10f;
					input.minValue = 10f;
					input.maxValue = 1000000f;
					input.maxCoolDown = 0.666f;
					input.minCoolDown = 0.05f;
					input.coolDownChange = 0.2f;
					input.aceptar.onClick.AddListener(delegate
					{
						Singleton<ModalWindow>.instance.Clear(input);
						float num = input.ObtenerValor();
						if (!DialogueManager.IsConversationActive)
						{
							DialogueLua.SetVariable(m_cantidadVariableName, num);
							m_owner.TrySerConversarzado(MainChar.current, m_conversation);
						}
					});
					input.cancelar.onClick.AddListener(delegate
					{
						Singleton<ModalWindow>.instance.Clear(input);
					});
				}
			}
			dona.StopDrawing();
		}
	}
}
