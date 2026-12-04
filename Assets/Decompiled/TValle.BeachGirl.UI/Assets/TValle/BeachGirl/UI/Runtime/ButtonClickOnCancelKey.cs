using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.BeachGirl.UI.Runtime
{
	[RequireComponent(typeof(Button))]
	public class ButtonClickOnCancelKey : MonoBehaviour
	{
		private Button m_Button;

		private void Awake()
		{
			m_Button = GetComponent<Button>();
		}

		private void Update()
		{
			if (m_Button.enabled && m_Button.interactable && Singleton<GeneralInputProxy>.IsInScene && Singleton<GeneralInputProxy>.instance.virtualesUI.canceled)
			{
				m_Button.Select();
				m_Button.onClick.Invoke();
			}
		}
	}
}
