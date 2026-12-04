using System;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.Controlladores.Gestos;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Menus.UI
{
	public sealed class OpcionesDeTHSDonaDeLoadCustomGesturesConDialogue : GenericOpcionesDeTHSDonaDeKeys<int>
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEjecutar;

		public bool esDetener;

		private Character m_owner;

		private ControlladorDeGestosDeModelaje m_ControlladorDeGestosDeModelaje;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_owner = this.GetComponentEnRoot<Character>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
			m_ControlladorDeGestosDeModelaje = this.GetComponentEnRoot<ControlladorDeGestosDeModelaje>();
			if (m_ControlladorDeGestosDeModelaje == null)
			{
				throw new ArgumentNullException("m_ControlladorDeGestosDeModelaje", "m_ControlladorDeGestosDeModelaje null reference.");
			}
		}

		protected override void LoadKeys(HashSetList<int> resultado)
		{
			resultado.Add(1);
		}

		protected override int KeyDeItemKey(string key, int index)
		{
			return m_dibujando[index];
		}

		protected override string KeyDeIndex(int index)
		{
			return m_dibujando[index].ToString();
		}

		protected override string TextDeKey(int key)
		{
			try
			{
				return "Do This";
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return key.ToString();
			}
		}

		protected override void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			base.OnDonaShowed(currentUserData, sender);
			esDetener = false;
		}

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			if (Singleton<ModalWindow>.instance.isShowing)
			{
				return;
			}
			GesturePortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarGesturePortraitsDialog();
			diag.panelDePortraits.portraitsModel.staring += delegate(PortraitsModelBase<MultipleValorElemento<string, bool>> model)
			{
				if (model.protraitsDisponibles.ContieneIndex(model.currentSelected))
				{
					string item = model.protraitsDisponibles[model.currentSelected].item1;
					if (string.IsNullOrWhiteSpace(item))
					{
						if (Application.isEditor)
						{
							Debug.LogWarning("Nombre a cargar es invalido: " + item, this);
						}
						else
						{
							Debug.LogError("Nombre a cargar es invalido: " + item, this);
						}
					}
					else
					{
						if (!DialogueManager.IsConversationActive)
						{
							DialogueLua.SetVariable("SELECTED_GESTURE_TEXTO", base.selected.Last().text);
							DialogueLua.SetVariable("SELECTED_CUSTOM_GESTURE_NAME", item);
							m_owner.TrySerConversarzado(MainChar.current, m_conversationEjecutar);
						}
						Singleton<ModalWindow>.instance.Clear(diag);
					}
				}
			};
			diag.panelDePortraits.portraitsModel.canceling += delegate
			{
				Singleton<ModalWindow>.instance.Clear(diag);
			};
			dona.StopDrawing();
		}

		protected override void OnLoadedItems(LoaderDeTHSDona caller)
		{
		}

		protected override void OnUserAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
		}

		protected override void OnUserGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
		}
	}
}
