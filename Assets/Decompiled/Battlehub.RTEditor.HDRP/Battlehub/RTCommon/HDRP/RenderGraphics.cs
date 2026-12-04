using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Battlehub.RTCommon.HDRP
{
	public class RenderGraphics : CustomPass
	{
		protected Dictionary<Camera, List<IRTECamera>> m_cameras;

		[SerializeField]
		private bool m_afterImageEffects;

		[SerializeField]
		private bool m_clearDepth = true;

		protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
		{
			base.Setup(renderContext, cmd);
			m_cameras = new Dictionary<Camera, List<IRTECamera>>();
			RTECamera[] array = Object.FindObjectsOfType<RTECamera>();
			foreach (RTECamera camera in array)
			{
				AddCamera(camera);
			}
			RTECamera.Created += OnRTECameraCreated;
			RTECamera.Destroyed += OnRTECameraDestroyed;
		}

		protected override void Cleanup()
		{
			base.Cleanup();
			RTECamera.Created -= OnRTECameraCreated;
			RTECamera.Destroyed -= OnRTECameraDestroyed;
			m_cameras.Clear();
		}

		private void OnRTECameraCreated(IRTECamera camera)
		{
			AddCamera(camera);
		}

		private void OnRTECameraDestroyed(IRTECamera camera)
		{
			RemoveCamera(camera);
		}

		protected virtual void AddCamera(IRTECamera camera)
		{
			switch (base.injectionPoint)
			{
			case CustomPassInjectionPoint.BeforeTransparent:
				if (camera.Event == CameraEvent.BeforeForwardAlpha || camera.Event == CameraEvent.AfterForwardAlpha)
				{
					GetList(camera).Add(camera);
				}
				break;
			case CustomPassInjectionPoint.BeforePostProcess:
				if (!m_afterImageEffects)
				{
					if (camera.Event == CameraEvent.BeforeImageEffects || camera.Event == CameraEvent.BeforeImageEffectsOpaque)
					{
						GetList(camera).Add(camera);
					}
				}
				else if (camera.Event == CameraEvent.AfterImageEffects || camera.Event == CameraEvent.AfterImageEffectsOpaque)
				{
					GetList(camera).Add(camera);
				}
				break;
			}
		}

		protected virtual void RemoveCamera(IRTECamera camera)
		{
			if (m_cameras.TryGetValue(camera.Camera, out var value))
			{
				value.Remove(camera);
				if (value.Count == 0)
				{
					m_cameras.Remove(camera.Camera);
				}
			}
		}

		protected List<IRTECamera> GetList(IRTECamera camera)
		{
			if (!m_cameras.TryGetValue(camera.Camera, out var value))
			{
				value = new List<IRTECamera>();
				m_cameras.Add(camera.Camera, value);
			}
			return value;
		}

		protected override void Execute(ScriptableRenderContext renderContext, CommandBuffer cmd, HDCamera hdCamera, CullingResults cullingResult)
		{
			if (m_cameras.TryGetValue(hdCamera.camera, out var value))
			{
				cmd.ClearRenderTarget(m_clearDepth, clearColor: false, Color.black);
				for (int i = 0; i < value.Count; i++)
				{
					IRTECamera iRTECamera = value[i];
					iRTECamera.CommandBufferOverride = cmd;
					iRTECamera.RefreshCommandBuffer();
				}
			}
		}
	}
}
