using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts.Updaters;
using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	public abstract class SensoresDeCharacter : CustomUpdatedMonobehaviourBase
	{
		public delegate void SensoresAddedChangedHandler(IReadOnlyList<SensorData> estado, SensoresDeCharacter sender);

		public delegate void SensorLinkedChangedHandler(SensorData dataDeSensor, bool linked, SensoresDeCharacter sender);

		public abstract class Presupuesto
		{
			private float m_startTime;

			public abstract int count { get; }

			public float tiempoActivo => m_startTime - Time.time;

			public static void DebugDrawSensores(IReadOnlyList<SensorConLayers> sensores, Color color, bool isInflate)
			{
				for (int i = 0; i < sensores.Count; i++)
				{
					SensorConLayers sensorConLayers = sensores[i];
					for (int j = 0; j < sensorConLayers.vertExmotionSensores.Count; j++)
					{
						_ = sensorConLayers.vertExmotionSensores[j];
					}
				}
			}

			public void OnComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				m_startTime = Time.time;
				owner.ResetEstadoSensores();
				onComienza(owner, todosLosSensores);
			}

			public void Update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				update(owner, todosLosSensores);
			}

			public void OnTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores)
			{
				for (int i = 0; i < owner.m_sensoresDisponibles.Length; i++)
				{
					if (owner.m_sensoresDisponibles[i].enabled)
					{
						owner.m_sensoresDisponibles[i].enabled = false;
					}
				}
				owner.ResetEstadoSensores();
				onTermina(owner, todosLosSensores);
			}

			protected abstract void onComienza(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores);

			protected abstract void update(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores);

			protected abstract void onTermina(SensoresDeCharacter owner, IReadOnlyList<SensorConLayers> todosLosSensores);
		}

		[Serializable]
		public class SensorData
		{
			public SensorConLayers sensor;

			public SensorConLayers prev;

			public SensorConLayers next;

			public bool linked;

			public bool added;
		}

		[SerializeField]
		private List<SensorData> m_sensores = new List<SensorData>();

		private Transform m_sesonrsRoot;

		[SerializeField]
		[ReadOnlyUI]
		protected SensorConLayers[] m_sensoresDisponibles;

		protected Dictionary<SensorConLayers, int> m_indexDeSensor = new Dictionary<SensorConLayers, int>();

		[Obsolete("", true)]
		protected VertExmotionSensorUpdater[] m_sensoresDisponiblesUpdaters;

		public bool updateSensores = true;

		public bool updateSensoresProperties = true;

		[Header("Debug")]
		public bool debugDraw;

		public bool debugDrawInflate;

		private static List<SensorConLayers> m_linkedChangedTemp = new List<SensorConLayers>();

		public IReadOnlyList<SensorData> sensores => m_sensores;

		public IReadOnlyList<SensorConLayers> sensoresDisponibles => m_sensoresDisponibles;

		protected abstract int maxSensorCount { get; }

		public event SensoresAddedChangedHandler addedChanged;

		public event SensorLinkedChangedHandler linkedChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_sesonrsRoot == null)
			{
				m_sesonrsRoot = base.transform.GetSelfOrChildNotNull("Sensores");
			}
			List<SensorConLayers> list = m_sesonrsRoot.GetComponentsInChildren<SensorConLayers>().ToList();
			while (list.Count < maxSensorCount)
			{
				SensorConLayers sensorConLayers = m_sesonrsRoot.CreateChild("Sensor: " + (list.Count + 1), heredarLayer: true).gameObject.AddComponent<SensorConLayers>();
				sensorConLayers.sensorsAreAlwaysDisabled = true;
				list.Add(sensorConLayers);
				m_sensores.Add(new SensorData
				{
					sensor = sensorConLayers,
					added = false,
					linked = false
				});
			}
			for (int i = 0; i < m_sensores.Count; i++)
			{
				SensorData sensorData = m_sensores[i];
				sensorData.prev = (m_sensores.ContieneIndex(i - 1) ? m_sensores[i - 1].sensor : null);
				sensorData.next = (m_sensores.ContieneIndex(i + 1) ? m_sensores[i + 1].sensor : null);
			}
			m_sensoresDisponibles = list.ToArray();
			SensorConLayers[] array = m_sensoresDisponibles;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].enabled = false;
			}
			m_indexDeSensor = m_sensoresDisponibles.ToDictionary((SensorConLayers s) => s, (SensorConLayers s) => m_sensoresDisponibles.IndexOf(s));
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			UnityEngine.Object.Destroy(m_sesonrsRoot);
		}

		public void CambiarEstadoDeSensores(IReadOnlyList<SensorConLayers> sensors, bool linked, bool added)
		{
			try
			{
				bool flag = false;
				for (int i = 0; i < sensors.Count; i++)
				{
					SensorConLayers sensorConLayers = sensors[i];
					sensorConLayers.enabled = added;
					cambiarEstadoDeSensores(sensorConLayers, !i.IsLastIndex(sensors.Count) && linked, added, out var LinkedChanged, out var AddedChanged);
					flag = AddedChanged || flag;
					if (LinkedChanged)
					{
						m_linkedChangedTemp.Add(sensorConLayers);
					}
				}
				if (flag)
				{
					this.addedChanged?.Invoke(m_sensores, this);
				}
				else if (m_linkedChangedTemp.Count > 0)
				{
					for (int j = 0; j < m_linkedChangedTemp.Count; j++)
					{
						this.linkedChanged?.Invoke(m_sensores[m_indexDeSensor[m_linkedChangedTemp[j]]], linked, this);
					}
				}
			}
			finally
			{
				m_linkedChangedTemp.Clear();
			}
		}

		protected void CambiarEstadoDeSensores(SensorConLayers sensor, bool linked, bool added)
		{
			sensor.enabled = added;
			int index = m_indexDeSensor[sensor];
			cambiarEstadoDeSensores(sensor, linked, added, out var LinkedChanged, out var AddedChanged);
			if (AddedChanged)
			{
				this.addedChanged?.Invoke(m_sensores, this);
			}
			else if (LinkedChanged)
			{
				this.linkedChanged?.Invoke(m_sensores[index], linked, this);
			}
		}

		private void cambiarEstadoDeSensores(SensorConLayers sensor, bool linked, bool added, out bool LinkedChanged, out bool AddedChanged)
		{
			int index = m_indexDeSensor[sensor];
			SensorData sensorData = m_sensores[index];
			LinkedChanged = false;
			AddedChanged = false;
			if (linked != sensorData.linked && added)
			{
				LinkedChanged = true;
			}
			if (added != sensorData.added)
			{
				AddedChanged = true;
			}
			sensorData.linked = linked;
			sensorData.added = added;
		}

		public void ResetEstadoSensores()
		{
			CambiarEstadoDeSensores(m_sensoresDisponibles, linked: false, added: false);
		}

		internal void ResetEstadoSensores(IReadOnlyList<SensorConLayers> sensors)
		{
			CambiarEstadoDeSensores(sensors, linked: false, added: false);
		}
	}
}
