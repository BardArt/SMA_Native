using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Kalagaan;
using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	[RequireComponent(typeof(VertExmotionBase))]
	public sealed class LoadSensoresDeMainCharacter : CustomMonobehaviour
	{
		public SensorConLayers.Layer layer;

		public bool loadFromMainCharacter = true;

		public bool loadFromSelfCharacter;

		[SerializeField]
		[ReadOnlyUI]
		private SensoresDeCharacter m_currentMainCharSensores;

		[SerializeField]
		[ReadOnlyUI]
		private SensoresDeCharacter m_currentSelfCharSensores;

		private VertExmotionBase m_VertExmotion;

		private Dictionary<SensorConLayers, int> m_indexEnVertexMotionDeSensor = new Dictionary<SensorConLayers, int>();

		private readonly List<SensorConLayers> m_claudeClaimedSensors = new List<SensorConLayers>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_VertExmotion = GetComponent<VertExmotionBase>();
			m_currentSelfCharSensores = this.GetComponentEnRoot<SensoresDeCharacter>();
			if (m_currentSelfCharSensores != null)
			{
				m_currentSelfCharSensores.addedChanged += AddedChanged;
				m_currentSelfCharSensores.linkedChanged += LinkedChanged;
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (Singleton<CurrentMainChar>.IsInScene && Singleton<CurrentMainChar>.instance.main?.character != null)
			{
				Subscribe(Singleton<CurrentMainChar>.instance.main.character);
			}
			if (Singleton<CurrentMainChar>.IsInScene)
			{
				Singleton<CurrentMainChar>.instance.changed += Instance_changed;
			}
			if (m_indexEnVertexMotionDeSensor.Count > 0 && m_claudeClaimedSensors.Count == 0)
			{
				foreach (KeyValuePair<SensorConLayers, int> item in m_indexEnVertexMotionDeSensor)
				{
					SensorConLayers key = item.Key;
					if (key != null)
					{
						key.ClaudeAddReader(layer);
						m_claudeClaimedSensors.Add(key);
					}
				}
			}
			ClaudeAmbientFleshBootstrap.RequestScan();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Instance_changed(CurrentMainCharacter<CurrentMainChar, MainChar>.current, null, Singleton<CurrentMainChar>.instance);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<CurrentMainChar>.IsInScene)
			{
				Singleton<CurrentMainChar>.instance.changed -= Instance_changed;
			}
			UnSubscribe();
			ClaudeReleaseReaderClaims();
		}

		private void ClaudeReleaseReaderClaims()
		{
			for (int i = 0; i < m_claudeClaimedSensors.Count; i++)
			{
				SensorConLayers sensorConLayers = m_claudeClaimedSensors[i];
				if (sensorConLayers != null)
				{
					sensorConLayers.ClaudeRemoveReader(layer);
				}
			}
			m_claudeClaimedSensors.Clear();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			ClaudeReleaseReaderClaims();
			if (m_currentSelfCharSensores != null)
			{
				m_currentSelfCharSensores.addedChanged -= AddedChanged;
				m_currentSelfCharSensores.linkedChanged -= LinkedChanged;
			}
		}

		private void Subscribe(Character character)
		{
			m_currentMainCharSensores = character.GetComponent<SensoresDeCharacter>();
			if (m_currentMainCharSensores == null)
			{
				Debug.LogWarning("Current main char has no sensorsData", this);
				return;
			}
			m_currentMainCharSensores.addedChanged += AddedChanged;
			m_currentMainCharSensores.linkedChanged += LinkedChanged;
		}

		private void UnSubscribe()
		{
			if (m_currentMainCharSensores != null)
			{
				m_currentMainCharSensores.addedChanged -= AddedChanged;
				m_currentMainCharSensores.linkedChanged -= LinkedChanged;
			}
		}

		private void Instance_changed(MainChar nuevo, MainChar viejo, CurrentMainChar sender)
		{
			UnSubscribe();
			m_currentMainCharSensores = null;
			if (nuevo != null)
			{
				Subscribe(nuevo.character);
			}
			UpdateSensores();
		}

		private void LinkedChanged(SensoresDeCharacter.SensorData dataDeSensor, bool linked, SensoresDeCharacter sender)
		{
			if (this == null || dataDeSensor.sensor == null || (!loadFromMainCharacter && sender == m_currentMainCharSensores) || (!loadFromSelfCharacter && sender == m_currentSelfCharSensores))
			{
				return;
			}
			int index = m_indexEnVertexMotionDeSensor[dataDeSensor.sensor];
			if (!m_VertExmotion.m_sensorsLinks.ContieneIndex(index))
			{
				while (m_VertExmotion.m_sensorsLinks.Count < m_VertExmotion.Sensors.Count)
				{
					m_VertExmotion.m_sensorsLinks.Add(0f);
				}
			}
			if (linked)
			{
				m_VertExmotion.m_sensorsLinks[index] = 1f;
			}
			else
			{
				m_VertExmotion.m_sensorsLinks[index] = 0f;
			}
		}

		private void AddedChanged(IReadOnlyList<SensoresDeCharacter.SensorData> estado, SensoresDeCharacter sender)
		{
			if (!(this == null) && (loadFromMainCharacter || !(sender == m_currentMainCharSensores)) && (loadFromSelfCharacter || !(sender == m_currentSelfCharSensores)))
			{
				UpdateSensores();
			}
		}

		public void UpdateSensores()
		{
			ClaudeReleaseReaderClaims();
			for (int i = 0; i < m_VertExmotion.m_sensorsLinks.Count; i++)
			{
				m_VertExmotion.m_sensorsLinks[i] = 0f;
			}
			m_VertExmotion.Sensors.Clear();
			m_indexEnVertexMotionDeSensor.Clear();
			if (loadFromMainCharacter && m_currentMainCharSensores != null)
			{
				AddToVertexMotion(m_currentMainCharSensores);
			}
			if (loadFromSelfCharacter && m_currentSelfCharSensores != null)
			{
				AddToVertexMotion(m_currentSelfCharSensores);
			}
			if (TryGetComponent<ClaudeAmbientFleshSensors>(out var component))
			{
				component.Reconcile();
			}
		}

		private void AddToVertexMotion(SensoresDeCharacter sensoresDeCharacter)
		{
			for (int i = 0; i < sensoresDeCharacter.sensores.Count; i++)
			{
				SensoresDeCharacter.SensorData sensorData = sensoresDeCharacter.sensores[i];
				if (sensorData.added)
				{
					m_VertExmotion.AddSensor(sensorData.sensor.ObtenerSensor(layer), linked: false);
					m_indexEnVertexMotionDeSensor.Add(sensorData.sensor, m_VertExmotion.Sensors.Count - 1);
					if (base.isActiveAndEnabled)
					{
						sensorData.sensor.ClaudeAddReader(layer);
						m_claudeClaimedSensors.Add(sensorData.sensor);
					}
				}
			}
			for (int j = 0; j < sensoresDeCharacter.sensores.Count; j++)
			{
				SensoresDeCharacter.SensorData sensorData2 = sensoresDeCharacter.sensores[j];
				if (!sensorData2.added || !sensorData2.linked || !(sensorData2.sensor != null))
				{
					continue;
				}
				int index = m_indexEnVertexMotionDeSensor[sensorData2.sensor];
				if (!m_VertExmotion.m_sensorsLinks.ContieneIndex(index))
				{
					while (m_VertExmotion.m_sensorsLinks.Count < m_VertExmotion.Sensors.Count)
					{
						m_VertExmotion.m_sensorsLinks.Add(0f);
					}
				}
				if (sensorData2.linked)
				{
					m_VertExmotion.m_sensorsLinks[index] = 1f;
				}
			}
		}
	}
}
