using System;
using Assets.FinalIk;
using RootMotion;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[Serializable]
	public sealed class InteractionLookAtV2 : InteractionLookAt
	{
		public bool debugLog;

		private ILookAtIK m_manager;

		private OjosLookAtManager m_ojosManager;

		[SerializeField]
		private int slotTargetIndex;

		public InteractionLookAtV2(InteractionLookAt old, ILookAtIK manager, OjosLookAtManager ojosManager, int slotIndex)
		{
			ik = manager.mainLookAtIK;
			lerpSpeed = old.lerpSpeed;
			weightSpeed = old.weightSpeed;
			if (weightSpeed <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (manager == null)
			{
				throw new ArgumentNullException("manager", "manager null reference.");
			}
			if (ojosManager == null)
			{
				throw new ArgumentNullException("ojosManager", "ojosManager null reference.");
			}
			m_manager = manager;
			m_ojosManager = ojosManager;
			slotTargetIndex = slotIndex;
			if (slotTargetIndex < 0)
			{
				throw new InvalidOperationException();
			}
		}

		public override void Look(Transform target, float time)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			lookAtTarget = target;
			stopLookTime = time;
			if (debugLog)
			{
				Debug.Log(lookAtTarget.name + " comenzando a mirar con tiempo de ejecucion de: " + (stopLookTime - Time.time), (UnityEngine.Object)m_manager);
			}
			if (Time.time >= stopLookTime)
			{
				if (Application.isEditor)
				{
					Debug.Break();
				}
				throw new InvalidOperationException();
			}
		}

		public override void Update()
		{
			LookAtTargetWieghtPar lookAtTargetWieghtPar = m_manager.targets.segundarios.ObtenerSlot(slotTargetIndex);
			LookAtTargetWieghtPar lookAtTargetWieghtPar2 = m_ojosManager.segundarios.ObtenerSlot(slotTargetIndex);
			try
			{
				if (m_manager == null || m_ojosManager == null || lookAtTarget == null)
				{
					return;
				}
				if (isPaused)
				{
					stopLookTime += Time.deltaTime;
				}
				float num = ((Time.time < stopLookTime) ? weightSpeed : (0f - weightSpeed));
				weight = Mathf.Clamp(weight + num * Time.deltaTime, 0f, 1f);
				if (Time.time < stopLookTime)
				{
					weight = Mathf.Clamp(weight, 0.0001f, 1f);
				}
				lookAtTargetWieghtPar.weight = (lookAtTargetWieghtPar2.weight = Interp.Float(weight, InterpolationMode.InOutQuintic));
				lookAtTargetWieghtPar.LookAtTarget.Set(lookAtTarget.position);
				lookAtTargetWieghtPar.LookAtTarget.config.lookAtVelocityMod = lerpSpeed;
				lookAtTargetWieghtPar.LookAtTarget.config.usarMaxAngleDeVision = false;
				lookAtTargetWieghtPar2.LookAtTarget.Set(lookAtTarget.position);
				lookAtTargetWieghtPar2.LookAtTarget.config.lookAtVelocityMod = lerpSpeed;
				lookAtTargetWieghtPar2.LookAtTarget.config.usarMaxAngleDeVision = false;
				if (weight <= 0f)
				{
					if (Time.time < stopLookTime)
					{
						Debug.LogWarning(lookAtTarget.name + " liberado. antes de tiempo", (UnityEngine.Object)m_manager);
					}
					if (debugLog)
					{
						Debug.Log(lookAtTarget.name + " liberado.", (UnityEngine.Object)m_manager);
					}
					lookAtTarget = null;
				}
				firstFBBIKSolve = true;
			}
			finally
			{
				if (lookAtTarget == null)
				{
					lookAtTargetWieghtPar.LookAtTarget.config.lookAtVelocityMod = 1f;
					lookAtTargetWieghtPar.weight = 0f;
					lookAtTargetWieghtPar.LookAtTarget.Clear();
					lookAtTargetWieghtPar2.LookAtTarget.config.lookAtVelocityMod = 1f;
					lookAtTargetWieghtPar2.weight = 0f;
					lookAtTargetWieghtPar2.LookAtTarget.Clear();
				}
			}
		}

		public Transform ObtenerElLookAtTargetActual()
		{
			return lookAtTarget;
		}

		public override void SolveHead()
		{
		}

		public override void SolveSpine()
		{
		}
	}
}
