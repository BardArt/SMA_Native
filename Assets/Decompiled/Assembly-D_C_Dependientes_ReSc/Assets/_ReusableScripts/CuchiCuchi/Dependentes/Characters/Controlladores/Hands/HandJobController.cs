using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.Interacciones;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.ArmaduresSkins;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using Assets._ReusableScripts.CuchiCuchi.Interactables.Penetradores;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public class HandJobController : ControllerColaDePrioridadBase<HandJobController.Estado, HandJobController.Orden, HandJobController.Cola, HandJobController, int>
	{
		public delegate void OnUpdateHandJobOrdenHandler(Vector3 velocidadPhyscis, Vector3 recorridoPosition, Quaternion recoridoRotation, float recorridoVelocidad, float recorridoWeigth, bool comenzando, bool terminando, bool terminada, ICharacter por, HitSkin porHand, ICharacter to, Penetrador toPenetrator);

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public enum HandJobEstado
			{
				None,
				esperandoApoyo,
				esperandoEjecutarGrab,
				esperandoInterMax,
				esperandoCerrarMano,
				esperandoPivotsAEndRecorrido,
				esperandoEjecutarJob,
				esperandoPivotsAFinalPositions,
				esperandoStartRecorrido,
				enJob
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
			private PuppetMaster m_targetPuppet;

			[SerializeField]
			[ReadOnlyUI]
			private MaleSkins m_targetSkins;

			[SerializeField]
			[ReadOnlyUI]
			private JobHandData m_jobHandData;

			[SerializeField]
			[ReadOnlyUI]
			private RecorridoLinearDePenetradorVirtual m_recorridoDePenetrador;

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

			public bool updateElasticity = true;

			public float minPhysicsElasticity = 1f;

			public float maxPhysicsElasticity = 4f;

			public float physicsElasticityOnMaxErection = 0.5f;

			public float minRecorridoElasticity = 0.2f;

			public float maxRecorridoElasticity = 1f;

			[ReadOnlyUI]
			[SerializeField]
			private Rigidbody m_penetrationKinematic;

			[ReadOnlyUI]
			[SerializeField]
			private Rigidbody m_handKinematic;

			[ReadOnlyUI]
			[SerializeField]
			private GenericPenetrationJointCreator m_GenericPenetrationJointCreator;

			[ReadOnlyUI]
			[SerializeField]
			private Transform m_handHole;

			[ReadOnlyUI]
			[SerializeField]
			private ConfigurableJoint m_handMuscleToHandInterJoint;

			[ReadOnlyUI]
			[SerializeField]
			private HandJobEstado m_lastHandJobEstado;

			[ReadOnlyUI]
			[SerializeField]
			private float m_velocidadModSegunRecorridoW;

			[ReadOnlyUI]
			[SerializeField]
			private float m_velocidadModSegunSaturacionDeOxigeno;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_puedeCrearPenetrationJoints;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_puedeCrearMuscleJoints;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_lastFrameDirection;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_ignoringCollisionWithHandJob;

			private ModificadorDeFloat m_handSizeModZ;

			private ModificadorDeFloat m_handSizeModX;

			private ModificadorDeFloat m_ForeArmHeigthMod;

			private ModificadorDeBool m_dickEstirable;

			private ModificadorDeBool m_turnOnJobLayerIKOR;

			private ModificadorDeBool m_femaleIsUsingHerHand;

			[SerializeField]
			private ModificadorDeFloat m_demandaDeOxigeno;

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

			private ModificadorDeBool m_enableTargetHitSkins;

			public RecorridoLinearDePenetradorVirtual recorridoDePenetrador => m_recorridoDePenetrador;

			public JobHandData jobHandData => m_jobHandData;

			public RestHandData restHandData => m_restHandData;

			public Orden(MaleSkins targetSkins, PuppetMaster targetPuppet, JobHandData jobHandData, RestHandData restHandData, RecorridoLinearDePenetradorVirtual RecorridoDePenetrador, OnUpdateHandJobOrdenHandler OnUpdated, float Velocidad, float SlowDownVelocity, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, bool duracionEsFixed = false)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed)
			{
				if (targetSkins == null)
				{
					throw new ArgumentNullException("target", "target null reference.");
				}
				if (RecorridoDePenetrador == null)
				{
					throw new ArgumentNullException("recorridoDePenetrador", "recorridoDePenetrador null reference.");
				}
				jobHandData.CheckAndThorw();
				restHandData?.CheckAndThorw();
				slowDownVelocity = SlowDownVelocity;
				m_targetSkins = targetSkins;
				m_targetPuppet = targetPuppet;
				m_jobHandData = jobHandData;
				m_restHandData = restHandData;
				m_usaRest = m_restHandData != null;
				m_recorridoDePenetrador = RecorridoDePenetrador;
				velocidad = Velocidad;
				onUpdated = OnUpdated;
			}

			protected override void OnDetenidaPorUsuario(HandJobController dataUpdate)
			{
			}

			protected override bool OnTerminando(HandJobController dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (m_GenericPenetrationJointCreator != null)
				{
					UnityEngine.Object.Destroy(m_GenericPenetrationJointCreator);
					m_GenericPenetrationJointCreator = null;
				}
				if (m_handMuscleToHandInterJoint != null)
				{
					UnityEngine.Object.Destroy(m_handMuscleToHandInterJoint);
					m_handMuscleToHandInterJoint = null;
				}
				if (m_penetrationKinematic != null)
				{
					UnityEngine.Object.Destroy(m_penetrationKinematic);
					m_penetrationKinematic = null;
				}
				if (m_handKinematic != null)
				{
					UnityEngine.Object.Destroy(m_handKinematic);
					m_handKinematic = null;
				}
				if (m_handHole != null)
				{
					UnityEngine.Object.Destroy(m_handHole.gameObject);
					m_handHole = null;
				}
				if (m_recorridoDePenetrador.recorrido.recorriendo)
				{
					m_recorridoDePenetrador.recorrido.StopRecorrido();
				}
				m_jobHandData.grabInter.Detener(force: true);
				m_jobHandData.jobInter.Detener(force: true);
				m_jobHandData.lockInter.Detener(force: true);
				m_jobHandData.picker.w = Mathf.MoveTowards(m_jobHandData.picker.w, 0f, Time.deltaTime * closeHandVelocity);
				onUpdated?.Invoke(Vector3.zero, m_recorridoDePenetrador.recorrido.currentProyectedPoint, m_recorridoDePenetrador.recorrido.currentRotationFromTangnts, 0f, m_recorridoDePenetrador.recorrido.currentRecorridoWeigth, comenzando: false, terminando: true, terminada: false, dataUpdate.m_AnimatorCharacter, m_jobHandData.hitSkin, m_recorridoDePenetrador.penetrador.GetRootOwner(), m_recorridoDePenetrador.penetrador);
				bool num = !m_jobHandData.grabInter.ejecutandose && !m_jobHandData.jobInter.ejecutandose && !m_jobHandData.lockInter.ejecutandose;
				bool flag = Apoyo_OnTerminando(dataUpdate, primerUpdate, ordenEsperandoDetencion);
				return num && flag;
			}

			protected override void OnTerminada(HandJobController dataUpdate, bool abruptamente)
			{
				if (m_GenericPenetrationJointCreator != null)
				{
					UnityEngine.Object.Destroy(m_GenericPenetrationJointCreator);
					m_GenericPenetrationJointCreator = null;
				}
				if (m_handMuscleToHandInterJoint != null)
				{
					UnityEngine.Object.Destroy(m_handMuscleToHandInterJoint);
					m_handMuscleToHandInterJoint = null;
				}
				if (m_penetrationKinematic != null)
				{
					UnityEngine.Object.Destroy(m_penetrationKinematic);
					m_penetrationKinematic = null;
				}
				if (m_handKinematic != null)
				{
					UnityEngine.Object.Destroy(m_handKinematic);
					m_handKinematic = null;
				}
				if (m_handHole != null)
				{
					UnityEngine.Object.Destroy(m_handHole.gameObject);
					m_handHole = null;
				}
				IgnoreSkinToSkinsCollisions(m_jobHandData.hitSkin, m_targetSkins, ignore: false);
				m_ignoringCollisionWithHandJob = false;
				IgnoreHandToDickCollisions(m_jobHandData.hitSkin, ignore: false);
				IgnoreMuscleToPuppetCollisions(m_jobHandData.muscle, m_targetPuppet, ignore: false);
				IgnoreMuscleToPuppetCollisions(m_jobHandData.foreArmMuscle, m_targetPuppet, ignore: false);
				IgnoreMuscleToPuppetCollisions(m_jobHandData.armMuscle, m_targetPuppet, ignore: false);
				m_handSizeModZ?.TryRemoverDeOwner();
				m_handSizeModX?.TryRemoverDeOwner();
				m_ForeArmHeigthMod?.TryRemoverDeOwner();
				m_dickEstirable?.TryRemoverDeOwner();
				m_turnOnJobLayerIKOR?.TryRemoverDeOwner();
				m_femaleIsUsingHerHand?.TryRemoverDeOwner();
				m_demandaDeOxigeno?.TryRemoverDeOwner();
				m_recorridoDePenetrador.recorrido.targetTransform = null;
				m_recorridoDePenetrador.recorrido.minWeigth = 0f;
				m_recorridoDePenetrador.recorrido.ResetRecorrido();
				m_jobHandData.picker.useCollision = true;
				m_jobHandData.picker.overrideLayerMask = null;
				onUpdated?.Invoke(Vector3.zero, m_recorridoDePenetrador.recorrido.currentProyectedPoint, m_recorridoDePenetrador.recorrido.currentRotationFromTangnts, 0f, m_recorridoDePenetrador.recorrido.currentRecorridoWeigth, comenzando: false, terminando: false, terminada: true, dataUpdate.m_AnimatorCharacter, m_jobHandData.hitSkin, m_recorridoDePenetrador.penetrador.GetRootOwner(), m_recorridoDePenetrador.penetrador);
				Apoyo_OnTerminada(dataUpdate, abruptamente);
			}

			protected override void OnStart(HandJobController dataUpdate)
			{
				IgnoreMuscleToPuppetCollisions(m_jobHandData.muscle, m_targetPuppet, ignore: true);
				IgnoreMuscleToPuppetCollisions(m_jobHandData.foreArmMuscle, m_targetPuppet, ignore: true);
				IgnoreMuscleToPuppetCollisions(m_jobHandData.armMuscle, m_targetPuppet, ignore: true);
				m_handHole = m_jobHandData.muscle.target.CreateChild("HandHole" + base.tipoId);
				m_penetrationKinematic = m_handHole.gameObject.AddComponent<Rigidbody>();
				m_penetrationKinematic.isKinematic = true;
				m_handKinematic = m_jobHandData.pivotsJob.handInteractionTarget.gameObject.AddComponent<Rigidbody>();
				m_handKinematic.isKinematic = true;
				UpdateHandHole(dataUpdate);
				m_GenericPenetrationJointCreator = dataUpdate.gameObject.AddComponent<GenericPenetrationJointCreator>();
				m_GenericPenetrationJointCreator.Init(m_recorridoDePenetrador.penetrador, m_handHole, Vector3.forward, PartsPenetratesInversed: true);
				if (!m_recorridoDePenetrador.recorrido.init)
				{
					m_recorridoDePenetrador.recorrido.Init(m_recorridoDePenetrador.recorrido.config, (Transform[])null);
				}
				else
				{
					m_recorridoDePenetrador.recorrido.ReInitCurvas();
				}
				m_recorridoDePenetrador.recorrido.minWeigth = 0f;
				m_jobHandData.picker.w = 0f;
				m_jobHandData.picker.useCollision = false;
				m_jobHandData.picker.overrideLayerMask = (int)m_jobHandData.picker.owner.castingLayer & ~ConfiguracionGlobal.layersStatic.skins.ToLayerMask();
				PuppetPartMainColliderVolumer component = m_jobHandData.muscle.rigidbody.GetComponent<PuppetPartMainColliderVolumer>();
				PuppetPartMainColliderVolumer component2 = m_jobHandData.foreArmMuscle.rigidbody.GetComponent<PuppetPartMainColliderVolumer>();
				m_handSizeModZ = component.boxModificable.sizeZ.modificable.ObtenerModificadorNotNull(dataUpdate);
				m_handSizeModX = component.boxModificable.sizeX.modificable.ObtenerModificadorNotNull(dataUpdate);
				m_ForeArmHeigthMod = component2.capsuleModificable.height.modificable.ObtenerModificadorNotNull(dataUpdate);
				m_handSizeModZ.valor.valor = 0.35f;
				m_handSizeModX.valor.valor = 0.35f;
				m_ForeArmHeigthMod.valor.valor = 0.8f;
				m_dickEstirable = m_recorridoDePenetrador.penetrador.penisLinearChain.puedeEstirarModificable.ObtenerModificadorNotNull(dataUpdate);
				m_dickEstirable.valor.valor = true;
				m_turnOnJobLayerIKOR = dataUpdate.m_layer3IkTurnerOff.forceTurnOnOR.ObtenerModificadorNotNull(dataUpdate);
				m_turnOnJobLayerIKOR.valor.valor = true;
				m_femaleIsUsingHerHand = dataUpdate.m_FemaleSimpleAi.GetIsInteractingWithHerHandsSexModificable(m_jobHandData.hitSkin.side).ObtenerModificadorNotNull(dataUpdate);
				m_femaleIsUsingHerHand.valor.valor = true;
				m_demandaDeOxigeno = dataUpdate.m_respirador.demandaDeOxigenoModificable.ObtenerModificadorNotNull(dataUpdate);
				m_demandaDeOxigeno.valor.valor = 1f;
				onUpdated?.Invoke(Vector3.zero, m_recorridoDePenetrador.recorrido.currentProyectedPoint, m_recorridoDePenetrador.recorrido.currentRotationFromTangnts, 0f, m_recorridoDePenetrador.recorrido.currentRecorridoWeigth, comenzando: true, terminando: false, terminada: false, dataUpdate.m_AnimatorCharacter, m_jobHandData.hitSkin, m_recorridoDePenetrador.penetrador.GetRootOwner(), m_recorridoDePenetrador.penetrador);
				m_lastFrameDirection = m_jobHandData.pivotsJob.centerPivot.position - m_recorridoDePenetrador.penetrador.penisLinearChain.puntoBaseTransform.position;
				Apoyo_OnStart(dataUpdate);
			}

			private void Apoyo_OnStart(HandJobController dataUpdate)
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
					m_enableTargetHitSkins = m_targetSkins.enableHitSkinsOR.ObtenerModificadorNotNull(dataUpdate);
					m_enableTargetHitSkins.valor.valor = true;
				}
			}

			private bool Apoyo_DataIsValid(HandJobController dataUpdate, bool esPrimerUpdate)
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

			private void Apoyo_UpdateOrden(HandJobController dataUpdate, bool esPrimerUpdate, ICharacter femChar, float femCharScale)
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

			private void Apoyo_UpdateOrdenEstado(HandJobController dataUpdate, bool esPrimerUpdate)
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

			private bool Apoyo_OnTerminando(HandJobController dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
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

			private void Apoyo_OnTerminada(HandJobController dataUpdate, bool abruptamente)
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
					m_enableTargetHitSkins?.TryRemoverDeOwner();
					m_restHandData.picker.useCollision = true;
					m_restHandData.picker.overrideLayerMask = null;
				}
			}

			protected override bool UpdateOrden(HandJobController dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				if (m_jobHandData.grabInter?.owner == null)
				{
					return false;
				}
				if (m_jobHandData.jobInter?.owner == null)
				{
					return false;
				}
				if (m_jobHandData.grabInter.owner != dataUpdate.m_interacciones)
				{
					return false;
				}
				if (m_jobHandData.jobInter.owner != dataUpdate.m_interacciones)
				{
					return false;
				}
				if (m_recorridoDePenetrador?.penetrador == null)
				{
					return false;
				}
				if (m_recorridoDePenetrador.penetrador.hidden)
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
				ICharacter character = m_jobHandData.grabInter.owner.character;
				float escala = character.escala;
				float femCharHandScale = m_jobHandData.muscle.target.lossyScale.Escala();
				Penetrador penetrador = m_recorridoDePenetrador.penetrador;
				UpdateHandHole(dataUpdate);
				UpdateHandJobDirectionLabios(dataUpdate);
				UpdateElasticity();
				UpdateSurfacePivot(m_jobHandData.pivotsGrab, character, penetrador, femCharHandScale);
				UpdateSurfacePivotAndTwistFromMaster(m_jobHandData.pivotsJob, m_jobHandData.pivotsGrab);
				UpdateMinWDeRecorrido(character, penetrador, femCharHandScale);
				m_puedeCrearPenetrationJoints = false;
				m_puedeCrearMuscleJoints = false;
				IgnoreHandToDickCollisions(m_jobHandData.hitSkin, ignore: true);
				UpdateRecorridoVelocidadMod(dataUpdate);
				UpdateOxigeno(dataUpdate);
				m_recorridoDePenetrador.recorrido.config.velocidad = velocidad * m_velocidadModSegunRecorridoW * m_velocidadModSegunSaturacionDeOxigeno;
				m_recorridoDePenetrador.recorrido.targetTransform = m_jobHandData.pivotsJob.centerPivot;
				Apoyo_UpdateOrden(dataUpdate, esPrimerUpdate, character, escala);
				HandJobEstado handJobEstado = GetHandJobEstado(dataUpdate);
				UpdateHandJobSegunEstado(handJobEstado);
				if (handJobEstado != m_lastHandJobEstado)
				{
					m_lastHandJobEstado = handJobEstado;
				}
				if (!m_ignoringCollisionWithHandJob && m_targetSkins.hitSkins.AreEnabled())
				{
					IgnoreSkinToSkinsCollisions(m_jobHandData.hitSkin, m_targetSkins, ignore: true);
					m_ignoringCollisionWithHandJob = true;
				}
				m_GenericPenetrationJointCreator.enabled = m_puedeCrearPenetrationJoints;
				if (m_puedeCrearMuscleJoints)
				{
					if (m_handMuscleToHandInterJoint == null)
					{
						m_handMuscleToHandInterJoint = GenerateJoint(m_jobHandData.muscle, m_jobHandData.pivotsJob.handInteractionTarget);
						UpdateJointDrivers(m_handMuscleToHandInterJoint, handMuscleJointForce, m_jobHandData.muscle, 0f, 0f, lockIfMax: false);
						UpdateJointAngularDrivers(m_handMuscleToHandInterJoint, handMuscleJointAngularForce, m_jobHandData.muscle, 0f, 0f, lockIfMax: false);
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
					UpdateJointDrivers(m_handMuscleToHandInterJoint, handMuscleJointForce, m_jobHandData.muscle, m_handMuscleToHandInterJoint.xDrive.positionSpring, base.estadoDeltaTime, lockMuscleJointsOnMaxForces);
					UpdateJointAngularDrivers(m_handMuscleToHandInterJoint, handMuscleJointAngularForce, m_jobHandData.muscle, m_handMuscleToHandInterJoint.angularXDrive.positionSpring, base.estadoDeltaTime, lockMuscleJointsOnMaxForces);
				}
				Apoyo_UpdateOrdenEstado(dataUpdate, esPrimerUpdate);
				Vector3 vector = m_jobHandData.pivotsJob.centerPivot.position - m_recorridoDePenetrador.penetrador.penisLinearChain.puntoBaseTransform.position;
				Vector3 velocidadPhyscis = ((base.estadoDeltaTime == 0f) ? Vector3.zero : ((vector - m_lastFrameDirection) / base.estadoDeltaTime));
				if (handJobEstado == HandJobEstado.enJob)
				{
					onUpdated?.Invoke(velocidadPhyscis, m_recorridoDePenetrador.recorrido.currentProyectedPoint, m_recorridoDePenetrador.recorrido.currentRotationFromTangnts, velocidad, m_recorridoDePenetrador.recorrido.currentRecorridoWeigth, comenzando: false, terminando: false, terminada: false, dataUpdate.m_AnimatorCharacter, m_jobHandData.hitSkin, m_recorridoDePenetrador.penetrador.GetRootOwner(), m_recorridoDePenetrador.penetrador);
				}
				else
				{
					onUpdated?.Invoke(Vector3.zero, m_recorridoDePenetrador.recorrido.currentProyectedPoint, m_recorridoDePenetrador.recorrido.currentRotationFromTangnts, 0f, m_recorridoDePenetrador.recorrido.currentRecorridoWeigth, comenzando: true, terminando: false, terminada: false, dataUpdate.m_AnimatorCharacter, m_jobHandData.hitSkin, m_recorridoDePenetrador.penetrador.GetRootOwner(), m_recorridoDePenetrador.penetrador);
				}
				m_lastFrameDirection = vector;
				return true;
			}

			private void InitialRecorridoAndPivotPoses()
			{
				if (m_recorridoDePenetrador.recorrido.recorriendo)
				{
					m_recorridoDePenetrador.recorrido.PauseRecorrido();
				}
				else
				{
					m_recorridoDePenetrador.recorrido.UpdateTo(1f, updateTargetTransform: false);
				}
				SetPivotCenterToCurrentTip(m_jobHandData.pivotsJob);
				SetPivotCenterToCurrentTip(m_jobHandData.pivotsGrab);
			}

			private void GrabHandPoseToJobPose()
			{
				Transform handInteractionTarget = m_jobHandData.pivotsGrab.handInteractionTarget;
				m_jobHandData.pivotsJob.handInteractionTarget.SetPositionAndRotation(handInteractionTarget.position, handInteractionTarget.rotation);
			}

			private float GetMinWDeRecorridoDeGrab()
			{
				return Mathf.Lerp(m_recorridoDePenetrador.recorrido.minWeigth, 1f, 0.25f);
			}

			private void UpdateHandJobSegunEstado(HandJobEstado estado)
			{
				switch (estado)
				{
				case HandJobEstado.esperandoApoyo:
					InitialRecorridoAndPivotPoses();
					EjecutarLock();
					break;
				case HandJobEstado.esperandoEjecutarGrab:
					InitialRecorridoAndPivotPoses();
					m_jobHandData.grabInter.Ejecutar(base.prioridad, base.duracion, base.priConfig, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
					EjecutarLock();
					break;
				case HandJobEstado.esperandoInterMax:
					InitialRecorridoAndPivotPoses();
					break;
				case HandJobEstado.esperandoCerrarMano:
					m_puedeCrearMuscleJoints = true;
					InitialRecorridoAndPivotPoses();
					GrabHandPoseToJobPose();
					m_jobHandData.picker.w = Mathf.MoveTowards(m_jobHandData.picker.w, 1f, Time.deltaTime * closeHandVelocity);
					break;
				case HandJobEstado.esperandoPivotsAEndRecorrido:
				{
					m_puedeCrearPenetrationJoints = true;
					m_puedeCrearMuscleJoints = true;
					m_recorridoDePenetrador.recorrido.UpdateTo(1f, updateTargetTransform: false);
					Vector3 position = m_jobHandData.pivotsJob.centerPivot.position;
					Quaternion rotation = m_jobHandData.pivotsJob.centerPivot.rotation;
					position = Vector3.Lerp(position, m_recorridoDePenetrador.recorrido.currentProyectedPoint, Time.deltaTime * 3f);
					rotation = Quaternion.Slerp(rotation, Quaternion.LookRotation(m_recorridoDePenetrador.recorrido.currentTangent, m_recorridoDePenetrador.recorrido.currentCrossTangent), Time.deltaTime * 3f);
					m_jobHandData.pivotsJob.centerPivot.SetPositionAndRotation(position, rotation);
					Vector3 position2 = m_jobHandData.pivotsGrab.centerPivot.position;
					Quaternion rotation2 = m_jobHandData.pivotsGrab.centerPivot.rotation;
					position2 = Vector3.Lerp(position2, m_recorridoDePenetrador.recorrido.currentProyectedPoint, Time.deltaTime * 3f);
					rotation2 = Quaternion.Slerp(rotation2, Quaternion.LookRotation(m_recorridoDePenetrador.recorrido.currentTangent, m_recorridoDePenetrador.recorrido.currentCrossTangent), Time.deltaTime * 3f);
					m_jobHandData.pivotsGrab.centerPivot.SetPositionAndRotation(position2, rotation2);
					GrabHandPoseToJobPose();
					break;
				}
				case HandJobEstado.esperandoEjecutarJob:
					m_puedeCrearPenetrationJoints = true;
					m_puedeCrearMuscleJoints = true;
					if (m_recorridoDePenetrador.recorrido.recorriendo)
					{
						m_recorridoDePenetrador.recorrido.PauseRecorrido();
					}
					else
					{
						m_recorridoDePenetrador.recorrido.UpdateTo(1f, updateTargetTransform: false);
					}
					SetPivotCenterToRecorrido(m_jobHandData.pivotsJob, 1f, updateRecorrido: false);
					SetPivotCenterToRecorrido(m_jobHandData.pivotsGrab, 1f, updateRecorrido: false);
					m_jobHandData.jobInter.Ejecutar(base.prioridad, base.duracion, base.priConfig, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
					EjecutarLock();
					GrabHandPoseToJobPose();
					break;
				case HandJobEstado.esperandoPivotsAFinalPositions:
				{
					m_puedeCrearPenetrationJoints = true;
					m_puedeCrearMuscleJoints = true;
					m_recorridoDePenetrador.recorrido.UpdateTo(m_recorridoDePenetrador.recorrido.currentRecorridoWeigth, updateTargetTransform: false);
					Vector3 position3 = m_jobHandData.pivotsJob.centerPivot.position;
					Quaternion rotation3 = m_jobHandData.pivotsJob.centerPivot.rotation;
					position3 = Vector3.Lerp(position3, m_recorridoDePenetrador.recorrido.currentProyectedPoint, Time.deltaTime * 3f);
					rotation3 = Quaternion.Slerp(rotation3, Quaternion.LookRotation(m_recorridoDePenetrador.recorrido.currentTangent, m_recorridoDePenetrador.recorrido.currentCrossTangent), Time.deltaTime * 3f);
					m_jobHandData.pivotsJob.centerPivot.SetPositionAndRotation(position3, rotation3);
					Vector3 position4 = m_jobHandData.pivotsGrab.centerPivot.position;
					Quaternion rotation4 = m_jobHandData.pivotsGrab.centerPivot.rotation;
					m_recorridoDePenetrador.recorrido.Evaluate(0f, out var position5, out var rotation5);
					position4 = Vector3.Lerp(position4, position5, Time.deltaTime * 3f);
					rotation4 = Quaternion.Slerp(rotation4, rotation5, Time.deltaTime * 3f);
					m_jobHandData.pivotsGrab.centerPivot.SetPositionAndRotation(position4, rotation4);
					break;
				}
				case HandJobEstado.esperandoStartRecorrido:
					m_puedeCrearPenetrationJoints = true;
					m_puedeCrearMuscleJoints = true;
					m_recorridoDePenetrador.recorrido.UpdateTo(m_recorridoDePenetrador.recorrido.currentRecorridoWeigth, updateTargetTransform: true);
					m_recorridoDePenetrador.recorrido.StartRecorrido();
					SetPivotCenterToRecorrido(m_jobHandData.pivotsGrab, 0f, updateRecorrido: false);
					break;
				case HandJobEstado.enJob:
					m_puedeCrearPenetrationJoints = true;
					m_puedeCrearMuscleJoints = true;
					if (!m_recorridoDePenetrador.recorrido.recorriendo || m_recorridoDePenetrador.recorrido.paused)
					{
						m_recorridoDePenetrador.recorrido.StartRecorrido();
					}
					SetPivotCenterToRecorrido(m_jobHandData.pivotsGrab, 0f, updateRecorrido: false);
					EjecutarLock();
					break;
				default:
					throw new ArgumentOutOfRangeException(estado.ToString());
				case HandJobEstado.None:
					break;
				}
			}

			private void EjecutarLock()
			{
				if (!m_jobHandData.lockInter.ejecutandose && !m_jobHandData.lockInter.EsperandoEjecutarse())
				{
					m_jobHandData.lockInter.Ejecutar(base.prioridad, base.duracion, base.priConfig, 0.25f, 0.25f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
				}
			}

			private HandJobEstado GetHandJobEstado(HandJobController dataUpdate)
			{
				if (m_usaRest && !m_restHandData.restInter.ejecutandose && !m_restHandData.restInter.EsperandoEjecutarse())
				{
					return HandJobEstado.esperandoApoyo;
				}
				if (m_usaRest && m_restHandData.restInter.currentEstado.EstadosTimerWeigthPromedio() < 0.666f)
				{
					return HandJobEstado.esperandoApoyo;
				}
				if (!m_jobHandData.grabInter.ejecutandose && !m_jobHandData.grabInter.EsperandoEjecutarse())
				{
					return HandJobEstado.esperandoEjecutarGrab;
				}
				if (!m_jobHandData.grabInter.currentEstado.EstadosTimerWeigthPromedio().AlmostEqualV2(1f))
				{
					return HandJobEstado.esperandoInterMax;
				}
				if (!m_jobHandData.picker.tomando)
				{
					return HandJobEstado.esperandoCerrarMano;
				}
				if ((m_lastHandJobEstado == HandJobEstado.esperandoCerrarMano || m_lastHandJobEstado == HandJobEstado.esperandoPivotsAEndRecorrido) && !m_recorridoDePenetrador.recorrido.recorriendo && !m_recorridoDePenetrador.recorrido.paused)
				{
					m_recorridoDePenetrador.recorrido.Evaluate(1f, out var position, out var rotation);
					if (Vector3.Distance(position, m_jobHandData.pivotsGrab.centerPivot.position) > 0.003f || Quaternion.Angle(rotation, m_jobHandData.pivotsGrab.centerPivot.rotation) > 1f)
					{
						return HandJobEstado.esperandoPivotsAEndRecorrido;
					}
					if (Vector3.Distance(position, m_jobHandData.pivotsJob.centerPivot.position) > 0.003f || Quaternion.Angle(rotation, m_jobHandData.pivotsJob.centerPivot.rotation) > 1f)
					{
						return HandJobEstado.esperandoPivotsAEndRecorrido;
					}
				}
				if (!m_jobHandData.jobInter.ejecutandose && !m_jobHandData.jobInter.EsperandoEjecutarse())
				{
					return HandJobEstado.esperandoEjecutarJob;
				}
				if (Vector3.Distance(m_recorridoDePenetrador.recorrido.currentProyectedPoint, m_jobHandData.pivotsJob.centerPivot.position) > 0.003f || Quaternion.Angle(Quaternion.LookRotation(m_recorridoDePenetrador.recorrido.currentTangent, m_recorridoDePenetrador.recorrido.currentCrossTangent), m_jobHandData.pivotsJob.centerPivot.rotation) > 1f)
				{
					return HandJobEstado.esperandoPivotsAFinalPositions;
				}
				m_recorridoDePenetrador.recorrido.Evaluate(0f, out var position2, out var rotation2);
				if (Vector3.Distance(position2, m_jobHandData.pivotsGrab.centerPivot.position) > 0.01f || Quaternion.Angle(rotation2, m_jobHandData.pivotsGrab.centerPivot.rotation) > 5f)
				{
					return HandJobEstado.esperandoPivotsAFinalPositions;
				}
				if (!m_recorridoDePenetrador.recorrido.recorriendo)
				{
					return HandJobEstado.esperandoStartRecorrido;
				}
				return HandJobEstado.enJob;
			}

			private void UpdateOxigeno(HandJobController dataUpdate)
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
				m_demandaDeOxigeno.valor.valor = MathfExtension.LerpConMedio(1f, 12f, 48f, t);
			}

			private void UpdateRecorridoVelocidadMod(HandJobController dataUpdate)
			{
				float value = Mathf.InverseLerp(m_recorridoDePenetrador.recorrido.minWeigth, m_recorridoDePenetrador.recorrido.maxWeigth, m_recorridoDePenetrador.recorrido.currentRecorridoWeigth);
				float t = Mathf.InverseLerp(recorridoW_ToStartSlowDownTop, 1f, value).InPow(velocityInPower);
				float t2 = Mathf.InverseLerp(recorridoW_ToStartSlowDownBottom, 0f, value).InPow(velocityInPower);
				float num = Mathf.Lerp(1f, minVelocityMod, t);
				float num2 = Mathf.Lerp(1f, minVelocityMod, t2);
				float num3 = Mathf.InverseLerp(m_recorridoDePenetrador.recorrido.minWeigth, m_recorridoDePenetrador.recorrido.maxWeigth, m_recorridoDePenetrador.recorrido.recorridoWeigthTarget);
				float num4 = ((num3 >= 1f) ? 0.9f : ((num3 <= 0f) ? 1.1f : 1f));
				m_velocidadModSegunRecorridoW = num * num2 * num4;
			}

			private void UpdateHandHole(HandJobController dataUpdate)
			{
				Vector3 localPosition = m_jobHandData.pivotsJob.handInteractionTarget.InverseTransformPoint(m_jobHandData.pivotsJob.centerPivot.position);
				m_handHole.localPosition = localPosition;
				m_handHole.rotation = m_jobHandData.pivotsJob.centerPivot.rotation;
			}

			private static Vector3 GetScapeDir(Vector3 localMaxDeseoDirection)
			{
				return ((localMaxDeseoDirection.x > 0f) ? ((!(localMaxDeseoDirection.y > 0f)) ? new Vector3(-0.4f, 0.2f, 1f) : new Vector3(-0.4f, -0.2f, 1f)) : ((!(localMaxDeseoDirection.y > 0f)) ? new Vector3(0.4f, 0.2f, 1f) : new Vector3(0.4f, -0.2f, 1f))).normalized;
			}

			private void UpdateHandJobDirectionLabios(HandJobController dataUpdate)
			{
				Transform transform = m_recorridoDePenetrador.transform;
				float labiosModBySexThresholds = dataUpdate.m_Deseos.valores.labiosModBySexThresholds;
				labiosModBySexThresholds = MathfExtension.InverseLerpConMedio(-1f, 0.333f, 1f, labiosModBySexThresholds);
				Vector3 position = transform.position;
				Vector3 vector = (dataUpdate.m_AnimatorCharacter.bones.eyeL.posicionFinal + dataUpdate.m_AnimatorCharacter.bones.eyeR.posicionFinal) / 2f;
				vector = (vector + dataUpdate.m_AnimatorCharacter.bones.bocaEntrada.posicionFinal) / 2f;
				Vector3 vector2 = transform.InverseTransformDirection((vector - position).normalized);
				Vector3 normalized = MathfExtension.LerpConMedio(GetScapeDir(vector2), Vector3.forward, vector2, labiosModBySexThresholds).normalized;
				normalized = Math3dTvalle.ProjectPointInsideCone(Vector3.forward, Vector3.zero, 33f, 1f, normalized).normalized;
				m_recorridoDePenetrador.localForward = normalized;
			}

			private void UpdateHandJobDirectionAll(HandJobController dataUpdate)
			{
				Transform transform = m_recorridoDePenetrador.transform;
				float labiosModBySexThresholds = dataUpdate.m_Deseos.valores.labiosModBySexThresholds;
				float senosModBySexThresholds = dataUpdate.m_Deseos.valores.senosModBySexThresholds;
				float traseroModBySexThresholds = dataUpdate.m_Deseos.valores.traseroModBySexThresholds;
				float entrepiernaModBySexThresholds = dataUpdate.m_Deseos.valores.entrepiernaModBySexThresholds;
				labiosModBySexThresholds = MathfExtension.InverseLerpConMedio(-1f, 0.333f, 1f, labiosModBySexThresholds);
				senosModBySexThresholds = MathfExtension.InverseLerpConMedio(-1f, 0.333f, 1f, senosModBySexThresholds);
				traseroModBySexThresholds = MathfExtension.InverseLerpConMedio(-1f, 0.333f, 1f, traseroModBySexThresholds);
				entrepiernaModBySexThresholds = MathfExtension.InverseLerpConMedio(-1f, 0.333f, 1f, entrepiernaModBySexThresholds);
				Vector3 position = transform.position;
				Vector3 vector = transform.InverseTransformDirection((dataUpdate.m_AnimatorCharacter.bones.bocaEntrada.posicionFinal - position).normalized);
				Vector3 vector2 = transform.InverseTransformDirection((dataUpdate.m_AnimatorCharacter.bones.chest.posicionFinal - position).normalized);
				Vector3 vector3 = transform.InverseTransformDirection((dataUpdate.m_AnimatorCharacter.bones.hips.posicionFinal - position).normalized);
				Vector3 scapeDir = GetScapeDir(vector);
				Vector3 scapeDir2 = GetScapeDir(vector2);
				Vector3 scapeDir3 = GetScapeDir(vector3);
				Vector3 vector4 = MathfExtension.LerpConMedio(scapeDir, Vector3.forward, vector, labiosModBySexThresholds);
				Vector3 vector5 = MathfExtension.LerpConMedio(scapeDir2, Vector3.forward, vector2, senosModBySexThresholds);
				Vector3 vector6 = MathfExtension.LerpConMedio(scapeDir3, Vector3.forward, vector3, entrepiernaModBySexThresholds);
				Vector3 vector7 = MathfExtension.LerpConMedio(scapeDir3, Vector3.forward, vector3, traseroModBySexThresholds);
				Vector3 normalized = (vector4 + vector5 + vector6 + vector7).normalized;
				normalized = Math3dTvalle.ProjectPointInsideCone(Vector3.forward, Vector3.zero, 33f, 1f, normalized).normalized;
				m_recorridoDePenetrador.localForward = normalized;
			}

			private void UpdateElasticity()
			{
				if (updateElasticity)
				{
					float worldScaleIgnorandoEreccion = m_recorridoDePenetrador.penetrador.worldScaleIgnorandoEreccion;
					float x = m_recorridoDePenetrador.penetrador.currentRealErectionValue / 100f;
					float num = MathfExtension.InverseLerpConMedio(3f, 0.75f, 0.3333f, worldScaleIgnorandoEreccion);
					float zDriveDamperToSpring = Mathf.Lerp(MathfExtension.LerpConMedio(minPhysicsElasticity, 3f, maxPhysicsElasticity, num.InPow(2f)), physicsElasticityOnMaxErection, x.InPow(2f));
					float ignorarEreccionWeigth = Mathf.Lerp(minRecorridoElasticity, maxRecorridoElasticity, num);
					m_GenericPenetrationJointCreator.configuracionV2.zDriveDamperToSpring = zDriveDamperToSpring;
					m_recorridoDePenetrador.ignorarEreccionWeigth = ignorarEreccionWeigth;
				}
			}

			private static void UpdateSurfacePivot(SurfaceAndCenterPivotDeInteraction pivots, ICharacter femChar, Penetrador dick, float femCharHandScale)
			{
				pivots.centerPivot.localScale = Vector3.one * femCharHandScale;
				float z = dick.worldMaxWidth * 0.5f / femCharHandScale;
				pivots.surfacePivot.localPosition = new Vector3(0f, 0f, z);
			}

			private static void UpdateSurfacePivotAndTwistFromMaster(SurfaceAndCenterPivotDeInteraction slave, SurfaceAndCenterPivotDeInteraction master)
			{
				slave.centerPivot.localScale = master.centerPivot.localScale;
				slave.interactionTargetPivot.localRotation = master.interactionTargetPivot.localRotation;
				slave.surfacePivot.localPosition = master.surfacePivot.localPosition;
			}

			private void UpdateMinWDeRecorrido(ICharacter femChar, Penetrador dick, float femCharHandScale)
			{
				float num = femChar.defaultHandWidth * femCharHandScale;
				float worldLargo = dick.worldLengthFromUnderSkin - dick.worldLength + num * 0.8f;
				float worldWeight = m_recorridoDePenetrador.recorrido.curvas.GetWorldWeight(worldLargo);
				m_recorridoDePenetrador.recorrido.minWeigth = Mathf.Clamp(worldWeight, 0f, 0.9f);
				float largo = m_recorridoDePenetrador.recorrido.curvas.largo;
				float a = largo * 0.2f;
				float b = num * 1.5f;
				float num2 = Mathf.Min(a, b);
				float worldWeight2 = m_recorridoDePenetrador.recorrido.curvas.GetWorldWeight(largo - num2);
				float t = Mathf.InverseLerp(0.5f, velocidadParaMinRecorrido, velocidad);
				float b2 = Mathf.Lerp(m_recorridoDePenetrador.recorrido.minWeigth, worldWeight2, t);
				m_recorridoDePenetrador.recorrido.minWeigth = Mathf.Max(m_recorridoDePenetrador.recorrido.minWeigth, b2);
				m_recorridoDePenetrador.recorrido.minWeigth = Mathf.Clamp(m_recorridoDePenetrador.recorrido.minWeigth, 0f, 0.99f);
			}

			private void SetPivotCenterToCurrentTip(SurfaceAndCenterPivotDeInteraction pivots)
			{
				Transform tipPhysics = m_recorridoDePenetrador.penetrador.tipPhysics;
				pivots.centerPivot.SetPositionAndRotation(tipPhysics.position, tipPhysics.rotation);
			}

			private void SetPivotCenterToRecorrido(SurfaceAndCenterPivotDeInteraction pivots, float w, bool updateRecorrido)
			{
				if (updateRecorrido)
				{
					m_recorridoDePenetrador.recorrido.UpdateTo(w, updateTargetTransform: false);
					pivots.centerPivot.SetPositionAndRotation(m_recorridoDePenetrador.recorrido.currentProyectedPoint, Quaternion.LookRotation(m_recorridoDePenetrador.recorrido.currentTangent, m_recorridoDePenetrador.recorrido.currentCrossTangent));
				}
				else
				{
					m_recorridoDePenetrador.recorrido.Evaluate(w, out var position, out var rotation);
					pivots.centerPivot.SetPositionAndRotation(position, rotation);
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

			private void IgnoreHandToDickCollisions(HitSkin handHitSkin, bool ignore)
			{
				List<Collider> skinColliders = handHitSkin.skinColliders;
				for (int i = 0; i < m_recorridoDePenetrador.penetrador.partesEnOrden.Count; i++)
				{
					PenisPart penisPart = m_recorridoDePenetrador.penetrador.partesEnOrden[i];
					CapsuleCollider capsuleCollider = penisPart?.mainCollider?.mainCollider;
					CapsuleCollider capsuleCollider2 = penisPart?.complementoCollider?.mainCollider;
					if (capsuleCollider2 == null && capsuleCollider == null)
					{
						continue;
					}
					for (int j = 0; j < skinColliders.Count; j++)
					{
						Collider collider = skinColliders[j];
						if (!(collider == null))
						{
							if (capsuleCollider != null)
							{
								Physics.IgnoreCollision(capsuleCollider, collider, ignore);
							}
							if (capsuleCollider2 != null)
							{
								Physics.IgnoreCollision(capsuleCollider2, collider, ignore);
							}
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

			private ApoyoEstado GetApoyoEstado(HandJobController dataUpdate)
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
		public class JobHandData : HandData
		{
			public Interaccion grabInter;

			public Interaccion jobInter;

			public Interaccion lockInter;

			public SurfaceAndCenterPivotDeInteraction pivotsGrab;

			public SurfaceAndCenterPivotDeInteraction pivotsJob;

			public bool IgualA(JobHandData other)
			{
				if (!IgualA((HandData)other))
				{
					return false;
				}
				if (grabInter == other?.grabInter && jobInter == other?.jobInter && lockInter == other?.lockInter && pivotsGrab == other?.pivotsGrab)
				{
					return pivotsJob == other?.pivotsJob;
				}
				return false;
			}

			public override void CheckAndThorw()
			{
				base.CheckAndThorw();
				if (pivotsGrab == null)
				{
					throw new ArgumentNullException("PivotsGrab", "PivotsGrab null reference.");
				}
				if (pivotsJob == null)
				{
					throw new ArgumentNullException("PivotsJob", "PivotsJob null reference.");
				}
				if (grabInter == null)
				{
					throw new ArgumentNullException("grabInter", "grabInter null reference.");
				}
				if (jobInter == null)
				{
					throw new ArgumentNullException("JobInter", "JobInter null reference.");
				}
				if (lockInter == null)
				{
					throw new ArgumentNullException("lockInter", "lockInter null reference.");
				}
				pivotsGrab.CheckAndThorw();
				pivotsJob.CheckAndThorw();
				InteractionTarget component = pivotsJob.handInteractionTarget.GetComponent<InteractionTarget>();
				if (component.twistWeight > 0f || component.swingWeight > 0f)
				{
					Debug.LogError("la mano job NO deberia tener mas aniomaciones, solo bajar y subir");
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

		public const string handJobGrabInterLId = "tvalle.inter.HandJobGrabInMaleL";

		public const string handJobGrabInterRId = "tvalle.inter.HandJobGrabInMaleR";

		public const string handJobInterLId = "tvalle.inter.HandJobInMaleL";

		public const string handJobInterRId = "tvalle.inter.HandJobInMaleR";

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

		public event OnUpdateHandJobOrdenHandler onJobHandlerUpdate;

		private void onUpdateHandJobOrdenHandler(Vector3 velocidadPhyscis, Vector3 recorridoPosition, Quaternion recoridoRotation, float recorridoVelocidad, float recorridoWeigth, bool comenzando, bool terminando, bool terminada, ICharacter por, HitSkin porHand, ICharacter to, Penetrador toPenetrator)
		{
			this.onJobHandlerUpdate?.Invoke(velocidadPhyscis, recorridoPosition, recoridoRotation, recorridoVelocidad, recorridoWeigth, comenzando, terminando, terminada, por, porHand, to, toPenetrator);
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

		public bool DoToConApoyoAutomatico(MaleChar todo, Side handJobSide, float velocidad, float slowDownVelocity, float duracion, int prioridad, ControllerPrioridadConfig priConfig)
		{
			Quaternion armatureOrientationOffSet = todo.armatureOrientationOffSet;
			RecorridoDeMassgeOnMaleBody componentEnRoot = todo.GetComponentEnRoot<RecorridoDeMassgeOnMaleBody>();
			float estatura = m_AnimatorCharacter.estatura;
			Side side;
			Vector3 posicionFinal;
			Quaternion quaternion;
			switch (handJobSide)
			{
			case Side.L:
			{
				side = handJobSide;
				DatosDeHumanBone shoulderR = m_AnimatorCharacter.bones.shoulderR;
				posicionFinal = shoulderR.posicionFinal;
				quaternion = shoulderR.rotacionFinal * shoulderR.offSetToForward;
				break;
			}
			case Side.R:
			{
				side = handJobSide;
				DatosDeHumanBone shoulderL = m_AnimatorCharacter.bones.shoulderL;
				posicionFinal = shoulderL.posicionFinal;
				quaternion = shoulderL.rotacionFinal * shoulderL.offSetToForward;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(handJobSide.ToString());
			}
			PuntoDeApoyoSobreMaleBody? puntoDeApoyoSobreMaleBody = null;
			float num = float.MinValue;
			foreach (PuntoDeApoyoSobreMaleBody item in typeof(PuntoDeApoyoSobreMaleBody).GetEnumValoresLimpiosObject())
			{
				Transform apoyo = componentEnRoot.GetApoyo(item, side);
				float value = Vector3.Angle(apoyo.rotation * armatureOrientationOffSet * -Vector3.forward, quaternion * Vector3.forward);
				float value2 = Vector3.Distance(posicionFinal, apoyo.position);
				float num2 = Mathf.InverseLerp(180f, 0f, value).InPow(3f);
				float num3 = Mathf.InverseLerp(estatura, 0f, value2).InPow(3f);
				float num4 = num2 * num3;
				if (num4 > num)
				{
					puntoDeApoyoSobreMaleBody = item;
					num = num4;
				}
			}
			return DoTo(todo, handJobSide, (num > 0f) ? puntoDeApoyoSobreMaleBody : ((PuntoDeApoyoSobreMaleBody?)null), velocidad, slowDownVelocity, duracion, prioridad, priConfig);
		}

		public bool DoTo(MaleChar todo, Side handJobSide, PuntoDeApoyoSobreMaleBody? apoyo, float velocidad, float slowDownVelocity, float duracion, int prioridad, ControllerPrioridadConfig priConfig)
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
			JobHandData jobHandData = new JobHandData();
			RestHandData restHandData = new RestHandData();
			restHandData.apoyo = (apoyo.HasValue ? apoyo.Value : PuntoDeApoyoSobreMaleBody.None);
			restHandData.skeletonOffsetRotation = todo.armatureOrientationOffSet;
			int tipoId;
			string text;
			string text2;
			InteraccionSegundariaName segundaria;
			Side side;
			InteraccionSegundariaName segundaria2;
			switch (handJobSide)
			{
			case Side.L:
				tipoId = 0;
				text = "tvalle.inter.HandJobGrabInMaleL";
				text2 = "tvalle.inter.HandJobInMaleL";
				segundaria = InteraccionSegundariaName.apoyarHandR;
				side = handJobSide;
				segundaria2 = InteraccionSegundariaName.lockBodyButHandL;
				jobHandData.picker = m_HandPickController.l;
				jobHandData.muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftHand);
				jobHandData.foreArmMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftLowerArm);
				jobHandData.armMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftUpperArm);
				jobHandData.hitSkin = m_FemaleSkins.hitSkins.partes.manos.l;
				restHandData.picker = m_HandPickController.r;
				restHandData.muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightHand);
				restHandData.foreArmMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightLowerArm);
				restHandData.armMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightUpperArm);
				restHandData.hitSkin = m_FemaleSkins.hitSkins.partes.manos.r;
				break;
			case Side.R:
				tipoId = 1;
				text = "tvalle.inter.HandJobGrabInMaleR";
				text2 = "tvalle.inter.HandJobInMaleR";
				segundaria = InteraccionSegundariaName.apoyarHandL;
				side = handJobSide;
				segundaria2 = InteraccionSegundariaName.lockBodyButHandR;
				jobHandData.picker = m_HandPickController.r;
				jobHandData.muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightHand);
				jobHandData.foreArmMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightLowerArm);
				jobHandData.armMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightUpperArm);
				jobHandData.hitSkin = m_FemaleSkins.hitSkins.partes.manos.r;
				restHandData.picker = m_HandPickController.l;
				restHandData.muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftHand);
				restHandData.foreArmMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftLowerArm);
				restHandData.armMuscle = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftUpperArm);
				restHandData.hitSkin = m_FemaleSkins.hitSkins.partes.manos.l;
				break;
			default:
				throw new ArgumentOutOfRangeException(handJobSide.ToString());
			}
			RecorridoDeLinearesOnMaleBody componentInChildren = todo.GetComponentInChildren<RecorridoDeLinearesOnMaleBody>();
			if (componentInChildren == null)
			{
				Debug.LogError("no se encontro recorridos en personaje " + todo.nombreCompleto, this);
				return false;
			}
			RecorridoDeMassgeOnMaleBody componentInChildren2 = todo.GetComponentInChildren<RecorridoDeMassgeOnMaleBody>();
			if (componentInChildren2 == null)
			{
				Debug.LogError("no se encontro recorridos en personaje " + todo.nombreCompleto, this);
				return false;
			}
			RecorridoLinearDePenetradorVirtual recorridoLinearDePenetradorVirtual = componentInChildren.peneVirtual?.GetComponent<RecorridoLinearDePenetradorVirtual>();
			if (recorridoLinearDePenetradorVirtual == null)
			{
				Debug.LogError("no se encontro recorrido virtual en personaje " + todo.nombreCompleto, this);
				return false;
			}
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = m_interacciones.Obtener(text.GetHashCode());
			if (interaccionDeCharacterFemenino?.instancia == null)
			{
				Debug.LogError("Personaje: " + m_interacciones.character.nombreCompleto + " no tiene interaccion " + text + " de id " + text.GetHashCode(), this);
				return false;
			}
			jobHandData.grabInter = interaccionDeCharacterFemenino.instancia;
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino2 = m_interacciones.Obtener(text2.GetHashCode());
			if (interaccionDeCharacterFemenino2?.instancia == null)
			{
				Debug.LogError("Personaje: " + m_interacciones.character.nombreCompleto + " no tiene interaccion " + text2 + " de id " + text2.GetHashCode(), this);
				return false;
			}
			jobHandData.jobInter = interaccionDeCharacterFemenino2.instancia;
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino3 = m_interacciones.Obtener(segundaria2.GetInteractionID());
			if (interaccionDeCharacterFemenino3?.instancia == null)
			{
				Debug.LogError("Personaje: " + m_interacciones.character.nombreCompleto + " no tiene interaccion " + segundaria2.ToString() + " de id " + segundaria2.GetInteractionID(), this);
				return false;
			}
			jobHandData.lockInter = interaccionDeCharacterFemenino3.instancia;
			jobHandData.pivotsGrab = jobHandData.grabInter.GetComponentInChildren<SurfaceAndCenterPivotDeInteraction>();
			if (jobHandData.pivotsGrab == null)
			{
				Debug.LogError("no se encontro pivots en interaccion grab: " + text, this);
				return false;
			}
			jobHandData.pivotsJob = jobHandData.jobInter.GetComponentInChildren<SurfaceAndCenterPivotDeInteraction>();
			if (jobHandData.pivotsJob == null)
			{
				Debug.LogError("no se encontro pivots en interaccion grab: " + text2, this);
				return false;
			}
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino4 = m_interacciones.Obtener(segundaria.GetInteractionID());
			if (interaccionDeCharacterFemenino4?.instancia == null)
			{
				Debug.LogError("Personaje: " + m_interacciones.character.nombreCompleto + " no tiene interaccion " + segundaria.ToString() + " de id " + segundaria.GetInteractionID(), this);
				return false;
			}
			restHandData.restInter = interaccionDeCharacterFemenino4.instancia;
			restHandData.restPivot = restHandData.restInter.GetComponentInChildren<SurfacePivotDeInteraction>();
			if (restHandData.restPivot == null)
			{
				Debug.LogError("no se encontro pivots en interaccion grab: " + segundaria, this);
				return false;
			}
			if (restHandData.apoyo != PuntoDeApoyoSobreMaleBody.None)
			{
				restHandData.guiaApoyo = componentInChildren2.GetApoyo(restHandData.apoyo, side);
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
			if (PuedeAcumularseORevivir(ordenOcupandoSlot, out var ordenAReusar, priConfig, tipoId, out var tipoDeReUsoDeOrden) && ordenAReusar.recorridoDePenetrador == recorridoLinearDePenetradorVirtual && ordenAReusar.jobHandData.IgualA(jobHandData) && (ordenAReusar.restHandData == null || ordenAReusar.restHandData.IgualA(restHandData)))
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
			Orden o = new Orden(componentEnRoot, componentEnRoot2, jobHandData, (restHandData.apoyo == PuntoDeApoyoSobreMaleBody.None) ? null : restHandData, recorridoLinearDePenetradorVirtual, m_onJobHandlerUpdateProxy, velocidad, slowDownVelocity, tipoId, prioridad, duracion, priConfig);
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

		protected override HandJobController ObtenerUpdateData()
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
			DoToConApoyoAutomatico(CurrentMainCharacter<CurrentMainChar, MainChar>.current.character as MaleChar, Side.R, 1f, 0f, -1f, 0, ControllerPrioridadConfig.prioridad);
		}
	}
}
