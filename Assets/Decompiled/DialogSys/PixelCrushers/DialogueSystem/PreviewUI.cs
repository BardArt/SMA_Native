using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("")]
	public class PreviewUI : MonoBehaviour
	{
		public static void ShowMessage(string message, float duration, int lineOffset)
		{
			Canvas component = new GameObject("Editor Preview UI", typeof(Canvas), typeof(PreviewUI)).GetComponent<Canvas>();
			component.gameObject.tag = "EditorOnly";
			component.gameObject.hideFlags = HideFlags.DontSave;
			component.renderMode = RenderMode.ScreenSpaceOverlay;
			component.sortingOrder = 9999;
			Text component2 = new GameObject("Preview Text", typeof(Text), typeof(Outline)).GetComponent<Text>();
			component2.rectTransform.localPosition = new Vector3(component2.rectTransform.localPosition.x, component2.rectTransform.localPosition.y + (float)(20 * lineOffset), component2.rectTransform.localPosition.z);
			component2.alignment = TextAnchor.MiddleCenter;
			component2.transform.SetParent(component.transform, worldPositionStays: false);
			component2.rectTransform.anchorMin = Vector2.zero;
			component2.rectTransform.anchorMax = Vector2.one;
			component.GetComponent<PreviewUI>().ShowMessageOnInstance(message, duration);
		}

		public void ShowMessageOnInstance(string message, float duration)
		{
			StartCoroutine(ShowMessageOnInstanceCoroutine(message, duration));
		}

		public IEnumerator ShowMessageOnInstanceCoroutine(string message, float duration)
		{
			Text componentInChildren = GetComponentInChildren<Text>();
			if (!(componentInChildren == null))
			{
				componentInChildren.text = message;
				float num = (Mathf.Approximately(0f, duration) ? 2f : duration);
				float endTime = Time.realtimeSinceStartup + num;
				while (Time.realtimeSinceStartup < endTime)
				{
					yield return null;
				}
				if (Application.isEditor && !Application.isPlaying)
				{
					Object.DestroyImmediate(base.gameObject);
				}
				else
				{
					Object.Destroy(base.gameObject);
				}
			}
		}
	}
}
