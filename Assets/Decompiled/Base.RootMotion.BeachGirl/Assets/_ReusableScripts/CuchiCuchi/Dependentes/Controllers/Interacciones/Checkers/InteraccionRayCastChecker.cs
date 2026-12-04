using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers
{
	public class InteraccionRayCastChecker : InteraccionChecker
	{
		public bool debugDraw;

		private static RaycastHit[] results = new RaycastHit[100];

		public override bool DoCheck()
		{
			Transform obstacle;
			Vector3 worldPosition;
			return DoCheck(out obstacle, out worldPosition);
		}

		public override bool DoCheck(out Transform obstacle, out Vector3 worldPosition)
		{
			bool ejecutandose = m_Interaccion.ejecutandose;
			for (int i = 0; i < m_Interaccion.datosDeParesDeEfecctors.effectorsInteractions.Count; i++)
			{
				InteraccionEffectorParInfo interaccionEffectorParInfo = m_Interaccion.datosDeParesDeEfecctors.effectorsInteractions[i];
				if (interaccionEffectorParInfo.activado && interaccionEffectorParInfo.isValid && CheckObj(interaccionEffectorParInfo.interactionObject, ejecutandose, out obstacle, out worldPosition))
				{
					return true;
				}
			}
			obstacle = null;
			worldPosition = Vector3.zero;
			return false;
		}

		private bool CheckObj(InteractionObjectV2Base obj, bool ejecutandose, out Transform obstacle, out Vector3 worldPosition)
		{
			if (obj == null)
			{
				obstacle = null;
				worldPosition = Vector3.zero;
				return false;
			}
			int layerMask = checking.GetLayerMask(extraLayerMask);
			InteractionTarget[] targets = obj.GetTargets();
			InteractionTargetTValle[] customTargets = obj.GetCustomTargets();
			foreach (InteractionTarget interactionTarget in targets)
			{
				_ = debugDraw;
				if ((interactionTarget.effectorType == FullBodyBipedEffector.Body || interactionTarget.effectorType == FullBodyBipedEffector.LeftShoulder || interactionTarget.effectorType == FullBodyBipedEffector.RightShoulder || interactionTarget.effectorType == FullBodyBipedEffector.LeftThigh || interactionTarget.effectorType == FullBodyBipedEffector.RightThigh) && Check(interactionTarget.transform, interactionTarget.effectorType, layerMask, ejecutandose, out var hit))
				{
					obstacle = hit.transform;
					worldPosition = hit.point;
					return true;
				}
			}
			foreach (InteractionTargetTValle interactionTargetTValle in customTargets)
			{
				_ = debugDraw;
				if (interactionTargetTValle.effectorType == CustomBipedEffector.head && Check(interactionTargetTValle.transform, interactionTargetTValle.effectorType, layerMask, ejecutandose, out var hit2))
				{
					obstacle = hit2.transform;
					worldPosition = hit2.point;
					return true;
				}
			}
			obstacle = null;
			worldPosition = Vector3.zero;
			return false;
		}

		private bool Check(Transform target, CustomBipedEffector effector, int layerMask, bool ejecutandose, out RaycastHit hit)
		{
			DatosDeBoneBase datosDeBoneBase = base.currentCharacter.bones.Obtener(effector.ParceAHumanBone());
			if (Check(start: ejecutandose ? datosDeBoneBase.animationPosition : datosDeBoneBase.posicionFinal, owner: base.currentCharacter, end: target.transform.position, layerMask: layerMask, debugDraw: debugDraw, hit: out hit))
			{
				return true;
			}
			return false;
		}

		private bool Check(Transform target, FullBodyBipedEffector effector, int layerMask, bool ejecutandose, out RaycastHit hit)
		{
			DatosDeBoneBase datosDeBoneBase = base.currentCharacter.bones.Obtener(effector.ParceAHumanBone());
			if (Check(start: ejecutandose ? datosDeBoneBase.animationPosition : datosDeBoneBase.posicionFinal, owner: base.currentCharacter, end: target.transform.position, layerMask: layerMask, debugDraw: debugDraw, hit: out hit))
			{
				return true;
			}
			return false;
		}

		private static bool Check(IAnimatorCharacter owner, Vector3 start, Vector3 end, int layerMask, bool debugDraw, out RaycastHit hit)
		{
			Vector3 direction = end - start;
			int num = Physics.RaycastNonAlloc(start, direction, results, direction.magnitude, layerMask, QueryTriggerInteraction.Ignore);
			bool flag = false;
			hit = default(RaycastHit);
			for (int i = 0; i < num; i++)
			{
				RaycastHit raycastHit = results[i];
				results[i] = default(RaycastHit);
				if (!owner.ObjetoMePertenece(raycastHit.collider.transform))
				{
					hit = raycastHit;
					flag = true;
					break;
				}
			}
			if (debugDraw)
			{
				if (flag)
				{
					Debug.DrawLine(start, hit.point, Color.red, 2f, depthTest: false);
				}
				else
				{
					Debug.DrawLine(start, end, Color.green, 2f, depthTest: false);
				}
			}
			return flag;
		}
	}
}
