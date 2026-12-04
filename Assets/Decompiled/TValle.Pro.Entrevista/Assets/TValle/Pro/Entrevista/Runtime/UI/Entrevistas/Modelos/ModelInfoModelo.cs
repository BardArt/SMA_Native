using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Selected Model", alignment = TextAlignmentOptions.MidlineRight)]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, controlChildHeight = false, controlChildWidth = true, childForceExpandHeight = false, childForceExpandWidth = true, width = 350)]
	public class ModelInfoModelo
	{
		[Ignore]
		public string id;

		[Modelo]
		public ModelImageModelo portrait = new ModelImageModelo();

		[LabelCortoLabelLargoPar]
		public LabelParData modelName = new LabelParData();

		[LabelCortoLabelLargoPar]
		public LabelParData salary = new LabelParData();

		[LabelCortoLabelLargoPar]
		public LabelParData commission = new LabelParData();

		[LabelCortoLabelLargoPar]
		public LabelParData fatigue = new LabelParData();

		[LabelCortoLabelLargoPar]
		public LabelParData JobInterests = new LabelParData();
	}
}
