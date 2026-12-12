using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.BeachGirl.UI.Runtime.Globales
{
	internal sealed class FpsCounterOverlay : MonoBehaviour
	{
		private const double SamplePeriod = 0.5;

		private static FpsCounterOverlay Instance;
		private Text Label;
		private double SampleStartTime;
		private int SampleStartFrame;
		private int DisplayedFps;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Initialize()
		{
			if (Singleton<ConfiguracionGeneralDeGamePlay>.IsInScene)
			{
				var config = Singleton<ConfiguracionGeneralDeGamePlay>.instance;
				config.changed += ApplySetting;
				ApplySetting(config);
			}
		}

		private static void ApplySetting(ConfiguracionGeneralDeGamePlay Config)
		{
			var visible = Config.current.ShowFpsCounter;
			if (visible && Instance == null)
			{
				var root = new GameObject("FPS Counter", typeof(RectTransform), typeof(Canvas));
				DontDestroyOnLoad(root);
				Instance = root.AddComponent<FpsCounterOverlay>();
			}
			if (Instance != null)
			{
				Instance.gameObject.SetActive(visible);
			}
		}

		private void Awake()
		{
			var canvas = GetComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = short.MaxValue;

			Label = new GameObject("Value", typeof(RectTransform), typeof(Text), typeof(Shadow)).GetComponent<Text>();
			Label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			Label.fontSize = 14;
			Label.color = new Color32(178, 178, 178, 255);
			Label.alignment = TextAnchor.UpperRight;
			Label.raycastTarget = false;

			var rect = Label.rectTransform;
			rect.SetParent(transform, false);
			rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
			rect.anchoredPosition = new Vector2(-12f, -8f);
			rect.sizeDelta = new Vector2(64f, 20f);
		}

		private void OnEnable()
		{
			SampleStartTime = Time.unscaledTimeAsDouble;
			SampleStartFrame = Time.frameCount;
			DisplayedFps = -1;
			Label.text = string.Empty;
		}

		private void Update()
		{
			var time = Time.unscaledTimeAsDouble;
			var elapsed = time - SampleStartTime;
			if (elapsed < SamplePeriod)
			{
				return;
			}

			var frame = Time.frameCount;
			var fps = Mathf.RoundToInt((float)((frame - SampleStartFrame) / elapsed));
			SampleStartTime = time;
			SampleStartFrame = frame;
			if (fps != DisplayedFps)
			{
				DisplayedFps = fps;
				Label.text = fps.ToString();
			}
		}
	}
}
