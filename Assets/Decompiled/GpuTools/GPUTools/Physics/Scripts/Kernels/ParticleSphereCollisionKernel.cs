using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Shapes;
using UnityEngine;

namespace GPUTools.Physics.Scripts.Kernels
{
	public class ParticleSphereCollisionKernel : KernelBase
	{
		[GpuData("segments")]
		public GpuValue<int> Segments { get; set; }

		[GpuData("skinFriction")]
		public GpuValue<float> SkinFriction { get; set; }

		[GpuData("bounceCancel")]
		public GpuValue<float> BounceCancel { get; set; }

		[GpuData("t")]
		public GpuValue<float> T { get; set; }

		[GpuData("particles")]
		public GpuBuffer<GPParticle> Particles { get; set; }

		[GpuData("staticSpheres")]
		public GpuBuffer<GPSphere> StaticSpheres { get; set; }

		[GpuData("oldStaticSpheres")]
		public GpuBuffer<GPSphere> OldStaticSpheres { get; set; }

		public ParticleSphereCollisionKernel()
			: base("Compute/ParticleSphereCollision", "CSParticleSphereCollision")
		{
		}

		public override int GetGroupsNumX()
		{
			return Mathf.CeilToInt((float)Particles.Count / 1024f);
		}
	}
}
