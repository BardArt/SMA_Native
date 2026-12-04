using System;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime
{
	public class MaleCharScaleChangedBroadCaster : CustomMonobehaviour
	{
		public delegate void ScaleChangedHandler(Vector3 last, Vector3 current, MaleCharScaleChangedBroadCaster sender);

		private Character m_character;

		private Vector3 m_lastLocalScale;

		public event ScaleChangedHandler scaleChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_character.stared += M_character_stared;
		}

		private void M_character_stared(object sender)
		{
			m_lastLocalScale = m_character.rootBoneTransform.localScale;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (GlobalUpdater.IsInScene)
			{
				GlobalUpdater.instancia.updatingIKs += Instancia_updatingIKs;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (GlobalUpdater.IsInScene)
			{
				GlobalUpdater.instancia.updatingIKs -= Instancia_updatingIKs;
			}
		}

		private void Instancia_updatingIKs()
		{
			if (!m_character.isStared)
			{
				return;
			}
			Vector3 localScale = m_character.rootBoneTransform.localScale;
			try
			{
				if (!ExtendedMonoBehaviour.AlmostEqual(m_lastLocalScale, localScale))
				{
					this.scaleChanged?.Invoke(m_lastLocalScale, localScale, this);
				}
			}
			finally
			{
				m_lastLocalScale = localScale;
			}
		}
	}
}
