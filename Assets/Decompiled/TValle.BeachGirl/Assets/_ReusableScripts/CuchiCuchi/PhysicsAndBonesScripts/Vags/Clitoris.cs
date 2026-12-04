using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Vagis;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags
{
	public class Clitoris : CustomUpdatedMonobehaviourBase
	{
		private ClitorisPhysics m_ClitorisPhysics;

		public ClitorisCollider clitorisCollider => clitorisPhysics.clitorisCollider;

		public ClitorisPhysics clitorisPhysics => m_ClitorisPhysics;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.holeExtras;
			});
			m_ClitorisPhysics = this.GetComponentNotNull<ClitorisPhysics>();
			m_ClitorisPhysics.SetManualStart();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ClitorisPhysics.ManualStart();
		}
	}
}
