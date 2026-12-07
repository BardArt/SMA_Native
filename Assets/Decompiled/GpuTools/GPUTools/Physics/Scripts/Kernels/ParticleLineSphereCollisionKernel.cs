using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Shapes;
using UnityEngine;

namespace GPUTools.Physics.Scripts.Kernels
{
	public class ParticleLineSphereCollisionKernel : KernelBase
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

		[GpuData("staticLineSpheres")]
		public GpuBuffer<GPLineSphere> StaticLineSpheres { get; set; }

		[GpuData("oldStaticLineSpheres")]
		public GpuBuffer<GPLineSphere> OldStaticLineSpheres { get; set; }

		public ParticleLineSphereCollisionKernel()
			: base("Compute/ParticleLineSphereCollision", "CSParticleLineSphereCollision")
		{
		}

		public override int GetGroupsNumX()
		{
			return Mathf.CeilToInt((float)Particles.Count / 1024f);
		}
	}
}
