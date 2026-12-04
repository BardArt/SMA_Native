using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Navigation
{
	public sealed class SimpleFemaleNavigation : AplicableBehaviour, ICharacterNavegable
	{
		private enum TurnStyle
		{
			_90,
			_180
		}

		public interface ICornerNavegacion
		{
			IReadOnlyList<Vector3> corners { get; }

			int currentCornerIndex { get; }

			float distanceToNextCorner { get; }

			float angleToNextCorner { get; }

			float angleToNextNextCorner { get; }

			float distanceToEndCorner { get; }

			bool stared { get; }

			bool finished { get; }
		}

		[Serializable]
		public abstract class InstanciaDeNavegacion
		{
			private Action m_staredCallback;

			private Action<bool> m_stoppedCallback;

			protected SimpleFemaleNavigation m_simpleFemaleNavigation;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_stared;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_finished;

			public bool stared => m_stared;

			public bool finished => m_finished;

			public InstanciaDeNavegacion(SimpleFemaleNavigation SimpleFemaleNavigation, Action StaredCallback, Action<bool> StoppedCallback)
			{
				m_simpleFemaleNavigation = SimpleFemaleNavigation;
				m_staredCallback = StaredCallback;
				m_stoppedCallback = StoppedCallback;
			}

			internal void Start()
			{
				if (!m_stared)
				{
					m_finished = false;
					m_stared = true;
					Stared();
					m_staredCallback?.Invoke();
				}
			}

			internal void Stop()
			{
				if (!m_finished)
				{
					m_finished = true;
					bool obj = Stopped();
					m_stoppedCallback?.Invoke(obj);
				}
			}

			protected abstract void Stared();

			protected abstract bool Stopped();

			public abstract void Update();

			public abstract void Visualize();
		}

		[Serializable]
		public sealed class NavegacionTurnTo : InstanciaDeNavegacion
		{
			public Vector3 worldDirection;

			public float errorAngleMod = 1f;

			public float startVelMod = 1f;

			public float stopVelMod = 1f;

			[SerializeReference]
			private ManualCorrutina m_TurnToCorutina;

			public NavegacionTurnTo(SimpleFemaleNavigation SimpleFemaleNavigation, Action StaredCallback, Action<bool> StoppedCallback)
				: base(SimpleFemaleNavigation, StaredCallback, StoppedCallback)
			{
			}

			protected override void Stared()
			{
				SingleTurnAroundConfig singleTurnAroundConfig = m_simpleFemaleNavigation.singleTurnAroundConfig;
				IEnumerator routine = TurnToAsync(worldDirection, singleTurnAroundConfig.errorAngle * errorAngleMod, singleTurnAroundConfig.startVelocity * startVelMod, singleTurnAroundConfig.stopVelocity * stopVelMod);
				m_TurnToCorutina = new ManualCorrutina(routine, m_simpleFemaleNavigation, null);
			}

			protected override bool Stopped()
			{
				bool valueOrDefault = m_TurnToCorutina?.finalizada == true;
				m_TurnToCorutina?.Stop();
				m_TurnToCorutina = null;
				return valueOrDefault;
			}

			public override void Update()
			{
				if (!m_TurnToCorutina.finalizada)
				{
					m_TurnToCorutina.Update();
				}
				if (m_TurnToCorutina.finalizada)
				{
					Stop();
				}
			}

			public override void Visualize()
			{
			}

			private IEnumerator TurnToAsync(Vector3 worldDirection, float angleToStop, float startVel, float stopVel)
			{
				GetCurrentLocalDirectionAndAngle(worldDirection, m_simpleFemaleNavigation.m_FemaleChar.bodyAnimator.transform, out var localdirection, out var localAngle);
				TurnStyle turnStyle = GetTurnStyle(localAngle);
				float smoothTurnAroundAngle = 0f;
				float targetTurnAroundAngle = ((!(localAngle < 0f)) ? 1 : (-1));
				while (true)
				{
					if (Mathf.Abs(localAngle) <= angleToStop)
					{
						targetTurnAroundAngle = 0f;
					}
					smoothTurnAroundAngle = ((!(Mathf.Abs(targetTurnAroundAngle) > Mathf.Abs(smoothTurnAroundAngle))) ? Mathf.MoveTowards(smoothTurnAroundAngle, targetTurnAroundAngle, Time.deltaTime * stopVel) : Mathf.MoveTowards(smoothTurnAroundAngle, targetTurnAroundAngle, Time.deltaTime * startVel));
					switch (turnStyle)
					{
					case TurnStyle._90:
						m_simpleFemaleNavigation.m_SimpleFemalePoseLoader.Turn90(smoothTurnAroundAngle);
						break;
					case TurnStyle._180:
						m_simpleFemaleNavigation.m_SimpleFemalePoseLoader.Turn180(smoothTurnAroundAngle);
						break;
					default:
						throw new ArgumentOutOfRangeException(turnStyle.ToString());
					}
					if (smoothTurnAroundAngle != 0f)
					{
						yield return null;
						if (m_simpleFemaleNavigation.m_SimpleFemalePoseLoader.CanAnimatedTraslate())
						{
							GetCurrentLocalDirectionAndAngle(worldDirection, m_simpleFemaleNavigation.m_FemaleChar.bodyAnimator.transform, out localdirection, out localAngle);
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		[Serializable]
		public sealed class NavegacionAPunto : InstanciaDeNavegacion, ICornerNavegacion
		{
			public Transform target;

			private bool m_onlyStrafe;

			private float m_maxMagnitude;

			private float m_cornerDistanceMod;

			private float m_lastMagnitude;

			private Vector2 m_lastStrafeLocalDirection;

			private float m_targetTurnAroundAngle;

			private TurnStyle m_turnStyle;

			private float m_lastTurnAroundAngle;

			private bool m_isTurningAround;

			public Navigator navigator = new Navigator();

			private float angleVel;

			private float speedVel;

			IReadOnlyList<Vector3> ICornerNavegacion.corners => navigator.corners;

			int ICornerNavegacion.currentCornerIndex => navigator.cornerIndex;

			float ICornerNavegacion.distanceToNextCorner => navigator.nextCornerDistance;

			float ICornerNavegacion.distanceToEndCorner => navigator.endCornerDistance;

			float ICornerNavegacion.angleToNextCorner => navigator.nextCornerAngle;

			float ICornerNavegacion.angleToNextNextCorner => navigator.nextNextCornerAngle;

			public NavegacionAPunto(SimpleFemaleNavigation SimpleFemaleNavigation, Action StaredCallback, float maxMagnitude, float cornerDistanceMod, Action<bool> StoppedCallback, bool OnlyStrafe)
				: base(SimpleFemaleNavigation, StaredCallback, StoppedCallback)
			{
				m_maxMagnitude = maxMagnitude;
				m_onlyStrafe = OnlyStrafe;
				m_cornerDistanceMod = cornerDistanceMod;
				m_maxMagnitude = Mathf.Clamp(m_maxMagnitude, 0.2f, 1f);
			}

			protected override void Stared()
			{
				FemaleChar femaleChar = m_simpleFemaleNavigation.m_FemaleChar;
				navigator.cornerRadius = 0.2f * m_cornerDistanceMod;
				navigator.characterScale = femaleChar.escala;
				navigator.Initiate(femaleChar.bodyAnimator.transform, m_simpleFemaleNavigation.m_Obstacles);
				navigator.CalculatePath(target.position);
				navigator.onObstacleInTheWay += M_navigator_onObstacleIncreasedCornerCount;
			}

			protected override bool Stopped()
			{
				Clean();
				navigator.Clean();
				m_simpleFemaleNavigation.m_SimpleFemalePoseLoader.StopMoving();
				return navigator.lastCornersLeftCount == 0;
			}

			private void M_navigator_onObstacleIncreasedCornerCount(Transform obs, Navigator obj)
			{
				FemaleChar femaleChar = m_simpleFemaleNavigation.m_FemaleChar;
				navigator.Stop();
				Stop();
				m_simpleFemaleNavigation.TurnTo(obs.position - femaleChar.bodyAnimator.transform.position, interrupt: true);
			}

			public override void Update()
			{
				if (target == null || !m_simpleFemaleNavigation.m_SimpleFemalePoseLoader.CanAnimatedTraslate())
				{
					Stop();
					return;
				}
				FemaleChar femaleChar = m_simpleFemaleNavigation.m_FemaleChar;
				SimpleFemalePoseLoader simpleFemalePoseLoader = m_simpleFemaleNavigation.m_SimpleFemalePoseLoader;
				Config config = m_simpleFemaleNavigation.config;
				navigator.characterScale = femaleChar.escala;
				navigator.Update(target.position);
				if (navigator.nextCornerDirection != Vector3.zero && navigator.nextCornerDistance > 0f)
				{
					float num = navigator.nextCornerDistance * simpleFemalePoseLoader.character.escala;
					GetCurrentLocalDirectionAndAngle(navigator.nextCornerDirection, femaleChar.bodyAnimator.transform, out var localdirection, out var localAngle);
					if (m_onlyStrafe || (num <= config.distanceToUseOnlyStrafe * navigator.characterScale && navigator.totalCornerCount <= config.maxCornerCountToUseOnlyStrafe))
					{
						Vector2 localDirectionToCorner = new Vector2(localdirection.x, localdirection.z);
						StrafeTo(localDirectionToCorner, num, navigator.cornersLeftCount);
					}
					else if (m_isTurningAround || (m_lastMagnitude <= 0.2f && Mathf.Abs(localAngle) > config.angleToUseTurnAround))
					{
						TurnAngle(localAngle);
					}
					else
					{
						WalkTo(navigator.nextCornerDirection, num, navigator.cornersLeftCount);
					}
				}
				else
				{
					Clean();
					simpleFemalePoseLoader.StopMoving();
				}
				if (navigator.state == Navigator.State.Idle)
				{
					Stop();
				}
			}

			private void StrafeTo(Vector2 localDirectionToCorner, float localDistanceToCorner, int cornersLeft)
			{
				StrafeConfig strafeConfig = m_simpleFemaleNavigation.strafeConfig;
				SimpleFemalePoseLoader simpleFemalePoseLoader = m_simpleFemaleNavigation.m_SimpleFemalePoseLoader;
				m_lastStrafeLocalDirection = Vector2.MoveTowards(m_lastStrafeLocalDirection, localDirectionToCorner, Time.deltaTime * strafeConfig.changeDirectionVelocity);
				float value = Vector2.Angle(m_lastStrafeLocalDirection, localDirectionToCorner);
				localDirectionToCorner = m_lastStrafeLocalDirection.normalized;
				float num = Mathf.InverseLerp(strafeConfig.distanceToFullStop, strafeConfig.distanceToStartToSlowDown, localDistanceToCorner);
				num *= Mathf.InverseLerp(180f, 0f, value);
				if (cornersLeft > 1)
				{
					num = Mathf.Lerp(0.3f, 1f, num);
				}
				if (num > m_lastMagnitude)
				{
					m_lastMagnitude = Mathf.MoveTowards(m_lastMagnitude, num, Time.deltaTime * strafeConfig.startVelocity);
				}
				else
				{
					m_lastMagnitude = Mathf.MoveTowards(m_lastMagnitude, num, Time.deltaTime * strafeConfig.stopVelocity);
				}
				m_lastMagnitude = Mathf.Clamp(m_lastMagnitude, -1f, m_maxMagnitude);
				simpleFemalePoseLoader.Strafe(localDirectionToCorner.x, localDirectionToCorner.y, m_lastMagnitude);
			}

			private void WalkTo(Vector3 worldDirectionToCorner, float localDistanceToCorner, int cornersLeft)
			{
				WalkConfig walkConfig = m_simpleFemaleNavigation.walkConfig;
				SimpleFemalePoseLoader simpleFemalePoseLoader = m_simpleFemaleNavigation.m_SimpleFemalePoseLoader;
				FemaleChar femaleChar = m_simpleFemaleNavigation.m_FemaleChar;
				float turnTime = walkConfig.turnTime;
				turnTime *= Mathf.Lerp(10f, 1f, m_lastMagnitude.OutPow(2f));
				Vector3 forward = femaleChar.bodyAnimator.transform.forward;
				float num = Mathf.Atan2(forward.x, forward.z) * 57.29578f;
				float f = Mathf.Atan2(worldDirectionToCorner.x, worldDirectionToCorner.z) * 57.29578f;
				if (Mathf.Abs(Mathf.DeltaAngle(num, f)) > 3f)
				{
					float angle = Mathf.SmoothDampAngle(maxSpeed: Mathf.Lerp(120f, 300f, m_lastMagnitude), current: num, target: f, currentVelocity: ref angleVel, smoothTime: turnTime);
					femaleChar.bodyAnimator.transform.rotation = Quaternion.AngleAxis(angle, Vector3.up);
				}
				float num2 = Mathf.InverseLerp(walkConfig.distanceToFullStop, walkConfig.distanceToStartToSlowDown, localDistanceToCorner);
				num2 *= Mathf.InverseLerp(180f, 0f, Mathf.Abs(Mathf.Abs(f) - Mathf.Abs(num)));
				if (cornersLeft > 1)
				{
					num2 = Mathf.Lerp(0.3f, 1f, num2);
				}
				if (num2 > m_lastMagnitude)
				{
					m_lastMagnitude = Mathf.SmoothDamp(m_lastMagnitude, num2, ref speedVel, walkConfig.accelerationTime);
				}
				else
				{
					m_lastMagnitude = Mathf.SmoothDamp(m_lastMagnitude, num2, ref speedVel, walkConfig.deAccelerationTime);
				}
				m_lastMagnitude = Mathf.Clamp(m_lastMagnitude, -1f, m_maxMagnitude);
				simpleFemalePoseLoader.Walk(0f, 1f, m_lastMagnitude);
			}

			private void TurnAngle(float angle)
			{
				Config config = m_simpleFemaleNavigation.config;
				TurnAroundConfig turnAroundConfig = m_simpleFemaleNavigation.turnAroundConfig;
				SimpleFemalePoseLoader simpleFemalePoseLoader = m_simpleFemaleNavigation.m_SimpleFemalePoseLoader;
				WalkConfig walkConfig = m_simpleFemaleNavigation.walkConfig;
				if (!m_isTurningAround)
				{
					m_isTurningAround = true;
					m_turnStyle = GetTurnStyle(angle);
					m_lastTurnAroundAngle = 0f;
					m_targetTurnAroundAngle = ((!(angle < 0f)) ? 1 : (-1));
				}
				else if (Mathf.Abs(angle) <= config.angleToUseTurnAround)
				{
					m_targetTurnAroundAngle = 0f;
				}
				m_lastMagnitude = Mathf.SmoothDamp(m_lastMagnitude, 0f, ref speedVel, walkConfig.deAccelerationTime);
				simpleFemalePoseLoader.animator.SetFloat(FemaleAnimController.FemaleAnimatorVariables.Magnitude, m_lastMagnitude);
				if (!(m_lastMagnitude > 0.1f))
				{
					if (Mathf.Abs(m_targetTurnAroundAngle) > Mathf.Abs(m_lastTurnAroundAngle))
					{
						m_lastTurnAroundAngle = Mathf.MoveTowards(m_lastTurnAroundAngle, m_targetTurnAroundAngle, Time.deltaTime * turnAroundConfig.startVelocity);
					}
					else
					{
						m_lastTurnAroundAngle = Mathf.MoveTowards(m_lastTurnAroundAngle, m_targetTurnAroundAngle, Time.deltaTime * turnAroundConfig.stopVelocity);
					}
					switch (m_turnStyle)
					{
					case TurnStyle._90:
						simpleFemalePoseLoader.Turn90(m_lastTurnAroundAngle);
						break;
					case TurnStyle._180:
						simpleFemalePoseLoader.Turn180(m_lastTurnAroundAngle);
						break;
					default:
						throw new ArgumentOutOfRangeException(m_turnStyle.ToString());
					}
					if (m_lastTurnAroundAngle == 0f)
					{
						m_isTurningAround = false;
					}
				}
			}

			private void Clean()
			{
				m_isTurningAround = false;
				m_lastTurnAroundAngle = 0f;
				m_targetTurnAroundAngle = 0f;
				m_lastMagnitude = 0f;
				m_lastStrafeLocalDirection = Vector2.zero;
			}

			public override void Visualize()
			{
				navigator.Visualize();
			}
		}

		[Serializable]
		public class TurnAroundConfig
		{
			public float stopVelocity = 1f;

			public float startVelocity = 3f;
		}

		[Serializable]
		public class SingleTurnAroundConfig
		{
			public float errorAngle = 10f;

			public float stopVelocity = 3f;

			public float startVelocity = 4.5f;
		}

		[Serializable]
		public class MovementConfig
		{
			public float distanceToStartToSlowDown = 1f;

			public float distanceToFullStop;
		}

		[Serializable]
		public class StrafeConfig : MovementConfig
		{
			public float stopVelocity = 4f;

			public float startVelocity = 2f;

			public float changeDirectionVelocity = 2f;
		}

		[Serializable]
		public class WalkConfig : MovementConfig
		{
			public float deAccelerationTime = 0.1f;

			public float accelerationTime = 0.3f;

			public float turnTime = 0.1f;
		}

		[Serializable]
		public class Config
		{
			[Range(0f, 45f)]
			public float angleToUseTurnAround = 30f;

			public float distanceToUseOnlyStrafe = 0.66f;

			public int maxCornerCountToUseOnlyStrafe = 2;

			[NonSerialized]
			public float distanceToUseStrafe = 1f;

			[NonSerialized]
			public float angleToUseStrafe = 45f;
		}

		[Serializable]
		public class Navigator
		{
			public enum State
			{
				Idle,
				Seeking,
				OnPath
			}

			[Serializable]
			private class Obstacle
			{
				public Transform transform;

				public Vector3 lastPosition;

				public bool Moved(float distanceThreshold)
				{
					if (transform == null)
					{
						return false;
					}
					Vector3 position = transform.position;
					if (Vector3.Distance(position, lastPosition) > distanceThreshold)
					{
						lastPosition = position;
						return true;
					}
					return false;
				}
			}

			public const float defaultCornerRadius = 0.2f;

			public const float defaultMaxSampleDistance = 1f;

			[Tooltip("Increase this value if the character starts running in a circle, not able to reach the corner because of a too large turning radius.")]
			public float cornerRadius = 0.2f;

			[Tooltip("Recalculate path if target position has moved by this distance from the position it was at when the path was originally calculated")]
			public float recalculateOnPathDistance = 0.333f;

			public float recalculateOnObstacleMovedDistance = 0.2f;

			public float obstacleTooCloseDistance = 1.5f;

			public float stopByObstacleDistance = 0.75f;

			[Tooltip("Sample within this distance from sourcePosition.")]
			public float maxSampleDistance = 1f;

			[Tooltip("Interval of updating the path")]
			public float nextPathInterval = 0.333f;

			[HideInInspector]
			public float characterScale;

			[SerializeField]
			private Obstacle[] m_obstacles;

			private Transform transform;

			private int m_cornerIndex;

			private Vector3[] m_corners = new Vector3[0];

			private NavMeshPath path;

			private Vector3 lastTargetPosition;

			private bool initiated;

			private float nextPathTime;

			[ReadOnlyUI]
			[SerializeField]
			private int m_lastCornerCountC = int.MaxValue;

			private int m_lastCornerCountL = int.MaxValue;

			private Transform m_currentObstacleMovido;

			public Vector3 nextCornerDirection { get; private set; }

			public float nextCornerDistance { get; private set; }

			public float nextCornerAngle { get; private set; }

			public float nextNextCornerAngle { get; private set; }

			public float endCornerDistance
			{
				get
				{
					if (m_corners.Length != 0 && !(transform == null))
					{
						return Vector3.Distance(transform.position, m_corners[m_corners.Length - 1]);
					}
					return 0f;
				}
			}

			public int lastCornerCount => m_lastCornerCountL;

			public int totalCornerCount => m_corners.Length;

			public int cornersLeftCount => m_corners.Length - m_cornerIndex;

			public int lastCornersLeftCount => m_lastCornerCountC - m_cornerIndex;

			public Vector3[] corners => m_corners;

			public int cornerIndex => m_cornerIndex;

			public State state { get; private set; }

			public event Action<Transform, Navigator> onObstacleInTheWay;

			public void Initiate(Transform transform, Transform[] obstacles)
			{
				m_obstacles = obstacles.Select((Transform o) => new Obstacle
				{
					transform = o,
					lastPosition = o.position
				}).ToArray();
				this.transform = transform;
				path = new NavMeshPath();
				initiated = true;
				m_cornerIndex = 0;
				m_corners = new Vector3[0];
				state = State.Idle;
				lastTargetPosition = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
			}

			public void Clean()
			{
				m_lastCornerCountC = 0;
				m_lastCornerCountL = 0;
				m_currentObstacleMovido = null;
				m_cornerIndex = 0;
				m_corners = new Vector3[0];
				state = State.Idle;
				lastTargetPosition = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
			}

			public void Update(Vector3 currentTargetPosition)
			{
				if (!initiated)
				{
					Debug.LogError("Trying to update an uninitiated Navigator.");
					return;
				}
				switch (state)
				{
				case State.Seeking:
					if (path.status == NavMeshPathStatus.PathComplete || path.status == NavMeshPathStatus.PathPartial)
					{
						m_corners = path.corners;
						m_cornerIndex = 0;
						if (m_corners.Length == 0)
						{
							if (path.status == NavMeshPathStatus.PathPartial)
							{
								Stop();
							}
							else
							{
								CalculatePath(currentTargetPosition);
							}
						}
						else
						{
							state = State.OnPath;
							m_lastCornerCountL = m_lastCornerCountC;
							m_lastCornerCountC = m_corners.Length;
							if (m_currentObstacleMovido != null)
							{
								Transform currentObstacleMovido = m_currentObstacleMovido;
								m_currentObstacleMovido = null;
								float magnitude = (currentObstacleMovido.position - transform.position).magnitude;
								bool flag = magnitude < obstacleTooCloseDistance * characterScale;
								bool flag2 = magnitude < stopByObstacleDistance * characterScale;
								if (m_lastCornerCountC > m_lastCornerCountL + ((!flag) ? 1 : 0) || flag2)
								{
									this.onObstacleInTheWay?.Invoke(currentObstacleMovido, this);
								}
							}
						}
					}
					if (path.status == NavMeshPathStatus.PathInvalid)
					{
						Debug.LogWarning("Path Invalid", transform);
						Stop();
					}
					break;
				case State.OnPath:
				{
					if (ObstalesMoved(out var obs))
					{
						m_currentObstacleMovido = obs;
						CalculatePath(currentTargetPosition);
					}
					else if (Time.time > nextPathTime && HorDistance(currentTargetPosition, lastTargetPosition) > recalculateOnPathDistance * characterScale)
					{
						CalculatePath(currentTargetPosition);
					}
					else
					{
						if (m_cornerIndex >= m_corners.Length)
						{
							break;
						}
						SetDirection(m_cornerIndex);
						if (!(nextCornerDistance < cornerRadius * characterScale) && (m_cornerIndex != 0 || !EnTrayectoria(0, 1)))
						{
							break;
						}
						if (m_cornerIndex == 0)
						{
							int num = m_cornerIndex + 1;
							if (m_corners.ContieneIndex(num))
							{
								SetDirection(num);
							}
						}
						m_cornerIndex++;
						if (m_cornerIndex >= m_corners.Length)
						{
							Stop();
						}
					}
					break;
				}
				}
			}

			private bool EnTrayectoria(int currentIndex, int nextIndex)
			{
				if (!m_corners.ContieneIndex(currentIndex) || !m_corners.ContieneIndex(nextIndex))
				{
					return false;
				}
				Vector3 linePoint = m_corners[currentIndex];
				Vector3 linePoint2 = m_corners[nextIndex];
				Vector3 vector = Math3d.ProjectPointOnLineSegment(linePoint, linePoint2, transform.position);
				vector.y = 0f;
				return vector.magnitude < cornerRadius * characterScale;
			}

			private void SetDirection(int cornerIndex)
			{
				nextCornerAngle = 0f;
				nextCornerDistance = 0f;
				nextNextCornerAngle = 0f;
				nextCornerDirection = Vector3.zero;
				Vector3 vector = m_corners[cornerIndex];
				Vector3 vector2 = vector - transform.position;
				vector2.y = 0f;
				float magnitude = vector2.magnitude;
				if (magnitude > 0f)
				{
					nextCornerDistance = magnitude;
					nextCornerDirection = vector2 / magnitude;
					nextCornerAngle = Vector3.Angle(transform.forward, nextCornerDirection);
					int num = cornerIndex + 1;
					if (num < m_corners.Length)
					{
						Vector3 normalized = (m_corners[num] - vector).normalized;
						nextNextCornerAngle = Vector3.Angle(nextCornerDirection, normalized);
					}
				}
			}

			public void CalculatePath(Vector3 targetPosition)
			{
				if (Find(path, transform.position, cornerRadius, targetPosition, characterScale, maxSampleDistance))
				{
					lastTargetPosition = targetPosition;
					state = State.Seeking;
				}
				else
				{
					Stop();
				}
				nextPathTime = Time.time + nextPathInterval;
			}

			public static bool IsOnTarget(Vector3 startPosition, float cornerRadius, Vector3 targetPosition, float characterScale = 1f)
			{
				return HorDistance(startPosition, targetPosition) < cornerRadius * 2f * characterScale;
			}

			private static float HorDistance(Vector3 p1, Vector3 p2)
			{
				return Vector2.Distance(new Vector2(p1.x, p1.z), new Vector2(p2.x, p2.z));
			}

			public static bool Find(NavMeshPath path, Vector3 startPosition, float cornerRadius, Vector3 targetPosition, float characterScale = 1f, float maxSampleDistance = 1f)
			{
				if (IsOnTarget(startPosition, cornerRadius, targetPosition, characterScale))
				{
					return false;
				}
				if (NavMesh.CalculatePath(startPosition, targetPosition, -1, path))
				{
					return true;
				}
				NavMeshHit hit = default(NavMeshHit);
				NavMeshHit hit2 = default(NavMeshHit);
				if (NavMesh.SamplePosition(targetPosition, out hit, maxSampleDistance * characterScale, -1) && NavMesh.SamplePosition(startPosition, out hit2, maxSampleDistance * characterScale, -1) && NavMesh.CalculatePath(hit2.position, hit.position, -1, path))
				{
					return true;
				}
				return false;
			}

			public void Stop()
			{
				m_currentObstacleMovido = null;
				state = State.Idle;
				nextCornerDirection = Vector3.zero;
				nextCornerDistance = 0f;
				nextCornerAngle = 0f;
				nextNextCornerAngle = 0f;
			}

			private bool ObstalesMoved(out Transform obs)
			{
				obs = null;
				bool result = false;
				for (int i = 0; i < m_obstacles.Length; i++)
				{
					if (m_obstacles[i].Moved(recalculateOnObstacleMovedDistance * characterScale))
					{
						result = true;
						obs = m_obstacles[i].transform;
					}
				}
				return result;
			}

			public void Visualize()
			{
				if (nextCornerDistance <= 0f)
				{
					return;
				}
				if (state == State.Idle)
				{
					Gizmos.color = Color.gray;
				}
				if (state == State.Seeking)
				{
					Gizmos.color = Color.red;
				}
				if (state == State.OnPath)
				{
					Gizmos.color = Color.green;
				}
				if (m_corners.Length != 0 && state == State.OnPath && m_cornerIndex == 0)
				{
					Gizmos.DrawLine(transform.position + Vector3.up * 0.01f, m_corners[0] + Vector3.up * 0.01f);
				}
				for (int i = 0; i < m_corners.Length; i++)
				{
					Gizmos.DrawSphere(m_corners[i] + Vector3.up * 0.01f, 0.1f);
				}
				if (m_corners.Length > 1)
				{
					for (int j = 0; j < m_corners.Length - 1; j++)
					{
						Gizmos.DrawLine(m_corners[j] + Vector3.up * 0.01f, m_corners[j + 1] + Vector3.up * 0.01f);
					}
				}
				Gizmos.color = Color.white;
			}
		}

		private SimpleFemalePoseLoader m_SimpleFemalePoseLoader;

		private FemaleChar m_FemaleChar;

		[SerializeField]
		private Transform[] m_extraObstacles;

		[SerializeField]
		private Transform[] m_Obstacles;

		public Config config = new Config();

		public TurnAroundConfig turnAroundConfig = new TurnAroundConfig();

		public StrafeConfig strafeConfig = new StrafeConfig();

		public WalkConfig walkConfig = new WalkConfig();

		public SingleTurnAroundConfig singleTurnAroundConfig = new SingleTurnAroundConfig();

		[SerializeField]
		private Transform m_testTarget;

		[SerializeReference]
		private InstanciaDeNavegacion m_currentNavigation;

		[SerializeReference]
		private List<InstanciaDeNavegacion> m_colaDeNavegacion = new List<InstanciaDeNavegacion>();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public bool isNavigating => m_currentNavigation != null;

		public bool isGoingToNavite => m_colaDeNavegacion.Count > 0;

		public InstanciaDeNavegacion currentNavigation => m_currentNavigation;

		public ICharacter self => m_FemaleChar;

		public event Action<InstanciaDeNavegacion> onNavStarting;

		public event Action<InstanciaDeNavegacion> onNavStoped;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SimpleFemalePoseLoader = this.GetComponentEnRoot<SimpleFemalePoseLoader>();
			if (m_SimpleFemalePoseLoader == null)
			{
				throw new ArgumentNullException("m_SimpleFemalePoseLoader", "m_SimpleFemalePoseLoader null reference.");
			}
			m_FemaleChar = this.GetComponentEnRoot<FemaleChar>();
			if (m_FemaleChar == null)
			{
				throw new ArgumentNullException("m_FemaleChar", "m_FemaleChar null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			List<Transform> list = m_extraObstacles.ToList();
			list.Add(CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.bodyAnimator?.transform);
			m_Obstacles = list.Where((Transform t) => t != null).Distinct().ToArray();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Interrupt();
			m_SimpleFemalePoseLoader?.StopMoving();
		}

		public void Interrupt()
		{
			m_currentNavigation?.Stop();
			for (int num = m_colaDeNavegacion.Count - 1; num >= 0; num--)
			{
				m_colaDeNavegacion[num]?.Stop();
			}
			m_colaDeNavegacion.Clear();
		}

		public void NavToTarget(Transform target, bool interrupt, float maxMagnitude, float cornerDistanceMod, bool OnlyStrafe, Vector3? finalOrientation = null, Action staredCallback = null, Action<bool> stoppedCallback = null)
		{
			if (interrupt)
			{
				Interrupt();
				m_SimpleFemalePoseLoader.animatedPoseID = FemaleAnimatedPoseIDs.None;
			}
			NavegacionAPunto navegacionAPunto = new NavegacionAPunto(this, staredCallback, maxMagnitude, cornerDistanceMod, finalOrientation.HasValue ? null : stoppedCallback, OnlyStrafe);
			navegacionAPunto.target = target;
			m_colaDeNavegacion.Insert(0, navegacionAPunto);
			if (finalOrientation.HasValue)
			{
				NavegacionTurnTo navegacionTurnTo = new NavegacionTurnTo(this, null, stoppedCallback);
				navegacionTurnTo.worldDirection = finalOrientation.Value;
				navegacionTurnTo.errorAngleMod = 1f;
				navegacionTurnTo.startVelMod = 1f;
				navegacionTurnTo.stopVelMod = 1f;
				m_colaDeNavegacion.Insert(0, navegacionTurnTo);
			}
		}

		public void TurnTo(Vector3 worldDirection, bool interrupt, float errorAngleMod = 1f, float startVelMod = 1f, float stopVelMod = 1f, Action staredCallback = null, Action<bool> stoppedCallback = null)
		{
			if (interrupt)
			{
				Interrupt();
			}
			NavegacionTurnTo navegacionTurnTo = new NavegacionTurnTo(this, staredCallback, stoppedCallback);
			navegacionTurnTo.worldDirection = worldDirection;
			navegacionTurnTo.errorAngleMod = errorAngleMod;
			navegacionTurnTo.startVelMod = startVelMod;
			navegacionTurnTo.stopVelMod = stopVelMod;
			m_colaDeNavegacion.Insert(0, navegacionTurnTo);
		}

		public override void OnUpdateEvent1()
		{
			if (m_SimpleFemalePoseLoader.tipoDePose != TipoDePose.dePieRigida)
			{
				return;
			}
			m_SimpleFemalePoseLoader.animator.SetFloat(FemaleAnimController.FemaleAnimatorVariables.LegSwitch, 1f);
			float y = m_FemaleChar.bones.footR.posicionFinal.y;
			float y2 = m_FemaleChar.bones.footL.posicionFinal.y;
			bool value = y > y2;
			m_SimpleFemalePoseLoader.animator.SetBool(FemaleAnimController.FemaleAnimatorVariables.IsRightLegUp, value);
			if (m_currentNavigation != null && m_currentNavigation.stared && m_currentNavigation.finished)
			{
				this.onNavStoped?.Invoke(m_currentNavigation);
				m_currentNavigation = null;
			}
			if (m_currentNavigation == null && m_colaDeNavegacion.Count > 0 && m_SimpleFemalePoseLoader.CanAnimatedTraslate())
			{
				int index = m_colaDeNavegacion.Count - 1;
				m_currentNavigation = m_colaDeNavegacion[index];
				m_colaDeNavegacion.RemoveAt(index);
			}
			if (m_currentNavigation != null)
			{
				if (!m_currentNavigation.stared)
				{
					this.onNavStarting?.Invoke(m_currentNavigation);
					m_currentNavigation.Start();
				}
				m_currentNavigation.Update();
			}
			else
			{
				m_SimpleFemalePoseLoader.StopMoving();
			}
			int layerMaskGround = ConfiguracionGlobal.layersStatic.layerMaskGround;
			if (Physics.Raycast(m_FemaleChar.rootBoneTransform.position + Vector3.up * m_FemaleChar.estatura * 0.5f, Vector3.down, out var hitInfo, m_FemaleChar.estatura, layerMaskGround, QueryTriggerInteraction.Ignore))
			{
				m_FemaleChar.bodyAnimator.transform.position = hitInfo.point;
			}
		}

		private static TurnStyle GetTurnStyle(float angle)
		{
			angle = Mathf.Abs(angle);
			if (angle <= 90f)
			{
				return TurnStyle._90;
			}
			if (angle <= 180f)
			{
				return TurnStyle._180;
			}
			throw new ArgumentOutOfRangeException("not a valdi turn angle: " + angle);
		}

		[Obsolete("", true)]
		private static void GetStartAndEndAngles(float angle, out float startAngle, out float endAngle)
		{
			float num = Mathf.Abs(angle);
			if (num < 90f)
			{
				startAngle = 46f;
				float x = Mathf.InverseLerp(0f, 90f, num);
				num = Mathf.Lerp(0f, 90f, x.OutPow(6f));
			}
			else
			{
				startAngle = 136f;
				float x2 = Mathf.InverseLerp(90f, 180f, num);
				num = Mathf.Lerp(90f, 180f, x2.OutPow(6f));
			}
			angle = ((angle < 0f) ? (0f - num) : num);
			startAngle = ((angle < 0f) ? (0f - startAngle) : startAngle);
			endAngle = angle;
		}

		private static void GetCurrentLocalDirectionAndAngle(Vector3 worldDirection, Transform character, out Vector3 localdirection, out float localAngle)
		{
			worldDirection.y = character.position.y;
			localdirection = character.InverseTransformDirection(worldDirection);
			localdirection = localdirection.normalized;
			localAngle = Mathf.Atan2(localdirection.x, localdirection.z) * 57.29578f;
		}

		private void OnDrawGizmos()
		{
			m_currentNavigation?.Visualize();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "go to test target"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			NavToTarget(m_testTarget, interrupt: true, 1f, 1f, OnlyStrafe: false);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "turn to test target"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar2();
			TurnTo(m_testTarget.position - m_FemaleChar.bodyAnimator.transform.position, interrupt: true);
		}
	}
}
