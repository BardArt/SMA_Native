using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	[RequireComponent(typeof(INombrable))]
	public class TextMeshProLocalizator : CustomMonobehaviour
	{
		private TextMeshProUGUI m_textUI;

		private INombrable m_nombrable;

		private string m_original;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_textUI = GetComponent<TextMeshProUGUI>();
			m_nombrable = GetComponent<INombrable>();
			m_original = m_textUI.text;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_nombrable.TryGetNombre(out var nombre))
			{
				m_textUI.text = nombre;
			}
			else
			{
				m_textUI.text = m_original;
			}
		}
	}
}
