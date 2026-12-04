using System;
using UnityEngine;

namespace Kalagaan
{
	[Serializable]
	public class PID
	{
		[Serializable]
		public class Parameters
		{
			public float kp = 1f;

			public float ki = 0.5f;

			public float kd;

			public Vector2 limits = new Vector2(float.MinValue, float.MaxValue);

			public Parameters()
			{
			}

			public Parameters(Parameters p)
			{
				kp = p.kp;
				ki = p.ki;
				kd = p.kd;
				limits.x = p.limits.x;
				limits.y = p.limits.y;
			}
		}

		public static Color orange = new Color(0.9411765f, 0.61960787f, 0f);

		public float lastTime;

		private double errSum;

		private double error;

		public float m_target;

		public float m_timeScale = 1f;

		public bool m_unscaledTime;

		public Parameters m_params = new Parameters();

		private float dtMax = 1f;

		public static float dtStep = 0.01f;

		private float dtStepNext;

		private float delta;

		public float m_lastInput;

		public float damping
		{
			get
			{
				return m_params.kp;
			}
			set
			{
				m_params.kp = value;
			}
		}

		public float bouncing
		{
			get
			{
				return m_params.ki;
			}
			set
			{
				m_params.ki = value;
			}
		}

		public float limitMin
		{
			get
			{
				return m_params.limits.x;
			}
			set
			{
				m_params.limits.x = value;
			}
		}

		public float limitMax
		{
			get
			{
				return m_params.limits.y;
			}
			set
			{
				m_params.limits.y = value;
			}
		}

		public PID()
		{
		}

		public PID(float kp, float ki, float kd)
		{
			m_params.kp = kp;
			m_params.ki = ki;
			m_params.kd = kd;
		}

		public float Compute(float input)
		{
			float dt = (m_unscaledTime ? Time.unscaledTime : Time.time) - lastTime;
			float result = Compute(input, dt);
			lastTime = (m_unscaledTime ? Time.unscaledTime : Time.time);
			return result;
		}

		public float Compute(float input, float dt)
		{
			if (dt == 0f || m_timeScale <= 0f)
			{
				return input;
			}
			if (dt > dtMax)
			{
				ForceTarget(1f);
				return m_target;
			}
			dt *= m_timeScale;
			float num = input;
			float num2 = dt;
			float target = m_target;
			float num3 = m_params.ki * (float)errSum + m_params.kp * (float)error;
			target = Mathf.Clamp(target, m_params.limits.x, m_params.limits.y);
			if (input + num3 * 2f > m_params.limits.y)
			{
				target -= (float)errSum;
				errSum = 0.0;
			}
			if (input + num3 * 2f < m_params.limits.x)
			{
				target += (float)errSum;
				errSum = 0.0;
			}
			dt += dtStepNext;
			dtStepNext = 0f;
			float num4 = Mathf.Min(dtStep * m_timeScale, dtStep);
			while (dt >= num4)
			{
				num = m_lastInput;
				num2 = num4;
				error = target - num;
				error *= num2;
				errSum += error;
				if (m_params.ki == 0f)
				{
					errSum = 0.0;
				}
				delta = m_params.kp * (float)error + m_params.ki * (float)errSum;
				num += delta;
				num = Mathf.Clamp(num, m_params.limits.x, m_params.limits.y);
				dt -= num2;
				m_lastInput = num;
			}
			dtStepNext += dt;
			return m_lastInput + delta * (dtStepNext / num4);
		}

		public void ForceTarget(float percent)
		{
			errSum = Mathf.Lerp((float)errSum, 0f, percent);
		}

		public void Init()
		{
			errSum = 0.0;
			lastTime = (m_unscaledTime ? Time.unscaledTime : Time.time);
			m_lastInput = 0f;
			dtStepNext = 0f;
		}

		public void Init(float input)
		{
			errSum = 0.0;
			lastTime = (m_unscaledTime ? Time.unscaledTime : Time.time);
			m_lastInput = input;
		}

		public void IgnoreFrame()
		{
			errSum = 0.0;
			lastTime = (m_unscaledTime ? Time.unscaledTime : Time.time);
		}
	}
}
