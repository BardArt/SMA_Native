using System;
using Assets.FinalIk;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[RequireComponent(typeof(LookAtIK))]
	[RequireComponent(typeof(LookAtIKTargets))]
	[Obsolete("", true)]
	public class LookAtManagerV2 : LookAtInitializador, IInteractionSystemLookAtGetter
	{
		private class Iniciales
		{
			public Transform bone;

			public Vector3 initialLocalForward;

			public Vector3 initialLocalUp;

			public Vector3 forward => bone.TransformDirection(initialLocalForward).normalized;

			public Vector3 up => bone.TransformDirection(initialLocalUp).normalized;

			public Iniciales(Transform bone, Animator anim)
			{
				if (bone == null)
				{
					throw new ArgumentNullException("bone", "bone null reference.");
				}
				this.bone = bone;
				initialLocalForward = bone.InverseTransformDirection(anim.transform.forward);
				initialLocalUp = bone.InverseTransformDirection(anim.transform.up);
			}
		}

		[Serializable]
		public class TargetCalculadoEventArgs
		{
			[SerializeField]
			public class Vectores
			{
				public Vector3 headPosition;

				public Vector3 chestF;

				public Vector3 chestU;

				public Vector3 headF;

				public Vector3 headU;

				public Vector3 promedioUp;

				public Vector3 promedioForward;
			}

			public Vector3 IKPosition;

			public Vectores vectoresConAnimacionYPrimerIk = new Vectores();
		}

		[Serializable]
		public class Config
		{
			[Serializable]
			public class PostPhysicsLookAt
			{
				public bool usar = true;

				[Range(0f, 1f)]
				public float maxWeight = 1f;

				public float minAngle = 3f;

				public float maxAngle = 25f;

				[Range(0f, 1f)]
				public float headWeight = 0.5f;

				[Range(0f, 1f)]
				public float clampWeightHead = 0.8f;
			}

			public bool invertirLocalZSiLadosSonContrarios = true;

			public float minAnguloNecesarioParaInvertir = 35f;

			public float maxAngleToLookAt = 90f;

			public float minTargetDistance = 0.2f;

			[NonSerialized]
			[Obsolete]
			public float targetGradosVelocidad = 900f;

			public bool targetSmooth = true;

			public float weightCambioVelocidad = 2.5f;

			public PostPhysicsLookAt postPhysicsLookAt = new PostPhysicsLookAt();
		}

		private LookAtIKTargets m_LookAtIKTargets;

		[Range(0f, 1f)]
		public float weight = 1f;

		public bool debugDraw;

		public float verticalAngle;

		public float horizontalAngle;

		public bool mirandoAtras;

		public float targetVerticalAngle;

		public float targetHorizontalAngle;

		[NonSerialized]
		[Obsolete]
		public float targetAngleFaltante;

		public bool targetEstaAtras;

		public Config config = new Config();

		private IIKUpdater m_updater;

		private LookAtIKPostSuavizador m_postSuavizador;

		private HeadLookAtSolver m_PostPhysicsLookAtIK;

		private HeadLookAtSolverPostSuavizador m_PostPhysicsLookAtIKSuavizador;

		private TargetCalculadoEventArgs m_TargetCalculadoEventArgs = new TargetCalculadoEventArgs();

		private Iniciales m_HeadInits;

		private Iniciales m_ChestInits;

		private Iniciales m_SpineInits;

		private Iniciales m_HipsInits;

		[NonSerialized]
		[Obsolete]
		public Vector3 chestForwardOnAnimationAndIKAndLookAtBody;

		public Vector3 headPositionConAnimacionMasPrimerIKSinLookAtIk;

		public Vector3 headForwardConAnimacionMasPrimerIKSinLookAtIk;

		public Vector3 headUpConAnimacionMasPrimerIKSinLookAtIk;

		public Vector3 chestUpOnAnimationAndPrimerPasoIk;

		public Vector3 chestForwardOnAnimationAndPrimerPasoIk;

		public Vector3 spineUpOnAnimationAndPrimerPasoIk;

		public Vector3 spineForwardOnAnimationAndPrimerPasoIk;

		public Vector3 hipsUpOnAnimationAndPrimerPasoIk;

		public Vector3 hipsForwardOnAnimationAndPrimerPasoIk;

		public Vector3 headForwardBeforePhysics;

		public Vector3 headForwardAfterPhysics;

		private LookAtTargetWieghtParCollection.EvaluadorDeRango evaluadorEnRango;

		LookAtIK IInteractionSystemLookAtGetter.interactionLookAtIK
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public LookAtIKTargets targets => m_LookAtIKTargets;

		public HeadLookAtSolver postPhysicsLookAtIK => m_PostPhysicsLookAtIK;

		public Quaternion headMatrix => Quaternion.LookRotation(m_head.TransformDirection(m_HeadInits.initialLocalForward), m_head.TransformDirection(m_HeadInits.initialLocalUp));

		public event Action<TargetCalculadoEventArgs> targetCalculed;

		public event Action<TargetCalculadoEventArgs> targetSmoothed;

		public event Action<TargetCalculadoEventArgs> targetSetToLookAtIK;

		public event Action<LookAtManagerV2> lookAtIKUpdated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_postSuavizador = GetComponent<LookAtIKPostSuavizador>();
			m_LookAtIKTargets = GetComponent<LookAtIKTargets>();
			if (m_LookAtIKTargets == null)
			{
				throw new ArgumentNullException("m_LookAtIKTargets", "m_LookAtIKTargets null reference.");
			}
			Transform some = base.transform.CreateChild("PostPhysicsLookAtIK");
			m_PostPhysicsLookAtIK = some.GetComponentNotNull<HeadLookAtSolver>();
			m_PostPhysicsLookAtIK.Init(m_Animator);
			m_PostPhysicsLookAtIKSuavizador = m_PostPhysicsLookAtIK.gameObject.AddComponent<HeadLookAtSolverPostSuavizador>();
			evaluadorEnRango = EstaEnAngle;
			m_HeadInits = new Iniciales(m_head, m_Animator);
			m_ChestInits = new Iniciales(m_chest, m_Animator);
			m_SpineInits = new Iniciales(m_spine, m_Animator);
			m_HipsInits = new Iniciales(m_hips, m_Animator);
			m_updater = GetComponentInParent<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("updater", "updater null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.lookAtIKsBodyUpdating += M_updater_lookAtIKsBodyUpdating;
			m_updater.lookAtIKsHeadUpdating += Updater_lookAtIKsHeadUpdating;
			m_updater.lookAtIKsHeadUpdated += M_updater_lookAtIKsHeadUpdated;
			m_updater.onPhysicsIKUpdated += M_updater_puppetUpdated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_updater.lookAtIKsBodyUpdating -= M_updater_lookAtIKsBodyUpdating;
			m_updater.lookAtIKsHeadUpdating -= Updater_lookAtIKsHeadUpdating;
			m_updater.lookAtIKsHeadUpdated -= M_updater_lookAtIKsHeadUpdated;
			m_updater.onPhysicsIKUpdated -= M_updater_puppetUpdated;
		}

		private bool EstaEnAngle(Vector3 headPosition, Vector3 bodyForward, Vector3 posicionGlobal)
		{
			Vector3 to = posicionGlobal - headPosition;
			return Vector3.Angle(bodyForward, to) <= config.maxAngleToLookAt;
		}

		private void M_updater_lookAtIKsBodyUpdating(IIKUpdater obj)
		{
			headPositionConAnimacionMasPrimerIKSinLookAtIk = m_head.position;
			headForwardConAnimacionMasPrimerIKSinLookAtIk = m_head.TransformDirection(m_HeadInits.initialLocalForward).normalized;
			headUpConAnimacionMasPrimerIKSinLookAtIk = base.head.TransformDirection(m_HeadInits.initialLocalUp).normalized;
			chestUpOnAnimationAndPrimerPasoIk = m_chest.TransformDirection(m_ChestInits.initialLocalUp).normalized;
			chestForwardOnAnimationAndPrimerPasoIk = m_chest.TransformDirection(m_ChestInits.initialLocalForward).normalized;
			spineUpOnAnimationAndPrimerPasoIk = m_SpineInits.up;
			spineForwardOnAnimationAndPrimerPasoIk = m_SpineInits.forward;
			hipsUpOnAnimationAndPrimerPasoIk = m_HipsInits.up;
			hipsForwardOnAnimationAndPrimerPasoIk = m_HipsInits.forward;
		}

		private void Updater_lookAtIKsHeadUpdating(IIKUpdater obj)
		{
			Vector3 vector = headPositionConAnimacionMasPrimerIKSinLookAtIk;
			Vector3 targetGlobalDeseado = base.lookAtIK.solver.IKPosition;
			Vector3 vector2 = base.lookAtIK.solver.IKPosition;
			Vector3 vector3 = vector + headForwardConAnimacionMasPrimerIKSinLookAtIk * 2f;
			float num = 0f;
			float num2 = 1f;
			try
			{
				if (LookAtTargetWieghtParCollection.CalcularCurrentTargetConPrioridad(targets.primariosCollection, targets.segundariosCollection, evaluadorEnRango, chestForwardOnAnimationAndPrimerPasoIk, vector, out var resultado, out var wSuma, out var lookAtVelocityMod, config.minTargetDistance))
				{
					num2 = lookAtVelocityMod;
					targetGlobalDeseado = resultado;
					num = Mathf.Clamp01(wSuma);
				}
			}
			finally
			{
				targetGlobalDeseado = FinalIKUtils.CalculeCurrentTargetPosition(vector, vector3, targetGlobalDeseado, num, debugDraw);
				m_TargetCalculadoEventArgs.vectoresConAnimacionYPrimerIk.chestF = chestForwardOnAnimationAndPrimerPasoIk;
				m_TargetCalculadoEventArgs.vectoresConAnimacionYPrimerIk.chestU = chestUpOnAnimationAndPrimerPasoIk;
				m_TargetCalculadoEventArgs.vectoresConAnimacionYPrimerIk.headPosition = headPositionConAnimacionMasPrimerIKSinLookAtIk;
				m_TargetCalculadoEventArgs.vectoresConAnimacionYPrimerIk.headF = headForwardConAnimacionMasPrimerIKSinLookAtIk;
				m_TargetCalculadoEventArgs.vectoresConAnimacionYPrimerIk.headU = headUpConAnimacionMasPrimerIKSinLookAtIk;
				m_TargetCalculadoEventArgs.IKPosition = targetGlobalDeseado;
				m_TargetCalculadoEventArgs.vectoresConAnimacionYPrimerIk.promedioForward = (chestForwardOnAnimationAndPrimerPasoIk + spineForwardOnAnimationAndPrimerPasoIk + hipsForwardOnAnimationAndPrimerPasoIk) / 3f;
				m_TargetCalculadoEventArgs.vectoresConAnimacionYPrimerIk.promedioUp = (chestUpOnAnimationAndPrimerPasoIk + spineUpOnAnimationAndPrimerPasoIk + hipsUpOnAnimationAndPrimerPasoIk) / 3f;
				OnTargetCalculed(m_TargetCalculadoEventArgs);
				targetGlobalDeseado = m_TargetCalculadoEventArgs.IKPosition;
				if (config.invertirLocalZSiLadosSonContrarios && TargetEstaAtrasFix1(vector, targetGlobalDeseado, vector2, vector3))
				{
					vector2 = Invertir(vector2, vector, headForwardConAnimacionMasPrimerIKSinLookAtIk, headUpConAnimacionMasPrimerIKSinLookAtIk);
				}
				Vector3 target = FinalIKUtils.CalculeDirection(vector, vector2, targetGlobalDeseado);
				if ((bool)m_postSuavizador)
				{
					m_postSuavizador.modificadorDeVelocidad.moded *= num2;
				}
				if ((bool)m_PostPhysicsLookAtIKSuavizador)
				{
					m_PostPhysicsLookAtIKSuavizador.modificadorDeVelocidad.moded *= num2;
				}
				float num3 = FinalIKUtils.ResolverLookAtIKWeight(base.lookAtIK.solver.IKPositionWeight, num, config.weightCambioVelocidad * num2, base.lookAtIK.solver.IKPosition, vector, headForwardConAnimacionMasPrimerIKSinLookAtIk);
				base.lookAtIK.solver.IKPositionWeight = num3 * weight;
				OnTargetSmoothed(target);
				base.lookAtIK.solver.IKPosition = m_TargetCalculadoEventArgs.IKPosition;
				UpdateTargetAngles();
				OnTargetSetToLookAtIK();
			}
		}

		private bool TargetEstaAtras(Vector3 currentTarget)
		{
			Vector3 rhs = currentTarget - base.head.position;
			return Vector3.Dot(headForwardConAnimacionMasPrimerIKSinLookAtIk.normalized, rhs) < 0f;
		}

		private bool TargetEstaAtrasFix1(Vector3 position, Vector3 targetFinal, Vector3 targetActual, Vector3 defaultTarget)
		{
			Vector3 normalized = (defaultTarget - position).normalized;
			Vector3 normalized2 = (targetFinal - position).normalized;
			Vector3 normalized3 = (targetActual - position).normalized;
			if (Vector3.Angle(normalized2, normalized3) < config.minAnguloNecesarioParaInvertir)
			{
				return false;
			}
			bool flag = Vector3.Dot(normalized2, normalized) < 0f;
			return Vector3.Dot(normalized3, normalized) < 0f != flag;
		}

		private static Vector3 Invertir(Vector3 target, Vector3 position, Vector3 forward, Vector3 up)
		{
			Quaternion quaternion = Quaternion.LookRotation(forward, up);
			Vector3 vector = Quaternion.Inverse(quaternion) * (target - position);
			vector.z *= -1f;
			target = position + quaternion * vector;
			return target;
		}

		private void M_updater_lookAtIKsHeadUpdated(IIKUpdater obj)
		{
			UpdateHeadAngles();
			OnIKUpdated();
			headForwardBeforePhysics = m_head.TransformDirection(m_HeadInits.initialLocalForward);
		}

		private void M_updater_puppetUpdated(IIKUpdater obj)
		{
			headForwardAfterPhysics = m_head.TransformDirection(m_HeadInits.initialLocalForward);
			UpdatePostPhysicsLookAtIK();
		}

		private void UpdatePostPhysicsLookAtIK()
		{
			m_PostPhysicsLookAtIK.enabled = false;
			float target = 0f;
			try
			{
				if (config.postPhysicsLookAt.usar && m_LookAtIK.solver.IKPositionWeight != 0f)
				{
					float num = Vector3.Angle(headForwardBeforePhysics, headForwardAfterPhysics);
					if (!(num < config.postPhysicsLookAt.minAngle))
					{
						float num2 = Mathf.InverseLerp(config.postPhysicsLookAt.minAngle, config.postPhysicsLookAt.maxAngle, num);
						target = config.postPhysicsLookAt.maxWeight * num2;
						Vector3 planeNormal = m_head.TransformDirection(m_HeadInits.initialLocalUp);
						m_PostPhysicsLookAtIK.IKPosition = Math3d.ProjectPointOnPlane(planeNormal, m_head.position, m_LookAtIK.solver.IKPosition);
						m_PostPhysicsLookAtIK.headWeight = config.postPhysicsLookAt.headWeight;
						m_PostPhysicsLookAtIK.clampWeightHead = config.postPhysicsLookAt.clampWeightHead;
						m_PostPhysicsLookAtIK.clampSmoothing = m_LookAtIK.solver.clampSmoothing;
					}
				}
			}
			finally
			{
				m_PostPhysicsLookAtIK.IKPositionWeight = Mathf.MoveTowards(m_PostPhysicsLookAtIK.IKPositionWeight, target, config.weightCambioVelocidad * Time.deltaTime);
				m_PostPhysicsLookAtIK.IKPositionWeight = Mathf.Lerp(0f, m_PostPhysicsLookAtIK.IKPositionWeight, m_LookAtIK.solver.IKPositionWeight);
				m_PostPhysicsLookAtIK.Solve();
			}
		}

		private void UpdateHeadAngles()
		{
			Vector3 normalized = m_head.TransformDirection(m_HeadInits.initialLocalForward).normalized;
			Vector3 normalized2 = m_chest.TransformDirection(m_ChestInits.initialLocalForward).normalized;
			Vector3 upwards = m_chest.TransformDirection(m_ChestInits.initialLocalUp);
			Quaternion ownWorldRotation = Quaternion.LookRotation(normalized2, upwards);
			Math3dTvalle.GetDirectionAngle(out verticalAngle, out horizontalAngle, ownWorldRotation, normalized, polarity: true);
			mirandoAtras = Vector3.Dot(normalized2, normalized) < 0f;
		}

		private void UpdateTargetAngles()
		{
			Vector3 normalized = m_chest.TransformDirection(m_ChestInits.initialLocalForward).normalized;
			Vector3 upwards = m_chest.TransformDirection(m_ChestInits.initialLocalUp);
			Vector3 normalized2 = (base.lookAtIK.solver.IKPosition - m_head.position).normalized;
			Quaternion ownWorldRotation = Quaternion.LookRotation(normalized, upwards);
			targetEstaAtras = Vector3.Dot(normalized, normalized2) < 0f;
			Math3dTvalle.GetDirectionAngle(out targetVerticalAngle, out targetHorizontalAngle, ownWorldRotation, normalized2, polarity: true);
		}

		protected virtual void OnTargetCalculed(TargetCalculadoEventArgs args)
		{
			this.targetCalculed?.Invoke(m_TargetCalculadoEventArgs);
		}

		protected virtual void OnTargetSmoothed(Vector3 target)
		{
			m_TargetCalculadoEventArgs.IKPosition = target;
			this.targetSmoothed?.Invoke(m_TargetCalculadoEventArgs);
		}

		protected virtual void OnTargetSetToLookAtIK()
		{
			this.targetSetToLookAtIK?.Invoke(m_TargetCalculadoEventArgs);
		}

		protected virtual void OnIKUpdated()
		{
			this.lookAtIKUpdated?.Invoke(this);
		}
	}
}
