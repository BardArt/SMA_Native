using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Joints;
using UnityEngine;

namespace GPUTools.Physics.Scripts.Kernels
{
	public class PointJointsKernel : KernelBase
	{
		[GpuData("weightScale")]
		public GpuValue<float> WeightScale { get; set; }

		[GpuData("t")]
		public GpuValue<float> T { get; set; }

		[GpuData("isFixed")]
		public GpuValue<int> IsFixed { get; set; }

		[GpuData("pointJoints")]
		public GpuBuffer<GPPointJoint> PointJoints { get; set; }

		[GpuData("particles")]
		public GpuBuffer<GPParticle> Particles { get; set; }

		[GpuData("transforms")]
		public GpuBuffer<Matrix4x4> Transforms { get; set; }

		[GpuData("oldTransforms")]
		public GpuBuffer<Matrix4x4> OldTransforms { get; set; }

		public PointJointsKernel()
			: base("Compute/PointJoints", "CSPointJoints")
		{
		}

		public override int GetGroupsNumX()
		{
			return Mathf.CeilToInt((float)PointJoints.ComputeBuffer.count / 1024f);
		}
	}
}
