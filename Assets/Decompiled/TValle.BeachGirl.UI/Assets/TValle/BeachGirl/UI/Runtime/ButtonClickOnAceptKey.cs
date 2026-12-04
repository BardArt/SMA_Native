using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Clases;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.BeachGirl.UI.Runtime
{
	[RequireComponent(typeof(Button))]
	public class ButtonClickOnAceptKey : MonoBehaviour
	{
		public enum Tipo
		{
			None,
			jumpAndSumit,
			sumit
		}

		public Tipo tipo;

		private bool m_jumpIsAceptar;

		private Button m_Button;

		private void Awake()
		{
			m_Button = GetComponent<Button>();
			switch (tipo)
			{
			case Tipo.None:
				Debug.LogError("No hay configuracion valida para boton: " + base.name, this);
				break;
			case Tipo.jumpAndSumit:
				m_jumpIsAceptar = true;
				break;
			case Tipo.sumit:
				m_jumpIsAceptar = false;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		private void Update()
		{
			if (!m_Button.enabled || !m_Button.interactable || !Singleton<GeneralInputProxy>.IsInScene)
			{
				return;
			}
			InputProxyVirtualesV2 virtualesUI = Singleton<GeneralInputProxy>.instance.virtualesUI;
			if (m_jumpIsAceptar)
			{
				if (virtualesUI.acepted)
				{
					m_Button.Select();
					m_Button.onClick.Invoke();
				}
			}
			else if (virtualesUI.aceptedIgnorandoJump)
			{
				m_Button.Select();
				m_Button.onClick.Invoke();
			}
		}
	}
}
