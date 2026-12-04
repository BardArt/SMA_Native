using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.UI
{
	[RequireComponent(typeof(Canvas))]
	public class SetMainCharCameraToCanvas : CustomMonobehaviour
	{
		private Canvas m_Canvas;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_Canvas = GetComponent<Canvas>();
			while (Singleton<CurrentMainChar>.instance?.camara?.camara == null)
			{
				yield return null;
			}
			SetCameraToCanvas();
		}

		public void SetCameraToCanvas()
		{
			m_Canvas.worldCamera = Singleton<CurrentMainChar>.instance.camara.camara;
		}
	}
}
