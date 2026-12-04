using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandFade : SequencerCommand
	{
		private const float SmoothMoveCutoff = 0.05f;

		private string direction;

		private float duration;

		private Color color;

		private bool fadeIn;

		private float startTime;

		private float endTime;

		private Canvas faderCanvas;

		private Image faderImage;

		public void Start()
		{
			direction = GetParameter(0);
			duration = GetParameterAsFloat(1, 0f);
			color = Tools.WebColor(GetParameter(2, "#000000"));
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: Fade({1}, {2}, {3})", "Dialogue System", direction, duration, color));
			}
			if (duration > 0.05f)
			{
				faderCanvas = new GameObject("Fader", typeof(Canvas)).GetComponent<Canvas>();
				faderCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
				faderCanvas.sortingOrder = 9999;
				faderImage = new GameObject("Fader Image", typeof(Image)).GetComponent<Image>();
				faderImage.transform.SetParent(faderCanvas.transform, worldPositionStays: false);
				faderImage.rectTransform.anchorMin = Vector2.zero;
				faderImage.rectTransform.anchorMax = Vector2.one;
				faderImage.sprite = null;
				startTime = DialogueTime.time;
				endTime = startTime + duration;
				fadeIn = string.Equals(direction, "in", StringComparison.OrdinalIgnoreCase);
				if (fadeIn)
				{
					faderImage.color = new Color(color.r, color.g, color.b, 1f);
				}
				else
				{
					faderImage.color = new Color(color.r, color.g, color.b, 0f);
				}
			}
			else
			{
				Stop();
			}
		}

		public void Update()
		{
			if (DialogueTime.time < endTime && faderImage != null)
			{
				float num = (DialogueTime.time - startTime) / duration;
				float a = ((!fadeIn) ? num : (1f - num));
				faderImage.color = new Color(color.r, color.g, color.b, a);
			}
			else
			{
				Stop();
			}
		}

		public void OnDestroy()
		{
			if (faderCanvas != null)
			{
				UnityEngine.Object.Destroy(faderCanvas.gameObject);
			}
		}
	}
}
