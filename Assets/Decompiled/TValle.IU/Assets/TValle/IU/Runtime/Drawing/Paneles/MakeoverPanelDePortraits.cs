using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class MakeoverPanelDePortraits : PanelBaseSingleModel<MakeoverPortraitsModel>
	{
		public MakeoverPortraitsModel portraitsModel => m_model;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}
	}
}
