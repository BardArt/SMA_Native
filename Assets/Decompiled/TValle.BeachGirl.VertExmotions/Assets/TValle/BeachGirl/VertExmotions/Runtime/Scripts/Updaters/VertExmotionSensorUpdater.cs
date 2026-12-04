using Assets._ReusableScripts.Globales.Updater;
using Kalagaan;
using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts.Updaters
{
	[RequireComponent(typeof(VertExmotionSensorBase))]
	public sealed class VertExmotionSensorUpdater : CustomUpdatedMonobehaviourBase
	{
		public const GlobalUpdater.UpdateType updateEvent = GlobalUpdater.UpdateType.meshGeneralModsUpdate2;

		private VertExmotionSensorBase m_sensor;

		public bool sensorIsAlwaysDisabled;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshGeneralModsUpdate2;

		public VertExmotionSensorBase sensor => m_sensor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_sensor = GetComponent<VertExmotionSensorBase>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!sensorIsAlwaysDisabled && m_sensor != null)
			{
				m_sensor.enabled = true;
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_sensor.enabled)
			{
				m_sensor.enabled = false;
			}
			m_sensor.UpdateSensor();
		}
	}
}
