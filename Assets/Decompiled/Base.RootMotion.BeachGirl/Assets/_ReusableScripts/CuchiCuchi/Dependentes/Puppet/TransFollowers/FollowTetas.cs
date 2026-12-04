using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.TransFollowers
{
	[Obsolete("", true)]
	public class FollowTetas : MatrixFollowerGlobalUpdaterEvents
	{
		[SerializeField]
		private Side m_side;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_pezon;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_hand;

		private IIKUpdater m_ikUpdater;

		protected sealed override void EditorAdded()
		{
			base.EditorAdded();
			m_CustomUpdate = true;
			m_InitType = InitType.awake;
		}

		protected sealed override void AwakeUnityEvent()
		{
			m_ikUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_ikUpdater == null)
			{
				throw new ArgumentNullException("m_ikUpdater", "m_ikUpdater null reference.");
			}
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			string aName;
			switch (m_side)
			{
			case Side.L:
				aName = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.pezon.physcis.l;
				m_hand = componentEnRoot.GetBoneTransform(HumanBodyBones.LeftHand);
				break;
			case Side.R:
				aName = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.pezon.physcis.r;
				m_hand = componentEnRoot.GetBoneTransform(HumanBodyBones.RightHand);
				break;
			default:
				throw new ArgumentOutOfRangeException(m_side.ToString());
			}
			Transform boneTransform = componentEnRoot.GetBoneTransform(HumanBodyBones.Hips);
			m_pezon = boneTransform.FindDeepChild(aName);
			base.AwakeUnityEvent();
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_ikUpdater.onAllIKsUpdated += M_ikUpdater_iKsUpdated_AntesDePupppet;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_ikUpdater.onAllIKsUpdated -= M_ikUpdater_iKsUpdated_AntesDePupppet;
		}

		private void M_ikUpdater_iKsUpdated_AntesDePupppet(IIKUpdater obj)
		{
			Follow();
		}

		protected sealed override bool Following()
		{
			if ((bool)m_pezon)
			{
				return m_hand;
			}
			return false;
		}

		protected sealed override Matrix4x4 GetLocalToWorldMatrix()
		{
			Matrix4x4 identity = Matrix4x4.identity;
			identity.SetTRS(m_pezon.position, m_pezon.rotation, m_hand.lossyScale);
			return identity;
		}

		protected sealed override void FollowingValidarMatrix(ref Matrix4x4 matrix)
		{
		}

		protected sealed override void Followed()
		{
		}
	}
}
