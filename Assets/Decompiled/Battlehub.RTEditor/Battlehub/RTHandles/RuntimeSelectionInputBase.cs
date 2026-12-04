using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Battlehub.RTCommon;
using UnityEngine;

namespace Battlehub.RTHandles
{
	[DefaultExecutionOrder(-60)]
	public class RuntimeSelectionInputBase : MonoBehaviour
	{
		protected RuntimeSelectionComponent m_component;

		private bool m_isPointerPressed;

		protected SMAActions m_actions;

		public SMAActions.EditPoseActions acciones => m_actions.EditPose;

		protected virtual void Awake()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void LateUpdate()
		{
			if (!m_component.IsWindowActive || !m_component.Window.IsPointerOver)
			{
				m_isPointerPressed = false;
				return;
			}
			BeginSelectAction();
			if (SelectAction())
			{
				SelectGO();
			}
		}

		protected virtual void SelectGO()
		{
			RuntimeTools tools = m_component.Editor.Tools;
			IRuntimeSelection selection = m_component.Selection;
			if ((!(tools.ActiveTool != null) || !(tools.ActiveTool != m_component.BoxSelection)) && !tools.IsViewing && selection.Enabled)
			{
				OnSelectGO();
			}
		}

		protected virtual void OnSelectGO()
		{
			m_component.SelectGO(multiselect: false, allowUnselect: false);
		}

		protected virtual void SelectAll()
		{
			m_component.SelectAll();
		}

		protected virtual void Start()
		{
			m_actions = Singleton<SMAInputSytem>.instance.controls;
			m_component = GetComponent<RuntimeSelectionComponent>();
		}

		protected virtual void BeginSelectAction()
		{
			if (acciones.SelectBone.WasPressedThisFrame())
			{
				m_isPointerPressed = true;
			}
		}

		protected virtual bool SelectAction()
		{
			int num;
			if (m_isPointerPressed)
			{
				num = (acciones.SelectBone.WasReleasedThisFrame() ? 1 : 0);
				if (num != 0)
				{
					m_isPointerPressed = false;
				}
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}
	}
}
