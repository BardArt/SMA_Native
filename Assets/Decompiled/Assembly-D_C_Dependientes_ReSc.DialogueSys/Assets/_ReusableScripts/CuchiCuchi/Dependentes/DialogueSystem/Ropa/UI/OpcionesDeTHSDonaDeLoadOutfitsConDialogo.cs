using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.IU.Runtime.Modales;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.UI
{
	public class OpcionesDeTHSDonaDeLoadOutfitsConDialogo : GenericOpcionesDeTHSDonaDeKeys<int>
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversation;

		private Character m_owner;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_owner = this.GetComponentEnRoot<Character>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
		}

		protected override string KeyDeIndex(int index)
		{
			return m_dibujando[index].ToString();
		}

		protected override int KeyDeItemKey(string key, int index)
		{
			return m_dibujando[index];
		}

		protected override void LoadKeys(HashSetList<int> resultado)
		{
			resultado.Add(0);
		}

		protected override string TextDeKey(int key)
		{
			return "Load";
		}

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			if (Singleton<ModalWindow>.instance.isShowing)
			{
				return;
			}
			OutfitPortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarOutfitPortraitsDialog();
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
							string data = string.Empty;
							SaveLoadOutfit.Cargar(item, out var image, ref data);
							ConjuntoDeRopa conjuntoDeRopa;
							try
							{
								if (data.Length == 0)
								{
									Singleton<MainCanvas>.instance.MostrartMsg("Custom Outfit", "Invalid Outfit File", 3f, waitInFront: true);
									return;
								}
								conjuntoDeRopa = JsonUtility.FromJson<ConjuntoDeRopa>(data);
								if (conjuntoDeRopa.piezas.Count == 0)
								{
									Singleton<MainCanvas>.instance.MostrartMsg("Custom Outfit", "Invalid Outfit File", 3f, waitInFront: true);
									return;
								}
							}
							finally
							{
								UnityEngine.Object.Destroy(image);
							}
							List<MapaDeRopa.RopaData> list = new List<MapaDeRopa.RopaData>();
							if (!ConjuntoDeRopa.VerificarYCorregirIntegridadPiezasConMsg(conjuntoDeRopa, list))
							{
								if (conjuntoDeRopa.piezas.Count == 0)
								{
									return;
								}
								data = JsonUtility.ToJson(conjuntoDeRopa);
							}
							RopaCubre ropaCubre = RopaCubre.None;
							for (int i = 0; i < list.Count; i++)
							{
								ropaCubre |= list[i].cubreFlag;
							}
							DialogueLua.SetVariable(DiccMemOutfits.currentConjuntoCubreFlags, (int)ropaCubre);
							DialogueLua.SetVariable(DiccMemOutfits.currentConjuntoSerializedData, data);
							m_owner.TrySerConversarzado(MainChar.current, m_conversation);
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
