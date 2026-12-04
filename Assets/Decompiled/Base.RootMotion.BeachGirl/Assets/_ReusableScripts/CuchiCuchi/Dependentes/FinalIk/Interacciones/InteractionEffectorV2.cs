using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Poses;
using RootMotion;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[Serializable]
	public sealed class InteractionEffectorV2 : InteractionEffector
	{
		private PoserDeInterSys m_poser;

		private float tiempo;

		private float wPeso;

		private float m_timeWeight;

		private bool m_iterationsUsed;

		private int m_defaultIterations;

		private bool m_isInitiating;

		private bool m_wasPaused;

		private bool m_firstUpdate;

		private bool m_stoped;

		public InteractionObjectV2Base interactionObjectV2 => base.interactionObject as InteractionObjectV2Base;

		public bool inInteractionConV2 => interactionObjectV2 != null;

		public float InteractionWeight => wPeso;

		public float timeWeight => m_timeWeight;

		public float tiempoEjecutandose => tiempo;

		public InteractionEffectorV2(FullBodyBipedEffector effectorType)
			: base(effectorType)
		{
		}

		public float GetDefaultValueDeWeightCurveType(InteractionObject.WeightCurve.Type tipo)
		{
			return tipo switch
			{
				InteractionObject.WeightCurve.Type.PositionWeight => defaultPositionWeight, 
				InteractionObject.WeightCurve.Type.RotationWeight => defaultRotationWeight, 
				InteractionObject.WeightCurve.Type.PositionOffsetX => 0f, 
				InteractionObject.WeightCurve.Type.PositionOffsetY => 0f, 
				InteractionObject.WeightCurve.Type.PositionOffsetZ => 0f, 
				InteractionObject.WeightCurve.Type.Pull => defaultPull, 
				InteractionObject.WeightCurve.Type.Reach => defaultReach, 
				InteractionObject.WeightCurve.Type.RotateBoneWeight => 0f, 
				InteractionObject.WeightCurve.Type.Push => defaultPull, 
				InteractionObject.WeightCurve.Type.PushParent => defaultPushParent, 
				InteractionObject.WeightCurve.Type.PoserWeight => 0f, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public override void Initiate(InteractionSystem interactionSystem)
		{
			m_isInitiating = true;
			base.Initiate(interactionSystem);
			poser = null;
			InteractionSystemV3 interactionSystemV = interactionSystem as InteractionSystemV3;
			if (effector != null && interactionSystemV != null)
			{
				m_poser = interactionSystemV.GetPoserDeBone(effector.bone);
			}
			m_isInitiating = false;
		}

		private void ForzeResetToDefaults()
		{
			resetTimer = 0f;
			if (effector.isEndEffector)
			{
				interactionSystem.ik.solver.GetChain(base.effectorType).pull = defaultPull;
				interactionSystem.ik.solver.GetChain(base.effectorType).reach = defaultReach;
				interactionSystem.ik.solver.GetChain(base.effectorType).push = defaultPush;
				interactionSystem.ik.solver.GetChain(base.effectorType).pushParent = defaultPushParent;
			}
			effector.positionWeight = defaultPositionWeight;
			effector.rotationWeight = defaultRotationWeight;
			interactionSystem.ik.solver.iterations = m_defaultIterations;
			defaults = true;
		}

		protected override void StoreDefaults()
		{
			if (!m_isInitiating && !defaults)
			{
				ForzeResetToDefaults();
			}
			m_defaultIterations = interactionSystem.ik.solver.iterations;
			base.StoreDefaults();
		}

		public override bool ResetToDefaults(float speed)
		{
			if (!base.ResetToDefaults(speed))
			{
				return false;
			}
			if (m_iterationsUsed)
			{
				interactionSystem.ik.solver.iterations = Mathf.FloorToInt(Mathf.Lerp(m_defaultIterations, interactionSystem.ik.solver.iterations, resetTimer));
			}
			if (resetTimer <= 0f)
			{
				m_iterationsUsed = false;
			}
			return true;
		}

		public void TemporalResetToDefaults()
		{
			if (effector.isEndEffector)
			{
				if (pullUsed)
				{
					interactionSystem.ik.solver.GetChain(base.effectorType).pull = defaultPull;
				}
				if (reachUsed)
				{
					interactionSystem.ik.solver.GetChain(base.effectorType).reach = defaultReach;
				}
				if (pushUsed)
				{
					interactionSystem.ik.solver.GetChain(base.effectorType).push = defaultPush;
				}
				if (pushParentUsed)
				{
					interactionSystem.ik.solver.GetChain(base.effectorType).pushParent = defaultPushParent;
				}
			}
			if (positionWeightUsed)
			{
				effector.positionWeight = defaultPositionWeight;
			}
			if (rotationWeightUsed)
			{
				effector.rotationWeight = defaultRotationWeight;
			}
		}

		protected override void RotateInteractionTarget()
		{
			if (interactionObjectV2 == null)
			{
				base.RotateInteractionTarget();
			}
			else if ((base.effectorType == FullBodyBipedEffector.LeftHand || base.effectorType == FullBodyBipedEffector.RightHand) && interactionObjectV2.fixHandsInteractionTargetTwistWeight * interactionTarget.fixHandsInteractionTargetTwistWeightMod > 0f)
			{
				Vector3 vec = effector.planeBone1.position - effector.planeBone2.position;
				Vector3 a = effector.bone.position - effector.planeBone1.position;
				float magnitude = a.magnitude;
				float magnitude2 = magnitude / 2f;
				Vector3 vec2 = a.normalized + vec.normalized;
				vec2 = vec2.SetMagnitud(magnitude2);
				Vector3 b = vec.SetMagnitud(magnitude);
				Vector3 vector = MathfExtension.SlerpConMedio(a, vec2, b, interactionObjectV2.fixHandsInteractionTargetTwistWeight * interactionTarget.fixHandsInteractionTargetTwistWeightMod);
				interactionTarget.RotateTo(effector.planeBone1.position + vector);
			}
			else
			{
				base.RotateInteractionTarget();
			}
		}

		public override bool Start(InteractionObject interactionObject, string tag, float fadeInTime, bool interrupt)
		{
			if (!base.Start(interactionObject, tag, fadeInTime, interrupt))
			{
				return false;
			}
			m_firstUpdate = true;
			m_stoped = false;
			if (m_poser != null)
			{
				if (m_poser.poseRoot == null)
				{
					m_poser.weight = 0f;
				}
				if (interactionTarget != null)
				{
					m_poser.poseRoot = target.transform;
				}
				else
				{
					m_poser.poseRoot = null;
				}
				m_poser.AutoMapping();
			}
			InteractionObjectV2Base interactionObjectV2Base = interactionObject as InteractionObjectV2Base;
			if (interactionObjectV2Base != null)
			{
				interactionObjectV2Base.OnStartInteraction(interactionSystem, this);
			}
			tiempo = 0f;
			wPeso = 0f;
			m_timeWeight = 0f;
			m_iterationsUsed = (interactionObject as InteractionObjectV2Base)?.CurveUsed(InteractionObjectV2Base.CustomCurva.Type.iterations) == true;
			m_wasPaused = false;
			return true;
		}

		public override void Update(Transform root, float speed)
		{
			InteractionObjectV2Base interactionObjectV2Base = base.interactionObject as InteractionObjectV2Base;
			if (!base.inInteraction || interactionObjectV2Base == null)
			{
				base.Update(root, speed);
				return;
			}
			if (m_wasPaused)
			{
				speed = Mathf.Clamp(interactionObjectV2Base.speedOutMod.total, 0.0001f, 10000f) * speed;
			}
			else if (!m_firstUpdate)
			{
				speed = Mathf.Clamp(interactionObjectV2Base.speedInMod.total, 0.0001f, 10000f) * speed;
			}
			if (m_firstUpdate)
			{
				speed = Mathf.Clamp(interactionObjectV2Base.initialSpeedInMod.total, 0.0001f, 10000f) * speed;
				interactionObjectV2Base.initialSpeedInMod = new ValorModificable(interactionObjectV2Base.defaultSpeedMod);
				m_firstUpdate = false;
			}
			if (Time.deltaTime > 0f)
			{
				speed = Mathf.Min(speed, length / 2f / Time.deltaTime);
			}
			if (base.isPaused)
			{
				m_wasPaused = true;
				m_timeWeight = 0.5f;
				interactionObjectV2Base.Applying(interactionSystem.ik.solver, this, base.effectorType, interactionTarget, timer, weight);
				base.Update(root, speed);
				interactionObjectV2Base.Applyed(interactionSystem.ik.solver, this, base.effectorType, interactionTarget, timer, weight, stopedOnUpdate: false);
				return;
			}
			tiempo = timer + Time.deltaTime * speed * ((interactionTarget != null) ? interactionTarget.interactionSpeedMlp : 1f);
			wPeso = Mathf.Clamp(weight + Time.deltaTime * fadeInSpeed * speed, 0f, 1f);
			m_timeWeight = Mathf.InverseLerp(0f, length, tiempo);
			interactionObjectV2Base.Applying(interactionSystem.ik.solver, this, base.effectorType, interactionTarget, tiempo, wPeso);
			float value = base.interactionObject.GetValue(InteractionObject.WeightCurve.Type.PoserWeight, interactionTarget, tiempo);
			if (m_poser != null)
			{
				m_poser.weight = Mathf.Lerp(m_poser.weight, value, wPeso);
			}
			else if (value > 0f)
			{
				Warning.Log("InteractionObject " + base.interactionObject.name + " has a curve/multipler for Poser Weight, but the bone of effector " + base.effectorType.ToString() + " has no HandPoser/GenericPoser attached.", effector.bone);
			}
			base.Update(root, speed);
			if (!m_stoped && !(tiempo >= length))
			{
				interactionObjectV2Base.Applyed(interactionSystem.ik.solver, this, base.effectorType, interactionTarget, tiempo, wPeso, stopedOnUpdate: false);
			}
		}

		public override bool Pause()
		{
			bool result = base.Pause();
			if (base.isPaused)
			{
				InteractionObjectV2Base interactionObjectV2Base = base.interactionObject as InteractionObjectV2Base;
				if (interactionObjectV2Base != null)
				{
					interactionObjectV2Base.OnPausedInteraction(interactionSystem, this);
				}
			}
			return result;
		}

		public override bool Resume()
		{
			bool result = base.Resume();
			if (!base.isPaused)
			{
				InteractionObjectV2Base interactionObjectV2Base = base.interactionObject as InteractionObjectV2Base;
				if (interactionObjectV2Base != null)
				{
					interactionObjectV2Base.OnResumedInteraction(interactionSystem, this);
				}
			}
			return result;
		}

		public override bool Stop()
		{
			try
			{
				InteractionObjectV2Base interactionObjectV2Base = base.interactionObject as InteractionObjectV2Base;
				if (!base.inInteraction || interactionObjectV2Base == null)
				{
					return base.Stop();
				}
				if (tiempo >= length)
				{
					interactionObjectV2Base.Applyed(interactionSystem.ik.solver, this, base.effectorType, interactionTarget, tiempo, wPeso, stopedOnUpdate: true);
				}
				if (m_poser != null && !pickedUp)
				{
					m_poser.weight = 0f;
				}
				interactionObjectV2Base.OnStopInteraction(interactionSystem, interactionSystem.ik.solver, this);
				effector.position = effector.bone.position;
				effector.rotation = effector.bone.rotation;
				return base.Stop();
			}
			finally
			{
				m_stoped = true;
				tiempo = 0f;
				wPeso = 0f;
				m_timeWeight = 0f;
			}
		}
	}
}
