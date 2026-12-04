using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointConnectorAnchorAdmin : BaseJointAdminNoUpdateEvent<JointConnectorAnchorAdmin.Configuracion>
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			public bool recalculateAnchorToInitialLocalPosition = true;
		}

		private Vector3 m_initialLocalPosition;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_initialLocalPosition = base.thisRigidbody.transform.localPosition;
		}

		protected override void OnFix()
		{
			if (base.configuracion.recalculateAnchorToInitialLocalPosition)
			{
				try
				{
					base.joint.autoConfigureConnectedAnchor = false;
					base.joint.connectedAnchor = Vector3.zero;
					base.thisRigidbody.transform.localPosition = m_initialLocalPosition;
					base.joint.autoConfigureConnectedAnchor = true;
				}
				catch (Exception)
				{
					throw;
				}
			}
		}
	}
}
