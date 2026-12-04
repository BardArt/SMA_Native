using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.IK;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs
{
	[RequireComponent(typeof(LookAtIK))]
	public abstract class SexIKBase<TIKInitializador> : CustomMonobehaviour, ISexAt, IComponentStartable, ILookAtSolverIK, ILookAt where TIKInitializador : IIKInitializador
	{
		public enum ProyectionMode
		{
			postIK,
			onIK
		}

		[Serializable]
		public class Config
		{
			public ProyectionMode proyectionMode;

			public float proyectionChangeVel = 5f;

			public float proyectionMinMod = 0.666f;

			public float proyectionMedMod = 1f;

			public float proyectionMaxMod = 6f;

			public float angleOffsetChangeVelV2 = 200f;

			public float angleOffsetAngleToSmooth = 75f;
		}

		[Serializable]
		public class ConfigWeight
		{
			public float changeVel = 1.75f;

			[Range(0f, 1f)]
			public float distanceToSmooth = 0.5f;

			public float smoothPower = 1f;
		}

		[Serializable]
		public class ConfigTarget
		{
			public float smoothingAmount = 60f;

			[Range(0f, 1f)]
			public float smoothingAmountMod = 0.05f;

			public float smoothingChangeVel = 1f;
		}

		[SerializeField]
		private TipoDeSexIK m_tipoDeSexIK;

		[Range(0f, 1f)]
		[SerializeField]
		private float m_weight;

		[SerializeField]
		protected Vector3 m_target;

		[SerializeField]
		private Vector3 m_proyectedTarget;

		[SerializeField]
		private bool m_doSmoothTarget;

		[SerializeField]
		private Transform m_debugTarget;

		[SerializeField]
		private float m_smoothTargetVelocityMod = 1f;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_proyectionWeight = 0.5f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_smoothTargetWeightMod;

		[ReadOnlyUI]
		[SerializeField]
		private float m_CurrentProyection;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_AngleOffset;

		[ReadOnlyUI]
		[SerializeField]
		private float m_proyectionBaseWorldDistance;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentProyectionModValue;

		protected LookAtIK m_LookAtIK;

		private TIKInitializador m_IKInitializador;

		public Config config = new Config();

		public ConfigWeight configWeight = new ConfigWeight();

		public ConfigTarget configTarget = new ConfigTarget();

		[SerializeField]
		private ModificableDeFloat m_modificableDeProyeccionChange = new ModificableDeFloat(1f);

		public LookAtEstadisticas estadisticasHaciaTarget;

		public LookAtEstadisticas estadisticasHead;

		private bool m_targetHaSidoProyectado;

		protected IAnimatorCharacter m_IAnimatorCharacter;

		public virtual TipoDeSexIK tipo
		{
			get
			{
				return m_tipoDeSexIK;
			}
			set
			{
				m_tipoDeSexIK = value;
			}
		}

		public TipoDeSexIK tipoDeSexIK
		{
			get
			{
				return m_tipoDeSexIK;
			}
			set
			{
				m_tipoDeSexIK = value;
			}
		}

		public float weight
		{
			get
			{
				return m_weight;
			}
			set
			{
				m_weight = value;
			}
		}

		public Vector3 target
		{
			get
			{
				return m_target;
			}
			set
			{
				m_target = value;
			}
		}

		public bool doSmoothTarget
		{
			get
			{
				return m_doSmoothTarget;
			}
			set
			{
				m_doSmoothTarget = value;
			}
		}

		public float smoothTargetVelocityMod
		{
			get
			{
				return m_smoothTargetVelocityMod;
			}
			set
			{
				m_smoothTargetVelocityMod = value;
			}
		}

		public float ikWeight => m_LookAtIK.solver.IKPositionWeight;

		public Vector3 ikTarget => m_LookAtIK.solver.IKPosition;

		public float proyeccionWeight
		{
			get
			{
				return m_proyectionWeight;
			}
			set
			{
				m_proyectionWeight = value;
			}
		}

		public Vector3 anglesOffset
		{
			get
			{
				return m_AngleOffset;
			}
			set
			{
				m_AngleOffset = value;
			}
		}

		public Transform mainBone => m_LookAtIK.solver.head.transform;

		LookAtEstadisticas ISexAt.estadisticasHaciaTarget => estadisticasHaciaTarget;

		LookAtEstadisticas ISexAt.estadisticasHead => estadisticasHead;

		public LookAtIK mainLookAtIK => m_LookAtIK;

		public Vector3 mirandoWorldPosition => m_LookAtIK.solver.IKPosition;

		public float proyeccionBaseWorldDistance => m_proyectionBaseWorldDistance;

		public ModificableDeFloat modificableDeProyeccionChange => m_modificableDeProyeccionChange;

		public event Action<ISexAt> updating;

		public event Action<ISexAt> updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LookAtIK = GetComponent<LookAtIK>();
			m_IKInitializador = GetComponent<TIKInitializador>();
			if (m_IKInitializador == null)
			{
				throw new ArgumentNullException("m_IKInitializador", "m_IKInitializador null reference.");
			}
			m_IAnimatorCharacter = this.GetComponentEnRoot<IAnimatorCharacter>();
			if (m_IAnimatorCharacter == null)
			{
				throw new ArgumentNullException("m_IAnimatorCharacter", "m_IAnimatorCharacter null reference.");
			}
			IKSolverLookAt solver = m_LookAtIK.solver;
			solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(OnPreUpdate));
			IKSolverLookAt solver2 = m_LookAtIK.solver;
			solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(OnPostUpdate));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_targetHaSidoProyectado = false;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_LookAtIK)
			{
				IKSolverLookAt solver = m_LookAtIK.solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreUpdate, new IKSolver.UpdateDelegate(OnPreUpdate));
				IKSolverLookAt solver2 = m_LookAtIK.solver;
				solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(OnPostUpdate));
			}
		}

		private void OnPreUpdate()
		{
			this.updating?.Invoke(this);
			DoUpdate();
		}

		private void OnPostUpdate()
		{
			DoPostUpdate();
			this.updated?.Invoke(this);
		}

		public void DoUpdate()
		{
			try
			{
				float num = Mathf.Abs(weight - m_LookAtIK.solver.IKPositionWeight);
				if (num > 0f)
				{
					float num2 = 1f;
					if (num < configWeight.distanceToSmooth)
					{
						num2 = Mathf.Clamp(num / configWeight.distanceToSmooth, 0.001f, 1f).OutPow(configWeight.smoothPower);
					}
					m_LookAtIK.solver.IKPositionWeight = Mathf.MoveTowards(m_LookAtIK.solver.IKPositionWeight, weight, Time.deltaTime * num2 * configWeight.changeVel);
				}
				float num3 = Quaternion.Angle(Quaternion.Euler(m_IKInitializador.axisEurleOffset), Quaternion.Euler(m_AngleOffset));
				if (num3 != 0f)
				{
					float num4 = Mathf.Clamp(num3 / config.angleOffsetAngleToSmooth, 0.001f, 1f).OutPow(configWeight.smoothPower);
					ref TIKInitializador iKInitializador = ref m_IKInitializador;
					Vector3 axisEurleOffset = Vector3.MoveTowards(m_IKInitializador.axisEurleOffset, m_AngleOffset, num4 * Time.deltaTime * config.angleOffsetChangeVelV2);
					iKInitializador.axisEurleOffset = axisEurleOffset;
				}
			}
			finally
			{
				if (m_LookAtIK.solver.IKPositionWeight > 0f)
				{
					if (Application.isEditor && m_debugTarget != null)
					{
						m_target = m_debugTarget.position;
					}
					Vector3 proyectedTarget = m_target;
					if (config.proyectionMode == ProyectionMode.onIK)
					{
						UpdateProyection();
					}
					if (m_targetHaSidoProyectado)
					{
						proyectedTarget = m_proyectedTarget;
					}
					float num5 = (m_doSmoothTarget ? (configTarget.smoothingAmountMod * m_smoothTargetVelocityMod) : 1f);
					if (num5 != m_smoothTargetWeightMod)
					{
						m_smoothTargetWeightMod = Mathf.MoveTowards(m_smoothTargetWeightMod, num5, Time.deltaTime * configTarget.smoothingChangeVel);
					}
					proyectedTarget = Vector3.Lerp(m_LookAtIK.solver.IKPosition, proyectedTarget, num5 * Time.deltaTime * configTarget.smoothingAmount);
					m_LookAtIK.solver.IKPosition = proyectedTarget;
				}
				if (m_LookAtIK.solver.IKPositionWeight > 0f)
				{
					ref TIKInitializador iKInitializador2 = ref m_IKInitializador;
					TipoDeSexIK num6 = m_tipoDeSexIK;
					iKInitializador2.FixAxis(num6);
				}
				UpdateEstadisticasHaciaTarget();
			}
		}

		protected abstract void UpdateEstadisticasHaciaTarget();

		protected abstract void UpdateEstadisticasHead();

		private void UpdateProyection()
		{
			m_targetHaSidoProyectado = false;
			if (m_proyectionWeight != m_CurrentProyection)
			{
				m_CurrentProyection = Mathf.MoveTowards(m_CurrentProyection, m_proyectionWeight, Time.deltaTime * m_modificableDeProyeccionChange.ModificarValor(config.proyectionChangeVel));
			}
			if (m_LookAtIK.solver.IKPositionWeight > 0f)
			{
				m_currentProyectionModValue = MathfExtension.LerpConMedio(config.proyectionMinMod, config.proyectionMedMod, config.proyectionMaxMod, m_CurrentProyection);
				Vector3 position = m_LookAtIK.solver.head.transform.position;
				m_proyectionBaseWorldDistance = (m_IKInitializador.lokingBone.position - position).magnitude;
				float magnitude = m_proyectionBaseWorldDistance * m_currentProyectionModValue;
				Vector3 vec = m_target - position;
				vec = vec.SetMagnitud(magnitude);
				Vector3 proyectedTarget = position + vec;
				m_proyectedTarget = proyectedTarget;
				m_targetHaSidoProyectado = true;
			}
		}

		public void DoPostUpdate()
		{
			if (config.proyectionMode == ProyectionMode.postIK)
			{
				UpdateProyection();
			}
			UpdateEstadisticasHead();
		}

		public void SetIKTarget(Vector3 target)
		{
			m_LookAtIK.solver.IKPosition = target;
		}
	}
}
