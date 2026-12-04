using UnityEngine;

namespace Assets.SystemasConstraints._Implementacion
{
	[RequireComponent(typeof(SystemasDeConstraintsScheduler))]
	public class SystemasDeConstraintsDefaultUpdater : MonoBehaviour
	{
		private SystemasDeConstraintsScheduler m_Scheduler;

		private void Awake()
		{
			m_Scheduler = GetComponent<SystemasDeConstraintsScheduler>();
		}

		private void LateUpdate()
		{
			m_Scheduler.Schedule();
			m_Scheduler.Complete();
		}
	}
}
