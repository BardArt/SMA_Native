using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.ImplementationLayer
{
	[RequireComponent(typeof(ISystemaSchedulable))]
	public class DefaultGlobalSystemaUpdater : MonoBehaviour
	{
		private ISystemaSchedulable m_systema;

		private void Awake()
		{
			m_systema = GetComponent<ISystemaSchedulable>();
		}

		private void LateUpdate()
		{
			m_systema.Schedule();
			m_systema.Complete();
		}
	}
}
