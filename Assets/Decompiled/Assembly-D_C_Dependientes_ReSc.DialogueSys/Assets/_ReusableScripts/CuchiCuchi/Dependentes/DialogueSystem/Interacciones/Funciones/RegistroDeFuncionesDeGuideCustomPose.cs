using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Funciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Textos;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Interacciones.Funciones
{
	public class RegistroDeFuncionesDeGuideCustomPose : CustomMonobehaviour
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("PoseActualEsConsentida", this, GetType().GetMethod("PoseActualEsConsentida"));
			Lua.RegisterFunction("EsConsentidoMoverTodosLosHuesos", this, GetType().GetMethod("EsConsentidoMoverTodosLosHuesos"));
			Lua.RegisterFunction("PoseActualMuestraPartePrivada", this, GetType().GetMethod("PoseActualMuestraPartePrivada"));
			Lua.RegisterFunction("DijoGuiarPoseCustomNoConsentida", this, GetType().GetMethod("DijoGuiarPoseCustomNoConsentida"));
			Lua.RegisterFunction("RegisDijoGuiarPoseCustomNoConsentida", this, GetType().GetMethod("RegisDijoGuiarPoseCustomNoConsentida"));
			Lua.RegisterFunction("BorrarDijoGuiarPoseCustomNoConsentida", this, GetType().GetMethod("BorrarDijoGuiarPoseCustomNoConsentida"));
			Lua.RegisterFunction("AlgunaPoseEjecutandose", this, GetType().GetMethod("AlgunaPoseEjecutandose"));
			Lua.RegisterFunction("ActivarPoseEditMode", this, GetType().GetMethod("ActivarPoseEditMode"));
			Lua.RegisterFunction("DetenerCurrentPose", this, GetType().GetMethod("DetenerCurrentPose"));
			Lua.RegisterFunction("RegistrarPedidoFallidoPoseGuideCustom", this, GetType().GetMethod("RegistrarPedidoFallidoPoseGuideCustom"));
			Lua.RegisterFunction("MiHuesoNoConsentidoLocalizado", this, GetType().GetMethod("MiHuesoNoConsentidoLocalizado"));
			Lua.RegisterFunction("MiParteMasNoConsentidoLocalizado", this, GetType().GetMethod("MiParteMasNoConsentidoLocalizado"));
			Lua.RegisterFunction("CustomPoseActualEsSobornada", this, GetType().GetMethod("CustomPoseActualEsSobornada"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("PoseActualEsConsentida");
			Lua.UnregisterFunction("EsConsentidoMoverTodosLosHuesos");
			Lua.UnregisterFunction("PoseActualMuestraPartePrivada");
			Lua.UnregisterFunction("DijoGuiarPoseCustomNoConsentida");
			Lua.UnregisterFunction("RegisDijoGuiarPoseCustomNoConsentida");
			Lua.UnregisterFunction("BorrarDijoGuiarPoseCustomNoConsentida");
			Lua.UnregisterFunction("AlgunaPoseEjecutandose");
			Lua.UnregisterFunction("ActivarPoseEditMode");
			Lua.UnregisterFunction("DetenerCurrentPose");
			Lua.UnregisterFunction("RegistrarPedidoFallidoPoseGuideCustom");
			Lua.UnregisterFunction("MiHuesoNoConsentidoLocalizado");
			Lua.UnregisterFunction("MiParteMasNoConsentidoLocalizado");
			Lua.UnregisterFunction("CustomPoseActualEsSobornada");
		}

		public bool CustomPoseActualEsSobornada()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				character.GetComponentInChildren<AnimController>();
				CustomPosesDeFemaleCharacter componentInChildren = character.GetComponentInChildren<CustomPosesDeFemaleCharacter>();
				int interactionID = componentInChildren.interacciones.ObtenerNextCustom().GetInteractionID();
				componentInChildren.ObtenerPrepararCustomPoseOnEditMode(interactionID).SetCustomPoseSkeletonToCurrentSkeletonPose();
				ConsentCorrupted consentCorrupted = RegistroDeFuncionesDeAI.ObtenerConsentForzadoDeConversante();
				InteraccionDeCharacter interaccionDeCharacter = componentInChildren.interacciones.ObtenerBase(interactionID);
				if (interaccionDeCharacter == null || interaccionDeCharacter.instancia == null)
				{
					Debug.LogWarning("Consentido ejecutar pose " + interactionID + " por que no existe pose en character.", character);
					return true;
				}
				InteraccionPersonalidadData component = interaccionDeCharacter.instancia.GetComponent<InteraccionPersonalidadData>();
				if (component == null)
				{
					Debug.LogWarning("Consentido ejecutar pose " + interactionID + " por que no existe InteraccionExponePartes en interaccion.", character);
					return true;
				}
				component.ObtenerExponiendoPartes(out var exponiendo, out var _);
				for (int i = 0; i < exponiendo.Count; i++)
				{
					if (consentCorrupted.EsCorrupted(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, exponiendo[i], ParteQuePuedeEstimular.boca, null))
					{
						return true;
					}
				}
				return false;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string MiHuesoNoConsentidoLocalizado()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				ParteDelCuerpoHumano parteDelCuerpoHumano = (string.IsNullOrWhiteSpace(DialogueLua.GetVariable("CURRENT_GUIDING_POSE_BONE_MAS_NO_CONSENTIDO").AsString) ? RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable("CURRENT_GUIDING_POSE_BONE_MENOS_CONSENTIDO").AsString) : RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable("CURRENT_GUIDING_POSE_BONE_MAS_NO_CONSENTIDO").AsString));
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miHueso = parteDelCuerpoHumano;
				DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(parteDelCuerpoHumano, usarPrimero: false);
				string text;
				if (character is FemaleChar)
				{
					text = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, character.GetComponentInChildren<Personalidad>()?.ObtenerRestriccion() ?? RestriccionDeEdad.adolecentes, Sexo.femenino, parteDelCuerpoHumano);
					Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miHuesoWasFemale = true;
				}
				else
				{
					text = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, RestriccionDeEdad.adultos, Sexo.masculino, parteDelCuerpoHumano);
					Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miHuesoWasFemale = false;
				}
				return ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo.plural, DireccionDeEstimulo.recibida) + " " + text;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string MiParteMasNoConsentidoLocalizado()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				ParteDelCuerpoHumano parteDelCuerpoHumano = (string.IsNullOrWhiteSpace(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MAS_NO_CONSENTIDA").AsString) ? RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA").AsString) : RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MAS_NO_CONSENTIDA").AsString));
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParte = parteDelCuerpoHumano;
				DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(parteDelCuerpoHumano, usarPrimero: false);
				string text;
				if (character is FemaleChar)
				{
					text = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, character.GetComponentInChildren<Personalidad>()?.ObtenerRestriccion() ?? RestriccionDeEdad.adolecentes, Sexo.femenino, parteDelCuerpoHumano);
					Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParteWasFemale = true;
				}
				else
				{
					text = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, RestriccionDeEdad.adultos, Sexo.masculino, parteDelCuerpoHumano);
					Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParteWasFemale = false;
				}
				return ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo.plural, DireccionDeEstimulo.recibida) + " " + text;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public void RegistrarPedidoFallidoPoseGuideCustom()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				PeticionEstadoDeInteraccionesConAI componentInChildren = character.GetComponentInChildren<PeticionEstadoDeInteraccionesConAI>(includeInactive: true);
				int iDFlag = character.GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerFirstEjecutandosePrimaria()?.id ?? DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt;
				bool asBool = DialogueLua.GetVariable("SELECTED_POSE_PUEDE_EJECUTARSE").AsBool;
				componentInChildren.IDFlag = iDFlag;
				componentInChildren.RegistrarToggle(MainChar.current, unaSolaVez: true, ParteQuePuedeEstimular.boca, asBool, ejecutarAnimacionForzando: false, null, CambiaPoseActual: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void ActivarPoseEditMode(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				BoneGuiable.ActivateSkeletonEditorModeAsync(Singleton<CharacteresActivos>.instance.Obtener<Character>(id2));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void DetenerCurrentPose(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerFirstEjecutandosePrimaria()?.instancia?.Detener();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoGuiarPoseCustomNoConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeRegistroDePeticionesDeGuiarPose componentInChildrenNotNull = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeGuiarPose>();
				if (!Enum.TryParse<ParteDelCuerpoHumano>(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA").AsString, out var result))
				{
					return false;
				}
				return componentInChildrenNotNull.EstaRegistrardaGuiarPoseNegadaPorParte(result);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoGuiarPoseCustomNoConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeRegistroDePeticionesDeGuiarPose componentInChildrenNotNull = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeGuiarPose>();
				if (Enum.TryParse<ParteDelCuerpoHumano>(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA").AsString, out var result))
				{
					componentInChildrenNotNull.RegistrarGuiarPoseNegadaPorParte(result);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void BorrarDijoGuiarPoseCustomNoConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeRegistroDePeticionesDeGuiarPose componentInChildrenNotNull = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeGuiarPose>();
				if (Enum.TryParse<ParteDelCuerpoHumano>(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA").AsString, out var result))
				{
					componentInChildrenNotNull.BorrarGuiarPoseNegadaPorParte(result);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool PoseActualMuestraPartePrivada(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				character.GetComponentInChildren<AnimController>();
				CustomPosesDeFemaleCharacter componentInChildren = character.GetComponentInChildren<CustomPosesDeFemaleCharacter>();
				int interactionID = componentInChildren.interacciones.ObtenerNextCustom().GetInteractionID();
				componentInChildren.ObtenerPrepararCustomPoseOnEditMode(interactionID).SetCustomPoseSkeletonToCurrentSkeletonPose();
				componentInChildren.interacciones.ObtenerBase(interactionID).instancia.GetComponent<InteraccionPersonalidadData>().ObtenerExponiendoPartes(out var exponiendo, out var _);
				for (int i = 0; i < exponiendo.Count; i++)
				{
					if (exponiendo[i].EsPrivadaSocialmenteVisual())
					{
						return true;
					}
				}
				return false;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool PoseActualEsConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				character.GetComponentInChildren<AnimController>();
				Personalidad componentInChildren = character.GetComponentInChildren<Personalidad>();
				CustomPosesDeFemaleCharacter componentInChildren2 = character.GetComponentInChildren<CustomPosesDeFemaleCharacter>();
				int interactionID = componentInChildren2.interacciones.ObtenerNextCustom().GetInteractionID();
				componentInChildren2.ObtenerPrepararCustomPoseOnEditMode(interactionID).SetCustomPoseSkeletonToCurrentSkeletonPose();
				ConsentNecesario componentInChildren3 = character.GetComponentInChildren<ConsentNecesario>();
				float menosOffsetMod;
				ParteDelCuerpoHumano menorConsentida;
				float? masNoConsentidaOffsetMod;
				ParteDelCuerpoHumano? masNoConsentida;
				bool flag = RegistroDeFuncionesDeCambioDePose.EsConsentidoEjecutarPose(character, componentInChildren3, interactionID, modificarResultado: false, out menosOffsetMod, out menorConsentida, out masNoConsentidaOffsetMod, out masNoConsentida, componentInChildren, componentInChildren2.interacciones);
				if (!flag)
				{
					DialogueLua.SetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA", menorConsentida.ToString());
					if (masNoConsentida.HasValue)
					{
						DialogueLua.SetVariable("CURRENT_POSE_PARTE_MAS_NO_CONSENTIDA", masNoConsentida.Value.ToString());
					}
					else
					{
						DialogueLua.SetVariable("CURRENT_POSE_PARTE_MAS_NO_CONSENTIDA", string.Empty);
					}
				}
				DialogueLua.SetVariable("SELECTED_POSE_PUEDE_EJECUTARSE", flag);
				return flag;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsConsentidoMoverTodosLosHuesos(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				character.GetComponentInChildren<Personalidad>();
				InteraccionesBasicasDeFemale componentInChildren = character.GetComponentInChildren<InteraccionesBasicasDeFemale>();
				bool ejecutandose;
				ParteDelCuerpoHumano parteDelCuerpo;
				ParteDelCuerpoHumano[] array = (from b in ((InteraccionPrimariaBase)componentInChildren.ObtenerBase(componentInChildren.ObtenerCurrentCustom(out ejecutandose).GetInteractionID()).instancia).interactionRootBone.GetComponentsInChildren<BoneGuiable>()
					where b.boneInfo.humanBone.TryParceToParteDelCuerpoHumano(out parteDelCuerpo)
					select b).Select(delegate(BoneGuiable b)
				{
					b.boneInfo.humanBone.TryParceToParteDelCuerpoHumano(out parteDelCuerpo);
					return parteDelCuerpo;
				}).Distinct().ToArray();
				ConsentNecesario componentInChildren2 = character.GetComponentInChildren<ConsentNecesario>();
				ParteDelCuerpoHumano menorConsentida = ParteDelCuerpoHumano.pecho;
				ParteDelCuerpoHumano? masNoConsentida = null;
				float menosOffsetMod;
				float? masNoConsentidaOffsetMod;
				bool flag = array.Length == 0 || EsConsentidoGuiarPartes(componentInChildren2, array, out menosOffsetMod, out menorConsentida, out masNoConsentidaOffsetMod, out masNoConsentida);
				if (!flag)
				{
					DialogueLua.SetVariable("CURRENT_GUIDING_POSE_BONE_MENOS_CONSENTIDO", menorConsentida.ToString());
					if (masNoConsentida.HasValue)
					{
						DialogueLua.SetVariable("CURRENT_GUIDING_POSE_BONE_MAS_NO_CONSENTIDO", masNoConsentida.Value.ToString());
					}
					else
					{
						DialogueLua.SetVariable("CURRENT_GUIDING_POSE_BONE_MAS_NO_CONSENTIDO", string.Empty);
					}
				}
				return flag;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool AlgunaPoseEjecutandose(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				character.GetComponentInChildren<Personalidad>();
				return character.GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerFirstEjecutandosePrimaria() != null;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public static bool EsConsentidoGuiarPartes(ConsentNecesario necesario, IReadOnlyList<ParteDelCuerpoHumano> partes, out float menosOffsetMod, out ParteDelCuerpoHumano menorConsentida, out float? masNoConsentidaOffsetMod, out ParteDelCuerpoHumano? masNoConsentida)
		{
			if (partes.Count == 0)
			{
				throw new InvalidOperationException();
			}
			float consentRequeridoMod = 1f;
			return necesario.TodosConsentidosConJerarquia(ConsentNecesario.Contextos.All, partes, TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.boca, out menosOffsetMod, out menorConsentida, out masNoConsentidaOffsetMod, out masNoConsentida, consentRequeridoMod);
		}
	}
}
