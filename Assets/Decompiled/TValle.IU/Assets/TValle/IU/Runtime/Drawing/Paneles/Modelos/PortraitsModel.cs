using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Select a Model...", alignment = TextAlignmentOptions.MidlineLeft, color = ColorEnum.black, fontSize = 18)]
	[Panel(tipo = TipoDePanel.scrollableDePortraits)]
	public class PortraitsModel : PortraitsModelBase<MultipleValorElemento<string, bool>>
	{
		[AsyncDrawed]
		[Portrait]
		public List<MultipleValorElemento<string, bool>> disponibles;

		public override List<MultipleValorElemento<string, bool>> protraitsDisponibles => disponibles;

		protected override void OnBindig()
		{
			disponibles = (from e in ArchivosEnDisco.ExistentesPorFechaModificacion(".png", out var _, GameFolders.Tipo.charactersV2, GameFolders.Tipo.characters)
				select new MultipleValorElemento<string, bool>(e, Item2: false)).ToList();
		}

		[MemberValueChangedListener(member = "disponibles")]
		protected void OnOverallChanged(IUIElementoConValor elemento)
		{
			ScrollablePortraitPanel scrollablePortraitPanel = (ScrollablePortraitPanel)base.panel;
			for (int i = 0; i < scrollablePortraitPanel.portraits.Count; i++)
			{
				if (scrollablePortraitPanel.portraits[i].toggle.isOn)
				{
					base.isSelected = true;
					m_currentSelected = i;
					return;
				}
			}
			m_currentSelected = -1;
			base.isSelected = false;
		}
	}
}
