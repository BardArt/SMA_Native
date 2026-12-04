using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Panel(height = 500)]
	[Modelo]
	[Label("Designer", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	public class DesignerOptionsModel
	{
		public event Action<DesignerOptionsModel> editApparenceClicked;

		public event Action<DesignerOptionsModel> editOutfitClicked;

		[Label("Retouch her appearance.", "US")]
		[AccionName("EditAppearance")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void EditAppearance()
		{
			this.editApparenceClicked?.Invoke(this);
		}

		[Label("Retouch her personality.(Under Construction)", "US")]
		[AccionName("EditPersonality")]
		[ClickableLabelDescriptable(confirmar = false, enabled = false)]
		public void EditPersonality()
		{
		}

		[Separador]
		[Label("Edit Outfit.", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void EditOutfit()
		{
			this.editOutfitClicked?.Invoke(this);
		}
	}
}
