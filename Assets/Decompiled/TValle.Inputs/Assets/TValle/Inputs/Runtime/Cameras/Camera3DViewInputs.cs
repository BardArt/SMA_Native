using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Assets.TValle.Inputs.Runtime.Cameras
{
	[RequireComponent(typeof(Camera))]
	public sealed class Camera3DViewInputs : CustomUpdatedMonobehaviourBase
	{
		public float RotateXSensitivity = 5f;

		public float RotateYSensitivity = 5f;

		public float MoveZSensitivity = 0.25f;

		public float FreeMoveSensitivity = 0.25f;

		public float FreeRotateSensitivity = 5f;

		private bool m_rotate;

		private bool m_rotateActive;

		private bool m_pan;

		private bool m_freeMove;

		private bool m_freeMoveActive;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isPointerPressed;

		[SerializeField]
		private float m_orbitDistance = 0.3f;

		[SerializeField]
		private float m_freeMovementSmoothSpeed;

		[SerializeField]
		private float m_freeRotationSmoothSpeed;

		[SerializeField]
		private float m_zoomSpeed = 1f;

		[SerializeField]
		private Transform m_pivot;

		[SerializeField]
		private Transform m_secondaryPivot;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_targetRotation;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_targetPosition;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_lastMousePosition;

		[ReadOnlyUI]
		[SerializeField]
		private Plane m_dragPlane;

		[ReadOnlyUI]
		[SerializeField]
		private Vector m_selectedPosition;

		private Camera m_Camera;

		private Coroutine m_focusAnimation;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		private Transform camTransform => m_Camera.transform;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
			if (m_pivot == null)
			{
				GameObject gameObject = new GameObject("Pivot");
				gameObject.transform.SetParent(camTransform.parent, worldPositionStays: true);
				gameObject.transform.position = Vector3.zero;
				m_pivot = gameObject.transform;
			}
			if (m_secondaryPivot == null)
			{
				GameObject gameObject2 = new GameObject("SecondaryPivot");
				gameObject2.transform.SetParent(camTransform.parent, worldPositionStays: true);
				gameObject2.transform.position = Vector3.zero;
				m_secondaryPivot = gameObject2.transform;
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_pan = false;
			m_rotate = false;
			m_freeMove = false;
			m_targetRotation = camTransform.rotation;
			m_targetPosition = camTransform.position;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_selectedPosition = default(Vector);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			UnityEngine.Object.Destroy(m_pivot);
			UnityEngine.Object.Destroy(m_secondaryPivot);
		}

		public override void OnUpdateEvent1()
		{
			m_targetPosition = base.transform.position;
			bool flag = !IsPointerOverUIElement();
			PlayerInputProxy instance = Singleton<PlayerInputProxy>.instance;
			InputProxyVirtualesV2 cameraView = instance.cameraView;
			bool heldDown = instance.fire1.heldDown;
			bool flag2 = cameraView.facingPointOfView;
			bool flag3 = instance.fire3.heldDown;
			bool flag4 = instance.fire2.heldDown;
			if (flag3)
			{
				flag2 = false;
			}
			if (m_rotate != flag2 && flag2 && !flag)
			{
				flag2 = false;
			}
			if (m_rotate != flag2)
			{
				_ = !flag2;
			}
			else
				_ = 0;
			m_rotate = flag2;
			if (!m_rotate)
			{
				m_rotateActive = false;
			}
			bool flag5 = m_pan != flag3 && flag3;
			if (flag5 && !flag)
			{
				flag3 = false;
			}
			if (m_pan != flag3)
			{
				_ = !flag3;
			}
			else
				_ = 0;
			m_pan = flag3;
			if (m_freeMove != flag4 && flag4 && !flag)
			{
				flag4 = false;
			}
			if (m_freeMove != flag4)
			{
				_ = !flag4;
			}
			else
				_ = 0;
			m_freeMove = flag4;
			if (!m_freeMove)
			{
				m_freeMoveActive = false;
			}
			Vector3 mousePosition = GetMousePosition();
			float num = SpeedMod(cameraView);
			float sensivilidadGeneral = Singleton<ConfiguracionGeneralDeInputs>.instance.poseEditingMovement.sensivilidadGeneral;
			float sensivilidadGeneral2 = Singleton<ConfiguracionGeneralDeInputs>.instance.poseEditingRotation.sensivilidadGeneral;
			if (m_freeMove)
			{
				Vector2 vector = RotateAxesSingle(cameraView) * FreeRotateSensitivity * num * sensivilidadGeneral2;
				Vector3 vector2 = MoveAxes(cameraView) * FreeMoveSensitivity * num * sensivilidadGeneral;
				float num2 = ZoomAxis(cameraView);
				FreeMove(vector, vector2, num2 * MoveZSensitivity * num * sensivilidadGeneral);
				if (!m_freeMoveActive && (vector != Vector2.zero || vector2 != Vector3.zero || num2 != 0f))
				{
					m_freeMoveActive = true;
				}
				if (FocusAction(cameraView) && m_selectedPosition.isValid)
				{
					Focus();
				}
				return;
			}
			if (m_rotate)
			{
				if (heldDown)
				{
					Vector2 vector3 = RotateAxes(cameraView);
					float num3 = ZoomAxis(cameraView);
					Orbit(vector3.x * RotateXSensitivity * num * sensivilidadGeneral2, vector3.y * RotateYSensitivity * num * sensivilidadGeneral2, num3 * MoveZSensitivity * num * sensivilidadGeneral);
					if (!m_rotateActive && (vector3 != Vector2.zero || num3 != 0f))
					{
						m_rotateActive = true;
					}
				}
				else
				{
					Ray ray = GetRay();
					Zoom(ZoomAxis(cameraView) * MoveZSensitivity * num * sensivilidadGeneral, Quaternion.FromToRotation(Vector3.forward, camTransform.InverseTransformVector(ray.direction).normalized));
				}
				FreeMove(Vector2.zero, Vector3.zero, 0f);
				return;
			}
			if (m_pan)
			{
				if (flag5)
				{
					BeginPan(mousePosition);
				}
				Pan(mousePosition);
				return;
			}
			FreeMove(Vector2.zero, Vector3.zero, 0f);
			if (flag)
			{
				Zoom(ZoomAxis(cameraView) * MoveZSensitivity * num * sensivilidadGeneral, Quaternion.identity);
				BeginSelectAction(instance.fire1);
				if (SelectAction(instance.fire1))
				{
					SelectGO();
				}
				if (FocusAction(cameraView) && m_selectedPosition.isValid)
				{
					Focus();
				}
			}
		}

		public void FreeMove(Vector2 rotate, Vector3 move, float forward)
		{
			Transform transform = m_Camera.transform;
			m_targetRotation = Quaternion.Inverse(Quaternion.Euler(rotate.y, 0f, 0f) * Quaternion.Inverse(m_targetRotation) * Quaternion.Euler(0f, 0f - rotate.x, 0f));
			if (m_freeRotationSmoothSpeed <= 0f)
			{
				transform.rotation = m_targetRotation;
			}
			else if (!MathfExtension.Approximately(transform.rotation, m_targetRotation))
			{
				transform.rotation = Quaternion.Slerp(transform.rotation, m_targetRotation, m_freeRotationSmoothSpeed * Time.deltaTime);
			}
			Vector3 vector = Vector3.zero;
			if (m_Camera.orthographic)
			{
				if (Mathf.Approximately(move.y, 0f))
				{
					move.y = forward;
				}
				else
				{
					move.y /= 10f;
				}
				if (!Mathf.Approximately(move.y, 0f))
				{
					Vector3 position = transform.position;
					Zoom(move.y, Quaternion.identity);
					vector = transform.position - position;
					transform.position = position;
					move.y = 0f;
				}
			}
			else if (Mathf.Approximately(move.y, 0f))
			{
				move.y = forward * 20f;
			}
			m_targetPosition = m_targetPosition + vector + transform.forward * move.y + transform.right * move.x + transform.up * move.z;
			if (m_freeMovementSmoothSpeed <= 0f)
			{
				transform.position = m_targetPosition;
			}
			else if (!MathfExtension.Approximately(m_targetPosition, transform.position))
			{
				Vector3 position2 = Vector3.Lerp(transform.position, m_targetPosition, m_freeMovementSmoothSpeed * Time.deltaTime);
				transform.position = position2;
			}
			Vector3 vector2 = transform.position + transform.forward * m_orbitDistance;
			m_secondaryPivot.position += vector2 - m_pivot.position;
			m_pivot.position = vector2;
		}

		public void Zoom(float deltaZ, Quaternion rotation)
		{
			Zoom(deltaZ, rotation, 0.0001f);
		}

		public void Zoom(float deltaZ, Quaternion rotation, float epsilonSq)
		{
			Camera camera = m_Camera;
			if (camera.orthographic)
			{
				camera.orthographicSize -= deltaZ * camera.orthographicSize;
				if (camera.orthographicSize < 0.01f)
				{
					camera.orthographicSize = 0.01f;
				}
				return;
			}
			Vector3 vector = rotation * Vector3.forward * deltaZ;
			vector *= Mathf.Max(m_zoomSpeed, Mathf.Abs(m_orbitDistance));
			Transform transform = camTransform;
			m_orbitDistance -= vector.z;
			vector.z = 0f;
			Vector3 vector2 = new Vector3(0f, 0f, 0f - m_orbitDistance);
			m_targetPosition = transform.TransformVector(vector) + transform.rotation * vector2 + m_pivot.position;
			if (!MathfExtension.Approximately(m_targetPosition, transform.position, epsilonSq))
			{
				transform.position = m_targetPosition;
			}
		}

		public void Orbit(float deltaX, float deltaY, float deltaZ)
		{
			if (deltaX != 0f || deltaY != 0f || deltaZ != 0f)
			{
				Transform obj = camTransform;
				m_targetRotation = Quaternion.Inverse(Quaternion.Euler(deltaY, 0f, 0f) * Quaternion.Inverse(m_targetRotation) * Quaternion.Euler(0f, 0f - deltaX, 0f));
				obj.rotation = m_targetRotation;
				Zoom(deltaZ, Quaternion.identity, 0f);
			}
		}

		public void BeginPan(Vector3 mousePosition)
		{
			m_lastMousePosition = mousePosition;
			if (Physics.Raycast(GetRay(), out var hitInfo))
			{
				m_dragPlane = new Plane(-camTransform.forward, hitInfo.point);
				return;
			}
			Plane dragPlane = new Plane(Vector3.up, Vector3.zero);
			Ray ray = GetRay();
			if (dragPlane.Raycast(ray, out var enter))
			{
				m_dragPlane = dragPlane;
				m_dragPlane = new Plane(-camTransform.forward, ray.GetPoint(enter));
			}
			else
			{
				m_dragPlane = new Plane(-camTransform.forward, camTransform.position + camTransform.forward * 10f);
			}
		}

		public void Focus()
		{
			if (m_selectedPosition.isValid)
			{
				Bounds bounds = CalculateBounds(m_selectedPosition.referencia);
				if (bounds.extents == Vector3.zero)
				{
					bounds.extents = Vector3.one * 0.5f;
				}
				float objSize = Mathf.Max(bounds.extents.y, bounds.extents.x, bounds.extents.z) * 2f;
				Focus(bounds.center, objSize);
				m_secondaryPivot.position = m_selectedPosition.ObtenerVectorGlobal();
			}
		}

		public void Focus(Vector3 objPosition, float objSize)
		{
			m_pivot.position = objPosition;
			m_secondaryPivot.position = objPosition;
			float distance;
			if (m_Camera.orthographic)
			{
				distance = m_orbitDistance;
			}
			else
			{
				float num = m_Camera.fieldOfView * (MathF.PI / 180f);
				distance = Mathf.Abs(objSize / Mathf.Sin(num / 2f));
			}
			Focus(distance, objSize);
		}

		private void Focus(float distance, float objSize)
		{
			if (m_focusAnimation == null)
			{
				m_focusAnimation = StartCoroutine(FocusAnimation(camTransform.position, m_pivot.position - distance * camTransform.forward, m_orbitDistance, distance, m_Camera.orthographicSize, objSize, 0.1f));
			}
		}

		private void SelectGO()
		{
			if (Physics.Raycast(GetRay(), out var hitInfo, float.MaxValue, ConfiguracionGlobal.layersStatic.layerMaskTocableNoTouchingHand, QueryTriggerInteraction.Ignore))
			{
				m_selectedPosition = default(Vector);
				m_selectedPosition.Poblar(Vector.TipoDeVector.punto, hitInfo.point, hitInfo.collider.transform);
			}
			else
			{
				m_selectedPosition = default(Vector);
			}
		}

		public bool IsPointerOverUIElement()
		{
			return IsPointerOverUIElement(GetEventSystemRaycastResults());
		}

		private bool IsPointerOverUIElement(List<RaycastResult> eventSystemRaysastResults)
		{
			for (int i = 0; i < eventSystemRaysastResults.Count; i++)
			{
				if (eventSystemRaysastResults[i].gameObject.layer == ConfiguracionGlobal.layersStatic.ui)
				{
					return true;
				}
			}
			return false;
		}

		private static List<RaycastResult> GetEventSystemRaycastResults()
		{
			List<RaycastResult> list = new List<RaycastResult>();
			if (EventSystem.current == null)
			{
				return list;
			}
			PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
			pointerEventData.position = GetMousePosition();
			EventSystem.current.RaycastAll(pointerEventData, list);
			return list;
		}

		public void Pan(Vector3 mousePosition)
		{
			if (GetPointOnDragPlane(mousePosition, out var point) && GetPointOnDragPlane(m_lastMousePosition, out var point2))
			{
				Vector3 vector = point - point2;
				m_lastMousePosition = mousePosition;
				camTransform.position -= vector;
				m_pivot.position -= vector;
				m_secondaryPivot.position -= vector;
				m_targetPosition = camTransform.position;
			}
		}

		private IEnumerator FocusAnimation(Vector3 fromCamPosition, Vector3 toCamPosition, float fromCamOrbitDistance, float toCamOrbitDistance, float fromCamorthOgraphicSize, float toCamOrthographicSize, float duration)
		{
			float timepo = 0f;
			do
			{
				float t = EaseOutCubic(timepo / duration);
				Vector3 vector = Vector3.Lerp(fromCamPosition, toCamPosition, t);
				float orbitDistance = Mathf.Lerp(fromCamOrbitDistance, toCamOrbitDistance, t);
				float orthographicSize = Mathf.Lerp(fromCamorthOgraphicSize, toCamOrthographicSize, t);
				if ((bool)camTransform)
				{
					camTransform.position = vector;
				}
				m_targetPosition = vector;
				m_orbitDistance = orbitDistance;
				m_Camera.orthographicSize = orthographicSize;
				yield return null;
				timepo += Time.deltaTime;
			}
			while (timepo <= duration);
			m_focusAnimation = null;
		}

		private static float EaseOutCubic(float t)
		{
			return (t -= 1f) * t * t + 1f;
		}

		private Bounds CalculateBounds(Transform transform)
		{
			Bounds encapsulated = default(Bounds);
			ExtendedMonoBehaviour.CalculateBounds(transform, ref encapsulated);
			if (encapsulated.center != Vector3.zero)
			{
				return encapsulated;
			}
			return new Bounds(transform.position, Vector3.zero);
		}

		private bool GetPointOnDragPlane(Vector3 mouse, out Vector3 point)
		{
			Ray ray = m_Camera.ScreenPointToRay(mouse);
			if (m_dragPlane.Raycast(ray, out var enter))
			{
				point = ray.GetPoint(enter);
				return true;
			}
			point = Vector3.zero;
			return false;
		}

		private static Vector2 GetMousePosition()
		{
			if (Mouse.current == null)
			{
				return Vector2.zero;
			}
			return Mouse.current.position.ReadValue();
		}

		private Ray GetRay()
		{
			Vector2 mousePosition = GetMousePosition();
			if (!m_Camera.pixelRect.Contains(mousePosition))
			{
				return new Ray(Vector3.up * float.MaxValue, Vector3.up);
			}
			return m_Camera.ScreenPointToRay(mousePosition);
		}

		private float SpeedMod(InputProxyVirtualesV2 inputs)
		{
			float num = 1f;
			if (inputs.goingSlower)
			{
				num *= 0.333f;
			}
			if (inputs.goingFaster)
			{
				num *= 3f;
			}
			return num;
		}

		private Vector2 RotateAxes(InputProxyVirtualesV2 inputs)
		{
			float x = ((Mathf.Abs(inputs.MouseXAxis) > Mathf.Abs(inputs.xAxis)) ? inputs.MouseXAxis : inputs.xAxis);
			float y = ((Mathf.Abs(inputs.MouseYAxis) > Mathf.Abs(inputs.yAxis)) ? inputs.MouseYAxis : inputs.yAxis);
			return new Vector2(x, y);
		}

		private Vector2 RotateAxesSingle(InputProxyVirtualesV2 inputs)
		{
			float mouseXAxis = inputs.MouseXAxis;
			float mouseYAxis = inputs.MouseYAxis;
			return new Vector2(mouseXAxis, mouseYAxis);
		}

		private Vector3 MoveAxes(InputProxyVirtualesV2 inputs)
		{
			float xAxis = inputs.xAxis;
			float yAxis = inputs.yAxis;
			float z = 0f;
			if (inputs.moveCameraUpwards || inputs.riseUp)
			{
				z = 0.5f;
			}
			else if (inputs.moveCameraDownwards || inputs.crouchDown)
			{
				z = -0.5f;
			}
			return new Vector3(xAxis, yAxis, z);
		}

		private float ZoomAxis(InputProxyVirtualesV2 inputs)
		{
			return inputs.wheelAxis;
		}

		private bool FocusAction(InputProxyVirtualesV2 inputs)
		{
			return inputs.focusCamera;
		}

		private void BeginSelectAction(InputProxyFiringV2 inputs)
		{
			if (inputs.clickedDown)
			{
				m_isPointerPressed = true;
			}
		}

		private bool SelectAction(InputProxyFiringV2 inputs)
		{
			int num;
			if (m_isPointerPressed)
			{
				num = (inputs.clickedUp ? 1 : 0);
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
