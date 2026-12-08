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

		public static bool ClaudeSeatOnFirstUse = true;

		public static bool ClaudeSkipUnreadLayers = true;

		public static int ClaudeLayersUpdated;

		public static int ClaudeLayersSkipped;

		private bool m_claudeParked;

		private bool m_claudeSeatPending;

		private bool m_claudeEverDriven;

		private int[] m_claudeLayerReaders;

		private bool[] m_claudeLayerSeatPending;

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
			if (m_claudeParked)
			{
				ClaudeSetParked(parked: true);
			}
		}

		public bool ClaudeSetParked(bool parked)
		{
			if (m_claudeEverDriven)
			{
				return false;
			}
			m_claudeParked = parked;
			if (m_sensores == null)
			{
				return false;
			}
			bool result = false;
			for (int i = 0; i < m_sensores.Length; i++)
			{
				VertExmotionSensorBase vertExmotionSensorBase = m_sensores[i];
				if (vertExmotionSensorBase != null && vertExmotionSensorBase.enabled == parked)
				{
					vertExmotionSensorBase.enabled = !parked;
					result = true;
				}
			}
			m_claudeSeatPending = parked;
			return result;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (sensorsAreAlwaysDisabled)
			{
				return;
			}
			for (int i = 0; i < m_sensores.Length; i++)
			{
				m_sensores[i].enabled = true;
			}
		}

		private void ClaudeEnsureReaderArrays()
		{
			if (m_claudeLayerReaders == null)
			{
				int num = ((m_sensores != null) ? m_sensores.Length : 5);
				m_claudeLayerReaders = new int[num];
				m_claudeLayerSeatPending = new bool[num];
			}
		}

		public void ClaudeAddReader(Layer layer)
		{
			ClaudeEnsureReaderArrays();
			int num = (int)layer;
			if ((uint)num < (uint)m_claudeLayerReaders.Length)
			{
				if (m_claudeLayerReaders[num] == 0)
				{
					m_claudeLayerSeatPending[num] = true;
				}
				m_claudeLayerReaders[num]++;
			}
		}

		public void ClaudeRemoveReader(Layer layer)
		{
			int num = (int)layer;
			if (m_claudeLayerReaders != null && (uint)num < (uint)m_claudeLayerReaders.Length && m_claudeLayerReaders[num] > 0)
			{
				m_claudeLayerReaders[num]--;
			}
		}

		public int ClaudeReaderCount(int layerIdx)
		{
			if (m_claudeLayerReaders != null && (uint)layerIdx < (uint)m_claudeLayerReaders.Length)
			{
				return m_claudeLayerReaders[layerIdx];
			}
			return 0;
		}

		public VertExmotionSensorBase ObtenerSensor(Layer layer)
		{
			return m_sensores[(int)layer];
		}

		public override void OnUpdateEvent1()
		{
			bool flag = m_claudeSeatPending && ClaudeSeatOnFirstUse;
			m_claudeSeatPending = false;
			m_claudeEverDriven = true;
			bool claudeSkipUnreadLayers = ClaudeSkipUnreadLayers;
			int[] claudeLayerReaders = m_claudeLayerReaders;
			bool[] claudeLayerSeatPending = m_claudeLayerSeatPending;
			for (int i = 0; i < m_sensores.Length; i++)
			{
				VertExmotionSensorBase vertExmotionSensorBase = m_sensores[i];
				if (vertExmotionSensorBase.enabled)
				{
					vertExmotionSensorBase.enabled = false;
				}
				if (claudeSkipUnreadLayers && (claudeLayerReaders == null || i >= claudeLayerReaders.Length || claudeLayerReaders[i] <= 0))
				{
					ClaudeLayersSkipped++;
					continue;
				}
				bool flag2 = false;
				if (claudeLayerSeatPending != null && i < claudeLayerSeatPending.Length && claudeLayerSeatPending[i])
				{
					claudeLayerSeatPending[i] = false;
					if (ClaudeSeatOnFirstUse)
					{
						flag2 = true;
					}
				}
				if (flag2 || flag)
				{
					vertExmotionSensorBase.ClaudeResetAtCurrentPose();
				}
				vertExmotionSensorBase.UpdateSensor();
				ClaudeLayersUpdated++;
			}
		}
	}
}
