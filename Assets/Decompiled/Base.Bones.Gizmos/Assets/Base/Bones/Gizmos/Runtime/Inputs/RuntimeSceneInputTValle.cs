using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts;
using Battlehub.RTCommon;
using Battlehub.RTHandles;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Base.Bones.Gizmos.Runtime.Inputs
{
	[DefaultExecutionOrder(-60)]
	public class RuntimeSceneInputTValle : RuntimeSelectionInputTValle
	{
		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode FocusKey = KeyCode.F;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode RotateKey = KeyCode.Space;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode MoveDownKey = KeyCode.Q;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode MoveUpKey = KeyCode.E;

		[Obsolete("", true)]
		[HideInInspector]
		public MouseButton PanButton = MouseButton.MiddleMouse;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode goingFastKey = KeyCode.LeftShift;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode goingSlowKey = KeyCode.LeftAlt;

		public float RotateXSensitivity = 5f;

		public float RotateYSensitivity = 5f;

		public float MoveZSensitivity = 1f;

		public float FreeMoveSensitivity = 0.25f;

		public float FreeRotateSensitivity = 5f;

		[Obsolete("", true)]
		[HideInInspector]
		public bool SwapLRMB;

		[SerializeField]
		private bool m_beginRotateImmediately = true;

		[SerializeField]
		private bool m_beginFreeMoveImmediately = true;

		private bool m_rotate;

		private bool m_rotateActive;

		private bool m_pan;

		private bool m_freeMove;

		private bool m_freeMoveActive;

		private bool m_isActive;

		private bool m_vertexMotionFix_WaitAFrame;

		protected new SMAActions m_actions;

		public SMAActions.EditPoseCamActions accionesCam => m_actions.EditPoseCam;

		public new SMAActions.EditPoseActions acciones => m_actions.EditPose;

		protected RuntimeSceneComponent SceneComponent => (RuntimeSceneComponent)m_component;

		protected override void Start()
		{
			base.Start();
			m_actions = Singleton<SMAInputSytem>.instance.controls;
			m_component.Editor.ActiveWindowChanged += Editor_ActiveWindowChanged;
		}

		private void OnDisable()
		{
			m_vertexMotionFix_WaitAFrame = false;
		}

		protected virtual bool AllowRotateAction()
		{
			return RotateAction();
		}

		protected virtual bool RotateAction()
		{
			return accionesCam.Orbit.IsPressed();
		}

		protected virtual bool PanAction()
		{
			return accionesCam.Pan.IsPressed();
		}

		protected virtual bool FreeMoveAction()
		{
			return accionesCam.LookAround.IsPressed();
		}

		protected virtual bool FocusAction()
		{
			return accionesCam.FocusCamera.WasPressedThisFrame();
		}

		protected virtual bool FocusActiveAction()
		{
			return false;
		}

		protected virtual bool SnapToGridAction()
		{
			return false;
		}

		protected virtual float SpeedMod()
		{
			float num = 1f;
			if (accionesCam.FlySlower.IsPressed())
			{
				num *= 0.333f;
			}
			if (accionesCam.FlyFaster.IsPressed())
			{
				num *= 3f;
			}
			return num;
		}

		protected virtual Vector2 RotateAxes()
		{
			return accionesCam.Look.ReadValue<Vector2>() * 0.05f;
		}

		protected virtual float ZoomAxis()
		{
			return accionesCam.Zoom.ReadValue<float>() * 0.00083333335f;
		}

		protected virtual Vector3 MoveAxes()
		{
			Vector2 vector = accionesCam.Fly.ReadValue<Vector2>();
			float x = vector.x;
			float y = vector.y;
			float z = 0f;
			if (accionesCam.FlyUp.IsPressed())
			{
				z = 1f;
			}
			else if (accionesCam.FlyDown.IsPressed())
			{
				z = -1f;
			}
			return new Vector3(x, y, z);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (m_component != null && m_component.Editor != null)
			{
				m_component.Editor.ActiveWindowChanged -= Editor_ActiveWindowChanged;
			}
		}

		private void Editor_ActiveWindowChanged(RuntimeWindow deactivatedWindow)
		{
			if (m_component != null)
			{
				if (m_isActive)
				{
					SceneComponent.UpdateCursorState(isPointerOverEditorArea: false, pan: false, rotate: false, freeMove: false);
					m_pan = false;
					m_rotate = false;
					m_freeMove = false;
				}
				m_isActive = m_component.IsWindowActive;
			}
		}

		protected override void LateUpdate()
		{
			if (!m_component.IsWindowActive)
			{
				return;
			}
			if (!m_vertexMotionFix_WaitAFrame)
			{
				m_vertexMotionFix_WaitAFrame = true;
				return;
			}
			bool isPointerOver = m_component.Window.IsPointerOver;
			IInput input = m_component.Editor.Input;
			RuntimeTools tools = m_component.Editor.Tools;
			bool flag = AllowRotateAction();
			bool flag2 = RotateAction() && SceneComponent.CanRotate;
			bool flag3 = PanAction() && SceneComponent.CanPan;
			bool flag4 = FreeMoveAction() && SceneComponent.CanFreeMove;
			if (flag3 && tools.Current != RuntimeTool.View)
			{
				flag2 = false;
			}
			bool flag5 = m_rotate != flag2 && flag2;
			if (flag5 && !isPointerOver)
			{
				flag2 = false;
				flag5 = false;
			}
			bool flag6 = m_rotate != flag2 && !flag2;
			m_rotate = flag2;
			if (!m_rotate)
			{
				m_rotateActive = false;
			}
			bool flag7 = m_pan != flag3 && flag3;
			if (flag7 && !isPointerOver)
			{
				flag3 = false;
			}
			bool flag8 = m_pan != flag3 && !flag3;
			m_pan = flag3;
			bool flag9 = m_freeMove != flag4 && flag4;
			if (flag9 && !isPointerOver)
			{
				flag4 = false;
			}
			bool flag10 = m_freeMove != flag4 && !flag4;
			m_freeMove = flag4;
			if (!m_freeMove)
			{
				m_freeMoveActive = false;
			}
			Vector3 pointerXY = input.GetPointerXY(0);
			tools.IsViewing = m_rotate || m_pan || m_freeMove;
			if (flag7 || flag8 || (flag5 && m_beginRotateImmediately) || flag6 || (flag9 && m_beginFreeMoveImmediately) || flag10)
			{
				SceneComponent.UpdateCursorState(isPointerOverEditorArea: true, m_pan, m_rotate && m_beginRotateImmediately, flag9 && m_beginFreeMoveImmediately);
			}
			float num = SpeedMod();
			float sensivilidadGeneral = Singleton<ConfiguracionGeneralDeInputs>.instance.poseEditingMovement.sensivilidadGeneral;
			float sensivilidadGeneral2 = Singleton<ConfiguracionGeneralDeInputs>.instance.poseEditingRotation.sensivilidadGeneral;
			if (m_freeMove)
			{
				Vector2 vector = RotateAxes() * FreeRotateSensitivity * num * sensivilidadGeneral2;
				Vector3 vector2 = MoveAxes() * FreeMoveSensitivity * num * sensivilidadGeneral;
				float num2 = ZoomAxis();
				SceneComponent.FreeMove(vector, vector2, num2 * MoveZSensitivity * num * sensivilidadGeneral);
				if (!m_freeMoveActive && (vector != Vector2.zero || vector2 != Vector3.zero || num2 != 0f))
				{
					SceneComponent.UpdateCursorState(isPointerOverEditorArea: true, m_pan, m_rotate, m_freeMove);
					m_freeMoveActive = true;
				}
				if (FocusAction())
				{
					if (FocusActiveAction())
					{
						SceneComponent.Focus(FocusMode.AllActive);
					}
					else if (SceneComponent.Selection.activeTransform != null && SceneComponent.Selection.activeTransform.GetComponent<Terrain>() == null)
					{
						SceneComponent.Focus(FocusMode.Selected);
					}
				}
				return;
			}
			if (m_rotate)
			{
				if (flag)
				{
					Vector2 vector3 = RotateAxes();
					float num3 = ZoomAxis();
					SceneComponent.Orbit(vector3.x * RotateXSensitivity * num * sensivilidadGeneral2, vector3.y * RotateYSensitivity * num * sensivilidadGeneral2, num3 * MoveZSensitivity * num * sensivilidadGeneral);
					if (!m_rotateActive && (vector3 != Vector2.zero || num3 != 0f))
					{
						SceneComponent.UpdateCursorState(isPointerOverEditorArea: true, m_pan, m_rotate, m_freeMove);
						m_rotateActive = true;
					}
				}
				else
				{
					Transform transform = m_component.Window.Camera.transform;
					Ray ray = m_component.Window.Pointer;
					SceneComponent.Zoom(ZoomAxis() * MoveZSensitivity * num * sensivilidadGeneral, Quaternion.FromToRotation(Vector3.forward, transform.InverseTransformVector(ray.direction).normalized));
				}
				SceneComponent.FreeMove(Vector2.zero, Vector3.zero, 0f);
				return;
			}
			if (m_pan)
			{
				if (flag7)
				{
					SceneComponent.BeginPan(pointerXY);
				}
				SceneComponent.Pan(pointerXY);
				return;
			}
			SceneComponent.FreeMove(Vector2.zero, Vector3.zero, 0f);
			if (!isPointerOver)
			{
				return;
			}
			SceneComponent.Zoom(ZoomAxis() * MoveZSensitivity * num * sensivilidadGeneral, Quaternion.identity);
			BeginSelectAction();
			if (SelectAction())
			{
				SelectGO();
			}
			if (SnapToGridAction())
			{
				SceneComponent.SnapToGrid();
			}
			if (FocusAction())
			{
				if (FocusActiveAction())
				{
					SceneComponent.Focus(FocusMode.AllActive);
				}
				else if (SceneComponent.Selection.activeTransform != null && SceneComponent.Selection.activeTransform.GetComponent<Terrain>() == null)
				{
					SceneComponent.Focus(FocusMode.Selected);
				}
			}
			if (SelectAllAction())
			{
				SceneComponent.SelectAll();
			}
		}
	}
}
