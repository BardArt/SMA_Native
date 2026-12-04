using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class JointForceMotionsConstraintsAuto : JointForceMotionsConstraints
	{
		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.yieldFixedUpdate1;

		public GlobalUpdater.UpdateType updateEvent
		{
			get
			{
				return m_UpdateEvent;
			}
			set
			{
				m_UpdateEvent = value;
			}
		}

		public sealed override int updateEvent1Index => (int)m_UpdateEvent;

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			Fix();
		}
	}
}
