using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.UI
{
	[RequireComponent(typeof(Canvas))]
	public sealed class MainCanvas : Singleton<MainCanvas>
	{
		private Canvas m_MainCanvas;

		[SerializeField]
		private MsgFlotanteTemporal m_MsgFlotanteTemporal;

		public static Canvas main => Singleton<MainCanvas>.instance.m_MainCanvas;

		protected override void InitData(bool esEditorTime)
		{
			m_MainCanvas = GetComponent<Canvas>();
		}

		protected override void Awaking()
		{
			base.Awaking();
			if (m_MsgFlotanteTemporal == null)
			{
				throw new ArgumentNullException("m_MsgFlotanteTemporal", "m_MsgFlotanteTemporal null reference.");
			}
		}

		public void MostrartMsg(string title, string msg, float duracion, bool waitInFront, float? titleFontSize = null, float? msgFontSize = null, Action<object> OnTextClicked = null)
		{
			title = title.GetLocalizedText();
			msg = msg.GetLocalizedText();
			int siblingIndex = m_MainCanvas.transform.childCount - MsgFlotanteTemporal.count;
			MsgFlotanteTemporal msgFlotanteTemporal = UnityEngine.Object.Instantiate(m_MsgFlotanteTemporal, m_MainCanvas.transform);
			msgFlotanteTemporal.transform.SetSiblingIndex(siblingIndex);
			msgFlotanteTemporal.gameObject.SetActive(value: true);
			msgFlotanteTemporal.Mostrar(title, msg, duracion, waitInFront, titleFontSize, msgFontSize, OnTextClicked);
		}
	}
}
