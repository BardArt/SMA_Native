using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	[Obsolete("usar la version para THS")]
	public class GenericOpcionDeDona : CustomUpdatedMonobehaviourBase, IOpcionesDeDonaProductor
	{
		[Serializable]
		public class TextDeLocal
		{
			public Localizacion local;

			public string text;
		}

		public bool forzeGreyOut;

		public bool clearOnClicked;

		public string defaultText;

		[CoolArrayItem]
		public List<TextDeLocal> textos = new List<TextDeLocal>();

		public OnCheckGreyOutEvent onCheckGreyOutEvent = new OnCheckGreyOutEvent();

		public OnClickEvent onOpcionClicked = new OnClickEvent();

		public OnClickOpcionDeDonaEvent onOpcionClickedCompleto = new OnClickOpcionDeDonaEvent();

		[NonSerialized]
		private EsGreyOutEventArgs m_EsGreyOutEventArgs = new EsGreyOutEventArgs();

		public IEnumerable<DonaDeInteraccionBase.Item> ObtenerItems(LoaderOpcionesDeDonaBase caller)
		{
			string text = defaultText;
			TextDeLocal textDeLocal = textos.FirstOrDefault((TextDeLocal t) => t.local == Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
			if (textDeLocal != null)
			{
				text = textDeLocal.text;
			}
			m_EsGreyOutEventArgs.esGreyOut = false;
			m_EsGreyOutEventArgs.greyedOutEsInvisible = false;
			onCheckGreyOutEvent?.Invoke(m_EsGreyOutEventArgs, this);
			List<DonaDeInteraccionBase.Item> result = new List<DonaDeInteraccionBase.Item>
			{
				new DonaDeInteraccionBase.Item
				{
					clickedCallback = Clicked,
					clickedCallbackCompleto = ClickedCompleto,
					grayOut = (forzeGreyOut || m_EsGreyOutEventArgs.esGreyOut),
					hidden = ((forzeGreyOut || m_EsGreyOutEventArgs.esGreyOut) && m_EsGreyOutEventArgs.greyedOutEsInvisible),
					text = text
				}
			};
			m_EsGreyOutEventArgs.esGreyOut = false;
			return result;
		}

		protected virtual void ClickedCompleto(IUIElementoConValor sender, DonaDeInteraccionBase dona)
		{
			onOpcionClickedCompleto?.Invoke(sender as BotonElementConValor, dona as DonaDeInteraccion);
			if (clearOnClicked)
			{
				dona.StopDrawing();
			}
		}

		protected virtual void Clicked()
		{
			onOpcionClicked?.Invoke();
		}
	}
}
