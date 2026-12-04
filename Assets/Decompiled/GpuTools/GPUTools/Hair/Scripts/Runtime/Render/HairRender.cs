using GPUTools.Hair.Scripts.Runtime.Data;
using GPUTools.Hair.Scripts.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace GPUTools.Hair.Scripts.Runtime.Render
{
	public class HairRender : MonoBehaviour
	{
		public static int _LightCenter = Shader.PropertyToID("_LightCenter");

		public static int _TessFactor = Shader.PropertyToID("_TessFactor");

		public static int _StandWidth = Shader.PropertyToID("_StandWidth");

		public static int _WavinessAxis = Shader.PropertyToID("_WavinessAxis");

		public static int _Length = Shader.PropertyToID("_Length");

		public static int _Volume = Shader.PropertyToID("_Volume");

		public static int _Size = Shader.PropertyToID("_Size");

		public static int _Barycentrics = Shader.PropertyToID("_Barycentrics");

		public static int _Particles = Shader.PropertyToID("_Particles");

		private Mesh mesh;

		private HairDataFacade data;

		private MeshRenderer rend;

		public bool alwaysDraw;

		public MeshRenderer meshRenderer => rend;

		public bool IsVisible => rend.isVisible;

		private void Awake()
		{
			mesh = new Mesh();
			rend = base.gameObject.AddComponent<MeshRenderer>();
			base.gameObject.AddComponent<MeshFilter>().mesh = mesh;
		}

		public void Initialize(HairDataFacade data)
		{
			this.data = data;
			InitializeMaterial();
			InitializeMesh();
		}

		private void InitializeMesh()
		{
			mesh.vertices = new Vector3[(int)data.Size.x];
			mesh.SetIndices(data.Indices, MeshTopology.Triangles, 0);
			if (alwaysDraw)
			{
				SetAlwaysDrawBounds();
			}
		}

		private void SetAlwaysDrawBounds()
		{
			if (rend != null)
			{
				rend.allowOcclusionWhenDynamic = false;
			}
			Bounds bounds = mesh.bounds;
			bounds.size = Vector3.one * 1000f;
			mesh.bounds = bounds;
		}

		private void InitializeMaterial()
		{
			if (rend.sharedMaterial != null)
			{
				Object.Destroy(rend.sharedMaterial);
			}
			rend.material = Resources.Load<Material>("Materials/Hair");
			rend.material.SetBuffer(_Barycentrics, data.Barycentrics.ComputeBuffer);
			rend.material.SetBuffer(_Particles, data.TessRenderParticles.ComputeBuffer);
		}

		public void Dispatch()
		{
			UpdateBounds();
			UpdateMaterial();
			UpdateRenderer();
		}

		private void UpdateBounds()
		{
			if (alwaysDraw)
			{
				mesh.bounds = base.transform.InverseTransformBounds(data.Bounds);
				SetAlwaysDrawBounds();
			}
			else
			{
				mesh.bounds = base.transform.InverseTransformBounds(data.Bounds);
			}
		}

		private void UpdateMaterial()
		{
			rend.material.SetVector(_LightCenter, data.LightCenter);
			rend.material.SetVector(_TessFactor, data.TessFactor);
			rend.material.SetFloat(_StandWidth, data.StandWidth);
			rend.material.SetVector(_WavinessAxis, data.WavinessAxis);
			rend.material.SetVector(_Length, data.Length);
			rend.material.SetVector(_Size, data.Size);
		}

		private void UpdateRenderer()
		{
			rend.shadowCastingMode = (data.CastShadows ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off);
			rend.receiveShadows = data.ReseiveShadows;
		}
	}
}
