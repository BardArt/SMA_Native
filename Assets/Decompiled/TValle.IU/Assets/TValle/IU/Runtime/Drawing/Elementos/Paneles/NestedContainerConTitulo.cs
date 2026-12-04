using System;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles
{
	[RequireComponent(typeof(Image))]
	public class NestedContainerConTitulo : NestedContainer, IUIPanelConSuperiorPanel, IUIPanel, IUIElemento
	{
		[SerializeField]
		private Transform m_panelParaTitulo;

		[SerializeField]
		private Transform m_superiorPanel;

		public override Transform padreParaTitulos => m_panelParaTitulo;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_superiorPanel == null)
			{
				throw new ArgumentNullException("m_superiorPanel", "m_superiorPanel null reference.");
			}
			if (m_panelParaTitulo == null)
			{
				throw new ArgumentNullException("m_panelParaTitulo", "m_panelParaTitulo null reference.");
			}
		}

		public void CheckIsVisible()
		{
			if (!padreParaTitulos.gameObject.activeSelf && !base.padreParaControles.gameObject.activeSelf)
			{
				m_superiorPanel.gameObject.SetActive(value: false);
			}
			else
			{
				m_superiorPanel.gameObject.SetActive(value: true);
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
