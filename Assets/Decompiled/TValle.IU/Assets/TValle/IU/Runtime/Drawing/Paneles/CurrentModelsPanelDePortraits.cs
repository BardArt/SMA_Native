using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class CurrentModelsPanelDePortraits : PanelBaseSingleModel<CurrentWorkingModelsModel>
	{
		public CurrentWorkingModelsModel portraitsModel => m_model;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}
	}
}
