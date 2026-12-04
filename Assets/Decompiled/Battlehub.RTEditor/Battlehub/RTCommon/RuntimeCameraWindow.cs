using System;
using UnityEngine;
using UnityEngine.UI;

namespace Battlehub.RTCommon
{
	public class RuntimeCameraWindow : RuntimeWindow
	{
		[SerializeField]
		private RenderTextureUsage m_renderTextureUsage;

		[SerializeField]
		protected Camera m_camera;

		private int m_cameraDepth;

		[SerializeField]
		private Pointer m_pointer;

		private Vector3 m_position;

		private Rect m_rect;

		private RectTransform m_rectTransform;

		public RenderTextureUsage RenderTextureUsage
		{
			get
			{
				return m_renderTextureUsage;
			}
			set
			{
				m_renderTextureUsage = value;
			}
		}

		public override Camera Camera
		{
			get
			{
				return m_camera;
			}
			set
			{
				if (m_camera == value)
				{
					return;
				}
				if (m_camera != null)
				{
					ResetCullingMask();
					UnregisterGraphicsCamera();
				}
				m_camera = value;
				if (m_camera != null)
				{
					SetCullingMask();
					if (WindowType == RuntimeWindowType.Scene)
					{
						RegisterGraphicsCamera();
					}
					RenderPipelineInfo.XRFix(Camera);
					m_camera.depth = m_cameraDepth;
				}
			}
		}

		public int CameraDepth => m_cameraDepth;

		public override Pointer Pointer => m_pointer;

		public event Action CameraResized;

		public virtual void SetCameraDepth(int depth)
		{
			m_cameraDepth = depth;
			if (m_camera != null)
			{
				m_camera.depth = m_cameraDepth;
			}
		}

		protected override void AwakeOverride()
		{
			base.AwakeOverride();
			m_rectTransform = GetComponent<RectTransform>();
			if (Camera != null)
			{
				Image component = GetComponent<Image>();
				if (component != null)
				{
					Color color = component.color;
					color.a = 0f;
					component.color = color;
				}
				if (RenderTextureUsage == RenderTextureUsage.Off || (RenderTextureUsage == RenderTextureUsage.UsePipelineSettings && !RenderPipelineInfo.UseRenderTextures))
				{
					RenderTextureCamera component2 = Camera.GetComponent<RenderTextureCamera>();
					if (component2 != null)
					{
						UnityEngine.Object.DestroyImmediate(component2);
					}
				}
				RenderPipelineInfo.XRFix(Camera);
			}
			if (m_pointer == null)
			{
				m_pointer = base.gameObject.AddComponent<Pointer>();
			}
			if (m_camera != null)
			{
				SetCullingMask();
				if (WindowType == RuntimeWindowType.Scene)
				{
					RegisterGraphicsCamera();
				}
			}
		}

		protected override void OnDestroyOverride()
		{
			base.OnDestroyOverride();
			if (m_camera != null)
			{
				ResetCullingMask();
				if (WindowType == RuntimeWindowType.Scene)
				{
					UnregisterGraphicsCamera();
				}
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			TryResize();
		}

		protected virtual void Update()
		{
			UpdateOverride();
		}

		protected override void UpdateOverride()
		{
			TryResize();
		}

		private void RegisterGraphicsCamera()
		{
			IOC.Resolve<IRTEGraphics>()?.RegisterCamera(m_camera);
		}

		private void UnregisterGraphicsCamera()
		{
			IOC.Resolve<IRTEGraphics>()?.UnregisterCamera(m_camera);
		}

		private void TryResize()
		{
			if (m_camera != null && m_rectTransform != null && (m_rectTransform.rect != m_rect || m_rectTransform.position != m_position))
			{
				HandleResize();
				m_rect = m_rectTransform.rect;
				m_position = m_rectTransform.position;
			}
		}

		public override void HandleResize()
		{
			if (m_camera == null)
			{
				return;
			}
			Canvas canvas = base.Canvas;
			if (m_rectTransform != null && canvas != null)
			{
				if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					Vector3[] array = new Vector3[4];
					m_rectTransform.GetWorldCorners(array);
					ResizeCamera(new Rect(array[0], new Vector2(array[2].x - array[0].x, array[1].y - array[0].y)));
				}
				else if (canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera != Camera)
				{
					Vector3[] array2 = new Vector3[4];
					m_rectTransform.GetWorldCorners(array2);
					array2[0] = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, array2[0]);
					array2[1] = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, array2[1]);
					array2[2] = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, array2[2]);
					array2[3] = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, array2[3]);
					ResizeCamera(new Rect(size: new Vector2(array2[2].x - array2[0].x, array2[1].y - array2[0].y), position: array2[0]));
				}
			}
		}

		protected virtual void ResizeCamera(Rect pixelRect)
		{
			m_camera.pixelRect = pixelRect;
			if (this.CameraResized != null)
			{
				this.CameraResized();
			}
		}

		protected virtual void SetCullingMask()
		{
			SetCullingMask(m_camera);
		}

		protected virtual void ResetCullingMask()
		{
			ResetCullingMask(m_camera);
		}

		protected virtual void SetCullingMask(Camera camera)
		{
			CameraLayerSettings cameraLayerSettings = base.Editor.CameraLayerSettings;
			camera.cullingMask &= cameraLayerSettings.RaycastMask | (1 << cameraLayerSettings.AllScenesLayer);
		}

		protected virtual void ResetCullingMask(Camera camera)
		{
			CameraLayerSettings cameraLayerSettings = base.Editor.CameraLayerSettings;
			camera.cullingMask |= ~(cameraLayerSettings.RaycastMask | (1 << cameraLayerSettings.AllScenesLayer));
		}
	}
}
