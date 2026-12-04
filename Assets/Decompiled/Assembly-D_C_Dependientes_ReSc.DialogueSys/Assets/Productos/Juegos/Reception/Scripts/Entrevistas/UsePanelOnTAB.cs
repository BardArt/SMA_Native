using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[RequireComponent(typeof(PanelUsable))]
	public class UsePanelOnTAB : CustomMonobehaviour
	{
		private PanelUsable m_PanelUsable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PanelUsable = GetComponent<PanelUsable>();
		}

		private void Update()
		{
			if (!Singleton<PlayerInputProxy>.instance.virtualesUI.tab)
			{
				return;
			}
			if (!m_PanelUsable.PanelOfModel.isShowing)
			{
				m_PanelUsable.OnUsado(CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.bodyAnimator?.transform);
				return;
			}
			CerrableAttribute.Accion accion = (Attribute.GetCustomAttribute(m_PanelUsable.PanelOfModel.GetLastDrawModel().GetType(), typeof(CerrableAttribute)) as CerrableAttribute)?.accion ?? CerrableAttribute.Accion.destruir;
			switch (accion)
			{
			case CerrableAttribute.Accion.destruir:
				m_PanelUsable.PanelOfModel.Clear();
				break;
			case CerrableAttribute.Accion.ocultar:
				m_PanelUsable.PanelOfModel.Hide();
				break;
			default:
				throw new ArgumentOutOfRangeException(accion.ToString());
			}
		}
	}
}
