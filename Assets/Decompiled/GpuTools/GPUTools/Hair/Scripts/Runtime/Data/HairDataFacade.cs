using System.Collections.Generic;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Hair.Scripts.Geometry.Constrains;
using GPUTools.Hair.Scripts.Runtime.Render;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Joints;
using GPUTools.Physics.Scripts.Types.Shapes;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Data
{
	public class HairDataFacade
	{
		private readonly HairSettings settings;

		public bool DebugDraw => settings.PhysicsSettings.DebugDraw;

		public int Iterations => settings.PhysicsSettings.Iterations;

		public bool FastMovement => settings.PhysicsSettings.FastMovement;

		public Vector3 Gravity => settings.PhysicsSettings.Gravity;

		public float InvDrag => 1f - Mathf.Clamp01(settings.PhysicsSettings.Drag);

		public Vector3 Wind => settings.RuntimeData.Wind;

		public bool IsPhysicsEnabled => settings.PhysicsSettings.IsEnabled;

		public bool UseDeltaTime => settings.PhysicsSettings.UseDeltaTime;

		public float DeltaTime => settings.DeltaTime.GetSmoothedValue();

		public GpuBuffer<Matrix4x4> MatricesBuffer => settings.StandsSettings.Provider.GetTransformsBuffer();

		public GpuBuffer<GPParticle> Particles => settings.RuntimeData.Particles;

		public GroupedData<GPDistanceJoint> DistanceJoints => settings.RuntimeData.DistanceJoints;

		public GpuBuffer<GPPointJoint> PointJoints => settings.RuntimeData.PointJoints;

		public List<HairJointArea> JointAreas => settings.PhysicsSettings.JointAreas;

		public Vector4 Size
		{
			get
			{
				int standsNum = settings.StandsSettings.Provider.GetStandsNum();
				int segmentsNum = settings.StandsSettings.Provider.GetSegmentsNum();
				return new Vector4(standsNum, segmentsNum);
			}
		}

		public GpuBuffer<GPSphere> StaticSpheres => settings.RuntimeData.StaticSpheres;

		public GpuBuffer<GPLineSphere> StaticLineSpheres => settings.RuntimeData.StaticLineSpheres;

		public GpuBuffer<GPSphere> OldStaticSpheres => settings.RuntimeData.OldStaticSpheres;

		public GpuBuffer<GPLineSphere> OldStaticLineSpheres => settings.RuntimeData.OldStaticLineSpheres;

		public GpuBuffer<TessRenderParticle> TessRenderParticles => settings.RuntimeData.TessRenderParticles;

		public GpuBuffer<GPParticle> OutParticles => settings.RuntimeData.OutParticles;

		public GpuBuffer<float> OutParticlesMap => settings.RuntimeData.OutParticlesMap;

		public GpuBuffer<RenderParticle> RenderParticles => settings.RuntimeData.RenderParticles;

		public Vector3 WavinessAxis => settings.RenderSettings.WavinessAxis;

		public Vector3 WorldWavinessAxis => settings.transform.TransformVector(WavinessAxis);

		public Vector3 LightCenter => settings.StandsSettings.HeadCenterWorld;

		public float StandWidth => settings.LODSettings.GetWidth(LightCenter);

		public Vector2Int MaxTessFactor => new Vector2Int(
			Mathf.Clamp((int)Mathf.Max(settings.LODSettings.Detail.Min, settings.LODSettings.Detail.Max), 1, 64),
			Mathf.Clamp((int)Mathf.Max(settings.LODSettings.Density.Min, settings.LODSettings.Density.Max), 1, 64));

		public Vector3 TessFactor
		{
			get
			{
				int detail = settings.LODSettings.GetDetail(LightCenter);
				int dencity = settings.LODSettings.GetDencity(LightCenter);
				return new Vector4(detail, dencity, 0.99f / (float)detail, 0.99f / (float)dencity);
			}
		}

		public bool IsPhysicsEnabledLOD => settings.LODSettings.IsPhysicsEnabled(LightCenter);

		public bool CastShadows => settings.ShadowSettings.CastShadows;

		public bool ReseiveShadows => settings.ShadowSettings.ReseiveShadows;

		public float SpecularShift => 0.01f;

		public float PrimarySpecular => settings.RenderSettings.PrimarySpecular;

		public float SecondarySpecular => settings.RenderSettings.SecondarySpecular;

		public Color SpecularColor => settings.RenderSettings.SpecularColor;

		public float Diffuse => settings.RenderSettings.Diffuse;

		public float FresnelPower => settings.RenderSettings.FresnelPower;

		public float FresnelAttenuation => settings.RenderSettings.FresnelAttenuation;

		public Vector3 Length => new Vector3(settings.RenderSettings.Length1, settings.RenderSettings.Length2, settings.RenderSettings.Length3);

		public GpuBuffer<RenderParticle> ParticlesData => settings.RuntimeData.RenderParticles;

		public GpuBuffer<Vector3> Barycentrics => settings.RuntimeData.Barycentrics;

		public GpuBuffer<uint> HairClumpIds => settings.RuntimeData.HairClumpIds;

		public int[] Indices => settings.StandsSettings.Provider.GetIndices();

		public Bounds Bounds => settings.StandsSettings.Provider.GetBounds();

		public float Volume => settings.RenderSettings.Volume;

		public HairDataFacade(HairSettings settings)
		{
			this.settings = settings;
		}
	}
}
