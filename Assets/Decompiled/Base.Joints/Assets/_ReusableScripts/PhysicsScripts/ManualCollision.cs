using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Serializable]
	public class ManualCollision
	{
		[Obsolete]
		public class EstadoRigid
		{
			private Dictionary<Rigidbody, Vector3> m_rigidsSet = new Dictionary<Rigidbody, Vector3>();

			public bool TryGetVelocity(Rigidbody rb, EstadoRigid last, out Vector3 velocity)
			{
				velocity = Vector3.zero;
				Vector3 position = rb.transform.position;
				if (!m_rigidsSet.ContainsKey(rb))
				{
					m_rigidsSet.Add(rb, position);
				}
				if (!last.Contains(rb))
				{
					return false;
				}
				Vector3 vector = last.m_rigidsSet[rb];
				velocity = position - vector;
				return true;
			}

			public bool Contains(Rigidbody rb)
			{
				return m_rigidsSet.ContainsKey(rb);
			}

			public void Clear()
			{
				m_rigidsSet.Clear();
			}

			public void Copiar(EstadoRigid other)
			{
				Clear();
				foreach (KeyValuePair<Rigidbody, Vector3> item in other.m_rigidsSet)
				{
					m_rigidsSet.Add(item.Key, item.Value);
				}
			}
		}

		public class SmoothAccOfRigids : SmoothOfRigids<SmoothFloats, float>
		{
			protected sealed override void CheckValue(ref float valueToAdd)
			{
				if (valueToAdd < 0f)
				{
					throw new InvalidOperationException();
				}
			}

			protected sealed override SmoothFloats CreateSmoothInstance()
			{
				return new SmoothFloats(25);
			}
		}

		public class SmoothDireccionesOfRigids : SmoothOfRigids<SmoothVectors, Vector3>
		{
			protected sealed override SmoothVectors CreateSmoothInstance()
			{
				return new SmoothVectors(25);
			}

			protected sealed override void CheckValue(ref Vector3 valueToAdd)
			{
				if (valueToAdd.sqrMagnitude != 1f)
				{
					valueToAdd = valueToAdd.normalized;
				}
			}

			public Vector3 Add(Vector3 valueToAdd, Rigidbody rigid, bool conservarMagnitud)
			{
				Vector3 vector = Add(valueToAdd, rigid);
				if (!conservarMagnitud)
				{
					return vector;
				}
				return vector.SetMagnitud(valueToAdd);
			}
		}

		public abstract class SmoothOfRigids<Ts, Titem> where Ts : SmoothItems<Titem>
		{
			private Dictionary<Rigidbody, Ts> m_SmoothImpulsesOfRigids = new Dictionary<Rigidbody, Ts>();

			private HashSet<Rigidbody> m_used = new HashSet<Rigidbody>();

			private List<Rigidbody> m_toClean = new List<Rigidbody>();

			private List<Ts> m_existentes = new List<Ts>();

			protected abstract Ts CreateSmoothInstance();

			protected abstract void CheckValue(ref Titem valueToAdd);

			public Titem Add(Titem valueToAdd, Rigidbody rigid)
			{
				CheckValue(ref valueToAdd);
				if (!m_SmoothImpulsesOfRigids.TryGetValue(rigid, out var value))
				{
					value = CreateSmoothInstance();
					m_SmoothImpulsesOfRigids[rigid] = value;
				}
				m_used.Add(rigid);
				m_SmoothImpulsesOfRigids[rigid].Add(valueToAdd);
				return value.suavizado;
			}

			public void CleanNotUsed()
			{
				if (m_SmoothImpulsesOfRigids.Count == 0)
				{
					return;
				}
				foreach (KeyValuePair<Rigidbody, Ts> smoothImpulsesOfRigid in m_SmoothImpulsesOfRigids)
				{
					if (!m_used.Contains(smoothImpulsesOfRigid.Key))
					{
						m_toClean.Add(smoothImpulsesOfRigid.Key);
					}
				}
				for (int i = 0; i < m_toClean.Count; i++)
				{
					m_SmoothImpulsesOfRigids.Remove(m_toClean[i]);
				}
				m_toClean.Clear();
			}
		}

		public enum SmoothTipo
		{
			ninguno,
			completo,
			positivo,
			negativo
		}

		[Serializable]
		public class Configuracion
		{
			public bool applyAtPosition;

			public float maxAcceleration;

			[Range(0.0001f, 999f)]
			public float penetrationToMaxAcceleration = 999f;

			[Range(0f, 999f)]
			public float velocityMultiplicador = 1f;

			public float modAccPower = 1f;

			public float modVelPower = 1f;

			public SmoothTipo smoothAcc;

			public SmoothTipo smoothPenetration;

			public SmoothTipo smoothContactPosition = SmoothTipo.completo;

			public float smoothAccSpeed = 100f;

			public float smoothPenetrationSpeed = 0.1f;

			public float smoothContactPositionSpeed = 0.1f;

			public float smoothContactDirectionSpeed = 100f;

			public int fixedFramesToClean = 12;
		}

		public bool usarScaleGetter = true;

		private Func<float> m_scalaGetter;

		private struct CachedManualBody
		{
			public int componentCount;

			public ManualCollisionBody body;
		}

		private static readonly Dictionary<Rigidbody, CachedManualBody> s_manualBodyCache = new Dictionary<Rigidbody, CachedManualBody>(128);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetManualBodyCache()
		{
			s_manualBodyCache.Clear();
		}

		private static bool TryGetCachedManualCollisionBody(Rigidbody other, out ManualCollisionBody component)
		{
			int compCount = other.gameObject.GetComponentCount();
			if (s_manualBodyCache.TryGetValue(other, out var entry) && entry.componentCount == compCount)
			{
				component = entry.body;
				return component != null;
			}
			bool found = other.TryGetComponent<ManualCollisionBody>(out component);
			if (s_manualBodyCache.Count > 1024)
			{
				s_manualBodyCache.Clear();
			}
			s_manualBodyCache[other] = new CachedManualBody
			{
				componentCount = compCount,
				body = found ? component : null
			};
			return found;
		}

		private Collider[] m_colliders;

		private Transform[] m_colliderTransforms;

		private Rigidbody m_rigid;

		[SerializeField]
		private Configuracion m_config;

		[Obsolete]
		private EstadoRigid m_lastState;

		[Obsolete]
		private EstadoRigid m_currentState;

		public bool debugDraw;

		public bool debugReport;

		private int m_fixedFramesSinContanctos = int.MaxValue;

		private int cantidadDeVelocidadesRegistradas;

		private int cantidadDeDepenetracionesRegistradas;

		private Vector3 puntosRegistradas;

		private Vector3 velocidadesDeltasRegistradas;

		private Vector3 depenetracionesRegistradas;

		private Vector3? m_SmoothDepenetrationDirections;

		private float m_SmoothAcc;

		private float m_SmoothDepenetrationDistance;

		private Vector3? m_SmoothUltimaPuntoAplicada;

		public Vector3 ultimaVelocidadAplicada;

		public Vector3 ultimaPuntoAplicada;

		public float lastContactDepth => m_SmoothDepenetrationDistance;

		public Vector3 lastContactDirection => m_SmoothDepenetrationDirections ?? Vector3.zero;

		public float lastContactForceNewtons => (m_rigid != null) ? Mathf.Max(0f, m_rigid.mass * m_SmoothAcc) : 0f;

		public Vector3 lastContactVelocityChange { get; private set; }

		public Vector3 lastContactImpulse => (m_rigid != null) ? (lastContactVelocityChange * m_rigid.mass) : Vector3.zero;

		private HashSet<ManualCollisionBody> bodiesRegistrados = new HashSet<ManualCollisionBody>();

		[NonSerialized]
		private float accModRegistrado = 1f;

		[NonSerialized]
		private float velModRegistrado = 1f;

		public event Action<ManualCollision> afterCollision;

		public ManualCollision(Rigidbody rigid, Configuracion config, Func<float> scalaGetter)
		{
			if (config == null)
			{
				throw new ArgumentNullException("config", "config null reference.");
			}
			if (rigid == null)
			{
				throw new ArgumentNullException("rigid", "rigid null reference.");
			}
			m_rigid = rigid;
			m_config = config;
			m_colliders = rigid.GetComponentsInChildren<Collider>();
			if (m_colliders.Length == 0)
			{
				throw new NotSupportedException();
			}
			m_colliderTransforms = new Transform[m_colliders.Length];
			for (int i = 0; i < m_colliders.Length; i++)
			{
				m_colliderTransforms[i] = m_colliders[i].transform;
			}
			m_scalaGetter = scalaGetter;
		}

		public void OnCollision(Rigidbody other, Collider otherCollisder, Vector3 impulse, Vector3 point)
		{
			if (other == null || m_rigid == null || otherCollisder == null || m_colliders.Length == 0)
			{
				return;
			}
			_ = debugReport;
			ManualCollisionBody component;
			bool num = TryGetCachedManualCollisionBody(other, out component);
			_ = debugReport;
			if (!num || !component.isActiveAndEnabled)
			{
				return;
			}
			if (other.isKinematic)
			{
				Debug.LogWarning("ManualCollision no funciona bien con Kinematic Rigidbody, se ignorara este Rigidbody.", other);
				return;
			}
			int num2 = 0;
			Vector3 zero = Vector3.zero;
			_ = debugReport;
			Transform otherColTrans = otherCollisder.transform;
			Vector3 otherColPos = otherColTrans.position;
			Quaternion otherColRot = otherColTrans.rotation;
			for (int i = 0; i < m_colliders.Length; i++)
			{
				Collider collider = m_colliders[i];
				if (!(collider == null) && collider.enabled)
				{
					Transform colTrans = m_colliderTransforms[i];
					if (Physics.ComputePenetration(collider, colTrans.position, colTrans.rotation, otherCollisder, otherColPos, otherColRot, out var direction, out var distance))
					{
						num2++;
						zero += direction * distance;
					}
				}
			}
			_ = debugReport;
			bool num3 = num2 > 0;
			if (num3)
			{
				zero /= (float)num2;
			}
			if (num3)
			{
				_ = debugDraw;
			}
			if (!num3)
			{
				return;
			}
			_ = debugDraw;
			bool flag = bodiesRegistrados.Add(component);
			if (flag)
			{
				accModRegistrado *= component.configuracion.accMod;
			}
			puntosRegistradas += point;
			depenetracionesRegistradas += zero;
			cantidadDeDepenetracionesRegistradas++;
			Vector3 normalized = zero.normalized;
			Vector3 vector = other.transform.position - component.afterFixedUpdatePosition;
			_ = debugReport;
			if (!ExtendedMonoBehaviour.AlmostEqual(vector, Vector3.zero, 0.0001f) && Vector3.Dot(vector.normalized, normalized) >= 0f)
			{
				cantidadDeVelocidadesRegistradas++;
				Vector3 vector2 = vector / Time.fixedDeltaTime;
				float magnitude = vector2.magnitude;
				if (component.configuracion.otherMassAfectacionOnVel <= 0f)
				{
					if (magnitude >= component.configuracion.registrarVelocidadesPorEncimaDe)
					{
						velocidadesDeltasRegistradas += vector;
					}
				}
				else
				{
					float num4 = Mathf.Lerp(1f, m_rigid.mass, component.configuracion.otherMassAfectacionOnVel);
					magnitude = Mathf.Sqrt(vector2.sqrMagnitude * (num4 * 0.5f));
					if (magnitude >= component.configuracion.registrarVelocidadesPorEncimaDe)
					{
						float num5 = magnitude * Time.fixedDeltaTime;
						velocidadesDeltasRegistradas += vector.normalized * num5;
					}
				}
				if (flag)
				{
					velModRegistrado *= component.configuracion.velMod;
				}
			}
			_ = debugReport;
		}

		private bool IsImpulseInverted(Vector3 impulseDirection, Vector3 point)
		{
			if (impulseDirection.sqrMagnitude != 1f)
			{
				impulseDirection = impulseDirection.normalized;
			}
			return Vector3.Dot((m_rigid.worldCenterOfMass - point).normalized, impulseDirection) < 0f;
		}

		public bool TryCalcularPenetracionDeCollision(Vector3 point, Vector3 impulseDirection, Collider otherCollider, out float rersult, float castDistance = 10f)
		{
			if (impulseDirection == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			if (otherCollider == null)
			{
				throw new ArgumentNullException("otherCollider", "otherCollider null reference.");
			}
			if (impulseDirection.sqrMagnitude != 1f)
			{
				impulseDirection = impulseDirection.normalized;
			}
			rersult = 0f;
			Vector3 origin = point + impulseDirection * castDistance * 0.5f;
			Ray ray = new Ray(origin, -impulseDirection);
			RaycastHit hitInfo;
			bool num = otherCollider.Raycast(ray, out hitInfo, castDistance);
			_ = debugDraw;
			if (!num)
			{
				return false;
			}
			if (hitInfo.distance == 0f || float.IsNaN(hitInfo.distance))
			{
				return false;
			}
			Vector3 vector = hitInfo.point - point;
			if (Vector3.Dot(vector.normalized, impulseDirection) < 0f)
			{
				return false;
			}
			rersult = vector.magnitude;
			return true;
		}

		public void AfterCollisions()
		{
			lastContactVelocityChange = Vector3.zero;
			if (m_rigid == null)
			{
				return;
			}
			int fixedFramesToCleanScaled = Mathf.Max(1, Mathf.RoundToInt((float)m_config.fixedFramesToClean * (0.008333334f / Mathf.Max(Time.fixedDeltaTime, 0.001f))));
			if (cantidadDeDepenetracionesRegistradas == 0 && m_fixedFramesSinContanctos >= fixedFramesToCleanScaled && m_SmoothAcc == 0f && !m_SmoothDepenetrationDirections.HasValue && !m_SmoothUltimaPuntoAplicada.HasValue)
			{
				return;
			}
			try
			{
				if (cantidadDeDepenetracionesRegistradas == 0)
				{
					_ = debugReport;
					if (m_fixedFramesSinContanctos >= fixedFramesToCleanScaled)
					{
						ultimaVelocidadAplicada = Vector3.zero;
						ultimaPuntoAplicada = Vector3.zero;
					}
					else if (m_SmoothAcc > 0f && m_SmoothDepenetrationDirections.HasValue)
					{
						float x = Mathf.InverseLerp(fixedFramesToCleanScaled, 0f, m_fixedFramesSinContanctos);
						x = x.OutPow(2f);
						if (m_config.applyAtPosition)
						{
							m_rigid.AddForceAtPosition(m_SmoothDepenetrationDirections.Value.normalized * m_SmoothAcc * x, ultimaPuntoAplicada, ForceMode.Acceleration);
						}
						else
						{
							m_rigid.AddForce(m_SmoothDepenetrationDirections.Value.normalized * m_SmoothAcc * x, ForceMode.Acceleration);
						}
						_ = debugDraw;
					}
					m_fixedFramesSinContanctos++;
					_ = debugReport;
					return;
				}
				m_fixedFramesSinContanctos = 0;
				_ = debugReport;
				if (!m_SmoothUltimaPuntoAplicada.HasValue)
				{
					m_SmoothUltimaPuntoAplicada = (ultimaPuntoAplicada = puntosRegistradas / cantidadDeDepenetracionesRegistradas);
				}
				else
				{
					ultimaPuntoAplicada = puntosRegistradas / cantidadDeDepenetracionesRegistradas;
					Vector3 current = m_SmoothUltimaPuntoAplicada.Value;
					ApplySmooth(ref current, ultimaPuntoAplicada, m_config.smoothContactPositionSpeed, m_config.smoothContactPosition);
					ultimaPuntoAplicada = current;
					m_SmoothUltimaPuntoAplicada = current;
				}
				_ = debugReport;
				_ = debugReport;
				Vector3 copiMag = depenetracionesRegistradas / cantidadDeDepenetracionesRegistradas;
				if (!m_SmoothDepenetrationDirections.HasValue)
				{
					m_SmoothDepenetrationDirections = (depenetracionesRegistradas / cantidadDeDepenetracionesRegistradas).normalized;
				}
				else
				{
					Vector3 current2 = m_SmoothDepenetrationDirections.Value;
					ApplySmoothDirection(ref current2, copiMag.normalized, m_config.smoothContactDirectionSpeed, SmoothTipo.completo, m_config.smoothContactDirectionSpeed);
					m_SmoothDepenetrationDirections = current2.normalized;
				}
				copiMag = m_SmoothDepenetrationDirections.Value.SetMagnitud(copiMag);
				_ = debugReport;
				_ = debugReport;
				Vector3 normalized = copiMag.normalized;
				float magnitude = copiMag.magnitude;
				ApplySmooth(ref m_SmoothDepenetrationDistance, magnitude, m_config.smoothPenetrationSpeed, m_config.smoothPenetration);
				magnitude = m_SmoothDepenetrationDistance;
				_ = debugReport;
				_ = debugReport;
				float num = ((m_scalaGetter != null && usarScaleGetter) ? m_scalaGetter() : 1f);
				float num2 = m_config.penetrationToMaxAcceleration * num;
				float x2 = ((!(magnitude > num2)) ? (magnitude / num2) : 1f);
				x2 = x2.OutPow(m_config.modAccPower);
				_ = debugReport;
				_ = debugReport;
				if (cantidadDeVelocidadesRegistradas > 0)
				{
					Vector3 vector = velocidadesDeltasRegistradas / cantidadDeVelocidadesRegistradas;
					float num3 = Vector3.Dot(vector.normalized, normalized);
					if (num3 >= 0f)
					{
						float num4 = Mathf.Lerp(0.001f, 1f, num3.InPow(2f));
						num4 *= Mathf.Lerp(0.333f, 1f, x2);
						num4 = num4.OutPow(m_config.modVelPower);
						Vector3 b = Vector3.Project(vector, normalized);
						b = Vector3.Lerp(vector, b, 0.5f);
						b *= num4 * velModRegistrado;
						_ = debugDraw;
						ultimaVelocidadAplicada = b * m_config.velocityMultiplicador / Time.fixedDeltaTime;
						m_rigid.AddForce(ultimaVelocidadAplicada, ForceMode.VelocityChange);
						lastContactVelocityChange = ultimaVelocidadAplicada;
					}
				}
				else
				{
					ultimaVelocidadAplicada = Vector3.zero;
				}
				_ = debugReport;
				_ = debugReport;
				float target = m_config.maxAcceleration * x2 * accModRegistrado;
				ApplySmooth(ref m_SmoothAcc, target, m_config.smoothAccSpeed, m_config.smoothAcc);
				m_SmoothAcc = Mathf.MoveTowards(m_SmoothAcc, target, m_config.smoothAccSpeed * Time.fixedDeltaTime);
				target = m_SmoothAcc;
				_ = debugReport;
				if (target > 0f)
				{
					_ = debugReport;
					if (m_config.applyAtPosition)
					{
						m_rigid.AddForceAtPosition(normalized * target, ultimaPuntoAplicada, ForceMode.Acceleration);
					}
					else
					{
						m_rigid.AddForce(normalized * target, ForceMode.Acceleration);
					}
					_ = debugDraw;
					_ = debugReport;
				}
				_ = debugReport;
				this.afterCollision?.Invoke(this);
				_ = debugReport;
			}
			finally
			{
				_ = debugReport;
				if (cantidadDeDepenetracionesRegistradas == 0 && m_fixedFramesSinContanctos >= fixedFramesToCleanScaled)
				{
					m_SmoothAcc = 0f;
					m_SmoothDepenetrationDistance = 0f;
					m_SmoothUltimaPuntoAplicada = null;
					m_SmoothDepenetrationDirections = null;
				}
				cantidadDeVelocidadesRegistradas = 0;
				cantidadDeDepenetracionesRegistradas = 0;
				puntosRegistradas = Vector3.zero;
				velocidadesDeltasRegistradas = Vector3.zero;
				depenetracionesRegistradas = Vector3.zero;
				bodiesRegistrados.Clear();
				accModRegistrado = 1f;
				velModRegistrado = 1f;
				_ = debugReport;
			}
		}

		private static void ApplySmoothDirection(ref Vector3 current, Vector3 target, float velocity, SmoothTipo tipo, float maxMagnitudeDelta = 1f)
		{
			switch (tipo)
			{
			case SmoothTipo.ninguno:
				current = target;
				break;
			case SmoothTipo.completo:
				current = Vector3.RotateTowards(current, target, velocity * Time.fixedDeltaTime * (MathF.PI / 180f), maxMagnitudeDelta * Time.fixedDeltaTime);
				break;
			case SmoothTipo.positivo:
				if (target.sqrMagnitude > current.sqrMagnitude)
				{
					current = Vector3.RotateTowards(current, target, velocity * Time.fixedDeltaTime * (MathF.PI / 180f), maxMagnitudeDelta * Time.fixedDeltaTime);
				}
				else
				{
					current = target;
				}
				break;
			case SmoothTipo.negativo:
				if (target.sqrMagnitude < current.sqrMagnitude)
				{
					current = Vector3.RotateTowards(current, target, velocity * Time.fixedDeltaTime * (MathF.PI / 180f), maxMagnitudeDelta * Time.fixedDeltaTime);
				}
				else
				{
					current = target;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		private static void ApplySmooth(ref Vector3 current, Vector3 target, float velocity, SmoothTipo tipo)
		{
			switch (tipo)
			{
			case SmoothTipo.ninguno:
				current = target;
				break;
			case SmoothTipo.completo:
				current = Vector3.MoveTowards(current, target, velocity * Time.fixedDeltaTime);
				break;
			case SmoothTipo.positivo:
				if (target.sqrMagnitude > current.sqrMagnitude)
				{
					current = Vector3.MoveTowards(current, target, velocity * Time.fixedDeltaTime);
				}
				else
				{
					current = target;
				}
				break;
			case SmoothTipo.negativo:
				if (target.sqrMagnitude < current.sqrMagnitude)
				{
					current = Vector3.MoveTowards(current, target, velocity * Time.fixedDeltaTime);
				}
				else
				{
					current = target;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		private static void ApplySmooth(ref float current, float target, float velocity, SmoothTipo tipo)
		{
			switch (tipo)
			{
			case SmoothTipo.ninguno:
				current = target;
				break;
			case SmoothTipo.completo:
				current = Mathf.MoveTowards(current, target, velocity * Time.fixedDeltaTime);
				break;
			case SmoothTipo.positivo:
				if (target > current)
				{
					current = Mathf.MoveTowards(current, target, velocity * Time.fixedDeltaTime);
				}
				else
				{
					current = target;
				}
				break;
			case SmoothTipo.negativo:
				if (target < current)
				{
					current = Mathf.MoveTowards(current, target, velocity * Time.fixedDeltaTime);
				}
				else
				{
					current = target;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}
	}
}
