using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Battlehub.RTCommon
{
	public class RTECamera : MonoBehaviour, IRTECamera
	{
		private Camera m_camera;

		private CommandBuffer m_commandBuffer;

		private CommandBuffer m_commandBufferOverride;

		[SerializeField]
		private CameraEvent m_cameraEvent = CameraEvent.BeforeImageEffects;

		private IRenderersCache m_renderersCache;

		private bool m_destroyRenderersCache;

		private IMeshesCache m_meshesCache;

		private bool m_destroyMeshesCache;

		public Camera Camera => m_camera;

		public CommandBuffer CommandBuffer
		{
			get
			{
				if (m_commandBufferOverride == null)
				{
					return m_commandBuffer;
				}
				return m_commandBufferOverride;
			}
		}

		public CommandBuffer CommandBufferOverride
		{
			get
			{
				return m_commandBufferOverride;
			}
			set
			{
				m_commandBufferOverride = value;
				if (m_commandBufferOverride != null)
				{
					RemoveCommandBuffer();
				}
				else
				{
					CreateCommandBuffer();
				}
			}
		}

		public CameraEvent Event
		{
			get
			{
				return m_cameraEvent;
			}
			set
			{
				m_cameraEvent = value;
				if (m_commandBufferOverride == null)
				{
					RemoveCommandBuffer();
					CreateCommandBuffer();
				}
			}
		}

		public IRenderersCache RenderersCache
		{
			get
			{
				return m_renderersCache;
			}
			set
			{
				DestroyRenderersCache();
				m_renderersCache = value;
			}
		}

		public IMeshesCache MeshesCache
		{
			get
			{
				return m_meshesCache;
			}
			set
			{
				DestroyMeshesCache();
				m_meshesCache = value;
			}
		}

		public static event Action<IRTECamera> Created;

		public static event Action<IRTECamera> Destroyed;

		public event Action<IRTECamera> CommandBufferRefresh;

		private void Awake()
		{
			m_camera = GetComponent<Camera>();
			if (m_commandBufferOverride == null)
			{
				CreateCommandBuffer();
			}
			RefreshCommandBuffer();
			if (m_renderersCache != null)
			{
				m_renderersCache.Refreshed += OnRefresh;
			}
			if (m_meshesCache != null)
			{
				m_meshesCache.Refreshing += OnRefresh;
			}
			if (RTECamera.Created != null)
			{
				RTECamera.Created(this);
			}
		}

		private void OnDestroy()
		{
			if (m_renderersCache != null)
			{
				m_renderersCache.Refreshed -= OnRefresh;
				DestroyRenderersCache();
			}
			if (m_meshesCache != null)
			{
				m_meshesCache.Refreshing -= OnRefresh;
				DestroyMeshesCache();
			}
			if (m_camera != null)
			{
				RemoveCommandBuffer();
			}
			if (RTECamera.Destroyed != null)
			{
				RTECamera.Destroyed(this);
			}
		}

		public void CreateRenderersCache()
		{
			DestroyRenderersCache();
			m_renderersCache = base.gameObject.AddComponent<RenderersCache>();
			m_destroyRenderersCache = true;
		}

		public void CreateMeshesCache()
		{
			DestroyMeshesCache();
			m_meshesCache = base.gameObject.AddComponent<MeshesCache>();
			m_destroyMeshesCache = true;
		}

		private void DestroyRenderersCache()
		{
			if (m_destroyRenderersCache && m_renderersCache != null)
			{
				m_renderersCache.Destroy();
				m_renderersCache = null;
			}
		}

		private void DestroyMeshesCache()
		{
			if (m_destroyMeshesCache && m_meshesCache != null)
			{
				m_meshesCache.Destroy();
				m_meshesCache = null;
			}
		}

		public void Destroy()
		{
			DestroyMeshesCache();
			DestroyRenderersCache();
			UnityEngine.Object.Destroy(this);
		}

		private void OnRefresh()
		{
			RefreshCommandBuffer();
		}

		private void CreateCommandBuffer()
		{
			if (m_commandBuffer == null && !(m_camera == null))
			{
				m_commandBuffer = new CommandBuffer();
				m_commandBuffer.name = "RTECameraCommandBuffer";
				m_camera.AddCommandBuffer(m_cameraEvent, m_commandBuffer);
			}
		}

		private void RemoveCommandBuffer()
		{
			if (m_commandBuffer != null)
			{
				m_camera.RemoveCommandBuffer(m_cameraEvent, m_commandBuffer);
				m_commandBuffer = null;
			}
		}

		public void RefreshCommandBuffer()
		{
			if (Camera == null)
			{
				return;
			}
			CommandBuffer commandBuffer;
			if (m_commandBufferOverride == null)
			{
				if (m_commandBuffer == null)
				{
					return;
				}
				m_commandBuffer.Clear();
				if (m_cameraEvent == CameraEvent.AfterImageEffects || m_cameraEvent == CameraEvent.AfterImageEffectsOpaque)
				{
					m_commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
				}
				commandBuffer = m_commandBuffer;
			}
			else
			{
				commandBuffer = m_commandBufferOverride;
			}
			if (m_meshesCache != null)
			{
				IList<RenderMeshesBatch> batches = m_meshesCache.Batches;
				for (int i = 0; i < batches.Count; i++)
				{
					RenderMeshesBatch renderMeshesBatch = batches[i];
					if (renderMeshesBatch.Material == null)
					{
						continue;
					}
					if (renderMeshesBatch.Material.enableInstancing)
					{
						for (int j = 0; j < renderMeshesBatch.Mesh.subMeshCount; j++)
						{
							if (renderMeshesBatch.Mesh != null)
							{
								commandBuffer.DrawMeshInstanced(renderMeshesBatch.Mesh, j, renderMeshesBatch.Material, -1, renderMeshesBatch.Matrices, renderMeshesBatch.Matrices.Length);
							}
						}
						continue;
					}
					Matrix4x4[] matrices = renderMeshesBatch.Matrices;
					for (int k = 0; k < matrices.Length; k++)
					{
						for (int l = 0; l < renderMeshesBatch.Mesh.subMeshCount; l++)
						{
							if (renderMeshesBatch.Mesh != null)
							{
								commandBuffer.DrawMesh(renderMeshesBatch.Mesh, matrices[k], renderMeshesBatch.Material, l, -1);
							}
						}
					}
				}
			}
			if (m_renderersCache != null)
			{
				IList<Renderer> renderers = m_renderersCache.Renderers;
				for (int m = 0; m < renderers.Count; m++)
				{
					Renderer renderer = renderers[m];
					Material[] sharedMaterials = renderer.sharedMaterials;
					for (int n = 0; n < sharedMaterials.Length; n++)
					{
						if (m_renderersCache.MaterialOverride != null)
						{
							commandBuffer.DrawRenderer(renderer, m_renderersCache.MaterialOverride, n, -1);
							continue;
						}
						Material material = sharedMaterials[n];
						commandBuffer.DrawRenderer(renderer, material, n, -1);
					}
				}
			}
			if (this.CommandBufferRefresh != null)
			{
				this.CommandBufferRefresh(this);
			}
		}
	}
}
