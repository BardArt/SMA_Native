using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using TMPro;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Auto Rating Profiles", alignment = TextAlignmentOptions.MidlineLeft, color = ColorEnum.black, fontStyle = FontStyles.Bold)]
	[Panel(tipo = TipoDePanel.autoRatingProfilesDeGrupos)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	[HelpPanelControl(listiner = "ShowGuide")]
	public class PortraitsDeGruposModel : BindableModel
	{
		public delegate void GrupoChangedHandler(int grupoIndex, object grupo, object panel, PortraitsDeGruposModel sender);

		[SelfDrawing(metodo = "ProductorDeGruposUI")]
		public List<MultipleValorElemento<string, bool>> grupos = new List<MultipleValorElemento<string, bool>>(10);

		public event GrupoChangedHandler onCambiar;

		public event GrupoChangedHandler onEditar;

		public event GrupoChangedHandler onRemover;

		protected IList<IUIElemento> ProductorDeGruposUI(IUIPanel panel)
		{
			AutoRatingProfilesDeGruposPanel autoRatingProfilesDeGruposPanel = (AutoRatingProfilesDeGruposPanel)panel;
			return new List<IUIElemento> { autoRatingProfilesDeGruposPanel.grupoA, autoRatingProfilesDeGruposPanel.grupoB, autoRatingProfilesDeGruposPanel.grupoC, autoRatingProfilesDeGruposPanel.grupoD, autoRatingProfilesDeGruposPanel.grupoF, autoRatingProfilesDeGruposPanel.grupoE, autoRatingProfilesDeGruposPanel.grupoG, autoRatingProfilesDeGruposPanel.grupoH, autoRatingProfilesDeGruposPanel.grupoI, autoRatingProfilesDeGruposPanel.grupoJ };
		}

		protected override void Binded(IUIPanel to)
		{
			base.Binded(to);
			AutoRatingProfilesDeGruposPanel obj = (AutoRatingProfilesDeGruposPanel)to;
			obj.onCambiar += P_onCambiar;
			obj.onEditar += P_onEditar;
			obj.onRemover += P_onRemover;
		}

		protected override void Clearing()
		{
			base.Clearing();
			AutoRatingProfilesDeGruposPanel autoRatingProfilesDeGruposPanel = (AutoRatingProfilesDeGruposPanel)base.panel;
			if (autoRatingProfilesDeGruposPanel != null)
			{
				autoRatingProfilesDeGruposPanel.onCambiar -= P_onCambiar;
				autoRatingProfilesDeGruposPanel.onEditar -= P_onEditar;
				autoRatingProfilesDeGruposPanel.onRemover -= P_onRemover;
			}
		}

		[Ignore]
		private void P_onRemover(int grupoIndex, object grupo, object sender)
		{
			this.onRemover?.Invoke(grupoIndex, grupo, sender, this);
		}

		[Ignore]
		private void P_onEditar(int grupoIndex, object grupo, object sender)
		{
			this.onEditar?.Invoke(grupoIndex, grupo, sender, this);
		}

		[Ignore]
		private void P_onCambiar(int grupoIndex, object grupo, object sender)
		{
			this.onCambiar?.Invoke(grupoIndex, grupo, sender, this);
		}

		public void ShowGuide()
		{
			InfoDialog modalPanel = Singleton<ModalWindow>.instance.MostrarBigInfoDialog();
			modalPanel.pregunta.text = "Assign your profiles to groups. There are a total of ten groups available, which will be unlocked as you progress through the game. These profiles are used to rate the models automatically.";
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
