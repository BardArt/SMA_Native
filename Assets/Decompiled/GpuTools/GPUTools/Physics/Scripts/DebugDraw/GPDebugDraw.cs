using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Joints;
using Unity.Profiling;
using UnityEngine;

namespace GPUTools.Physics.Scripts.DebugDraw
{
	public class GPDebugDraw
	{
		private static ProfilerMarker GetJointDataFromGPU = new ProfilerMarker("GPDebugDraw.Draw.GetJointDataFromGPU");

		private static ProfilerMarker GetParticleDataFromGPU = new ProfilerMarker("GPDebugDraw.Draw.GetParticleDataFromGPU");

		public static void Draw(GpuBuffer<GPDistanceJoint> joints, GpuBuffer<GPParticle> particles, bool drawParticles, bool drawJoints)
		{
			particles.PullData();
			if (drawJoints)
			{
				joints.PullData();
			}
			Gizmos.color = Color.green;
			if (drawParticles)
			{
				GPParticle[] data = particles.Data;
				for (int i = 0; i < data.Length; i++)
				{
					GPParticle gPParticle = data[i];
					Gizmos.DrawSphere(gPParticle.Position, gPParticle.Radius);
				}
			}
			if (drawJoints)
			{
				GPDistanceJoint[] data2 = joints.Data;
				for (int i = 0; i < data2.Length; i++)
				{
					GPDistanceJoint gPDistanceJoint = data2[i];
					GPParticle gPParticle2 = particles.Data[gPDistanceJoint.Body1Id];
					GPParticle gPParticle3 = particles.Data[gPDistanceJoint.Body2Id];
					Gizmos.DrawLine(gPParticle2.Position, gPParticle3.Position);
				}
			}
		}
	}
}
