using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.Pro.Entrevista.Runtime.Menus.Maps;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Menus
{
	public class SlaveOpcionDeTHSDona : AplicableBehaviour, IModeloDeTHSDonaProductorDeItemInfo, IClickableSelectableTHSDonaItem, IGreyableTHSDonaItem
	{
		[ReadOnlyUI]
		[SerializeField]
		private GenericRadialMenuMap m_master;

		public OnCheckGreyOutEvent onCheckGreyOutEvent = new OnCheckGreyOutEvent();

		public OnCheckDescriptionOverridedEvent OnCheckDescriptionOverridedEvent = new OnCheckDescriptionOverridedEvent();

		public OnClickItemOpcionDeTHSDonaEvent onOpcionClicked = new OnClickItemOpcionDeTHSDonaEvent();

		public OnClickItemOpcionDeTHSDonaEvent onOpcionSelectionChanged = new OnClickItemOpcionDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onAceptar = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onGoBack = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onShowed = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onClosed = new OnInteractDeTHSDonaEvent();

		[NonSerialized]
		private EsGreyOutEventArgs m_EsGreyOutEventArgs = new EsGreyOutEventArgs();

		[NonSerialized]
		private DescriptionOverridedEventArgs m_DescriptionOverridedEventArgs = new DescriptionOverridedEventArgs();

		OnCheckGreyOutEvent IGreyableTHSDonaItem.onCheckGreyOutEvent => onCheckGreyOutEvent;

		OnClickItemOpcionDeTHSDonaEvent IClickableSelectableTHSDonaItem.onOpcionClicked => onOpcionClicked;

		OnClickItemOpcionDeTHSDonaEvent IClickableSelectableTHSDonaItem.onOpcionSelectionChanged => onOpcionSelectionChanged;

		public int count => 1;

		public void SetMaster(GenericRadialMenuMap master)
		{
			if (master == null)
			{
				throw new ArgumentNullException("master", "master null reference.");
			}
			if (m_master != null)
			{
				throw new InvalidOperationException();
			}
			m_master = master;
		}

		public List<THSDonaController.RadialItemData> ObtenerModelos(out THSDonaController.OnEventoSimpleHandler onShowed, out THSDonaController.OnEventoSimpleHandler onClosed, out THSDonaController.OnEventoSimpleHandler onAceptar, out THSDonaController.OnEventoSimpleHandler onGoBack, LoaderDeTHSDona caller)
		{
			string description = m_master.defaultText.GetLocalizedText();
			GenericOpcionDeTHSDona.TextDeLocal textDeLocal = m_master.textos.FirstOrDefault((GenericOpcionDeTHSDona.TextDeLocal t) => t.local == Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
			if (textDeLocal != null)
			{
				description = textDeLocal.text.GetLocalizedText();
			}
			GenericOpcionDeTHSDona.TextDeLocalV2 textDeLocalV = m_master.textosV2.FirstOrDefault((GenericOpcionDeTHSDona.TextDeLocalV2 t) => t.local == Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
			if (textDeLocalV != null)
			{
				description = textDeLocalV.text;
			}
			m_EsGreyOutEventArgs.esGreyOut = false;
			m_EsGreyOutEventArgs.greyedOutEsInvisible = false;
			m_DescriptionOverridedEventArgs.description = description;
			onCheckGreyOutEvent?.Invoke(m_EsGreyOutEventArgs, this);
			OnCheckDescriptionOverridedEvent?.Invoke(m_DescriptionOverridedEventArgs, this);
			m_master.onCheckGreyOutEvent?.Invoke(m_EsGreyOutEventArgs, this);
			m_master.OnCheckDescriptionOverridedEvent?.Invoke(m_DescriptionOverridedEventArgs, this);
			List<THSDonaController.RadialItemData> result = new List<THSDonaController.RadialItemData>
			{
				new THSDonaController.RadialItemData
				{
					key = GetInstanceID().ToString(),
					text = m_DescriptionOverridedEventArgs.description,
					onClicked = OnClicked,
					onSelectedStateChanged = OnEventoDeBotonSelectionHandler,
					grayOut = (m_master.forzeGreyOut || m_EsGreyOutEventArgs.esGreyOut),
					hidden = ((m_master.forzeGreyOut || m_EsGreyOutEventArgs.esGreyOut) && m_EsGreyOutEventArgs.greyedOutEsInvisible)
				}
			};
			onAceptar = OnAceptar;
			onGoBack = OnGoBack;
			onShowed = OnShowed;
			onClosed = OnClosed;
			return result;
		}

		protected virtual void OnClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			onOpcionClicked?.Invoke(currentUserData, dona, sender, this);
			m_master.OnClicked(currentUserData, dona, sender);
		}

		protected virtual void OnEventoDeBotonSelectionHandler(THSDonaController.CurrentUserData currentUserData, bool selected, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			onOpcionSelectionChanged?.Invoke(currentUserData, dona, sender, this);
			m_master.OnEventoDeBotonSelectionHandler(currentUserData, selected, dona, sender);
		}

		protected virtual void OnAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onAceptar?.Invoke(currentUserData, sender, this);
			m_master.OnAceptar(currentUserData, sender);
		}

		protected virtual void OnGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onGoBack?.Invoke(currentUserData, sender, this);
			m_master.OnGoBack(currentUserData, sender);
		}

		protected virtual void OnShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onShowed?.Invoke(currentUserData, sender, this);
			m_master.OnShowed(currentUserData, sender);
		}

		protected virtual void OnClosed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onClosed?.Invoke(currentUserData, sender, this);
			m_master.OnClosed(currentUserData, sender);
		}
	}
}
