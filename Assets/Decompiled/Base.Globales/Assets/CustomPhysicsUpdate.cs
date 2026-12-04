using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets
{
	public class CustomPhysicsUpdate : Singleton<CustomPhysicsUpdate>
	{
		public delegate void PhysicsUpdateHandler(int fixedUpdateIndex, int fixedUpdateCount, int fixedUpdateRestantes);

		[ReadOnlyUI]
		[SerializeField]
		private int m_pendientes;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_simulating;

		public bool isLastFrameSimulation
		{
			get
			{
				if (m_simulating)
				{
					return m_pendientes == 1;
				}
				return false;
			}
		}

		public event PhysicsUpdateHandler fixedUpdating;

		public event PhysicsUpdateHandler fixedUpdated;

		protected override void InitData(bool esEditorTime)
		{
		}

		private void OnEnable()
		{
			Physics.simulationMode = SimulationMode.Script;
			FixedFrameCounter.instance.puedeContar = false;
			m_pendientes = 0;
		}

		private void OnDisable()
		{
			if (!destroyingCopy)
			{
				Physics.simulationMode = SimulationMode.FixedUpdate;
				if (FixedFrameCounter.instance != null)
				{
					FixedFrameCounter.instance.puedeContar = true;
				}
				m_pendientes = 0;
			}
		}

		private void FixedUpdate()
		{
			m_pendientes++;
		}

		public void Simulate()
		{
			m_simulating = true;
			try
			{
				FixedFrameCounter fixedFrameCounter = FixedFrameCounter.instance;
				int num = -1;
				int pendientes = m_pendientes;
				Physics.SyncTransforms();
				while (m_pendientes > 0)
				{
					num++;
					fixedFrameCounter.count++;
					try
					{
						this.fixedUpdating?.Invoke(num, pendientes, m_pendientes);
						Physics.Simulate(Time.fixedDeltaTime);
						this.fixedUpdated?.Invoke(num, pendientes, m_pendientes - 1);
					}
					finally
					{
						m_pendientes--;
					}
				}
			}
			finally
			{
				m_simulating = false;
			}
		}
	}
}
