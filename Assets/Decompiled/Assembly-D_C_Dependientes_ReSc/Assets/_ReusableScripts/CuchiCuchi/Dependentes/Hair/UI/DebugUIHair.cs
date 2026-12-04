using GPUTools.Hair.Scripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair.UI
{
	[RequireComponent(typeof(HairSettings))]
	public class DebugUIHair : CustomMonobehaviour
	{
		private HairSettings m_HairSettings;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HairSettings = GetComponent<HairSettings>();
		}

		private void OnGUI()
		{
			if (!(m_HairSettings == null) && GUILayout.Button("ReStartHair"))
			{
				m_HairSettings.ReStart();
			}
		}
	}
}
