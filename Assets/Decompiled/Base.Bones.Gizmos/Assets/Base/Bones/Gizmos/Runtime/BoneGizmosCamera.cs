using System.Collections;
using Assets.Base.Globales.Runtime.Cameras;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Base.Bones.Gizmos.Runtime
{
	[RequireComponent(typeof(Camera))]
	public class BoneGizmosCamera : CustomMonobehaviour
	{
		private Camera m_Camera;

		private CoroutineCapsule m_changePositionGizmosCameraRutine;

		private GameObject m_currentVolumeGO;

		private VolumeProfile m_currentVolumeProfile;

		private DepthOfField m_currentVolumeDepthOfField;

		public Camera camara => m_Camera;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Singleton<SkeletonEditorMode>.instance.onModoChanging += Instance_onModoChanging;
			m_changePositionGizmosCameraRutine = new CoroutineCapsule(ChangePositionGizmosCameraRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<SkeletonEditorMode>.IsInScene)
			{
				Singleton<SkeletonEditorMode>.instance.onModoChanging -= Instance_onModoChanging;
			}
			if (m_currentVolumeGO != null)
			{
				Object.Destroy(m_currentVolumeGO);
			}
			m_currentVolumeGO = null;
			if (m_currentVolumeProfile != null)
			{
				Object.Destroy(m_currentVolumeProfile);
			}
			m_currentVolumeProfile = null;
			if (m_currentVolumeDepthOfField != null)
			{
				Object.Destroy(m_currentVolumeDepthOfField);
			}
			m_currentVolumeDepthOfField = null;
		}

		private IEnumerator ChangePositionGizmosCameraRutine()
		{
			WaitForSeconds w = new WaitForSeconds(2f);
			while (true)
			{
				if (Singleton<SkeletonEditorMode>.IsInScene && !Singleton<SkeletonEditorMode>.instance.activado)
				{
					Camera main = Camera.main;
					if (main != null)
					{
						Singleton<SkeletonEditorMode>.instance.cameraDeGizmos.transform.SetPositionAndRotation(main.transform.position, main.transform.rotation);
					}
				}
				yield return w;
			}
		}

		private void Instance_onModoChanging(SkeletonEditorMode obj)
		{
			GameActiveCamerasController instance = Singleton<GameActiveCamerasController>.instance;
			Camera camera = instance.FindLastCamera(m_Camera);
			if (obj.activado)
			{
				instance.ActivateAsMain(m_Camera);
			}
			else
			{
				instance.DeactivateAsMain(m_Camera);
			}
			if (m_currentVolumeGO != null)
			{
				Object.Destroy(m_currentVolumeGO);
			}
			m_currentVolumeGO = null;
			if (m_currentVolumeProfile != null)
			{
				Object.Destroy(m_currentVolumeProfile);
			}
			m_currentVolumeProfile = null;
			if (m_currentVolumeDepthOfField != null)
			{
				Object.Destroy(m_currentVolumeDepthOfField);
			}
			m_currentVolumeDepthOfField = null;
			if (obj.activado && camera != null)
			{
				obj.cameraDeGizmos.transform.SetPositionAndRotation(camera.transform.position, camera.transform.rotation);
				obj.runtimeSceneComponent.Pivot = camera.transform.position + camera.transform.rotation * Vector3.forward;
				obj.runtimeSceneComponent.CameraPosition = camera.transform.position;
				m_Camera.cullingMask = camera.cullingMask;
				m_Camera.nearClipPlane = camera.nearClipPlane;
				m_Camera.farClipPlane = camera.farClipPlane;
				m_Camera.fieldOfView = camera.fieldOfView;
				HDAdditionalCameraData componentNotNull = m_Camera.GetComponentNotNull<HDAdditionalCameraData>();
				HDAdditionalCameraData component = camera.GetComponent<HDAdditionalCameraData>();
				if (componentNotNull != null && component != null)
				{
					componentNotNull.volumeLayerMask = (int)component.volumeLayerMask | ConfiguracionGlobal.layersStatic.transparentFX.ToLayerMask();
				}
				_ = camera.GetComponentInChildren<Volume>() != null;
			}
		}
	}
}
