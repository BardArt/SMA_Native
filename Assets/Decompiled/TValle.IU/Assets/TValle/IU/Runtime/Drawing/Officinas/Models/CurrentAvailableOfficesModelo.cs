using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;

namespace Assets.TValle.IU.Runtime.Drawing.Officinas.Models
{
	[Serializable]
	[Modelo]
	[Label("Select an Office...", alignment = TextAlignmentOptions.MidlineLeft, color = ColorEnum.black, fontSize = 18)]
	[Panel(tipo = TipoDePanel.scrollableOfficePortraits)]
	public class CurrentAvailableOfficesModelo : PortraitsModelBase<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>>
	{
		[DescripcionDinamica(dinamicoMethodTarget = "ShowInfo")]
		[OfficePortrait(imageIsDiskAsset = true)]
		public List<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>> disponibles;

		public Func<int, string> infoGetter;

		public override List<MultipleValorElemento<string, string, string, SelectablePortraitCargarThumbnailHandler, bool>> protraitsDisponibles => disponibles;

		public event Action<CurrentAvailableOfficesModelo> onBindig;

		protected override void OnBindig()
		{
			this.onBindig?.Invoke(this);
		}

		protected override void Binded(IUIPanel to)
		{
			base.Binded(to);
		}

		private string ShowInfo(out float widthMod, int index)
		{
			widthMod = 1.2f;
			return infoGetter(index);
		}

		[MemberValueChangedListener(member = "disponibles")]
		protected void OnOverallChanged(IUIElementoConValor elemento)
		{
			ScrollableOfficePortraitPanel scrollableOfficePortraitPanel = (ScrollableOfficePortraitPanel)base.panel;
			for (int i = 0; i < scrollableOfficePortraitPanel.portraits.Count; i++)
			{
				if (scrollableOfficePortraitPanel.portraits[i].toggle.isOn)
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
