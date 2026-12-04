using System;
using Assets;
using Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.Globales.Clases;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandTakeAPic : SequencerCommand
	{
		private UnityUIDialogueUI m_unityUIDialogueUI;

		private HandControllerV2 m_maleHand;

		private ModificadorDeBool m_movementActivatedMod;

		private MalePhoneUserController m_phone;

		private bool m_setConfigToPhone;

		private bool m_canTakePic;

		private bool m_canTakePicNextFrame;

		private SelfPortraitCamera m_SelfPortraitCamera;

		private string m_pregunta;

		private bool m_stopNextFrames;

		public void Start()
		{
			m_maleHand = base.Sequencer.Speaker.GetComponentEnRoot<HandControllerV2>(includeInactive: true);
			if (m_maleHand == null)
			{
				throw new ArgumentNullException("m_maleHand", "m_maleHand null reference.");
			}
			m_SelfPortraitCamera = base.Sequencer.Listener.GetComponentEnRoot<SelfPortraitCamera>(includeInactive: true);
			if (m_SelfPortraitCamera == null)
			{
				throw new ArgumentNullException("m_SelfPortraitCamera", "m_SelfPortraitCamera null reference.");
			}
			PlayerInputProxy instance = Singleton<PlayerInputProxy>.instance;
			m_movementActivatedMod = instance.activoModificableMovementOR.ObtenerModificadorNotNull(this);
			m_pregunta = Singleton<DialogueSystemCurrentLine>.instance.formatedTextAndModfied;
			SequencerCommandSetContinueModeTavo.SetContinueMode(@continue: false);
			m_unityUIDialogueUI = Singleton<MainDialogueSystemEvents>.instance.GetComponentInChildren<UnityUIDialogueUI>();
			if (m_unityUIDialogueUI != null)
			{
				m_unityUIDialogueUI.allowStealFocus = false;
			}
		}

		public void Update()
		{
			if (m_stopNextFrames)
			{
				if (!m_maleHand.isActiveAndEnabled)
				{
					Clean();
					Stop();
				}
				return;
			}
			m_movementActivatedMod.valor.valor = true;
			InputProxyVirtualesV2 toolActions = Singleton<PlayerInputProxy>.instance.toolActions;
			if (m_maleHand.tipoDePose != HandTipoDePose.phoneCam || !m_maleHand.isActiveAndEnabled)
			{
				m_setConfigToPhone = true;
				toolActions.emulatedTooled3 = true;
			}
			else
			{
				toolActions.emulatedTooled3 = false;
			}
			if (m_phone == null)
			{
				m_setConfigToPhone = true;
				m_phone = base.Sequencer.Speaker.GetComponentEnRoot<MalePhoneUserController>(includeInactive: true);
			}
			if (m_phone != null && m_setConfigToPhone)
			{
				m_phone.onPortraitAcepted -= M_phone_onPortraitAcepted;
				m_phone.onPortraitCanceled -= M_phone_onPortraitCanceled;
				m_phone.PrepareForFemalePortrait();
				m_phone.onPortraitAcepted += M_phone_onPortraitAcepted;
				m_phone.onPortraitCanceled += M_phone_onPortraitCanceled;
				m_setConfigToPhone = false;
				m_canTakePic = true;
			}
			if (m_phone != null && m_canTakePic && Singleton<GeneralInputProxy>.instance.fire1.clickedUp && m_phone.TryTakeGenericPortrait(m_pregunta, forceToTake: true))
			{
				m_canTakePic = false;
			}
			if (m_canTakePicNextFrame)
			{
				m_canTakePicNextFrame = false;
				m_canTakePic = true;
			}
		}

		private void M_phone_onPortraitCanceled(MalePhoneUserController obj)
		{
			m_canTakePicNextFrame = true;
		}

		private void M_phone_onPortraitAcepted(Texture2D arg1, MalePhoneUserController arg2)
		{
			m_SelfPortraitCamera.OverrideNextPortrait(arg1);
			Singleton<PlayerInputProxy>.instance.toolActions.emulatedTooled3 = true;
			m_stopNextFrames = true;
		}

		private void Clean()
		{
			Singleton<PlayerInputProxy>.instance.toolActions.emulatedTooled3 = false;
			SequencerCommandSetContinueModeTavo.SetContinueMode(@continue: true);
			if (m_unityUIDialogueUI != null)
			{
				m_unityUIDialogueUI.allowStealFocus = true;
			}
			m_movementActivatedMod.valor.valor = false;
			m_movementActivatedMod?.TryRemoverDeOwner();
			m_phone.onPortraitAcepted -= M_phone_onPortraitAcepted;
			m_phone.onPortraitCanceled -= M_phone_onPortraitCanceled;
		}

		public void OnDestroy()
		{
			Clean();
		}
	}
}
