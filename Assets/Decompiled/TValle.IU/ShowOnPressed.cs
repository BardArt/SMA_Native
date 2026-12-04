using System;
using UnityEngine;
using UnityEngine.UI;

public class ShowOnPressed : MonoBehaviour
{
	[SerializeField]
	private Toggle m_Toggle;

	[SerializeField]
	private Graphic m_Graphic;

	private void Start()
	{
		if (m_Toggle == null)
		{
			throw new ArgumentNullException("m_Toggle", "m_Toggle null reference.");
		}
	}

	private void Update()
	{
		m_Graphic.enabled = m_Toggle.isOn;
	}
}
