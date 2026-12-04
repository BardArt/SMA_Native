using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/UI/Unity UI/Effects/Unity UI Scrollbar Enabler")]
	public class UnityUIScrollbarEnabler : MonoBehaviour
	{
		public RectTransform container;

		public RectTransform content;

		public GameObject scrollbar;

		private bool started;

		private bool isChecking;

		private void Start()
		{
			started = true;
			CheckScrollbar();
		}

		public void OnEnable()
		{
			if (started)
			{
				CheckScrollbar();
			}
		}

		public void OnDisable()
		{
			isChecking = false;
		}

		public void CheckScrollbar()
		{
			if (!isChecking && !(container == null) && !(content == null) && !(scrollbar == null))
			{
				StartCoroutine(CheckScrollbarAfterUIUpdate());
			}
		}

		private IEnumerator CheckScrollbarAfterUIUpdate()
		{
			isChecking = true;
			yield return null;
			scrollbar.SetActive(content.rect.height > container.rect.height);
			isChecking = false;
		}
	}
}
