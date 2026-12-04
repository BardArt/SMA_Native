using System;
using UnityEngine;

namespace Battlehub.RTHandles
{
	[DefaultExecutionOrder(-65)]
	public class PositionHandleInput : BaseHandleInput
	{
		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode VertexSnappingKey = KeyCode.V;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode VertexSnappingToggleKey = KeyCode.LeftShift;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode SnapToGroundKey;

		protected PositionHandle PositionHandle => (PositionHandle)m_handle;

		protected override void Update()
		{
			base.Update();
			if (m_handle == null || !m_handle.enabled || m_editor.Tools.IsViewing || !m_handle.IsWindowActive || !m_handle.Window.IsPointerOver)
			{
				return;
			}
			PositionHandle.SnapToGround = SnapToGroundAction();
			if (BeginVertexSnappingAction())
			{
				PositionHandle.IsInVertexSnappingMode = true;
				if (VertexSnappingToggleAction())
				{
					m_editor.Tools.IsSnapping = !m_editor.Tools.IsSnapping;
				}
			}
			else if (EndVertexSnappingAction())
			{
				PositionHandle.IsInVertexSnappingMode = false;
			}
		}

		protected virtual bool BeginVertexSnappingAction()
		{
			return false;
		}

		protected virtual bool EndVertexSnappingAction()
		{
			return false;
		}

		protected virtual bool VertexSnappingToggleAction()
		{
			return false;
		}

		protected virtual bool SnapToGroundAction()
		{
			return false;
		}
	}
}
