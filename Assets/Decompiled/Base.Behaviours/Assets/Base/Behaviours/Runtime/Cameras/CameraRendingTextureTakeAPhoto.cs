using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Base.Behaviours.Runtime.Cameras
{
	[RequireComponent(typeof(Camera))]
	public class CameraRendingTextureTakeAPhoto : AplicableCustomMonobehaviour
	{
		[SerializeField]
		private AudioSource m_shutterSound;

		public bool constantFlash = true;

		public bool scaleFlashWithSceneEmission = true;

		[SerializeField]
		private Light m_flash;

		[SerializeField]
		[ReadOnlyUI]
		private HDAdditionalLightData m_flashData;

		private Camera m_Camera;

		[SerializeField]
		private Texture2D m_current;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultIntensity;

		private Action m_TurnOffFlashDelegate;

		public Camera Camara => m_Camera;

		public int width => (m_Camera?.targetTexture.width).GetValueOrDefault();

		public int height => (m_Camera?.targetTexture.height).GetValueOrDefault();

		protected override void AwakeUnityEvent()
		{
			m_TurnOffFlashDelegate = TurnOffFlash;
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
			m_flashData = m_flash?.GetComponent<HDAdditionalLightData>();
			m_defaultIntensity = (m_flashData?.intensity).GetValueOrDefault();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_Camera?.targetTexture == null)
			{
				throw new InvalidOperationException();
			}
			if (constantFlash)
			{
				TurnOnFlash();
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (RenderTexture.active == m_Camera.targetTexture)
			{
				RenderTexture.active = null;
			}
			m_Camera.targetTexture = null;
			DestroyCurrent();
		}

		private void DestroyCurrent()
		{
			if (m_current != null)
			{
				UnityEngine.Object.Destroy(m_current);
			}
			m_current = null;
		}

		private Texture2D Create()
		{
			RenderTexture renderTexture = m_Camera?.targetTexture;
			bool linear = !GraphicsFormatUtility.IsSRGBFormat(renderTexture.graphicsFormat);
			return new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, mipChain: false, linear);
		}

		public bool TryTakeAPhoto(bool dummy = false)
		{
			DestroyCurrent();
			m_current = Create();
			return TryTakeAPhoto(ref m_current, dummy);
		}

		public void TurnOnFlash()
		{
			if (m_flash != null)
			{
				if (m_flashData != null)
				{
					m_flashData.intensity = scaleFlashWithSceneEmission
						? Singleton<Luces>.instance.modificableDeEmisionDeCamaraScreens.ModificarValor(m_defaultIntensity)
						: m_defaultIntensity;
				}
				m_flash.enabled = true;
			}
		}

		public bool TryTakeAPhoto(ref Texture2D target, bool dummy = false)
		{
			GlobalUpdater.instancia.CancelarInvocacionPorDelegado(m_TurnOffFlashDelegate);
			if (m_flash != null)
			{
				TurnOnFlash();
				if (!constantFlash)
				{
					GlobalUpdater.instancia.Invokar(m_TurnOffFlashDelegate, 0.01f);
				}
			}
			if (m_shutterSound != null)
			{
				m_shutterSound.Play();
			}
			if (!dummy)
			{
				if (m_Camera?.targetTexture == null)
				{
					return false;
				}
				if (target == null)
				{
					target = Create();
				}
				RenderTexture renderTexture = (RenderTexture.active = m_Camera.targetTexture);
				target.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
				target.Apply();
			}
			return true;
		}

		private void TurnOffFlash()
		{
			if (m_flash != null)
			{
				m_flash.enabled = false;
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Take a Photo"
			};
		}

		protected override void OnAplicar2()
		{
			TryTakeAPhoto();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Take a Photo and save to disk"
			};
		}

		protected override void OnAplicar3()
		{
			if (TryTakeAPhoto())
			{
				byte[] first = m_current.EncodeToPNG();
				string s = "test est oes uan prueba asdasda ";
				List<byte> list = new List<byte>(first.Concat(Encoding.UTF8.GetBytes(s)));
				RenderTexture targetTexture = m_Camera.targetTexture;
				string text = string.Format("{0}/screenshots/screen_{1}x{2}_{3}.png", Application.dataPath, targetTexture.width, targetTexture.height, DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
				File.WriteAllBytes(text, list.ToArray());
				Debug.Log($"Took screenshot to: {text}");
			}
		}
	}
}
