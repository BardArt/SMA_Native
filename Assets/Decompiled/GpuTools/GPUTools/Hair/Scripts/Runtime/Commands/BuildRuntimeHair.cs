using GPUTools.Common.Scripts.Tools.Commands;
using GPUTools.Hair.Scripts.Runtime.Commands.Physics;
using GPUTools.Hair.Scripts.Runtime.Commands.Render;
using GPUTools.Hair.Scripts.Runtime.Data;
using GPUTools.Hair.Scripts.Runtime.Physics;
using GPUTools.Hair.Scripts.Runtime.Render;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Commands
{
	public class BuildRuntimeHair : BuildChainCommand
	{
		private readonly HairSettings settings;

		private GameObject obj;

		private GPHairPhysics physics;

		private HairRender render;

		public bool alwaysDraw;

		public readonly BuildStaticSpheres buildStaticSpheres;

		public readonly BuildStaticLineSpheres buildStaticLineSpheres;

		public HairRender hairRender => render;

		public GPHairPhysics hairPhysics => physics;

		public bool IsVisible => render.IsVisible;

		public BuildRuntimeHair(HairSettings settings)
		{
			this.settings = settings;
			Add(new BuildParticles(settings));
			Add(new BuildWind(settings));
			buildStaticSpheres = new BuildStaticSpheres(settings);
			Add(buildStaticSpheres);
			buildStaticLineSpheres = new BuildStaticLineSpheres(settings);
			Add(buildStaticLineSpheres);
			Add(new BuildDistanceJoints(settings));
			Add(new BuildPointJoints(settings));
			Add(new BuildAccessories(settings));
			Add(new BuildBarycentrics(settings));
			Add(new BuildParticlesData(settings));
			Add(new BuildTesselation(settings));
		}

		protected override void OnBuild()
		{
			obj = new GameObject("Render");
			obj.layer = settings.gameObject.layer;
			obj.transform.SetParent(settings.transform.parent, worldPositionStays: false);
			HairDataFacade data = new HairDataFacade(settings);
			physics = obj.AddComponent<GPHairPhysics>();
			physics.Initialize(data);
			render = obj.AddComponent<HairRender>();
			render.alwaysDraw = alwaysDraw;
			render.Initialize(data);
		}

		public void FixedDispatch()
		{
			physics.FixedDispatch();
		}

		protected override void OnDispatch()
		{
			if (render.IsVisible)
			{
				physics.Dispatch();
			}
			render.Dispatch();
		}

		protected override void OnDispose()
		{
			Object.Destroy(obj);
		}
	}
}
