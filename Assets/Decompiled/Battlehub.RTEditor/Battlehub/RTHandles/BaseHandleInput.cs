using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Battlehub.RTCommon;
using UnityEngine;

namespace Battlehub.RTHandles
{
	[DefaultExecutionOrder(-60)]
	public class BaseHandleInput : MonoBehaviour
	{
		[SerializeField]
		protected BaseHandle m_handle;

		protected IRTE m_editor;

		protected SMAActions m_actions;

		public virtual BaseHandle Handle
		{
			get
			{
				return m_handle;
			}
			set
			{
				m_handle = value;
			}
		}

		public SMAActions.EditPoseCamActions accionesCam => m_actions.EditPoseCam;

		public SMAActions.EditPoseActions acciones => m_actions.EditPose;

		private void OnEnable()
		{
			if (m_handle == null)
			{
				m_handle = GetComponent<BaseHandle>();
			}
			m_editor = m_handle.Editor;
			if (m_editor != null && BeginDragAction())
			{
				m_handle.BeginDrag();
			}
		}

		protected virtual void Start()
		{
			if (m_editor == null)
			{
				m_editor = m_handle.Editor;
			}
		}

		protected virtual void Update()
		{
			if (m_handle == null)
			{
				Object.Destroy(this);
			}
			else if (m_handle.enabled)
			{
				if (BeginDragAction())
				{
					m_handle.BeginDrag();
				}
				else if (EndDragAction())
				{
					m_handle.EndDrag();
				}
				if (m_handle != null && m_handle.IsDragging)
				{
					m_handle.UnitSnapping = UnitSnappingAction();
				}
			}
		}

		private void Awake()
		{
			m_actions = Singleton<SMAInputSytem>.instance.controls;
		}

		protected virtual bool BeginDragAction()
		{
			return acciones.SelectBone.WasPressedThisFrame();
		}

		protected virtual bool EndDragAction()
		{
			return acciones.SelectBone.WasReleasedThisFrame();
		}

		protected virtual bool UnitSnappingAction()
		{
			if (!accionesCam.Snap_Hidden.IsPressed())
			{
				return m_editor.Tools.UnitSnapping;
			}
			return true;
		}
	}
}
