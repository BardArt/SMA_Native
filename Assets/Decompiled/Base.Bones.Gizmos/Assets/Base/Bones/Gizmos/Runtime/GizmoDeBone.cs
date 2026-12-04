using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Battlehub.RTCommon;
using Battlehub.RTHandles;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.Runtime
{
	public sealed class GizmoDeBone : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			public bool connectGizmos = true;

			public float defaultRadiusFromLenghtV2 = 0.15f;

			public float defaultBoneRenderWidth = 0.0025f;

			public float defaultLenght = 0.015f;

			public float defaultRadiusV2 = 0.003f;

			public int defaultLayer = ConfiguracionGlobal.layersStatic.transparentFX;

			public float maxColliderRadius = 0.03f;
		}

		[Serializable]
		public class BoneMuscleConfig
		{
			public bool puedeMover = true;

			public bool puedeRotar = true;

			public bool esMusculo;

			public float musclePin;

			public float muscleSpring;

			public float muscleDamper;

			public bool esEffector;

			public bool puedeApoyarse;

			public bool puedeInteractuar;

			public bool puedeReaccionar;
		}

		[SerializeField]
		private LineRenderer m_lineRendererPrefab;

		private GizmosDeSkeleton m_GizmosDeSkeleton;

		[ReadOnlyUI]
		[SerializeField]
		private GizmosDeSkeleton.ModoV2 m_lastMode;

		[ReadOnlyUI]
		[SerializeField]
		private ExposeToEditor m_selectable;

		[ReadOnlyUI]
		[SerializeField]
		private GizmoDeBone[] m_hijos;

		[ReadOnlyUI]
		[SerializeField]
		private List<Collider> m_colliders;

		[ReadOnlyUI]
		[SerializeField]
		private List<LineRenderer> m_lineRendererInstances;

		[SerializeField]
		[ReadOnlyUI]
		private List<PinableGizmosDeBone> m_pinnables;

		private CoroutineCapsule m_checkGizmozDeSkeletonActivados;

		public Config config = new Config();

		public BoneMuscleConfig boneMuscleConfig = new BoneMuscleConfig();

		private IRTE m_editor;

		public IReadOnlyList<PinableGizmosDeBone> pinableGizmosDeBone => m_pinnables;

		public IReadOnlyList<GizmoDeBone> children => m_hijos;

		public bool seleccionado => m_editor.Selection.activeGameObject == base.gameObject;

		public bool boneFueMovido
		{
			get
			{
				if (m_selectable.transformWasMoved)
				{
					return seleccionado;
				}
				return false;
			}
		}

		public ExposeToEditor selectable => m_selectable;

		public GizmosDeSkeleton gizmosDeSkeleton => m_GizmosDeSkeleton;

		public event Action<BaseHandle.BaseHandleTraslatingEvent, BaseHandle, GizmoDeBone> draggingPosition;

		public event Action<BaseHandle.BaseHandleTraslatingEvent, BaseHandle, GizmoDeBone> rotating;

		public event Action<BaseHandle.BaseHandleRecordingEvent, BaseHandle, GizmoDeBone> recordingTransformBegin;

		public event Action<BaseHandle.BaseHandleRecordingEvent, BaseHandle, GizmoDeBone> recordedTransformBegin;

		public event Action<BaseHandle.BaseHandleRecordingEvent, BaseHandle, GizmoDeBone> recordingTransformEnd;

		public event Action<BaseHandle.BaseHandleRecordingEvent, BaseHandle, GizmoDeBone> recordedTransformEnd;

		public event Action<GizmoDeBone> userCambioEffectorConfig;

		public event Action<GizmoDeBone> userActualizoMuscleConfig;

		private void PositionHandle_draggingPosition(Transform arg1, BaseHandle.BaseHandleTraslatingEvent arg2, BaseHandle arg3)
		{
			if (base.isActiveAndEnabled && !(arg1 != base.transform))
			{
				this.draggingPosition?.Invoke(arg2, arg3, this);
			}
		}

		private void RotationHandle_draggingPosition(Transform arg1, BaseHandle.BaseHandleTraslatingEvent arg2, BaseHandle arg3)
		{
			if (base.isActiveAndEnabled && !(arg1 != base.transform))
			{
				this.rotating?.Invoke(arg2, arg3, this);
			}
		}

		private void PositionHandle_recordingTransformBegin(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2)
		{
			if (base.isActiveAndEnabled && seleccionado)
			{
				this.recordingTransformBegin?.Invoke(arg1, arg2, this);
			}
		}

		private void PositionHandle_recordedTransformEnd(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2)
		{
			if (base.isActiveAndEnabled && seleccionado)
			{
				this.recordedTransformEnd?.Invoke(arg1, arg2, this);
			}
		}

		private void RotationHandle_recordingTransformBegin(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2)
		{
			if (base.isActiveAndEnabled && seleccionado)
			{
				this.recordingTransformBegin?.Invoke(arg1, arg2, this);
			}
		}

		private void RotationHandle_recordedTransformEnd(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2)
		{
			if (base.isActiveAndEnabled && seleccionado)
			{
				this.recordedTransformEnd?.Invoke(arg1, arg2, this);
			}
		}

		private void PositionHandle_recordedTransformBegin(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2)
		{
			if (base.isActiveAndEnabled && seleccionado)
			{
				this.recordedTransformBegin?.Invoke(arg1, arg2, this);
			}
		}

		private void PositionHandle_recordingTransformEnd(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2)
		{
			if (base.isActiveAndEnabled && seleccionado)
			{
				this.recordingTransformEnd?.Invoke(arg1, arg2, this);
			}
		}

		private void RotationHandle_recordedTransformBegin(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2)
		{
			if (base.isActiveAndEnabled && seleccionado)
			{
				this.recordedTransformBegin?.Invoke(arg1, arg2, this);
			}
		}

		private void RotationHandle_recordingTransformEnd(BaseHandle.BaseHandleRecordingEvent arg1, BaseHandle arg2)
		{
			if (base.isActiveAndEnabled && seleccionado)
			{
				this.recordingTransformEnd?.Invoke(arg1, arg2, this);
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GizmosDeSkeleton = GetComponentInParent<GizmosDeSkeleton>();
			if (m_GizmosDeSkeleton == null)
			{
				throw new ArgumentNullException("m_GizmosDeSkeleton", "m_GizmosDeSkeleton null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_GizmosDeSkeleton.onFastSwitch += Switch;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_GizmosDeSkeleton == null)
			{
				m_GizmosDeSkeleton.onFastSwitch -= Switch;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_editor = IOC.Resolve<IRTE>();
			if (m_lineRendererPrefab == null)
			{
				throw new ArgumentNullException("m_lineRendererPrefab", "m_lineRendererPrefab null reference.");
			}
			m_hijos = base.transform.FindDeepChildComponents<GizmoDeBone>(ignoreSelfComponent: true);
			m_colliders = new List<Collider>(m_hijos.Length);
			m_lineRendererInstances = new List<LineRenderer>(m_hijos.Length);
			m_selectable = this.GetComponentNotNull<ExposeToEditor>();
			if (m_hijos.Length != 0)
			{
				GizmoDeBone[] hijos = m_hijos;
				foreach (GizmoDeBone gizmoDeBone in hijos)
				{
					Transform transform = base.transform.CreateChild("selectable_To_" + gizmoDeBone.name, heredarLayer: false);
					transform.gameObject.layer = config.defaultLayer;
					Vector3 vector = ((!gizmoDeBone.config.connectGizmos) ? base.transform.TransformPoint(Vector3.forward * config.defaultLenght) : gizmoDeBone.transform.position);
					transform.rotation = Quaternion.LookRotation(vector - base.transform.position, base.transform.up);
					CapsuleCollider capsuleCollider = transform.gameObject.AddComponent<CapsuleCollider>();
					capsuleCollider.center = transform.InverseTransformPoint((vector + base.transform.position) / 2f);
					capsuleCollider.direction = 2;
					capsuleCollider.height = Vector3.Distance(vector, base.transform.position);
					capsuleCollider.radius = Mathf.Min(config.maxColliderRadius, capsuleCollider.height * config.defaultRadiusFromLenghtV2);
					m_colliders.Add(capsuleCollider);
					LineRenderer lineRenderer = UnityEngine.Object.Instantiate(m_lineRendererPrefab, base.transform);
					lineRenderer.gameObject.name = "renderer_To_" + gizmoDeBone.name;
					lineRenderer.gameObject.layer = config.defaultLayer;
					lineRenderer.useWorldSpace = false;
					lineRenderer.widthCurve = new AnimationCurve(new Keyframe(0f, config.defaultBoneRenderWidth), new Keyframe(1f, config.defaultBoneRenderWidth));
					lineRenderer.SetPositions(new Vector3[2]
					{
						Vector3.zero,
						base.transform.InverseTransformPoint(vector)
					});
					m_lineRendererInstances.Add(lineRenderer);
				}
			}
			else
			{
				Transform obj = base.transform.CreateChild("selectable_leaf", heredarLayer: false);
				obj.gameObject.layer = config.defaultLayer;
				obj.rotation = Quaternion.LookRotation(base.transform.forward, base.transform.up);
				CapsuleCollider capsuleCollider2 = obj.gameObject.AddComponent<CapsuleCollider>();
				capsuleCollider2.center = (Vector3.zero + Vector3.forward * config.defaultLenght) / 2f;
				capsuleCollider2.direction = 2;
				capsuleCollider2.height = config.defaultLenght;
				capsuleCollider2.radius = Mathf.Min(config.maxColliderRadius, config.defaultRadiusV2);
				m_colliders.Add(capsuleCollider2);
				LineRenderer lineRenderer2 = UnityEngine.Object.Instantiate(m_lineRendererPrefab, base.transform);
				lineRenderer2.gameObject.name = "renderer_leaf";
				lineRenderer2.gameObject.layer = config.defaultLayer;
				lineRenderer2.useWorldSpace = false;
				lineRenderer2.widthCurve = new AnimationCurve(new Keyframe(0f, config.defaultBoneRenderWidth), new Keyframe(1f, config.defaultBoneRenderWidth));
				lineRenderer2.SetPositions(new Vector3[2]
				{
					Vector3.zero,
					Vector3.forward * config.defaultLenght
				});
				m_lineRendererInstances.Add(lineRenderer2);
			}
			m_pinnables = (from r in m_lineRendererInstances
				select r.GetComponent<PinableGizmosDeBone>() into p
				where p != null
				select p).ToList();
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.draggingPosition += PositionHandle_draggingPosition;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.draggingPosition += RotationHandle_draggingPosition;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.recordingTransformBegin += PositionHandle_recordingTransformBegin;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.recordedTransformBegin += PositionHandle_recordedTransformBegin;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.recordingTransformEnd += PositionHandle_recordingTransformEnd;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.recordedTransformEnd += PositionHandle_recordedTransformEnd;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.recordingTransformBegin += RotationHandle_recordingTransformBegin;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.recordedTransformBegin += RotationHandle_recordedTransformBegin;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.recordingTransformEnd += RotationHandle_recordingTransformEnd;
			Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.recordedTransformEnd += RotationHandle_recordedTransformEnd;
			m_checkGizmozDeSkeletonActivados = new CoroutineCapsule(CheckGizmozDeSkeletonActivadosRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			m_lastMode = GizmosDeSkeleton.ModoV2.inactivo;
			DisableEditionDeGizmos();
		}

		public Vector3 GetWorldCenter(out Vector3 worldForward)
		{
			if (m_hijos.Length == 0)
			{
				worldForward = base.transform.forward;
				return base.transform.TransformPoint(Vector3.forward * config.defaultLenght);
			}
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < m_hijos.Length; i++)
			{
				GizmoDeBone gizmoDeBone = m_hijos[i];
				Vector3 vector = ((!gizmoDeBone.config.connectGizmos) ? base.transform.TransformPoint(Vector3.forward * config.defaultLenght) : gizmoDeBone.transform.position);
				zero += vector;
			}
			zero /= (float)m_hijos.Length;
			worldForward = zero - base.transform.position;
			return (zero + base.transform.position) / 2f;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<SkeletonEditorMode>.IsInScene)
			{
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.draggingPosition -= PositionHandle_draggingPosition;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.draggingPosition -= RotationHandle_draggingPosition;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.recordingTransformBegin -= PositionHandle_recordingTransformBegin;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.recordedTransformBegin -= PositionHandle_recordedTransformBegin;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.recordingTransformEnd -= PositionHandle_recordingTransformEnd;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.recordedTransformEnd -= PositionHandle_recordedTransformEnd;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.recordingTransformBegin -= RotationHandle_recordingTransformBegin;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.recordedTransformBegin -= RotationHandle_recordedTransformBegin;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.recordingTransformEnd -= RotationHandle_recordingTransformEnd;
				Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.RotationHandle.recordedTransformEnd -= RotationHandle_recordedTransformEnd;
			}
			foreach (Collider collider in m_colliders)
			{
				if (collider != null)
				{
					UnityEngine.Object.Destroy(collider.gameObject);
				}
			}
			foreach (LineRenderer lineRendererInstance in m_lineRendererInstances)
			{
				if (lineRendererInstance != null)
				{
					UnityEngine.Object.Destroy(lineRendererInstance.gameObject);
				}
			}
		}

		public void CancelarUltimoMovimiento()
		{
			if (boneFueMovido && m_editor.Undo.CanUndo)
			{
				Vector3 localPosition = m_selectable.transform.localPosition;
				Quaternion localRotation = m_selectable.transform.localRotation;
				Vector3 localScale = m_selectable.transform.localScale;
				m_editor.Undo.Undo();
				StartCoroutine(ReturnToPosRutine(m_selectable.transform, m_selectable.transform.localPosition, m_selectable.transform.localRotation, m_selectable.transform.localScale));
				if (m_editor.Undo.CanRedo)
				{
					m_editor.Undo.Redo();
				}
				m_selectable.transform.localPosition = localPosition;
				m_selectable.transform.localRotation = localRotation;
				m_selectable.transform.localScale = localScale;
				m_editor.Selection.objects = null;
				m_selectable.CanTransform = false;
				RuntimeSceneComponent runtimeSceneComponent = Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent;
				runtimeSceneComponent.RotationHandle?.EndDrag();
				runtimeSceneComponent.CustomHandle?.EndDrag();
				runtimeSceneComponent.PositionHandle?.EndDrag();
				runtimeSceneComponent.ScaleHandle?.EndDrag();
			}
		}

		private IEnumerator ReturnToPosRutine(Transform target, Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
		{
			yield return null;
			float time = 0f;
			while (time <= 1f)
			{
				time += Time.deltaTime;
				target.localPosition = Vector3.Lerp(target.localPosition, localPosition, time);
				target.localRotation = Quaternion.Lerp(target.localRotation, localRotation, time);
				target.localScale = Vector3.Lerp(target.localScale, localScale, time);
				yield return null;
			}
			if (m_lastMode == GizmosDeSkeleton.ModoV2.editing)
			{
				m_selectable.CanTransform = true;
			}
		}

		private IEnumerator CheckGizmozDeSkeletonActivadosRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.25f.Random(0.25f));
			while (true)
			{
				yield return w;
				if (base.isActiveAndEnabled && m_GizmosDeSkeleton?.isActiveAndEnabled == true)
				{
					Switch();
				}
			}
		}

		private void Switch()
		{
			GizmosDeSkeleton.ModoV2 modo = m_GizmosDeSkeleton.modo;
			if (modo != m_lastMode)
			{
				m_lastMode = modo;
				switch (modo)
				{
				case GizmosDeSkeleton.ModoV2.inactivo:
					DisableEditionDeGizmos();
					break;
				case GizmosDeSkeleton.ModoV2.gizmosShowing:
					EnableDrawingGizmos();
					break;
				case GizmosDeSkeleton.ModoV2.editing:
					EnableEditionDeGizmos();
					break;
				default:
					throw new ArgumentOutOfRangeException(modo.ToString());
				}
			}
		}

		public void DisableEditionDeGizmos()
		{
			m_selectable.CanTransform = false;
			foreach (Collider collider in m_colliders)
			{
				collider.enabled = false;
			}
			DisableDrawingGizmos();
		}

		public void EnableEditionDeGizmos()
		{
			m_selectable.CanTransform = true;
			foreach (Collider collider in m_colliders)
			{
				collider.enabled = true;
			}
			EnableDrawingGizmos();
		}

		public void DisableDrawingGizmos()
		{
			foreach (LineRenderer lineRendererInstance in m_lineRendererInstances)
			{
				lineRendererInstance.enabled = false;
			}
		}

		public void EnableDrawingGizmos()
		{
			foreach (LineRenderer lineRendererInstance in m_lineRendererInstances)
			{
				lineRendererInstance.enabled = true;
			}
		}

		public void OnActualizarEffectorConfig()
		{
			this.userCambioEffectorConfig?.Invoke(this);
		}

		public void OnActualizarMuscleConfig()
		{
			this.userActualizoMuscleConfig?.Invoke(this);
		}
	}
}
