using System;
using System.Collections.Generic;
using Battlehub.RTCommon;
using UnityEngine;
using UnityEngine.Rendering;

namespace Battlehub.RTHandles
{
	public static class BoxSelectionRenderer
	{
		private static RenderTextureFormat s_renderTextureFormat;

		private static bool s_initialized;

		private static RenderTextureFormat[] s_preferredFormats = new RenderTextureFormat[2]
		{
			RenderTextureFormat.ARGB32,
			RenderTextureFormat.ARGBFloat
		};

		private static Shader s_objectSelectionShader;

		private static RenderTextureFormat RenderTextureFormat
		{
			get
			{
				Init();
				return s_renderTextureFormat;
			}
		}

		private static TextureFormat TextureFormat => TextureFormat.ARGB32;

		private static Shader ObjectSelectionShader
		{
			get
			{
				Init();
				return s_objectSelectionShader;
			}
		}

		private static void Init()
		{
			if (s_initialized)
			{
				return;
			}
			s_initialized = true;
			s_objectSelectionShader = Shader.Find("Battlehub/RTHandles/BoxSelectionShader");
			for (int i = 0; i < s_preferredFormats.Length; i++)
			{
				if (SystemInfo.SupportsRenderTextureFormat(s_preferredFormats[i]))
				{
					s_renderTextureFormat = s_preferredFormats[i];
					break;
				}
			}
		}

		public static Renderer[] PickRenderersInRect(Camera camera, Rect selectionRect, Renderer[] renderers, Color32[] texPixels, Vector2Int texSize)
		{
			selectionRect.width /= camera.rect.width;
			selectionRect.height /= camera.rect.height;
			selectionRect.x = (selectionRect.x - camera.pixelRect.x) / camera.rect.width;
			selectionRect.y = (selectionRect.y - ((float)texSize.y - (camera.pixelRect.y + camera.pixelRect.height))) / camera.rect.height;
			int num = Math.Max(0, Mathf.FloorToInt(selectionRect.x));
			int num2 = Math.Max(0, Mathf.FloorToInt((float)texSize.y - selectionRect.y - selectionRect.height));
			int num3 = Mathf.FloorToInt(selectionRect.width);
			int num4 = Mathf.FloorToInt(selectionRect.height);
			List<Renderer> list = new List<Renderer>();
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = num2; i < Math.Min(num2 + num4, texSize.y); i++)
			{
				for (int j = num; j < Math.Min(num + num3, texSize.x); j++)
				{
					int num5 = (int)(DecodeRGBA(texPixels[i * texSize.x + j]) - 1);
					if (num5 >= 0 && num5 < renderers.Length && hashSet.Add(num5))
					{
						Renderer item = renderers[num5];
						list.Add(item);
						if (list.Count == renderers.Length)
						{
							return list.ToArray();
						}
					}
				}
			}
			return list.ToArray();
		}

		public static Renderer[] PickRenderersInRect(Camera camera, Rect selectionRect, Renderer[] renderers, int renderTextureWidth = -1, int renderTextureHeight = -1)
		{
			Vector2Int texSize;
			Color32[] texPixels = Render(camera, renderers, new Vector2Int(renderTextureWidth, renderTextureHeight), out texSize);
			return PickRenderersInRect(camera, selectionRect, renderers, texPixels, texSize);
		}

		private static uint DecodeRGBA(Color32 color)
		{
			uint r = color.r;
			uint g = color.g;
			uint b = color.b;
			if (BitConverter.IsLittleEndian)
			{
				return (r << 16) | (g << 8) | b;
			}
			return (r << 24) | (g << 16) | (b << 8);
		}

		private static Color32 EncodeRGBA(uint hash)
		{
			if (BitConverter.IsLittleEndian)
			{
				return new Color32((byte)((hash >> 16) & 0xFF), (byte)((hash >> 8) & 0xFF), (byte)(hash & 0xFF), byte.MaxValue);
			}
			return new Color32((byte)((hash >> 24) & 0xFF), (byte)((hash >> 16) & 0xFF), (byte)((hash >> 8) & 0xFF), byte.MaxValue);
		}

		private static Texture2D Render(Camera camera, Shader shader, Renderer[] renderers, int width = -1, int height = -1)
		{
			int num;
			int num2;
			if (width >= 0)
			{
				num = ((height < 0) ? 1 : 0);
				if (num == 0)
				{
					num2 = width;
					goto IL_0022;
				}
			}
			else
			{
				num = 1;
			}
			num2 = (int)camera.pixelRect.width;
			goto IL_0022;
			IL_0022:
			int num3 = num2;
			int num4 = ((num != 0) ? ((int)camera.pixelRect.height) : height);
			GameObject gameObject = new GameObject();
			Camera camera2 = gameObject.AddComponent<Camera>();
			camera2.CopyFrom(camera);
			camera2.renderingPath = RenderingPath.Forward;
			camera2.enabled = false;
			camera2.clearFlags = CameraClearFlags.Color;
			camera2.backgroundColor = Color.white;
			camera2.cullingMask = 0;
			IRenderPipelineCameraUtility renderPipelineCameraUtility = IOC.Resolve<IRenderPipelineCameraUtility>();
			if (renderPipelineCameraUtility != null)
			{
				renderPipelineCameraUtility.EnablePostProcessing(camera2, value: false);
				renderPipelineCameraUtility.SetBackgroundColor(camera2, Color.white);
			}
			camera2.allowHDR = false;
			camera2.allowMSAA = false;
			camera2.forceIntoRenderTexture = true;
			float aspect = camera2.aspect;
			camera2.rect = new Rect(Vector2.zero, Vector2.one);
			camera2.aspect = aspect;
			RenderTexture temporary = RenderTexture.GetTemporary(new RenderTextureDescriptor
			{
				width = num3,
				height = num4,
				colorFormat = RenderTextureFormat,
				autoGenerateMips = false,
				depthBufferBits = 16,
				dimension = TextureDimension.Tex2D,
				enableRandomWrite = false,
				memoryless = RenderTextureMemoryless.None,
				sRGB = true,
				useMipMap = false,
				volumeDepth = 1,
				msaaSamples = 1
			});
			RenderTexture active = RenderTexture.active;
			camera2.targetTexture = temporary;
			RenderTexture.active = temporary;
			Material material = new Material(shader);
			IRTECamera iRTECamera = IOC.Resolve<IRTEGraphics>().CreateCamera(camera2, CameraEvent.AfterForwardAlpha, meshesCache: false, renderersCache: true);
			iRTECamera.RenderersCache.MaterialOverride = material;
			iRTECamera.Camera.name = "BoxSelectionCamera";
			foreach (Renderer renderer in renderers)
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					if (sharedMaterials[j] != null)
					{
						iRTECamera.RenderersCache.Add(renderer);
					}
				}
			}
			iRTECamera.RefreshCommandBuffer();
			if (RenderPipelineInfo.Type != RPType.Standard)
			{
				bool invertCulling = GL.invertCulling;
				GL.invertCulling = true;
				camera2.projectionMatrix *= Matrix4x4.Scale(new Vector3(1f, -1f, 1f));
				camera2.Render();
				GL.invertCulling = invertCulling;
			}
			else
			{
				camera2.Render();
			}
			Texture2D texture2D = new Texture2D(num3, num4, TextureFormat, mipChain: false, linear: false);
			texture2D.ReadPixels(new Rect(0f, 0f, num3, num4), 0, 0);
			texture2D.Apply();
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
			UnityEngine.Object.DestroyImmediate(gameObject);
			UnityEngine.Object.Destroy(material);
			iRTECamera.Destroy();
			return texture2D;
		}

		public static Color32[] Render(Camera camera, Renderer[] renderers, Vector2Int reqiestedTexSize, out Vector2Int texSize)
		{
			List<(Renderer, int, MaterialPropertyBlock)> list = new List<(Renderer, int, MaterialPropertyBlock)>();
			for (int i = 0; i < renderers.Length; i++)
			{
				Renderer renderer = renderers[i];
				Material[] sharedMaterials = renderer.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
					renderer.GetPropertyBlock(materialPropertyBlock, j);
					list.Add((renderer, j, materialPropertyBlock));
					materialPropertyBlock.SetColor("_SelectionColor", EncodeRGBA((uint)(i + 1)));
					renderer.SetPropertyBlock(materialPropertyBlock, j);
				}
			}
			Texture2D texture2D = Render(camera, ObjectSelectionShader, renderers, reqiestedTexSize.x, reqiestedTexSize.y);
			foreach (var item in list)
			{
				item.Item1.SetPropertyBlock(item.Item3, item.Item2);
			}
			Color32[] pixels = texture2D.GetPixels32();
			texSize = new Vector2Int(texture2D.width, texture2D.height);
			UnityEngine.Object.DestroyImmediate(texture2D);
			return pixels;
		}
	}
}
