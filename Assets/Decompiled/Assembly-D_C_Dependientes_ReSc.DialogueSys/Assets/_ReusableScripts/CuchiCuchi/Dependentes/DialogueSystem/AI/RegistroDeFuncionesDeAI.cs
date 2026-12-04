using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Funciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using Assets._ReusableScripts.Textos;
using Language.Lua;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI
{
	public class RegistroDeFuncionesDeAI : CustomUpdatedMonobehaviourBase
	{
		private enum TipoDeNombreDeParte
		{
			primero,
			real,
			plural,
			singular
		}

		private List<int> m_selecionTemp = new List<int>();

		static RegistroDeFuncionesDeAI()
		{
			LuaAutoRegisterAttribute.Load(MethodBase.GetCurrentMethod().DeclaringType);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			LuaAutoRegisterAttribute.Register(this);
			Lua.RegisterFunction("ResetDeseosDeConversante", this, GetType().GetMethod("ResetDeseosDeConversante"));
			Lua.RegisterFunction("EsTimido", this, GetType().GetMethod("EsTimido"));
			Lua.RegisterFunction("EsExtrovertido", this, GetType().GetMethod("EsExtrovertido"));
			Lua.RegisterFunction("EsSumiso", this, GetType().GetMethod("EsSumiso"));
			Lua.RegisterFunction("EsConversanteSumiso", this, GetType().GetMethod("EsConversanteSumiso"));
			Lua.RegisterFunction("EsPervertido", this, GetType().GetMethod("EsPervertido"));
			Lua.RegisterFunction("EsDesinhibido", this, GetType().GetMethod("EsDesinhibido"));
			Lua.RegisterFunction("EsRespetuoso", this, GetType().GetMethod("EsRespetuoso"));
			Lua.RegisterFunction("EsGrosero", this, GetType().GetMethod("EsGrosero"));
			Lua.RegisterFunction("EsHonesto", this, GetType().GetMethod("EsHonesto"));
			Lua.RegisterFunction("EsConversanteHonesto", this, GetType().GetMethod("EsConversanteHonesto"));
			Lua.RegisterFunction("EsConversanteAmable", this, GetType().GetMethod("EsConversanteAmable"));
			Lua.RegisterFunction("EsDeshonesto", this, GetType().GetMethod("EsDeshonesto"));
			Lua.RegisterFunction("EsExhibicionista", this, GetType().GetMethod("EsExhibicionista"));
			Lua.RegisterFunction("ConsentToHero", this, GetType().GetMethod("ConsentToHero"));
			Lua.RegisterFunction("MaxTipoDePersonalidad", this, GetType().GetMethod("MaxTipoDePersonalidad"));
			Lua.RegisterFunction("OportunidadesDeReaccion", this, GetType().GetMethod("OportunidadesDeReaccion"));
			Lua.RegisterFunction("CambiarEmocionAutoGestuadaPorTipoDeRespuestaLerp", this, GetType().GetMethod("CambiarEmocionAutoGestuadaPorTipoDeRespuestaLerp"));
			Lua.RegisterFunction("CambiarEmocion", this, GetType().GetMethod("CambiarEmocion"));
			Lua.RegisterFunction("CambiarEmocionDeConversante", this, GetType().GetMethod("CambiarEmocionDeConversante"));
			Lua.RegisterFunction("CambiarEmocionUnicaVez", this, GetType().GetMethod("CambiarEmocionUnicaVez"));
			Lua.RegisterFunction("PartesConsentidasCariciaStringCheat", this, GetType().GetMethod("PartesConsentidasCariciaStringCheat"));
			Lua.RegisterFunction("PartesConsentidasCoitoStringCheat", this, GetType().GetMethod("PartesConsentidasCoitoStringCheat"));
			Lua.RegisterFunction("PartesConsentidasClutchStringCheat", this, GetType().GetMethod("PartesConsentidasClutchStringCheat"));
			Lua.RegisterFunction("PartesConsentidasHumpStringCheat", this, GetType().GetMethod("PartesConsentidasHumpStringCheat"));
			Lua.RegisterFunction("PartesConsentidasCummingStringCheat", this, GetType().GetMethod("PartesConsentidasCummingStringCheat"));
			Lua.RegisterFunction("ConversantAtraidaSexualmenteVisualmenteAActor", this, GetType().GetMethod("ConversantAtraidaSexualmenteVisualmenteAActor"));
			Lua.RegisterFunction("ConversantAtraidaSexualmenteTactilmenteAActor", this, GetType().GetMethod("ConversantAtraidaSexualmenteTactilmenteAActor"));
			Lua.RegisterFunction("ConversantAtraidaSexualmenteCoitalmenteAActor", this, GetType().GetMethod("ConversantAtraidaSexualmenteCoitalmenteAActor"));
			Lua.RegisterFunction("ConversantNecesitaDinero", this, GetType().GetMethod("ConversantNecesitaDinero"));
			Lua.RegisterFunction("ConversantEstaAsustada", this, GetType().GetMethod("ConversantEstaAsustada"));
			Lua.RegisterFunction("ConversantEstaEnojada", this, GetType().GetMethod("ConversantEstaEnojada"));
			Lua.RegisterFunction("ConversantEstaAdolorida", this, GetType().GetMethod("ConversantEstaAdolorida"));
			Lua.RegisterFunction("ConversantEstaDecepcionada", this, GetType().GetMethod("ConversantEstaDecepcionada"));
			Lua.RegisterFunction("ConversantEstaExitada", this, GetType().GetMethod("ConversantEstaExitada"));
			Lua.RegisterFunction("ConversantHadSadisticOrgasm", this, GetType().GetMethod("ConversantHadSadisticOrgasm"));
			Lua.RegisterFunction("ConversantHadMasoquisticOrgasm", this, GetType().GetMethod("ConversantHadMasoquisticOrgasm"));
			Lua.RegisterFunction("ConversantHadHybristophilicOrgasm", this, GetType().GetMethod("ConversantHadHybristophilicOrgasm"));
			Lua.RegisterFunction("ConversantEsDominante", this, GetType().GetMethod("ConversantEsDominante"));
			Lua.RegisterFunction("ConversantEsMasoquista", this, GetType().GetMethod("ConversantEsMasoquista"));
			Lua.RegisterFunction("ConversantEsHibristofilica", this, GetType().GetMethod("ConversantEsHibristofilica"));
			Lua.RegisterFunction("ConversantEsSumisa", this, GetType().GetMethod("ConversantEsSumisa"));
			Lua.RegisterFunction("Conversant_MyBodyPartsDialog", this, GetType().GetMethod("Conversant_MyBodyPartsDialog"));
			Lua.RegisterFunction("Conversant_YourBodyPartsDialog", this, GetType().GetMethod("Conversant_YourBodyPartsDialog"));
			Lua.RegisterFunction("Actor_MyBodyPartsDialog", this, GetType().GetMethod("Actor_MyBodyPartsDialog"));
			Lua.RegisterFunction("Actor_YourBodyPartsDialog", this, GetType().GetMethod("Actor_YourBodyPartsDialog"));
			Lua.RegisterFunction("Conversant_BodyPartsDialog", this, GetType().GetMethod("Conversant_BodyPartsDialog"));
			Lua.RegisterFunction("Actor_BodyPartsDialog", this, GetType().GetMethod("Actor_BodyPartsDialog"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			LuaAutoRegisterAttribute.Unregister(this);
			Lua.UnregisterFunction("ResetDeseosDeConversante");
			Lua.UnregisterFunction("EsTimido");
			Lua.UnregisterFunction("EsExtrovertido");
			Lua.UnregisterFunction("EsSumiso");
			Lua.UnregisterFunction("EsConversanteSumiso");
			Lua.UnregisterFunction("EsPervertido");
			Lua.UnregisterFunction("EsDesinhibido");
			Lua.UnregisterFunction("EsRespetuoso");
			Lua.UnregisterFunction("EsGrosero");
			Lua.UnregisterFunction("EsHonesto");
			Lua.UnregisterFunction("EsConversanteHonesto");
			Lua.UnregisterFunction("EsConversanteAmable");
			Lua.UnregisterFunction("EsDeshonesto");
			Lua.UnregisterFunction("EsExhibicionista");
			Lua.UnregisterFunction("ConsentToHero");
			Lua.UnregisterFunction("MaxTipoDePersonalidad");
			Lua.UnregisterFunction("OportunidadesDeReaccion");
			Lua.UnregisterFunction("CambiarEmocionAutoGestuadaPorTipoDeRespuestaLerp");
			Lua.UnregisterFunction("CambiarEmocion");
			Lua.UnregisterFunction("CambiarEmocionDeConversante");
			Lua.UnregisterFunction("CambiarEmocionUnicaVez");
			Lua.UnregisterFunction("PartesConsentidasCariciaStringCheat");
			Lua.UnregisterFunction("PartesConsentidasCoitoStringCheat");
			Lua.UnregisterFunction("PartesConsentidasClutchStringCheat");
			Lua.UnregisterFunction("PartesConsentidasHumpStringCheat");
			Lua.UnregisterFunction("PartesConsentidasCummingStringCheat");
			Lua.UnregisterFunction("ConversantAtraidaSexualmenteVisualmenteAActor");
			Lua.UnregisterFunction("ConversantAtraidaSexualmenteTactilmenteAActor");
			Lua.UnregisterFunction("ConversantAtraidaSexualmenteCoitalmenteAActor");
			Lua.UnregisterFunction("ConversantNecesitaDinero");
			Lua.UnregisterFunction("ConversantEstaAsustada");
			Lua.UnregisterFunction("ConversantEstaEnojada");
			Lua.UnregisterFunction("ConversantEstaAdolorida");
			Lua.UnregisterFunction("ConversantEstaDecepcionada");
			Lua.UnregisterFunction("ConversantEstaExitada");
			Lua.UnregisterFunction("ConversantHadSadisticOrgasm");
			Lua.UnregisterFunction("ConversantHadMasoquisticOrgasm");
			Lua.UnregisterFunction("ConversantHadHybristophilicOrgasm");
			Lua.UnregisterFunction("ConversantEsDominante");
			Lua.UnregisterFunction("ConversantEsMasoquista");
			Lua.UnregisterFunction("ConversantEsHibristofilica");
			Lua.UnregisterFunction("ConversantEsSumisa");
			Lua.UnregisterFunction("Conversant_MyBodyPartsDialog");
			Lua.UnregisterFunction("Conversant_YourBodyPartsDialog");
			Lua.UnregisterFunction("Actor_MyBodyPartsDialog");
			Lua.UnregisterFunction("Actor_YourBodyPartsDialog");
			Lua.UnregisterFunction("Conversant_BodyPartsDialog");
			Lua.UnregisterFunction("Actor_BodyPartsDialog");
		}

		private static Personalidad ObtenerPersonalidad(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<Personalidad>();
		}

		public static Personalidad ObtenerPersonalidadDeConversante()
		{
			return ObtenerPersonalidad(DialogueLua.GetVariable("ConversantID").AsString);
		}

		private EmocionesFemeninas ObtenerEmosDeConversante()
		{
			string asString = DialogueLua.GetVariable("ConversantID").AsString;
			return ObtenerEmos(asString);
		}

		private EmocionesFemeninas ObtenerEmos(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<EmocionesFemeninas>();
		}

		public static ConsentNecesario ObtenerConsentNecesario(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<ConsentNecesario>();
		}

		public static ConsentCorrupted ObtenerConsentForzado(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<ConsentCorrupted>();
		}

		private static Deseos ObtenerDeseos(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<Deseos>();
		}

		public static ConsentNecesario ObtenerConsentNecesarioDeConversante()
		{
			return ObtenerConsentNecesario(DialogueLua.GetVariable("ConversantID").AsString);
		}

		public static ConsentCorrupted ObtenerConsentForzadoDeConversante()
		{
			return ObtenerConsentForzado(DialogueLua.GetVariable("ConversantID").AsString);
		}

		public static Deseos ObtenerDeseosDeConversante()
		{
			return ObtenerDeseos(DialogueLua.GetVariable("ConversantID").AsString);
		}

		public static ICharactersSceneInteractionsArchived GetArchivedMainAndSecInteractionBetweenActorAndConversant()
		{
			if (!Singleton<InteraccionesEnScena>.IsInScene)
			{
				return null;
			}
			string asString = DialogueLua.GetVariable("ConversantID").AsString;
			string asString2 = DialogueLua.GetVariable("ActorID").AsString;
			Guid id = Guid.Parse(asString);
			Character to = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
			Guid id2 = Guid.Parse(asString2);
			Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
			return Singleton<InteraccionesEnScena>.instance.GetMainAndSecondaryArchivedInteractions(character, to);
		}

		public static Character GetConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
		}

		public static Character GetActor()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ActorID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
		}

		private Character ObtenerCharacter(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
		}

		public void ResetDeseosDeConversante()
		{
			try
			{
				ObtenerDeseosDeConversante().ResetDeseos();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private static ParteDelCuerpoHumano ObtenerParteDelCuerpoHumano(string parte)
		{
			if (Enum.TryParse<ParteDelCuerpoHumano>(parte, out var result))
			{
				return result;
			}
			Debug.LogError("No se pudo convertir string: " + parte + " a enum.");
			return ParteDelCuerpoHumano.pecho;
		}

		public static string NombreLocalizadoMutadoDeParteDelCuerpoHumano(DialogoInfoParteDelCuerpo diag, RestriccionDeEdad restriccion, Sexo sexRestriction, ParteDelCuerpoHumano parte)
		{
			if (diag == null)
			{
				string text = parte.ToString();
				Debug.LogError("No se pudo hallar nombre de parte del cuerpo localizado, " + text);
				return text;
			}
			return diag.Mutado(Singleton<DiccionarioDeSinonimos>.instance.mutadorConRestriccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id, restriccion, 1, sexRestriction);
		}

		private static string NombreParte(Character c, ParteDelCuerpoHumano parte, TipoDeNombreDeParte tipo, Sexo sexoDePArte, out DialogoInfoParteDelCuerpo diag)
		{
			switch (tipo)
			{
			case TipoDeNombreDeParte.primero:
				diag = Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroDeCurrentLocalization(parte);
				break;
			case TipoDeNombreDeParte.real:
				diag = Singleton<NombresLocalizadosDePartes>.instance.ObtenerRealDeCurrentLocalization(parte);
				break;
			case TipoDeNombreDeParte.plural:
				diag = Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroPluralDeCurrentLocalization(parte);
				break;
			case TipoDeNombreDeParte.singular:
				diag = Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroSingularDeCurrentLocalization(parte);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			if (c is FemaleChar)
			{
				Personalidad componentInChildren = c.GetComponentInChildren<Personalidad>();
				return NombreLocalizadoMutadoDeParteDelCuerpoHumano(diag, componentInChildren?.ObtenerRestriccion() ?? RestriccionDeEdad.adolecentes, sexoDePArte, parte);
			}
			return NombreLocalizadoMutadoDeParteDelCuerpoHumano(diag, RestriccionDeEdad.adultos, sexoDePArte, parte);
		}

		public string Conversant_MyBodyPartsDialog(string parteString)
		{
			try
			{
				Character conversant = GetConversant();
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.conversantParte = parteDelCuerpoHumano;
				DialogoInfoParteDelCuerpo diag;
				string text = NombreParte(conversant, parteDelCuerpoHumano, TipoDeNombreDeParte.primero, Sexo.femenino, out diag);
				return ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(diag.plural, DireccionDeEstimulo.recibida) + " " + text;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string Conversant_YourBodyPartsDialog(string parteString)
		{
			try
			{
				Character conversant = GetConversant();
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.conversantParte = parteDelCuerpoHumano;
				DialogoInfoParteDelCuerpo diag;
				string text = NombreParte(conversant, parteDelCuerpoHumano, TipoDeNombreDeParte.primero, Sexo.masculino, out diag);
				return ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(diag.plural, DireccionDeEstimulo.recibida) + " " + text;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string Actor_MyBodyPartsDialog(string parteString)
		{
			try
			{
				Character actor = GetActor();
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.actorParte = parteDelCuerpoHumano;
				DialogoInfoParteDelCuerpo diag;
				string text = NombreParte(actor, parteDelCuerpoHumano, TipoDeNombreDeParte.primero, Sexo.masculino, out diag);
				return ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(diag.plural, DireccionDeEstimulo.recibida) + " " + text;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string Actor_YourBodyPartsDialog(string parteString)
		{
			try
			{
				Character actor = GetActor();
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.actorParte = parteDelCuerpoHumano;
				DialogoInfoParteDelCuerpo diag;
				string text = NombreParte(actor, parteDelCuerpoHumano, TipoDeNombreDeParte.primero, Sexo.femenino, out diag);
				return ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(diag.plural, DireccionDeEstimulo.recibida) + " " + text;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string Conversant_BodyPartsDialog(string parteString, string parteSexoString)
		{
			try
			{
				if (!Enum.TryParse<Sexo>(parteSexoString, out var result))
				{
					Debug.LogError("no se pudo cambiar " + parteSexoString + " a sexo");
					result = Sexo.noDefinido;
				}
				Character conversant = GetConversant();
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.conversantParte = parteDelCuerpoHumano;
				DialogoInfoParteDelCuerpo diag;
				return NombreParte(conversant, parteDelCuerpoHumano, TipoDeNombreDeParte.plural, result, out diag);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string Actor_BodyPartsDialog(string parteString, string parteSexoString)
		{
			try
			{
				if (!Enum.TryParse<Sexo>(parteSexoString, out var result))
				{
					Debug.LogError("no se pudo cambiar " + parteSexoString + " a sexo");
					result = Sexo.noDefinido;
				}
				Character actor = GetActor();
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.actorParte = parteDelCuerpoHumano;
				DialogoInfoParteDelCuerpo diag;
				return NombreParte(actor, parteDelCuerpoHumano, TipoDeNombreDeParte.plural, result, out diag);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public bool ConversantEsDominante()
		{
			try
			{
				return PersonalidadDeConversantStatic().actuaComoDominante;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantEsMasoquista()
		{
			try
			{
				return PersonalidadDeConversantStatic().actuaComoMasoquista;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantEsHibristofilica()
		{
			try
			{
				return PersonalidadDeConversantStatic().actuaComoHibristofilica;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantEsSumisa()
		{
			try
			{
				return PersonalidadDeConversantStatic().actuaComoSumisa;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantHadSadisticOrgasm()
		{
			try
			{
				GetArchivedMainAndSecInteractionBetweenActorAndConversant().PeekEmotionDamagePair(Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.rage, EmotionPercentageRange.ninetyToOneHundred, out var emotionDamagePair);
				return emotionDamagePair.isValid && emotionDamagePair.times > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantHadMasoquisticOrgasm()
		{
			try
			{
				GetArchivedMainAndSecInteractionBetweenActorAndConversant().PeekEmotionDamagePair(Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.pain, EmotionPercentageRange.ninetyToOneHundred, out var emotionDamagePair);
				return emotionDamagePair.isValid && emotionDamagePair.times > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantHadHybristophilicOrgasm()
		{
			try
			{
				GetArchivedMainAndSecInteractionBetweenActorAndConversant().PeekEmotionDamagePair(Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.fear, EmotionPercentageRange.ninetyToOneHundred, out var emotionDamagePair);
				return emotionDamagePair.isValid && emotionDamagePair.times > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantEstaAsustada(float mayor)
		{
			try
			{
				return ObtenerEmosDeConversante().fear.value.total >= mayor;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantEstaEnojada(float mayor)
		{
			try
			{
				return ObtenerEmosDeConversante().rage.value.total >= mayor;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantEstaAdolorida(float mayor)
		{
			try
			{
				return ObtenerEmosDeConversante().dolor.value.total >= mayor;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantEstaDecepcionada(float mayor)
		{
			try
			{
				return ObtenerEmosDeConversante().decepcion.value.total >= mayor;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantEstaExitada(float mayor)
		{
			try
			{
				return ObtenerEmosDeConversante().placer.value.total >= mayor;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsTimido(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).timido;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsExtrovertido(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).extrovertido;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsSumiso(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).sumiso;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsConversanteSumiso()
		{
			try
			{
				return ObtenerPersonalidadDeConversante().sumiso;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsConversanteHonesto()
		{
			try
			{
				return ObtenerPersonalidadDeConversante().honesto;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsConversanteAmable()
		{
			try
			{
				return ObtenerPersonalidadDeConversante().amable;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsPervertido(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).pervertido;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsExhibicionista(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).exhibicionista;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsDesinhibido(string id)
		{
			return EsExhibicionista(id);
		}

		public bool EsRespetuoso(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).respetuoso;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsGrosero(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).grosero;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsHonesto(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).honesto;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsDeshonesto(string id)
		{
			try
			{
				return ObtenerPersonalidad(id).deshonesto;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string MaxTipoDePersonalidad(string id, LuaTable seleccion)
		{
			try
			{
				foreach (LuaValue listValue in seleccion.ListValues)
				{
					if (Enum.TryParse<Personalidad.Tipo>(listValue.Value.ToString(), out var result))
					{
						m_selecionTemp.Add((int)result);
					}
				}
				return ObtenerPersonalidad(id).ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false, m_selecionTemp, seleccionEsParaIgnorar: false).ToString();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return string.Empty;
			}
			finally
			{
				m_selecionTemp.Clear();
			}
		}

		public static Personalidad.Tipo MaxTipoDePersonalidadDeConversantStatic(params Personalidad.Tipo[] tipos)
		{
			return PersonalidadDeConversantStatic().ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false, tipos.Select((Personalidad.Tipo t) => (int)t).ToArray(), seleccionEsParaIgnorar: false);
		}

		public static Personalidad PersonalidadDeConversantStatic()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<Personalidad>();
		}

		public static DesHielo DesHieloDeConversantStatic()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<DesHielo>();
		}

		public float ConsentToHero(string id)
		{
			try
			{
				return ObtenerEmos(id).consentToHero.value.total;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public bool ConversantAtraidaSexualmenteVisualmenteAActor()
		{
			try
			{
				ConsentNecesario consentNecesario = ObtenerConsentNecesarioDeConversante();
				EmocionesFemeninasValues emptyValid = EmocionesFemeninasValues.emptyValid;
				emptyValid.consentToHero = Mathf.Max(consentNecesario.consentToHero.valorNoLimitado, consentNecesario.consentToHero.limiteMinimo2) / 100f;
				for (int i = 0; i < ParteQuePuedeEstimularHelper.puedenVer.Count; i++)
				{
					ParteQuePuedeEstimular estimulante = ParteQuePuedeEstimularHelper.puedenVer[i];
					for (int j = 0; j < ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginal.Count; j++)
					{
						ParteDelCuerpoHumano estimulada = ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginal[j];
						if (consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, estimulada, estimulante, out var _, out var _, 1f, emptyValid))
						{
							return true;
						}
					}
					for (int k = 0; k < ParteDelCuerpoHumanoHelper.partesDeInteraccionAnal.Count; k++)
					{
						ParteDelCuerpoHumano estimulada2 = ParteDelCuerpoHumanoHelper.partesDeInteraccionAnal[k];
						if (consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, estimulada2, estimulante, out var _, out var _, 1f, emptyValid))
						{
							return true;
						}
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

		public bool ConversantAtraidaSexualmenteTactilmenteAActor()
		{
			try
			{
				ConsentNecesario consentNecesario = ObtenerConsentNecesarioDeConversante();
				EmocionesFemeninasValues emptyValid = EmocionesFemeninasValues.emptyValid;
				emptyValid.consentToHero = Mathf.Max(consentNecesario.consentToHero.valorNoLimitado, consentNecesario.consentToHero.limiteMinimo2) / 100f;
				for (int i = 0; i < ParteQuePuedeEstimularHelper.puedenTocarSexualmente.Count; i++)
				{
					ParteQuePuedeEstimular estimulante = ParteQuePuedeEstimularHelper.puedenTocarSexualmente[i];
					for (int j = 0; j < ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginal.Count; j++)
					{
						ParteDelCuerpoHumano estimulada = ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginal[j];
						if (consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, estimulada, estimulante, out var _, out var _, 1f, emptyValid))
						{
							return true;
						}
					}
					for (int k = 0; k < ParteDelCuerpoHumanoHelper.partesDeInteraccionAnal.Count; k++)
					{
						ParteDelCuerpoHumano estimulada2 = ParteDelCuerpoHumanoHelper.partesDeInteraccionAnal[k];
						if (consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, estimulada2, estimulante, out var _, out var _, 1f, emptyValid))
						{
							return true;
						}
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

		public bool ConversantAtraidaSexualmenteCoitalmenteAActor()
		{
			try
			{
				ConsentNecesario consentNecesario = ObtenerConsentNecesarioDeConversante();
				EmocionesFemeninasValues emptyValid = EmocionesFemeninasValues.emptyValid;
				emptyValid.consentToHero = Mathf.Max(consentNecesario.consentToHero.valorNoLimitado, consentNecesario.consentToHero.limiteMinimo2) / 100f;
				for (int i = 0; i < ParteQuePuedeEstimularHelper.puedenPenetrar.Count; i++)
				{
					ParteQuePuedeEstimular estimulante = ParteQuePuedeEstimularHelper.puedenPenetrar[i];
					ParteDelCuerpoHumano estimulada = ParteDelCuerpoHumano.vag;
					if (consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, estimulada, estimulante, out var _, out var _, 1f, emptyValid))
					{
						return true;
					}
					ParteDelCuerpoHumano estimulada2 = ParteDelCuerpoHumano.ano;
					if (consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, estimulada2, estimulante, out var _, out var _, 1f, emptyValid))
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

		public bool ConversantNecesitaDinero()
		{
			try
			{
				HumanTraitScore traitScore = ObtenerPersonalidadDeConversante().GetTraitScore(TraitHumano.pobreza);
				switch (traitScore)
				{
				case HumanTraitScore.alto:
				case HumanTraitScore.muyAlto:
					return true;
				case HumanTraitScore.normal:
				case HumanTraitScore.bajo:
				case HumanTraitScore.muyBajo:
					return false;
				default:
					throw new ArgumentOutOfRangeException(traitScore.ToString());
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public int OportunidadesDeReaccion(string id, object reaccion)
		{
			try
			{
				ConfiguracionGeneralDeCheats.UserData current = Singleton<ConfiguracionGeneralDeCheats>.instance.current;
				if (Singleton<ConfiguracionGeneralDeCheats>.instance.activadas && current.heroineIsForgiveness)
				{
					return 2147482647;
				}
				Personalidad personalidad = ObtenerPersonalidad(id);
				if (!Enum.TryParse<ReaccionHumana>(reaccion?.ToString(), out var result))
				{
					return 0;
				}
				TraitHumano trait;
				float num;
				switch (result)
				{
				case ReaccionHumana.dolor:
					trait = TraitHumano.painPatience;
					num = 1.51f;
					break;
				case ReaccionHumana.rabia:
					trait = TraitHumano.ragePatience;
					num = 1f;
					break;
				case ReaccionHumana.decepcion:
					trait = TraitHumano.deceptionPatience;
					num = 0.49f;
					break;
				case ReaccionHumana.miedo:
					trait = TraitHumano.fearPatience;
					num = 0.19f;
					break;
				default:
					throw new ArgumentOutOfRangeException(result.ToString());
				}
				HumanTraitScore traitScore = personalidad.GetTraitScore(TraitHumano.patience);
				HumanTraitScore traitScore2 = personalidad.GetTraitScore(trait);
				float num2 = 1f;
				num2 = traitScore switch
				{
					HumanTraitScore.normal => num2 * 1f, 
					HumanTraitScore.alto => num2 * 1.5f, 
					HumanTraitScore.muyAlto => num2 * 2f, 
					HumanTraitScore.bajo => num2 * 0.6666f, 
					HumanTraitScore.muyBajo => num2 * 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
				return Mathf.RoundToInt(traitScore2 switch
				{
					HumanTraitScore.normal => num2 * 1f, 
					HumanTraitScore.alto => num2 * 1.5f, 
					HumanTraitScore.muyAlto => num2 * 2f, 
					HumanTraitScore.bajo => num2 * 0.6666f, 
					HumanTraitScore.muyBajo => num2 * 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore2.ToString()), 
				} * num);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0;
			}
		}

		public string PartesConsentidasCariciaStringCheat(string id)
		{
			List<ParteDelCuerpoHumano> resultado = new List<ParteDelCuerpoHumano>();
			return ObtenerConsentidosCheat(id, (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFemenina()
				select p).ToArray(), TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.manos, resultado);
		}

		public string PartesConsentidasCoitoStringCheat(string id)
		{
			List<ParteDelCuerpoHumano> resultado = new List<ParteDelCuerpoHumano>();
			return ObtenerConsentidosCheat(id, (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.PuedeSerPenetrada()
				select p).ToArray(), TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.pene, resultado);
		}

		public string PartesConsentidasClutchStringCheat(string id)
		{
			List<ParteDelCuerpoHumano> resultado = new List<ParteDelCuerpoHumano>();
			return ObtenerConsentidosCheat(id, (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFemenina()
				select p).ToArray(), TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.pene, resultado);
		}

		public string PartesConsentidasHumpStringCheat(string id)
		{
			List<ParteDelCuerpoHumano> resultado = new List<ParteDelCuerpoHumano>();
			return ObtenerConsentidosCheat(id, (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFemenina()
				select p).ToArray(), TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.torzo, resultado, ParteQuePuedeEstimular.piernas);
		}

		public string PartesConsentidasCummingStringCheat(string id)
		{
			List<ParteDelCuerpoHumano> resultado = new List<ParteDelCuerpoHumano>();
			return ObtenerConsentidosCheat(id, (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFemenina()
				select p).ToArray(), TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.semen, resultado);
		}

		public string ObtenerConsentidosCheat(string id, IReadOnlyList<ParteDelCuerpoHumano> aEvaluar, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, IList<ParteDelCuerpoHumano> resultado, params ParteQuePuedeEstimular[] extraEstimulantes)
		{
			try
			{
				ConsentNecesario consentNecesario = ObtenerConsentNecesario(id);
				consentNecesario.ObtenerConsentidosConJerarquia(ConsentNecesario.Contextos.All, aEvaluar, tipo, direccion, estimulante, resultado);
				if (extraEstimulantes != null)
				{
					for (int i = 0; i < extraEstimulantes.Length; i++)
					{
						consentNecesario.ObtenerConsentidosConJerarquia(ConsentNecesario.Contextos.All, aEvaluar, tipo, direccion, extraEstimulantes[i], resultado);
					}
				}
				if (resultado.Count > 0)
				{
					HashSet<string> hashSet = new HashSet<string>();
					StringBuilder stringBuilder = new StringBuilder(resultado.Count * 10);
					int num = 10;
					for (int j = 0; j < resultado.Count; j += num)
					{
						bool flag = false;
						bool flag2 = false;
						bool flag3 = true;
						for (int k = 0; k < num && k + j < resultado.Count; k++)
						{
							int index = k + j;
							ParteDelCuerpoHumano parte = resultado[index];
							flag2 = index.IsLastIndex(resultado.Count);
							k.IsLastIndex(num);
							string text = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo_NombreReal(parte).NoMutado(0, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
							if (hashSet.Add(text))
							{
								flag = true;
								if (!flag3)
								{
									stringBuilder.Append(' ');
									stringBuilder.Append(' ');
								}
								stringBuilder.Append(text);
								flag3 = false;
							}
						}
						if (!flag2 && flag)
						{
							stringBuilder.Append('\n');
						}
					}
					return stringBuilder.ToString();
				}
				return "Nowhere. (▰\u02d8︹\u02d8▰)";
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		[LuaAutoRegister]
		public float LastSelectedTipoDeRespuestasScore(LuaTable respuestaTable)
		{
			try
			{
				float num = 0f;
				foreach (LuaValue listValue in respuestaTable.ListValues)
				{
					num += DialogueLua.GetVariable("LAST_" + listValue.Value.ToString()).AsFloat;
				}
				return num;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		[LuaAutoRegister]
		public void ClearLastSelectedTipoDeRespuestas()
		{
			try
			{
				foreach (Personalidad.TipoDeRespuestaDeDialogoDePlayer item in typeof(Personalidad.TipoDeRespuestaDeDialogoDePlayer).GetEnumValoresLimpiosObject())
				{
					DialogueLua.SetVariable("LAST_" + item, 0f);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private void RegistrarLastSelectedTipoDeRespuestas(List<(Personalidad.TipoDeRespuestaDeDialogoDePlayer, float)> respuestas)
		{
			foreach (var respuesta in respuestas)
			{
				DialogueLua.SetVariable("LAST_" + respuesta.Item1, respuesta.Item2);
			}
		}

		public float CambiarEmocionAutoGestuadaPorTipoDeRespuestaLerp(string id, LuaTable respuestaTable, LuaTable aumentarTable, LuaTable overFlowTable, LuaTable toleranciaBonusesAtMaxValue)
		{
			try
			{
				ClearLastSelectedTipoDeRespuestas();
				List<(Personalidad.TipoDeRespuestaDeDialogoDePlayer, float)> list = ObtenerRespuestas(respuestaTable);
				if (list.Count == 0)
				{
					return 0f;
				}
				RegistrarLastSelectedTipoDeRespuestas(list);
				List<(ReaccionHumana, float)> list2 = ObtenerPares(aumentarTable);
				if (list2.Count == 0)
				{
					return 0f;
				}
				List<(ReaccionHumana, float)> overflows = ObtenerPares(overFlowTable);
				EmocionesFemeninas emos = ObtenerEmos(id);
				Personalidad personalidad = ObtenerPersonalidad(id);
				float modDeToleranciaARespuestas = ObtenerToleranciaBonus(emos, toleranciaBonusesAtMaxValue);
				(ReaccionHumana, float) mayorCambio = default((ReaccionHumana, float));
				float num = 0f;
				foreach (var item in list)
				{
					num += CalcularCambiarEmocion(ref mayorCambio, emos, personalidad, item.Item1, item.Item2, list2, overflows, modDeToleranciaARespuestas);
				}
				num /= (float)list.Count;
				if (num > 0f)
				{
					float amount = 3f * Mathf.Clamp01(num);
					personalidad.deseos.AumentarDeseoEntrepierna(amount, modificar: false, 1f);
					personalidad.deseos.AumentarDeseoSenos(amount, modificar: false, 1f);
					personalidad.deseos.AumentarDeseoLabios(amount, modificar: false, 1f);
					personalidad.deseos.AumentarDeseoNalgas(amount, modificar: false, 1f);
				}
				RegistroDeFuncionesDeGestos.Gestuar(personalidad.character, mayorCambio.Item1, Mathf.InverseLerp(0f, 15f, mayorCambio.Item2));
				return num;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public void CambiarEmocionDeConversante(string reaccionString, float valor)
		{
			try
			{
				EmocionesFemeninas emos = ObtenerEmosDeConversante();
				if (!Enum.TryParse<ReaccionHumana>(reaccionString, out var result))
				{
					Debug.LogError("No se encontro reaccion: " + reaccionString, this);
				}
				else
				{
					ChangeEmocionValue(emos, result, valor);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void CambiarEmocion(string id, string reaccionString, float valor)
		{
			try
			{
				EmocionesFemeninas emos = ObtenerEmos(id);
				if (!Enum.TryParse<ReaccionHumana>(reaccionString, out var result))
				{
					Debug.LogError("No se encontro reaccion: " + reaccionString, this);
				}
				else
				{
					ChangeEmocionValue(emos, result, valor);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void CambiarEmocionUnicaVez(string id, string reaccionString, string idCambioUnico, float valor)
		{
			try
			{
				EmocionesFemeninas emocionesFemeninas = ObtenerEmos(id);
				MemoriaDeRegistroDeCambiosDeEmocionUnicos componentInChildrenNotNull = ((Component)emocionesFemeninas.owner).GetComponentInChildrenNotNull<MemoriaDeRegistroDeCambiosDeEmocionUnicos>();
				if (!Enum.TryParse<ReaccionHumana>(reaccionString, out var result))
				{
					Debug.LogError("No se encontro reaccion: " + reaccionString, this);
				}
				else if (!componentInChildrenNotNull.EstaRegistrardoCambioDeEmocion(result, idCambioUnico))
				{
					componentInChildrenNotNull.RegistrarCambioDeEmocion(result, idCambioUnico);
					ChangeEmocionValue(emocionesFemeninas, result, valor);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private float CalcularCambiarEmocion(ref (ReaccionHumana, float) mayorCambio, EmocionesFemeninasBase emos, Personalidad per, Personalidad.TipoDeRespuestaDeDialogoDePlayer tipoDeRespuesta, float puntajeDeRespuesta, IEnumerable<(ReaccionHumana, float)> aumentos, IEnumerable<(ReaccionHumana, float)> overflows, float modDeToleranciaARespuestas = 1f)
		{
			if (emos == null)
			{
				Debug.LogWarning("no se encontraron emociones humanas", this);
				return 0f;
			}
			if (per == null)
			{
				Debug.LogWarning("no se encontro Personalidad", this);
				return 0f;
			}
			per.CalcularModificadorDeRespuestaV2(out var mod, out var overFlowMod, tipoDeRespuesta, puntajeDeRespuesta, modDeToleranciaARespuestas);
			foreach (var aumento in aumentos)
			{
				float num = aumento.Item2 * mod;
				ChangeEmocionValue(emos, aumento.Item1, num);
				if (num > mayorCambio.Item2)
				{
					mayorCambio = (aumento.Item1, num);
				}
			}
			if (overFlowMod > 0f)
			{
				foreach (var overflow in overflows)
				{
					float num2 = overflow.Item2 * overFlowMod;
					ChangeEmocionValue(emos, overflow.Item1, num2);
					if (num2 >= mayorCambio.Item2)
					{
						mayorCambio = (overflow.Item1, num2);
					}
				}
			}
			if (mod > 0f)
			{
				return mod;
			}
			return 0f - overFlowMod;
		}

		public static void ChangeEmocionValue(EmocionesFemeninasBase emos, ReaccionHumana reaccion, float valor)
		{
			if (reaccion == ReaccionHumana.None || valor == 0f)
			{
				return;
			}
			Emocion emocion = emos.ObtenerEmocion(reaccion);
			if (!(emocion == null))
			{
				if (valor < 0f)
				{
					emocion.ReduceValueNextUpdate(0f - valor);
				}
				else
				{
					emocion.IncreaseValueNextUpdate(valor);
				}
			}
		}

		private float ObtenerToleranciaBonus(EmocionesFemeninasBase emos, LuaTable toleranciaBonusesAtMaxValue)
		{
			if (emos == null || toleranciaBonusesAtMaxValue == null)
			{
				return 1f;
			}
			List<(ReaccionHumana, float)> list = ObtenerPares(toleranciaBonusesAtMaxValue);
			float num = 1f;
			foreach (var item in list)
			{
				float total = emos.ObtenerEmocion(item.Item1).value.total;
				num *= Mathf.Lerp(1f, item.Item2, total / 100f);
			}
			return num;
		}

		private List<(Personalidad.TipoDeRespuestaDeDialogoDePlayer, float)> ObtenerRespuestas(LuaTable respuestaTable)
		{
			List<(Personalidad.TipoDeRespuestaDeDialogoDePlayer, float)> list = new List<(Personalidad.TipoDeRespuestaDeDialogoDePlayer, float)>(respuestaTable.Count);
			if (respuestaTable == null || respuestaTable.KeyValuePairs == null)
			{
				return list;
			}
			foreach (KeyValuePair<LuaValue, LuaValue> keyValuePair in respuestaTable.KeyValuePairs)
			{
				if (!Enum.TryParse<Personalidad.TipoDeRespuestaDeDialogoDePlayer>(keyValuePair.Key.Value.ToString(), out var result))
				{
					Debug.LogException(new NotSupportedException("respuesta no es " + typeof(Personalidad.TipoDeRespuestaDeDialogoDePlayer).Name), this);
					continue;
				}
				float item = Convert.ToSingle(keyValuePair.Value.Value);
				list.Add((result, item));
			}
			return list;
		}

		private List<(ReaccionHumana, float)> ObtenerPares(LuaTable table)
		{
			List<(ReaccionHumana, float)> list = new List<(ReaccionHumana, float)>(table.Count);
			if (table == null || table.KeyValuePairs == null)
			{
				return list;
			}
			foreach (KeyValuePair<LuaValue, LuaValue> keyValuePair in table.KeyValuePairs)
			{
				if (!Enum.TryParse<ReaccionHumana>(keyValuePair.Key.Value.ToString(), out var result))
				{
					Debug.LogException(new NotSupportedException("key: " + keyValuePair.Key?.Value?.ToString() + " no es " + typeof(ReaccionHumana).Name), this);
					continue;
				}
				float item = Convert.ToSingle(keyValuePair.Value.Value);
				list.Add((result, item));
			}
			return list;
		}
	}
}
