using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Select a Pose...", alignment = TextAlignmentOptions.MidlineLeft, color = ColorEnum.black, fontSize = 18)]
	[Panel(tipo = TipoDePanel.scrollableDePosePortraits)]
	public class PosePortraitsModel : PortraitsModelBase<MultipleValorElemento<string, bool>>
	{
		[AsyncDrawed]
		[PosePortrait]
		public List<MultipleValorElemento<string, bool>> disponibles;

		public override List<MultipleValorElemento<string, bool>> protraitsDisponibles => disponibles;

		public event Action<PosePortraitsModel> onBindig;

		protected override void OnBindig()
		{
			this.onBindig?.Invoke(this);
		}

		[MemberValueChangedListener(member = "disponibles")]
		protected void OnOverallChanged(IUIElementoConValor elemento)
		{
			ScrollablePosePortraitPanel scrollablePosePortraitPanel = (ScrollablePosePortraitPanel)base.panel;
			for (int i = 0; i < scrollablePosePortraitPanel.portraits.Count; i++)
			{
				if (scrollablePosePortraitPanel.portraits[i].toggle.isOn)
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
