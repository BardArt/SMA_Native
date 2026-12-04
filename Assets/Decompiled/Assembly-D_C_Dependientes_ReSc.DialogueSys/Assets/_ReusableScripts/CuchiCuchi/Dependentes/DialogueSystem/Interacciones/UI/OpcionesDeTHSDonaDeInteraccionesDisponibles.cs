using System;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Interacciones.UI
{
	public abstract class OpcionesDeTHSDonaDeInteraccionesDisponibles : GenericOpcionesDeTHSDonaDeKeys<int>
	{
		private InteraccionesBasicasDeFemale m_interacciones;

		private Personalidad m_personalidad;

		public bool esDetener;

		public bool ejecutarForzando;

		public bool puedeEjecutarse;

		private InteraccionTransicionController m_InteraccionTransicionController;

		public IInteraccionesDeCharacter interacciones => m_interacciones;

		public Personalidad personalidad => m_personalidad;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interacciones = this.GetComponentEnRoot<InteraccionesBasicasDeFemale>();
			if (m_interacciones == null)
			{
				throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
			}
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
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

		protected abstract bool LoadOnlyEjecutandose();

		protected override void LoadKeys(HashSetList<int> resultado)
		{
			for (int i = 0; i < m_interacciones.interaccionesPrimarias.Count; i++)
			{
				InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = m_interacciones.interaccionesPrimarias[i];
				if (!interaccionDeCharacterFemenino.instancia.gameObject.activeInHierarchy)
				{
					continue;
				}
				Interaccion instancia = interaccionDeCharacterFemenino.instancia;
				if (!(instancia?.GetComponent<InteraccionStrings>() == null) && !(instancia?.GetComponent<InteraccionPersonalidadData>() == null))
				{
					if (instancia.algunaEstaEjecutandose)
					{
						resultado.Clear();
						resultado.Add(interaccionDeCharacterFemenino.id);
						break;
					}
					if (interaccionDeCharacterFemenino.id != InteraccionPrimariaName.customA.GetInteractionID() && interaccionDeCharacterFemenino.id != InteraccionPrimariaName.customB.GetInteractionID() && instancia.PuedeEjecutarse() && m_interacciones.ContieneAndIsValido(interaccionDeCharacterFemenino.id) && !LoadOnlyEjecutandose())
					{
						resultado.Add(interaccionDeCharacterFemenino.id);
					}
				}
			}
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
				InteraccionStrings component = m_interacciones.interaccionPrimariaDeID[key].instancia.GetComponent<InteraccionStrings>();
				return component.segunda.CurrentTextFormal(component.segunda.GenericEsDetener());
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
			ejecutarForzando = false;
			puedeEjecutarse = false;
		}

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			esDetener = m_interacciones.ObtenerFirstEjecutandosePrimaria()?.instancia?.algunaEstaEjecutandose ?? false;
		}

		protected void SetVariables()
		{
			DialogueLua.SetVariable("SELECTED_POSE_ID", base.selectedKeys.Last());
			DialogueLua.SetVariable("SELECTED_POSE_ES_DETENER", esDetener);
			DialogueLua.SetVariable("SELECTED_POSE_PUEDE_EJECUTARSE", puedeEjecutarse);
			DialogueLua.SetVariable("SELECTED_POSE_FORZAR_EJECUTADO", ejecutarForzando);
			DialogueLua.SetVariable("SELECTED_POSE_TEXTO", base.selected.Last().text);
			DialogueLua.SetVariable("SELECTED_POSE_TRY_USAR_TRANSICION", false);
		}
	}
}
