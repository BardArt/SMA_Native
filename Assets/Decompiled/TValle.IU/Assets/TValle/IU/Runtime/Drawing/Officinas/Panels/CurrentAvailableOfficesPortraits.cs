using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Officinas.Models;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Officinas.Panels
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class CurrentAvailableOfficesPortraits : PanelBaseSingleModel<CurrentAvailableOfficesModelo>
	{
		public CurrentAvailableOfficesModelo portraitsModel => m_model;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}
	}
}
