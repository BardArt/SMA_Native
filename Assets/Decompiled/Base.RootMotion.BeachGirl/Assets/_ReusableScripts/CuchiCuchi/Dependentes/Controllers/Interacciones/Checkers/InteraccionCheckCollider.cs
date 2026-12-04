using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers
{
	public class InteraccionCheckCollider : InteraccionChecker
	{
		private PuppetMaster m_currentPuppetMaster;

		public float radiusMod = 0.5f;

		public bool debugDraw;

		public List<FullBodyBipedEffector> effectorsToCheck = new List<FullBodyBipedEffector>
		{
			FullBodyBipedEffector.Body,
			FullBodyBipedEffector.LeftShoulder,
			FullBodyBipedEffector.RightShoulder,
			FullBodyBipedEffector.LeftThigh,
			FullBodyBipedEffector.RightThigh
		};

		public List<CustomBipedEffector> customEffectorsToCheck = new List<CustomBipedEffector> { CustomBipedEffector.head };

		private Func<Collider, bool> m_colliderEsValido;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_colliderEsValido = ColliderEsValido;
		}

		private bool ColliderEsValido(Collider hitted)
		{
			return !base.currentCharacter.ObjetoMePertenece(hitted.transform);
		}

		public override bool DoCheck()
		{
			Transform obstacle;
			Vector3 worldPosition;
			return DoCheck(out obstacle, out worldPosition);
		}

		public override bool DoCheck(out Transform obstacle, out Vector3 worldPosition)
		{
			m_currentPuppetMaster = base.currentCharacter.GetComponentEnRoot<PuppetMaster>();
			if (m_currentPuppetMaster == null)
			{
				throw new ArgumentNullException("m_currentPuppetMaster", "m_currentPuppetMaster null reference.");
			}
			for (int i = 0; i < m_Interaccion.datosDeParesDeEfecctors.effectorsInteractions.Count; i++)
			{
				InteraccionEffectorParInfo interaccionEffectorParInfo = m_Interaccion.datosDeParesDeEfecctors.effectorsInteractions[i];
				if (interaccionEffectorParInfo.activado && interaccionEffectorParInfo.isValid && CheckObj(interaccionEffectorParInfo.interactionObject, out obstacle, out worldPosition))
				{
					return true;
				}
			}
			obstacle = null;
			worldPosition = Vector3.zero;
			return false;
		}

		private bool CheckObj(InteractionObjectV2Base obj, out Transform obstacle, out Vector3 worldPosition)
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
				if (effectorsToCheck.Contains(interactionTarget.effectorType) && Check(interactionTarget.transform, interactionTarget.effectorType, layerMask, out var hitted))
				{
					obstacle = hitted.transform;
					worldPosition = hitted.transform.position;
					return true;
				}
			}
			foreach (InteractionTargetTValle interactionTargetTValle in customTargets)
			{
				_ = debugDraw;
				if (customEffectorsToCheck.Contains(interactionTargetTValle.effectorType) && Check(interactionTargetTValle.transform, interactionTargetTValle.effectorType, layerMask, out var hitted2))
				{
					obstacle = hitted2.transform;
					worldPosition = hitted2.transform.position;
					return true;
				}
			}
			obstacle = null;
			worldPosition = Vector3.zero;
			return false;
		}

		private bool Check(Transform target, CustomBipedEffector effector, int layerMask, out Collider hitted)
		{
			HumanBodyBones humanBodyBones = effector.ParceAHumanBone();
			return Check(target, humanBodyBones, layerMask, out hitted);
		}

		private bool Check(Transform target, FullBodyBipedEffector effector, int layerMask, out Collider hitted)
		{
			HumanBodyBones humanBodyBones = effector.ParceAHumanBone();
			return Check(target, humanBodyBones, layerMask, out hitted);
		}

		private bool Check(Transform target, HumanBodyBones humanBodyBones, int layerMask, out Collider hitted)
		{
			DatosDeBoneBase datosDeBoneBase = base.currentCharacter.bones.Obtener(humanBodyBones);
			Muscle muscle = m_currentPuppetMaster.GetMuscle(humanBodyBones);
			if (datosDeBoneBase == null)
			{
				throw new ArgumentNullException("data", "data null reference.");
			}
			if (muscle == null)
			{
				Debug.LogError("No se encontro musculo de HumanBodyBones: " + humanBodyBones, this);
				hitted = null;
				return false;
			}
			return InteraccionChecker.CheckCollider(muscle.colliders[0], target, layerMask, QueryTriggerInteraction.Ignore, m_colliderEsValido, out hitted, radiusMod, debugDraw);
		}

		[Obsolete("", true)]
		private static bool Check(Vector3 position, float radius, int layerMask, bool debugDraw)
		{
			bool result = Physics.CheckSphere(position, radius, layerMask, QueryTriggerInteraction.Ignore);
			if (debugDraw)
			{
			}
			return result;
		}
	}
}
