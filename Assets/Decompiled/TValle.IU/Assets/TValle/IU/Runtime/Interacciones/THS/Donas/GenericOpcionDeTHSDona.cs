using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public class GenericOpcionDeTHSDona : AplicableBehaviour, IModeloDeTHSDonaProductorDeItemInfo, IClickableSelectableTHSDonaItem, IGreyableTHSDonaItem
	{
		[Serializable]
		public class TextDeLocal
		{
			public Localizacion local;

			public string text;
		}

		[Serializable]
		public class TextDeLocalV2
		{
			public DisplayLocalizacion local;

			public string text;
		}

		public bool forzeGreyOut;

		public string defaultText;

		[CoolArrayItem]
		public List<TextDeLocal> textos = new List<TextDeLocal>();

		public List<TextDeLocalV2> textosV2 = new List<TextDeLocalV2>();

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

		public List<THSDonaController.RadialItemData> ObtenerModelos(out THSDonaController.OnEventoSimpleHandler onShowed, out THSDonaController.OnEventoSimpleHandler onClosed, out THSDonaController.OnEventoSimpleHandler onAceptar, out THSDonaController.OnEventoSimpleHandler onGoBack, LoaderDeTHSDona caller)
		{
			string description = defaultText.GetLocalizedText();
			TextDeLocal textDeLocal = textos.FirstOrDefault((TextDeLocal t) => t.local == Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
			if (textDeLocal != null)
			{
				description = textDeLocal.text.GetLocalizedText();
			}
			TextDeLocalV2 textDeLocalV = textosV2.FirstOrDefault((TextDeLocalV2 t) => t.local == Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId);
			if (textDeLocalV != null)
			{
				description = textDeLocalV.text;
			}
			m_EsGreyOutEventArgs.esGreyOut = false;
			m_EsGreyOutEventArgs.greyedOutEsInvisible = false;
			m_DescriptionOverridedEventArgs.description = description;
			onCheckGreyOutEvent?.Invoke(m_EsGreyOutEventArgs, this);
			OnCheckDescriptionOverridedEvent?.Invoke(m_DescriptionOverridedEventArgs, this);
			List<THSDonaController.RadialItemData> result = new List<THSDonaController.RadialItemData>
			{
				new THSDonaController.RadialItemData
				{
					key = GetInstanceID().ToString(),
					text = m_DescriptionOverridedEventArgs.description,
					onClicked = OnClicked,
					onSelectedStateChanged = OnEventoDeBotonSelectionHandler,
					grayOut = (forzeGreyOut || m_EsGreyOutEventArgs.esGreyOut),
					hidden = ((forzeGreyOut || m_EsGreyOutEventArgs.esGreyOut) && m_EsGreyOutEventArgs.greyedOutEsInvisible)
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
		}

		protected virtual void OnEventoDeBotonSelectionHandler(THSDonaController.CurrentUserData currentUserData, bool selected, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			onOpcionSelectionChanged?.Invoke(currentUserData, dona, sender, this);
		}

		protected virtual void OnAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onAceptar?.Invoke(currentUserData, sender, this);
		}

		protected virtual void OnGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onGoBack?.Invoke(currentUserData, sender, this);
		}

		protected virtual void OnShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onShowed?.Invoke(currentUserData, sender, this);
		}

		protected virtual void OnClosed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onClosed?.Invoke(currentUserData, sender, this);
		}
	}
}
