using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.UserControllers;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	[RequireComponent(typeof(PelvisMovementController))]
	public sealed class PelvisMovementLimitSegunHoleFondo : MovementLimitSegunHoleFondoBase
	{
		[Serializable]
		public class ConfigPelvis
		{
			public float maxAngleConeDificulty = 85f;
		}

		[SerializeReference]
		private ModificadorDeFloat m_modSensiX;

		[SerializeReference]
		private ModificadorDeFloat m_modSensiMinusX;

		[SerializeReference]
		private ModificadorDeFloat m_modSensiY;

		[SerializeReference]
		private ModificadorDeFloat m_modSensiMinusY;

		[SerializeReference]
		private ModificadorDeFloat m_modSensiZ;

		[SerializeReference]
		private ModificadorDeFloat m_modSensiMinusZ;

		private PelvisMovementController m_PelvisMovementController;

		private PelvisMovementMouseUserController m_pelvisByMouseUserControl;

		private RecopiladorDeSexScores m_aceptaciones;

		public ConfigPelvis configPelvis = new ConfigPelvis();

		protected override bool isMoving
		{
			get
			{
				if (!m_PelvisMovementController.isMovingPelvis && !base.holeOwner.enAutoInteraccionCoitalHead)
				{
					return base.holeOwner.enAutoInteraccionCoitalHips;
				}
				return true;
			}
		}

		protected override float acumulandoForceMod
		{
			get
			{
				InputProxyVirtualesV2 characterMovement = Singleton<PlayerInputProxy>.instance.characterMovement;
				float num = 1f;
				if (characterMovement.goingFaster && m_PelvisMovementController.isMovingPelvis)
				{
					num *= 2f;
				}
				if (characterMovement.goingSlower && m_PelvisMovementController.isMovingPelvis)
				{
					num *= 0.5f;
				}
				return num;
			}
		}

		protected override float acumulandoForceModPorAceptacion
		{
			get
			{
				if (base.hole == null)
				{
					return 0f;
				}
				if (m_aceptaciones == null)
				{
					return 1f;
				}
				float num = ((base.holeOwner.enAutoInteraccionCoitalHead || base.holeOwner.enAutoInteraccionCoitalHips) ? 1f : 0.333f);
				float num2 = ((base.hole is IBocaHole) ? 0.333f : 1f);
				float num3 = Mathf.Lerp(t: Mathf.InverseLerp(0f, 1f, m_aceptaciones.GetLastMaxScoreParaPene(base.hole)).OutPow(2f), a: configInverted.minForceModWhenNoAceptacionV2, b: 1f);
				return num * num2 * num3;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PelvisMovementController = GetComponent<PelvisMovementController>();
			m_pelvisByMouseUserControl = GetComponent<PelvisMovementMouseUserController>();
			m_modSensiX = m_PelvisMovementController.modificableDeDificultadDeMovimientoX.ObtenerModificadorNotNull(this);
			m_modSensiMinusX = m_PelvisMovementController.modificableDeDificultadDeMovimientoMinusX.ObtenerModificadorNotNull(this);
			m_modSensiY = m_PelvisMovementController.modificableDeDificultadDeMovimientoY.ObtenerModificadorNotNull(this);
			m_modSensiMinusY = m_PelvisMovementController.modificableDeDificultadDeMovimientoMinusY.ObtenerModificadorNotNull(this);
			m_modSensiZ = m_PelvisMovementController.modificableDeDificultadDeMovimientoZ.ObtenerModificadorNotNull(this);
			m_modSensiMinusZ = m_PelvisMovementController.modificableDeDificultadDeMovimientoMinusZ.ObtenerModificadorNotNull(this);
			m_PelvisMovementController.updatingPelvisPosition += M_PelvisMovementController_updatingPelvisPosition;
		}

		protected override Penetrador TryGetPenetrator()
		{
			return this.GetComponentEnRoot<Penis>(includeInactive: true);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_modSensiX != null)
			{
				m_modSensiX.valor.valor = 1f;
			}
			if (m_modSensiMinusX != null)
			{
				m_modSensiMinusX.valor.valor = 1f;
			}
			if (m_modSensiY != null)
			{
				m_modSensiY.valor.valor = 1f;
			}
			if (m_modSensiMinusY != null)
			{
				m_modSensiMinusY.valor.valor = 1f;
			}
			if (m_modSensiZ != null)
			{
				m_modSensiZ.valor.valor = 1f;
			}
			if (m_modSensiMinusZ != null)
			{
				m_modSensiMinusZ.valor.valor = 1f;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modSensiX?.TryRemoverDeOwner();
			m_modSensiMinusX?.TryRemoverDeOwner();
			m_modSensiY?.TryRemoverDeOwner();
			m_modSensiMinusY?.TryRemoverDeOwner();
			m_modSensiZ?.TryRemoverDeOwner();
			m_modSensiMinusZ?.TryRemoverDeOwner();
			if ((bool)m_PelvisMovementController)
			{
				m_PelvisMovementController.updatingPelvisPosition -= M_PelvisMovementController_updatingPelvisPosition;
			}
		}

		private void M_PelvisMovementController_updatingPelvisPosition(ref Vector3 currentLocalTarget, Transform effectorTransform, PelvisMovementController sender)
		{
			try
			{
				m_modSensiX.valor.valor = 1f;
				m_modSensiMinusX.valor.valor = 1f;
				m_modSensiY.valor.valor = 1f;
				m_modSensiMinusY.valor.valor = 1f;
				m_modSensiZ.valor.valor = 1f;
				m_modSensiMinusZ.valor.valor = 1f;
				if (!base.enabled)
				{
					return;
				}
				if (m_peneAdentro)
				{
					CalculePenW(config, configInverted, m_fondo, m_ancho, m_entrada, out var penetrationWeight, out var extraccionWeight);
					float num = penetrationWeight.InPow(config.penWInPowerToForce);
					float num2 = extraccionWeight.InPow(configInverted.penWInPowerToForce);
					InputProxyVirtualesV2 characterMovement = Singleton<PlayerInputProxy>.instance.characterMovement;
					bool activo = m_pelvisByMouseUserControl.activo;
					MovePelvisPorDeuda(ref currentLocalTarget, ref m_deudaAcumulada, activo, characterMovement.goingDown, !characterMovement.goingDown, config.deudaRestoreSpeed, 1f - num);
					MovePelvisPorDeuda(ref currentLocalTarget, ref m_deudaAcumuladaInvertida, activo, characterMovement.goingDown, !characterMovement.goingDown, configInverted.deudaRestoreSpeed, 1f - num2);
					MovePelvisTarget(ref currentLocalTarget, m_forceAcumulada, m_forceAcumuladaInvertida, num, num2, activo, characterMovement.goingDown, !characterMovement.goingDown, effectorTransform, weight, config, configInverted, debugDraw);
					Vector3 localDirToHole = GetLocalDirToHole(effectorTransform);
					if (penetrationWeight > 0f)
					{
						SetMods(localDirToHole, penetrationWeight, (!activo) ? config.sensibilidadMin : config.sensibilidadMinGrabingDick, config.penWOutPowerToInputs);
					}
					if (extraccionWeight > 0f)
					{
						SetMods(-localDirToHole, extraccionWeight, (!activo) ? configInverted.sensibilidadMin : configInverted.sensibilidadMinGrabingDick, configInverted.penWOutPowerToInputs);
					}
					return;
				}
				float num3 = MovementLimitSegunHoleFondoBase.CalculeStressModPolarizado(m_Penetrador, configPenisStress);
				float num4 = 0f;
				float num5 = 0f;
				if (num3 > 0f)
				{
					num4 = Mathf.Abs(num3);
				}
				else
				{
					num5 = Mathf.Abs(num3);
				}
				InputProxyVirtualesV2 characterMovement2 = Singleton<PlayerInputProxy>.instance.characterMovement;
				bool activo2 = m_pelvisByMouseUserControl.activo;
				MovePelvisTarget(ref currentLocalTarget, m_forceAcumulada, m_forceAcumuladaInvertida, num4, num5, activo2, characterMovement2.goingDown, !characterMovement2.goingDown, effectorTransform, weight);
				Vector3 localDirNoHole = GetLocalDirNoHole(effectorTransform);
				if (num4 > 0f)
				{
					SetMods(localDirNoHole, num4, config.sensibilidadMin, config.penWOutPowerToInputs);
				}
				if (num5 > 0f)
				{
					SetMods(-localDirNoHole, num5, configInverted.sensibilidadMin, configInverted.penWOutPowerToInputs);
				}
			}
			finally
			{
				m_forceAcumulada = Vector3.zero;
				m_forceAcumuladaInvertida = Vector3.zero;
			}
		}

		private Vector3 GetLocalDirToHole(Transform effectorTransform)
		{
			Vector3 vector = m_hole.entrada.position - effectorTransform.position;
			Vector3 direction = -Math3d.ProjectDirectionOnConeSurfaceOrInside(m_hole.worldOutHoleDirection, configPelvis.maxAngleConeDificulty, -vector);
			return effectorTransform.InverseTransformDirection(direction);
		}

		private Vector3 GetLocalDirNoHole(Transform effectorTransform)
		{
			Vector3 vector = m_Penetrador.penisLinearChain.tipBone.position - effectorTransform.position;
			Vector3 direction = -Math3d.ProjectDirectionOnConeSurfaceOrInside(-m_Penetrador.rootDefaultForwardWorldDirection, configPelvis.maxAngleConeDificulty, -vector);
			return effectorTransform.InverseTransformDirection(direction);
		}

		private void SetMods(Vector3 localDirToHoleProyected, float penW, float sensibilidadMin, float outPower)
		{
			penW = penW.OutPow(outPower);
			float value = Vector3.Angle(localDirToHoleProyected, Vector3.forward);
			float value2 = Vector3.Angle(localDirToHoleProyected, Vector3.up);
			float value3 = Vector3.Angle(localDirToHoleProyected, Vector3.right);
			float t = Mathf.InverseLerp(90f, 0f, value3);
			float t2 = Mathf.InverseLerp(90f, 180f, value3);
			float t3 = Mathf.InverseLerp(90f, 0f, value2);
			float t4 = Mathf.InverseLerp(90f, 180f, value2);
			float t5 = Mathf.InverseLerp(90f, 0f, value);
			float t6 = Mathf.InverseLerp(90f, 180f, value);
			float b = Mathf.Lerp(1f, sensibilidadMin, penW);
			m_modSensiX.valor.valor *= Mathf.Lerp(1f, b, t);
			m_modSensiMinusX.valor.valor *= Mathf.Lerp(1f, b, t2);
			m_modSensiY.valor.valor *= Mathf.Lerp(1f, b, t3);
			m_modSensiMinusY.valor.valor *= Mathf.Lerp(1f, b, t4);
			m_modSensiZ.valor.valor *= Mathf.Lerp(1f, b, t5);
			m_modSensiMinusZ.valor.valor *= Mathf.Lerp(1f, b, t6);
		}

		public static void MovePelvisPorDeuda(ref Vector3 pelvisLocalTarget, ref Vector3 deudaAcumulada, bool moveX, bool moveY, bool moveZ, float velocity, float w)
		{
			Vector3 vector = Vector3.Lerp(Vector3.zero, deudaAcumulada, Time.deltaTime * velocity);
			deudaAcumulada -= vector;
			vector *= w;
			if (moveY)
			{
				pelvisLocalTarget.y += vector.y;
			}
			if (moveZ)
			{
				pelvisLocalTarget.z += vector.z;
			}
			if (moveX)
			{
				pelvisLocalTarget.x += vector.x;
			}
		}

		public static void CalculePenW(Config config, ConfigInverted configInverted, HoleFondoHitSkin fondo, HoleAnchuraHitSkin ancho, HoleEntradaHitSkin entrada, out float penetrationWeight, out float extraccionWeight)
		{
			penetrationWeight = 0f;
			extraccionWeight = 0f;
			for (int i = 0; i < fondo.checksDeCollisiones.Count; i++)
			{
				penetrationWeight = Mathf.Max(penetrationWeight, fondo.checksDeCollisiones[i].lastPenetrationWeightResistente);
			}
			for (int j = 0; j < ancho.checksDeCollisiones.Count; j++)
			{
				penetrationWeight = Mathf.Max(penetrationWeight, ancho.checksDeCollisiones[j].lastPenetrationWeight);
			}
			for (int k = 0; k < entrada.checksDeCollisiones.Count; k++)
			{
				extraccionWeight = Mathf.Max(extraccionWeight, entrada.checksDeCollisiones[k].lastPenetrationWeight);
			}
			penetrationWeight = Mathf.InverseLerp(config.applyForcesAfterPenW, 1f, penetrationWeight);
			extraccionWeight = Mathf.InverseLerp(configInverted.applyForcesAfterPenW, configInverted.applyForcesBeforePenW, extraccionWeight);
		}

		public static void MovePelvisTarget(ref Vector3 pelvisLocalTarget, Vector3 forceAcumulada, Vector3 forceAcumuladaInvertida, float penetrationWeight, float extraccionWeight, bool moveX, bool moveY, bool moveZ, Transform transform, float weight, Config config, ConfigInverted configInverted, bool debugDraw)
		{
			forceAcumulada = forceAcumulada.ClampMagnitud(0f, config.maxforceMag);
			forceAcumuladaInvertida = forceAcumuladaInvertida.ClampMagnitud(0f, configInverted.maxforceMagV2);
			MovePelvisTarget(ref pelvisLocalTarget, forceAcumulada, forceAcumuladaInvertida, penetrationWeight, extraccionWeight, moveX, moveY, moveZ, transform, weight);
		}

		public static void MovePelvisTarget(ref Vector3 pelvisLocalTarget, Vector3 forceAcumulada, Vector3 forceAcumuladaInvertida, float penetrationWeight, float extraccionWeight, bool moveX, bool moveY, bool moveZ, Transform transform, float weight)
		{
			Vector3 vector = transform.InverseTransformDirection(-forceAcumulada);
			Vector3 vector2 = transform.InverseTransformDirection(-forceAcumuladaInvertida);
			if (moveY)
			{
				pelvisLocalTarget.y += vector.y * weight * penetrationWeight;
				pelvisLocalTarget.y += vector2.y * weight * extraccionWeight;
			}
			if (moveZ)
			{
				pelvisLocalTarget.z += vector.z * weight * penetrationWeight;
				pelvisLocalTarget.z += vector2.z * weight * extraccionWeight;
			}
			if (moveX)
			{
				pelvisLocalTarget.x += vector.x * weight * penetrationWeight;
				pelvisLocalTarget.x += vector2.x * weight * extraccionWeight;
			}
		}

		protected override void OnPeneEnteredInHole(IHole target, IPene sender)
		{
			if (base.hole != null)
			{
				m_aceptaciones = base.hole.gameObject.GetComponentInParent<ICharacterRoot>().GetComponentInChildren<RecopiladorDeSexScores>();
			}
		}

		protected override void OnPeneExitedInHole(IHole target, IPene sender)
		{
			m_aceptaciones = null;
		}
	}
}
