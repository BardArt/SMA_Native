using System;
using System.Collections;
using Assets.Base.Behaviours.Runtime.Cameras;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores
{
	[RequireComponent(typeof(CameraRendingTextureTakeAPhoto))]
	[RequireComponent(typeof(Camera))]
	public class SelfPortraitCamera : AplicableCustomMonobehaviour
	{
		private GlobalUpdater.Corrutina m_updateRutina;

		private Camera m_Camera;

		[SerializeField]
		private BaseFolowTransform m_BaseFolowTransform;

		[SerializeField]
		private Light m_flash;

		private float m_defaultSize;

		private float m_defaultFar;

		[SerializeField]
		private Texture2D m_overriding;

		[SerializeField]
		private Texture2D m_lastTaken;

		[SerializeField]
		private Volume m_mainVolume;

		private CameraRendingTextureTakeAPhoto m_CameraRendingTextureTakeAPhoto;

		private Action m_TurnOffFlashDelegate;

		protected override void AwakeUnityEvent()
		{
			m_TurnOffFlashDelegate = TurnOffFlash;
			base.AwakeUnityEvent();
			m_CameraRendingTextureTakeAPhoto = GetComponent<CameraRendingTextureTakeAPhoto>();
			m_Camera = GetComponent<Camera>();
			m_defaultSize = m_Camera.orthographicSize;
			m_defaultFar = m_Camera.farClipPlane;
			m_updateRutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.onAI4, this, UpdateRutine());
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_mainVolume == null)
			{
				throw new ArgumentNullException("m_mainVolume", "m_mainVolume null reference.");
			}
			m_Camera.enabled = false;
			if (m_flash != null)
			{
				m_flash.enabled = false;
			}
			if (m_BaseFolowTransform != null)
			{
				if (!m_BaseFolowTransform.isAwaken)
				{
					m_BaseFolowTransform.ManualAwake();
				}
				if (!m_BaseFolowTransform.isStared)
				{
					m_BaseFolowTransform.ManualStart();
				}
				m_BaseFolowTransform.enabled = false;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
			GlobalUpdater.instancia.StopCorrutina(m_updateRutina);
		}

		private IEnumerator UpdateRutine()
		{
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(10f);
			while (true)
			{
				yield return w;
				UpdateCameraSizes();
			}
		}

		public void UpdateCameraSizes()
		{
			m_BaseFolowTransform?.Follow();
			float num = base.transform.lossyScale.Escala();
			m_Camera.orthographicSize = m_defaultSize * num;
			m_Camera.farClipPlane = m_defaultFar * num;
		}

		public void UpdateTexture()
		{
			GlobalUpdater.instancia.CancelarInvocacionPorDelegado(m_TurnOffFlashDelegate);
			VolumeProfile volumeProfile = Camera.main?.GetComponentInChildren<Volume>()?.profile;
			if (volumeProfile != null)
			{
				m_mainVolume.profile = volumeProfile;
			}
			if (m_flash != null)
			{
				m_flash.enabled = true;
			}
			UpdateCameraSizes();
			m_Camera.Render();
			if (m_flash != null)
			{
				GlobalUpdater.instancia.Invokar(m_TurnOffFlashDelegate, 0.1f);
			}
		}

		public void TurnOnFlash()
		{
			m_CameraRendingTextureTakeAPhoto.TurnOnFlash();
		}

		public void OverrideNextPortrait(Texture2D overriding)
		{
			m_overriding = overriding;
		}

		public Texture2D TakeFemalePortrait()
		{
			if ((bool)m_lastTaken)
			{
				UnityEngine.Object.Destroy(m_lastTaken);
			}
			m_lastTaken = null;
			if (m_overriding != null)
			{
				Texture2D overriding = m_overriding;
				m_overriding = null;
				return overriding;
			}
			UpdateTexture();
			m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref m_lastTaken);
			return m_lastTaken;
		}

		private void TurnOffFlash()
		{
			if (m_flash != null)
			{
				m_flash.enabled = false;
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			UpdateTexture();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Update Texture",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			TakeFemalePortrait();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Take Female Portrait",
				editorTimeVisible = false
			};
		}
	}
}
