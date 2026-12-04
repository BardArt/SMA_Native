using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.Interacciones;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.ArmaduresSkins;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public class MassageController : ControllerColaDePrioridadBase<MassageController.Estado, MassageController.Orden, MassageController.Cola, MassageController, int>
	{
		public delegate void OnUpdateHandJobOrdenHandler(Vector3 velocidadPhyscis, Vector3 recorridoPosition, Quaternion recoridoRotation, float recorridoVelocidad, float recorridoWeigth, bool comenzando, bool terminando, bool terminada, ICharacter por, HitSkin porHand, ICharacter to, MaleHitSkinBasica toMaleParte, RecorridoDeMassgeOnMaleBody.Recorrido recorrido);

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public enum MassageEstado
			{
				None,
				esperandoApoyo,
				esperandoEjecutarMassageStart,
				esperandoMassageStartInterMax,
				esperandoEjecutarMassageMotion,
				esperandoMassageMotionInterMax,
				esperandoCerrarMano,
				esperandoStartRecorrido,
				enMassage
			}

			public enum ApoyoEstado
			{
				esperandoEjecutarApoyo,
				esperandoInterMax,
				esperandoCerrarMano,
				enApoyo
			}

			[SerializeField]
			[ReadOnlyUI]
			private RecorridoDeMassgeOnMaleBody.Recorrido m_recorrido;

			[SerializeField]
			[ReadOnlyUI]
			private PuppetMaster m_targetPuppet;

			[SerializeField]
			[ReadOnlyUI]
			private MaleSkins m_targetSkins;

			[SerializeField]
			[ReadOnlyUI]
			private MassageData m_massageHandData;

			[SerializeField]
			[ReadOnlyUI]
			private InteraccionRootRecorridoCircular m_recorridoDeMassage;

			public OnUpdateHandJobOrdenHandler onUpdated;

			public float velocidad;

			public float slowDownVelocity;

			[SerializeField]
			private float velocidadParaMinRecorrido = 4f;

			[SerializeField]
			private float minVelocityMod = 0.1f;

			[SerializeField]
			private float velocityInPower = 3f;

			[SerializeField]
			private float recorridoW_ToStartSlowDownTop = 0.8f;

			[SerializeField]
			private float recorridoW_ToStartSlowDownBottom = 0.4f;

			public bool lockMuscleJointsOnMaxForces = true;

			public float closeHandVelocity = 2f;

			public float handMuscleJointForce = 20000000f;

			public float handMuscleJointAngularForce = 150000f;

			[ReadOnlyUI]
			[SerializeField]
			private Rigidbody m_handKinematic;

			[ReadOnlyUI]
			[SerializeField]
			private ConfigurableJoint m_handMuscleToHandInterJoint;

			[ReadOnlyUI]
			[SerializeField]
			private MassageEstado m_lastHandJobEstado;

			[Obsolete]
			private float m_velocidadModSegunRecorridoW;

			[ReadOnlyUI]
			[SerializeField]
			private float m_velocidadModSegunSaturacionDeOxigeno;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_puedeCrearMuscleJoints;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_lastFramePosition;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_ignoringCollisionWithHandMassage;

			private ModificadorDeBool m_turnOnLayer3IKOR;

			private ModificadorDeBool m_femaleIsUsingHerHand;

			[SerializeField]
			private ModificadorDeFloat m_demandaDeOxigeno;

			private ModificadorDeBool m_enableTargetHitSkins;

			private ModificadorDeBool m_cerrandoManoDeMassage;

			private ModificadorDeFloat m_cantidadDeDedosParaTomar;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_usaRest;

			[SerializeField]
			[ReadOnlyUI]
			private RestHandData m_restHandData;

			[ReadOnlyUI]
			[SerializeField]
			private Rigidbody m_handApoyoKinematic;

			[ReadOnlyUI]
			[SerializeField]
			private ConfigurableJoint m_handMuscleToHandApoyoInterJoint;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_puedeCrearApoyoMuscleJoints;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_ignoringCollisionWithHandApoyo;

			[ReadOnlyUI]
			[SerializeField]
			private ApoyoEstado m_lastApoyoEstado;

			public InteraccionRootRecorridoCircular recorridoDeMassage => m_recorridoDeMassage;

			public MassageData jobHandData => m_massageHandData;

			public RestHandData restHandData => m_restHandData;

			public Orden(RecorridoDeMassgeOnMaleBody.Recorrido Recorrido, MaleSkins targetSkins, PuppetMaster targetPuppet, MassageData MassageHandData, RestHandData RestHandData, InteraccionRootRecorridoCircular RecorridoDeMassage, OnUpdateHandJobOrdenHandler OnUpdated, float Velocidad, float SlowDownVelocity, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, bool duracionEsFixed = false)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed)
			{
				if (targetSkins == null)
				{
					throw new ArgumentNullException("target", "target null reference.");
				}
				if (RecorridoDeMassage == null)
				{
					throw new ArgumentNullException("recorridoDePenetrador", "recorridoDePenetrador null reference.");
				}
				MassageHandData.CheckAndThorw();
				RestHandData?.CheckAndThorw();
				m_targetSkins = targetSkins;
				m_targetPuppet = targetPuppet;
				m_massageHandData = MassageHandData;
				m_restHandData = RestHandData;
				m_usaRest = m_restHandData != null;
				m_recorridoDeMassage = RecorridoDeMassage;
				velocidad = Velocidad;
				slowDownVelocity = SlowDownVelocity;
				onUpdated = OnUpdated;
				m_recorrido = Recorrido;
			}

			protected override void OnDetenidaPorUsuario(MassageController dataUpdate)
			{
			}

			protected override bool OnTerminando(MassageController dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (m_handMuscleToHandInterJoint != null)
				{
					UnityEngine.Object.Destroy(m_handMuscleToHandInterJoint);
					m_handMuscleToHandInterJoint = null;
				}
				if (m_handKinematic != null)
				{
					UnityEngine.Object.Destroy(m_handKinematic);
					m_handKinematic = null;
				}
				if (m_recorridoDeMassage.recorriendo)
				{
					m_recorridoDeMassage.StopRecorrido();
				}
				m_massageHandData.massageStartLayer2Inter.Detener(force: true);
				m_massageHandData.massageMotionLayer3Inter.Detener(force: true);
				m_massageHandData.lockLayer3Inter.Detener(force: true);
				m_massageHandData.picker.w = Mathf.MoveTowards(m_massageHandData.picker.w, 0f, Time.deltaTime * closeHandVelocity);
				onUpdated?.Invoke(Vector3.zero, m_recorridoDeMassage.currentProyectedPoint, m_recorridoDeMassage.currentRotationFromTangnts, 0f, m_recorridoDeMassage.currentRecorridoWeigth, comenzando: false, terminando: true, terminada: false, dataUpdate.m_AnimatorCharacter, m_massageHandData.hitSkin, m_targetSkins.character, null, m_recorrido);
				bool num = !m_massageHandData.massageStartLayer2Inter.ejecutandose && !m_massageHandData.massageMotionLayer3Inter.ejecutandose && !m_massageHandData.lockLayer3Inter.ejecutandose;
				bool flag = Apoyo_OnTerminando(dataUpdate, primerUpdate, ordenEsperandoDetencion);
				return num && flag;
			}

			protected override void OnTerminada(MassageController dataUpdate, bool abruptamente)
			{
				m_recorridoDeMassage.transformUpdated -= FixMassageMotionRotation;
				if (m_handMuscleToHandInterJoint != null)
				{
					UnityEngine.Object.Destroy(m_handMuscleToHandInterJoint);
					m_handMuscleToHandInterJoint = null;
				}
				if (m_handKinematic != null)
				{
					UnityEngine.Object.Destroy(m_handKinematic);
					m_handKinematic = null;
				}
				IgnoreSkinToSkinsCollisions(m_massageHandData.hitSkin, m_targetSkins, ignore: false);
				m_ignoringCollisionWithHandMassage = false;
				IgnoreMuscleToPuppetCollisions(m_massageHandData.muscle, m_targetPuppet, ignore: false);
				IgnoreMuscleToPuppetCollisions(m_massageHandData.foreArmMuscle, m_targetPuppet, ignore: false);
				IgnoreMuscleToPuppetCollisions(m_massageHandData.armMuscle, m_targetPuppet, ignore: false);
				m_enableTargetHitSkins?.TryRemoverDeOwner();
				m_turnOnLayer3IKOR?.TryRemoverDeOwner();
				m_femaleIsUsingHerHand?.TryRemoverDeOwner();
				m_demandaDeOxigeno?.TryRemoverDeOwner();
				m_cerrandoManoDeMassage?.TryRemoverDeOwner();
				m_cantidadDeDedosParaTomar?.TryRemoverDeOwner();
				m_recorridoDeMassage.ResetRecorrido();
				m_recorridoDeMassage.targetTransform = null;
				m_massageHandData.picker.useCollision = true;
				m_massageHandData.picker.overrideLayerMask = null;
				onUpdated?.Invoke(Vector3.zero, m_recorridoDeMassage.currentProyectedPoint, m_recorridoDeMassage.currentRotationFromTangnts, 0f, m_recorridoDeMassage.currentRecorridoWeigth, comenzando: false, terminando: false, terminada: true, dataUpdate.m_AnimatorCharacter, m_massageHandData.hitSkin, m_targetSkins.character, null, m_recorrido);
				Apoyo_OnTerminada(dataUpdate, abruptamente);
			}

			protected override void OnStart(MassageController dataUpdate)
			{
				IgnoreMuscleToPuppetCollisions(m_massageHandData.muscle, m_targetPuppet, ignore: true);
				IgnoreMuscleToPuppetCollisions(m_massageHandData.foreArmMuscle, m_targetPuppet, ignore: true);
				IgnoreMuscleToPuppetCollisions(m_massageHandData.armMuscle, m_targetPuppet, ignore: true);
				m_recorridoDeMassage.transformUpdated -= FixMassageMotionRotation;
				m_recorridoDeMassage.transformUpdated += FixMassageMotionRotation;
				m_handKinematic = m_massageHandData.pivotsMassageMotionLayer3.handnteractionTarget.gameObject.AddComponent<Rigidbody>();
				m_handKinematic.isKinematic = true;
				if (!m_recorridoDeMassage.init)
				{
					m_recorridoDeMassage.Init(m_recorridoDeMassage.config, (Transform[])null);
				}
				else
				{
					m_recorridoDeMassage.ReInitCurvas();
				}
				m_massageHandData.picker.w = 0f;
				m_massageHandData.picker.useCollision = false;
				m_turnOnLayer3IKOR = dataUpdate.m_layer3IkTurnerOff.forceTurnOnOR.ObtenerModificadorNotNull(dataUpdate);
				m_turnOnLayer3IKOR.valor.valor = true;
				m_femaleIsUsingHerHand = dataUpdate.m_FemaleSimpleAi.GetIsInteractingWithHerHandsMassageModificable(m_massageHandData.hitSkin.side).ObtenerModificadorNotNull(dataUpdate);
				m_femaleIsUsingHerHand.valor.valor = true;
				m_demandaDeOxigeno = dataUpdate.m_respirador.demandaDeOxigenoModificable.ObtenerModificadorNotNull(dataUpdate);
				m_demandaDeOxigeno.valor.valor = 1f;
				m_cerrandoManoDeMassage = m_massageHandData.picker.cerrandoManoOR.ObtenerModificadorNotNull(dataUpdate);
				m_cantidadDeDedosParaTomar = m_massageHandData.picker.dedosTomandoMinCountMod.ObtenerModificadorNotNull(dataUpdate);
				m_cantidadDeDedosParaTomar.valor.valor = 0f;
				onUpdated?.Invoke(Vector3.zero, m_recorridoDeMassage.currentProyectedPoint, m_recorridoDeMassage.currentRotationFromTangnts, 0f, m_recorridoDeMassage.currentRecorridoWeigth, comenzando: true, terminando: false, terminada: false, dataUpdate.m_AnimatorCharacter, m_massageHandData.hitSkin, m_targetSkins.character, null, m_recorrido);
				m_lastFramePosition = m_massageHandData.pivotsMassageMotionLayer3.superficiePivot.position;
				m_enableTargetHitSkins = m_targetSkins.enableHitSkinsOR.ObtenerModificadorNotNull(dataUpdate);
				m_enableTargetHitSkins.valor.valor = true;
				Apoyo_OnStart(dataUpdate);
			}

			private void Apoyo_OnStart(MassageController dataUpdate)
			{
				if (m_usaRest)
				{
					IgnoreMuscleToPuppetCollisions(m_restHandData.muscle, m_targetPuppet, ignore: true);
					IgnoreMuscleToPuppetCollisions(m_restHandData.foreArmMuscle, m_targetPuppet, ignore: true);
					IgnoreMuscleToPuppetCollisions(m_restHandData.armMuscle, m_targetPuppet, ignore: true);
					m_handApoyoKinematic = m_restHandData.restPivot.handnteractionTarget.gameObject.AddComponent<Rigidbody>();
					m_handApoyoKinematic.isKinematic = true;
					m_restHandData.picker.w = 0f;
					m_restHandData.picker.useCollision = false;
				}
			}

			private bool Apoyo_DataIsValid(MassageController dataUpdate, bool esPrimerUpdate)
			{
				if (!m_usaRest)
				{
					return true;
				}
				if (m_restHandData.guiaApoyo == null)
				{
					return false;
				}
				return true;
			}

			private void Apoyo_UpdateOrden(MassageController dataUpdate, bool esPrimerUpdate, ICharacter femChar, float femCharScale)
			{
				if (m_usaRest)
				{
					if (!m_ignoringCollisionWithHandApoyo && m_targetSkins.hitSkins.AreEnabled())
					{
						IgnoreSkinToSkinsCollisions(m_restHandData.hitSkin, m_targetSkins, ignore: true);
						m_ignoringCollisionWithHandApoyo = true;
					}
					m_puedeCrearApoyoMuscleJoints = false;
					UpdateSurfacePivot(m_restHandData.restPivot, m_restHandData.guiaApoyo, m_restHandData.skeletonOffsetRotation, femChar, femCharScale);
				}
			}

			private void Apoyo_UpdateOrdenEstado(MassageController dataUpdate, bool esPrimerUpdate)
			{
				if (!m_usaRest)
				{
					return;
				}
				ApoyoEstado apoyoEstado = GetApoyoEstado(dataUpdate);
				UpdateApoyoSegunEstado(apoyoEstado);
				if (apoyoEstado != m_lastApoyoEstado)
				{
					m_lastApoyoEstado = apoyoEstado;
				}
				if (m_puedeCrearApoyoMuscleJoints)
				{
					if (m_handMuscleToHandApoyoInterJoint == null)
					{
						m_handMuscleToHandApoyoInterJoint = GenerateJoint(m_restHandData.muscle, m_restHandData.restPivot.handnteractionTarget);
						UpdateJointDrivers(m_handMuscleToHandApoyoInterJoint, handMuscleJointForce, m_restHandData.muscle, 0f, 0f, lockIfMax: false);
						UpdateJointAngularDrivers(m_handMuscleToHandApoyoInterJoint, handMuscleJointAngularForce, m_restHandData.muscle, 0f, 0f, lockIfMax: false);
					}
				}
				else
				{
					if (m_handMuscleToHandApoyoInterJoint != null)
					{
						UnityEngine.Object.Destroy(m_handMuscleToHandApoyoInterJoint);
					}
					m_handMuscleToHandApoyoInterJoint = null;
				}
				if (m_handMuscleToHandApoyoInterJoint != null)
				{
					UpdateJointDrivers(m_handMuscleToHandApoyoInterJoint, handMuscleJointForce, m_restHandData.muscle, m_handMuscleToHandApoyoInterJoint.xDrive.positionSpring, base.estadoDeltaTime, lockMuscleJointsOnMaxForces);
					UpdateJointAngularDrivers(m_handMuscleToHandApoyoInterJoint, handMuscleJointAngularForce, m_restHandData.muscle, m_handMuscleToHandApoyoInterJoint.angularXDrive.positionSpring, base.estadoDeltaTime, lockMuscleJointsOnMaxForces);
				}
			}

			private bool Apoyo_OnTerminando(MassageController dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (!m_usaRest)
				{
					return true;
				}
				if (m_handMuscleToHandApoyoInterJoint != null)
				{
					UnityEngine.Object.Destroy(m_handMuscleToHandApoyoInterJoint);
					m_handMuscleToHandApoyoInterJoint = null;
				}
				if (m_handApoyoKinematic != null)
				{
					UnityEngine.Object.Destroy(m_handApoyoKinematic);
					m_handApoyoKinematic = null;
				}
				m_restHandData.restInter.Detener(force: true);
				m_restHandData.picker.w = Mathf.MoveTowards(m_restHandData.picker.w, 0f, Time.deltaTime * closeHandVelocity);
				return !m_restHandData.restInter.ejecutandose;
			}

			private void Apoyo_OnTerminada(MassageController dataUpdate, bool abruptamente)
			{
				if (m_usaRest)
				{
					if (m_handMuscleToHandApoyoInterJoint != null)
					{
						UnityEngine.Object.Destroy(m_handMuscleToHandApoyoInterJoint);
						m_handMuscleToHandApoyoInterJoint = null;
					}
					if (m_handApoyoKinematic != null)
					{
						UnityEngine.Object.Destroy(m_handApoyoKinematic);
						m_handApoyoKinematic = null;
					}
					IgnoreSkinToSkinsCollisions(m_restHandData.hitSkin, m_targetSkins, ignore: false);
					IgnoreMuscleToPuppetCollisions(m_restHandData.muscle, m_targetPuppet, ignore: false);
					IgnoreMuscleToPuppetCollisions(m_restHandData.foreArmMuscle, m_targetPuppet, ignore: false);
					IgnoreMuscleToPuppetCollisions(m_restHandData.armMuscle, m_targetPuppet, ignore: false);
					m_ignoringCollisionWithHandApoyo = false;
					m_restHandData.picker.useCollision = true;
					m_restHandData.picker.overrideLayerMask = null;
				}
			}

			protected override bool UpdateOrden(MassageController dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				if (m_massageHandData.massageStartLayer2Inter?.owner == null)
				{
					return false;
				}
				if (m_massageHandData.massageMotionLayer3Inter?.owner == null)
				{
					return false;
				}
				if (m_massageHandData.massageStartLayer2Inter.owner != dataUpdate.m_interacciones)
				{
					return false;
				}
				if (m_massageHandData.massageMotionLayer3Inter.owner != dataUpdate.m_interacciones)
				{
					return false;
				}
				if (m_recorridoDeMassage == null)
				{
					return false;
				}
				if (!Apoyo_DataIsValid(dataUpdate, esPrimerUpdate))
				{
					return false;
				}
				float t = MathfExtension.InverseLerpConMedio(0.25f, 1f, 5f, velocidad).InInOutOutPow(2f, 4f, 0.5f);
				t = MathfExtension.LerpConMedio(0.1f, 1f, 10f, t);
				velocidad -= slowDownVelocity * base.estadoDeltaTime * t;
				velocidad = Mathf.Clamp(velocidad, 0.25f, 5f);
				if (!m_ignoringCollisionWithHandMassage && m_targetSkins.hitSkins.AreEnabled())
				{
					IgnoreSkinToSkinsCollisions(m_massageHandData.hitSkin, m_targetSkins, ignore: true);
					m_ignoringCollisionWithHandMassage = true;
				}
				m_cerrandoManoDeMassage.valor.valor = false;
				ICharacter character = m_massageHandData.massageStartLayer2Inter.owner.character;
				float escala = character.escala;
				m_puedeCrearMuscleJoints = false;
				UpdateOxigeno(dataUpdate);
				m_recorridoDeMassage.config.velocidad = velocidad * m_velocidadModSegunSaturacionDeOxigeno;
				m_recorridoDeMassage.targetTransform = m_massageHandData.pivotsMassageMotionLayer3.superficiePivot;
				Apoyo_UpdateOrden(dataUpdate, esPrimerUpdate, character, escala);
				MassageEstado handJobEstado = GetHandJobEstado(dataUpdate);
				UpdateHandJobSegunEstado(dataUpdate, handJobEstado);
				if (handJobEstado != m_lastHandJobEstado)
				{
					m_lastHandJobEstado = handJobEstado;
				}
				if (m_puedeCrearMuscleJoints)
				{
					if (m_handMuscleToHandInterJoint == null)
					{
						m_handMuscleToHandInterJoint = GenerateJoint(m_massageHandData.muscle, m_massageHandData.pivotsMassageMotionLayer3.handnteractionTarget);
						UpdateJointDrivers(m_handMuscleToHandInterJoint, handMuscleJointForce, m_massageHandData.muscle, 0f, 0f, lockIfMax: false);
						UpdateJointAngularDrivers(m_handMuscleToHandInterJoint, handMuscleJointAngularForce, m_massageHandData.muscle, 0f, 0f, lockIfMax: false);
					}
				}
				else
				{
					if (m_handMuscleToHandInterJoint != null)
					{
						UnityEngine.Object.Destroy(m_handMuscleToHandInterJoint);
					}
					m_handMuscleToHandInterJoint = null;
				}
				if (m_handMuscleToHandInterJoint != null)
				{
					UpdateJointDrivers(m_handMuscleToHandInterJoint, handMuscleJointForce, m_massageHandData.muscle, m_handMuscleToHandInterJoint.xDrive.positionSpring, base.estadoDeltaTime, lockMuscleJointsOnMaxForces);
					UpdateJointAngularDrivers(m_handMuscleToHandInterJoint, handMuscleJointAngularForce, m_massageHandData.muscle, m_handMuscleToHandInterJoint.angularXDrive.positionSpring, base.estadoDeltaTime, lockMuscleJointsOnMaxForces);
				}
				Apoyo_UpdateOrdenEstado(dataUpdate, esPrimerUpdate);
				Vector3 position = m_massageHandData.pivotsMassageMotionLayer3.superficiePivot.position;
				Vector3 velocidadPhyscis = ((base.estadoDeltaTime == 0f) ? Vector3.zero : ((position - m_lastFramePosition) / base.estadoDeltaTime));
				if (handJobEstado == MassageEstado.enMassage && TryGetMassagedMaleSkin(m_massageHandData.picker, out var maleHitSkin, out var _, out var _))
				{
					onUpdated?.Invoke(velocidadPhyscis, m_recorridoDeMassage.currentProyectedPoint, m_recorridoDeMassage.currentRotationFromTangnts, velocidad, m_recorridoDeMassage.currentRecorridoWeigth, comenzando: false, terminando: false, terminada: false, dataUpdate.m_AnimatorCharacter, m_massageHandData.hitSkin, m_targetSkins.character, maleHitSkin, m_recorrido);
				}
				else
				{
					onUpdated?.Invoke(Vector3.zero, m_recorridoDeMassage.currentProyectedPoint, m_recorridoDeMassage.currentRotationFromTangnts, 0f, m_recorridoDeMassage.currentRecorridoWeigth, comenzando: true, terminando: false, terminada: false, dataUpdate.m_AnimatorCharacter, m_massageHandData.hitSkin, m_targetSkins.character, null, m_recorrido);
				}
				m_lastFramePosition = position;
				return true;
			}

			private void FarthestRecorridoAndPivotPoses(MassageController dataUpdate)
			{
				if (m_recorridoDeMassage.recorriendo)
				{
					m_recorridoDeMassage.PauseRecorrido();
				}
				else
				{
					float recorridoFarthestW = GetRecorridoFarthestW(dataUpdate);
					m_recorridoDeMassage.UpdateTo(recorridoFarthestW, updateTargetTransform: false);
				}
				SetPivotToCurrentRecorrido(m_massageHandData.pivotsMassageMotionLayer3, m_massageHandData.skeletonOffsetRotation);
				SetPivotToCurrentRecorrido(m_massageHandData.pivotsMassageStartLayer2, m_massageHandData.skeletonOffsetRotation);
			}

			private float GetRecorridoFarthestW(MassageController dataUpdate)
			{
				Vector3 posicionFinal = dataUpdate.m_AnimatorCharacter.bones.chest.posicionFinal;
				m_recorridoDeMassage.FindFarthestPointFrom(posicionFinal, out var worldWeight);
				return worldWeight;
			}

			private void UpdateHandJobSegunEstado(MassageController dataUpdate, MassageEstado estado)
			{
				switch (estado)
				{
				case MassageEstado.esperandoApoyo:
					FarthestRecorridoAndPivotPoses(dataUpdate);
					EjecutarLock();
					break;
				case MassageEstado.esperandoEjecutarMassageStart:
					FarthestRecorridoAndPivotPoses(dataUpdate);
					m_massageHandData.massageStartLayer2Inter.Ejecutar(base.prioridad, base.duracion, base.priConfig, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
					EjecutarLock();
					break;
				case MassageEstado.esperandoMassageStartInterMax:
					FarthestRecorridoAndPivotPoses(dataUpdate);
					break;
				case MassageEstado.esperandoEjecutarMassageMotion:
					FarthestRecorridoAndPivotPoses(dataUpdate);
					FixMassageMotionRotation(AddSkeletonOffset: false);
					m_massageHandData.massageMotionLayer3Inter.Ejecutar(base.prioridad, base.duracion, base.priConfig, 2f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
					break;
				case MassageEstado.esperandoMassageMotionInterMax:
					FarthestRecorridoAndPivotPoses(dataUpdate);
					FixMassageMotionRotation(AddSkeletonOffset: false);
					m_massageHandData.picker.w = Mathf.MoveTowards(m_massageHandData.picker.w, 1f, Time.deltaTime * closeHandVelocity);
					break;
				case MassageEstado.esperandoCerrarMano:
					m_cerrandoManoDeMassage.valor.valor = true;
					m_puedeCrearMuscleJoints = true;
					FarthestRecorridoAndPivotPoses(dataUpdate);
					FixMassageMotionRotation(AddSkeletonOffset: false);
					m_massageHandData.picker.w = Mathf.MoveTowards(m_massageHandData.picker.w, 1f, Time.deltaTime * closeHandVelocity);
					break;
				case MassageEstado.esperandoStartRecorrido:
				{
					m_cerrandoManoDeMassage.valor.valor = true;
					m_puedeCrearMuscleJoints = true;
					float recorridoFarthestW2 = GetRecorridoFarthestW(dataUpdate);
					m_recorridoDeMassage.UpdateTo(m_recorridoDeMassage.currentRecorridoWeigth, updateTargetTransform: true);
					m_recorridoDeMassage.StartRecorrido();
					SetPivotToRecorrido(m_massageHandData.pivotsMassageStartLayer2, m_massageHandData.skeletonOffsetRotation, recorridoFarthestW2, updateRecorrido: false);
					break;
				}
				case MassageEstado.enMassage:
				{
					m_cerrandoManoDeMassage.valor.valor = true;
					m_puedeCrearMuscleJoints = true;
					float recorridoFarthestW = GetRecorridoFarthestW(dataUpdate);
					if (!m_recorridoDeMassage.recorriendo || m_recorridoDeMassage.paused)
					{
						m_recorridoDeMassage.StartRecorrido();
					}
					SetPivotToRecorrido(m_massageHandData.pivotsMassageStartLayer2, m_massageHandData.skeletonOffsetRotation, recorridoFarthestW, updateRecorrido: false);
					EjecutarLock();
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(estado.ToString());
				case MassageEstado.None:
					break;
				}
			}

			private void EjecutarLock()
			{
				if (!m_massageHandData.lockLayer3Inter.ejecutandose && !m_massageHandData.lockLayer3Inter.EsperandoEjecutarse())
				{
					m_massageHandData.lockLayer3Inter.Ejecutar(base.prioridad, base.duracion, base.priConfig, 0.25f, 0.25f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
				}
			}

			private MassageEstado GetHandJobEstado(MassageController dataUpdate)
			{
				if (m_usaRest && !m_restHandData.restInter.ejecutandose && !m_restHandData.restInter.EsperandoEjecutarse())
				{
					return MassageEstado.esperandoApoyo;
				}
				if (m_usaRest && m_restHandData.restInter.currentEstado.EstadosTimerWeigthPromedio() < 0.666f)
				{
					return MassageEstado.esperandoApoyo;
				}
				if (!m_massageHandData.massageStartLayer2Inter.ejecutandose && !m_massageHandData.massageStartLayer2Inter.EsperandoEjecutarse())
				{
					return MassageEstado.esperandoEjecutarMassageStart;
				}
				if (m_massageHandData.massageStartLayer2Inter.currentEstado.EstadosTimerWeigthPromedio() < 0.666f)
				{
					return MassageEstado.esperandoMassageStartInterMax;
				}
				if (!m_massageHandData.massageMotionLayer3Inter.ejecutandose && !m_massageHandData.massageMotionLayer3Inter.EsperandoEjecutarse())
				{
					return MassageEstado.esperandoEjecutarMassageMotion;
				}
				if (!m_massageHandData.massageMotionLayer3Inter.currentEstado.EstadosTimerWeigthPromedio().AlmostEqualV2(1f))
				{
					return MassageEstado.esperandoMassageMotionInterMax;
				}
				if (!m_massageHandData.picker.tomando)
				{
					return MassageEstado.esperandoCerrarMano;
				}
				if (!m_recorridoDeMassage.recorriendo)
				{
					return MassageEstado.esperandoStartRecorrido;
				}
				return MassageEstado.enMassage;
			}

			private void FixMassageMotionRotation()
			{
				FixMassageMotionRotation(AddSkeletonOffset: true);
			}

			private void FixMassageMotionRotation(bool AddSkeletonOffset)
			{
				Transform superficiePivot = m_massageHandData.pivotsMassageMotionLayer3.superficiePivot;
				Quaternion quaternion = ((!AddSkeletonOffset) ? superficiePivot.rotation : (superficiePivot.rotation * m_massageHandData.skeletonOffsetRotation));
				Transform handnteractionPivot = m_massageHandData.pivotsMassageStartLayer2.handnteractionPivot;
				Quaternion rotation = Quaternion.LookRotation(quaternion * Vector3.forward, handnteractionPivot.forward);
				superficiePivot.rotation = rotation;
			}

			private void UpdateOxigeno(MassageController dataUpdate)
			{
				switch (dataUpdate.m_respirador.cansancioEstado)
				{
				case CanzancioEstado.canzado:
				case CanzancioEstado.estaDescanzandose:
				{
					float target = 0.25f / velocidad;
					m_velocidadModSegunSaturacionDeOxigeno = Mathf.MoveTowards(m_velocidadModSegunSaturacionDeOxigeno, target, base.estadoDeltaTime * 0.5f);
					break;
				}
				case CanzancioEstado.descanzado:
				case CanzancioEstado.estaCanzandonse:
					m_velocidadModSegunSaturacionDeOxigeno = Mathf.MoveTowards(m_velocidadModSegunSaturacionDeOxigeno, 1f, base.estadoDeltaTime * 0.25f);
					break;
				default:
					throw new ArgumentOutOfRangeException(dataUpdate.m_respirador.cansancioEstado.ToString());
				}
				float t = MathfExtension.InverseLerpConMedio(0.25f, 1f, 5f, velocidad * m_velocidadModSegunSaturacionDeOxigeno).InInOutOutPow(2f, 1f, 0.5f);
				m_demandaDeOxigeno.valor.valor = MathfExtension.LerpConMedio(1f, 10f, 40f, t);
			}

			[Obsolete]
			private void UpdateRecorridoVelocidadMod(MassageController dataUpdate)
			{
				float value = Mathf.InverseLerp(0f, 1f, m_recorridoDeMassage.currentRecorridoWeigth);
				float t = Mathf.InverseLerp(recorridoW_ToStartSlowDownTop, 1f, value).InPow(velocityInPower);
				float t2 = Mathf.InverseLerp(recorridoW_ToStartSlowDownBottom, 0f, value).InPow(velocityInPower);
				float num = Mathf.Lerp(1f, minVelocityMod, t);
				float num2 = Mathf.Lerp(1f, minVelocityMod, t2);
				float num3 = Mathf.InverseLerp(0f, 1f, 1f);
				float num4 = ((num3 >= 1f) ? 0.9f : ((num3 <= 0f) ? 1.1f : 1f));
				m_velocidadModSegunRecorridoW = num * num2 * num4;
			}

			private static bool TryGetMassagedMaleSkin(HandPickController.Hand picker, out MaleHitSkinBasica maleHitSkin, out Vector3 tomandoPunto, out Vector3 tomandoNormal)
			{
				maleHitSkin = null;
				tomandoPunto = default(Vector3);
				tomandoNormal = default(Vector3);
				(Collider, Vector3, Vector3, int) tuple = (from c in picker.collidersTomando
					group c by c.tomando into g
					select (g.Key, g.FirstOrDefault().punto, g.FirstOrDefault().normal, g.Count()) into p
					orderby p.Item4 descending
					select p).FirstOrDefault();
				if (tuple.Item1 == null)
				{
					return false;
				}
				maleHitSkin = MaleHitSkinBasica.ObtenerSkinDeCollider(tuple.Item1);
				if (maleHitSkin == null)
				{
					return false;
				}
				tomandoPunto = tuple.Item2;
				tomandoNormal = tuple.Item3;
				return true;
			}

			private void SetPivotToCurrentRecorrido(SurfacePivotDeInteraction pivots, Quaternion skeletonOffsetRotation)
			{
				pivots.superficiePivot.SetPositionAndRotation(m_recorridoDeMassage.currentProyectedPoint, m_recorridoDeMassage.currentRotationFromTangnts * skeletonOffsetRotation);
			}

			private void SetPivotToRecorrido(SurfacePivotDeInteraction pivots, Quaternion skeletonOffsetRotation, float w, bool updateRecorrido)
			{
				if (updateRecorrido)
				{
					m_recorridoDeMassage.UpdateTo(w, updateTargetTransform: false);
					pivots.superficiePivot.SetPositionAndRotation(m_recorridoDeMassage.currentProyectedPoint, Quaternion.LookRotation(m_recorridoDeMassage.currentTangent, m_recorridoDeMassage.currentCrossTangent) * skeletonOffsetRotation);
				}
				else
				{
					m_recorridoDeMassage.Evaluate(w, out var position, out var rotation);
					pivots.superficiePivot.SetPositionAndRotation(position, rotation * skeletonOffsetRotation);
				}
			}

			private static ConfigurableJoint GenerateJoint(Muscle muscle, Transform interTargetTransform)
			{
				Transform transform = muscle.rigidbody.transform;
				Vector3 position = transform.position;
				Quaternion rotation = transform.rotation;
				transform.SetPositionAndRotation(interTargetTransform.position, interTargetTransform.rotation);
				ConfigurableJoint configurableJoint = interTargetTransform.gameObject.AddComponent<ConfigurableJoint>();
				configurableJoint.autoConfigureConnectedAnchor = false;
				Vector3 anchor = (configurableJoint.connectedAnchor = Vector3.zero);
				configurableJoint.anchor = anchor;
				configurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
				configurableJoint.xMotion = ConfigurableJointMotion.Free;
				configurableJoint.yMotion = ConfigurableJointMotion.Free;
				configurableJoint.zMotion = ConfigurableJointMotion.Free;
				configurableJoint.angularXMotion = ConfigurableJointMotion.Free;
				configurableJoint.angularYMotion = ConfigurableJointMotion.Free;
				configurableJoint.angularZMotion = ConfigurableJointMotion.Free;
				configurableJoint.connectedBody = muscle.rigidbody;
				transform.SetPositionAndRotation(position, rotation);
				return configurableJoint;
			}

			private static void IgnoreSkinToSkinsCollisions(HitSkin hitSkin, IHitSkinnedCharacter skinnedChar, bool ignore)
			{
				List<Collider> skinColliders = hitSkin.skinColliders;
				for (int i = 0; i < skinColliders.Count; i++)
				{
					Collider collider = skinColliders[i];
					if (!(collider == null))
					{
						skinnedChar.IgnoreSkinCollisionsVersus(collider, ignore);
					}
				}
			}

			private static void IgnoreMuscleToPuppetCollisions(Muscle muscle, PuppetMaster puppetChar, bool ignore)
			{
				for (int i = 0; i < puppetChar.muscles.Length; i++)
				{
					Muscle muscle2 = puppetChar.muscles[i];
					for (int j = 0; j < muscle2.colliders.Length; j++)
					{
						Collider collider = muscle2.colliders[j];
						for (int k = 0; k < muscle.colliders.Length; k++)
						{
							Collider collider2 = muscle.colliders[k];
							Physics.IgnoreCollision(collider, collider2, ignore);
						}
					}
				}
			}

			private static void UpdateJointDrivers(ConfigurableJoint m_handMuscleToHandInterJoint, float handMuscleJointForce, Muscle m_jobHandData, float currentValue, float deltaTime, bool lockIfMax)
			{
				float num = handMuscleJointForce * m_jobHandData.rigidbody.mass;
				JointDrive jointDrive = default(JointDrive);
				float b = (jointDrive.positionSpring = Mathf.MoveTowards(currentValue, num, num * deltaTime * 0.2f));
				jointDrive.positionDamper = 0f;
				jointDrive.maximumForce = 3.402823E+38f;
				m_handMuscleToHandInterJoint.xDrive = jointDrive;
				m_handMuscleToHandInterJoint.yDrive = jointDrive;
				m_handMuscleToHandInterJoint.zDrive = jointDrive;
				if (num.AlmostEqualV2(b))
				{
					m_handMuscleToHandInterJoint.xMotion = ConfigurableJointMotion.Locked;
					m_handMuscleToHandInterJoint.yMotion = ConfigurableJointMotion.Locked;
					m_handMuscleToHandInterJoint.zMotion = ConfigurableJointMotion.Locked;
				}
			}

			private static void UpdateJointAngularDrivers(ConfigurableJoint m_handMuscleToHandInterJoint, float handMuscleJointAngularForce, Muscle m_jobHandData, float currentValue, float deltaTime, bool lockIfMax)
			{
				float num = handMuscleJointAngularForce * m_jobHandData.rigidbody.mass;
				JointDrive jointDrive = default(JointDrive);
				float b = (jointDrive.positionSpring = Mathf.MoveTowards(currentValue, num, num * deltaTime * 0.2f));
				jointDrive.positionDamper = 0f;
				jointDrive.maximumForce = 3.402823E+38f;
				m_handMuscleToHandInterJoint.angularXDrive = jointDrive;
				m_handMuscleToHandInterJoint.angularYZDrive = jointDrive;
				if (num.AlmostEqualV2(b))
				{
					m_handMuscleToHandInterJoint.angularXMotion = ConfigurableJointMotion.Locked;
					m_handMuscleToHandInterJoint.angularYMotion = ConfigurableJointMotion.Locked;
					m_handMuscleToHandInterJoint.angularZMotion = ConfigurableJointMotion.Locked;
				}
			}

			private void UpdateApoyoSegunEstado(ApoyoEstado estado)
			{
				switch (estado)
				{
				case ApoyoEstado.esperandoEjecutarApoyo:
					m_restHandData.restInter.Ejecutar(base.prioridad, base.duracion, base.priConfig, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
					break;
				case ApoyoEstado.esperandoCerrarMano:
					m_puedeCrearApoyoMuscleJoints = true;
					m_restHandData.picker.w = Mathf.MoveTowards(m_restHandData.picker.w, 1f, Time.deltaTime * closeHandVelocity);
					break;
				case ApoyoEstado.enApoyo:
					m_puedeCrearApoyoMuscleJoints = true;
					break;
				default:
					throw new ArgumentOutOfRangeException(estado.ToString());
				case ApoyoEstado.esperandoInterMax:
					break;
				}
			}

			private ApoyoEstado GetApoyoEstado(MassageController dataUpdate)
			{
				if (!m_restHandData.restInter.ejecutandose && !m_restHandData.restInter.EsperandoEjecutarse())
				{
					return ApoyoEstado.esperandoEjecutarApoyo;
				}
				if (!m_restHandData.restInter.currentEstado.EstadosTimerWeigthPromedio().AlmostEqualV2(1f))
				{
					return ApoyoEstado.esperandoInterMax;
				}
				if (!m_restHandData.picker.tomando)
				{
					return ApoyoEstado.esperandoCerrarMano;
				}
				return ApoyoEstado.enApoyo;
			}

			private static void UpdateSurfacePivot(SurfacePivotDeInteraction pivots, Transform guia, Quaternion skeletonOffsetRotation, ICharacter femChar, float femCharScale)
			{
				pivots.superficiePivot.SetPositionAndRotation(guia.position, guia.rotation * skeletonOffsetRotation);
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		[Serializable]
		public abstract class HandData
		{
			public HandPickController.Hand picker;

			public Muscle muscle;

			public Muscle foreArmMuscle;

			public Muscle armMuscle;

			public HitSkin hitSkin;

			protected bool IgualA(HandData other)
			{
				if (other == null)
				{
					return false;
				}
				if (picker == other?.picker && muscle == other?.muscle && foreArmMuscle == other?.foreArmMuscle && armMuscle == other?.armMuscle)
				{
					return hitSkin == other?.hitSkin;
				}
				return false;
			}

			public virtual void CheckAndThorw()
			{
				if (picker == null)
				{
					throw new ArgumentNullException("handPicker", "handPicker null reference.");
				}
				if (muscle == null)
				{
					throw new ArgumentNullException("handMuscle", "handMuscle null reference.");
				}
				if (foreArmMuscle == null)
				{
					throw new ArgumentNullException("ForeArmMuscle", "ForeArmMuscle null reference.");
				}
				if (armMuscle == null)
				{
					throw new ArgumentNullException("armMuscle", "armMuscle null reference.");
				}
				if (hitSkin == null)
				{
					throw new ArgumentNullException("handHitSkin", "handHitSkin null reference.");
				}
			}
		}

		[Serializable]
		public class MassageData : HandData
		{
			public Interaccion massageStartLayer2Inter;

			public Interaccion massageMotionLayer3Inter;

			public Interaccion lockLayer3Inter;

			public SurfacePivotDeInteraction pivotsMassageStartLayer2;

			public SurfacePivotDeInteraction pivotsMassageMotionLayer3;

			public Quaternion skeletonOffsetRotation;

			public bool IgualA(MassageData other)
			{
				if (!IgualA((HandData)other))
				{
					return false;
				}
				if (massageStartLayer2Inter == other?.massageStartLayer2Inter && massageMotionLayer3Inter == other?.massageMotionLayer3Inter && lockLayer3Inter == other?.lockLayer3Inter && pivotsMassageStartLayer2 == other?.pivotsMassageStartLayer2)
				{
					return pivotsMassageMotionLayer3 == other?.pivotsMassageMotionLayer3;
				}
				return false;
			}

			public override void CheckAndThorw()
			{
				base.CheckAndThorw();
				if (pivotsMassageStartLayer2 == null)
				{
					throw new ArgumentNullException("PivotsGrab", "PivotsGrab null reference.");
				}
				if (pivotsMassageMotionLayer3 == null)
				{
					throw new ArgumentNullException("PivotsJob", "PivotsJob null reference.");
				}
				if (massageStartLayer2Inter == null)
				{
					throw new ArgumentNullException("grabInter", "grabInter null reference.");
				}
				if (massageMotionLayer3Inter == null)
				{
					throw new ArgumentNullException("JobInter", "JobInter null reference.");
				}
				if (lockLayer3Inter == null)
				{
					throw new ArgumentNullException("lockInter", "lockInter null reference.");
				}
			}
		}

		[Serializable]
		public class RestHandData : HandData
		{
			public Interaccion restInter;

			public SurfacePivotDeInteraction restPivot;

			public PuntoDeApoyoSobreMaleBody apoyo;

			public Transform guiaApoyo;

			public Quaternion skeletonOffsetRotation;

			public bool IgualA(RestHandData other)
			{
				if (!IgualA((HandData)other))
				{
					return false;
				}
				if (restInter == other?.restInter)
				{
					return restPivot == other?.restPivot;
				}
				return false;
			}

			public override void CheckAndThorw()
			{
				base.CheckAndThorw();
				if (apoyo == PuntoDeApoyoSobreMaleBody.None)
				{
					throw new ArgumentNullException("apoyo", "apoyo null reference.");
				}
				if (restPivot == null)
				{
					throw new ArgumentNullException("restPivot", "restPivot null reference.");
				}
				if (restInter == null)
				{
					throw new ArgumentNullException("restInter", "restInter null reference.");
				}
				if (guiaApoyo == null)
				{
					throw new ArgumentNullException("restInter", "restInter null reference.");
				}
			}
		}

		public const float minVelocity = 0.25f;

		public const float medVelocity = 1f;

		public const float maxVelocity = 5f;

		private ICharacterRespirador m_respirador;

		private IInteraccionesDeCharacterFemenino m_interacciones;

		private HandPickController m_HandPickController;

		private PuppetMaster m_PuppetMaster;

		private FemaleSkins m_FemaleSkins;

		private AnimatorCharacter m_AnimatorCharacter;

		private Deseos m_Deseos;

		private TurnOffIKIfNoInteraction m_layer3IkTurnerOff;

		private FemaleSimpleAi m_FemaleSimpleAi;

		private OnUpdateHandJobOrdenHandler m_onJobHandlerUpdateProxy;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.afterFixedUpdates3;

		public override int cantidadMaximaEnCola => 0;

		protected override int cantidadDeEstados => 2;

		public event OnUpdateHandJobOrdenHandler onMassageUpdate;

		private void onUpdateHandJobOrdenHandler(Vector3 velocidadPhyscis, Vector3 recorridoPosition, Quaternion recoridoRotation, float recorridoVelocidad, float recorridoWeigth, bool comenzando, bool terminando, bool terminada, ICharacter por, HitSkin porHand, ICharacter to, MaleHitSkinBasica toMaleParte, RecorridoDeMassgeOnMaleBody.Recorrido recorrido)
		{
			this.onMassageUpdate?.Invoke(velocidadPhyscis, recorridoPosition, recoridoRotation, recorridoVelocidad, recorridoWeigth, comenzando, terminando, terminada, por, porHand, to, toMaleParte, recorrido);
		}

		protected override void AwakeUnityEvent()
		{
			m_onJobHandlerUpdateProxy = onUpdateHandJobOrdenHandler;
			base.AwakeUnityEvent();
			m_interacciones = this.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>();
			if (m_interacciones == null)
			{
				throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
			}
			m_HandPickController = this.GetComponentEnRoot<HandPickController>();
			if (m_HandPickController == null)
			{
				throw new ArgumentNullException("m_HandPickController", "m_HandPickController null reference.");
			}
			m_PuppetMaster = this.GetComponentEnRoot<PuppetMaster>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
			m_FemaleSkins = this.GetComponentEnRoot<FemaleSkins>();
			if (m_FemaleSkins == null)
			{
				throw new ArgumentNullException("m_FemaleSkins", "m_FemaleSkins null reference.");
			}
			m_AnimatorCharacter = this.GetComponentEnRoot<AnimatorCharacter>();
			if (m_AnimatorCharacter == null)
			{
				throw new ArgumentNullException("m_AnimatorCharacter", "m_AnimatorCharacter null reference.");
			}
			m_Deseos = this.GetComponentEnRoot<Deseos>();
			if (m_Deseos == null)
			{
				throw new ArgumentNullException("m_Deseos", "m_Deseos null reference.");
			}
			m_FemaleSimpleAi = this.GetComponentEnRoot<FemaleSimpleAi>();
			if (m_FemaleSimpleAi == null)
			{
				throw new ArgumentNullException("m_FemaleSimpleAi", "m_FemaleSimpleAi null reference.");
			}
			m_respirador = this.GetComponentEnRoot<ICharacterRespirador>();
			if (m_respirador == null)
			{
				throw new ArgumentNullException("m_respirador", "m_respirador null reference.");
			}
			m_layer3IkTurnerOff = this.GetComponentEnRoot<FemaleFullBodyBipedIKs>()?.terciarios.First()?.GetComponent<TurnOffIKIfNoInteraction>();
			if (m_layer3IkTurnerOff == null)
			{
				throw new ArgumentNullException("m_layer3IkTurnerOff", "m_layer3IkTurnerOff null reference.");
			}
		}

		private void CalcularEnCamillaDeLadoDerecho(RecorridoDeMassgeOnMaleBody.Recorrido recorrido, out Side recorridoSide, out Side massageHadnInterSide, out Side apoyoSide, out PuntoDeApoyoSobreMaleBody apoyo)
		{
			apoyoSide = Side.R;
			recorridoSide = Side.R;
			switch (recorrido)
			{
			case RecorridoDeMassgeOnMaleBody.Recorrido.None:
				massageHadnInterSide = Side.none;
				apoyoSide = Side.none;
				apoyo = PuntoDeApoyoSobreMaleBody.None;
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Chest:
				massageHadnInterSide = Side.L;
				apoyo = PuntoDeApoyoSobreMaleBody.Abdomen;
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Nipple:
				massageHadnInterSide = Side.L;
				apoyo = PuntoDeApoyoSobreMaleBody.Abdomen;
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Shoulder:
				massageHadnInterSide = Side.L;
				apoyo = PuntoDeApoyoSobreMaleBody.Chest;
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Abdomen:
				massageHadnInterSide = Side.R;
				apoyo = PuntoDeApoyoSobreMaleBody.Chest;
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Groin:
				massageHadnInterSide = Side.R;
				apoyo = PuntoDeApoyoSobreMaleBody.Abdomen;
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Leg:
				massageHadnInterSide = Side.R;
				apoyo = PuntoDeApoyoSobreMaleBody.Groin;
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Calf:
				massageHadnInterSide = Side.R;
				apoyo = PuntoDeApoyoSobreMaleBody.Knee;
				break;
			default:
				throw new ArgumentOutOfRangeException(recorrido.ToString());
			}
		}

		public bool DoToConApoyoAutomaticoLadoDerecho(MaleChar todo, RecorridoDeMassgeOnMaleBody.Recorrido recorrido, float velocidad, float slowDownVelocity, float duracion, int prioridad, ControllerPrioridadConfig priConfig)
		{
			_ = todo.armatureOrientationOffSet;
			todo.GetComponentEnRoot<RecorridoDeMassgeOnMaleBody>();
			_ = m_AnimatorCharacter.estatura;
			CalcularEnCamillaDeLadoDerecho(recorrido, out var recorridoSide, out var massageHadnInterSide, out var apoyoSide, out var apoyo);
			return DoTo(todo, recorrido, recorridoSide, massageHadnInterSide, apoyoSide, apoyo, velocidad, slowDownVelocity, duracion, prioridad, priConfig);
		}

		public bool DoTo(MaleChar todo, RecorridoDeMassgeOnMaleBody.Recorrido recorrido, Side recorridoSide, Side massageHadnInterSide, Side? apoyoSide, PuntoDeApoyoSobreMaleBody? apoyo, float velocidad, float slowDownVelocity, float duracion, int prioridad, ControllerPrioridadConfig priConfig)
		{
			MaleSkins componentEnRoot = todo.GetComponentEnRoot<MaleSkins>();
			if (componentEnRoot == null)
			{
				Debug.LogError("no se encontro skin de male en personaje " + todo.nombreCompleto, this);
				return false;
			}
			PuppetMaster componentEnRoot2 = todo.GetComponentEnRoot<PuppetMaster>();
			if (componentEnRoot2 == null)
			{
				Debug.LogError("no se encontro puppet de male en personaje " + todo.nombreCompleto, this);
				return false;
			}
			MassageData massageData = new MassageData();
			RestHandData restHandData = new RestHandData();
			restHandData.apoyo = (apoyo.HasValue ? apoyo.Value : PuntoDeApoyoSobreMaleBody.None);
			massageData.skeletonOffsetRotation = (restHandData.skeletonOffsetRotation = todo.armatureOrientationOffSet);
			int tipoId;
			InteraccionSegundariaName segundaria;
			InteraccionSegundariaName segundaria2;
			InteraccionSegundariaName segundaria3;
			InteraccionSegundariaName segundaria4;
			switch (massageHadnInterSide)
			{
			case Side.L:
				tipoId = 0;
				segundaria = InteraccionSegundariaName.massageStartHandL;
				segundaria2 = InteraccionSegundariaName.massageMotionHandL;
				segundaria3 = InteraccionSegundariaName.apoyarHandR;
				segundaria4 = InteraccionSegundariaName.lockBodyButHandL;
				massageData.picker = m_HandPickController.l;
				massageData.muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftHand);
				massageData.foreArmMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftLowerArm);
				massageData.armMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftUpperArm);
				massageData.hitSkin = m_FemaleSkins.hitSkins.partes.manos.l;
				restHandData.picker = m_HandPickController.r;
				restHandData.muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightHand);
				restHandData.foreArmMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightLowerArm);
				restHandData.armMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightUpperArm);
				restHandData.hitSkin = m_FemaleSkins.hitSkins.partes.manos.r;
				break;
			case Side.R:
				tipoId = 1;
				segundaria = InteraccionSegundariaName.massageStartHandR;
				segundaria2 = InteraccionSegundariaName.massageMotionHandR;
				segundaria3 = InteraccionSegundariaName.apoyarHandL;
				segundaria4 = InteraccionSegundariaName.lockBodyButHandR;
				massageData.picker = m_HandPickController.r;
				massageData.muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightHand);
				massageData.foreArmMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightLowerArm);
				massageData.armMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightUpperArm);
				massageData.hitSkin = m_FemaleSkins.hitSkins.partes.manos.r;
				restHandData.picker = m_HandPickController.l;
				restHandData.muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftHand);
				restHandData.foreArmMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftLowerArm);
				restHandData.armMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftUpperArm);
				restHandData.hitSkin = m_FemaleSkins.hitSkins.partes.manos.l;
				break;
			default:
				throw new ArgumentOutOfRangeException(massageHadnInterSide.ToString());
			}
			RecorridoDeMassgeOnMaleBody componentInChildren = todo.GetComponentInChildren<RecorridoDeMassgeOnMaleBody>();
			if (componentInChildren == null)
			{
				Debug.LogError("no se encontro recorridos en personaje " + todo.nombreCompleto, this);
				return false;
			}
			InteraccionRootRecorridoCircular recorrido2 = componentInChildren.GetRecorrido(recorrido, recorridoSide);
			if (recorrido2 == null)
			{
				Debug.LogError("no se encontro recorrido virtual en personaje " + todo.nombreCompleto, this);
				return false;
			}
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = m_interacciones.Obtener(segundaria.GetInteractionID());
			if (interaccionDeCharacterFemenino?.instancia == null)
			{
				Debug.LogError("Personaje: " + m_interacciones.character.nombreCompleto + " no tiene interaccion " + segundaria.ToString() + " de id " + segundaria.GetInteractionID(), this);
				return false;
			}
			massageData.massageStartLayer2Inter = interaccionDeCharacterFemenino.instancia;
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino2 = m_interacciones.Obtener(segundaria2.GetInteractionID());
			if (interaccionDeCharacterFemenino2?.instancia == null)
			{
				Debug.LogError("Personaje: " + m_interacciones.character.nombreCompleto + " no tiene interaccion " + segundaria2.ToString() + " de id " + segundaria2.GetInteractionID(), this);
				return false;
			}
			massageData.massageMotionLayer3Inter = interaccionDeCharacterFemenino2.instancia;
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino3 = m_interacciones.Obtener(segundaria4.GetInteractionID());
			if (interaccionDeCharacterFemenino3?.instancia == null)
			{
				Debug.LogError("Personaje: " + m_interacciones.character.nombreCompleto + " no tiene interaccion " + segundaria4.ToString() + " de id " + segundaria4.GetInteractionID(), this);
				return false;
			}
			massageData.lockLayer3Inter = interaccionDeCharacterFemenino3.instancia;
			massageData.pivotsMassageStartLayer2 = massageData.massageStartLayer2Inter.GetComponentInChildren<SurfacePivotDeInteraction>();
			if (massageData.pivotsMassageStartLayer2 == null)
			{
				Debug.LogError("no se encontro pivots en interaccion MassageStart: " + segundaria, this);
				return false;
			}
			massageData.pivotsMassageMotionLayer3 = massageData.massageMotionLayer3Inter.GetComponentInChildren<SurfacePivotDeInteraction>();
			if (massageData.pivotsMassageMotionLayer3 == null)
			{
				Debug.LogError("no se encontro pivots en interaccion MassageMotion: " + segundaria2, this);
				return false;
			}
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino4 = m_interacciones.Obtener(segundaria3.GetInteractionID());
			if (interaccionDeCharacterFemenino4?.instancia == null)
			{
				Debug.LogError("Personaje: " + m_interacciones.character.nombreCompleto + " no tiene interaccion " + segundaria3.ToString() + " de id " + segundaria3.GetInteractionID(), this);
				return false;
			}
			restHandData.restInter = interaccionDeCharacterFemenino4.instancia;
			restHandData.restPivot = restHandData.restInter.GetComponentInChildren<SurfacePivotDeInteraction>();
			if (restHandData.restPivot == null)
			{
				Debug.LogError("no se encontro pivots en interaccion Apoyo: " + segundaria3, this);
				return false;
			}
			if (restHandData.apoyo != PuntoDeApoyoSobreMaleBody.None)
			{
				restHandData.guiaApoyo = componentInChildren.GetApoyo(restHandData.apoyo, recorridoSide);
				if (restHandData.guiaApoyo == null)
				{
					Debug.LogError("no se encontro guia transform: " + restHandData.apoyo, this);
					return false;
				}
			}
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, tipoId, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (PuedeAcumularseORevivir(ordenOcupandoSlot, out var ordenAReusar, priConfig, tipoId, out var tipoDeReUsoDeOrden) && ordenAReusar.recorridoDeMassage == recorrido2 && ordenAReusar.jobHandData.IgualA(massageData) && (ordenAReusar.restHandData == null || ordenAReusar.restHandData.IgualA(restHandData)))
			{
				ordenAReusar.velocidad = velocidad;
				ordenAReusar.slowDownVelocity = slowDownVelocity;
				AcumularseORevivir(ordenAReusar, duracion, prioridad, tipoDeReUsoDeOrden);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(recorrido, componentEnRoot, componentEnRoot2, massageData, (restHandData.apoyo == PuntoDeApoyoSobreMaleBody.None) ? null : restHandData, recorrido2, m_onJobHandlerUpdateProxy, velocidad, slowDownVelocity, tipoId, prioridad, duracion, priConfig);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int id)
		{
			return id;
		}

		protected override MassageController ObtenerUpdateData()
		{
			return this;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "try on current Main",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			DoToConApoyoAutomaticoLadoDerecho(CurrentMainCharacter<CurrentMainChar, MainChar>.current.character as MaleChar, RecorridoDeMassgeOnMaleBody.Recorrido.Chest, 1f, 0f, -1f, 0, ControllerPrioridadConfig.prioridad);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Stop All",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			DetenerOrdenes();
		}
	}
}
