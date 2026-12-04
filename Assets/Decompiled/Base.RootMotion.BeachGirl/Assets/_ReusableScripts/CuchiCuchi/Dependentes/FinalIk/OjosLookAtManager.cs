using System;
using Assets.FinalIk;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[RequireComponent(typeof(OjosLookAtIK))]
	[RequireComponent(typeof(LookAtIKTargets))]
	public sealed class OjosLookAtManager : CustomUpdatedMonobehaviourBase, ILookAtOjosTargets, ILookAtIKOjos
	{
		[Serializable]
		public class Config
		{
			public float maxAngleToLookAt = 100f;

			public float minTargetDistance = 0.1f;

			public float targetGradosVelocidad = 525f;

			public bool targetSmooth;

			public float weightCambioVelocidad = 5.5f;
		}

		public bool debugDraw;

		public Config config = new Config();

		private LookAtIKTargets m_targets;

		private Animator m_Animator;

		private ICharacter m_Character;

		private OjosLookAtIK m_OjosLookAtIK;

		private Transform head;

		private Transform m_ojosMatrix;

		private LookAtTargetWieghtParCollection.EvaluadorDeRango evaluadorEnRango;

		public override int updateEvent1Index => 77;

		public LookAtIKTargets.Targets primarios => m_targets.primarios;

		public LookAtIKTargets.Targets segundarios => m_targets.segundarios;

		public LookAtTargetWieghtParCollection primariosCollection => m_targets.primariosCollection;

		public LookAtTargetWieghtParCollection segundariosCollection => m_targets.segundariosCollection;

		public ILookAtOjosTargets targets => this;

		public Vector3 postUpdateCenterPosition { get; set; }

		public event Action<ILookAtIKOjos> updating;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_targets = GetComponent<LookAtIKTargets>();
			m_Character = GetComponentInParent<ICharacter>();
			m_Animator = m_Character.GetComponentInChildren<Animator>();
			m_OjosLookAtIK = GetComponent<OjosLookAtIK>();
			head = m_Animator.GetBoneTransform(HumanBodyBones.Head);
			m_ojosMatrix = head.CreateChild("OjosMatrix");
			m_ojosMatrix.position = (m_Animator.GetBoneTransform(HumanBodyBones.LeftEye).position + m_Animator.GetBoneTransform(HumanBodyBones.RightEye).position) / 2f;
			m_ojosMatrix.rotation = m_Animator.transform.rotation;
			evaluadorEnRango = EstaEnAngle;
			if (!m_OjosLookAtIK.isAwaken)
			{
				m_OjosLookAtIK.ManualAwake();
			}
			m_OjosLookAtIK.Init(m_Animator);
		}

		private bool EstaEnAngle(Vector3 ojosPosition, Vector3 bodyForward, Vector3 posicionGlobal)
		{
			Vector3 to = posicionGlobal - ojosPosition;
			return Vector3.Angle(bodyForward, to) <= config.maxAngleToLookAt;
		}

		public override void OnUpdateEvent1()
		{
			Vector3 targetGlobalDeseado = m_OjosLookAtIK.IKPosition;
			float num = 0f;
			float num2 = 1f;
			try
			{
				if (LookAtTargetWieghtParCollection.CalcularCurrentTargetConPrioridad(primariosCollection, segundariosCollection, evaluadorEnRango, m_ojosMatrix.forward, m_ojosMatrix.position, out var resultado, out var wSuma, out var lookAtVelocityMod, config.minTargetDistance))
				{
					num2 = lookAtVelocityMod;
					targetGlobalDeseado = resultado;
					num = Mathf.Clamp01(wSuma);
				}
			}
			finally
			{
				Vector3 iKPosition = FinalIKUtils.RotateTowards(m_ojosMatrix.position, m_ojosMatrix.forward, m_ojosMatrix.up, num, m_OjosLookAtIK.IKPosition, targetGlobalDeseado, config.targetGradosVelocidad * num2, config.targetSmooth, debugDraw);
				float iKPositionWeight = FinalIKUtils.ResolverLookAtIKWeight(m_OjosLookAtIK.IKPositionWeight, num, config.weightCambioVelocidad * num2, m_OjosLookAtIK.IKPosition, m_ojosMatrix.position, m_ojosMatrix.forward);
				m_OjosLookAtIK.IKPositionWeight = iKPositionWeight;
				m_OjosLookAtIK.IKPosition = iKPosition;
				this.updating?.Invoke(this);
				m_OjosLookAtIK.Solve();
				postUpdateCenterPosition = (m_OjosLookAtIK.ojoL.position + m_OjosLookAtIK.ojoR.position) / 2f;
			}
		}
	}
}
