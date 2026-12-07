using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Joints;
using UnityEngine;

namespace GPUTools.Physics.Scripts.Kernels
{
	public class DistanceJointsKernel : KernelBase
	{
		[GpuData("step")]
		public GpuValue<float> Step { get; set; }

		[GpuData("particles")]
		public GpuBuffer<GPParticle> Particles { get; set; }

		[GpuData("distanceJoints")]
		public GpuBuffer<GPDistanceJoint> DistanceJoints { get; set; }

		[GpuData("pointJoints")]
		public GpuBuffer<GPPointJoint> PointJoints { get; set; }

		[GpuData("pinRootsSegments")]
		public GpuValue<int> PinRootsSegments { get; set; }

		public GroupedData<GPDistanceJoint> GroupedData { get; set; }

		public DistanceJointsKernel(GroupedData<GPDistanceJoint> groupedData)
			: base("Compute/DistanceJoints", "CSDistanceJoints")
		{
			GroupedData = groupedData;
			DistanceJoints = new GpuBuffer<GPDistanceJoint>(groupedData.Data, GPDistanceJoint.Size());
		}

		public override void Dispatch()
		{
			if (base.IsEnabled)
			{
				if (Props.Count == 0)
				{
					CacheAttributes();
				}
				BindAttributes();
				for (int i = 0; i < GroupedData.GroupsData.Count; i++)
				{
					GroupData groupData = GroupedData.GroupsData[i];
					base.Shader.SetInt("startGroup", groupData.Start);
					base.Shader.SetInt("sizeGroup", groupData.Num);
					int threadGroupsX = Mathf.CeilToInt((float)groupData.Num / 1024f);
					base.Shader.Dispatch(KernelId, threadGroupsX, 1, 1);
				}
			}
		}

		public override void Dispose()
		{
			DistanceJoints.Dispose();
		}
	}
}
