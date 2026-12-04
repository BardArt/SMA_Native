using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class PostSuavizadorDeRotacionesGenerico : CustomMonobehaviour
	{
		[Serializable]
		public class Target
		{
			[Range(0f, 1f)]
			public float weight = 1f;

			public Transform transform;
		}

		private class Punto
		{
			public readonly Transform transform;

			public QuaternionDouble? preUpdateRotation;

			public QuaternionDouble? lastFrameGivenRotation;

			public QuaternionDouble? lastResult;

			public double? lastVelocity;

			public Punto(Transform transform)
			{
				this.transform = transform;
			}

			public void SavePreUpdate()
			{
				preUpdateRotation = new QuaternionDouble(transform.localRotation);
			}

			public void Limitar(double maxVelocidadAngular, float minVelocidadAngular, float maxAceleracionAngular, double deltaTime, float weight, bool smoothEnds, double angleToSmoothEnd, float smoothPower, bool debug = false, bool debugSpeeds = false, bool debugAcc = false)
			{
				if (!lastVelocity.HasValue)
				{
					lastVelocity = 0.0;
				}
				if (!preUpdateRotation.HasValue)
				{
					SavePreUpdate();
					return;
				}
				if (deltaTime <= 0.0)
				{
					Debug.LogWarning("delta time es zero", transform);
				}
				if (!lastFrameGivenRotation.HasValue || deltaTime <= 0.0)
				{
					transform.localRotation = preUpdateRotation.Value.quaternion;
					return;
				}
				QuaternionDouble quaternionDouble = new QuaternionDouble(transform.localRotation);
				QuaternionDouble quaternionDouble2 = preUpdateRotation.Value * lastFrameGivenRotation.Value;
				double t = 1.0;
				if (smoothEnds)
				{
					double num = QuaternionDouble.Angle(quaternionDouble, quaternionDouble2);
					if (num <= angleToSmoothEnd)
					{
						double num2 = num / angleToSmoothEnd;
						if (num2 < 0.0)
						{
							num2 = 0.0;
						}
						else if (num2 > 1.0)
						{
							num2 = 1.0;
						}
						t = num2.OutPow(smoothPower);
					}
				}
				QuaternionDouble quaternionDouble3 = LimitarVelocidad(maxVelocidadAngular, deltaTime, weight, quaternionDouble2, quaternionDouble);
				double currentVel = QuaternionDouble.Velocidad(quaternionDouble2, quaternionDouble3, deltaTime);
				QuaternionDouble quaternionDouble4;
				if (Acc(lastVelocity.Value, currentVel, deltaTime) < (double)maxAceleracionAngular)
				{
					quaternionDouble4 = quaternionDouble3;
				}
				else
				{
					maxVelocidadAngular = LimitarAcc(maxAceleracionAngular, lastVelocity.Value, deltaTime);
					if ((double)minVelocidadAngular > maxVelocidadAngular)
					{
						maxVelocidadAngular = minVelocidadAngular;
					}
					quaternionDouble4 = LimitarVelocidad(maxVelocidadAngular, deltaTime, weight, quaternionDouble2, quaternionDouble);
				}
				double value = QuaternionDouble.Velocidad(quaternionDouble2, quaternionDouble4, deltaTime);
				lastVelocity = value;
				lastResult = QuaternionDouble.Slerp(quaternionDouble2, quaternionDouble4, t, useShortestPath: true);
				transform.localRotation = lastResult.Value.quaternion;
			}

			public void SavePostUpdate(float deltaTime)
			{
				if (preUpdateRotation.HasValue)
				{
					if (!lastResult.HasValue)
					{
						lastFrameGivenRotation = QuaternionDouble.Inverse(preUpdateRotation.Value) * new QuaternionDouble(transform.localRotation);
					}
					else
					{
						lastFrameGivenRotation = QuaternionDouble.Inverse(preUpdateRotation.Value) * lastResult.Value;
					}
				}
			}

			private static double Acc(double lastVel, double currentVel, double deltaTime)
			{
				if (deltaTime <= 0.0)
				{
					throw new InvalidCastException();
				}
				return (currentVel - lastVel) / deltaTime;
			}

			private static double LimitarAcc(double maxAcc, double lastVel, double deltaTime)
			{
				return maxAcc * deltaTime + lastVel;
			}

			private static QuaternionDouble LimitarVelocidad(double maxVelocidadAngular, double deltaTime, float weight, QuaternionDouble last, QuaternionDouble current)
			{
				double num = maxVelocidadAngular * deltaTime;
				num = Mathf.Lerp(180f, (float)num, weight);
				return QuaternionDouble.RotateTowards(last, current, (float)num, useShortestPath: true);
			}

			public void Reset()
			{
				lastFrameGivenRotation = null;
				preUpdateRotation = null;
				lastResult = null;
				lastVelocity = null;
			}
		}

		public struct QuaternionDouble
		{
			public double x;

			public double y;

			public double z;

			public double w;

			private const double Epsilon = 2.220446049250313E-16;

			private const double TenTimesEpsilon = 2.220446049250313E-15;

			private static readonly QuaternionDouble identityQuaternion = new QuaternionDouble(0.0, 0.0, 0.0, 1.0);

			[Obsolete]
			public Vector3 eulerAngles => Internal_MakePositive(QuatToEuler() * 57.29578f);

			public Quaternion quaternion => new Quaternion((float)x, (float)y, (float)z, (float)w);

			public bool IsNormalized
			{
				get
				{
					if (IsDistinguishedIdentity)
					{
						return true;
					}
					return IsOne(x * x + y * y + z * z + w * w);
				}
			}

			public static QuaternionDouble identity => identityQuaternion;

			private bool _isNotDistinguishedIdentity
			{
				get
				{
					if (x == 0.0 && y == 0.0)
					{
						return z != 0.0;
					}
					return true;
				}
			}

			private bool IsDistinguishedIdentity
			{
				get
				{
					if (x == 0.0 && y == 0.0)
					{
						return z == 0.0;
					}
					return false;
				}
			}

			public QuaternionDouble(Quaternion qua)
			{
				x = qua.x;
				y = qua.y;
				z = qua.z;
				w = qua.w;
			}

			public QuaternionDouble(double x, double y, double z, double w)
			{
				this.x = x;
				this.y = y;
				this.z = z;
				this.w = w;
			}

			[Obsolete]
			private Vector3 QuatToEuler()
			{
				if (!IsNormalized)
				{
					Normalize();
				}
				Vector3 result = default(Vector3);
				double num = x * x;
				double num2 = y * y;
				double num3 = z * z;
				double num4 = w * w;
				result.x = (float)(Math.Atan2(2.0 * (y * z + x * w), 0.0 - num - num2 + num3 + num4) * -10430.3783505);
				result.y = (float)(Math.Atan2(2.0 * (x * y + z * w), num - num2 - num3 + num4) * 10430.3783505);
				result.z = (float)(Math.Asin(-2.0 * (x * z - y * w)) * -10430.3783505);
				return result;
			}

			public static bool IsOne(double value)
			{
				return Math.Abs(value - 1.0) < 2.220446049250313E-15;
			}

			public void Normalize()
			{
				if (!IsDistinguishedIdentity)
				{
					double num = x * x + y * y + z * z + w * w;
					if (num > double.MaxValue)
					{
						double num2 = 1.0 / Max(Math.Abs(x), Math.Abs(y), Math.Abs(z), Math.Abs(w));
						x *= num2;
						y *= num2;
						z *= num2;
						w *= num2;
						num = x * x + y * y + z * z + w * w;
					}
					double num3 = 1.0 / Math.Sqrt(num);
					x *= num3;
					y *= num3;
					z *= num3;
					w *= num3;
				}
			}

			private static double Max(double a, double b, double c, double d)
			{
				if (b > a)
				{
					a = b;
				}
				if (c > a)
				{
					a = c;
				}
				if (d > a)
				{
					a = d;
				}
				return a;
			}

			private static Vector3 Internal_MakePositive(Vector3 euler)
			{
				float num = -0.005729578f;
				float num2 = 360f + num;
				if (euler.x < num)
				{
					euler.x += 360f;
				}
				else if (euler.x > num2)
				{
					euler.x -= 360f;
				}
				if (euler.y < num)
				{
					euler.y += 360f;
				}
				else if (euler.y > num2)
				{
					euler.y -= 360f;
				}
				if (euler.z < num)
				{
					euler.z += 360f;
				}
				else if (euler.z > num2)
				{
					euler.z -= 360f;
				}
				return euler;
			}

			public static double Velocidad(QuaternionDouble a, QuaternionDouble b, double deltaTime)
			{
				return Angle(a, b) / deltaTime;
			}

			public static QuaternionDouble Inverse(QuaternionDouble value)
			{
				double num = value.x * value.x + value.y * value.y + value.z * value.z + value.w * value.w;
				double num2 = 1.0 / num;
				QuaternionDouble result = default(QuaternionDouble);
				result.x = (0.0 - value.x) * num2;
				result.y = (0.0 - value.y) * num2;
				result.z = (0.0 - value.z) * num2;
				result.w = value.w * num2;
				return result;
			}

			public static double Dot(QuaternionDouble a, QuaternionDouble b)
			{
				return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
			}

			public static QuaternionDouble operator *(QuaternionDouble lhs, QuaternionDouble rhs)
			{
				return new QuaternionDouble(lhs.w * rhs.x + lhs.x * rhs.w + lhs.y * rhs.z - lhs.z * rhs.y, lhs.w * rhs.y + lhs.y * rhs.w + lhs.z * rhs.x - lhs.x * rhs.z, lhs.w * rhs.z + lhs.z * rhs.w + lhs.x * rhs.y - lhs.y * rhs.x, lhs.w * rhs.w - lhs.x * rhs.x - lhs.y * rhs.y - lhs.z * rhs.z);
			}

			public static double Angle(QuaternionDouble a, QuaternionDouble b)
			{
				double num = Dot(a, b);
				if (num < 0.0)
				{
					num *= -1.0;
				}
				if (num > 1.0)
				{
					num = 1.0;
				}
				return Math.Acos(num) * 2.0 * 57.29578;
			}

			private void Scale(double scale)
			{
				if (IsDistinguishedIdentity)
				{
					w = scale;
					return;
				}
				x *= scale;
				y *= scale;
				z *= scale;
				w *= scale;
			}

			private double Length()
			{
				if (IsDistinguishedIdentity)
				{
					return 1.0;
				}
				double num = x * x + y * y + z * z + w * w;
				if (!(num <= double.MaxValue))
				{
					double num2 = Math.Max(Math.Max(Math.Abs(x), Math.Abs(y)), Math.Max(Math.Abs(z), Math.Abs(w)));
					double num3 = x / num2;
					double num4 = y / num2;
					double num5 = z / num2;
					double num6 = w / num2;
					return Math.Sqrt(num3 * num3 + num4 * num4 + num5 * num5 + num6 * num6) * num2;
				}
				return Math.Sqrt(num);
			}

			public static QuaternionDouble Slerp(QuaternionDouble from, QuaternionDouble to, double t, bool useShortestPath)
			{
				if (from.IsDistinguishedIdentity)
				{
					from.w = 1.0;
				}
				if (to.IsDistinguishedIdentity)
				{
					to.w = 1.0;
				}
				double num = from.Length();
				double num2 = to.Length();
				from.Scale(1.0 / num);
				to.Scale(1.0 / num2);
				double num3 = from.x * to.x + from.y * to.y + from.z * to.z + from.w * to.w;
				if (useShortestPath)
				{
					if (num3 < 0.0)
					{
						num3 = 0.0 - num3;
						to.x = 0.0 - to.x;
						to.y = 0.0 - to.y;
						to.z = 0.0 - to.z;
						to.w = 0.0 - to.w;
					}
				}
				else if (num3 < -1.0)
				{
					num3 = -1.0;
				}
				if (num3 > 1.0)
				{
					num3 = 1.0;
				}
				double num4;
				double num5;
				if (num3 > 0.999999)
				{
					num4 = 1.0 - t;
					num5 = t;
				}
				else if (num3 < -0.9999999999)
				{
					to = new QuaternionDouble(0.0 - from.y, from.x, 0.0 - from.w, from.z);
					double num6 = t * Math.PI;
					num4 = Math.Cos(num6);
					num5 = Math.Sin(num6);
				}
				else
				{
					double num7 = Math.Acos(num3);
					double num8 = Math.Sqrt(1.0 - num3 * num3);
					num4 = Math.Sin((1.0 - t) * num7) / num8;
					num5 = Math.Sin(t * num7) / num8;
				}
				double num9 = num * Math.Pow(num2 / num, t);
				num4 *= num9;
				num5 *= num9;
				return new QuaternionDouble(num4 * from.x + num5 * to.x, num4 * from.y + num5 * to.y, num4 * from.z + num5 * to.z, num4 * from.w + num5 * to.w);
			}

			public static QuaternionDouble RotateTowards(QuaternionDouble from, QuaternionDouble to, double maxDegreesDelta, bool useShortestPath)
			{
				double num = Angle(from, to);
				if (num == 0.0)
				{
					return to;
				}
				return Slerp(from, to, Math.Min(1.0, maxDegreesDelta / num), useShortestPath);
			}
		}

		private Dictionary<Transform, Punto> m_puntoDeTrans = new Dictionary<Transform, Punto>();

		protected Dictionary<Transform, Target> m_TargetDeTrans = new Dictionary<Transform, Target>();

		[Range(0f, 1f)]
		public float weight = 1f;

		public bool debugPrint;

		public bool debugPrintSpeeds;

		public bool debugPrintAcc;

		[Tooltip("grados/segundos")]
		public float maxVelocidadAngular = 170f;

		[Tooltip("grados/segundos2")]
		public float maxAceleracionAngular = 400f;

		[Tooltip("grados/segundos")]
		public float minVelocidadAngular = 20f;

		public ValorModificable modificadorDeVelocidad = new ValorModificable(1f);

		public ValorModificable modificadorDeAceleracion = new ValorModificable(1f);

		public bool smoothEnds = true;

		public float smoothPower = 1.333f;

		public float angleToSmoothTerminando = 30f;

		[SerializeField]
		private List<Transform> m_targets = new List<Transform>();

		[NonSerialized]
		private float? m_lastTime;

		[ReadOnlyUI]
		[SerializeField]
		private float m_deltaTime;

		public IReadOnlyList<Transform> targets => m_targets;

		public bool Add(Transform target, float w)
		{
			if (m_targets.Contains(target))
			{
				return false;
			}
			w = Mathf.Clamp01(w);
			if (!m_TargetDeTrans.TryGetValue(target, out var value))
			{
				value = new Target
				{
					transform = target,
					weight = w
				};
				m_TargetDeTrans.Add(target, value);
			}
			m_targets.Add(target);
			return true;
		}

		public bool Add(IList<Transform> targets)
		{
			bool result = true;
			for (int i = 0; i < targets.Count; i++)
			{
				if (!Add(targets[i], 1f))
				{
					result = false;
				}
			}
			return result;
		}

		public bool Remove(Transform target)
		{
			m_TargetDeTrans.Remove(target);
			m_puntoDeTrans.Remove(target);
			return m_targets.Remove(target);
		}

		public void RemoveAll()
		{
			m_TargetDeTrans.Clear();
			m_targets.Clear();
			m_puntoDeTrans.Clear();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			foreach (KeyValuePair<Transform, Punto> puntoDeTran in m_puntoDeTrans)
			{
				puntoDeTran.Value.Reset();
			}
			m_lastTime = null;
		}

		public void OnPreIKUpdate()
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			for (int i = 0; i < m_targets.Count; i++)
			{
				Transform key = m_targets[i];
				if (!m_puntoDeTrans.TryGetValue(key, out var value))
				{
					value = new Punto(key);
					m_puntoDeTrans.Add(key, value);
				}
				value.SavePreUpdate();
			}
		}

		public void OnPostIKUpdate()
		{
			if (!m_lastTime.HasValue)
			{
				m_deltaTime = Time.deltaTime;
			}
			else
			{
				m_deltaTime = Time.time - m_lastTime.Value;
			}
			try
			{
				if (base.isActiveAndEnabled)
				{
					float num = maxVelocidadAngular * modificadorDeVelocidad.total;
					float num2 = minVelocidadAngular * modificadorDeVelocidad.total;
					float num3 = maxAceleracionAngular * modificadorDeAceleracion.total;
					for (int i = 0; i < m_targets.Count; i++)
					{
						Transform key = m_targets[i];
						Punto punto = m_puntoDeTrans[key];
						float num4 = Mathf.Lerp(1f, m_TargetDeTrans[key].weight, weight);
						punto.Limitar(num * num4, num2 * num4, num3, m_deltaTime, weight, smoothEnds, angleToSmoothTerminando, smoothPower, debugPrint, debugPrintSpeeds, debugPrintAcc);
					}
					for (int j = 0; j < m_targets.Count; j++)
					{
						m_puntoDeTrans[m_targets[j]].SavePostUpdate(m_deltaTime);
					}
				}
			}
			finally
			{
				m_lastTime = Time.time;
			}
		}
	}
}
