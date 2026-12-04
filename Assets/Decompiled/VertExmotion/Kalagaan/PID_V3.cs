using System;
using UnityEngine;

namespace Kalagaan
{
	[Serializable]
	public class PID_V3
	{
		public Vector3 m_target = Vector3.zero;

		public PID.Parameters m_params = new PID.Parameters();

		public PID m_pidX = new PID();

		public PID m_pidY = new PID();

		public PID m_pidZ = new PID();

		public bool m_useGlobalParameters = true;

		public BounceSystem bounceSystemX => m_pidX as BounceSystem;

		public BounceSystem bounceSystemY => m_pidY as BounceSystem;

		public BounceSystem bounceSystemZ => m_pidZ as BounceSystem;

		public float damping
		{
			get
			{
				return m_pidX.damping;
			}
			set
			{
				m_pidX.damping = value;
				m_pidY.damping = value;
				m_pidZ.damping = value;
			}
		}

		public float bouncing
		{
			get
			{
				return m_pidX.bouncing;
			}
			set
			{
				m_pidX.bouncing = value;
				m_pidY.bouncing = value;
				m_pidZ.bouncing = value;
			}
		}

		public float limitMin
		{
			get
			{
				return m_pidX.limitMin;
			}
			set
			{
				m_pidX.limitMin = value;
				m_pidY.limitMin = value;
				m_pidZ.limitMin = value;
			}
		}

		public float limitMax
		{
			get
			{
				return m_pidX.limitMax;
			}
			set
			{
				m_pidX.limitMax = value;
				m_pidY.limitMax = value;
				m_pidZ.limitMax = value;
			}
		}

		public float timeScale
		{
			get
			{
				return m_pidX.m_timeScale;
			}
			set
			{
				m_pidX.m_timeScale = value;
				m_pidY.m_timeScale = value;
				m_pidZ.m_timeScale = value;
			}
		}

		public bool unscaledTime
		{
			get
			{
				return m_pidX.m_unscaledTime;
			}
			set
			{
				m_pidX.m_unscaledTime = value;
				m_pidY.m_unscaledTime = value;
				m_pidZ.m_unscaledTime = value;
			}
		}

		public Vector3 Compute(Vector3 input)
		{
			if (m_useGlobalParameters)
			{
				m_pidX.m_params = m_params;
				m_pidY.m_params = m_params;
				m_pidZ.m_params = m_params;
			}
			else
			{
				if (m_pidX.m_params == m_params)
				{
					m_pidX.m_params = new PID.Parameters(m_params);
					m_pidY.m_params = new PID.Parameters(m_params);
					m_pidZ.m_params = new PID.Parameters(m_params);
				}
				m_pidX.m_params.kp = (m_pidY.m_params.kp = (m_pidZ.m_params.kp = m_params.kp));
				m_pidX.m_params.ki = (m_pidY.m_params.ki = (m_pidZ.m_params.ki = m_params.ki));
				m_pidX.m_params.kd = (m_pidY.m_params.kd = (m_pidZ.m_params.kd = m_params.kd));
			}
			m_pidX.m_target = m_target.x;
			m_pidY.m_target = m_target.y;
			m_pidZ.m_target = m_target.z;
			Vector3 zero = Vector3.zero;
			zero.x = m_pidX.Compute(input.x);
			zero.y = m_pidY.Compute(input.y);
			zero.z = m_pidZ.Compute(input.z);
			return zero;
		}

		public void Init()
		{
			m_pidX.Init(m_target.x);
			m_pidY.Init(m_target.y);
			m_pidZ.Init(m_target.z);
		}

		public void IgnoreFrame()
		{
			m_pidX.IgnoreFrame();
			m_pidY.IgnoreFrame();
			m_pidZ.IgnoreFrame();
		}

		public void ForceTarget(float percent)
		{
			m_pidX.ForceTarget(percent);
			m_pidY.ForceTarget(percent);
			m_pidZ.ForceTarget(percent);
		}
	}
}
