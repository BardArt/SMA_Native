using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Assets
{
	public class ShowFps : MonoBehaviour
	{
		public Text text;

		public float fps;

		private void Start()
		{
			if (text == null)
			{
				throw new ArgumentNullException("text", "text null reference.");
			}
			if (Application.isEditor || Debug.isDebugBuild)
			{
				StartCoroutine(fpsS());
			}
			else
			{
				text.gameObject.SetActive(value: false);
			}
		}

		private IEnumerator fpsS()
		{
			WaitForSeconds w = new WaitForSeconds(0.5f);
			StringBuilder bu = new StringBuilder(30);
			while (true)
			{
				bu.Append("FPS = ");
				fps = 1f / Time.unscaledDeltaTime;
				bu.Append(fps);
				bu.Append(" | ms = ");
				bu.Append(Time.unscaledDeltaTime * 1000f);
				text.text = bu.ToString();
				yield return w;
				bu.Clear();
			}
		}
	}
}
