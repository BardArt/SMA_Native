using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public abstract class MapaConLazyLoadLista<TItem> : AplicableScriptable
	{
		[NonSerialized]
		private List<TItem> m_items;

		public int Count => items.Count;

		public List<TItem> items
		{
			get
			{
				if (!Application.isPlaying)
				{
					List<TItem> list = new List<TItem>();
					LoadLista(list);
					return list;
				}
				if (m_items == null)
				{
					m_items = new List<TItem>();
				}
				if (m_items.Count == 0)
				{
					LoadLista(m_items);
				}
				return m_items;
			}
		}

		protected abstract void LoadLista(List<TItem> lista);
	}
}
