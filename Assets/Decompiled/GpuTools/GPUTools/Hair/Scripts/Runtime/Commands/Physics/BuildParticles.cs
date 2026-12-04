using System.Collections.Generic;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Tools.Commands;
using GPUTools.Hair.Scripts.Geometry.Abstract;
using GPUTools.Physics.Scripts.Types.Dynamic;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Commands.Physics
{
	public class BuildParticles : BuildChainCommand
	{
		private readonly HairSettings settings;

		private readonly GeometryProviderBase provider;

		public BuildParticles(HairSettings settings)
		{
			this.settings = settings;
			provider = settings.StandsSettings.Provider;
		}

		protected override void OnBuild()
		{
			GPParticle[] array = new GPParticle[provider.GetVertices().Count];
			ComputeParticles(array);
			settings.RuntimeData.Particles = new GpuBuffer<GPParticle>(array, GPParticle.Size());
		}

		protected override void OnUpdateSettings()
		{
			ComputeParticles(settings.RuntimeData.Particles.Data);
			settings.RuntimeData.Particles.PushData();
		}

		private void ComputeParticles(GPParticle[] particles)
		{
			Matrix4x4 toWorldMatrix = provider.GetToWorldMatrix();
			float radius = settings.PhysicsSettings.StandRadius * provider.transform.lossyScale.x;
			List<Vector3> vertices = provider.GetVertices();
			for (int i = 0; i < vertices.Count; i++)
			{
				Vector3 position = toWorldMatrix.MultiplyPoint3x4(vertices[i]);
				particles[i] = new GPParticle(position, radius);
			}
		}

		protected override void OnDispose()
		{
			settings.RuntimeData.Particles.Dispose();
		}
	}
}
