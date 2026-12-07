using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Joints;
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

		[GpuData("pointJoints")]
		public GpuBuffer<GPPointJoint> PointJoints { get; set; }

		[GpuData("segments")]
		public GpuValue<int> Segments { get; set; }

		[GpuData("pinRoots")]
		public GpuValue<int> PinRoots { get; set; }

		[GpuData("dtRatio")]
		public GpuValue<float> DtRatio { get; set; }

		[GpuData("velCarryScale")]
		public GpuValue<float> VelCarryScale { get; set; }

		[GpuData("maxStep")]
		public GpuValue<float> MaxStep { get; set; }

		[GpuData("ambientSway")]
		public GpuValue<float> AmbientSway { get; set; }

		[GpuData("simTime")]
		public GpuValue<float> SimTime { get; set; }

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
