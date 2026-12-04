using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.IK;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.SexoAt
{
	public sealed class OralAtController : ControllerColaDePrioridadBase<OralAtController.Estado, OralAtController.Orden, OralAtController.Cola, OralAtController, int>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public Transform directionTarget;

			public Vector3 directionTargetLocalOffset;

			public Transform positionTarget;

			public Vector3 positionTargetLocalOffset;

			public float positionTargetMaxDistance;

			public bool doSmoothTarget;

			public float smoothDirectionVelocityMod;

			public float smoothPositionVelocityMod;

			public float weigth;

			public LookAtControllerV2.LookAtType evade;

			public float proyeccion;

			public Vector3 anglesOffset;

			public Func<Orden, bool> esValidoMirarHacia;

			public bool usarJoint = true;

			[ReadOnlyUI]
			[SerializeField]
			private ConfigurableJoint m_MuscleToAnimJoint;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_terminando;

			[SerializeField]
			private float m_JointForceNoPenetrated = 750000f;

			[SerializeField]
			private float m_JointAngularForceNoPenetrated = 15000f;

			[SerializeField]
			private float m_JointForcePenetrated = 75000f;

			[SerializeField]
			private float m_JointAngularForcePenetrated = 1500f;

			private float m_currentForceVelocity;

			private float m_currentAngularForceVelocity;

			public Orden(Func<Orden, bool> EsValidoMirarHacia, Transform directionTarget, Vector3 directionTargetLocalOffset, Transform positionTarget, Vector3 positionTargetLocalOffset, float positionTargetDistance, float weigth, float proyeccion, Vector3 AnglesOffset, LookAtControllerV2.LookAtType evade, bool doSmoothTarget, float smoothDirectionVelocityMod, float smoothPositionVelocityMod, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (directionTarget == null)
				{
					throw new ArgumentNullException("targetHead", "targetHead null reference.");
				}
				this.directionTarget = directionTarget;
				this.directionTargetLocalOffset = directionTargetLocalOffset;
				this.positionTarget = positionTarget;
				this.positionTargetLocalOffset = positionTargetLocalOffset;
				positionTargetMaxDistance = positionTargetDistance;
				esValidoMirarHacia = EsValidoMirarHacia;
				this.evade = evade;
				this.weigth = Mathf.Clamp01(weigth);
				this.doSmoothTarget = doSmoothTarget;
				this.smoothDirectionVelocityMod = smoothDirectionVelocityMod;
				this.smoothPositionVelocityMod = smoothPositionVelocityMod;
				this.proyeccion = proyeccion;
				anglesOffset = AnglesOffset;
			}

			protected override void OnDetenidaPorUsuario(OralAtController dataUpdate)
			{
			}

			protected override bool OnTerminando(OralAtController dataUpdate, bool primerUpdate, Orden esperandoDetencion)
			{
				m_terminando = true;
				dataUpdate.m_IOralAt.weight = 0f;
				dataUpdate.m_IOralAt.proyeccionWeight = 0.5f;
				dataUpdate.m_IOralAt.anglesOffset = Vector3.zero;
				dataUpdate.m_effector.velocity = dataUpdate.velocidadDeEffector;
				dataUpdate.m_effector.rightShoulderOffset = (dataUpdate.m_effector.leftShoulderOffset = Vector3.zero);
				if ((m_MuscleToAnimJoint == null || (m_MuscleToAnimJoint.xDrive.positionSpring == 0f && m_MuscleToAnimJoint.angularXDrive.positionSpring == 0f)) && dataUpdate.m_IOralAt.ikWeight == 0f && dataUpdate.m_effector.currentRightShoulderOffset == Vector3.zero)
				{
					return dataUpdate.m_effector.currentLeftShoulderOffset == Vector3.zero;
				}
				return false;
			}

			protected override void OnTerminada(OralAtController dataUpdate, bool abruptamente)
			{
				dataUpdate.onOralAtIKUpdated -= DataUpdate_onOralAtIKUpdated;
				if (m_MuscleToAnimJoint != null)
				{
					UnityEngine.Object.Destroy(m_MuscleToAnimJoint.gameObject);
					m_MuscleToAnimJoint = null;
				}
				dataUpdate.m_IOralAt.weight = 0f;
				dataUpdate.m_IOralAt.doSmoothTarget = true;
				dataUpdate.m_IOralAt.smoothTargetVelocityMod = 1f;
				dataUpdate.m_IOralAt.proyeccionWeight = 0.5f;
				dataUpdate.m_IOralAt.anglesOffset = Vector3.zero;
				dataUpdate.m_effector.velocity = dataUpdate.velocidadDeEffector;
				dataUpdate.m_effector.rightShoulderOffset = (dataUpdate.m_effector.leftShoulderOffset = Vector3.zero);
			}

			public override bool Termino()
			{
				if (!base.Termino())
				{
					return directionTarget == null;
				}
				return true;
			}

			protected override void OnStart(OralAtController dataUpdate)
			{
				dataUpdate.onOralAtIKUpdated -= DataUpdate_onOralAtIKUpdated;
				dataUpdate.onOralAtIKUpdated += DataUpdate_onOralAtIKUpdated;
			}

			private void DataUpdate_onOralAtIKUpdated(OralAtController dataUpdate)
			{
				float jointForceNoPenetrated = m_JointForceNoPenetrated;
				float jointAngularForceNoPenetrated = m_JointAngularForceNoPenetrated;
				if (usarJoint && m_MuscleToAnimJoint == null)
				{
					m_MuscleToAnimJoint = dataUpdate.m_muscle.GenerateFollowerJoint(dataUpdate.transform);
					m_MuscleToAnimJoint.UpdateDrivers(usarDamp: false, dataUpdate.m_muscle, 0f, 0f, lockIfMax: false, ref m_currentForceVelocity, jointForceNoPenetrated, jointForceNoPenetrated);
					m_MuscleToAnimJoint.UpdateAngularDrivers(usarDamp: false, dataUpdate.m_muscle, 0f, 0f, lockIfMax: false, ref m_currentAngularForceVelocity, jointAngularForceNoPenetrated, jointAngularForceNoPenetrated);
					return;
				}
				m_MuscleToAnimJoint.transform.SetPositionAndRotation(dataUpdate.m_muscle.target.position, dataUpdate.m_muscle.target.rotation);
				bool usarDamp;
				float targetJointForce;
				float targetJointAngularForce;
				if (usarJoint && !m_terminando)
				{
					if (!dataUpdate.m_IBocaHole.isPenetrated)
					{
						usarDamp = true;
						targetJointForce = m_JointForceNoPenetrated;
						targetJointAngularForce = m_JointAngularForceNoPenetrated;
					}
					else
					{
						usarDamp = false;
						targetJointForce = m_JointForcePenetrated;
						targetJointAngularForce = m_JointAngularForcePenetrated;
					}
				}
				else
				{
					targetJointForce = (targetJointAngularForce = 0f);
					usarDamp = false;
				}
				m_MuscleToAnimJoint.UpdateDrivers(usarDamp, dataUpdate.m_muscle, m_MuscleToAnimJoint.xDrive.positionSpring, Time.deltaTime, lockIfMax: false, ref m_currentForceVelocity, targetJointForce, jointForceNoPenetrated);
				m_MuscleToAnimJoint.UpdateAngularDrivers(usarDamp, dataUpdate.m_muscle, m_MuscleToAnimJoint.angularXDrive.positionSpring, Time.deltaTime, lockIfMax: false, ref m_currentAngularForceVelocity, targetJointAngularForce, jointAngularForceNoPenetrated);
			}

			protected override bool UpdateOrden(OralAtController dataUpdate, bool esPrimerUpdate)
			{
				if (Termino() || !esValidoMirarHacia(this))
				{
					return false;
				}
				m_terminando = false;
				if (!esPrimerUpdate)
				{
					DisminuirPrioridadAcumulativaDelta(0.0333f);
				}
				dataUpdate.m_IOralAt.weight = weigth;
				dataUpdate.m_IOralAt.doSmoothTarget = doSmoothTarget;
				dataUpdate.m_IOralAt.smoothTargetVelocityMod = smoothDirectionVelocityMod;
				dataUpdate.m_IOralAt.proyeccionWeight = proyeccion;
				dataUpdate.m_IOralAt.anglesOffset = anglesOffset;
				Vector3 vector = UpdateTarget(dataUpdate, directionTarget, directionTargetLocalOffset, evade);
				dataUpdate.m_IOralAt.target = vector;
				if (esPrimerUpdate && dataUpdate.m_IOralAt.ikWeight < 0.333f)
				{
					dataUpdate.m_IOralAt.SetIKTarget(vector);
				}
				dataUpdate.m_effector.velocity = dataUpdate.velocidadDeEffector * smoothPositionVelocityMod;
				if (evade == LookAtControllerV2.LookAtType.fijamente && anglesOffset == Vector3.zero && positionTarget != null)
				{
					Vector3 vector2 = dataUpdate.m_ChestPosition + dataUpdate.m_ChestBocaOffset;
					Vector3 vector3 = positionTarget.TransformPoint(positionTargetLocalOffset);
					Vector3 vec = vector3 - vector2;
					Vector3 normalized = vec.normalized;
					bool num = Vector3.Dot(dataUpdate.m_BocaPlaneNormal, normalized) <= 0f;
					Vector3 vector4 = vec.ClampMagnitudDisminutionReturn(positionTargetMaxDistance, 2f);
					vector3 = vector2 + vector4;
					Vector3 vector5 = Math3d.ProjectPointOnPlane(dataUpdate.m_BocaPlaneNormal, dataUpdate.m_BocaPlanePoint, vector3);
					if (!num)
					{
						vector3 = vector5;
					}
					else
					{
						Vector3 vector6 = vector3 - vector5;
						vector3 = vector5 + vector6 * 0.666f;
					}
					dataUpdate.m_effector.rightShoulderOffset = (dataUpdate.m_effector.leftShoulderOffset = vector3 - vector2);
				}
				else
				{
					dataUpdate.m_effector.rightShoulderOffset = (dataUpdate.m_effector.leftShoulderOffset = Vector3.zero);
				}
				return true;
			}

			private static Vector3 UpdateTarget(OralAtController dataUpdate, Transform target, Vector3 localSffset, LookAtControllerV2.LookAtType lookAtType)
			{
				Vector3 vector = target.TransformPoint(localSffset);
				if (lookAtType == LookAtControllerV2.LookAtType.fijamente)
				{
					return vector;
				}
				return dataUpdate.m_lookAtConstroller.GetEvadePosition(lookAtType, vector);
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		private IAnimatorCharacter m_char;

		private IBocaHole m_IBocaHole;

		private IOralAt m_IOralAt;

		private LookAtControllerV2 m_lookAtConstroller;

		[ReadOnlyUI]
		[SerializeField]
		private WorldEffectorOffset m_effector;

		private Vector3 m_ChestPosition;

		private Vector3 m_ChestBocaOffset;

		private Vector3 m_BocaPlaneNormal;

		private Vector3 m_BocaPlanePoint;

		public float velocidadDeEffector = 0.0333f;

		[NonSerialized]
		private Muscle m_muscle;

		private static Func<Orden, bool> m_EsValidoMirarHaciaDEFAULT = (Orden o) => true;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.afterOralAt;

		public override int cantidadMaximaEnCola => 0;

		protected override int cantidadDeEstados => 1;

		public Transform mainBone => m_IOralAt.mainBone;

		public LookAtEstadisticas estadisticasHaciaTarget => m_IOralAt.estadisticasHaciaTarget;

		private event Action<OralAtController> onOralAtIKUpdated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IOralAt = this.GetComponentEnRoot<IOralAt>();
			if (m_IOralAt == null)
			{
				throw new ArgumentNullException("m_IOralAt", "m_IOralAt null reference.");
			}
			m_lookAtConstroller = this.GetComponentEnRoot<LookAtControllerV2>();
			if (m_lookAtConstroller == null)
			{
				throw new ArgumentNullException("m_lookAtConstroller", "m_lookAtConstroller null reference.");
			}
			m_char = this.GetComponentEnRoot<IAnimatorCharacter>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
			m_muscle = this.GetComponentEnRoot<PuppetMaster>().GetMuscle(HumanBodyBones.Head);
			if (m_muscle == null)
			{
				throw new ArgumentNullException("m_muscle", "m_muscle null reference.");
			}
			m_effector = ((Behaviour)m_IOralAt).GetComponentNotNull<WorldEffectorOffset>();
			m_effector.Init(IKLayerFlag.primero, IKOrderFlag.primero, IKPassOrderFlag.ultimo);
			m_effector.modifying += M_effector_modifying;
			m_effector.usaBodyOffset = false;
			m_effector.usaLeftThighOffset = false;
			m_effector.usaRightThighOffset = false;
			m_effector.usaLeftHandOffset = false;
			m_effector.usaRightHandOffset = false;
			m_effector.usaLeftFootOffset = false;
			m_effector.usaRightFootOffset = false;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IOralAt.updating += M_IOralAt_updating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_IOralAt != null)
			{
				m_IOralAt.updating -= M_IOralAt_updating;
			}
		}

		private void M_effector_modifying(TValleOffsetModifier obj)
		{
			m_ChestPosition = m_char.bones.chest.transform.position;
			m_ChestBocaOffset = m_IBocaHole.entrada.position - m_ChestPosition;
			m_BocaPlaneNormal = m_IBocaHole.worldOutHoleDirection;
			m_BocaPlanePoint = m_IBocaHole.entrada.position;
		}

		private void M_IOralAt_updating(ISexAt obj)
		{
			ActualizarControlladorManualmente(isFixedStep: false);
		}

		public override void OnUpdateEvent2()
		{
			this.onOralAtIKUpdated?.Invoke(this);
		}

		public bool BocaHacia(Transform directionTarget, Vector3 directionTargetLocalOffset, Transform positionTarget, Vector3 positionTargetLocalOffset, float positionTargetMaxDistance, float weigth, float proyeccion, Vector3 anglesOffset, LookAtControllerV2.LookAtType evade, bool doSmoothTarget, float smoothDirectionVelocityMod, float smoothPositionVelocityMod, int prioridad, float duracion, ControllerPrioridadConfig priConfig, Func<Orden, bool> EsValidoMirarHacia = null)
		{
			if (directionTarget == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			if (OrdenAnuladaPorPrioridadBaja(priConfig, 0))
			{
				return false;
			}
			if (EstaOcupadoV2(priConfig, prioridad, 0, inclusive: false, out var ocupando, out var librePorquePrioridadEsMayor))
			{
				return false;
			}
			if (EsValidoMirarHacia == null)
			{
				EsValidoMirarHacia = m_EsValidoMirarHaciaDEFAULT;
			}
			if (PuedeAcumularseORevivir(ocupando, out var ordenAReusar, priConfig, 0, out var tipoDeReUsoDeOrden) && (doSmoothTarget || ordenAReusar.directionTarget == directionTarget) && (doSmoothTarget || ordenAReusar.evade == evade))
			{
				ordenAReusar.esValidoMirarHacia = EsValidoMirarHacia;
				ordenAReusar.SetPrioridad(prioridad);
				ordenAReusar.priConfig = priConfig;
				ordenAReusar.directionTarget = directionTarget;
				ordenAReusar.directionTargetLocalOffset = directionTargetLocalOffset;
				ordenAReusar.positionTarget = positionTarget;
				ordenAReusar.positionTargetLocalOffset = positionTargetLocalOffset;
				ordenAReusar.positionTargetMaxDistance = positionTargetMaxDistance;
				ordenAReusar.weigth = weigth;
				ordenAReusar.evade = evade;
				ordenAReusar.smoothDirectionVelocityMod = smoothDirectionVelocityMod;
				ordenAReusar.smoothPositionVelocityMod = smoothPositionVelocityMod;
				ordenAReusar.doSmoothTarget = doSmoothTarget;
				ordenAReusar.proyeccion = proyeccion;
				ordenAReusar.anglesOffset = anglesOffset;
				AcumularseORevivir(ordenAReusar, duracion, prioridad, tipoDeReUsoDeOrden);
				return true;
			}
			if (EntraraACola(ocupando, librePorquePrioridadEsMayor, priConfig) && !PuedePonerEnCola(0))
			{
				return false;
			}
			Orden o = new Orden(EsValidoMirarHacia, directionTarget, directionTargetLocalOffset, positionTarget, positionTargetLocalOffset, positionTargetMaxDistance, weigth, proyeccion, anglesOffset, evade, doSmoothTarget, smoothDirectionVelocityMod, smoothPositionVelocityMod, 0, prioridad, duracion, priConfig);
			Procesar(ocupando == null, librePorquePrioridadEsMayor, priConfig, o, priConfig == ControllerPrioridadConfig.interrumpir);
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

		protected override OralAtController ObtenerUpdateData()
		{
			return this;
		}
	}
}
