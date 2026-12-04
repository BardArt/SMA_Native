using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	[RequireComponent(typeof(LabiosSuckPose))]
	[RequireComponent(typeof(LabiosChainFolloingGuias))]
	public sealed class LabiosChainFolloingGuiasOffsetsController : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float sensibilidadRotacionNegativa = 1500f;

			public float sensibilidadRotacionPositiva = 750f;

			public float velDeRecuperacionRotacion = 75f;

			[Tooltip("mod de velocidad de recuperacion cuando no hay penetracion")]
			public float velModDeRecuRotPorNoPenetracion = 20f;

			[Tooltip("mod de velocidad de recuperacion cuando no hay aislamiento")]
			public float velModDeRecuRotPorNoAislada = 5f;

			public float powerDeRecuperacionRotacion = 3f;

			[Range(-90f, 0f)]
			public float minAngle = -45f;

			[Range(0f, 90f)]
			public float maxAngle = 60f;

			public float sensibilidadPosicionNegativa = 0.425f;

			public float sensibilidadPosicionPositiva = 0.2125f;

			public float velDeRecuperacionPosicion = 0.02125f;

			[Tooltip("mod de velocidad de recuperacion cuando no hay penetracion")]
			public float velModDeRecuPosPorNoPenetracion = 20f;

			[Tooltip("mod de velocidad de recuperacion cuando no hay aislamiento")]
			public float velModDeRecuPosPorNoAislada = 5f;

			public float powerDeRecuperacionPosicion = 3f;

			[Range(-0.05f, 0f)]
			public float minForward = -0.003f;

			[Range(0f, 0.05f)]
			public float maxForward = 0.015f;
		}

		public bool updateLabioPositionOffset = true;

		public bool updateLabioRotationOffset = true;

		private LabiosChainFolloingGuias m_LabiosChainFolloingGuias;

		private BocaHole m_hole;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentRotationOffset;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentForwardOffset;

		public Config config = new Config();

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastDeep;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_lastSelladoState;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentWeight;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentModDeRecuperacionPorSelladoRot;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentModDeRecuperacionPorSelladoPos;

		private float m_lastFrameWeight;

		private LabiosSuckPose m_LabiosSuckPose;

		private Boca m_boca;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.yieldFixedUpdate2;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.afterFixedUpdates3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_boca = GetComponentInParent<Boca>();
			m_LabiosChainFolloingGuias = GetComponent<LabiosChainFolloingGuias>();
			m_LabiosSuckPose = GetComponent<LabiosSuckPose>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hole = GetComponentInChildren<BocaHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			float num = 0f;
			if (m_hole.penetraciones.isPenetratedByAny)
			{
				num = m_hole.penetraciones.currentHits.primero.penis.penetratingWorldLength / m_hole.worldScaleReal;
			}
			bool presionEstaAislada = m_boca.presionEstaAislada;
			m_currentWeight = m_boca.aisladoWeight;
			try
			{
				float num2 = -1f * (num - m_lastDeep) * m_currentWeight;
				bool flag = num >= m_lastDeep;
				m_currentRotationOffset += num2 * (flag ? config.sensibilidadRotacionPositiva : config.sensibilidadRotacionNegativa);
				m_currentRotationOffset = Mathf.Clamp(m_currentRotationOffset, config.minAngle, config.maxAngle);
				float value = 1f - MathfExtension.InverseLerpAlMedio(config.minAngle, 0f, config.maxAngle, m_currentRotationOffset);
				value = Mathf.Clamp(value, 0.001f, 1f);
				value = value.OutPow(config.powerDeRecuperacionRotacion);
				float a = ((num == 0f) ? config.velModDeRecuRotPorNoPenetracion : 1f);
				a = Mathf.Max(a, m_currentModDeRecuperacionPorSelladoRot);
				m_currentRotationOffset = Mathf.MoveTowardsAngle(m_currentRotationOffset, 0f, config.velDeRecuperacionRotacion * a * value * Time.fixedDeltaTime);
				m_currentForwardOffset += num2 * (flag ? config.sensibilidadPosicionPositiva : config.sensibilidadPosicionNegativa);
				m_currentForwardOffset = Mathf.Clamp(m_currentForwardOffset, config.minForward, config.maxForward);
				float value2 = 1f - MathfExtension.InverseLerpAlMedio(config.minForward, 0f, config.maxForward, m_currentForwardOffset);
				value2 = Mathf.Clamp(value2, 0.001f, 1f);
				value2 = value2.OutPow(config.powerDeRecuperacionPosicion);
				float a2 = ((num == 0f) ? config.velModDeRecuPosPorNoPenetracion : 1f);
				a2 = Mathf.Max(a2, m_currentModDeRecuperacionPorSelladoPos);
				m_currentForwardOffset = Mathf.MoveTowardsAngle(m_currentForwardOffset, 0f, config.velDeRecuperacionPosicion * a2 * value2 * Time.fixedDeltaTime);
			}
			finally
			{
				m_lastSelladoState = presionEstaAislada;
				m_lastDeep = num;
				if (updateLabioRotationOffset)
				{
					m_LabiosChainFolloingGuias.localRotationOffset.x = m_currentRotationOffset;
				}
				if (updateLabioPositionOffset)
				{
					m_LabiosChainFolloingGuias.localFromBocaPositionOffset.z = m_currentForwardOffset;
				}
			}
		}

		public override void OnUpdateEvent2()
		{
			try
			{
				bool presionEstaAislada = m_boca.presionEstaAislada;
				bool flag = m_currentWeight < m_lastFrameWeight && ((m_lastSelladoState && !presionEstaAislada) || (!m_lastSelladoState && !presionEstaAislada));
				m_currentModDeRecuperacionPorSelladoRot = (flag ? config.velModDeRecuRotPorNoAislada : 1f);
				m_currentModDeRecuperacionPorSelladoPos = (flag ? config.velModDeRecuPosPorNoAislada : 1f);
			}
			finally
			{
				m_lastFrameWeight = m_currentWeight;
			}
		}
	}
}
