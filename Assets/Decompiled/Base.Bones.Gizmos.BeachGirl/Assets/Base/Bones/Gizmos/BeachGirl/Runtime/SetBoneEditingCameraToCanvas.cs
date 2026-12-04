using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.UI;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.BeachGirl.Runtime
{
	[RequireComponent(typeof(Canvas))]
	[RequireComponent(typeof(SetMainCharCameraToCanvas))]
	public class SetBoneEditingCameraToCanvas : CustomMonobehaviour
	{
		private Canvas m_Canvas;

		private SetMainCharCameraToCanvas m_SetMainCharCameraToCanvas;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Canvas = GetComponent<Canvas>();
			m_SetMainCharCameraToCanvas = GetComponent<SetMainCharCameraToCanvas>();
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
			if (obj.activado)
			{
				m_Canvas.worldCamera = Singleton<SkeletonEditorMode>.instance.cameraDeGizmos.camara;
			}
			else
			{
				m_SetMainCharCameraToCanvas.SetCameraToCanvas();
			}
		}
	}
}
