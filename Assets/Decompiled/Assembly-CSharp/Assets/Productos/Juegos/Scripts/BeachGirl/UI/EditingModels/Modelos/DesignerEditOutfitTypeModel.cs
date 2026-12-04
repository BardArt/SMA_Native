using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Panel(tipo = TipoDePanel.panel1by1, height = 1000, width = 800)]
	[Modelo]
	[Label("OutfitType")]
	[FontProConfigUI(alignment = TextAlignmentOptions.Midline, color = ColorEnum.white)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	public class DesignerEditOutfitTypeModel : BindableModel
	{
		[Ignore]
		public MapaDeRopa.TipoDePrenda tipo;

		[Modelo]
		[ParentPanelTarget(index = 0)]
		public DesignerEditOutfitTypeExistentesModel existentesModel = new DesignerEditOutfitTypeExistentesModel();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public DesignerEditOutfitEditPrendasModel puestasModel = new DesignerEditOutfitEditPrendasModel();

		public event Action<DesignerEditOutfitTypeModel> goBackClicked;

		[Label("Go Back", "US")]
		[BotonDePanel]
		public void Done()
		{
			this.goBackClicked?.Invoke(this);
		}

		protected override void Bindig()
		{
			base.Bindig();
			existentesModel.LoadElements(tipo);
			puestasModel.LoadElements(tipo);
		}
	}
}
