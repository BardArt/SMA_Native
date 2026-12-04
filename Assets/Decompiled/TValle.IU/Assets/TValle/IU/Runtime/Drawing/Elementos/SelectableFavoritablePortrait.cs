using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public abstract class SelectableFavoritablePortrait : SelectablePortraitBase
	{
		[SerializeField]
		private TextMeshProUGUI m_resaltoText;

		protected sealed override bool linkToggleAndElementClick => false;

		public override void SetValor(object valor, bool silenced)
		{
			if (valor is IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, string, bool>)
			{
				IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, string, bool> multipleValorElemento = (IMultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, string, bool>)valor;
				MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool> multipleValorElemento2 = new MultipleValorElemento<string, string, SelectablePortraitCargarThumbnailHandler, bool>
				{
					item1 = multipleValorElemento.item1,
					item2 = multipleValorElemento.item2,
					item3 = multipleValorElemento.item3,
					item4 = multipleValorElemento.item5
				};
				if (string.IsNullOrWhiteSpace(multipleValorElemento.item4))
				{
					m_resaltoText?.gameObject.SetActive(value: false);
				}
				else if (m_resaltoText != null)
				{
					m_resaltoText.gameObject.SetActive(value: true);
					m_resaltoText.text = multipleValorElemento.item4;
				}
				base.SetValor(multipleValorElemento2, silenced);
			}
			else
			{
				base.SetValor(valor, silenced);
			}
		}
	}
}
