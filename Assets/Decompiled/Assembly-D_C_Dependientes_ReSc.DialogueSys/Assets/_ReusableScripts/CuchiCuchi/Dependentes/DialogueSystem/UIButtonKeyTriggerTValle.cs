using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using PixelCrushers.DialogueSystem;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class UIButtonKeyTriggerTValle : MonoBehaviour
	{
		[HideInInspector]
		[Obsolete("", true)]
		public KeyCode key;

		public string buttonName = string.Empty;

		public float coolDown = 0.125f;

		public float activateDelay = 0.125f;

		private Button button;

		private CoolDown m_coolDown = new CoolDown();

		private Action m_ActivateDelayedHandler;

		private void Awake()
		{
			m_ActivateDelayedHandler = ActivateDelayed;
			button = GetComponent<Button>();
			if (button == null)
			{
				base.enabled = false;
			}
		}

		private void OnEnable()
		{
			if (GlobalUpdater.IsInScene)
			{
				GlobalUpdater instancia = GlobalUpdater.instancia;
				instancia.CancelarInvocacionPorDelegado(m_ActivateDelayedHandler);
				if (!(button == null))
				{
					button.interactable = false;
					instancia.Invokar(m_ActivateDelayedHandler, activateDelay);
				}
			}
		}

		private void OnDisable()
		{
			if (GlobalUpdater.IsInScene)
			{
				GlobalUpdater.instancia.CancelarInvocacionPorDelegado(m_ActivateDelayedHandler);
			}
		}

		private void ActivateDelayed()
		{
			if (!(button == null))
			{
				button.interactable = true;
			}
		}

		private void Update()
		{
			if (!DialogueManager.IsDialogueSystemInputDisabled() && !(EventSystem.current == null) && !m_coolDown.isOn && button.isActiveAndEnabled && button.interactable && !Singleton<DialogueSystemCharacterIDVariables>.instance.esperandoLiberarFastForward)
			{
				if (Singleton<GeneralInputProxy>.instance.dialogueSystem.acciones.FastForward.IsPressed())
				{
					m_coolDown.ApplyNext(coolDown);
					PointerEventData eventData = new PointerEventData(EventSystem.current);
					ExecuteEvents.Execute(button.gameObject, eventData, ExecuteEvents.submitHandler);
				}
				else if (!string.IsNullOrEmpty(buttonName))
				{
					throw new NotImplementedException();
				}
			}
		}
	}
}
