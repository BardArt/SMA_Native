using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.IK;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.SexoAt
{
	public class SexoAtController : ControllerColaDePrioridadBase<SexoAtController.Estado, SexoAtController.Orden, SexoAtController.Cola, SexoAtController, int>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public FemalePenetracionTipo tipoDeHole;

			public Transform directionTarget;

			public Vector3 directionTargetLocalOffset;

			public Transform positionTarget;

			public Vector3 positionTargetLocalOffset;

			public bool doSmoothTarget;

			public float smoothDirectionVelocityMod;

			public float smoothPositionVelocityMod;

			public float weigth;

			public LookAtControllerV2.LookAtType evade;

			public float proyeccion;

			public Vector3 anglesOffset;

			public Func<Orden, bool> esValidoMirarHacia;

			public Orden(Func<Orden, bool> EsValidoMirarHacia, Transform directionTarget, Vector3 directionTargetLocalOffset, Transform positionTarget, Vector3 positionTargetLocalOffset, FemalePenetracionTipo tipoDeHole, float weigth, float proyeccion, Vector3 AnglesOffset, LookAtControllerV2.LookAtType evade, bool doSmoothTarget, float smoothDirectionVelocityMod, float smoothPositionVelocityMod, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (directionTarget == null)
				{
					throw new ArgumentNullException("targetHead", "targetHead null reference.");
				}
				this.tipoDeHole = tipoDeHole;
				this.directionTarget = directionTarget;
				this.directionTargetLocalOffset = directionTargetLocalOffset;
				this.positionTarget = positionTarget;
				this.positionTargetLocalOffset = positionTargetLocalOffset;
				esValidoMirarHacia = EsValidoMirarHacia;
				this.evade = evade;
				this.weigth = Mathf.Clamp01(weigth);
				this.doSmoothTarget = doSmoothTarget;
				this.smoothDirectionVelocityMod = smoothDirectionVelocityMod;
				this.smoothPositionVelocityMod = smoothPositionVelocityMod;
				this.proyeccion = proyeccion;
				anglesOffset = AnglesOffset;
			}

			protected override void OnDetenidaPorUsuario(SexoAtController dataUpdate)
			{
			}

			protected override bool OnTerminando(SexoAtController dataUpdate, bool primerUpdate, Orden esperandoDetencion)
			{
				dataUpdate.m_ISexAt.weight = 0f;
				dataUpdate.m_ISexAt.proyeccionWeight = 0.5f;
				dataUpdate.m_ISexAt.anglesOffset = Vector3.zero;
				dataUpdate.m_effector.velocity = dataUpdate.velocidadDeEffector;
				dataUpdate.m_effector.rightThighOffset = (dataUpdate.m_effector.leftThighOffset = (dataUpdate.m_effector.bodyOffset = Vector3.zero));
				if (dataUpdate.m_ISexAt.ikWeight == 0f && dataUpdate.m_effector.currentRightThighOffset == Vector3.zero && dataUpdate.m_effector.currentLeftThighOffset == Vector3.zero)
				{
					return dataUpdate.m_effector.currentBodyOffset == Vector3.zero;
				}
				return false;
			}

			protected override void OnTerminada(SexoAtController dataUpdate, bool abruptamente)
			{
				dataUpdate.m_ISexAt.weight = 0f;
				dataUpdate.m_ISexAt.doSmoothTarget = true;
				dataUpdate.m_ISexAt.smoothTargetVelocityMod = 1f;
				dataUpdate.m_ISexAt.proyeccionWeight = 0.5f;
				dataUpdate.m_ISexAt.anglesOffset = Vector3.zero;
				dataUpdate.m_effector.velocity = dataUpdate.velocidadDeEffector;
				dataUpdate.m_effector.rightThighOffset = (dataUpdate.m_effector.leftThighOffset = (dataUpdate.m_effector.bodyOffset = Vector3.zero));
			}

			public override bool Termino()
			{
				if (!base.Termino())
				{
					return directionTarget == null;
				}
				return true;
			}

			protected override bool UpdateOrden(SexoAtController dataUpdate, bool esPrimerUpdate)
			{
				if (Termino() || !esValidoMirarHacia(this))
				{
					return false;
				}
				if (!esPrimerUpdate)
				{
					DisminuirPrioridadAcumulativaDelta(0.0333f);
				}
				switch (tipoDeHole)
				{
				case FemalePenetracionTipo.anus:
					dataUpdate.m_ISexAt.tipo = TipoDeSexIK.anal;
					break;
				case FemalePenetracionTipo.vag:
					dataUpdate.m_ISexAt.tipo = TipoDeSexIK.vag;
					break;
				default:
					throw new ArgumentOutOfRangeException(tipoDeHole.ToString());
				}
				dataUpdate.m_ISexAt.weight = weigth;
				dataUpdate.m_ISexAt.doSmoothTarget = doSmoothTarget;
				dataUpdate.m_ISexAt.smoothTargetVelocityMod = smoothDirectionVelocityMod;
				dataUpdate.m_ISexAt.proyeccionWeight = proyeccion;
				dataUpdate.m_ISexAt.anglesOffset = anglesOffset;
				Vector3 vector = UpdateTarget(dataUpdate, directionTarget, directionTargetLocalOffset, evade);
				dataUpdate.m_ISexAt.target = vector;
				if (esPrimerUpdate && dataUpdate.m_ISexAt.ikWeight < 0.333f)
				{
					dataUpdate.m_ISexAt.SetIKTarget(vector);
				}
				dataUpdate.M_effector_modifying(dataUpdate.m_effector);
				dataUpdate.m_effector.rightThighOffset = (dataUpdate.m_effector.leftThighOffset = (dataUpdate.m_effector.bodyOffset = Vector3.zero));
				return true;
			}

			private static Vector3 UpdateTarget(SexoAtController dataUpdate, Transform target, Vector3 localSffset, LookAtControllerV2.LookAtType lookAtType)
			{
				Vector3 vector = target.TransformPoint(localSffset);
				if (lookAtType == LookAtControllerV2.LookAtType.fijamente)
				{
					return vector;
				}
				return dataUpdate.m_lookAtConstroller.GetEvadePosition(lookAtType, vector);
			}

			protected override void OnStart(SexoAtController dataUpdate)
			{
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		private IAnimatorCharacter m_char;

		private IVagHole m_IVagHole;

		private IAnusHole m_IAnusHole;

		private IVagAnalAt m_ISexAt;

		private SexIKInitializador m_SexIKInitializador;

		private LookAtControllerV2 m_lookAtConstroller;

		public bool aplicarOffsetsDirectamente;

		[ReadOnlyUI]
		[SerializeField]
		private WorldEffectorOffset m_effector;

		private Vector3 m_ChestPosition;

		private Vector3 m_ChestVagOffset;

		private Vector3 m_ChestAnusOffset;

		private Vector3 m_VagPlaneNormal;

		private Vector3 m_VagPlanePoint;

		private Vector3 m_AnusPlaneNormal;

		private Vector3 m_AnusPlanePoint;

		public float velocidadDeEffector = 0.2f;

		private static Func<Orden, bool> m_EsValidoMirarHaciaDEFAULT = (Orden o) => true;

		public override int cantidadMaximaEnCola => 0;

		protected override int cantidadDeEstados => 1;

		public Transform mainBone => m_ISexAt.mainBone;

		public LookAtEstadisticas estadisticasHaciaTarget => m_ISexAt.estadisticasHaciaTarget;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ISexAt = this.GetComponentEnRoot<IVagAnalAt>();
			if (m_ISexAt == null)
			{
				throw new ArgumentNullException("m_IOralAt", "m_IOralAt null reference.");
			}
			m_SexIKInitializador = this.GetComponentEnRoot<SexIKInitializador>();
			if (m_SexIKInitializador == null)
			{
				throw new ArgumentNullException("m_SexIKInitializador", "m_SexIKInitializador null reference.");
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
			m_IVagHole = this.GetComponentEnRoot<IVagHole>();
			if (m_IVagHole == null)
			{
				throw new ArgumentNullException("m_IVagHole", "m_IVagHole null reference.");
			}
			m_IAnusHole = this.GetComponentEnRoot<IAnusHole>();
			if (m_IAnusHole == null)
			{
				throw new ArgumentNullException("m_AnusHole", "m_AnusHole null reference.");
			}
			m_effector = ((Behaviour)m_ISexAt).GetComponentNotNull<WorldEffectorOffset>();
			m_effector.Init(IKLayerFlag.primero, IKOrderFlag.primero, IKPassOrderFlag.ultimo);
			m_effector.usaLeftShoulderOffset = false;
			m_effector.usaRightShoulderOffset = false;
			m_effector.usaLeftHandOffset = false;
			m_effector.usaRightHandOffset = false;
			m_effector.usaLeftFootOffset = false;
			m_effector.usaRightFootOffset = false;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_ISexAt.updating += M_ISexAt_updating;
			m_ISexAt.updated += M_ISexAt_updated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_ISexAt != null)
			{
				m_ISexAt.updating -= M_ISexAt_updating;
				m_ISexAt.updated -= M_ISexAt_updated;
			}
		}

		private void M_effector_modifying(TValleOffsetModifier obj)
		{
			m_ChestPosition = m_char.bones.chest.transform.position;
			m_ChestVagOffset = m_IVagHole.entrada.position - m_ChestPosition;
			m_ChestAnusOffset = m_IAnusHole.entrada.position - m_ChestPosition;
			m_VagPlaneNormal = m_IVagHole.worldOutHoleDirection;
			m_VagPlanePoint = m_IVagHole.entrada.position;
			m_AnusPlaneNormal = m_IAnusHole.worldOutHoleDirection;
			m_AnusPlanePoint = m_IAnusHole.entrada.position;
		}

		private void M_ISexAt_updated(ISexAt obj)
		{
			if (!aplicarOffsetsDirectamente)
			{
				m_effector.rightThighOffset = m_SexIKInitializador.thingsRProxy.position - m_SexIKInitializador.thingsRReal.position;
				m_effector.leftThighOffset = m_SexIKInitializador.thingsLProxy.position - m_SexIKInitializador.thingsLReal.position;
				m_effector.bodyOffset = -(m_effector.rightThighOffset + m_effector.leftThighOffset) / 2f;
				return;
			}
			m_effector.rightThighOffset = Vector3.zero;
			m_effector.leftThighOffset = Vector3.zero;
			m_effector.bodyOffset = Vector3.zero;
			m_SexIKInitializador.hipsBone.SetPositionAndRotation(m_SexIKInitializador.hipsProxy.position, m_SexIKInitializador.hipsProxy.rotation);
			m_SexIKInitializador.spine01Bone.SetPositionAndRotation(m_SexIKInitializador.spine01Proxy.position, m_SexIKInitializador.spine01Proxy.rotation);
			m_SexIKInitializador.thingsLBone.SetPositionAndRotation(m_SexIKInitializador.thingsLProxy.position, m_SexIKInitializador.thingsLProxy.rotation);
			m_SexIKInitializador.thingsRBone.SetPositionAndRotation(m_SexIKInitializador.thingsRProxy.position, m_SexIKInitializador.thingsRProxy.rotation);
		}

		private void M_ISexAt_updating(ISexAt obj)
		{
			ActualizarControlladorManualmente(isFixedStep: false);
		}

		public bool HoleHacia(Transform directionTarget, Vector3 directionTargetLocalOffset, Transform positionTarget, Vector3 positionTargetLocalOffset, FemalePenetracionTipo tipoDeHole, float weigth, float proyeccion, Vector3 anglesOffset, LookAtControllerV2.LookAtType evade, bool doSmoothTarget, float smoothDirectionVelocityMod, float smoothPositionVelocityMod, int prioridad, float duracion, ControllerPrioridadConfig priConfig, Func<Orden, bool> EsValidoMirarHacia = null)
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
			if (PuedeAcumularse(ocupando, priConfig, 0) && (doSmoothTarget || ocupando.directionTarget == directionTarget) && (doSmoothTarget || ocupando.evade == evade))
			{
				ocupando.esValidoMirarHacia = EsValidoMirarHacia;
				ocupando.SetPrioridad(prioridad);
				ocupando.priConfig = priConfig;
				ocupando.directionTarget = directionTarget;
				ocupando.directionTargetLocalOffset = directionTargetLocalOffset;
				ocupando.positionTarget = positionTarget;
				ocupando.positionTargetLocalOffset = positionTargetLocalOffset;
				ocupando.weigth = weigth;
				ocupando.evade = evade;
				ocupando.smoothDirectionVelocityMod = smoothDirectionVelocityMod;
				ocupando.smoothPositionVelocityMod = smoothPositionVelocityMod;
				ocupando.doSmoothTarget = doSmoothTarget;
				ocupando.proyeccion = proyeccion;
				ocupando.anglesOffset = anglesOffset;
				ocupando.tipoDeHole = tipoDeHole;
				ResusarOrden(ocupando, duracion, prioridad);
				return true;
			}
			if (EntraraACola(ocupando, librePorquePrioridadEsMayor, priConfig) && !PuedePonerEnCola(0))
			{
				return false;
			}
			Orden o = new Orden(EsValidoMirarHacia, directionTarget, directionTargetLocalOffset, positionTarget, positionTargetLocalOffset, tipoDeHole, weigth, proyeccion, anglesOffset, evade, doSmoothTarget, smoothDirectionVelocityMod, smoothPositionVelocityMod, 0, prioridad, duracion, priConfig);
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

		protected override SexoAtController ObtenerUpdateData()
		{
			return this;
		}
	}
}
