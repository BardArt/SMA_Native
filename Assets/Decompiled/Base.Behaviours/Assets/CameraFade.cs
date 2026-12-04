using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets
{
	public sealed class CameraFade : AplicableCustomMonobehaviour
	{
		public int skipFrames;

		public float inPower = 3f;

		public float outPower = 3f;

		public float startAlpha = 1f;

		public Texture2D fadeTexture;

		public float fadeDuration = 2f;

		public int guiDepth = -1000;

		public bool fadeIntoScene = true;

		private float currentAlpha = 1f;

		private float currentDuration;

		private int fadeDirection = -1;

		private float targetAlpha;

		private float alphaDifference;

		private GUIStyle backgroundStyle = new GUIStyle();

		private Texture2D dummyTex;

		private Color alphaColor;

		private static WeakReference<Camera> m_lastMainCamera = new WeakReference<Camera>(null);

		private static WeakReference<CameraFade> m_lastFade = new WeakReference<CameraFade>(null);

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			dummyTex = new Texture2D(1, 1);
			dummyTex.SetPixel(0, 0, Color.clear);
			backgroundStyle.normal.background = fadeTexture;
			currentAlpha = startAlpha;
			if (fadeIntoScene)
			{
				FadeIn();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			SceneManager.sceneLoaded += OnSceneLoaded;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			if (base.isStared && !(base.gameObject.scene == scene) && fadeIntoScene)
			{
				skipFrames = 30;
				fadeDirection = 0;
				currentAlpha = 1f;
				alphaColor.a = currentAlpha;
				FadeIn(1f);
			}
		}

		public void OnGUI()
		{
			if (skipFrames <= 0 && ((fadeDirection == -1 && currentAlpha > targetAlpha) || (fadeDirection == 1 && currentAlpha < targetAlpha)))
			{
				currentAlpha += (float)fadeDirection * alphaDifference * (Time.deltaTime / currentDuration);
				currentAlpha = Mathf.Clamp01(currentAlpha);
			}
			skipFrames--;
			if (skipFrames < 0)
			{
				skipFrames = 0;
			}
			if (currentAlpha > 0f)
			{
				if (fadeDirection < 0)
				{
					alphaColor.a = currentAlpha.InPow(inPower);
				}
				else if (fadeDirection > 0)
				{
					alphaColor.a = currentAlpha.OutPow(outPower);
				}
				else
				{
					alphaColor.a = currentAlpha;
				}
				GUI.color = alphaColor;
				GUI.depth = guiDepth;
				GUI.Label(new Rect(-10f, -10f, Screen.width + 10, Screen.height + 10), dummyTex, backgroundStyle);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "FadeIn"
			};
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "FadeOut"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			FadeIn();
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			FadeOut();
		}

		public void FadeIn(float duration, float to)
		{
			currentDuration = duration;
			targetAlpha = to;
			alphaDifference = Mathf.Clamp01(currentAlpha - targetAlpha);
			fadeDirection = -1;
		}

		public void FadeIn()
		{
			FadeIn(fadeDuration, 0f);
		}

		public void FadeIn(float duration)
		{
			FadeIn(duration, 0f);
		}

		public void FadeOut(float duration, float to)
		{
			currentDuration = duration;
			targetAlpha = to;
			alphaDifference = Mathf.Clamp01(targetAlpha - currentAlpha);
			fadeDirection = 1;
		}

		public void FadeOut()
		{
			FadeOut(fadeDuration, 1f);
		}

		public void FadeOut(float duration)
		{
			FadeOut(duration, 1f);
		}

		public static void FadeInMain(float duration, float to)
		{
			GetInstance().FadeIn(duration, to);
		}

		public static void FadeInMain()
		{
			GetInstance().FadeIn();
		}

		public static void FadeInMain(float duration)
		{
			GetInstance().FadeIn(duration);
		}

		public static void FadeOutMain(float duration, float to)
		{
			GetInstance().FadeOut(duration, to);
		}

		public static void FadeOutMain()
		{
			GetInstance().FadeOut();
		}

		public static void FadeOutMain(float duration)
		{
			GetInstance().FadeOut(duration);
		}

		public static void UpdateMain()
		{
			GetInstance().OnGUI();
		}

		private static CameraFade RefreshReferences()
		{
			if (!m_lastMainCamera.TryGetTarget(out var target) || target == null || target != Camera.main)
			{
				target = Camera.main;
				m_lastMainCamera.SetTarget(target);
				m_lastFade.SetTarget(null);
			}
			if (!m_lastFade.TryGetTarget(out var target2) || target2 == null)
			{
				target2 = ((target != null) ? target.GetComponent<CameraFade>() : null);
				m_lastFade.SetTarget(target2);
			}
			return target2;
		}

		public static bool CanFade()
		{
			return RefreshReferences() != null;
		}

		public static CameraFade GetInstance()
		{
			CameraFade cameraFade = RefreshReferences();
			if (cameraFade == null)
			{
				Debug.LogError("No FadeInOut attached to the main camera.");
			}
			return cameraFade;
		}
	}
}
