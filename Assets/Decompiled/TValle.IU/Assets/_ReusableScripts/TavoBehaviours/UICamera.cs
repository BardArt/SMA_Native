using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.TavoBehaviours
{
	[Obsolete]
	[RequireComponent(typeof(Camera))]
	public class UICamera : Singleton<UICamera>
	{
		private Camera m_camera;

		[SerializeField]
		private Camera m_mainCamera;

		public static Camera camera => Singleton<UICamera>.instance.m_camera;

		protected override void InitData(bool esEditorTime)
		{
			m_camera = GetComponent<Camera>();
			if (m_camera == null)
			{
				throw new ArgumentNullException("m_camera", "m_camera null reference.");
			}
		}

		private void Start()
		{
			if (m_mainCamera == null)
			{
				m_mainCamera = Camera.main;
				if (m_mainCamera == null)
				{
					m_mainCamera = GetComponentInParent<Camera>();
				}
				if (m_mainCamera == null)
				{
					throw new ArgumentNullException("m_mainCamera", "m_mainCamera null reference.");
				}
			}
		}

		private void OnPreCull()
		{
			if (Application.isEditor && m_mainCamera.cullingMask.IsAnyFlagSet(m_camera.cullingMask))
			{
				Debug.LogError("Camara de UI esta dibujando lo mismo q camara principal, corregir camera principal", this);
			}
			Transform transform = m_mainCamera.transform;
			m_camera.transform.SetPositionAndRotation(transform.position, transform.rotation);
			m_camera.fieldOfView = m_mainCamera.fieldOfView;
		}
	}
}
