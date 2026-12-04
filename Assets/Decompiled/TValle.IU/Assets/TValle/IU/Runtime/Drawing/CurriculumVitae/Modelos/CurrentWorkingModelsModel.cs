using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;

namespace Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Select a Model...", alignment = TextAlignmentOptions.MidlineLeft, color = ColorEnum.black, fontSize = 18)]
	[Panel(tipo = TipoDePanel.scrollableWorkingModelsPortraits)]
	public class CurrentWorkingModelsModel : PortraitsModelBase<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>>
	{
		[AsyncDrawed]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowInfo")]
		[WorkingModelPortrait]
		public List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> disponibles;

		public Func<int, string> infoGetter;

		public override List<MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>> protraitsDisponibles => disponibles;

		public event Action<CurrentWorkingModelsModel> onBindig;

		public event Action<string> onPortraitClicked;

		protected override void OnBindig()
		{
			this.onBindig?.Invoke(this);
		}

		protected override void Binded(IUIPanel to)
		{
			base.Binded(to);
			if (to.elementoPorModelo.TryGetValue("Start", out var value))
			{
				value.transform.gameObject.SetActive(value: false);
			}
		}

		[MemberClickedListener(member = "disponibles")]
		protected void OnPortraitClicked(IUIElementoClickable elemento)
		{
			if (elemento is SelectablePortraitBase)
			{
				this.onPortraitClicked?.Invoke(((SelectablePortraitBase)elemento).idDeProtrait);
			}
		}

		private string ShowInfo(out float widthMod, int index)
		{
			widthMod = 0.5f;
			return infoGetter(index);
		}
	}
}
