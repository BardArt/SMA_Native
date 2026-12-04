using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Puppet.Ootii
{
	public class CambiarUpdateTypeSegunBehaviourPuppetMapping : CustomUpdatedMonobehaviourBase
	{
		private ActorBodyShapeReUpdater m_ActorBodyShapeReUpdater;

		private BehaviourPuppet m_BehaviourPuppet;

		private BehaviourPuppet.NormalMode? m_last;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_BehaviourPuppet = this.GetComponentEnRoot<BehaviourPuppet>();
			m_ActorBodyShapeReUpdater = this.GetComponentEnRoot<ActorBodyShapeReUpdater>();
			if (m_BehaviourPuppet == null)
			{
				throw new ArgumentNullException("m_BehaviourPuppet", "m_BehaviourPuppet null reference.");
			}
			if (m_ActorBodyShapeReUpdater == null)
			{
				throw new ArgumentNullException("m_ActorBodyShapeReUpdater", "m_ActorBodyShapeReUpdater null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			BehaviourPuppet.NormalMode normalMode = m_BehaviourPuppet.masterProps.normalMode;
			if (!m_last.HasValue || normalMode != m_last.Value)
			{
				m_last = normalMode;
				switch (normalMode)
				{
				case BehaviourPuppet.NormalMode.Active:
					m_ActorBodyShapeReUpdater.updateEvent = GlobalUpdater.UpdateType.lateUpdateBeforePupetMaster;
					m_ActorBodyShapeReUpdater.UpdateEventType();
					break;
				case BehaviourPuppet.NormalMode.Unmapped:
				case BehaviourPuppet.NormalMode.Kinematic:
					m_ActorBodyShapeReUpdater.updateEvent = GlobalUpdater.UpdateType.lateUpdateAfterMalePupetMaster;
					m_ActorBodyShapeReUpdater.UpdateEventType();
					break;
				default:
					throw new ArgumentOutOfRangeException(m_BehaviourPuppet.masterProps.normalMode.ToString());
				}
			}
		}
	}
}
