using TValleCustomClases;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Base.BeachGirl.HDRP.Runtime.Scripts
{
	[RequireComponent(typeof(CustomPassVolume))]
	public class FixCustomPassNoMaterials : CustomMonobehaviour
	{
		private CustomPassVolume m_CustomPassVolume;

		private Material m_dummy;

		private bool m_fixing;

		private CoolDown m_fixingWait = new CoolDown();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CustomPassVolume = GetComponent<CustomPassVolume>();
			m_dummy = new Material(Shader.Find("HDRP/Lit"));
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			foreach (CustomPass customPass in m_CustomPassVolume.customPasses)
			{
				if (customPass is DrawRenderersCustomPass drawRenderersCustomPass)
				{
					drawRenderersCustomPass.overrideMaterial = m_dummy;
					drawRenderersCustomPass.overrideMaterialPassName = "GBuffer";
				}
			}
			m_fixing = true;
			m_fixingWait.ApplyNext(0.15f);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_fixing = false;
		}

		private void Update()
		{
			if (!m_fixing || m_fixingWait.isOn)
			{
				return;
			}
			m_fixing = false;
			for (int num = m_CustomPassVolume.customPasses.Count - 1; num >= 0; num--)
			{
				if (m_CustomPassVolume.customPasses[num] is DrawRenderersCustomPass drawRenderersCustomPass)
				{
					drawRenderersCustomPass.overrideMaterial = null;
				}
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Object.Destroy(m_dummy);
		}
	}
}
