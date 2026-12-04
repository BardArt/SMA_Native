using System;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	[RequireComponent(typeof(DetectorDeCollisionesDeCamaraDeCharacter))]
	public class MoverHombrosDeCharParaEscaparDeCollisionDeCamera : CustomUpdatedMonobehaviourBase
	{
		public bool activado = true;

		private DetectorDeCollisionesDeCamaraDeCharacter m_DetectorDeCollisionesDeCamaraDeCharacter;

		private FullBodyBipedIK m_ik;

		private IKEffector m_hombroL;

		private IKEffector m_hombroR;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_lastDirection;

		public bool debugDraw;

		public float modDistancia = 6f;

		public float maxVelocity = 2f;

		public float positionOffsetToRadiusMod = 0.15f;

		public float velocidadModPorNoObstaculo = 0.25f;

		public float velocidadPorDisminucion = 0.1f;

		[Header("Distance To Target")]
		public bool usarDistanceToTarget;

		public float distanceToTargetToMaxVelocity = 0.01f;

		public float distanceToTargetOutPower = 0.1f;

		[Header("Distance To Scape")]
		public float distanceScapeToMaxVelocity = 0.08f;

		public float distanceScapeOutPower = 0.1f;

		private float m_lastVelocidadBajandoNoObs;

		private float m_lastVelocidadBajandoMenosDis;

		public sealed override int updateEvent1Index => 41;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DetectorDeCollisionesDeCamaraDeCharacter = GetComponent<DetectorDeCollisionesDeCamaraDeCharacter>();
			if (!m_DetectorDeCollisionesDeCamaraDeCharacter.isAwaken)
			{
				m_DetectorDeCollisionesDeCamaraDeCharacter.ManualAwake();
			}
			if (m_DetectorDeCollisionesDeCamaraDeCharacter.puppetChar.character.isStared)
			{
				Character_stared(m_DetectorDeCollisionesDeCamaraDeCharacter.puppetChar.character);
			}
			else
			{
				m_DetectorDeCollisionesDeCamaraDeCharacter.puppetChar.character.stared += Character_stared;
			}
		}

		private void Character_stared(object sender)
		{
			if (m_DetectorDeCollisionesDeCamaraDeCharacter?.puppetChar?.puppetBehaviour != null)
			{
				if (!m_DetectorDeCollisionesDeCamaraDeCharacter.puppetChar.puppetBehaviour.estaIniciado)
				{
					BehaviourPuppet puppetBehaviour = m_DetectorDeCollisionesDeCamaraDeCharacter.puppetChar.puppetBehaviour;
					puppetBehaviour.OnPostInitiate = (BehaviourBase.BehaviourDelegate)Delegate.Combine(puppetBehaviour.OnPostInitiate, new BehaviourBase.BehaviourDelegate(OnPostInitiatePuppetBeha));
				}
				else
				{
					OnPostInitiatePuppetBeha();
				}
			}
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ik = this.GetComponentEnCharacter<FullBodyBipedIK>();
			if (m_ik == null)
			{
				throw new ArgumentNullException("m_ik", "m_ik null reference.");
			}
			if (m_ik.esSolverIniciado)
			{
				SEtEfecctors();
				return;
			}
			IKSolverFullBodyBiped solver = m_ik.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostInitiate, new IKSolver.UpdateDelegate(SEtEfecctors));
		}

		private void OnPostInitiatePuppetBeha()
		{
			BehaviourPuppet puppetBehaviour = m_DetectorDeCollisionesDeCamaraDeCharacter.puppetChar.puppetBehaviour;
			puppetBehaviour.OnPostInitiate = (BehaviourBase.BehaviourDelegate)Delegate.Remove(puppetBehaviour.OnPostInitiate, new BehaviourBase.BehaviourDelegate(OnPostInitiatePuppetBeha));
			m_DetectorDeCollisionesDeCamaraDeCharacter.puppetChar.puppetBehaviour.onLoseBalance.unityEvent.AddListener(OnLoseBalance);
			m_DetectorDeCollisionesDeCamaraDeCharacter.puppetChar.puppetBehaviour.onRegainBalance.unityEvent.AddListener(OnRegainBalance);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_DetectorDeCollisionesDeCamaraDeCharacter?.puppetChar?.puppetBehaviour?.onLoseBalance.unityEvent?.RemoveListener(OnLoseBalance);
			m_DetectorDeCollisionesDeCamaraDeCharacter?.puppetChar?.puppetBehaviour?.onRegainBalance.unityEvent?.RemoveListener(OnRegainBalance);
		}

		private void OnLoseBalance()
		{
			m_DetectorDeCollisionesDeCamaraDeCharacter.activado = false;
			activado = false;
		}

		private void OnRegainBalance()
		{
			m_DetectorDeCollisionesDeCamaraDeCharacter.activado = true;
			activado = true;
		}

		private void SEtEfecctors()
		{
			IKSolverFullBodyBiped solver = m_ik.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostInitiate, new IKSolver.UpdateDelegate(SEtEfecctors));
			m_hombroL = m_ik.solver.leftShoulderEffector;
			m_hombroR = m_ik.solver.rightShoulderEffector;
		}

		public sealed override void OnUpdateEvent1()
		{
			V1();
			_ = debugDraw;
		}

		private void V2()
		{
			Vector3 vector = (m_lastDirection = m_DetectorDeCollisionesDeCamaraDeCharacter.direccionDeEscapeCalculada * modDistancia);
			m_hombroL.positionOffset += vector;
			m_hombroR.positionOffset += vector;
			if (positionOffsetToRadiusMod > 0f)
			{
				m_DetectorDeCollisionesDeCamaraDeCharacter.cameraTrigger.radius = m_DetectorDeCollisionesDeCamaraDeCharacter.defaultCameraTriggerRadius + m_lastDirection.magnitude * positionOffsetToRadiusMod;
			}
		}

		private void V1()
		{
			float num = 1f;
			Vector3 vector;
			if (activado)
			{
				vector = m_DetectorDeCollisionesDeCamaraDeCharacter.direccionDeEscapeCalculada * modDistancia;
				num = 1f;
			}
			else
			{
				vector = Vector3.zero;
				num = 10f;
			}
			if (vector == Vector3.zero)
			{
				m_lastVelocidadBajandoNoObs = Mathf.MoveTowards(m_lastVelocidadBajandoNoObs, velocidadModPorNoObstaculo, Time.deltaTime * 0.25f);
				num *= m_lastVelocidadBajandoNoObs;
			}
			else
			{
				float magnitude = vector.magnitude;
				float num2 = Mathf.InverseLerp(0f, distanceScapeToMaxVelocity * modDistancia, magnitude).OutPow(distanceScapeOutPower);
				num *= num2;
				if (vector.sqrMagnitude > m_lastDirection.sqrMagnitude)
				{
					m_lastVelocidadBajandoNoObs = 0f;
					m_lastVelocidadBajandoMenosDis = 0f;
					if (usarDistanceToTarget)
					{
						float magnitude2 = (vector - m_lastDirection).magnitude;
						float t = Mathf.InverseLerp(0f, distanceToTargetToMaxVelocity * modDistancia, magnitude2).OutPow(distanceToTargetOutPower);
						num *= Mathf.Lerp(1f, 2f, t);
					}
				}
				else
				{
					m_lastVelocidadBajandoMenosDis = Mathf.MoveTowards(m_lastVelocidadBajandoMenosDis, velocidadPorDisminucion, Time.deltaTime * 0.25f);
					num *= m_lastVelocidadBajandoMenosDis;
				}
			}
			float num3 = maxVelocity * Time.deltaTime * num * m_DetectorDeCollisionesDeCamaraDeCharacter.cameraScaleCalculada;
			m_lastDirection = Vector3.RotateTowards(m_lastDirection, vector, num3, num3);
			m_hombroL.positionOffset += m_lastDirection;
			m_hombroR.positionOffset += m_lastDirection;
			if (positionOffsetToRadiusMod > 0f && m_DetectorDeCollisionesDeCamaraDeCharacter.cameraTrigger != null)
			{
				m_DetectorDeCollisionesDeCamaraDeCharacter.cameraTrigger.radius = Mathf.Min(m_DetectorDeCollisionesDeCamaraDeCharacter.defaultCameraTriggerRadius * 2f, m_DetectorDeCollisionesDeCamaraDeCharacter.defaultCameraTriggerRadius + m_lastDirection.magnitude * positionOffsetToRadiusMod);
			}
		}
	}
}
