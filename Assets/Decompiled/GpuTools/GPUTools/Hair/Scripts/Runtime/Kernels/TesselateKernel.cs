using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Hair.Scripts.Runtime.Render;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Joints;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Kernels
{
	public class TesselateKernel : KernelBase
	{
		[GpuData("particles")]
		public GpuBuffer<GPParticle> Particles { get; set; }

		[GpuData("renderParticles")]
		public GpuBuffer<RenderParticle> RenderParticles { get; set; }

		[GpuData("tessRenderParticles")]
		public GpuBuffer<TessRenderParticle> TessRenderParticles { get; set; }

		[GpuData("transforms")]
		public GpuBuffer<Matrix4x4> Transforms { get; set; }

		[GpuData("pointJoints")]
		public GpuBuffer<GPPointJoint> PointJoints { get; set; }

		[GpuData("segments")]
		public GpuValue<int> Segments { get; set; }

		[GpuData("tessSegments")]
		public GpuValue<int> TessSegments { get; set; }

		[GpuData("wavinessAxis")]
		public GpuValue<Vector3> WavinessAxis { get; set; }

		[GpuData("lightCenter")]
		public GpuValue<Vector3> LightCenter { get; set; }

		public TesselateKernel()
			: base("Compute/Tesselate", "CSTesselate")
		{
		}

		public override int GetGroupsNumX()
		{
			return Mathf.CeilToInt((float)TessRenderParticles.Count / 1024f);
		}
	}
}
