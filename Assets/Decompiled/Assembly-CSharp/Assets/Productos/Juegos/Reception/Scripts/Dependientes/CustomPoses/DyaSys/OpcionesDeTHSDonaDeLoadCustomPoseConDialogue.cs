using System;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.IU.Runtime.Modales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.CustomPoses.DyaSys
{
	public sealed class OpcionesDeTHSDonaDeLoadCustomPoseConDialogue : GenericOpcionesDeTHSDonaDeKeys<int>
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationEjecutar;

		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationDetener;

		private Character m_owner;

		private InteraccionesBasicasDeFemale m_interacciones;

		private InteraccionDeCharacterFemenino m_customInteraccionA;

		private InteraccionDeCharacterFemenino m_customInteraccionB;

		public bool esDetener;

		private InteraccionTransicionController m_InteraccionTransicionController;

		public IInteraccionesDeCharacter interacciones => m_interacciones;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_owner = this.GetComponentEnRoot<Character>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
			m_interacciones = this.GetComponentEnRoot<InteraccionesBasicasDeFemale>();
			if (m_interacciones == null)
			{
				throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
			}
			m_customInteraccionA = m_interacciones.Obtener(InteraccionPrimariaName.customA.GetInteractionID());
			if (m_customInteraccionA == null)
			{
				throw new ArgumentNullException("m_customInteraccionA", "m_customInteraccionA null reference.");
			}
			m_customInteraccionB = m_interacciones.Obtener(InteraccionPrimariaName.customB.GetInteractionID());
			if (m_customInteraccionB == null)
			{
				throw new ArgumentNullException("m_customInteraccionB", "m_customInteraccionB null reference.");
			}
			m_InteraccionTransicionController = this.GetComponentEnRoot<InteraccionTransicionController>();
			if (m_InteraccionTransicionController == null)
			{
				throw new ArgumentNullException("m_InteraccionTransicionController", "m_InteraccionTransicionController null reference.");
			}
		}

		protected override bool IndexEsGreyOut(int index)
		{
			if (!base.IndexEsGreyOut(index))
			{
				return m_InteraccionTransicionController.currentStado.Ejecutandose(0);
			}
			return true;
		}

		protected override void LoadKeys(HashSetList<int> resultado)
		{
			resultado.Add(InteraccionPrimariaName.customA.GetInteractionID());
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
			if (key != InteraccionPrimariaName.customA.GetInteractionID())
			{
				throw new NotSupportedException();
			}
			try
			{
				Interaccion instancia = m_customInteraccionA.instancia;
				bool flag = EsDetener(null);
				return instancia.GetComponent<InteraccionStrings>().segunda.CurrentTextFormal(flag);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return key.ToString();
			}
		}

		private InteraccionDeCharacterFemenino GetInter(InteraccionPrimariaName interName)
		{
			return interName switch
			{
				InteraccionPrimariaName.customA => m_customInteraccionA, 
				InteraccionPrimariaName.customB => m_customInteraccionB, 
				_ => throw new ArgumentOutOfRangeException(interName.ToString()), 
			};
		}

		private bool EsDetener(InteraccionDeCharacter inter)
		{
			bool result = false;
			if (inter == null)
			{
				inter = m_interacciones.ObtenerFirstEjecutandosePrimaria();
			}
			if (inter != null && (inter?.instancia?.algunaEstaEjecutandose ?? false) && inter.id != InteraccionPrimariaName.customA.GetInteractionID() && inter.id != InteraccionPrimariaName.customB.GetInteractionID())
			{
				result = true;
			}
			return result;
		}

		protected override void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			base.OnDonaShowed(currentUserData, sender);
			esDetener = false;
		}

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			if (base.selectedKeys.Last() != InteraccionPrimariaName.customA.GetInteractionID())
			{
				throw new NotSupportedException();
			}
			InteraccionDeCharacter inter = m_interacciones.ObtenerFirstEjecutandosePrimaria();
			esDetener = EsDetener(inter);
			if (esDetener)
			{
				DialogueLua.SetVariable("SELECTED_POSE_ID", inter.id);
				DialogueLua.SetVariable("SELECTED_POSE_ES_DETENER", esDetener);
				DialogueLua.SetVariable("SELECTED_POSE_PUEDE_EJECUTARSE", false);
				DialogueLua.SetVariable("SELECTED_POSE_FORZAR_EJECUTADO", false);
				DialogueLua.SetVariable("SELECTED_POSE_TEXTO", base.selected.Last().text);
				DialogueLua.SetVariable("SELECTED_CUSTOM_POSE_CARGADA", false);
				DialogueLua.SetVariable("SELECTED_POSE_TRY_USAR_TRANSICION", false);
				m_owner.TrySerConversarzado(MainChar.current, m_conversationDetener);
				dona.StopDrawing();
			}
			else
			{
				if (Singleton<ModalWindow>.instance.isShowing)
				{
					return;
				}
				PosePortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarPosePortraitsDialog();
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
								m_interacciones.ObtenerNextCustom(out var nextCustom, out var _);
								DialogueLua.SetVariable("SELECTED_POSE_ID", nextCustom.GetInteractionID());
								DialogueLua.SetVariable("SELECTED_POSE_ES_DETENER", esDetener);
								DialogueLua.SetVariable("SELECTED_POSE_PUEDE_EJECUTARSE", false);
								DialogueLua.SetVariable("SELECTED_POSE_FORZAR_EJECUTADO", false);
								DialogueLua.SetVariable("SELECTED_POSE_TEXTO", base.selected.Last().text);
								DialogueLua.SetVariable("SELECTED_CUSTOM_POSE_NAME", item);
								DialogueLua.SetVariable("SELECTED_CUSTOM_POSE_CARGADA", false);
								DialogueLua.SetVariable("SELECTED_POSE_TRY_USAR_TRANSICION", inter != null && (inter.id == InteraccionPrimariaName.customA.GetInteractionID() || inter.id == InteraccionPrimariaName.customB.GetInteractionID()));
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
