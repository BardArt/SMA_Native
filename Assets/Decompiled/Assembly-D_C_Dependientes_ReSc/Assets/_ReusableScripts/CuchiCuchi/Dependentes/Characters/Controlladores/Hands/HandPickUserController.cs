using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	[RequireComponent(typeof(HandControllerV2))]
	[RequireComponent(typeof(HandPickController))]
	public sealed class HandPickUserController : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float velocidad = 2f;
		}

		public Config config = new Config();

		private HandControllerV2 m_HandControllerV2;

		private HandPickController m_HandPickController;

		private CoolDown m_suavizarSiToco = new CoolDown();

		[SerializeField]
		private ModificadorDeBool m_cerrandoMano;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HandPickController = GetComponent<HandPickController>();
			m_HandControllerV2 = GetComponent<HandControllerV2>();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_HandPickController.isStared)
			{
				yield return null;
			}
			m_cerrandoMano = m_HandPickController.r.cerrandoManoOR.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_HandPickController != null)
			{
				m_HandPickController.velocidadMod = 1f;
			}
			if (m_cerrandoMano != null)
			{
				m_cerrandoMano.valor.valor = false;
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			if (m_HandControllerV2.tipoDePose != HandTipoDePose.massage || !m_HandControllerV2.enabled)
			{
				m_HandPickController.velocidadMod = 1f;
				return;
			}
			InputProxyFiringV2 fire = Singleton<PlayerInputProxy>.instance.fire1;
			m_cerrandoMano.valor.valor = fire.heldDown;
			if (Singleton<ConfiguracionGeneralDeInputs>.instance.isCursorOverUIElement)
			{
				return;
			}
			InputProxyVirtualesV2 toolMovement = Singleton<PlayerInputProxy>.instance.toolMovement;
			float num = 1f;
			if (toolMovement.goingFaster)
			{
				num *= 3f;
			}
			if (toolMovement.goingSlower)
			{
				num /= 3f;
			}
			m_HandPickController.velocidadMod = num;
			float num2;
			if (fire.heldDown)
			{
				if (m_HandPickController.r.tomandoObjetoPhysico)
				{
					m_suavizarSiToco.ApplyNext(0.333f);
					num2 = m_HandPickController.r.w;
				}
				else
				{
					num2 = 1f;
				}
			}
			else
			{
				num2 = 0f;
			}
			if (m_suavizarSiToco.isOn && num2 > 0f)
			{
				num *= 0.05f;
				m_HandPickController.velocidadMod *= 0.05f;
			}
			m_HandPickController.r.w = Mathf.MoveTowards(m_HandPickController.r.w, num2, Time.deltaTime * config.velocidad * num);
		}
	}
}
