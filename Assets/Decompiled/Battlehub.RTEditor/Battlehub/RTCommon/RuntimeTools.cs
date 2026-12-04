using UnityEngine;

namespace Battlehub.RTCommon
{
	public class RuntimeTools
	{
		private RuntimeTool m_current;

		private RuntimePivotMode m_pivotMode;

		private RuntimePivotRotation m_pivotRotation;

		private bool m_isViewing;

		private bool m_showSelectionGizmos;

		private bool m_showGizmos;

		private bool m_autoFocus;

		private bool m_unitSnapping;

		private bool m_isSnapping;

		private SnappingMode m_snappingMode = SnappingMode.Vertex;

		private Object m_activeTool;

		public LockObject m_lockAxes;

		private object m_custom;

		private bool m_isBoxSelectionEnabled = true;

		public bool IsViewing
		{
			get
			{
				return m_isViewing;
			}
			set
			{
				if (m_isViewing != value)
				{
					m_isViewing = value;
					if (m_isViewing)
					{
						ActiveTool = null;
					}
					if (this.IsViewingChanged != null)
					{
						this.IsViewingChanged();
					}
				}
			}
		}

		public bool ShowSelectionGizmos
		{
			get
			{
				return m_showSelectionGizmos;
			}
			set
			{
				if (m_showSelectionGizmos != value)
				{
					m_showSelectionGizmos = value;
					if (this.ShowSelectionGizmosChanged != null)
					{
						this.ShowSelectionGizmosChanged();
					}
				}
			}
		}

		public bool ShowGizmos
		{
			get
			{
				return m_showGizmos;
			}
			set
			{
				if (m_showGizmos != value)
				{
					m_showGizmos = value;
					if (this.ShowGizmosChanged != null)
					{
						this.ShowGizmosChanged();
					}
				}
			}
		}

		public bool AutoFocus
		{
			get
			{
				return m_autoFocus;
			}
			set
			{
				if (m_autoFocus != value)
				{
					m_autoFocus = value;
					if (this.AutoFocusChanged != null)
					{
						this.AutoFocusChanged();
					}
				}
			}
		}

		public bool UnitSnapping
		{
			get
			{
				return m_unitSnapping;
			}
			set
			{
				if (m_unitSnapping != value)
				{
					m_unitSnapping = value;
					if (this.UnitSnappingChanged != null)
					{
						this.UnitSnappingChanged();
					}
				}
			}
		}

		public bool IsSnapping
		{
			get
			{
				return m_isSnapping;
			}
			set
			{
				if (m_isSnapping != value)
				{
					m_isSnapping = value;
					if (this.IsSnappingChanged != null)
					{
						this.IsSnappingChanged();
					}
				}
			}
		}

		public SnappingMode SnappingMode
		{
			get
			{
				return m_snappingMode;
			}
			set
			{
				if (m_snappingMode != value)
				{
					m_snappingMode = value;
					if (this.SnappingModeChanged != null)
					{
						this.SnappingModeChanged();
					}
				}
			}
		}

		public Object ActiveTool
		{
			get
			{
				return m_activeTool;
			}
			set
			{
				m_activeTool = value;
			}
		}

		public LockObject LockAxes
		{
			get
			{
				return m_lockAxes;
			}
			set
			{
				if (m_lockAxes != value)
				{
					m_lockAxes = value;
					if (this.LockAxesChanged != null)
					{
						this.LockAxesChanged();
					}
				}
			}
		}

		public RuntimeTool Current
		{
			get
			{
				return m_current;
			}
			set
			{
				if (m_current != value)
				{
					if (this.ToolChanging != null)
					{
						this.ToolChanging(value, null);
					}
					m_current = value;
					if (m_current != RuntimeTool.Custom)
					{
						m_isBoxSelectionEnabled = true;
					}
					m_custom = null;
					if (this.ToolChanged != null)
					{
						this.ToolChanged();
					}
				}
			}
		}

		public object Custom
		{
			get
			{
				return m_custom;
			}
			set
			{
				if (m_custom != value)
				{
					if (this.ToolChanging != null)
					{
						this.ToolChanging(RuntimeTool.Custom, value);
					}
					m_current = RuntimeTool.Custom;
					m_custom = value;
					if (this.ToolChanged != null)
					{
						this.ToolChanged();
					}
				}
			}
		}

		public bool IsBoxSelectionEnabled
		{
			get
			{
				return m_isBoxSelectionEnabled;
			}
			set
			{
				m_isBoxSelectionEnabled = value;
			}
		}

		public RuntimePivotRotation PivotRotation
		{
			get
			{
				return m_pivotRotation;
			}
			set
			{
				if (m_pivotRotation != value)
				{
					if (this.PivotRotationChanging != null)
					{
						this.PivotRotationChanging();
					}
					m_pivotRotation = value;
					if (this.PivotRotationChanged != null)
					{
						this.PivotRotationChanged();
					}
				}
			}
		}

		public RuntimePivotMode PivotMode
		{
			get
			{
				return m_pivotMode;
			}
			set
			{
				if (m_pivotMode != value)
				{
					if (this.PivotModeChanging != null)
					{
						this.PivotModeChanging();
					}
					m_pivotMode = value;
					if (this.PivotModeChanged != null)
					{
						this.PivotModeChanged();
					}
				}
			}
		}

		public event RuntimeToolsEvent<RuntimeTool, object> ToolChanging;

		public event RuntimeToolsEvent ToolChanged;

		public event RuntimeToolsEvent PivotRotationChanging;

		public event RuntimeToolsEvent PivotRotationChanged;

		public event RuntimeToolsEvent PivotModeChanging;

		public event RuntimeToolsEvent PivotModeChanged;

		public event RuntimeToolsEvent IsViewingChanged;

		public event RuntimeToolsEvent ShowSelectionGizmosChanged;

		public event RuntimeToolsEvent ShowGizmosChanged;

		public event RuntimeToolsEvent AutoFocusChanged;

		public event RuntimeToolsEvent UnitSnappingChanged;

		public event RuntimeToolsEvent IsSnappingChanged;

		public event RuntimeToolsEvent SnappingModeChanged;

		public event RuntimeToolsEvent LockAxesChanged;

		public RuntimeTools()
		{
			Reset();
		}

		public void Reset()
		{
			ActiveTool = null;
			LockAxes = null;
			Custom = null;
			m_isViewing = false;
			m_isSnapping = false;
			m_showSelectionGizmos = true;
			m_showGizmos = true;
			m_unitSnapping = false;
			m_pivotMode = RuntimePivotMode.Center;
		}
	}
}
