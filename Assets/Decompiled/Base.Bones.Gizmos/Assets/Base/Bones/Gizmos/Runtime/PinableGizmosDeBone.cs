using System;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.Runtime
{
	public class PinableGizmosDeBone : CustomMonobehaviour
	{
		public Material pinnedMat;

		public Material noPinnedMat;

		private LineRenderer m_LineRenderer;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LineRenderer = GetComponent<LineRenderer>();
			if (m_LineRenderer == null)
			{
				throw new ArgumentNullException("m_LineRenderer", "m_LineRenderer null reference.");
			}
		}

		public void SetPinState(bool pinned)
		{
			Material material = (pinned ? pinnedMat : noPinnedMat);
			if (material != m_LineRenderer.sharedMaterial)
			{
				m_LineRenderer.sharedMaterial = material;
			}
		}
	}
}
