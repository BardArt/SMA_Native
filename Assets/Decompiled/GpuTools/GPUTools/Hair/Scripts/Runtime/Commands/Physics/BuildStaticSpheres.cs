using System.Collections.Generic;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Tools;
using GPUTools.Common.Scripts.Tools.Commands;
using GPUTools.Physics.Scripts.Types.Shapes;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Commands.Physics
{
	public class BuildStaticSpheres : BuildChainCommand
	{
		private readonly HairSettings settings;

		private readonly CacheProvider<SphereCollider> sphereCollidersCache;

		public BuildStaticSpheres(HairSettings settings)
		{
			this.settings = settings;
			sphereCollidersCache = new CacheProvider<SphereCollider>(settings.PhysicsSettings.ColliderProviders);
		}

		public void ResetCache()
		{
			sphereCollidersCache?.Reset();
		}

		protected override void OnBuild()
		{
			if (sphereCollidersCache.Items.Count != 0)
			{
				GPSphere[] array = new GPSphere[sphereCollidersCache.Items.Count];
				ComputeStaticSpheres(array);
				GPSphere[] array2 = new GPSphere[sphereCollidersCache.Items.Count];
				ComputeStaticSpheres(array2);
				settings.RuntimeData.StaticSpheres = new GpuBuffer<GPSphere>(array, GPSphere.Size());
				settings.RuntimeData.OldStaticSpheres = new GpuBuffer<GPSphere>(array2, GPSphere.Size());
			}
		}

		protected override void OnDispatch()
		{
			if (settings.RuntimeData.StaticSpheres != null)
			{
				CopyStaticSpheres(settings.RuntimeData.StaticSpheres.Data, settings.RuntimeData.OldStaticSpheres.Data);
				settings.RuntimeData.OldStaticSpheres.PushData();
				ComputeStaticSpheres(settings.RuntimeData.StaticSpheres.Data);
				settings.RuntimeData.StaticSpheres.PushData();
			}
		}

		private void ComputeStaticSpheres(GPSphere[] staticSpheres)
		{
			List<SphereCollider> items = sphereCollidersCache.Items;
			for (int i = 0; i < items.Count; i++)
			{
				SphereCollider sphereCollider = items[i];
				float radius = sphereCollider.transform.lossyScale.x * sphereCollider.radius;
				Vector3 position = sphereCollider.transform.TransformPoint(sphereCollider.center);
				staticSpheres[i] = new GPSphere(position, radius);
			}
		}

		private void CopyStaticSpheres(GPSphere[] from, GPSphere[] to)
		{
			for (int i = 0; i < from.Length; i++)
			{
				to[i] = from[i];
			}
		}

		protected override void OnDispose()
		{
			if (settings.RuntimeData.StaticSpheres != null)
			{
				settings.RuntimeData.StaticSpheres.Dispose();
				settings.RuntimeData.OldStaticSpheres.Dispose();
			}
		}
	}
}
