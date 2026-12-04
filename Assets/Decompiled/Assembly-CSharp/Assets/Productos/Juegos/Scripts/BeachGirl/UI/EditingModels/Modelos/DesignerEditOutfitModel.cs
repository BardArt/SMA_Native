using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Panel(height = 800)]
	[Modelo]
	[Label("Select a category", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	public class DesignerEditOutfitModel
	{
		public event Action<DesignerEditOutfitModel, MapaDeRopa.TipoDePrenda> editTipoClicked;

		public event Action<DesignerEditOutfitModel> onDoneClicked;

		[Label("Hats", "US")]
		[ClickableLabel(confirmar = false)]
		public void HatGlases()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.hat);
		}

		[Label("Glasses", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditGlases()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.glases);
		}

		[Label("Tops", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditUpperBody()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.superior);
		}

		[Label("Bras", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditUpperBodyUnderwear()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.underwearSuperior);
		}

		[Label("Bottoms", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditLowerBody()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.inferior);
		}

		[Label("Panties", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditLowerBodyUnderwear()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.underwearInferior);
		}

		[Label("Gloves", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditGloves()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.gloves);
		}

		[Label("Socks", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditSocks()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.socks);
		}

		[Label("Shoes", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditShoes()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.shoes);
		}

		[Label("Suits", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditSuits()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.swimsuit);
		}

		[Label("Accessories", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditAccessories()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.accessories);
		}

		[Label("Top Accessories", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditSuperiorAccessories()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories);
		}

		[Label("Bottom Accessories", "US")]
		[ClickableLabel(confirmar = false)]
		public void EditInferiorAccessories()
		{
			this.editTipoClicked?.Invoke(this, MapaDeRopa.TipoDePrenda.underwearInferiorAccessories);
		}

		[Label("Done", "US")]
		[BotonDePanel]
		public void Done()
		{
			this.onDoneClicked?.Invoke(this);
		}
	}
}
