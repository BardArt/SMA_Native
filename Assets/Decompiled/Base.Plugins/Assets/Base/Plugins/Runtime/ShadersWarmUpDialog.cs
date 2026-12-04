using System;
using System.Collections;
using UnityEngine;

namespace Assets.Base.Plugins.Runtime
{
	public class ShadersWarmUpDialog : MonoBehaviour
	{
		public Canvas canvas;

		public ShaderVariantCollection misShaders;

		private Coroutine m_Coroutine;

		private void Start()
		{
			if (misShaders == null)
			{
				throw new ArgumentNullException("misShaders", "misShaders null reference.");
			}
			if (canvas == null)
			{
				throw new ArgumentNullException("canvas", "canvas null reference.");
			}
		}

		public void DoWarmUp()
		{
			if (m_Coroutine == null)
			{
				m_Coroutine = StartCoroutine(IniciarProcesoCarga());
			}
		}

		private IEnumerator IniciarProcesoCarga()
		{
			canvas.gameObject.SetActive(value: true);
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			if (misShaders != null && !misShaders.isWarmedUp)
			{
				misShaders.WarmUp();
				yield return null;
			}
			yield return new WaitForEndOfFrame();
			m_Coroutine = null;
			canvas.gameObject.SetActive(value: false);
		}
	}
}
