using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace Battlehub.RTCommon
{
	public static class RenderPipelineInfo
	{
		public static bool ForceUseRenderTextures;

		public static readonly RPType Type;

		public static readonly string DefaultShaderName;

		public static readonly string DefaultTerrainShaderName;

		public static readonly int ColorPropertyID;

		public static readonly int MainTexturePropertyID;

		private static readonly PropertyInfo m_msaaProperty;

		private static Material m_defaultMaterial;

		private static Material m_defaultTerrainMaterial;

		public static bool UseRenderTextures => ForceUseRenderTextures;

		public static int MSAASampleCount
		{
			get
			{
				if (Type == RPType.Standard)
				{
					return QualitySettings.antiAliasing;
				}
				if (m_msaaProperty != null)
				{
					try
					{
						return Convert.ToInt32(m_msaaProperty.GetValue(GraphicsSettings.defaultRenderPipeline));
					}
					catch (Exception message)
					{
						Debug.LogError(message);
					}
				}
				return 1;
			}
		}

		public static Material DefaultMaterial
		{
			get
			{
				if (m_defaultMaterial == null)
				{
					m_defaultMaterial = new Material(Shader.Find(DefaultShaderName));
					m_defaultMaterial.Color(Color.white);
				}
				return m_defaultMaterial;
			}
		}

		public static Material DefaultTerrainMaterial
		{
			get
			{
				if (m_defaultTerrainMaterial == null)
				{
					m_defaultTerrainMaterial = new Material(Shader.Find(DefaultTerrainShaderName));
				}
				return m_defaultTerrainMaterial;
			}
		}

		static RenderPipelineInfo()
		{
			ForceUseRenderTextures = true;
			if (GraphicsSettings.defaultRenderPipeline == null)
			{
				Type = RPType.Standard;
				ForceUseRenderTextures = false;
				DefaultShaderName = "Standard";
				ColorPropertyID = Shader.PropertyToID("_Color");
				MainTexturePropertyID = Shader.PropertyToID("_MainTex");
				return;
			}
			Type type = GraphicsSettings.defaultRenderPipeline.GetType();
			if (type.Name == "UniversalRenderPipelineAsset")
			{
				Type = RPType.URP;
				ForceUseRenderTextures = false;
				m_msaaProperty = type.GetProperty("msaaSampleCount");
				DefaultShaderName = "Universal Render Pipeline/Lit";
				DefaultTerrainShaderName = "Universal Render Pipeline/Terrain/Lit";
				ColorPropertyID = Shader.PropertyToID("_BaseColor");
				MainTexturePropertyID = Shader.PropertyToID("_BaseMap");
			}
			else if (type.Name == "HDRenderPipelineAsset")
			{
				Type = RPType.HDRP;
				ForceUseRenderTextures = false;
				m_msaaProperty = type.GetProperty("msaaSampleCount");
				DefaultShaderName = "HDRP/Lit";
				DefaultTerrainShaderName = "HDRP/TerrainLit";
				ColorPropertyID = Shader.PropertyToID("_BaseColor");
				MainTexturePropertyID = Shader.PropertyToID("_BaseColorMap");
			}
			else
			{
				Debug.Log(GraphicsSettings.defaultRenderPipeline.GetType());
				Type = RPType.Unknown;
				ColorPropertyID = Shader.PropertyToID("_Color");
				MainTexturePropertyID = Shader.PropertyToID("_MainTex");
			}
		}

		public static bool IsXRDeviceResent()
		{
			List<XRDisplaySubsystem> list = new List<XRDisplaySubsystem>();
			SubsystemManager.GetSubsystems(list);
			foreach (XRDisplaySubsystem item in list)
			{
				if (item.running)
				{
					return true;
				}
			}
			return false;
		}

		public static void XRFix(Camera camera)
		{
			if (Type == RPType.Standard && IsXRDeviceResent() && (camera.allowMSAA || camera.allowHDR))
			{
				Debug.LogFormat("XRDevice present. Setting camera {0} allowMSSA and allowHDR to false", camera.name);
				camera.allowMSAA = false;
				camera.allowHDR = false;
			}
		}
	}
}
