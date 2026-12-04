using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using UnityEngine;

namespace Assets.SystemaMeshColliderBake.Implementation
{
	public class DefaultMeshColliderSystemasUpdater : MonoBehaviour
	{
		private ISystemaSchedulable m_heavy;

		private ISystemaSchedulable m_light;

		private void Awake()
		{
			m_heavy = GetComponentInChildren<SystemaMeshColliderBakerHeavy>();
			m_light = GetComponentInChildren<SystemaMeshColliderBakerLight>();
		}

		private void LateUpdate()
		{
			m_heavy?.Schedule();
			m_light?.Schedule();
			m_light?.Complete();
			m_heavy?.Complete();
		}
	}
}
