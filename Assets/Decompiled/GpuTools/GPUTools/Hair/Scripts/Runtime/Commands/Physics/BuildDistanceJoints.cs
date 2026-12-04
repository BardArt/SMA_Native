using System.Collections.Generic;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Tools.Commands;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Joints;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Commands.Physics
{
	public class BuildDistanceJoints : BuildChainCommand
	{
		private readonly HairSettings settings;

		public BuildDistanceJoints(HairSettings settings)
		{
			this.settings = settings;
		}

		protected override void OnBuild()
		{
			int segments = settings.StandsSettings.Segments;
			GroupedData<GPDistanceJoint> groupedData = new GroupedData<GPDistanceJoint>();
			List<GPDistanceJoint> list = new List<GPDistanceJoint>();
			List<GPDistanceJoint> list2 = new List<GPDistanceJoint>();
			for (int i = 0; i < settings.RuntimeData.Particles.Count; i++)
			{
				if (i % segments != 0)
				{
					GPParticle gPParticle = settings.RuntimeData.Particles.Data[i - 1];
					GPParticle gPParticle2 = settings.RuntimeData.Particles.Data[i];
					float distance = Vector3.Distance(gPParticle.Position, gPParticle2.Position);
					List<GPDistanceJoint> obj = ((i % 2 == 0) ? list : list2);
					GPDistanceJoint item = new GPDistanceJoint(i - 1, i, distance, 0.5f);
					obj.Add(item);
				}
			}
			groupedData.AddGroup(list);
			groupedData.AddGroup(list2);
			settings.RuntimeData.DistanceJoints = groupedData;
		}

		protected override void OnDispose()
		{
			settings.RuntimeData.DistanceJoints.Dispose();
		}
	}
}
