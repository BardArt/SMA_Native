using System;
using System.Collections;
using System.Collections.Generic;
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
			m_CameraRendingTextureTakeAPhoto.scaleFlashWithSceneEmission = false;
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

		private static VolumeProfile GetMainCameraVolumeProfile()
		{
			Camera main = Camera.main;
			if (main == null)
			{
				return null;
			}
			Volume[] volumes = main.GetComponentsInChildren<Volume>(includeInactive: false);
			VolumeProfile bestProfile = null;
			int bestScore = -1;
			for (int i = 0; i < volumes.Length; i++)
			{
				Volume volume = volumes[i];
				if (volume == null || !volume.enabled)
				{
					continue;
				}
				VolumeProfile profile = volume.HasInstantiatedProfile() ? volume.profile : volume.sharedProfile;
				if (profile == null || profile.components == null || profile.components.Count == 0)
				{
					continue;
				}
				int score = profile.components.Count;
				if (volume.gameObject.layer == main.gameObject.layer)
				{
					score += 1000;
				}
				if (!volume.isGlobal)
				{
					score += 100;
				}
				if (score > bestScore)
				{
					bestScore = score;
					bestProfile = profile;
				}
			}
			return bestProfile;
		}

		public void UpdateTexture()
		{
			GlobalUpdater.instancia.CancelarInvocacionPorDelegado(m_TurnOffFlashDelegate);
			VolumeProfile volumeProfile = GetMainCameraVolumeProfile();
			if (volumeProfile != null)
			{
				m_mainVolume.profile = volumeProfile;
			}
			if (m_flash != null)
			{
				m_flash.enabled = true;
			}
			UpdateCameraSizes();
			Physics.SyncTransforms();
			List<Light> disabledLights = null;
			Light[] allLights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int i = 0; i < allLights.Length; i++)
			{
				Light light = allLights[i];
				if (light != null && light.enabled && light != m_flash && (light.type == LightType.Directional || light.gameObject.scene != base.gameObject.scene))
				{
					if (disabledLights == null)
					{
						disabledLights = new List<Light>();
					}
					disabledLights.Add(light);
					light.enabled = false;
				}
			}
			try
			{
				m_Camera.Render();
			}
			finally
			{
				if (disabledLights != null)
				{
					for (int j = 0; j < disabledLights.Count; j++)
					{
						if (disabledLights[j] != null)
						{
							disabledLights[j].enabled = true;
						}
					}
				}
			}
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
