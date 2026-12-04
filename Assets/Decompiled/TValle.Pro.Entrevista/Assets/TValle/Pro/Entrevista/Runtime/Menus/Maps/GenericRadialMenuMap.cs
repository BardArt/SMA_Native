using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Menus.Maps
{
	[CreateAssetMenu(fileName = "GenericRadialMenuMap", menuName = "Objetos/Activities/GenericRadialMenuMap")]
	public class GenericRadialMenuMap : RadialMenuMap, IRadialMenuMap
	{
		public List<RadialMenuMap> subMenus = new List<RadialMenuMap>();

		public bool forzeGreyOut;

		public string defaultText;

		[CoolArrayItem]
		public List<GenericOpcionDeTHSDona.TextDeLocal> textos = new List<GenericOpcionDeTHSDona.TextDeLocal>();

		public List<GenericOpcionDeTHSDona.TextDeLocalV2> textosV2 = new List<GenericOpcionDeTHSDona.TextDeLocalV2>();

		public OnCheckGreyOutEvent onCheckGreyOutEvent = new OnCheckGreyOutEvent();

		public OnCheckDescriptionOverridedEvent OnCheckDescriptionOverridedEvent = new OnCheckDescriptionOverridedEvent();

		public OnClickItemOpcionDeTHSDonaEvent onOpcionClicked = new OnClickItemOpcionDeTHSDonaEvent();

		public OnClickItemOpcionDeTHSDonaEvent onOpcionSelectionChanged = new OnClickItemOpcionDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onAceptar = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onGoBack = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onShowed = new OnInteractDeTHSDonaEvent();

		public OnInteractDeTHSDonaEvent onClosed = new OnInteractDeTHSDonaEvent();

		public virtual void OnClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			onOpcionClicked?.Invoke(currentUserData, dona, sender, this);
		}

		public virtual void OnEventoDeBotonSelectionHandler(THSDonaController.CurrentUserData currentUserData, bool selected, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			onOpcionSelectionChanged?.Invoke(currentUserData, dona, sender, this);
		}

		public virtual void OnAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onAceptar?.Invoke(currentUserData, sender, this);
		}

		public virtual void OnGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onGoBack?.Invoke(currentUserData, sender, this);
		}

		public virtual void OnShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onShowed?.Invoke(currentUserData, sender, this);
		}

		public virtual void OnClosed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			onClosed?.Invoke(currentUserData, sender, this);
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				playTimeVisible = false,
				text = "Add missing locals"
			};
		}
	}
}
