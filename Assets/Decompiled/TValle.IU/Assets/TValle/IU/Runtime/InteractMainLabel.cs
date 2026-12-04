using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime
{
	public class InteractMainLabel : Singleton<InteractMainLabel>
	{
		[SerializeField]
		private TextMeshProUGUI m_textMeshPro;

		public TextMeshProUGUI label => m_textMeshPro;

		protected override void Awaking()
		{
			base.Awaking();
			if (m_textMeshPro == null)
			{
				throw new ArgumentNullException("m_textMeshPro", "m_textMeshPro null reference.");
			}
		}
	}
}
