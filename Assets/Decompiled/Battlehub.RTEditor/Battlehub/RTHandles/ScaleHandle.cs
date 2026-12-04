using Battlehub.RTCommon;
using UnityEngine;

namespace Battlehub.RTHandles
{
	[DefaultExecutionOrder(2)]
	public class ScaleHandle : BaseHandle
	{
		public bool AbsoluteGrid;

		public float GridSize = 0.1f;

		public Vector3 MinScale = new Vector3(float.MinValue, float.MinValue, float.MinValue);

		private Vector3 m_prevPoint;

		private Matrix4x4 m_matrix;

		private Matrix4x4 m_inverse;

		private Vector3 m_roundedScale;

		private Vector3 m_scale;

		private Vector3[] m_refScales;

		private float m_screenScale;

		private RTHDrawingSettings m_settings = new RTHDrawingSettings();

		public override bool SnapToGrid
		{
			get
			{
				return AbsoluteGrid;
			}
			set
			{
				AbsoluteGrid = value;
			}
		}

		public override float SizeOfGrid
		{
			get
			{
				return GridSize;
			}
			set
			{
				GridSize = value;
			}
		}

		public override RuntimeTool Tool => RuntimeTool.Scale;

		protected override float CurrentGridUnitSize => SizeOfGrid;

		protected override void Awake()
		{
			base.Awake();
			m_scale = Vector3.one;
			m_roundedScale = m_scale;
		}

		protected override bool OnBeginDrag()
		{
			if (!base.OnBeginDrag())
			{
				return false;
			}
			if (SelectedAxis == RuntimeHandleAxis.Free)
			{
				DragPlane = GetDragPlane(Vector3.zero);
			}
			else if (SelectedAxis == RuntimeHandleAxis.None)
			{
				return false;
			}
			m_refScales = new Vector3[ActiveTargets.Length];
			for (int i = 0; i < m_refScales.Length; i++)
			{
				Quaternion quaternion = ((PivotRotation == RuntimePivotRotation.Global) ? ActiveTargets[i].rotation : Quaternion.identity);
				m_refScales[i] = quaternion * ActiveTargets[i].localScale;
			}
			Vector3 axis = Vector3.zero;
			switch (SelectedAxis)
			{
			case RuntimeHandleAxis.X:
				axis = Vector3.right;
				break;
			case RuntimeHandleAxis.Y:
				axis = Vector3.up;
				break;
			case RuntimeHandleAxis.Z:
				axis = Vector3.forward;
				break;
			}
			DragPlane = GetDragPlane(axis);
			bool pointOnDragPlane = GetPointOnDragPlane(Window.Pointer, out m_prevPoint);
			if (!pointOnDragPlane)
			{
				SelectedAxis = RuntimeHandleAxis.None;
			}
			return pointOnDragPlane;
		}

		protected override void OnDrag()
		{
			base.OnDrag();
			if (!GetPointOnDragPlane(Window.Pointer, out var point))
			{
				return;
			}
			Vector3 vector = m_inverse.MultiplyVector((point - m_prevPoint) / m_screenScale);
			float magnitude = vector.magnitude;
			if (SelectedAxis == RuntimeHandleAxis.X)
			{
				vector.y = (vector.z = 0f);
				if (LockObject == null || !LockObject.ScaleX)
				{
					m_scale.x += Mathf.Sign(vector.x) * magnitude;
				}
			}
			else if (SelectedAxis == RuntimeHandleAxis.Y)
			{
				vector.x = (vector.z = 0f);
				if (LockObject == null || !LockObject.ScaleY)
				{
					m_scale.y += Mathf.Sign(vector.y) * magnitude;
				}
			}
			else if (SelectedAxis == RuntimeHandleAxis.Z)
			{
				vector.x = (vector.y = 0f);
				if (LockObject == null || !LockObject.ScaleZ)
				{
					m_scale.z += Mathf.Sign(vector.z) * magnitude;
				}
			}
			if (SelectedAxis == RuntimeHandleAxis.Free)
			{
				float num = Mathf.Sign(vector.x + vector.y);
				if (LockObject != null)
				{
					if (!LockObject.ScaleX)
					{
						m_scale.x += num * magnitude;
					}
					if (!LockObject.ScaleY)
					{
						m_scale.y += num * magnitude;
					}
					if (!LockObject.ScaleZ)
					{
						m_scale.z += num * magnitude;
					}
				}
				else
				{
					m_scale.x += num * magnitude;
					m_scale.y += num * magnitude;
					m_scale.z += num * magnitude;
				}
			}
			if (SnapToGrid)
			{
				for (int i = 0; i < m_refScales.Length; i++)
				{
					Quaternion rotation = ((PivotRotation == RuntimePivotRotation.Global) ? Targets[i].rotation : Quaternion.identity);
					float num2 = base.EffectiveGridUnitSize * 2f;
					m_roundedScale = Vector3.Scale(m_refScales[i], m_scale);
					if ((double)base.EffectiveGridUnitSize > 0.01)
					{
						m_roundedScale.x = (float)Mathf.RoundToInt(m_roundedScale.x / num2) * num2;
						m_roundedScale.y = (float)Mathf.RoundToInt(m_roundedScale.y / num2) * num2;
						m_roundedScale.z = (float)Mathf.RoundToInt(m_roundedScale.z / num2) * num2;
					}
					Vector3 localScale = Quaternion.Inverse(rotation) * m_roundedScale;
					localScale.x = Mathf.Max(MinScale.x, localScale.x);
					localScale.y = Mathf.Max(MinScale.y, localScale.y);
					localScale.z = Mathf.Max(MinScale.z, localScale.z);
					ActiveTargets[i].localScale = localScale;
				}
				if (Model != null)
				{
					Model.SetScale(m_scale);
				}
			}
			else
			{
				m_roundedScale = m_scale;
				if ((double)base.EffectiveGridUnitSize > 0.01)
				{
					m_roundedScale.x = (float)Mathf.RoundToInt(m_roundedScale.x / base.EffectiveGridUnitSize) * base.EffectiveGridUnitSize;
					m_roundedScale.y = (float)Mathf.RoundToInt(m_roundedScale.y / base.EffectiveGridUnitSize) * base.EffectiveGridUnitSize;
					m_roundedScale.z = (float)Mathf.RoundToInt(m_roundedScale.z / base.EffectiveGridUnitSize) * base.EffectiveGridUnitSize;
				}
				if (Model != null)
				{
					Model.SetScale(m_roundedScale);
				}
				for (int j = 0; j < m_refScales.Length; j++)
				{
					Vector3 localScale2 = Quaternion.Inverse((PivotRotation == RuntimePivotRotation.Global) ? Targets[j].rotation : Quaternion.identity) * Vector3.Scale(m_refScales[j], m_roundedScale);
					localScale2.x = Mathf.Max(MinScale.x, localScale2.x);
					localScale2.y = Mathf.Max(MinScale.y, localScale2.y);
					localScale2.z = Mathf.Max(MinScale.z, localScale2.z);
					ActiveTargets[j].localScale = localScale2;
				}
			}
			m_prevPoint = point;
		}

		protected override void OnDrop()
		{
			base.OnDrop();
			m_scale = Vector3.one;
			m_roundedScale = m_scale;
			if (Model != null)
			{
				Model.SetScale(m_roundedScale);
			}
		}

		protected override void RefreshCommandBuffer(IRTECamera camera)
		{
			m_settings.Position = base.Target.position;
			m_settings.Rotation = Rotation;
			m_settings.Scale = m_roundedScale;
			m_settings.SelectedAxis = SelectedAxis;
			m_settings.LockObject = LockObject;
			Appearance.DoScaleHandle(camera.CommandBuffer, camera.Camera, m_settings);
		}

		public override RuntimeHandleAxis HitTest(out float distance)
		{
			m_screenScale = RuntimeHandlesComponent.GetScreenScale(base.transform.position, Window.Camera) * Appearance.HandleScale;
			m_matrix = Matrix4x4.TRS(base.transform.position, Rotation, Appearance.InvertZAxis ? new Vector3(1f, 1f, -1f) : Vector3.one);
			m_inverse = m_matrix.inverse;
			if (Model != null)
			{
				return Model.HitTest(Window.Pointer, out distance);
			}
			return Appearance.HitTestScaleHandle(Window.Camera, Window.Pointer, m_settings, out distance);
		}
	}
}
