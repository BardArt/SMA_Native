using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Physics.Scripts.Types.Dynamic;
using UnityEngine;

namespace GPUTools.Physics.Scripts.Kernels
{
	public class IntegrateKernel : KernelBase
	{
		[GpuData("particles")]
		public GpuBuffer<GPParticle> Particles { get; set; }

		[GpuData("gravity")]
		public GpuValue<Vector3> Gravity { get; set; }

		[GpuData("invDrag")]
		public GpuValue<float> InvDrag { get; set; }

		[GpuData("dt")]
		public GpuValue<float> DT { get; set; }

		[GpuData("wind")]
		public GpuValue<Vector3> Wind { get; set; }

		public IntegrateKernel()
			: base("Compute/Integrate", "CSIntegrate")
		{
		}

		public override int GetGroupsNumX()
		{
			return Mathf.CeilToInt((float)Particles.ComputeBuffer.count / 1024f);
		}
	}
}
