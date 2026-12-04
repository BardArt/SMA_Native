using System.Collections.Generic;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Tools.Commands;
using GPUTools.Hair.Scripts.Geometry.Constrains;
using GPUTools.Physics.Scripts.Types.Joints;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Commands.Physics
{
	public class BuildPointJoints : BuildChainCommand
	{
		private readonly HairSettings settings;

		public BuildPointJoints(HairSettings settings)
		{
			this.settings = settings;
		}

		protected override void OnBuild()
		{
			GPPointJoint[] array = new GPPointJoint[settings.StandsSettings.Provider.GetVertices().Count];
			CreatePointJoints(array);
			settings.RuntimeData.PointJoints = new GpuBuffer<GPPointJoint>(array, GPPointJoint.Size());
		}

		protected override void OnUpdateSettings()
		{
			CreatePointJoints(settings.RuntimeData.PointJoints.Data);
			settings.RuntimeData.PointJoints.PushData();
		}

		private void CreatePointJoints(GPPointJoint[] pointJoints)
		{
			List<Vector3> vertices = settings.StandsSettings.Provider.GetVertices();
			int segments = settings.StandsSettings.Segments;
			int[] hairRootToScalpMap = settings.StandsSettings.Provider.GetHairRootToScalpMap();
			for (int i = 0; i < vertices.Count; i++)
			{
				Vector3 vector = vertices[i];
				int matrixId = hairRootToScalpMap[i / segments];
				int num = i % segments;
				float num2 = ((num == 0) ? 1f : Mathf.Clamp01(1f - settings.PhysicsSettings.ElasticityCurve.Evaluate((float)num / (float)segments)));
				num2 += JointAreaAdd(vector);
				pointJoints[i] = new GPPointJoint(i, matrixId, vector, Mathf.Clamp01(num2));
			}
		}

		private float JointAreaAdd(Vector3 vertex)
		{
			float num = 0f;
			vertex = settings.StandsSettings.Provider.rootBone.TransformPoint(vertex);
			foreach (HairJointArea jointArea in settings.PhysicsSettings.JointAreas)
			{
				if ((vertex - jointArea.transform.position).sqrMagnitude < jointArea.Radius * jointArea.Radius)
				{
					num += 1f;
				}
			}
			return num;
		}

		protected override void OnDispose()
		{
			settings.RuntimeData.PointJoints.Dispose();
		}
	}
}
