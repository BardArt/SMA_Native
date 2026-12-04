using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class PanelDeInterpretationPortraits : PanelBaseSingleModel<InterpretationPortraitsModel>
	{
		public InterpretationPortraitsModel portraitsModel => m_model;
	}
}
