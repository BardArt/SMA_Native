using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Tools.Commands;
using GPUTools.Hair.Scripts.Runtime.Render;
using GPUTools.Hair.Scripts.Settings;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Runtime.Commands.Render
{
	public class BuildParticlesData : IBuildCommand
	{
		private readonly HairSettings settings;

		public BuildParticlesData(HairSettings settings)
		{
			this.settings = settings;
		}

		public void Build()
		{
			RenderParticle[] array = new RenderParticle[settings.RuntimeData.Particles.Count];
			UpdateBodies(array);
			settings.RuntimeData.RenderParticles = new GpuBuffer<RenderParticle>(array, RenderParticle.Size());
		}

		public void UpdateSettings()
		{
			UpdateBodies(settings.RuntimeData.RenderParticles.Data);
			settings.RuntimeData.RenderParticles.PushData();
		}

		private void UpdateBodies(RenderParticle[] renderParticles)
		{
			HairRenderSettings renderSettings = settings.RenderSettings;
			int segmentsNum = settings.StandsSettings.Provider.GetSegmentsNum();
			for (int i = 0; i < renderParticles.Length; i++)
			{
				int x = i / segmentsNum;
				int num = i % segmentsNum;
				float time = (float)num / (float)segmentsNum;
				RenderParticle renderParticle = new RenderParticle
				{
					Color = ColorToVector(renderSettings.ColorProvider.GetColor(settings, x, num, segmentsNum)),
					Interpolation = Mathf.Clamp01(renderSettings.InterpolationCurve.Evaluate(time)),
					WavinessScale = Mathf.Clamp01(renderSettings.WavinessScaleCurve.Evaluate(time)) * renderSettings.WavinessScale,
					WavinessFrequency = Mathf.Clamp01(renderSettings.WavinessFrequencyCurve.Evaluate(time)) * renderSettings.WavinessFrequency
				};
				renderParticles[i] = renderParticle;
			}
		}

		public Vector3 ColorToVector(Color color)
		{
			return new Vector3(color.r, color.g, color.b);
		}

		public void Dispatch()
		{
		}

		public void Dispose()
		{
			settings.RuntimeData.RenderParticles.Dispose();
		}
	}
}
