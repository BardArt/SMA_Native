using System;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes
{
	[RequireComponent(typeof(BoneStretchedChain))]
	public class HolePointsDataCollector : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class StepData
		{
			private HolePointsDataCollector m_collector;

			private float m_lastDeep;

			public bool entrando;

			public bool justEntered;

			public float localCenterMovement;

			public float localHoleDeepMovement;

			public float localPenisDeepMovementV2;

			public float localApertureChange;

			public float localCenterVelocity;

			public float localHoleDeepVelocity;

			public float localPenisDeepVelocityV2;

			public float localApertureVelocity;

			public StepData(HolePointsDataCollector collector)
			{
				if (collector == null)
				{
					throw new ArgumentNullException("collector", "collector null reference.");
				}
				m_collector = collector;
			}

			public void OnUpdate(float deltaTime)
			{
				float penetratedDepthLocalInternals = m_collector.m_estadoPasado.actualLocal.penetratedDepthLocalInternals;
				try
				{
					entrando = m_lastDeep < penetratedDepthLocalInternals;
					justEntered = m_lastDeep <= 0f && penetratedDepthLocalInternals > 0f;
					UpdateCenterMovement();
					UpdateDeepMovement();
					UpdateApertureChange();
					if (deltaTime != 0f)
					{
						localCenterVelocity = localCenterMovement / deltaTime;
						localHoleDeepVelocity = localHoleDeepMovement / deltaTime;
						localPenisDeepVelocityV2 = localPenisDeepMovementV2 / deltaTime;
						localApertureVelocity = localApertureChange / deltaTime;
					}
					else
					{
						localCenterVelocity = (localHoleDeepVelocity = (localPenisDeepVelocityV2 = (localApertureVelocity = 0f)));
					}
				}
				finally
				{
					m_lastDeep = penetratedDepthLocalInternals;
				}
			}

			private void UpdateDeepMovement()
			{
				float num = Mathf.Abs(m_collector.hole.estadoDePuntos.actualLocal.penetratedDepthLocalInternals - m_collector.m_estadoPasado.actualLocal.penetratedDepthLocalInternals);
				localHoleDeepMovement = num;
				float num2 = Mathf.Abs(m_collector.hole.estadoDePuntos.actualLocal.penisPenetratedDepthLocalInternals - m_collector.m_estadoPasado.actualLocal.penisPenetratedDepthLocalInternals);
				localPenisDeepMovementV2 = num2;
			}

			private void UpdateCenterMovement()
			{
				float num = Vector3.Distance(m_collector.hole.estadoDePuntos.centroDePuntos.centroLocal, m_collector.m_estadoPasado.centroDePuntos.centroLocal);
				localCenterMovement = num;
			}

			private void UpdateApertureChange()
			{
				float num = Mathf.Abs(m_collector.hole.estadoDePuntos.actualLocal.maxLimpiaLocalInternals - m_collector.m_estadoPasado.actualLocal.maxLimpiaLocalInternals);
				localApertureChange = num;
			}
		}

		[Serializable]
		public struct Estado
		{
			public float DeepMovementHole;

			public float DeepMovementPenis;

			public float Aperture;

			public void LoadAI(BoneStretchedChain hole)
			{
				DeepMovementHole = hole.estadoDePuntos.actualLocal.penetratedDepthLocalInternals;
				DeepMovementPenis = hole.estadoDePuntos.actualLocal.penisPenetratedDepthLocalInternals;
				Aperture = hole.estadoDePuntos.actualLocal.maxLimpiaLocalInternals;
			}

			public void LoadReal(BoneStretchedChain hole)
			{
				DeepMovementHole = hole.estadoDePuntos.actualLocal.penetratedDepthLocalInternals;
				DeepMovementPenis = hole.estadoDePuntos.actualLocal.penisPenetratedDepthLocalInternals;
				Aperture = hole.estadoDePuntos.actualLocal.maxLocalInternals;
			}

			public void Promediar(ref Estado actual, float duracion, float deltaTime)
			{
				if (duracion <= 0f)
				{
					DeepMovementHole = actual.DeepMovementHole;
					DeepMovementPenis = actual.DeepMovementPenis;
					Aperture = actual.Aperture;
				}
				else if (!(deltaTime <= 0f))
				{
					float t = deltaTime / duracion;
					DeepMovementHole = Mathf.Lerp(DeepMovementHole, actual.DeepMovementHole, t);
					DeepMovementPenis = Mathf.Lerp(DeepMovementPenis, actual.DeepMovementPenis, t);
					Aperture = Mathf.Lerp(Aperture, actual.Aperture, t);
				}
			}

			public void PromediarAumentante(ref Estado actual, ref Estado promedio, float duracion, float deltaTime)
			{
				if (duracion <= 0f)
				{
					promedio.DeepMovementHole = actual.DeepMovementHole;
					promedio.DeepMovementPenis = actual.DeepMovementPenis;
					promedio.Aperture = actual.Aperture;
				}
				else if (!(deltaTime <= 0f))
				{
					if (DeepMovementHole < promedio.DeepMovementHole)
					{
						DeepMovementHole = promedio.DeepMovementHole;
					}
					if (DeepMovementPenis < promedio.DeepMovementPenis)
					{
						DeepMovementPenis = promedio.DeepMovementPenis;
					}
					if (Aperture < promedio.Aperture)
					{
						Aperture = promedio.Aperture;
					}
				}
			}
		}

		private BoneStretchedChain m_hole;

		[SerializeField]
		private BoneStretchedChain.EstadoDePuntos m_estadoPasado;

		[SerializeField]
		private StepData m_StepData;

		[SerializeField]
		private Estado m_ActualAI;

		[SerializeField]
		private Estado m_ActualReal;

		[SerializeField]
		private Estado m_PromedioData;

		[SerializeField]
		private Estado m_PromedioAumentanteData;

		[SerializeField]
		private float m_PromedioDataTotal;

		private Vector3 m_worldOutHoleDirection;

		private Vector3 m_worldUpHoleDirection;

		private Vector3 m_worldEntradaPosition;

		private bool m_isFirst = true;

		public sealed override int updateEvent1Index => 48;

		public BoneStretchedChain hole
		{
			get
			{
				if (m_hole != null)
				{
					return m_hole;
				}
				m_hole = GetComponent<BoneStretchedChain>();
				return m_hole;
			}
		}

		public BoneStretchedChain.EstadoDePuntos estadoActual => hole.estadoDePuntos;

		public StepData stepData => m_StepData;

		public Estado actualAI => m_ActualAI;

		public Estado actualReal => m_ActualReal;

		public float anchuraPromedioAumentante => m_PromedioAumentanteData.Aperture;

		public Vector3 worldOutHoleDirection => m_worldOutHoleDirection;

		public Vector3 worldUpHoleDirection => m_worldUpHoleDirection;

		public Vector3 worldEntradaPosition => m_worldEntradaPosition;

		public event Action<HolePointsDataCollector> updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_hole = GetComponent<BoneStretchedChain>();
			m_StepData = new StepData(this);
			if (!m_hole.isStared)
			{
				m_hole.stared += M_Hole_stared;
			}
			else
			{
				M_Hole_stared(m_hole);
			}
		}

		private void M_Hole_stared(object obj)
		{
			m_estadoPasado = new BoneStretchedChain.EstadoDePuntos(m_hole);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		public override void OnUpdateEvent1()
		{
			if (m_hole.isStared)
			{
				if (m_isFirst)
				{
					m_isFirst = false;
					m_hole.estadoDePuntos.CopiarA(m_estadoPasado);
				}
				float deltaTime = Time.deltaTime;
				m_ActualAI.LoadAI(m_hole);
				m_ActualReal.LoadReal(m_hole);
				m_PromedioData.Promediar(ref m_ActualAI, m_PromedioDataTotal, deltaTime);
				m_PromedioAumentanteData.PromediarAumentante(ref m_ActualAI, ref m_PromedioData, m_PromedioDataTotal, deltaTime);
				m_PromedioDataTotal += deltaTime;
				m_PromedioDataTotal = Mathf.Clamp(0f, 30f, m_PromedioDataTotal);
				m_StepData.OnUpdate(deltaTime);
				this.updated?.Invoke(this);
				m_hole.estadoDePuntos.CopiarA(m_estadoPasado);
				m_worldOutHoleDirection = m_hole.worldOutHoleDirection;
				m_worldUpHoleDirection = m_hole.worldUpHoleDirection;
				m_worldEntradaPosition = m_hole.entrada.position;
			}
		}
	}
}
