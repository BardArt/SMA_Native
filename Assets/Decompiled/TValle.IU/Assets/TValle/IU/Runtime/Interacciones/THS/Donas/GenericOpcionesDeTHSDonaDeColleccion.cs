using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public abstract class GenericOpcionesDeTHSDonaDeColleccion : AplicableBehaviour, IModeloDeTHSDonaProductorDeItemInfo, IClickableSelectableTHSDonaItem
	{
		public OnClickItemOpcionDeTHSDonaEvent onOpcionClicked = new OnClickItemOpcionDeTHSDonaEvent();

		public OnClickItemOpcionDeTHSDonaEvent onOpcionSelectionChanged = new OnClickItemOpcionDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onAceptar = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onGoBack = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onShowed = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onClosed = new OnInteractDeTHSDonaEvent();

		[SerializeField]
		private List<int> m_selectedIndices = new List<int>();

		[SerializeField]
		private List<THSDonaController.RadialItemData> m_selected = new List<THSDonaController.RadialItemData>();

		private HashSet<int> m_selectedIndicesSet = new HashSet<int>();

		OnClickItemOpcionDeTHSDonaEvent IClickableSelectableTHSDonaItem.onOpcionClicked => onOpcionClicked;

		OnClickItemOpcionDeTHSDonaEvent IClickableSelectableTHSDonaItem.onOpcionSelectionChanged => onOpcionSelectionChanged;

		public abstract int count { get; }

		public IReadOnlyList<int> selectedIndices => m_selectedIndices;

		public IReadOnlyList<THSDonaController.RadialItemData> selected => m_selected;

		public IReadOnlyCollection<int> selectedIndicesSet => m_selectedIndicesSet;

		public List<THSDonaController.RadialItemData> ObtenerModelos(out THSDonaController.OnEventoSimpleHandler onShowed, out THSDonaController.OnEventoSimpleHandler onClosed, out THSDonaController.OnEventoSimpleHandler onAceptar, out THSDonaController.OnEventoSimpleHandler onGoBack, LoaderDeTHSDona caller)
		{
			OnLoadingItems(caller);
			try
			{
				List<int> list = new List<int>();
				for (int i = 0; i < count; i++)
				{
					if (PuedeDibujarIndex(i))
					{
						list.Add(i);
					}
				}
				List<THSDonaController.RadialItemData> list2 = new List<THSDonaController.RadialItemData>(list.Count);
				foreach (int item2 in list)
				{
					bool grayOut = IndexEsGreyOut(item2);
					THSDonaController.RadialItemData item = new THSDonaController.RadialItemData
					{
						grayOut = grayOut,
						hidden = false,
						text = TextDeIndex(item2),
						id = item2,
						key = KeyDeIndex(item2),
						onClicked = OnClicked,
						onSelectedStateChanged = OnSelectedStateChanged
					};
					list2.Add(item);
				}
				onAceptar = OnAceptar;
				onGoBack = OnGoBack;
				onShowed = OnShowed;
				onClosed = OnClosed;
				return list2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				onAceptar = null;
				onGoBack = null;
				onShowed = null;
				onClosed = null;
				return new List<THSDonaController.RadialItemData>();
			}
			finally
			{
				OnLoadedItems(caller);
			}
		}

		private void OnClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			OnItemClicked(currentUserData, dona, sender);
			onOpcionClicked?.Invoke(currentUserData, dona, sender, this);
		}

		private void OnSelectedStateChanged(THSDonaController.CurrentUserData currentUserData, bool isSelected, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			m_selected.Clear();
			m_selected.AddRange(currentUserData.radialItemsData.Where((THSDonaController.RadialItemData item) => currentUserData.radialsSelectedSet.Contains(item.key)));
			IEnumerable<int> enumerable = m_selected.Select((THSDonaController.RadialItemData item) => item.id);
			m_selectedIndices.Clear();
			m_selectedIndices.AddRange(enumerable);
			m_selectedIndicesSet.Clear();
			m_selectedIndicesSet.UnionWith(enumerable);
			OnItemSelectedStateChanged(currentUserData, isSelected, dona, sender);
			onOpcionSelectionChanged?.Invoke(currentUserData, dona, sender, this);
		}

		private void OnAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			OnUserAceptar(currentUserData, sender);
			onAceptar?.Invoke(currentUserData, sender, this);
		}

		private void OnGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			OnUserGoBack(currentUserData, sender);
			onGoBack?.Invoke(currentUserData, sender, this);
		}

		private void OnShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			m_selectedIndices.Clear();
			m_selectedIndicesSet.Clear();
			m_selected.Clear();
			OnDonaShowed(currentUserData, sender);
			onShowed?.Invoke(currentUserData, sender, this);
		}

		private void OnClosed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			OnDonaClosed(currentUserData, sender);
			onShowed?.Invoke(currentUserData, sender, this);
		}

		protected abstract void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender);

		protected abstract void OnItemSelectedStateChanged(THSDonaController.CurrentUserData currentUserData, bool selected, THSDonaController dona, THSDonaController.RadialItemData sender);

		protected abstract void OnUserAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender);

		protected abstract void OnUserGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender);

		protected abstract void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender);

		protected abstract void OnDonaClosed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender);

		protected abstract bool PuedeDibujarIndex(int index);

		protected abstract bool IndexEsGreyOut(int index);

		protected abstract string TextDeIndex(int index);

		protected abstract string KeyDeIndex(int index);

		protected abstract void OnLoadingItems(LoaderDeTHSDona caller);

		protected abstract void OnLoadedItems(LoaderDeTHSDona caller);
	}
}
