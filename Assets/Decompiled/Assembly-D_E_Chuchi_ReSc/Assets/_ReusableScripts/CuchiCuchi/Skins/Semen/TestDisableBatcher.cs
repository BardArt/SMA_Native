using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Semen
{
	[RequireComponent(typeof(Renderer))]
	public class TestDisableBatcher : CustomMonobehaviour
	{
		private Renderer m_renderer;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_renderer = GetComponent<Renderer>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			m_renderer.GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetColor("_BaseColor", Color.Lerp(Color.white, Color.yellow, 0.5f));
			m_renderer.SetPropertyBlock(materialPropertyBlock);
		}
	}
}
