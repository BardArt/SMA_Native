using System.Collections.Generic;
using GPUTools.Common.Scripts.PL.Abstract;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Tools.Kernels;
using GPUTools.Hair.Scripts.Runtime.Data;
using GPUTools.Hair.Scripts.Runtime.Kernels;
using GPUTools.Hair.Scripts.Runtime.Render;
using GPUTools.Physics.Scripts.DebugDraw;
using GPUTools.Physics.Scripts.Kernels;
using GPUTools.Physics.Scripts.Types.Dynamic;
using GPUTools.Physics.Scripts.Types.Joints;
using GPUTools.Physics.Scripts.Types.Shapes;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Physics
{
	public class HairPhysicsWorld : PrimitiveBase
	{
		private readonly HairDataFacade data;

		private GPUMatrixCopyPaster matrixCopyPaster;

		private ResetKernel resetKernel;

		private IntegrateKernel integrateKernel;

		private DistanceJointsKernel distanceJointsKernel;

		private int frame;

		private List<KernelBase> staticQueue = new List<KernelBase>();

		private bool isPhysics;

		[GpuData("step")]
		public GpuValue<float> Step { get; set; }

		[GpuData("t")]
		public GpuValue<float> T { get; set; }

		[GpuData("dt")]
		public GpuValue<float> DT { get; set; }

		[GpuData("dtRatio")]
		public GpuValue<float> DtRatio { get; } = new GpuValue<float>(1f);

		[GpuData("velCarryScale")]
		public GpuValue<float> VelCarryScale { get; } = new GpuValue<float>(1f);

		[GpuData("pinRoots")]
		public GpuValue<int> PinRoots { get; } = new GpuValue<int>();

		[GpuData("pinRootsSegments")]
		public GpuValue<int> PinRootsSegments { get; } = new GpuValue<int>();

		[GpuData("maxStep")]
		public GpuValue<float> MaxStep { get; } = new GpuValue<float>();

		[GpuData("ambientSway")]
		public GpuValue<float> AmbientSway { get; } = new GpuValue<float>();

		[GpuData("simTime")]
		public GpuValue<float> SimTime { get; } = new GpuValue<float>();

		[GpuData("skinFriction")]
		public GpuValue<float> SkinFriction { get; } = new GpuValue<float>();

		[GpuData("bounceCancel")]
		public GpuValue<float> BounceCancel { get; } = new GpuValue<float>();

		[GpuData("bendStiffness")]
		public GpuValue<float> BendStiffness { get; } = new GpuValue<float>();

		[GpuData("weightScale")]
		public GpuValue<float> WeightScale { get; } = new GpuValue<float>(1f);

		[GpuData("invDrag")]
		public GpuValue<float> InvDrag { get; set; }

		[GpuData("gravity")]
		public GpuValue<Vector3> Gravity { get; set; }

		[GpuData("wind")]
		public GpuValue<Vector3> Wind { get; set; }

		[GpuData("particles")]
		public GpuBuffer<GPParticle> Particles { get; set; }

		[GpuData("transforms")]
		public GpuBuffer<Matrix4x4> Transforms { get; set; }

		[GpuData("oldTransforms")]
		public GpuBuffer<Matrix4x4> OldTransforms { get; set; }

		[GpuData("pointJoints")]
		public GpuBuffer<GPPointJoint> PointJoints { get; set; }

		[GpuData("isFixed")]
		public GpuValue<int> IsFixed { get; set; }

		[GpuData("staticSpheres")]
		public GpuBuffer<GPSphere> StaticSpheres { get; set; }

		[GpuData("staticLineSpheres")]
		public GpuBuffer<GPLineSphere> StaticLineSpheres { get; set; }

		[GpuData("oldStaticSpheres")]
		public GpuBuffer<GPSphere> OldStaticSpheres { get; set; }

		[GpuData("oldStaticLineSpheres")]
		public GpuBuffer<GPLineSphere> OldStaticLineSpheres { get; set; }

		[GpuData("outParticles")]
		public GpuBuffer<GPParticle> OutParticles { get; set; }

		[GpuData("outParticlesMap")]
		public GpuBuffer<float> OutParticlesMap { get; set; }

		[GpuData("renderParticles")]
		public GpuBuffer<RenderParticle> RenderParticles { get; set; }

		[GpuData("tessRenderParticles")]
		public GpuBuffer<TessRenderParticle> TessRenderParticles { get; set; }

		[GpuData("segments")]
		public GpuValue<int> Segments { get; set; }

		[GpuData("tessSegments")]
		public GpuValue<int> TessSegments { get; set; }

		[GpuData("wavinessAxis")]
		public GpuValue<Vector3> WavinessAxis { get; set; }

		[GpuData("lightCenter")]
		public GpuValue<Vector3> LightCenter { get; set; }

		public DistanceJointsKernel distanceJoints => distanceJointsKernel;

		public HairPhysicsWorld(HairDataFacade data)
		{
			this.data = data;
			T = new GpuValue<float>(0f);
			Step = new GpuValue<float>(0f);
			DT = new GpuValue<float>(0f);
			Gravity = new GpuValue<Vector3>();
			InvDrag = new GpuValue<float>(0f);
			Wind = new GpuValue<Vector3>();
			Segments = new GpuValue<int>(0);
			TessSegments = new GpuValue<int>(0);
			WavinessAxis = new GpuValue<Vector3>();
			IsFixed = new GpuValue<int>(0);
			LightCenter = new GpuValue<Vector3>();
			InitData();
			InitBuffers();
			InitPasses();
			Bind();
		}

		private void InitData()
		{
			Step.Value = 1f;
			DT.Value = Time.fixedDeltaTime;
			Gravity.Value = data.Gravity;
			InvDrag.Value = data.InvDrag;
			Wind.Value = data.Wind;
			Segments.Value = (int)data.Size.y;
			TessSegments.Value = Mathf.Clamp((int)data.TessFactor.y, 1, 64);
			WavinessAxis.Value = data.WavinessAxis;
			IsFixed.Value = ((!isPhysics) ? 1 : 0);
			LightCenter.Value = data.LightCenter;
		}

		private void InitBuffers()
		{
			Particles = data.Particles;
			Transforms = data.MatricesBuffer;
			OldTransforms = new GpuBuffer<Matrix4x4>(Transforms.Count, 64);
			PointJoints = data.PointJoints;
			StaticSpheres = data.StaticSpheres;
			StaticLineSpheres = data.StaticLineSpheres;
			RenderParticles = data.RenderParticles;
			TessRenderParticles = data.TessRenderParticles;
			OutParticles = data.OutParticles;
			OutParticlesMap = data.OutParticlesMap;
			OldStaticSpheres = data.OldStaticSpheres;
			OldStaticLineSpheres = data.OldStaticLineSpheres;
		}

		private void AddStaticPass(KernelBase kernel)
		{
			AddPass(kernel);
			staticQueue.Add(kernel);
		}

		private void InitPasses()
		{
			AddPass(integrateKernel = new IntegrateKernel());
			AddPass(distanceJointsKernel = new DistanceJointsKernel(data.DistanceJoints));
			AddPass(new SplineJointsKernel());
			if (data.StaticSpheres != null)
			{
				AddPass(new ParticleSphereCollisionKernel());
			}
			if (data.StaticLineSpheres != null)
			{
				AddPass(new ParticleLineSphereCollisionKernel());
			}
			AddStaticPass(new PointJointsKernel());
			if (data.OutParticles != null)
			{
				AddPass(new CopySpecificParticlesKernel());
			}
			AddStaticPass(new TesselateKernel());
			AddStaticPass(resetKernel = new ResetKernel());
			AddStaticPass(matrixCopyPaster = new GPUMatrixCopyPaster(Transforms, OldTransforms));
		}

		public void FixedDispatch()
		{
			// Hair is simulated once in the render update.
		}

		public override void Dispatch()
		{
			UpdateIsPhysics();
			InitData();
			if (isPhysics)
			{
				DispatchPhysicsImpl();
			}
			else
			{
				DispatchStaticImpl();
			}
		}

		private void DispatchPhysicsImpl()
		{
			if (frame < 2 && integrateKernel != null)
			{
				DispatchMatrixCopyPaste();
				resetKernel.IsEnabled = true;
			}
			else if (integrateKernel != null)
			{
				resetKernel.IsEnabled = false;
			}
			T.Value = 1f;
			base.Dispatch();
			DispatchMatrixCopyPaste();
			frame++;
		}

		private void DispatchStaticImpl()
		{
			T.Value = 1f;
			for (int i = 0; i < staticQueue.Count; i++)
			{
				staticQueue[i].Dispatch();
			}
			DispatchMatrixCopyPaste();
		}

		private void DispatchMatrixCopyPaste()
		{
			matrixCopyPaster.IsEnabled = true;
			matrixCopyPaster.Dispatch();
			matrixCopyPaster.IsEnabled = false;
		}

		public override void Dispose()
		{
			base.Dispose();
			OldTransforms.Dispose();
		}

		public void DebugDraw()
		{
			if (data.DebugDraw && data.IsPhysicsEnabled && data.IsPhysicsEnabledLOD)
			{
				GPDebugDraw.Draw(distanceJointsKernel.DistanceJoints, Particles, drawParticles: false, drawJoints: true);
			}
		}

		public void UpdateIsPhysics()
		{
			bool flag = data.IsPhysicsEnabled && data.IsPhysicsEnabledLOD;
			if (!isPhysics && flag)
			{
				resetKernel.IsEnabled = true;
				resetKernel.Dispatch();
			}
			isPhysics = flag;
		}
	}
}
