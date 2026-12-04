using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public abstract class GenericOpcionesDeTHSDonaDeKeys<TKey> : GenericOpcionesDeTHSDonaDeColleccion where TKey : IEquatable<TKey>
	{
		[SerializeField]
		private List<TKey> m_selectedKeys = new List<TKey>();

		protected HashSetList<TKey> m_dibujando = new HashSetList<TKey>();

		public IReadOnlyList<TKey> selectedKeys => m_selectedKeys;

		public override int count => m_dibujando.Count;

		protected abstract void LoadKeys(HashSetList<TKey> resultado);

		protected abstract string TextDeKey(TKey key);

		protected abstract TKey KeyDeItemKey(string key, int index);

		protected sealed override void OnLoadingItems(LoaderDeTHSDona caller)
		{
			LoadKeys(m_dibujando);
		}

		protected override void OnDonaClosed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			m_dibujando.Clear();
		}

		protected override void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			m_selectedKeys.Clear();
		}

		protected override void OnItemSelectedStateChanged(THSDonaController.CurrentUserData currentUserData, bool isSelected, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			m_selectedKeys.Clear();
			for (int i = 0; i < base.selected.Count; i++)
			{
				THSDonaController.RadialItemData radialItemData = base.selected[i];
				m_selectedKeys.Add(KeyDeItemKey(radialItemData.key, radialItemData.id));
			}
		}

		protected sealed override bool PuedeDibujarIndex(int index)
		{
			return true;
		}

		protected override bool IndexEsGreyOut(int index)
		{
			return false;
		}

		protected sealed override string TextDeIndex(int index)
		{
			return TextDeKey(m_dibujando[index]);
		}
	}
}
