using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.UI.Modales.Globales;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Modales
{
	public class TemporalInfoDialog : CustomMonobehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_info;

		public float duration;

		public TextMeshProUGUI info => m_info;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_info == null)
			{
				throw new ArgumentNullException("m_info", "m_info null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (duration > 0f)
			{
				Invoke("CloseThis", duration);
			}
		}

		public void CloseThis()
		{
			if (Singleton<ModalWindow>.IsInScene)
			{
				Singleton<ModalWindow>.instance.Clear<TemporalInfoDialog>();
			}
		}
	}
}
