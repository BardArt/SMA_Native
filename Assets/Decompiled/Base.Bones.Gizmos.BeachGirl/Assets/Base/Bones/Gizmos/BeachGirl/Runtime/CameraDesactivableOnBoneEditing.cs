using Assets.Base.Bones.Gizmos.Runtime;
using Assets.Base.Globales.Runtime.Cameras;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.BeachGirl.Runtime
{
	[RequireComponent(typeof(Camera))]
	public class CameraDesactivableOnBoneEditing : CustomMonobehaviour
	{
		private Camera m_camera;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_camera = GetComponent<Camera>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Singleton<SkeletonEditorMode>.instance.onModoChanged += Instance_onModoChanged;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<SkeletonEditorMode>.IsInScene)
			{
				Singleton<SkeletonEditorMode>.instance.onModoChanged -= Instance_onModoChanged;
			}
		}

		private void Instance_onModoChanged(SkeletonEditorMode obj)
		{
			GameActiveCamerasController instance = Singleton<GameActiveCamerasController>.instance;
			if (!obj.activado)
			{
				instance.ActivateAsMain(m_camera);
			}
			else
			{
				instance.DeactivateAsMain(m_camera);
			}
		}
	}
}
