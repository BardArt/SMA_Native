using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Ropa
{
	public class ToggleMalePenisUserController : CustomUpdatedMonobehaviourBase
	{
		public bool toggle;

		public bool toggleShift;

		[SerializeField]
		private bool m_pantalonesPuestos = true;

		[SerializeField]
		private bool m_camisaPuesta = true;

		private IRopaManager m_IRopaManager;

		private Penis m_penis;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IRopaManager = this.GetComponentEnCharacter<IRopaManager>();
			m_penis = this.GetComponentEnCharacter<Penis>();
			if (m_IRopaManager == null)
			{
				throw new ArgumentNullException("m_IRopaManager", "m_IRopaManager null reference.");
			}
			if (m_penis == null)
			{
				throw new ArgumentNullException("m_penis", "m_penis null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			InputProxyVirtualesV2 characterActions = Singleton<PlayerInputProxy>.instance.characterActions;
			toggle = characterActions.togglingPenis;
			toggleShift = characterActions.goingFaster;
			try
			{
				if (toggle)
				{
					bool pantalonesPuestos = m_pantalonesPuestos;
					bool camisaPuesta = m_camisaPuesta;
					if (toggleShift)
					{
						m_camisaPuesta = !m_camisaPuesta;
					}
					else if (pantalonesPuestos && m_penis?.isPenetrating == true)
					{
						m_pantalonesPuestos = false;
					}
					else
					{
						m_pantalonesPuestos = !m_pantalonesPuestos;
					}
					if (pantalonesPuestos != m_pantalonesPuestos)
					{
						m_IRopaManager.OcultarPiezasCubriendo(RopaCubre.pene, !m_pantalonesPuestos);
					}
					if (camisaPuesta != m_camisaPuesta)
					{
						m_IRopaManager.OcultarPiezasCubriendo((RopaCubre)(-1), !m_camisaPuesta);
					}
				}
			}
			finally
			{
				toggle = false;
				toggleShift = false;
			}
		}
	}
}
