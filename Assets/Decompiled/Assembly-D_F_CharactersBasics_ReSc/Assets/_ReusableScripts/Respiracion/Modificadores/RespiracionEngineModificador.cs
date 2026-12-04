using System;

namespace Assets._ReusableScripts.Respiracion.Modificadores
{
	public abstract class RespiracionEngineModificador : CustomUpdatedMonobehaviourBase
	{
		protected RespiracionEngine m_RespiracionEngine;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_RespiracionEngine = GetComponentInParent<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
		}
	}
}
