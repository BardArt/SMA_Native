using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles.UI
{
	[Serializable]
	[LabelLocalizado("Profile Editor", "US")]
	[Modelo]
	[Panel(tipo = TipoDePanel.autoRatingPortraitEditor)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	[HelpPanelControl(listiner = "ShowGuide")]
	public class AutoRatingProfileModel : BindableModel
	{
		[Ignore]
		public int modo;

		[Modelo]
		[Panel(tipo = TipoDePanel.nestedContainer)]
		public object fieldsDeModo;

		public event Action<IUIElementoConValor, AutoRatingProfileModel> onChanged;

		[ModelValueChangedListener(escucharTodosLosElementosAnteriores = true)]
		public void OnModelChanged(IUIElementoConValor elemento)
		{
			this.onChanged?.Invoke(elemento, this);
		}

		public void ShowGuide()
		{
			InfoDialog modalPanel = Singleton<ModalWindow>.instance.MostrarBigInfoDialog();
			modalPanel.pregunta.text = "Create or load a profile for the upcoming campaign; the higher the campaign tier, the closer the models will resemble the profile.".GetLocalizedText();
			modalPanel.aceptar.onClick.AddListener(delegate
			{
				if (Singleton<ModalWindow>.IsInScene)
				{
					Singleton<ModalWindow>.instance.Clear(modalPanel);
				}
			});
		}
	}
}
