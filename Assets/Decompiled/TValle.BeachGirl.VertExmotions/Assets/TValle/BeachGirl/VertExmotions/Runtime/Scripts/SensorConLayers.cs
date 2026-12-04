using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using Kalagaan;
using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	public sealed class SensorConLayers : CustomUpdatedMonobehaviourBase
	{
		public enum Layer
		{
			skin,
			ropa,
			ropaInterior,
			ropaExterior,
			subSkin
		}

		[SerializeField]
		private VertExmotionSensorBase[] m_sensores;

		public bool sensorsAreAlwaysDisabled;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshGeneralModsUpdate2;

		public IReadOnlyList<VertExmotionSensorBase> vertExmotionSensores => m_sensores;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_sensores = new VertExmotionSensorBase[typeof(Layer).GetEnumCount()];
			for (int i = 0; i < m_sensores.Length; i++)
			{
				m_sensores[i] = base.gameObject.AddComponent<VertExmotionSensorBase>();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			for (int i = 0; i < m_sensores.Length; i++)
			{
				m_sensores[i].enabled = !sensorsAreAlwaysDisabled;
			}
		}

		public VertExmotionSensorBase ObtenerSensor(Layer layer)
		{
			return m_sensores[(int)layer];
		}

		public override void OnUpdateEvent1()
		{
			for (int i = 0; i < m_sensores.Length; i++)
			{
				VertExmotionSensorBase vertExmotionSensorBase = m_sensores[i];
				if (vertExmotionSensorBase.enabled)
				{
					vertExmotionSensorBase.enabled = false;
				}
				vertExmotionSensorBase.UpdateSensor();
			}
		}
	}
}
