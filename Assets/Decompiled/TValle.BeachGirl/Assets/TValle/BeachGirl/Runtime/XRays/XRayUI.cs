using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.BeachGirl.Runtime.XRays
{
	public abstract class XRayUI : CustomMonobehaviour
	{
		[SerializeField]
		private Image m_blockedImage;

		[SerializeField]
		private RawImage m_xRayImage;

		public Image blockedImage => m_blockedImage;

		public RawImage xRayImage => m_xRayImage;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_blockedImage == null)
			{
				throw new ArgumentNullException("m_blockedImage", "m_blockedImage null reference.");
			}
			if (m_xRayImage == null)
			{
				throw new ArgumentNullException("m_xRayImage", "m_xRayImage null reference.");
			}
		}
	}
}
