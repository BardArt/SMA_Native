using System.Collections.Generic;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Tools;
using GPUTools.Common.Scripts.Tools.Commands;
using GPUTools.Physics.Scripts.Behaviours;
using GPUTools.Physics.Scripts.Types.Shapes;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Commands.Physics
{
	public class BuildStaticLineSpheres : BuildChainCommand
	{
		private readonly HairSettings settings;

		private readonly CacheProvider<LineSphereCollider> collidersCache;

		public BuildStaticLineSpheres(HairSettings settings)
		{
			this.settings = settings;
			collidersCache = new CacheProvider<LineSphereCollider>(settings.PhysicsSettings.ColliderProviders);
		}

		public void ResetCache()
		{
			collidersCache?.Reset();
		}

		protected override void OnBuild()
		{
			if (collidersCache.Items.Count != 0)
			{
				GPLineSphere[] array = new GPLineSphere[collidersCache.Items.Count];
				ComputeStaticSpheres(array);
				GPLineSphere[] array2 = new GPLineSphere[collidersCache.Items.Count];
				ComputeStaticSpheres(array2);
				settings.RuntimeData.StaticLineSpheres = new GpuBuffer<GPLineSphere>(array, GPLineSphere.Size());
				settings.RuntimeData.OldStaticLineSpheres = new GpuBuffer<GPLineSphere>(array2, GPLineSphere.Size());
			}
		}

		protected override void OnDispatch()
		{
			if (settings.RuntimeData.StaticLineSpheres != null)
			{
				CopyStaticSpheres(settings.RuntimeData.StaticLineSpheres.Data, settings.RuntimeData.OldStaticLineSpheres.Data);
				settings.RuntimeData.OldStaticLineSpheres.PushData();
				ComputeStaticSpheres(settings.RuntimeData.StaticLineSpheres.Data);
				settings.RuntimeData.StaticLineSpheres.PushData();
			}
		}

		private void ComputeStaticSpheres(GPLineSphere[] lineSpheres)
		{
			List<LineSphereCollider> items = collidersCache.Items;
			if (lineSpheres == null)
			{
				lineSpheres = new GPLineSphere[items.Count];
			}
			for (int i = 0; i < items.Count; i++)
			{
				LineSphereCollider lineSphereCollider = items[i];
				float worldRadiusA = lineSphereCollider.WorldRadiusA;
				float worldRadiusB = lineSphereCollider.WorldRadiusB;
				Vector3 worldA = lineSphereCollider.WorldA;
				Vector3 worldB = lineSphereCollider.WorldB;
				lineSpheres[i] = new GPLineSphere(worldA, worldB, worldRadiusA, worldRadiusB);
			}
		}

		private void CopyStaticSpheres(GPLineSphere[] from, GPLineSphere[] to)
		{
			for (int i = 0; i < from.Length; i++)
			{
				to[i] = from[i];
			}
		}

		protected override void OnDispose()
		{
			if (settings.RuntimeData.StaticLineSpheres != null)
			{
				settings.RuntimeData.StaticLineSpheres.Dispose();
				settings.RuntimeData.OldStaticLineSpheres.Dispose();
			}
		}
	}
}
