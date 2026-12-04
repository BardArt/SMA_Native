using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using TValleCustomClases;
using UnityEngine;

namespace Assets.Base.Joints.Runtime.Sounds
{
	[RequireComponent(typeof(EmulatedSphereTrigger))]
	public class SoundOnEmulatedTrigger : CustomUpdatedMonobehaviourBase
	{
		public bool debugDraw;

		public float volume = 1f;

		public float checkCoolDown = 0.2f;

		public float playBackCoolDown = 0.2f;

		[SerializeField]
		private AudioSource m_source;

		[SerializeField]
		private AudioClip m_clip;

		private CoolDown m_CheckCoolDown = new CoolDown();

		private CoolDown m_PlayBackCoolDown = new CoolDown();

		private EmulatedSphereTrigger m_trigger;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_trigger = GetComponent<EmulatedSphereTrigger>();
			m_trigger.onEnter += M_trigger_onEnter;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_trigger)
			{
				m_trigger.onEnter -= M_trigger_onEnter;
			}
		}

		public override void OnUpdateEvent1()
		{
			if (!m_CheckCoolDown.isOn)
			{
				m_CheckCoolDown.ApplyNext(checkCoolDown);
				m_trigger.DoUpdate();
			}
		}

		private void M_trigger_onEnter(Collider obj)
		{
			if (!m_PlayBackCoolDown.isOn)
			{
				m_PlayBackCoolDown.ApplyNext(playBackCoolDown);
				m_source.PlayOneShot(m_clip, volume);
				_ = debugDraw;
			}
		}
	}
}
