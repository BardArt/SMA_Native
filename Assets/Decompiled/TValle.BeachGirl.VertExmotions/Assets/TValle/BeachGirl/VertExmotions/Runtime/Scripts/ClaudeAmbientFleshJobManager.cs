using System;
using System.Collections.Generic;
using Kalagaan;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	public sealed class ClaudeAmbientFleshJobManager : MonoBehaviour
	{
		public static bool JobEnabled;

		private static ClaudeAmbientFleshJobManager s_instance;

		private readonly List<VertExmotionSensorBase> m_sensors = new List<VertExmotionSensorBase>();

		private readonly List<VertExmotionSensorBase> m_scratch = new List<VertExmotionSensorBase>();

		private TransformAccessArray m_transforms;

		private NativeArray<AmbientParams> m_params;

		private NativeArray<AmbientState> m_state;

		private int m_capacity;

		private int m_lastVersion = -1;

		private bool m_arraysValid;

		private bool m_wasEnabled;

		public static int LastSensorCount { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Bootstrap()
		{
			if (!(s_instance != null))
			{
				GameObject gameObject = new GameObject("ClaudeAmbientFleshJobManager");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				s_instance = gameObject.AddComponent<ClaudeAmbientFleshJobManager>();
			}
		}

		public static string StatusJson()
		{
			return "{\"jobEnabled\":" + (JobEnabled ? "true" : "false") + ",\"sensors\":" + LastSensorCount + "}";
		}

		private void EnsureArrays(int count)
		{
			if (m_arraysValid && m_capacity >= count && m_transforms.isCreated && m_transforms.length == count)
			{
				return;
			}
			DisposeArrays();
			if (count <= 0)
			{
				return;
			}
			int num = Mathf.Max(count, 16);
			m_params = new NativeArray<AmbientParams>(num, Allocator.Persistent);
			m_state = new NativeArray<AmbientState>(num, Allocator.Persistent);
			Transform[] array = new Transform[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = m_sensors[i].transform;
			}
			m_transforms = new TransformAccessArray(array);
			m_capacity = num;
			m_arraysValid = true;
		}

		private void ReleaseSensors()
		{
			for (int i = 0; i < m_sensors.Count; i++)
			{
				VertExmotionSensorBase vertExmotionSensorBase = m_sensors[i];
				if (vertExmotionSensorBase != null)
				{
					vertExmotionSensorBase.m_externallyDriven = false;
				}
			}
			m_sensors.Clear();
			LastSensorCount = 0;
		}

		private void DisposeArrays()
		{
			if (m_transforms.isCreated)
			{
				m_transforms.Dispose();
			}
			if (m_params.IsCreated)
			{
				m_params.Dispose();
			}
			if (m_state.IsCreated)
			{
				m_state.Dispose();
			}
			m_arraysValid = false;
			m_capacity = 0;
		}

		private static AmbientParams ReadParams(VertExmotionSensorBase sensor)
		{
			VertExmotionSensorBase.Parameter p = sensor.m_params;
			return new AmbientParams
			{
				motionFactor = p.translation.motionFactor,
				innerMaxDistance = p.translation.innerMaxDistance,
				outerMaxDistance = p.translation.outerMaxDistance,
				inflate = p.inflate,
				stretch = p.fx.stretch,
				stretchMinSpeed = p.fx.stretchMinSpeed,
				stretchMax = p.fx.stretchMax,
				damping = p.damping,
				bouncing = p.bouncing,
				torqueAmplitude = p.torque.amplitude,
				torqueMax = p.torque.max,
				torqueDamping = p.torque.damping,
				torqueBouncing = p.torque.bouncing,
				velocityHighPass = sensor.m_claudeVelocityHighPass,
				gravityInOut = new float2(p.translation.gravityInOut.x, p.translation.gravityInOut.y),
				globalSmooth = p.globalSmooth,
				rotationAngle = p.rotation.angle,
				rotationAxis = new float3(p.rotation.axis.x, p.rotation.axis.y, p.rotation.axis.z),
				worldOffset = new float3(p.translation.worldOffset.x, p.translation.worldOffset.y, p.translation.worldOffset.z),
				localOffset = new float3(p.translation.localOffset.x, p.translation.localOffset.y, p.translation.localOffset.z),
				timeScale = sensor.timeScale,
				teleportDistance = VertExmotionSensorBase.ClaudeTeleportDistance,
				teleportSpeed = VertExmotionSensorBase.ClaudeTeleportSpeed
			};
		}

		private void LateUpdate()
		{
			if (!JobEnabled || !ClaudeAmbientFleshSensors.ClaudeAmbientEnabled || VertExmotionSensorBase.ClaudeKill)
			{
				if (m_wasEnabled)
				{
					ReleaseSensors();
					DisposeArrays();
					m_wasEnabled = false;
				}
				return;
			}
			m_wasEnabled = true;

			int version = ClaudeAmbientFleshSensors.Version;
			bool flag = version != m_lastVersion || !m_arraysValid;
			if (!flag)
			{
				for (int i = 0; i < m_sensors.Count; i++)
				{
					if (m_sensors[i] == null)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				ReleaseSensors();
				m_scratch.Clear();
				ClaudeAmbientFleshSensors.CollectAllSensors(m_scratch);
				for (int j = 0; j < m_scratch.Count; j++)
				{
					VertExmotionSensorBase vertExmotionSensorBase = m_scratch[j];
					if (vertExmotionSensorBase != null && vertExmotionSensorBase.gameObject.activeInHierarchy)
					{
						m_sensors.Add(vertExmotionSensorBase);
						vertExmotionSensorBase.m_externallyDriven = true;
					}
				}
				m_lastVersion = version;
				DisposeArrays();
				EnsureArrays(m_sensors.Count);
			}

			int count = m_sensors.Count;
			LastSensorCount = count;
			if (count <= 0 || !m_arraysValid)
			{
				return;
			}

			for (int k = 0; k < count; k++)
			{
				m_params[k] = ReadParams(m_sensors[k]);
			}

			Vector3 g = Physics.gravity;
			AmbientSensorJob jobData = new AmbientSensorJob
			{
				dt = Time.deltaTime,
				gravity = new float3(g.x, g.y, g.z),
				Params = m_params,
				State = m_state
			};
			jobData.Schedule(m_transforms).Complete();

			for (int l = 0; l < count; l++)
			{
				VertExmotionSensorBase sensor = m_sensors[l];
				AmbientState st = m_state[l];
				sensor.m_center = new Vector3(st.center.x, st.center.y, st.center.z);
				sensor.m_motionDirection = new Vector3(st.motionDirection.x, st.motionDirection.y, st.motionDirection.z);
				sensor.m_lastMotionDirection = new Vector3(st.lastMotionDirection.x, st.lastMotionDirection.y, st.lastMotionDirection.z);
				sensor.m_sensorDirection = new Vector3(st.sensorDirection.x, st.sensorDirection.y, st.sensorDirection.z);
				sensor.m_motionTorqueForce = st.motionTorqueForce;
				sensor.m_torqueAxis = new Vector3(st.torqueAxis.x, st.torqueAxis.y, st.torqueAxis.z);
				sensor.m_centripetalForce = st.centripetalForce;
				sensor.m_speed = new Vector3(st.speed.x, st.speed.y, st.speed.z);
				sensor.m_lastSpeed = new Vector3(st.lastSpeed.x, st.lastSpeed.y, st.lastSpeed.z);
				sensor.m_speedStrech = new Vector3(st.speedStretch.x, st.speedStretch.y, st.speedStretch.z);
				sensor.m_stretch = st.stretch;
				sensor.m_lastPosition = new Vector3(st.lastPosition.x, st.lastPosition.y, st.lastPosition.z);
			}
		}

		private void OnDestroy()
		{
			ReleaseSensors();
			DisposeArrays();
			if (s_instance == this)
			{
				s_instance = null;
			}
		}
	}
}
