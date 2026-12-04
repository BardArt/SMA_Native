using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Navigation
{
	public class StopNavigationOnTuchingHandTouch : CustomMonobehaviour
	{
		private FemaleSkins m_FemaleSkins;

		private SimpleFemaleNavigation m_SimpleFemaleNavigation;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleSkins = this.GetComponentEnRoot<FemaleSkins>();
			if (m_FemaleSkins == null)
			{
				throw new ArgumentNullException("m_FemaleSkins", "m_FemaleSkins null reference.");
			}
			m_SimpleFemaleNavigation = this.GetComponentEnRoot<SimpleFemaleNavigation>();
			if (m_SimpleFemaleNavigation == null)
			{
				throw new ArgumentNullException("m_SimpleFemaleNavigation", "m_SimpleFemaleNavigation null reference.");
			}
			m_FemaleSkins.stared += M_FemaleSkins_stared;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared && m_FemaleSkins.isStared)
			{
				Sub();
			}
		}

		private void M_FemaleSkins_stared(object sender)
		{
			Sub();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			DeSub();
		}

		private void Sub()
		{
			for (int i = 0; i < m_FemaleSkins.hitSkins.hitSkins.Count; i++)
			{
				HitSkin hitSkin = m_FemaleSkins.hitSkins.hitSkins[i] as HitSkin;
				if (!(hitSkin == null))
				{
					hitSkin.onCollisionEnter += Hs_onCollision;
					hitSkin.onCollisionStay += Hs_onCollision;
				}
			}
		}

		private void DeSub()
		{
			if (m_FemaleSkins == null)
			{
				return;
			}
			for (int i = 0; i < m_FemaleSkins.hitSkins.hitSkins.Count; i++)
			{
				HitSkin hitSkin = m_FemaleSkins.hitSkins.hitSkins[i] as HitSkin;
				if (!(hitSkin == null))
				{
					hitSkin.onCollisionEnter -= Hs_onCollision;
					hitSkin.onCollisionStay -= Hs_onCollision;
				}
			}
		}

		private void Hs_onCollision(Collision obj)
		{
			if ((m_SimpleFemaleNavigation.isNavigating || m_SimpleFemaleNavigation.isGoingToNavite) && obj.collider.gameObject.layer == ConfiguracionGlobal.layersStatic.touchingHand)
			{
				m_SimpleFemaleNavigation.Interrupt();
			}
		}
	}
}
