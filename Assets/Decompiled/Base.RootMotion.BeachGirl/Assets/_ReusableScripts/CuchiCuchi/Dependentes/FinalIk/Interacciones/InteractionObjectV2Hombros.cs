using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using RootMotion;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public sealed class InteractionObjectV2Hombros : InteractionObjectV2Base
	{
		[Header("Hombros Configs")]
		public MultiplicadorNormal hombroMulti;

		private IHombrosIKEffector m_hombrosIKEffector;

		protected override void OnStartInteractionOnSystem(InteractionSystem interactionSystem)
		{
			base.OnStartInteractionOnSystem(interactionSystem);
			m_hombrosIKEffector = BuscarHombrosIKEffector(interactionSystem, this);
			if (m_hombrosIKEffector == null)
			{
				Debug.LogWarning("InteractionObjectV2Hombros no encontro IHombrosIKEffector");
			}
		}

		protected override void OnStopInteractionOnSystem(InteractionSystem interactionSystem)
		{
			base.OnStopInteractionOnSystem(interactionSystem);
			m_hombrosIKEffector = null;
		}

		public sealed override void Applying(IKSolverFullBodyBiped solver, InteractionEffector interactionEffector, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight)
		{
			try
			{
				if ((effector == FullBodyBipedEffector.LeftShoulder || effector == FullBodyBipedEffector.RightShoulder) && m_hombrosIKEffector != null && ContieneTargetDeHombro(effector, out var customTarget) && hombroMulti.active)
				{
					int weightCurveIndex = GetWeightCurveIndex(hombroMulti.curve);
					if (weightCurveIndex != -1)
					{
						IHombroIKEffector hombroIKEffector = m_hombrosIKEffector.Obtener(effector);
						float value = hombroMulti.GetValue(weightCurves[weightCurveIndex], timer, m_estado);
						hombroIKEffector.rotation = customTarget.transform.rotation;
						hombroIKEffector.rotationWeight = Mathf.Lerp(0f, value, weight);
					}
					else if (!Warning.logged)
					{
						Warning.Log("InteractionObject Multiplier curve " + hombroMulti.curve.ToString() + "does not exist.", base.transform);
					}
				}
			}
			finally
			{
				base.Applying(solver, interactionEffector, effector, target, timer, weight);
			}
		}

		private bool ContieneTargetDeHombro(FullBodyBipedEffector effector, out InteractionTargetTValle customTarget)
		{
			customTarget = null;
			bool flag;
			switch (effector)
			{
			case FullBodyBipedEffector.LeftShoulder:
				flag = true;
				break;
			case FullBodyBipedEffector.RightShoulder:
				flag = false;
				break;
			default:
				return false;
			}
			for (int i = 0; i < m_customTargets.Length; i++)
			{
				if (flag)
				{
					if (m_customTargets[i].effectorType == CustomBipedEffector.hombroIzquierdo)
					{
						customTarget = m_customTargets[i];
						return true;
					}
				}
				else if (m_customTargets[i].effectorType == CustomBipedEffector.hombroDerecho)
				{
					customTarget = m_customTargets[i];
					return true;
				}
			}
			return false;
		}

		private static IHombrosIKEffector BuscarHombrosIKEffector(InteractionSystem interactionSystem, InteractionObjectV2Hombros objeto)
		{
			try
			{
				if (interactionSystem == null)
				{
					throw new NotSupportedException("se puede hacer con el solver, pero gastaria mucho tiempo de cpu");
				}
				if (interactionSystem.ik == null)
				{
					throw new InvalidOperationException("interaction system no esta inicializado");
				}
				return interactionSystem.ik.GetComponentInChildren<IHombrosIKEffector>() ?? throw new NotSupportedException("se podria buscar en root, pero es mejor q este junto al ik");
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return null;
			}
		}
	}
}
