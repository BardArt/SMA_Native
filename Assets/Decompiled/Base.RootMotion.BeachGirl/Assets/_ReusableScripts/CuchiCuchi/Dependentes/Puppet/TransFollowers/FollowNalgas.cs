using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.TransFollowers
{
	[Obsolete("", true)]
	public class FollowNalgas : MatrixFollowerGlobalUpdaterEvents
	{
		[Range(0f, 1f)]
		public float transferenciaDeEscalaWiegth = 0.63f;

		[SerializeField]
		private Side m_side;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_nalgaPhysics;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_nalgaScaler;

		private IIKUpdater m_ikUpdater;

		private Vector3 m_deffScale;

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
			string aName;
			string aName2;
			switch (m_side)
			{
			case Side.L:
				aName = Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap.scaler.l;
				aName2 = Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap.physicsTrack.l;
				break;
			case Side.R:
				aName = Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap.scaler.r;
				aName2 = Singleton<MapasDeHuesos>.instance.mapas.nalgasBonesMap.physicsTrack.r;
				break;
			default:
				throw new ArgumentOutOfRangeException(m_side.ToString());
			}
			Transform boneTransform = this.GetComponentEnRoot<Animator>().GetBoneTransform(HumanBodyBones.Hips);
			m_nalgaPhysics = boneTransform.FindDeepChild(aName2);
			m_nalgaScaler = boneTransform.FindDeepChild(aName);
			m_deffScale = m_nalgaPhysics.localScale;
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
			if ((bool)m_nalgaPhysics)
			{
				return m_nalgaScaler;
			}
			return false;
		}

		protected sealed override Matrix4x4 GetLocalToWorldMatrix()
		{
			Matrix4x4 identity = Matrix4x4.identity;
			if (transferenciaDeEscalaWiegth == 1f)
			{
				identity.SetTRS(m_nalgaPhysics.position, m_nalgaPhysics.rotation, m_nalgaScaler.lossyScale);
			}
			else
			{
				identity.SetTRS(m_nalgaPhysics.position, m_nalgaPhysics.rotation, Vector3.Lerp(m_nalgaPhysics.lossyScale, m_nalgaScaler.lossyScale, transferenciaDeEscalaWiegth));
			}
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
