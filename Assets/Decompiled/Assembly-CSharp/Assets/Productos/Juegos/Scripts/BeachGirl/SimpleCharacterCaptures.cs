using System;
using Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl
{
	public sealed class SimpleCharacterCaptures : CustomUpdatedMonobehaviourBase
	{
		public bool femalePortraitEnabled = true;

		public bool posePortraitEnabled = true;

		public bool modelingShootEnabled = true;

		public bool ropaPortraitEnabled = true;

		[SerializeField]
		private GameObject m_playerPhonePrefab;

		[SerializeField]
		private GameObject m_playerCameraPrefab;

		[ReadOnlyUI]
		[SerializeField]
		private GameObject m_playerPhone;

		[ReadOnlyUI]
		[SerializeField]
		private GameObject m_playerCamera;

		[ReadOnlyUI]
		[SerializeField]
		private MalePhoneUserController m_MalePhoneUserController;

		[ReadOnlyUI]
		[SerializeField]
		private MaleCameraUserController m_MaleCameraUserController;

		[SerializeField]
		private Vector3 m_phonePositionOffset = new Vector3(-0.04f, 0f, 0.0884f);

		[SerializeField]
		private Quaternion m_phoneRotationOffset = Quaternion.Euler(-86.765f, 7.046f, 0f);

		[SerializeField]
		private Vector3 m_cameraPositionOffset = new Vector3(0f, -0.0168f, 0.109f);

		[SerializeField]
		private Quaternion m_cameraRotationOffset = Quaternion.Euler(9.62f, 0f, 0f);

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_playerPhone = UnityEngine.Object.Instantiate(m_playerPhonePrefab, base.transform.TransformPoint(m_phonePositionOffset), base.transform.rotation * m_phoneRotationOffset, base.transform);
			m_playerCamera = UnityEngine.Object.Instantiate(m_playerCameraPrefab, base.transform.TransformPoint(m_cameraPositionOffset), base.transform.rotation * m_cameraRotationOffset, base.transform);
			m_MalePhoneUserController = m_playerPhone.GetComponentInChildren<MalePhoneUserController>();
			m_MaleCameraUserController = m_playerCamera.GetComponentInChildren<MaleCameraUserController>();
			if (m_MalePhoneUserController == null)
			{
				throw new ArgumentNullException("m_MalePhoneUserController", "m_MalePhoneUserController null reference.");
			}
			if (m_MaleCameraUserController == null)
			{
				throw new ArgumentNullException("m_MaleCameraUserController", "m_MaleCameraUserController null reference.");
			}
			m_playerPhone.SetActive(value: false);
			m_playerCamera.SetActive(value: false);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_playerPhone)
			{
				UnityEngine.Object.Destroy(m_playerPhone.gameObject);
			}
			if ((bool)m_playerCamera)
			{
				UnityEngine.Object.Destroy(m_playerCamera.gameObject);
			}
		}

		public override void OnUpdateEvent1()
		{
			m_MalePhoneUserController.femalePortraitEnabled = femalePortraitEnabled;
			m_MalePhoneUserController.posePortraitEnabled = posePortraitEnabled;
			m_MalePhoneUserController.ropaPortraitEnabled = ropaPortraitEnabled;
			m_MaleCameraUserController.modelingShootEnabled = modelingShootEnabled;
			bool tooled = Singleton<PlayerInputProxy>.instance.toolActions.tooled3;
			bool tooled2 = Singleton<PlayerInputProxy>.instance.toolActions.tooled4;
			bool flag = tooled && !m_playerPhone.activeSelf && !m_playerCamera.activeSelf;
			bool flag2 = tooled2 && !m_playerPhone.activeSelf && !m_playerCamera.activeSelf;
			bool flag3 = tooled && m_playerPhone.activeSelf;
			bool flag4 = tooled2 && m_playerCamera.activeSelf;
			if (flag)
			{
				m_playerPhone.SetActive(value: true);
			}
			else if (flag2)
			{
				m_playerCamera.SetActive(value: true);
			}
			else if (flag3)
			{
				m_playerPhone.SetActive(value: false);
			}
			else if (flag4)
			{
				m_playerCamera.SetActive(value: false);
			}
		}
	}
}
