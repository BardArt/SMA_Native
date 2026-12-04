using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles
{
	public class ScrollablePortraitPanelBase<TProtrait> : ScrollablePanel where TProtrait : SelectablePortraitBase
	{
		public Transform panelParaTitle;

		private List<TProtrait> m_retratos = new List<TProtrait>();

		private Queue<TProtrait> m_toLoad = new Queue<TProtrait>();

		public override bool requiereFixDeScrollRect => false;

		public IReadOnlyList<TProtrait> portraits => m_retratos;

		public override Transform padreParaTitulos => panelParaTitle;

		public override void AddElementos(IEnumerable<KeyValuePair<string, IUIElemento>> pares)
		{
			base.AddElementos(pares);
			foreach (KeyValuePair<string, IUIElemento> pare in pares)
			{
				TProtrait val = pare.Value as TProtrait;
				if (!(val == null))
				{
					m_retratos.Add(val);
					m_toLoad.Enqueue(val);
					val.onValueChangedPre.AddListener(OnValueChangedPre);
				}
			}
			StartCoroutine(ScrollablePanelConBuscadorYFavoritos.RoutineLoadImages(m_toLoad));
		}

		public override void AddElementOnAsyncMode(string model, IUIElemento element)
		{
			base.AddElementOnAsyncMode(model, element);
			TProtrait val = element as TProtrait;
			if (!(val == null))
			{
				m_retratos.Add(val);
				val.onValueChangedPre.AddListener(OnValueChangedPre);
				StartCoroutine(ScrollablePanelConBuscadorYFavoritos.RoutineLoadImage(val));
			}
		}

		private void OnValueChangedPre(IUIElementoConValor portraitElemento)
		{
			TProtrait val = (TProtrait)portraitElemento;
			if (val.toggle.isOn)
			{
				for (int i = 0; i < m_retratos.Count; i++)
				{
					TProtrait val2 = m_retratos[i];
					if (val2 == val)
					{
						val2.grayOut.enabled = false;
						continue;
					}
					val2.SetValor(valor: false, silenced: true);
					val2.grayOut.enabled = true;
				}
			}
			else
			{
				for (int j = 0; j < m_retratos.Count; j++)
				{
					TProtrait val3 = m_retratos[j];
					val3.grayOut.enabled = false;
					val3.SetValor(valor: false, silenced: true);
				}
			}
		}
	}
}
