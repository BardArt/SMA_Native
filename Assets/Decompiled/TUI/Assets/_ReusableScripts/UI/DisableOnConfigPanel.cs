using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts.UI
{
	[Obsolete("usar activables", true)]
	public sealed class DisableOnConfigPanel : CustomUpdatedMonobehaviourBase
	{
		public DisableComponentsOn disableOn = new DisableComponentsOn();

		private bool m_lastState;

		public override int updateEvent1Index => 0;

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			bool flag = Singleton<ConfigPanel>.IsInScene && Singleton<ConfigPanel>.instance.isShowing;
			if (flag != m_lastState)
			{
				if (flag)
				{
					disableOn.OnComienza();
				}
				else
				{
					disableOn.OnTermina();
				}
				m_lastState = flag;
			}
		}
	}
}
