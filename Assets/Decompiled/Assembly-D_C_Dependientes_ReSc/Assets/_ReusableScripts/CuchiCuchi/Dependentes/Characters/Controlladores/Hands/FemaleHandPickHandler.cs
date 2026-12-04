using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public class FemaleHandPickHandler : HandPickHandlerBase
	{
		private FemaleSkins m_FemaleSkins;

		[Header("Female")]
		[SerializeField]
		private HandHitSkin m_HandHitSkin;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleSkins = this.GetComponentEnRoot<FemaleSkins>();
			if (m_FemaleSkins == null)
			{
				throw new ArgumentNullException("m_FemaleSkins", "m_FemaleSkins null reference.");
			}
			if (!m_FemaleSkins.isStared)
			{
				m_FemaleSkins.stared += M_FemaleSkins_stared;
			}
			else
			{
				M_FemaleSkins_stared(m_FemaleSkins);
			}
		}

		private void M_FemaleSkins_stared(object sender)
		{
			switch (m_side)
			{
			case Side.L:
				m_HandHitSkin = m_FemaleSkins.hitSkins.partes.manos.l;
				break;
			case Side.R:
				m_HandHitSkin = m_FemaleSkins.hitSkins.partes.manos.r;
				break;
			default:
				throw new ArgumentOutOfRangeException(m_side.ToString());
			}
			InitFingers();
			SetUser(m_HandHitSkin.boneTarget, m_HandHitSkin.rigid, m_HandHitSkin.credorDeColliders);
		}

		public override CreadorDeCollidersParaManos GetHandColliders()
		{
			return m_HandHitSkin.credorDeColliders;
		}
	}
}
