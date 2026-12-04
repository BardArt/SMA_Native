using System;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chains
{
	[RequireComponent(typeof(Linear7BoneChainBase))]
	public class ChainPointsDataCollector : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class StepData
		{
			private ChainPointsDataCollector m_collector;

			public float localCenterMovement;

			public StepData(ChainPointsDataCollector collector)
			{
				if (collector == null)
				{
					throw new ArgumentNullException("collector", "collector null reference.");
				}
				m_collector = collector;
			}

			public void OnUpdate()
			{
				UpdateCenterMovement();
			}

			private void UpdateCenterMovement()
			{
				float num = Vector3.Distance(m_collector.chain.estadoDePuntos.posicionesLocales.centroDePuntos, m_collector.m_estadoPasado.posicionesLocales.centroDePuntos);
				localCenterMovement = num;
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private Side m_side;

		[SerializeField]
		private Linear7BoneChainBase m_chain;

		[SerializeField]
		private Linear7BoneChainBase.EstadoDePuntos m_estadoPasado;

		[SerializeField]
		private StepData m_StepData;

		private bool m_isFirst = true;

		public sealed override int updateEvent1Index => 48;

		public Side side => m_side;

		public Linear7BoneChainBase chain => m_chain;

		public Linear7BoneChainBase.EstadoDePuntos estadoActual => chain.estadoDePuntos;

		public StepData stepData => m_StepData;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
			m_StepData = new StepData(this);
		}

		public void Init(Linear7BoneChainBase chain, Side side)
		{
			if (chain == null)
			{
				throw new ArgumentNullException("chain", "chain null reference.");
			}
			m_chain = chain;
			m_side = side;
			m_estadoPasado = new Linear7BoneChainBase.EstadoDePuntos(chain);
			Initialize();
			ManualStart();
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				if (m_isFirst)
				{
					m_isFirst = false;
					m_chain.estadoDePuntos.CopiarA(m_estadoPasado);
				}
				m_StepData.OnUpdate();
			}
			finally
			{
				m_chain.estadoDePuntos.CopiarA(m_estadoPasado);
			}
		}
	}
}
