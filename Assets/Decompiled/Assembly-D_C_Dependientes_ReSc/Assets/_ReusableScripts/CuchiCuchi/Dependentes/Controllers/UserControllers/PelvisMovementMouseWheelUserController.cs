using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.UserControllers
{
	[RequireComponent(typeof(PelvisMovementController))]
	public sealed class PelvisMovementMouseWheelUserController : UserController
	{
		[SerializeField]
		private GlobalUpdater.UpdateType m_updateEvent = GlobalUpdater.UpdateType.update2;

		public bool controlVerticalActivado = true;

		public bool controlProfundidadActivado = true;

		[Range(0f, 20f)]
		public float modificadorDeSensivilidad = 0.33f;

		public float digitalSensibility = 0.05f;

		[Range(0f, 1f)]
		public float modificadorPorWalking = 0.4444f;

		[Range(1f, 10f)]
		public float modificadorPorRunning = 2.25f;

		private PelvisMovementController m_controller;

		[Obsolete("", true)]
		private float m_smoothWeight = 0.333f;

		[Obsolete("", true)]
		private float m_currentSmooth;

		[SerializeField]
		private float m_timeSmooth = 0.05f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentAxis;

		[SerializeField]
		[ReadOnlyUI]
		private float m_smoothedAxis;

		[Obsolete("usar controller.ismovingpelvis", true)]
		public bool isMoving => m_smoothedAxis != 0f;

		public override int updateEvent1Index => (int)m_updateEvent;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controller = GetComponent<PelvisMovementController>();
		}

		public override void OnUpdateEvent1()
		{
			if (Singleton<ConfiguracionGeneralDeInputs>.instance.isCursorOverUIElement || (!controlProfundidadActivado && !controlVerticalActivado))
			{
				return;
			}
			InputProxyVirtualesV2 characterMovement = Singleton<PlayerInputProxy>.instance.characterMovement;
			m_currentAxis = characterMovement.wheelAxis;
			bool goingFaster = characterMovement.goingFaster;
			bool goingSlower = characterMovement.goingSlower;
			float valueOrDefault = (m_controller.character?.escala).GetValueOrDefault(base.transform.localScale.Escala());
			float num = (goingFaster ? 2f : 1f) * (goingSlower ? 0.5f : 1f);
			m_smoothedAxis = Mathf.Lerp(m_smoothedAxis, m_currentAxis, Time.deltaTime / m_timeSmooth * num * valueOrDefault);
			bool crouchDown = characterMovement.crouchDown;
			bool riseUp = characterMovement.riseUp;
			if (Mathf.Approximately(m_smoothedAxis, 0f))
			{
				m_smoothedAxis = 0f;
			}
			if (!crouchDown && !riseUp && m_smoothedAxis == 0f)
			{
				return;
			}
			bool goingDown = characterMovement.goingDown;
			float num2 = modificadorDeSensivilidad;
			if (crouchDown || riseUp)
			{
				float num3 = (float)(crouchDown ? 1 : (riseUp ? (-1) : 0)) * digitalSensibility * num2 * (goingFaster ? modificadorPorRunning : 1f) * (goingSlower ? modificadorPorWalking : 1f);
				if (controlVerticalActivado && num3 != 0f)
				{
					m_controller.AddVerticalDelta(num3 * -1f);
				}
			}
			if (m_smoothedAxis == 0f)
			{
				return;
			}
			float num4 = Singleton<ConfiguracionGeneralDeInputs>.instance.deepMovement.Obtener(m_smoothedAxis);
			float num5 = m_smoothedAxis * num4 * num2 * (goingFaster ? modificadorPorRunning : 1f) * (goingSlower ? modificadorPorWalking : 1f);
			if (!goingDown)
			{
				if (controlProfundidadActivado)
				{
					m_controller.AddProfundidadDelta(num5);
				}
			}
			else if (controlVerticalActivado)
			{
				m_controller.AddVerticalDelta(num5 * -1f);
			}
			if (debugUserInputs)
			{
				PrintInput(num5);
			}
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			ReSubscribeToGlobalUpdater();
		}
	}
}
