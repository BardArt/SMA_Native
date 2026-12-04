using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Base.Globales.Runtime.Cameras
{
	public sealed class GameActiveCamerasController : Singleton<GameActiveCamerasController>
	{
		[SerializeField]
		private SerializableHashSetList<Camera> m_cameras = new SerializableHashSetList<Camera>();

		[ReadOnlyUI]
		[SerializeField]
		private Camera m_currentActivedCamera;

		[ReadOnlyUI]
		[SerializeField]
		private List<Camera> m_historial = new List<Camera>();

		public Camera currentActivedCamera => m_currentActivedCamera;

		public bool AddCamera(Camera cam)
		{
			bool num = m_cameras.Add(cam);
			if (num && m_currentActivedCamera == null)
			{
				Activate(cam);
			}
			return num;
		}

		public bool RemoveCamera(Camera cam)
		{
			bool num = m_cameras.Remove(cam);
			if (num && m_currentActivedCamera == cam)
			{
				Deactivate(cam);
			}
			return num;
		}

		public void ActivateAsMain(Camera cam)
		{
			if (cam == null)
			{
				throw new ArgumentNullException("cam", "cam null reference.");
			}
			Activate(cam);
		}

		public void DeactivateAsMain(Camera cam)
		{
			if (cam == null)
			{
				throw new ArgumentNullException("cam", "cam null reference.");
			}
			Deactivate(cam);
		}

		private void Activate(Camera cam)
		{
			cam.enabled = true;
			if (m_currentActivedCamera != cam)
			{
				if (m_currentActivedCamera != null)
				{
					m_currentActivedCamera.enabled = false;
				}
				m_currentActivedCamera = cam;
			}
			AddCamToHistorial(cam);
			ActivateOnly(cam);
		}

		private void Deactivate(Camera cam)
		{
			cam.enabled = false;
			if (m_currentActivedCamera == cam || m_currentActivedCamera == null)
			{
				m_currentActivedCamera = null;
				Camera camera = FindLastCamera(cam);
				if ((bool)camera)
				{
					Activate(camera);
				}
			}
		}

		public Camera FindLastCamera(Camera notThisOne)
		{
			if (m_currentActivedCamera != null && m_currentActivedCamera != notThisOne)
			{
				return m_currentActivedCamera;
			}
			for (int num = m_historial.Count - 1; num >= 0; num--)
			{
				Camera camera = m_historial[num];
				if (camera == null)
				{
					m_historial.RemoveAt(num);
				}
				else if (camera.gameObject.activeInHierarchy && camera != notThisOne)
				{
					return camera;
				}
			}
			return null;
		}

		private void AddCamToHistorial(Camera cam)
		{
			for (int num = m_historial.Count - 1; num >= 0; num--)
			{
				Camera camera = m_historial[num];
				if (camera == null || camera == cam)
				{
					m_historial.RemoveAt(num);
				}
			}
			m_historial.Add(cam);
		}

		private void ActivateOnly(Camera cam)
		{
			for (int i = 0; i < m_cameras.Count; i++)
			{
				Camera camera = m_cameras[i];
				if (!(camera == cam) && camera.enabled)
				{
					camera.enabled = false;
				}
			}
			for (int num = m_historial.Count - 1; num >= 0; num--)
			{
				Camera camera2 = m_historial[num];
				if (camera2 == null)
				{
					m_historial.RemoveAt(num);
				}
				else if (!(camera2 == cam) && camera2.enabled)
				{
					camera2.enabled = false;
				}
			}
		}
	}
}
