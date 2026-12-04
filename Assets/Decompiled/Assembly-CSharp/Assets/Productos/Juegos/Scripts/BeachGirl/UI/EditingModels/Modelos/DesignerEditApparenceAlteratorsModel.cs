using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.Midline)]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, width = 450)]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	public class DesignerEditApparenceAlteratorsModel
	{
		[NonSerialized]
		[Ignore]
		public string title = "Alterators";

		[Ignore]
		public HolderDeAlteradores currentHolder;

		[Ignore]
		public List<Alterador> currentAlteradores;

		[Modelo]
		public List<DesignerEditApparenceAlteratorModel> alteratorSlidersModels;

		public string GetTittle()
		{
			return title;
		}
	}
}
