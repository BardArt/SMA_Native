using System;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Funciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Textos;
using PixelCrushers.DialogueSystem;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Interacciones.Funciones
{
	public class RegistroDeFuncionesDeCambioDePose : CustomUpdatedMonobehaviourBase
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("PoseCambiarPlayerEsObstaculo", this, GetType().GetMethod("PoseCambiarPlayerEsObstaculo"));
			Lua.RegisterFunction("PoseCambiarHayObstaculo", this, GetType().GetMethod("PoseCambiarHayObstaculo"));
			Lua.RegisterFunction("CambioDePoseNombrePri", this, GetType().GetMethod("CambioDePoseNombrePri"));
			Lua.RegisterFunction("CambioDePoseNombreSeg", this, GetType().GetMethod("CambioDePoseNombreSeg"));
			Lua.RegisterFunction("PosePuedeCambiar", this, GetType().GetMethod("PosePuedeCambiar"));
			Lua.RegisterFunction("EstaAtadoEffector", this, GetType().GetMethod("EstaAtadoEffector"));
			Lua.RegisterFunction("EstaAtadoEffectorTodos", this, GetType().GetMethod("EstaAtadoEffectorTodos"));
			Lua.RegisterFunction("ParteAtadaPosesivoPri", this, GetType().GetMethod("ParteAtadaPosesivoPri"));
			Lua.RegisterFunction("ParteAtadaNombre", this, GetType().GetMethod("ParteAtadaNombre"));
			Lua.RegisterFunction("EsConsentidoCambioDePose", this, GetType().GetMethod("EsConsentidoCambioDePose"));
			Lua.RegisterFunction("AlgunaPoseConsentida", this, GetType().GetMethod("AlgunaPoseConsentida"));
			Lua.RegisterFunction("RegisDijoEstarAtadaTodas", this, GetType().GetMethod("RegisDijoEstarAtadaTodas"));
			Lua.RegisterFunction("DijoEstarAtadaTodas", this, GetType().GetMethod("DijoEstarAtadaTodas"));
			Lua.RegisterFunction("RegisDijoEstarAtada", this, GetType().GetMethod("RegisDijoEstarAtada"));
			Lua.RegisterFunction("DijoEstarAtada", this, GetType().GetMethod("DijoEstarAtada"));
			Lua.RegisterFunction("RegisDijoPoseNoConsentida", this, GetType().GetMethod("RegisDijoPoseNoConsentida"));
			Lua.RegisterFunction("DijoPoseNoConsentida", this, GetType().GetMethod("DijoPoseNoConsentida"));
			Lua.RegisterFunction("BorrarDijoPoseNoConsentida", this, GetType().GetMethod("BorrarDijoPoseNoConsentida"));
			Lua.RegisterFunction("RegisDijoPoseAceptada", this, GetType().GetMethod("RegisDijoPoseAceptada"));
			Lua.RegisterFunction("DijoPoseAceptada", this, GetType().GetMethod("DijoPoseAceptada"));
			Lua.RegisterFunction("RegisDijoPoseNingunaConsentida", this, GetType().GetMethod("RegisDijoPoseNingunaConsentida"));
			Lua.RegisterFunction("DijoPoseNingunaConsentida", this, GetType().GetMethod("DijoPoseNingunaConsentida"));
			Lua.RegisterFunction("BorrarDijoPoseNingunaConsentida", this, GetType().GetMethod("BorrarDijoPoseNingunaConsentida"));
			Lua.RegisterFunction("EsCustomPose", this, GetType().GetMethod("EsCustomPose"));
			Lua.RegisterFunction("EsoCosaLocalizadoPosing", this, GetType().GetMethod("EsoCosaLocalizadoPosing"));
			Lua.RegisterFunction("MiPartLocalizadoPosing", this, GetType().GetMethod("MiPartLocalizadoPosing"));
			Lua.RegisterFunction("TodasLasPeticionesDePosesConsentidas", this, GetType().GetMethod("TodasLasPeticionesDePosesConsentidas"));
			Lua.RegisterFunction("MiParteNoConsentidoLocalizado", this, GetType().GetMethod("MiParteNoConsentidoLocalizado"));
			Lua.RegisterFunction("PoseActualEsSobornada", this, GetType().GetMethod("PoseActualEsSobornada"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("PoseCambiarPlayerEsObstaculo");
			Lua.UnregisterFunction("PoseCambiarHayObstaculo");
			Lua.UnregisterFunction("CambioDePoseNombrePri");
			Lua.UnregisterFunction("CambioDePoseNombreSeg");
			Lua.UnregisterFunction("PosePuedeCambiar");
			Lua.UnregisterFunction("EstaAtadoEffector");
			Lua.UnregisterFunction("EstaAtadoEffectorTodos");
			Lua.UnregisterFunction("ParteAtadaPosesivoPri");
			Lua.UnregisterFunction("ParteAtadaNombre");
			Lua.UnregisterFunction("EsConsentidoCambioDePose");
			Lua.UnregisterFunction("AlgunaPoseConsentida");
			Lua.UnregisterFunction("RegisDijoEstarAtadaTodas");
			Lua.UnregisterFunction("DijoEstarAtadaTodas");
			Lua.UnregisterFunction("RegisDijoEstarAtada");
			Lua.UnregisterFunction("DijoEstarAtada");
			Lua.UnregisterFunction("RegisDijoPoseNoConsentida");
			Lua.UnregisterFunction("DijoPoseNoConsentida");
			Lua.UnregisterFunction("BorrarDijoPoseNoConsentida");
			Lua.UnregisterFunction("RegisDijoPoseAceptada");
			Lua.UnregisterFunction("DijoPoseAceptada");
			Lua.UnregisterFunction("RegisDijoPoseNingunaConsentida");
			Lua.UnregisterFunction("DijoPoseNingunaConsentida");
			Lua.UnregisterFunction("BorrarDijoPoseNingunaConsentida");
			Lua.UnregisterFunction("EsCustomPose");
			Lua.UnregisterFunction("EsoCosaLocalizadoPosing");
			Lua.UnregisterFunction("MiPartLocalizadoPosing");
			Lua.UnregisterFunction("TodasLasPeticionesDePosesConsentidas");
			Lua.UnregisterFunction("MiParteNoConsentidoLocalizado");
			Lua.UnregisterFunction("PoseActualEsSobornada");
		}

		public string MiParteNoConsentidoLocalizado()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				ParteDelCuerpoHumano parteDelCuerpoHumano = RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA").AsString);
				DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(parteDelCuerpoHumano, usarPrimero: false);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParte = parteDelCuerpoHumano;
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

		public string EsoCosaLocalizadoPosing()
		{
			try
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano = RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA").AsString);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.esoCosa = parteDelCuerpoHumano;
				return ObtenerDialogosUtil.ObtenerEsoCosa(RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(parteDelCuerpoHumano, usarPrimero: false).plural, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string MiPartLocalizadoPosing()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				ParteDelCuerpoHumano parteDelCuerpoHumano = RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA").AsString);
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

		public bool TodasLasPeticionesDePosesConsentidas(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				ConsentNecesario componentInChildren = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<ConsentNecesario>();
				ParteDelCuerpoHumano menosConsentidaParte = ParteDelCuerpoHumano.pecho;
				ParteDelCuerpoHumano? masNoConsentida = null;
				ParteDelCuerpoHumano[] array = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsFemenina()
					select p).ToArray();
				float menosOffsetMod;
				float? masNoConsentidaOffsetMod;
				bool flag = array.Length == 0 || componentInChildren.TodosConsentidosConJerarquia(ConsentNecesario.Contextos.All, array, TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.boca, out menosOffsetMod, out menosConsentidaParte, out masNoConsentidaOffsetMod, out masNoConsentida);
				if (!flag)
				{
					DialogueLua.SetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA", menosConsentidaParte.ToString());
					if (masNoConsentida.HasValue)
					{
						DialogueLua.SetVariable("CURRENT_POSE_PARTE_MAS_NO_CONSENTIDA", masNoConsentida.Value.ToString());
					}
					else
					{
						DialogueLua.SetVariable("CURRENT_POSE_PARTE_MAS_NO_CONSENTIDA", string.Empty);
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

		public bool EsCustomPose()
		{
			try
			{
				int asInt = DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt;
				return asInt == InteraccionPrimariaName.customA.GetInteractionID() || asInt == InteraccionPrimariaName.customB.GetInteractionID();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}

		public string CambioDePoseNombrePri(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				InteraccionStrings component = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerBase(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt)
					.instancia.GetComponent<InteraccionStrings>();
				if (component == null)
				{
					return DialogueLua.GetVariable("SELECTED_POSE_TEXTO").AsString.ToLowerInvariant();
				}
				bool asBool = DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool;
				return component.primera.CurrentTextLower(asBool);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string CambioDePoseNombreSeg(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				InteraccionStrings component = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerBase(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt)
					.instancia.GetComponent<InteraccionStrings>();
				if (component == null)
				{
					return DialogueLua.GetVariable("SELECTED_POSE_TEXTO").AsString.ToLowerInvariant();
				}
				bool asBool = DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool;
				return component.segunda.CurrentTextLower(asBool);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public bool PosePuedeCambiar(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				if (DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool)
				{
					return true;
				}
				if (!character.GetComponentInChildren<IInteraccionesDeCharacter>().TryObtenerSiEsValida(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt, out var interaccion))
				{
					return false;
				}
				return interaccion.PuedeEjecutarse();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string EstaAtadoEffector(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				if (!character.GetComponentInChildren<IInteraccionesDeCharacter>().TryObtenerSiEsValida(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt, out var interaccion))
				{
					return null;
				}
				if (!EnConflicto(character, interaccion, out var enConflicto))
				{
					return null;
				}
				return enConflicto.ToString();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return null;
			}
		}

		public bool EstaAtadoEffectorTodos(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return EnConflictoTodos(Singleton<CharacteresActivos>.instance.Obtener<Character>(id2));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string ParteAtadaPosesivoPri(string id, string effectorName)
		{
			try
			{
				if (!Enum.TryParse<FullBodyBipedEffector>(effectorName, out var result))
				{
					result = FullBodyBipedEffector.Body;
				}
				ParteDelCuerpoHumano parteDelCuerpoHumano = result.ParceAParteHumama();
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.parteAtada = parteDelCuerpoHumano;
				return ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroDeCurrentLocalization(parteDelCuerpoHumano).plural, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string ParteAtadaNombre(string id, string effectorName)
		{
			try
			{
				if (!Enum.TryParse<FullBodyBipedEffector>(effectorName, out var result))
				{
					result = FullBodyBipedEffector.Body;
				}
				ParteDelCuerpoHumano parteDelCuerpoHumano = result.ParceAParteHumama();
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.parteAtada = parteDelCuerpoHumano;
				return Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroDeCurrentLocalization(parteDelCuerpoHumano).NoMutado(0, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public bool PoseActualEsSobornada()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				IInteraccionesDeCharacter componentInChildren = character.GetComponentInChildren<IInteraccionesDeCharacter>();
				ConsentCorrupted consentCorrupted = RegistroDeFuncionesDeAI.ObtenerConsentForzadoDeConversante();
				int asInt = DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt;
				InteraccionDeCharacter interaccionDeCharacter = componentInChildren.ObtenerBase(asInt);
				if (interaccionDeCharacter == null || interaccionDeCharacter.instancia == null)
				{
					Debug.LogWarning("Consentido ejecutar pose " + asInt + " por que no existe pose en character.", character);
					return true;
				}
				InteraccionPersonalidadData component = interaccionDeCharacter.instancia.GetComponent<InteraccionPersonalidadData>();
				if (component == null)
				{
					Debug.LogWarning("Consentido ejecutar pose " + asInt + " por que no existe InteraccionExponePartes en interaccion.", character);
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

		public bool EsConsentidoCambioDePose(string id, bool modificarResultado)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				Personalidad componentInChildren = character.GetComponentInChildren<Personalidad>();
				IInteraccionesDeCharacter componentInChildren2 = character.GetComponentInChildren<IInteraccionesDeCharacter>();
				if (DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool)
				{
					DialogueLua.SetVariable("SELECTED_POSE_PUEDE_EJECUTARSE", true);
					return true;
				}
				ConsentNecesario componentInChildren3 = character.GetComponentInChildren<ConsentNecesario>();
				float menosOffsetMod;
				ParteDelCuerpoHumano menorConsentida;
				float? masNoConsentidaOffsetMod;
				ParteDelCuerpoHumano? masNoConsentida;
				bool flag = EsConsentidoEjecutarPose(character, componentInChildren3, DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt, modificarResultado, out menosOffsetMod, out menorConsentida, out masNoConsentidaOffsetMod, out masNoConsentida, componentInChildren, componentInChildren2);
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

		public bool AlgunaPoseConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<ConsentNecesario>().AlgunoConsentidoSinJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool DijoEstarAtadaTodas(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>().EstaRegistrardaDijoEstarAtadaTodas();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoEstarAtadaTodas(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>().RegistrarDijoEstarAtadaTodas();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoEstarAtada(string id, string effectorName)
		{
			try
			{
				FullBodyBipedEffector effector = (FullBodyBipedEffector)Enum.Parse(typeof(FullBodyBipedEffector), effectorName);
				Guid id2 = Guid.Parse(id);
				return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>().EstaRegistrardaDijoEstarAtada(effector);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoEstarAtada(string id, string effectorName)
		{
			try
			{
				FullBodyBipedEffector effector = (FullBodyBipedEffector)Enum.Parse(typeof(FullBodyBipedEffector), effectorName);
				Guid id2 = Guid.Parse(id);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>().RegistrarDijoEstarAtada(effector);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoPoseNoConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeRegistroDePeticionesDeEjecutarPose componentInChildrenNotNull = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>();
				return (!EsCustomPose()) ? componentInChildrenNotNull.EstaRegistrardaPoseNegadaV2(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt) : componentInChildrenNotNull.EstaRegistrardaPoseNegadaV2(DialogueLua.GetVariable("SELECTED_CUSTOM_POSE_NAME").AsString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoPoseNoConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeRegistroDePeticionesDeEjecutarPose componentInChildrenNotNull = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>();
				if (EsCustomPose())
				{
					componentInChildrenNotNull.RegistrarPoseNegadaV2(DialogueLua.GetVariable("SELECTED_CUSTOM_POSE_NAME").AsString);
				}
				else
				{
					componentInChildrenNotNull.RegistrarPoseNegadaV2(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void BorrarDijoPoseNoConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeRegistroDePeticionesDeEjecutarPose componentInChildrenNotNull = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>();
				if (EsCustomPose())
				{
					componentInChildrenNotNull.BorrarPoseNegadaV2(DialogueLua.GetVariable("SELECTED_CUSTOM_POSE_NAME").AsString);
				}
				else
				{
					componentInChildrenNotNull.BorrarPoseNegadaV2(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoPoseAceptada(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeRegistroDePeticionesDeEjecutarPose componentInChildrenNotNull = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>();
				return (!EsCustomPose()) ? componentInChildrenNotNull.EstaRegistrardaPoseAceptadaV2(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt) : componentInChildrenNotNull.EstaRegistrardaPoseAceptadaV2(DialogueLua.GetVariable("SELECTED_CUSTOM_POSE_NAME").AsString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoPoseAceptada(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeRegistroDePeticionesDeEjecutarPose componentInChildrenNotNull = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>();
				if (EsCustomPose())
				{
					componentInChildrenNotNull.RegistrarPoseAceptadaV2(DialogueLua.GetVariable("SELECTED_CUSTOM_POSE_NAME").AsString);
				}
				else
				{
					componentInChildrenNotNull.RegistrarPoseAceptadaV2(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoPoseNingunaConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>().EstaRegistrardaDijoTodasNegadas();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoPoseNingunaConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>().RegistrarDijoTodasNegadas();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void BorrarDijoPoseNingunaConsentida(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeEjecutarPose>().BorrarDijoTodasNegadas();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool PoseCambiarPlayerEsObstaculo(string id)
		{
			try
			{
				if (DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool)
				{
					return false;
				}
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				InteraccionChecker[] array = (character.GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerBase(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt)?.instancia).GetComponent<InteraccionCheckers>()?.checkersRoot?.GetComponentsInChildren<InteraccionChecker>(includeInactive: true);
				if (array == null || array.Length == 0)
				{
					return false;
				}
				bool flag = false;
				foreach (InteraccionChecker interaccionChecker in array)
				{
					InteraccionChecker.Checking checking = interaccionChecker.checking;
					interaccionChecker.checking = InteraccionChecker.Checking.SoloPlayer();
					flag = flag || interaccionChecker.DoCheck(character as AnimatorCharacter);
					interaccionChecker.checking = checking;
				}
				return flag;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool PoseCambiarHayObstaculo(string id)
		{
			try
			{
				if (DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool)
				{
					return false;
				}
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				InteraccionChecker[] array = (character.GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerBase(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt)?.instancia).GetComponent<InteraccionCheckers>()?.checkersRoot?.GetComponentsInChildren<InteraccionChecker>(includeInactive: true);
				if (array == null || array.Length == 0)
				{
					return false;
				}
				bool flag = false;
				foreach (InteraccionChecker interaccionChecker in array)
				{
					flag = flag || interaccionChecker.DoCheck(character as AnimatorCharacter);
				}
				return flag;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		private static bool EnConflicto(Character c, Interaccion inter, out FullBodyBipedEffector enConflicto)
		{
			AtadurasPorUsuarioController componentInChildren = c.GetComponentInChildren<AtadurasPorUsuarioController>();
			if (componentInChildren == null)
			{
				enConflicto = FullBodyBipedEffector.Body;
				return false;
			}
			foreach (InteraccionEffectorParInfo effectorsInteraction in inter.datosDeParesDeEfecctors.effectorsInteractions)
			{
				if (effectorsInteraction.activado && effectorsInteraction.isValid && componentInChildren.EstaAtado(effectorsInteraction.fullBodyBipedEffector))
				{
					enConflicto = effectorsInteraction.fullBodyBipedEffector;
					return true;
				}
			}
			enConflicto = FullBodyBipedEffector.Body;
			return false;
		}

		private static bool EnConflictoTodos(Character c)
		{
			AtadurasPorUsuarioController componentInChildren = c.GetComponentInChildren<AtadurasPorUsuarioController>();
			if (componentInChildren == null)
			{
				return false;
			}
			return componentInChildren.EstanTodosAtados();
		}

		public static bool EsConsentidoEjecutarPose(Character character, ConsentNecesario necesario, int poseID, bool modificarResultado, Personalidad personalidad = null, IInteraccionesDeCharacter interacciones = null)
		{
			float menosOffsetMod;
			ParteDelCuerpoHumano menorConsentida;
			float? masNoConsentidaOffsetMod;
			ParteDelCuerpoHumano? masNoConsentida;
			return EsConsentidoEjecutarPose(character, necesario, poseID, modificarResultado, out menosOffsetMod, out menorConsentida, out masNoConsentidaOffsetMod, out masNoConsentida, personalidad, interacciones);
		}

		public static bool EsConsentidoEjecutarPose(Character character, ConsentNecesario necesario, int poseID, bool modificarResultado, out float menosOffsetMod, out ParteDelCuerpoHumano menorConsentida, out float? masNoConsentidaOffsetMod, out ParteDelCuerpoHumano? masNoConsentida, Personalidad personalidad = null, IInteraccionesDeCharacter interacciones = null)
		{
			if (interacciones == null)
			{
				interacciones = character.GetComponentInChildren<IInteraccionesDeCharacter>();
			}
			menosOffsetMod = 0f;
			menorConsentida = ParteDelCuerpoHumano.pecho;
			masNoConsentida = null;
			masNoConsentidaOffsetMod = null;
			InteraccionDeCharacter interaccionDeCharacter = interacciones.ObtenerBase(poseID);
			if (interaccionDeCharacter == null || interaccionDeCharacter.instancia == null)
			{
				Debug.LogWarning("Consentido ejecutar pose " + poseID + " por que no existe pose en character.", character);
				return true;
			}
			InteraccionPersonalidadData component = interaccionDeCharacter.instancia.GetComponent<InteraccionPersonalidadData>();
			if (component == null)
			{
				Debug.LogWarning("Consentido ejecutar pose " + poseID + " por que no existe InteraccionExponePartes en interaccion.", character);
				return true;
			}
			if (personalidad == null)
			{
				personalidad = character.GetComponentInChildren<Personalidad>();
			}
			Personalidad.Tipo tipo = personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false);
			float consentRequeridoMod = component.ObtenerDificultadDeTipoDePersonalidad(tipo);
			component.ObtenerExponiendoPartes(out var exponiendo, out var exponiendoSet);
			if (exponiendo.Count == 0)
			{
				return true;
			}
			bool flag = necesario.TodosConsentidosConJerarquia(ConsentNecesario.Contextos.All, exponiendo, TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.boca, out menosOffsetMod, out menorConsentida, out masNoConsentidaOffsetMod, out masNoConsentida, consentRequeridoMod);
			if (!flag)
			{
				return false;
			}
			if (!modificarResultado)
			{
				return flag;
			}
			int num = Mathf.Clamp(exponiendoSet.Count, 1, 2);
			return ((0.6666f + (personalidad.sumicion + personalidad.exhibicionismo + personalidad.perverticidad) / 3f * 0.3333f) / (1f + 0.05f * (float)(num - 1))).ProcMod(menosOffsetMod);
		}
	}
}
