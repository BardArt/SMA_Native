using System;
using GPUTools.Hair.Scripts;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair
{
	public class HairReDrawOnScaleChanged : CustomUpdatedMonobehaviourBase
	{
		private ScaleChangedBroadcaster broad;

		private HairSettings m_HairSettings;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			broad = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			broad.AddSelf();
			m_HairSettings = GetComponentInParent<HairSettings>();
			if (m_HairSettings == null)
			{
				throw new ArgumentNullException("m_HairSettings", "m_HairSettings null reference.");
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			broad.ScaleChanged += Broad_ScaleChanged;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			broad.ScaleChanged -= Broad_ScaleChanged;
		}

		private void Broad_ScaleChanged(ScaleChangedBroadcaster.Target target)
		{
			m_HairSettings?.ReStart();
		}
	}
}
