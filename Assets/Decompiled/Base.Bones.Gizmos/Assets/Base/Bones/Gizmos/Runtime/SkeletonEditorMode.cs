using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Base.Behaviours.Runtime.Cameras;
using Assets.Base.Bones.Gizmos.Runtime.Inputs;
using Assets.Base.Bones.Gizmos.Runtime.UI;
using Assets.Base.Globales.Runtime.Cameras;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime;
using Assets.TValle.Inputs.Runtime.Globales;
using Battlehub.RTCommon;
using Battlehub.RTHandles;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Base.Bones.Gizmos.Runtime
{
	public class SkeletonEditorMode : Singleton<SkeletonEditorMode>
	{
		public delegate void WaitForAsyncActivationHandler(GizmosDeSkeleton target, bool firstCall, float startTime, ref bool keepWaiting, SkeletonEditorMode sender);

		public class NewInput : IInput
		{
			private SMAActions m_actions;

			public NewInput()
			{
				m_actions = Singleton<SMAInputSytem>.instance.controls;
			}

			public virtual bool IsAnyKeyDown()
			{
				if (Keyboard.current == null || !Keyboard.current.anyKey.wasPressedThisFrame)
				{
					if (Mouse.current != null)
					{
						if (!Mouse.current.leftButton.wasPressedThisFrame && !Mouse.current.rightButton.wasPressedThisFrame && !Mouse.current.middleButton.wasPressedThisFrame && !Mouse.current.backButton.wasPressedThisFrame)
						{
							return Mouse.current.forwardButton.wasPressedThisFrame;
						}
						return true;
					}
					return false;
				}
				return true;
			}

			public virtual bool GetKeyDown(KeyCode key)
			{
				Debug.LogError("Usando Systema Viejo con key: " + key);
				return Input.GetKeyDown(key);
			}

			public virtual bool GetKeyUp(KeyCode key)
			{
				Debug.LogError("Usando Systema Viejo con key: " + key);
				return Input.GetKeyUp(key);
			}

			public virtual bool GetKey(KeyCode key)
			{
				Debug.LogError("Usando Systema Viejo con key: " + key);
				return Input.GetKey(key);
			}

			public virtual float GetAxis(InputAxis axis)
			{
				Debug.LogError("Usando Systema Viejo con key: " + axis);
				switch (axis)
				{
				case InputAxis.X:
					return m_actions.EditPoseCam.Look.ReadValue<Vector2>().x * 0.05f;
				case InputAxis.Y:
					return m_actions.EditPoseCam.Look.ReadValue<Vector2>().y * 0.05f;
				case InputAxis.Z:
					return m_actions.EditPoseCam.Zoom.ReadValue<float>() * 0.00083333335f;
				case InputAxis.Horizontal:
					Debug.LogError("Usando Systema Viejo con axis: " + axis);
					return Input.GetAxis("Horizontal");
				case InputAxis.Vertical:
					Debug.LogError("Usando Systema Viejo con axis: " + axis);
					return Input.GetAxis("Vertical");
				default:
					return 0f;
				}
			}

			public virtual Vector3 GetPointerXY(int pointer)
			{
				if (pointer == 0)
				{
					return (Mouse.current != null) ? Mouse.current.position.ReadValue() : Vector2.zero;
				}
				if (Touchscreen.current != null)
				{
					int num = pointer - 1;
					if (num >= 0 && num < Touchscreen.current.touches.Count)
					{
						return Touchscreen.current.touches[num].position.ReadValue();
					}
				}
				return Vector3.zero;
			}

			public virtual bool GetPointerDown(int index)
			{
				Debug.LogError("Usando Systema Viejo con mouse key: " + index);
				return Input.GetMouseButtonDown(index);
			}

			public virtual bool GetPointerUp(int index)
			{
				Debug.LogError("Usando Systema Viejo con mouse key: " + index);
				return Input.GetMouseButtonUp(index);
			}

			public virtual bool GetPointer(int index)
			{
				Debug.LogError("Usando Systema Viejo con mouse key: " + index);
				return Input.GetMouseButton(index);
			}
		}

		[SerializeField]
		private GameObject m_BoneEditionRoot;

		[SerializeField]
		private GameObject m_SkeletonDrawerOnCamera;

		[SerializeField]
		private GameObject m_HandlesDrawerOnCamera;

		[SerializeField]
		private GameObject m_HandlesUI;

		[ReadOnlyUI]
		[SerializeField]
		private BoneGizmosCamera m_camera;

		[ReadOnlyUI]
		[SerializeField]
		private BoneMuscleUI m_panelUI;

		[ReadOnlyUI]
		[SerializeField]
		private List<GizmosDeSkeleton> m_skeletonActivos = new List<GizmosDeSkeleton>();

		private IRTE m_editor;

		private RuntimeSceneComponent m_RuntimeSceneComponent;

		private RuntimeSceneInputTValle m_inputs;

		private NewInput M_RTEBaseInputs;

		private Coroutine m_currentActivarSkeletonAsyncCoroutine;

		public IRTE editor => m_editor;

		public RuntimeSceneComponent runtimeSceneComponent => m_RuntimeSceneComponent;

		public RuntimeSceneInputTValle inputs => m_inputs;

		public bool activado => m_skeletonActivos.Count > 0;

		public IReadOnlyList<GizmosDeSkeleton> skeletonActivos => m_skeletonActivos;

		public BoneGizmosCamera cameraDeGizmos => m_camera;

		public GameObject boneEditionRoot => m_BoneEditionRoot;

		public event WaitForAsyncActivationHandler activandoSkeletonAsync;

		public event Action<GizmosDeSkeleton, SkeletonEditorMode> desactivandoSkeleton;

		public event Action<GizmosDeSkeleton, SkeletonEditorMode> activandoSkeleton;

		public event Action<SkeletonEditorMode> onModoChanging;

		public event Action<SkeletonEditorMode> onModoChanged;

		protected override void DoAwake()
		{
			base.DoAwake();
			if (m_BoneEditionRoot == null)
			{
				throw new ArgumentNullException("m_BoneEditionRoot", "m_BoneEditionRoot null reference.");
			}
			M_RTEBaseInputs = new NewInput();
			IOC.Register((IInput)M_RTEBaseInputs);
			m_editor = IOC.Resolve<IRTE>();
			m_RuntimeSceneComponent = m_BoneEditionRoot.GetComponentInChildren<RuntimeSceneComponent>();
			if (m_RuntimeSceneComponent == null)
			{
				throw new ArgumentNullException("m_RuntimeSceneComponent", "m_RuntimeSceneComponent null reference.");
			}
			m_inputs = m_RuntimeSceneComponent.GetComponent<RuntimeSceneInputTValle>();
			if (m_inputs == null)
			{
				throw new ArgumentNullException("m_inputs", "m_inputs null reference.");
			}
			Camera camera = m_editor.Root.GetComponentInChildren<RuntimeCameraWindow>()?.Camera;
			if (camera == null)
			{
				throw new ArgumentNullException("camaraCreadaPorRTE", "camaraCreadaPorRTE null reference.");
			}
			camera.tag = "MainCamera";
			m_editor.Root.parent = m_BoneEditionRoot.transform;
			camera.transform.parent = m_BoneEditionRoot.transform;
			Rigidbody rigidbody = camera.transform.CreateChild("Collider").gameObject.AddComponent<Rigidbody>();
			rigidbody.gameObject.layer = ConfiguracionGlobal.layersStatic.ragdoll;
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
			SphereCollider sphereCollider = rigidbody.gameObject.AddComponent<SphereCollider>();
			sphereCollider.isTrigger = true;
			sphereCollider.radius = 0.06f;
			sphereCollider.center = new Vector3(0f, 0f, 0.03f);
			camera.gameObject.AddComponent<Camera3DViewCollisions>().AddExtraLayers(ConfiguracionGlobal.layersStatic.touchingHand);
			m_camera = camera.gameObject.AddComponent<BoneGizmosCamera>();
			m_camera.GetComponentNotNull<GameCamera>();
			m_camera.ManualStart();
			RTEBase componentInChildren = m_BoneEditionRoot.GetComponentInChildren<RTEBase>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("RTE", "RTE null reference.");
			}
			if (!componentInChildren.TryGetComponent<RTEBaseInput>(out var component))
			{
				component = base.gameObject.AddComponent<RTEBaseInput>();
			}
			m_panelUI = m_BoneEditionRoot.GetComponentInChildren<BoneMuscleUI>();
			if (m_panelUI == null)
			{
				throw new ArgumentNullException("m_panelUI", "m_panelUI null reference.");
			}
			m_panelUI.onClosePressed += M_panelUI_onClosePressed;
			DesactivarParaTodos(fastSwitch: false);
			m_BoneEditionRoot.SetActive(value: false);
			m_HandlesDrawerOnCamera.SetActive(value: true);
			m_HandlesUI.SetActive(value: true);
			m_SkeletonDrawerOnCamera.SetActive(value: true);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (m_panelUI != null)
			{
				m_panelUI.onClosePressed -= M_panelUI_onClosePressed;
			}
		}

		private void M_panelUI_onClosePressed(BoneMuscleUI obj)
		{
			DesactivarParaTodos(fastSwitch: false);
		}

		public void ActivarEnSkeletons(IReadOnlyList<GizmosDeSkeleton> skeletons, bool fastSwitch, bool invisibleMode)
		{
			DesactivarParaTodos(fastSwitch);
			for (int i = 0; i < skeletons.Count; i++)
			{
				this.activandoSkeleton?.Invoke(skeletons[i], this);
				activarEnSkeleton(skeletons[i], fastSwitch);
			}
			OnChanged(fastSwitch, invisibleMode);
		}

		public void ActivarEnSkeleton(GizmosDeSkeleton skeleton, bool fastSwitch, bool invisibleMode)
		{
			DesactivarParaTodos(fastSwitch);
			this.activandoSkeleton?.Invoke(skeleton, this);
			activarEnSkeleton(skeleton, fastSwitch);
			OnChanged(fastSwitch, invisibleMode);
		}

		public void ActivarEnSkeletonAsync(GizmosDeSkeleton skeleton, Action<GizmosDeSkeleton> postActivationDelegate)
		{
			Coroutine currentActivarSkeletonAsyncCoroutine = m_currentActivarSkeletonAsyncCoroutine;
			m_currentActivarSkeletonAsyncCoroutine = StartCoroutine(ActivarEnSkeletonAsyncRutine(currentActivarSkeletonAsyncCoroutine, skeleton, postActivationDelegate));
		}

		private IEnumerator ActivarEnSkeletonAsyncRutine(Coroutine last, GizmosDeSkeleton skeleton, Action<GizmosDeSkeleton> postActivationDelegate)
		{
			if (last != null)
			{
				yield return last;
			}
			float sTime = Time.time;
			bool firstCall = true;
			bool doWait;
			do
			{
				doWait = false;
				this.activandoSkeletonAsync?.Invoke(skeleton, firstCall, sTime, ref doWait, this);
				if (doWait)
				{
					yield return null;
				}
				firstCall = false;
			}
			while (doWait);
			m_currentActivarSkeletonAsyncCoroutine = null;
			ActivarEnSkeleton(skeleton, fastSwitch: false, invisibleMode: false);
			postActivationDelegate?.Invoke(skeleton);
		}

		private void activarEnSkeleton(GizmosDeSkeleton skeleton, bool fastSwitch)
		{
			if (!(skeleton == null))
			{
				m_skeletonActivos.Add(skeleton);
				if (fastSwitch)
				{
					skeleton.FastSwitch(GizmosDeSkeleton.ModoV2.editing);
				}
				else
				{
					skeleton.modo = GizmosDeSkeleton.ModoV2.editing;
				}
			}
		}

		public void DesactivarParaTodos(bool fastSwitch)
		{
			bool flag = false;
			for (int i = 0; i < m_skeletonActivos.Count; i++)
			{
				GizmosDeSkeleton gizmosDeSkeleton = m_skeletonActivos[i];
				if (gizmosDeSkeleton != null)
				{
					this.desactivandoSkeleton?.Invoke(gizmosDeSkeleton, this);
					flag = true;
					if (fastSwitch)
					{
						gizmosDeSkeleton.FastSwitch(GizmosDeSkeleton.ModoV2.inactivo);
					}
					else
					{
						gizmosDeSkeleton.modo = GizmosDeSkeleton.ModoV2.inactivo;
					}
				}
			}
			m_skeletonActivos.Clear();
			if (flag)
			{
				OnChanged(fastSwitch, invisibleMode: false);
			}
		}

		private void OnChanged(bool fastSwitch, bool invisibleMode)
		{
			InputHintsCollection inputHintsCollection = Singleton<InputHintsCollection>.instance;
			inputHintsCollection.Hide("EditPose");
			this.onModoChanging?.Invoke(this);
			m_BoneEditionRoot.SetActive(activado);
			if (activado && !invisibleMode)
			{
				inputHintsCollection.Show("EditPose");
			}
			if (activado && invisibleMode)
			{
				m_HandlesDrawerOnCamera.SetActive(value: false);
				m_SkeletonDrawerOnCamera.SetActive(value: false);
				m_HandlesUI.SetActive(value: false);
			}
			else
			{
				m_HandlesDrawerOnCamera.SetActive(value: true);
				m_SkeletonDrawerOnCamera.SetActive(value: true);
				m_HandlesUI.SetActive(value: true);
			}
			this.onModoChanged?.Invoke(this);
		}
	}
}
