using System;
using UnityEngine;

namespace Kalagaan
{
	public class VertExmotionSensorBase : MonoBehaviour
	{
		[Serializable]
		public class Parameter
		{
			[Serializable]
			public class Translation
			{
				[SerializeField]
				[Obsolete("This is an obsolete attribute, use motionFactor instead.")]
				public float amplitudeMultiplier = 1f;

				public float outerMaxDistance = 1f;

				public float innerMaxDistance = 1f;

				public bool axisLimits;

				public Vector3 axisOuterMaxDistance = Vector3.one;

				public Vector3 axisInnerMaxDistance = Vector3.one;

				public Vector3 worldOffset = Vector3.zero;

				public Vector3 localOffset = Vector3.zero;

				public Vector2 gravityInOut = Vector2.zero;

				public float motionFactor
				{
					get
					{
						return amplitudeMultiplier;
					}
					set
					{
						amplitudeMultiplier = value;
					}
				}
			}

			[Serializable]
			public class Rotation
			{
				public float angle;

				public Vector3 axis = Vector3.forward;
			}

			[Serializable]
			public class Torque
			{
				public float amplitude;

				public float smooth;

				public float max;

				public float damping;

				public float bouncing;
			}

			[Serializable]
			public class FX
			{
				public float stretch;

				public float stretchMax = 1f;

				public float stretchMinSpeed;

				public float squash;
			}

			public Translation translation = new Translation();

			public Rotation rotation = new Rotation();

			public Torque torque = new Torque();

			public FX fx = new FX();

			public float power = 1f;

			public float inflate;

			public Vector3 scale = Vector3.one;

			public float damping = 1f;

			public float bouncing = 1f;

			public float globalSmooth;
		}

		[HideInInspector]
		public string className = "VertExmotionSensor";

		[HideInInspector]
		public Transform m_parent;

		public VertExmotionSensorBase m_parentSensor;

		public float m_envelopRadius = 1f;

		[HideInInspector]
		public Vector3 m_center;

		[HideInInspector]
		public Vector3 m_motionDirection;

		[HideInInspector]
		public float m_motionTorqueForce;

		[HideInInspector]
		public Vector3 m_torqueAxis;

		[HideInInspector]
		public float m_centripetalForce;

		[HideInInspector]
		public Vector3 m_collision = Vector3.zero;

		public Parameter m_params = new Parameter();

		[HideInInspector]
		public float m_pidTime = 2f;

		public PID_V3 m_pid = new PID_V3();

		[HideInInspector]
		public int m_layerID;

		public bool m_executeOnLateUpdate = true;

		public Vector3 m_sensorDirection;

		public Vector3 m_lastPosition;

		public Vector3 m_lastMotionDirection = Vector3.zero;

		public PID m_torqueForcePID = new PID();

		public PID_V3 m_torqueAxisPID = new PID_V3();

		private Vector3 m_lastForward;

		private Vector3 m_lastRight;

		public Vector3 m_speed = Vector3.zero;

		public Vector3 m_lastSpeed = Vector3.zero;

		public Vector3 m_speedStrech = Vector3.zero;

		public Vector3 m_accStretch = Vector3.zero;

		public float m_stretch;

		public Transform m_motionReference;

		public bool m_oldScaleFactorFixed;

		private bool m_unscaledTime;

		[NonSerialized]
		public bool m_externallyDriven;

		[NonSerialized]
		public float m_claudeVelocityHighPass;

		[NonSerialized]
		private Vector3 m_claudeSpeedAvg;

		public static bool ClaudeKill;

		public static bool ClaudeFastStaticSensor = true;

		[NonSerialized]
		private bool m_claudeUsedFastStatic;

		public static float ClaudeTeleportDistance = 0.25f;

		public static float ClaudeTeleportSpeed = 10f;

		public float timeScale
		{
			get
			{
				return m_pid.timeScale;
			}
			set
			{
				m_pid.timeScale = value;
			}
		}

		public bool unscaledTime
		{
			get
			{
				return m_unscaledTime;
			}
			set
			{
				m_pid.unscaledTime = value;
				m_unscaledTime = value;
			}
		}

		public float time
		{
			get
			{
				if (!m_unscaledTime)
				{
					return Time.time;
				}
				return Time.unscaledTime;
			}
		}

		public float deltaTime
		{
			get
			{
				if (!m_unscaledTime)
				{
					return Time.deltaTime;
				}
				return Time.unscaledDeltaTime;
			}
		}

		public void Awake()
		{
			if (m_parent != null)
			{
				base.transform.parent = m_parent;
			}
		}

		public void Start()
		{
			if (m_motionReference == null)
			{
				m_lastPosition = base.transform.position;
			}
			else
			{
				m_lastPosition = m_motionReference.InverseTransformPoint(base.transform.position);
			}
			m_sensorDirection = Vector3.zero;
			m_motionDirection = Vector3.zero;
			ResetMotion();
		}

		public void Update()
		{
			if (!m_executeOnLateUpdate)
			{
				UpdateSensor();
			}
		}

		public void LateUpdate()
		{
			if (m_executeOnLateUpdate)
			{
				UpdateSensor();
			}
		}

		public void UpdateSensor()
		{
			if (ClaudeKill || m_externallyDriven)
			{
				return;
			}
			if (ClaudeFastStaticSensor && m_claudeVelocityHighPass <= 0f && m_parentSensor == null && m_params.translation.amplitudeMultiplier == 0f && m_params.torque.amplitude == 0f && m_params.torque.max == 0f && m_params.fx.stretch == 0f && m_params.rotation.angle == 0f && m_params.globalSmooth == 0f && m_params.translation.gravityInOut.x == 0f && m_params.translation.gravityInOut.y == 0f && m_params.translation.worldOffset.sqrMagnitude == 0f && m_params.translation.localOffset.sqrMagnitude == 0f && m_collision.sqrMagnitude < 1E-08f && m_sensorDirection.sqrMagnitude < 1E-08f && m_lastMotionDirection.sqrMagnitude < 1E-08f && m_speedStrech.sqrMagnitude < 1E-08f && m_stretch == 0f && m_motionTorqueForce == 0f)
			{
				Vector3 position = base.transform.position;
				m_center = position;
				m_centripetalForce = m_params.inflate;
				m_motionDirection = Vector3.zero;
				m_motionTorqueForce = 0f;
				m_torqueAxis = Vector3.zero;
				m_stretch = 0f;
				m_speedStrech = Vector3.zero;
				m_lastPosition = ((m_motionReference == null) ? position : m_motionReference.InverseTransformPoint(position));
				m_claudeUsedFastStatic = true;
				return;
			}
			if (m_claudeUsedFastStatic)
			{
				m_claudeUsedFastStatic = false;
				m_lastForward = base.transform.forward;
				m_lastRight = base.transform.right;
			}
			if (m_claudeVelocityHighPass > 0f && m_motionReference == null)
			{
				float magnitude = (base.transform.position - m_lastPosition).magnitude;
				if (magnitude > ClaudeTeleportDistance && (deltaTime <= 0f || magnitude / deltaTime > ClaudeTeleportSpeed))
				{
					ClaudeResetAtCurrentPose();
				}
			}
			float scaleFactor = VertExmotionBase.GetScaleFactor(base.transform);
			m_center = base.transform.position;
			m_pid.m_params.kp = m_params.damping;
			m_pid.m_params.ki = m_params.bouncing;
			if (deltaTime * m_pid.m_pidX.m_timeScale > 0f)
			{
				if (m_motionReference == null)
				{
					m_speed = (m_lastPosition - base.transform.position) / (deltaTime * m_pid.m_pidX.m_timeScale);
				}
				else
				{
					m_speed = (m_lastPosition - m_motionReference.InverseTransformPoint(base.transform.position)) / (deltaTime * m_pid.m_pidX.m_timeScale);
				}
			}
			if (m_claudeVelocityHighPass > 0f && deltaTime > 0f)
			{
				float t2 = Mathf.Clamp01(1f - Mathf.Exp((0f - deltaTime) / m_claudeVelocityHighPass));
				m_claudeSpeedAvg = Vector3.Lerp(m_claudeSpeedAvg, m_speed, t2);
				m_speed -= m_claudeSpeedAvg;
			}
			if (m_speed.magnitude > m_params.fx.stretchMinSpeed)
			{
				m_speedStrech = Vector3.Lerp(m_speedStrech, m_speed.normalized * (m_speed.magnitude - m_params.fx.stretchMinSpeed), deltaTime * 2f * timeScale);
			}
			else
			{
				m_speedStrech = Vector3.Lerp(m_speedStrech, Vector3.zero, deltaTime * 2f * timeScale);
			}
			m_speedStrech = Vector3.ClampMagnitude(m_speedStrech, m_params.fx.stretchMax);
			if (Vector3.Dot(m_speed.normalized, m_lastSpeed.normalized) > 0f)
			{
				m_stretch = Mathf.Lerp(m_stretch, m_params.fx.stretch, deltaTime * 10f * timeScale);
			}
			else
			{
				m_stretch = Mathf.Lerp(m_stretch, 0f, deltaTime * 1f * timeScale);
			}
			if (m_params.translation.axisLimits)
			{
				m_pid.m_useGlobalParameters = false;
				m_pid.m_pidX.m_params.limits.x = 0f - m_params.translation.axisInnerMaxDistance.x;
				m_pid.m_pidX.m_params.limits.y = m_params.translation.axisOuterMaxDistance.x;
				m_pid.m_pidY.m_params.limits.x = 0f - m_params.translation.axisInnerMaxDistance.y;
				m_pid.m_pidY.m_params.limits.y = m_params.translation.axisOuterMaxDistance.y;
				m_pid.m_pidZ.m_params.limits.x = 0f - m_params.translation.axisInnerMaxDistance.z;
				m_pid.m_pidZ.m_params.limits.y = m_params.translation.axisOuterMaxDistance.z;
				m_pid.m_target = base.transform.InverseTransformVector(m_speed) * m_params.translation.motionFactor * 0.1f;
				m_pid.m_target.x = Mathf.Clamp(m_pid.m_target.x, m_pid.m_pidX.m_params.limits.x, m_pid.m_pidX.m_params.limits.y);
				m_pid.m_target.y = Mathf.Clamp(m_pid.m_target.y, m_pid.m_pidY.m_params.limits.x, m_pid.m_pidY.m_params.limits.y);
				m_pid.m_target.z = Mathf.Clamp(m_pid.m_target.z, m_pid.m_pidZ.m_params.limits.x, m_pid.m_pidZ.m_params.limits.y);
				m_sensorDirection = base.transform.TransformVector(m_pid.Compute(base.transform.InverseTransformVector(m_sensorDirection)));
			}
			else
			{
				float t = (Vector3.Dot(base.transform.forward, m_sensorDirection.normalized) + 1f) * 0.5f;
				float num = Mathf.Lerp(m_params.translation.innerMaxDistance, m_params.translation.outerMaxDistance, t) * scaleFactor;
				m_pid.m_useGlobalParameters = true;
				m_pid.m_params.limits.x = 0f - num;
				m_pid.m_params.limits.y = num;
				m_pid.m_target = m_speed * m_params.translation.motionFactor * 0.1f;
				m_pid.m_target = Vector3.ClampMagnitude(m_pid.m_target, num);
				m_sensorDirection = m_pid.Compute(m_sensorDirection);
			}
			m_torqueAxis = Vector3.zero;
			m_motionTorqueForce = 0f;
			float num2 = 0f;
			if (Time.deltaTime > 0f)
			{
				num2 = Vector3.Angle(m_lastRight, base.transform.right) / Time.deltaTime;
			}
			m_torqueForcePID.m_params.kp = m_params.torque.damping;
			m_torqueForcePID.m_params.ki = m_params.torque.bouncing;
			m_torqueForcePID.m_target = num2 * m_params.torque.amplitude;
			m_torqueForcePID.m_target = Mathf.Clamp(m_torqueForcePID.m_target, 0f - m_params.torque.max, m_params.torque.max);
			m_motionTorqueForce = m_torqueForcePID.Compute(m_motionTorqueForce);
			m_motionTorqueForce = Mathf.Clamp(m_motionTorqueForce, 0f - m_params.torque.max, m_params.torque.max);
			Vector3 target = Vector3.Cross(m_lastForward, base.transform.forward) + Vector3.Cross(m_lastRight, base.transform.right);
			target.Normalize();
			m_torqueAxisPID.m_params.kp = m_params.torque.damping;
			m_torqueAxisPID.m_params.ki = m_params.torque.bouncing;
			m_torqueAxisPID.m_target = target;
			m_torqueAxis = m_torqueAxisPID.Compute(m_torqueAxis);
			m_motionTorqueForce *= Vector3.Dot(m_torqueAxis, base.transform.forward);
			m_lastForward = base.transform.forward;
			m_lastRight = base.transform.right;
			if (m_motionReference == null)
			{
				m_lastPosition = base.transform.position;
			}
			else
			{
				m_lastPosition = m_motionReference.InverseTransformPoint(base.transform.position);
			}
			m_lastSpeed = m_speed;
			if (m_collision.magnitude < 0.0001f)
			{
				m_motionDirection = Vector3.zero;
			}
			else
			{
				m_sensorDirection = Vector3.Lerp(m_sensorDirection, m_collision, deltaTime);
				m_motionDirection = m_collision;
			}
			m_motionDirection += m_sensorDirection + (m_params.translation.worldOffset + base.transform.TransformDirection(m_params.translation.localOffset));
			Vector3 vector = Vector3.zero;
			float num3 = 0f;
			Vector3 vector2 = Vector3.zero;
			if (m_params.translation.gravityInOut.magnitude != 0f)
			{
				Vector3 normalized = Physics.gravity.normalized;
				float num4 = Vector3.Dot(normalized, base.transform.forward);
				vector2 = normalized * Mathf.Lerp(m_params.translation.gravityInOut.x, m_params.translation.gravityInOut.y, (num4 + 1f) * 0.5f) * Physics.gravity.magnitude;
				vector = Vector3.Cross(normalized, base.transform.forward);
				num3 = (1f - num4 * num4) * Mathf.Lerp(num4, 1f, num4 * num4);
			}
			m_motionDirection += vector2 * scaleFactor;
			m_centripetalForce = m_params.inflate;
			m_torqueAxis += vector + base.transform.TransformDirection(m_params.rotation.axis);
			m_motionTorqueForce += num3 + m_params.rotation.angle;
			m_motionDirection = Vector3.Lerp(m_motionDirection, m_lastMotionDirection, deltaTime * m_params.globalSmooth);
			if (m_parentSensor != null)
			{
				m_motionDirection += m_parentSensor.m_motionDirection;
			}
			m_lastMotionDirection = m_motionDirection;
		}

		public Vector3 TransformPosition(Vector3 pos, float weight)
		{
			float num = Vector3.Distance(pos, m_center);
			Vector3 vector = Vector3.zero;
			float scaleFactor = VertExmotionBase.GetScaleFactor(base.transform);
			if (num < m_envelopRadius * scaleFactor)
			{
				Vector3 vector2 = Vector3.Cross((pos - m_center).normalized, m_torqueAxis);
				vector2 *= m_motionTorqueForce * num;
				Vector3 vector3 = (pos - m_center).normalized * m_centripetalForce * 0.89f;
				vector = (m_motionDirection + vector2 + vector3) * (1f - num / (m_envelopRadius * scaleFactor + 1E-07f));
			}
			return pos + vector * weight;
		}

		public void IgnoreFrame()
		{
			m_pid.IgnoreFrame();
		}

		public void ClaudeResetAtCurrentPose()
		{
			if (m_motionReference == null)
			{
				m_lastPosition = base.transform.position;
			}
			else
			{
				m_lastPosition = m_motionReference.InverseTransformPoint(base.transform.position);
			}
			m_lastForward = base.transform.forward;
			m_lastRight = base.transform.right;
			m_speed = Vector3.zero;
			m_lastSpeed = Vector3.zero;
			m_speedStrech = Vector3.zero;
			m_claudeSpeedAvg = Vector3.zero;
			m_stretch = 0f;
			m_pid.m_target = Vector3.zero;
			m_motionTorqueForce = 0f;
			m_torqueAxis = Vector3.zero;
			m_torqueForcePID.m_target = 0f;
			m_torqueForcePID.Init();
			m_torqueAxisPID.m_target = Vector3.zero;
			m_torqueAxisPID.Init();
			ResetMotion();
		}

		public void ResetMotion()
		{
			m_pid.Init();
			m_sensorDirection = Vector3.zero;
			m_motionDirection = Vector3.zero;
			m_lastMotionDirection = m_motionDirection;
		}

		public void IgnoreCollision(Collider collider, bool ignore)
		{
			VertExmotionColliderBase[] componentsInChildren = GetComponentsInChildren<VertExmotionColliderBase>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].IgnoreCollision(collider, ignore);
			}
		}
	}
}
