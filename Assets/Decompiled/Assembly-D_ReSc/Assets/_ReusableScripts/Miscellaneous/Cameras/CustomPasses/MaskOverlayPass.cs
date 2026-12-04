using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets._ReusableScripts.Miscellaneous.Cameras.CustomPasses
{
	public class MaskOverlayPass : CustomPass
	{
		[Range(0f, 1f)]
		public float radius = 0.3f;

		[Range(0f, 1f)]
		public float feather = 0.1f;

		public Vector2 center = new Vector2(0.5f, 0.5f);

		public Material material;

		protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
		{
		}

		protected override void Execute(CustomPassContext ctx)
		{
			if ((bool)material)
			{
				material.SetVector("_Center", new Vector4(center.x, center.y, radius, feather));
				material.SetFloat("_Radius", 0.3f);
				material.SetFloat("_Smoothness", 0.1f);
				material.SetColor("_CenterColor", Color.white);
				material.SetColor("_EdgeColor", Color.black);
				HDUtils.DrawFullScreen(ctx.cmd, material, ctx.cameraColorBuffer);
			}
		}

		protected override void Cleanup()
		{
		}
	}
}
