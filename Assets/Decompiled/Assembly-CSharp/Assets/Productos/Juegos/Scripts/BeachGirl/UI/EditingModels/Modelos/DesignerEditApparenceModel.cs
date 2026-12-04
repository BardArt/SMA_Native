using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Panel(tipo = TipoDePanel.panel1by1, height = 1000, width = 800)]
	[Modelo]
	[Label("Apparence")]
	[FontProConfigUI(alignment = TextAlignmentOptions.Midline, color = ColorEnum.white)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	public class DesignerEditApparenceModel : BindableModel
	{
		[Modelo]
		[ParentPanelTarget(index = 0)]
		public DesignerEditApparenceHoldersModel holdersModel = new DesignerEditApparenceHoldersModel();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public DesignerEditApparenceAlteratorsModel alteratorsModel = new DesignerEditApparenceAlteratorsModel();

		public event Action<DesignerEditApparenceModel> onDoneClicked;

		[Label("Done", "US")]
		[BotonDePanel]
		public void Done()
		{
			this.onDoneClicked?.Invoke(this);
		}

		protected override void Bindig()
		{
			base.Bindig();
			holdersModel.LoadElements();
		}
	}
}
