namespace Assets._ReusableScripts.Succion
{
	public class SuccMod_LiberarPresionSiEsExplosiva : CustomMonobehaviour
	{
		private SuccionEngine m_SuccionEngine;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SuccionEngine = GetComponentInParent<SuccionEngine>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_SuccionEngine.currentPresionCalculed += M_SuccionEngine_currentPresionCalculed;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_SuccionEngine)
			{
				m_SuccionEngine.currentPresionCalculed -= M_SuccionEngine_currentPresionCalculed;
			}
		}

		private void M_SuccionEngine_currentPresionCalculed(ref float currentPresion, SuccionEngine sender)
		{
			if (currentPresion > 0f)
			{
				currentPresion = 0f;
			}
		}
	}
}
