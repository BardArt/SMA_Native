using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Jobs.Models;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Jobs.Paneles
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class CurrentAvailableJobsPortraits : PanelBaseSingleModel<CurrentAvailableJobsModelo>
	{
		public CurrentAvailableJobsModelo portraitsModel => m_model;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}
	}
}
