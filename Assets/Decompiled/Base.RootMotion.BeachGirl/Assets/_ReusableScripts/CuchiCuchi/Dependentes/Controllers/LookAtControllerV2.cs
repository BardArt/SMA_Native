using System;
using Assets.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public sealed class LookAtControllerV2 : ControllerColaDePrioridadBase<LookAtControllerV2.Estado, LookAtControllerV2.Orden, LookAtControllerV2.Cola, LookAtControllerV2, int>
	{
		public enum LookAtType
		{
			fijamente,
			evadirCercaL,
			evadirCercaR,
			evadirL,
			evadirR,
			evadirCercaLUp,
			evadirCercaRUp,
			evadirLUp,
			evadirRUp,
			evadirCercaLDown,
			evadirCercaRDown,
			evadirLDown,
			evadirRDown,
			evadirUp
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public bool evadeConstantemente;

			public bool evadeConstantementeEyes;

			public float lookAtVelocityMod;

			[SerializeField]
			private LookAtTarget m_headTarget;

			[SerializeField]
			private LookAtTarget m_ojosTarget;

			public float weigth;

			public float weigthOjos;

			public LookAtType evade;

			public LookAtType evadeEyes;

			public float timeToZeroPrioridad = 5f;

			private LookAtTargetWieghtPar slotHead;

			private LookAtTargetWieghtPar slotOjos;

			public LookAtTarget headTarget => m_headTarget;

			public LookAtTarget ojosTarget => m_ojosTarget;

			public Orden(Transform targetReference, Vector3 targetLocalPosition, float weigth, float weigthOjos, LookAtType evade, bool evadeConstantemente, LookAtType evadeEyes, bool evadeConstantementeEyes, float lookAtVelocityMod, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float timeToZeroPrioridad)
				: this(targetReference, targetLocalPosition, targetReference, targetLocalPosition, weigth, weigthOjos, evade, evadeConstantemente, evadeEyes, evadeConstantementeEyes, lookAtVelocityMod, tipoId, prioridad, duracion, priConfig, timeToZeroPrioridad)
			{
			}

			public Orden(Transform targetHeadReference, Vector3 targetHeadLocalPosition, Transform targetOjosReference, Vector3 targetOjosLocalPosition, float weigth, float weigthOjos, LookAtType evade, bool evadeConstantemente, LookAtType evadeEyes, bool evadeConstantementeEyes, float lookAtVelocityMod, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float timeToZeroPrioridad)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (targetHeadReference == null)
				{
					throw new ArgumentNullException("targetHeadReference", "targetHeadReference null reference.");
				}
				if (targetOjosReference == null)
				{
					throw new ArgumentNullException("targetOjosReference", "targetOjosReference null reference.");
				}
				CrearLookAtTarget(ref m_headTarget, targetHeadReference, targetHeadLocalPosition, usarMaxAngleDeVision: false, lookAtVelocityMod, evadeConstantemente);
				this.evade = evade;
				this.weigth = Mathf.Clamp01(weigth);
				CrearLookAtTarget(ref m_ojosTarget, targetOjosReference, targetOjosLocalPosition, usarMaxAngleDeVision: false, lookAtVelocityMod, evadeConstantementeEyes);
				this.evadeEyes = evadeEyes;
				this.weigthOjos = Mathf.Clamp01(weigthOjos);
				this.evadeConstantemente = evadeConstantemente;
				this.evadeConstantementeEyes = evadeConstantementeEyes;
				this.lookAtVelocityMod = lookAtVelocityMod;
				this.timeToZeroPrioridad = timeToZeroPrioridad;
			}

			public Orden(Transform targetHead, Transform targetOjos, float weigth, float weigthOjos, LookAtType evade, bool evadeConstantemente, LookAtType evadeEyes, bool evadeConstantementeEyes, float lookAtVelocityMod, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float timeToZeroPrioridad)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (targetHead == null)
				{
					throw new ArgumentNullException("targetHead", "targetHead null reference.");
				}
				if (targetOjos == null)
				{
					throw new ArgumentNullException("targetOjos", "targetOjos null reference.");
				}
				CrearLookAtTarget(ref m_headTarget, targetHead, usarMaxAngleDeVision: false, lookAtVelocityMod, evadeConstantemente);
				this.evade = evade;
				this.weigth = Mathf.Clamp01(weigth);
				CrearLookAtTarget(ref m_ojosTarget, targetOjos, usarMaxAngleDeVision: false, lookAtVelocityMod, evadeConstantementeEyes);
				this.evadeEyes = evadeEyes;
				this.weigthOjos = Mathf.Clamp01(weigthOjos);
				this.evadeConstantemente = evadeConstantemente;
				this.evadeConstantementeEyes = evadeConstantementeEyes;
				this.lookAtVelocityMod = lookAtVelocityMod;
				this.timeToZeroPrioridad = timeToZeroPrioridad;
			}

			public Orden(Transform target, float weigth, float weigthOjos, LookAtType evade, bool evadeConstantemente, LookAtType evadeEyes, bool evadeConstantementeEyes, float lookAtVelocityMod, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float timeToZeroPrioridad)
				: this(target, target, weigth, weigthOjos, evade, evadeConstantemente, evadeEyes, evadeConstantementeEyes, lookAtVelocityMod, tipoId, prioridad, duracion, priConfig, timeToZeroPrioridad)
			{
			}

			protected override void OnStart(LookAtControllerV2 dataUpdate)
			{
				if (base.tipoId == 0)
				{
					slotHead = dataUpdate.masterSlotHead;
					slotOjos = dataUpdate.masterSlotOjos;
					return;
				}
				if (base.tipoId == 1)
				{
					slotHead = dataUpdate.slaveSlotHead;
					slotOjos = dataUpdate.slaveSlotOjos;
					return;
				}
				throw new ArgumentOutOfRangeException();
			}

			protected override bool UpdateOrden(LookAtControllerV2 dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				if (!esPrimerUpdate)
				{
					DisminuirPrioridadDeltaTime(timeToZeroPrioridad);
				}
				m_headTarget.config.lookAtVelocityMod = lookAtVelocityMod;
				m_headTarget.config.puedeActualizarce = evadeConstantemente;
				if (m_headTarget.config.puedeActualizarce || esPrimerUpdate)
				{
					UpdateTarget(dataUpdate, m_headTarget, evade, slotHead);
				}
				slotHead.weight = weigth;
				if (weigthOjos > 0f)
				{
					m_ojosTarget.config.lookAtVelocityMod = lookAtVelocityMod;
					m_ojosTarget.config.puedeActualizarce = evadeConstantementeEyes;
					if (m_ojosTarget != null && m_ojosTarget.esValido && (m_ojosTarget.config.puedeActualizarce || esPrimerUpdate))
					{
						UpdateTarget(dataUpdate, m_ojosTarget, evadeEyes, slotOjos, esOjos: true);
					}
					slotOjos.weight = weigthOjos;
				}
				return true;
			}

			private static void UpdateTarget(LookAtControllerV2 dataUpdate, LookAtTarget lookAtTarget, LookAtType lookAtType, LookAtTargetWieghtPar par, bool esOjos = false)
			{
				par.LookAtTarget.config.CopyFrom(lookAtTarget.config);
				if (lookAtType == LookAtType.fijamente && lookAtTarget.tipo == LookAtTarget.Tipo.transform)
				{
					par.LookAtTarget.Set(lookAtTarget.transform);
					return;
				}
				lookAtTarget.Update();
				Vector3 evadePosition = dataUpdate.GetEvadePosition(lookAtType, lookAtTarget.posicionGlobal, esOjos);
				par.LookAtTarget.Set(evadePosition);
			}

			[Obsolete]
			private void GetW(out float weightHead, out float weightOjos)
			{
				throw new NotSupportedException();
			}

			public void LoadInitialWs(LookAtControllerV2 controller)
			{
			}

			private void CrearLookAtTarget(ref LookAtTarget lookAtTarget, Vector3 posicionGlobal, bool usarMaxAngleDeVision, float lookAtVelocityMod = 1f, bool puedeActualizarce = true)
			{
				lookAtTarget = new LookAtTarget();
				lookAtTarget.Set(posicionGlobal);
				SetLookAtTargetConfig(lookAtTarget, usarMaxAngleDeVision, lookAtVelocityMod, puedeActualizarce);
			}

			private void CrearLookAtTarget(ref LookAtTarget lookAtTarget, Transform reference, Vector3 localPosition, bool usarMaxAngleDeVision, float lookAtVelocityMod = 1f, bool puedeActualizarce = true)
			{
				if (localPosition == Vector3.zero)
				{
					CrearLookAtTarget(ref lookAtTarget, reference, usarMaxAngleDeVision, lookAtVelocityMod, puedeActualizarce);
					return;
				}
				lookAtTarget = new LookAtTarget();
				lookAtTarget.Set(reference, localPosition);
				SetLookAtTargetConfig(lookAtTarget, usarMaxAngleDeVision, lookAtVelocityMod, puedeActualizarce);
			}

			private void CrearLookAtTarget(ref LookAtTarget lookAtTarget, Transform target, bool usarMaxAngleDeVision, float lookAtVelocityMod = 1f, bool puedeActualizarce = true)
			{
				lookAtTarget = new LookAtTarget();
				lookAtTarget.Set(target);
				SetLookAtTargetConfig(lookAtTarget, usarMaxAngleDeVision, lookAtVelocityMod, puedeActualizarce);
			}

			private void SetLookAtTargetConfig(LookAtTarget target, bool usarMaxAngleDeVision, float lookAtVelocityMod = 1f, bool puedeActualizarce = true)
			{
				target.config.usarMaxAngleDeVision = usarMaxAngleDeVision;
				target.config.lookAtVelocityMod = lookAtVelocityMod;
				target.config.puedeActualizarce = puedeActualizarce;
			}

			protected override void OnDetenidaPorUsuario(LookAtControllerV2 dataUpdate)
			{
			}

			protected override bool OnTerminando(LookAtControllerV2 dataUpdate, bool primerUpdate, Orden esperandoDetencion)
			{
				return true;
			}

			protected override void OnTerminada(LookAtControllerV2 dataUpdate, bool abruptamente)
			{
				slotHead?.Clear();
				slotOjos?.Clear();
			}

			public override bool Termino()
			{
				if (!base.Termino())
				{
					return !m_headTarget.esValido;
				}
				return true;
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		[Serializable]
		public class Weights : ILookAtWeights
		{
			[Range(0f, 5f)]
			public float head = 1f;

			[Range(0f, 5f)]
			public float body = 1f;

			[Range(0f, 5f)]
			public float eyes = 1f;

			float ILookAtWeights.body => body;

			float ILookAtWeights.head => head;

			float ILookAtWeights.eyes => eyes;

			public Weights Copia()
			{
				return (Weights)MemberwiseClone();
			}
		}

		private static Vector3 diagonalRArriba = (Vector3.up + Vector3.left).normalized;

		private static Vector3 diagonalRAbajo = (Vector3.up + Vector3.left).normalized;

		private static Vector3 diagonalLArriba = (Vector3.down + Vector3.right).normalized;

		private static Vector3 diagonalLAbajo = (Vector3.down + Vector3.right).normalized;

		[Obsolete]
		public float w = 1f;

		[SerializeField]
		[ReadOnlyUI]
		[Obsolete]
		private float InternalHeadW;

		[Obsolete]
		[SerializeField]
		[ReadOnlyUI]
		private float InternalOjosW;

		private IIKUpdater m_IIKUpdater;

		private ILookAtIKOjos m_LookAtOjos;

		private ILookAtIK m_LookAtHead;

		[Obsolete("", true)]
		private LookAtManagerV2 m_LookAtManager;

		[Obsolete("", true)]
		private OjosLookAtManager m_OjosManager;

		public override int cantidadMaximaEnCola => 1;

		protected override int cantidadDeEstados => 2;

		public ILookAtIK lookAt => m_LookAtHead;

		public ILookAtIKOjos lookAtOjos => m_LookAtOjos;

		public LookAtTargetWieghtPar masterSlotHead => m_LookAtHead.targets.primarios.master;

		public LookAtTargetWieghtPar masterSlotOjos => m_LookAtOjos.targets.primarios.master;

		public LookAtTargetWieghtPar slaveSlotHead => m_LookAtHead.targets.primarios.slot1;

		public LookAtTargetWieghtPar slaveSlotOjos => m_LookAtOjos.targets.primarios.slot1;

		[Obsolete("", true)]
		public LookAtManagerV2 manager => m_LookAtManager;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacter componentInParent = GetComponentInParent<ICharacter>();
			m_LookAtOjos = componentInParent.GetComponentInChildren<ILookAtIKOjos>();
			m_LookAtHead = componentInParent.GetComponentInChildren<ILookAtIK>();
			m_IIKUpdater = componentInParent.GetComponentInChildren<IIKUpdater>();
			if (m_IIKUpdater == null)
			{
				throw new ArgumentNullException("m_IKBeforePhysicsV2", "m_IKBeforePhysicsV2 null reference.");
			}
			if (m_LookAtOjos == null)
			{
				throw new ArgumentNullException("m_LookAtOjos", "m_LookAtOjos null reference.");
			}
			if (m_LookAtHead == null)
			{
				throw new ArgumentNullException("m_LookAtHead", "m_LookAtHead null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_LookAtHead.updating += OnLookAtUpdating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_LookAtHead.updating -= OnLookAtUpdating;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		private void OnLookAtUpdating(ILookAtIK obj)
		{
			ActualizarControlladorManualmente(isFixedStep: false);
		}

		public bool Mirar(float weigth, float weigthOjos, Transform target, LookAtType evade, bool evadeConstantemente, LookAtType evadeEyes, bool evadeConstantementeEyes, float lookAtVelocityMod, int prioridad, float duracion, ControllerPrioridadConfig priConfig, Vector3 localOffSet = default(Vector3), bool usarMaster = true, float timeToZeroPrioridad = 5f)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			int num = ((!usarMaster) ? 1 : 0);
			if (OrdenAnuladaPorPrioridadBaja(priConfig, num))
			{
				return false;
			}
			if (EstaOcupadoV2(priConfig, prioridad, num, inclusive: false, out var ocupando, out var librePorquePrioridadEsMayor))
			{
				return false;
			}
			if (PuedeAcumularse(ocupando, priConfig, num) && ocupando.headTarget.transform == target && ocupando.headTarget.tipo == LookAtTarget.Tipo.transform && ocupando.evade == evade)
			{
				ocupando.SetPrioridad(prioridad);
				ocupando.priConfig = priConfig;
				ocupando.weigth = weigth;
				ocupando.lookAtVelocityMod = lookAtVelocityMod;
				ocupando.evadeConstantemente = evadeConstantemente;
				ocupando.evadeConstantementeEyes = evadeConstantementeEyes;
				if (localOffSet == Vector3.zero)
				{
					ocupando.headTarget.Set(target);
					ocupando.ojosTarget.Set(target);
				}
				else
				{
					ocupando.headTarget.Set(target, localOffSet);
					ocupando.ojosTarget.Set(target, localOffSet);
				}
				ocupando.weigthOjos = weigthOjos;
				ocupando.evadeEyes = evadeEyes;
				ocupando.timeToZeroPrioridad = (ocupando.timeToZeroPrioridad + timeToZeroPrioridad) / 2f;
				ResusarOrden(ocupando, duracion, prioridad);
				return true;
			}
			if (EntraraACola(ocupando, librePorquePrioridadEsMayor, priConfig) && !PuedePonerEnCola(num))
			{
				return false;
			}
			Orden o = new Orden(target, localOffSet, weigth, weigthOjos, evade, evadeConstantemente, evadeEyes, evadeConstantementeEyes, lookAtVelocityMod, num, prioridad, duracion, priConfig, timeToZeroPrioridad);
			Procesar(ocupando == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: true);
			return true;
		}

		public bool TryDejarDeMirar(Transform target, bool usarMaster = true)
		{
			int tipo = ((!usarMaster) ? 1 : 0);
			if (TipoDeOrdenEstaLibre(tipo, out var orden))
			{
				return false;
			}
			if (orden.headTarget != null && orden.headTarget.transform != target)
			{
				return false;
			}
			if (orden.ojosTarget != null && orden.ojosTarget.transform != target)
			{
				return false;
			}
			base.currentStado.DetenerOrden(orden);
			return true;
		}

		protected override void OnOrderBeforePrimerUpdate(Orden orden)
		{
			base.OnOrderBeforePrimerUpdate(orden);
			orden.LoadInitialWs(this);
		}

		public Vector3 GetEvadePosition(LookAtType type, Vector3 position, bool esOjos = false)
		{
			float num = GetEvadeAngle(type);
			if (num == 0f)
			{
				return position;
			}
			if (esOjos)
			{
				num *= 1.5f;
			}
			Vector3 forward = position - m_LookAtHead.preUpdateHeadPosition;
			Quaternion quaternion = Quaternion.LookRotation(forward, m_LookAtHead.preUpdateHeadRotation * Vector3.up);
			Vector3 evadeVector = GetEvadeVector(type);
			Vector3 vector = (quaternion * Quaternion.AngleAxis(num, evadeVector) * Vector3.forward).normalized * forward.magnitude;
			return m_LookAtHead.preUpdateHeadPosition + vector;
		}

		private static Vector3 GetEvadeVector(LookAtType type)
		{
			switch (type)
			{
			case LookAtType.fijamente:
				return Vector3.zero;
			case LookAtType.evadirCercaL:
			case LookAtType.evadirL:
				return Vector3.down;
			case LookAtType.evadirCercaR:
			case LookAtType.evadirR:
				return Vector3.up;
			case LookAtType.evadirCercaLUp:
			case LookAtType.evadirLUp:
				return diagonalLArriba;
			case LookAtType.evadirCercaRUp:
			case LookAtType.evadirRUp:
				return diagonalRArriba;
			case LookAtType.evadirCercaLDown:
			case LookAtType.evadirLDown:
				return diagonalLAbajo;
			case LookAtType.evadirCercaRDown:
			case LookAtType.evadirRDown:
				return diagonalRAbajo;
			case LookAtType.evadirUp:
				return Vector3.left;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			}
		}

		private static float GetEvadeAngle(LookAtType type)
		{
			switch (type)
			{
			case LookAtType.fijamente:
				return 0f;
			case LookAtType.evadirCercaL:
			case LookAtType.evadirCercaR:
				return 22f;
			case LookAtType.evadirL:
			case LookAtType.evadirR:
				return 45f;
			case LookAtType.evadirCercaLUp:
			case LookAtType.evadirCercaRUp:
			case LookAtType.evadirCercaLDown:
			case LookAtType.evadirCercaRDown:
				return 15f;
			case LookAtType.evadirLUp:
			case LookAtType.evadirRUp:
			case LookAtType.evadirLDown:
			case LookAtType.evadirRDown:
				return 22f;
			case LookAtType.evadirUp:
				return 45f;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			}
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int id)
		{
			return id;
		}

		protected override LookAtControllerV2 ObtenerUpdateData()
		{
			return this;
		}
	}
}
