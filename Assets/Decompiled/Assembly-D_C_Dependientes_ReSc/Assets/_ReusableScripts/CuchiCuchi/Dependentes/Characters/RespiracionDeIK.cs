using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public class RespiracionDeIK : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			public float velocidadDeCambioV2 = 0.015f;

			public bool smoothVelocidadDeCambio;

			public float smoothVelocidadDeCambioOutPower = 1f;

			public bool invertirBody = true;

			public float amplitudV2 = 0.005f;

			public float inhalacionInPow = 1f;

			public float exhalacionOutPow = 2f;

			public bool usarHombros = true;

			public bool usarBody = true;

			[Range(0f, 1f)]
			public float hombrosMod = 0.1f;

			[Range(0f, 1f)]
			public float manosMod = 0.75f;

			[Range(0f, 1f)]
			public float bodyMod = 1f;

			public Vector3 localDirection = new Vector3(0f, 1f, -0.21f);
		}

		[ReadOnlyUI]
		[SerializeField]
		private LocalDefaultEffectorOffset m_effector;

		public float amplitudMod = 1f;

		public Config config = new Config();

		private RespiracionEngine m_RespiracionEngine;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentCurveTime;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_displacementTarget;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_displacementCurrent;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			config.localDirection = config.localDirection.normalized;
			Character componentInParent = GetComponentInParent<Character>();
			Transform boneTransform = componentInParent.bodyAnimator.GetBoneTransform(HumanBodyBones.Chest);
			m_effector = boneTransform.transform.CreateChild("EffectorDe_" + GetType().Name).gameObject.AddComponent<LocalDefaultEffectorOffset>();
			m_effector.usaLeftThighOffset = false;
			m_effector.usaRightThighOffset = false;
			m_effector.usaLeftFootOffset = false;
			m_effector.usaRightFootOffset = false;
			m_RespiracionEngine = componentInParent.GetComponentInChildren<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_effector)
			{
				UnityEngine.Object.Destroy(m_effector.gameObject);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_effector.weight = 1f;
			m_RespiracionEngine.updated += M_RespiracionEngine_updated;
			m_displacementCurrent = (m_displacementTarget = Vector3.zero);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_effector.weight = 0f;
			m_RespiracionEngine.updated -= M_RespiracionEngine_updated;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_effector.Init(IKLayerFlag.primero, IKOrderFlag.primero, IKPassOrderFlag.primero);
		}

		private void M_RespiracionEngine_updated(float deltaTime, RespiracionEngine sender)
		{
			float num = sender.capacidad;
			switch (sender.estado)
			{
			case TipoDeRespiracion.inhalacion:
				num = num.InPow(config.inhalacionInPow);
				break;
			case TipoDeRespiracion.exhalacion:
				num = num.OutPow(config.exhalacionOutPow);
				break;
			default:
				throw new ArgumentOutOfRangeException(sender.estado.ToString());
			case TipoDeRespiracion.reposo:
				break;
			}
			m_currentCurveTime = MathfExtension.LerpConMedio(-1f, 0f, 1f, num);
			float num2 = Mathf.Lerp(1f, 1.5f, Mathf.InverseLerp(0.5f, 8f, sender.currentFrecuenciaDeRespiracion));
			m_displacementTarget = -config.localDirection * (config.amplitudV2 * amplitudMod * num2 * m_currentCurveTime);
			float num3 = Mathf.InverseLerp(0.5f, 8f, sender.currentFrecuenciaDeRespiracion);
			float num4 = 1f;
			if (config.smoothVelocidadDeCambio)
			{
				float num5 = Mathf.Abs(MathfExtension.LerpConMedio(-1f, 0f, 1f, sender.capacidad));
				num4 = (1f - num5).OutPow(config.smoothVelocidadDeCambioOutPower);
			}
			m_displacementCurrent = Vector3.MoveTowards(m_displacementCurrent, m_displacementTarget, deltaTime * config.velocidadDeCambioV2 * num4 * num3);
			if (config.usarHombros)
			{
				m_effector.leftShoulderOffset = (m_effector.rightShoulderOffset = m_displacementCurrent * config.hombrosMod);
			}
			if (config.usarBody)
			{
				m_effector.bodyOffset = m_displacementCurrent * (config.invertirBody ? (-1f) : 1f) * config.bodyMod;
				if (config.manosMod > 0f)
				{
					m_effector.leftHandOffset = (m_effector.rightHandOffset = m_effector.bodyOffset * config.manosMod);
				}
			}
		}
	}
}
