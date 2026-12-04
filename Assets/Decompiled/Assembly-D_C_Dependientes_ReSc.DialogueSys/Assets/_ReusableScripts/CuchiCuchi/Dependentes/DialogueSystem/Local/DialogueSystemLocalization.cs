using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.GoTo.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Textos;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local
{
	public class DialogueSystemLocalization : Singleton<DialogueSystemLocalization>
	{
		[Serializable]
		public class LastUsedParameters
		{
			[Serializable]
			public class Agencias
			{
				public bool usaParteDelCuerpoHumano;

				public TipoDeEstimulo tipoDeEstimulo;

				public DireccionDeEstimulo direccion;

				public ParteDelCuerpoHumano estimulada;

				public ParteQuePuedeEstimular estimulante;

				public string tag;

				public TipoDePersonaje tipoDePersonaje;

				public bool TipoDePersonajeEsPlural;
			}

			[Serializable]
			public class Divergencia
			{
				public Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta;

				public ReaccionHumana reaccionHumana;

				public TipoDeEstimulo tipoDeEstimulo;

				public bool usaParteEstimulada;

				public ParteDelCuerpoHumano estimulada;

				public ParteQuePuedeEstimular estimulante;

				public string tag;
			}

			public ParteDelCuerpoHumano parteAtada;

			public bool miParteWasFemale;

			public ParteDelCuerpoHumano miParte;

			public bool yourParteWasFemale;

			public ParteDelCuerpoHumano yourParte;

			public ParteDelCuerpoHumano esoCosa;

			public bool miHuesoWasFemale;

			public ParteDelCuerpoHumano miHueso;

			public Agencias agencias = new Agencias();

			public Divergencia divergencia = new Divergencia();

			public ParteDelCuerpoHumano actorParte;

			public ParteDelCuerpoHumano conversantParte;
		}

		public const string defaultDdName = "0_Testing";

		public const string spaDdName = "SMA_Spa";

		public const string spDdName = "SMA_SP";

		public const string spa2DdName = "SMA_Spa2";

		public const string practiceDdName = "SMA_Practice";

		public const string patronLua = "\\[\\s*lua\\(\\s*(.*?)\\s*\\)\\s*\\]";

		public const string patronVariables = "\\[\\s*lua\\(\\s*.*?\\s*\\)\\s*\\]|Variable\\[\\s*\"(.*?)\"\\s*\\]";

		public LastUsedParameters lastUsedParameters = new LastUsedParameters();

		private Dictionary<string, (SMADialoguesTraduccion, Dictionary<string, int>)> m_dialogueKeys = new Dictionary<string, (SMADialoguesTraduccion, Dictionary<string, int>)>();

		private Dictionary<string, SMADialoguesTraduccionLineas> m_dialogueText = new Dictionary<string, SMADialoguesTraduccionLineas>();

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			if (!Singleton<LocalizationLoader>.IsInScene)
			{
				Singleton<LocalizationLoader>.TryIniciar();
			}
			Singleton<LocalizationLoader>.instance.onLoadingAssets += Instance_onLoadingAssets;
			Singleton<LocalizationLoader>.instance.onPackLoaded += Instance_onPackLoaded;
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			CleanUp();
			if (Singleton<LocalizationLoader>.IsInScene)
			{
				Singleton<LocalizationLoader>.instance.onLoadingAssets -= Instance_onLoadingAssets;
				Singleton<LocalizationLoader>.instance.onPackLoaded -= Instance_onPackLoaded;
			}
		}

		private void Instance_onPackLoaded(string arg1, string arg2, IList<ScriptableObject> arg3)
		{
			if (!arg1.EndsWith("LOCAL Dialogos"))
			{
				return;
			}
			foreach (ScriptableObject item in arg3)
			{
				if (item is SMADialoguesTraduccion)
				{
					SMADialoguesTraduccion sMADialoguesTraduccion = (SMADialoguesTraduccion)item;
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					for (int i = 0; i < sMADialoguesTraduccion.keys.Length; i++)
					{
						dictionary.Add(sMADialoguesTraduccion.keys[i], sMADialoguesTraduccion.indexes[i]);
					}
					m_dialogueKeys.Add(sMADialoguesTraduccion.db, (sMADialoguesTraduccion, dictionary));
				}
				else if (item is SMADialoguesTraduccionLineas)
				{
					SMADialoguesTraduccionLineas sMADialoguesTraduccionLineas = (SMADialoguesTraduccionLineas)item;
					m_dialogueText.Add(sMADialoguesTraduccionLineas.db, sMADialoguesTraduccionLineas);
				}
			}
		}

		private void Instance_onLoadingAssets()
		{
			CleanUp();
		}

		private void CleanUp()
		{
			m_dialogueKeys.Clear();
			m_dialogueText.Clear();
		}

		private string GetDbName(int conversationID)
		{
			if (conversationID < 1000)
			{
				return "0_Testing";
			}
			if (conversationID < 2000)
			{
				return "SMA_Spa";
			}
			if (conversationID < 3000)
			{
				return "SMA_SP";
			}
			if (conversationID < 4000)
			{
				return "SMA_Practice";
			}
			if (conversationID < 5000)
			{
				return "SMA_Spa2";
			}
			throw new ArgumentOutOfRangeException("conversationID", conversationID.ToString());
		}

		public void GetTextLocalizedNonFormatted(string nonFormattedOriginalText, int conversationID, int entryID, bool dialogueOrMenu, Sexo hablando, out string id, out string nonFromatedLocalizedText)
		{
			nonFromatedLocalizedText = null;
			id = null;
			if (string.IsNullOrWhiteSpace(nonFormattedOriginalText) || m_dialogueKeys.Count == 0 || m_dialogueText.Count == 0)
			{
				return;
			}
			string dbName = GetDbName(conversationID);
			if (!m_dialogueKeys.TryGetValue(dbName, out var value) || !m_dialogueText.TryGetValue(dbName, out var value2))
			{
				return;
			}
			try
			{
				nonFromatedLocalizedText = nonFormattedOriginalText;
				id = ((hablando == Sexo.masculino) ? "MALE" : "FEMA") + "." + conversationID + "." + entryID + "." + (dialogueOrMenu ? "d" : "m");
				Character conversant = Singleton<DialogueSystemCharacterIDVariables>.instance.conversant;
				if (conversant == null)
				{
					return;
				}
				Personalidad componentInChildren = conversant.GetComponentInChildren<Personalidad>();
				List<(string, string, string, string)> list = new List<(string, string, string, string)>();
				if (!string.IsNullOrEmpty(nonFormattedOriginalText))
				{
					MatchCollection matchCollection = Regex.Matches(nonFormattedOriginalText, "\\[\\s*lua\\(\\s*(.*?)\\s*\\)\\s*\\]");
					for (int i = 0; i < matchCollection.Count; i++)
					{
						string value3 = matchCollection[i].Groups[1].Value;
						(string, string, string) tuple = Parser(conversant, componentInChildren, lastUsedParameters, value3);
						(string, string, string, string) item = (tuple.Item1, tuple.Item2, tuple.Item3, value3);
						list.Add(item);
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					id += ",";
					id += list[j].Item1;
				}
				if (!value.Item2.TryGetValue(id, out var value4))
				{
					Debug.LogError("No se encontro para localizacion key: " + id);
					return;
				}
				nonFromatedLocalizedText = value2.textos[value4];
				for (int k = 0; k < list.Count; k++)
				{
					(string, string, string, string) tuple2 = list[k];
					if (!string.IsNullOrWhiteSpace(tuple2.Item2))
					{
						string text = tuple2.Item3;
						if (text == "LUA_CALL")
						{
							text = "[lua( " + tuple2.Item4 + " )]";
						}
						nonFromatedLocalizedText = nonFromatedLocalizedText.Replace(tuple2.Item2, text);
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogWarning("Error obteniendo dialogo localizado", this);
				Debug.LogException(exception, this);
			}
		}

		public static bool RequiereContextoExtenso(string key)
		{
			return key.Split(',')[0].EndsWith(".d");
		}

		public static Sexo GetSexoDeKey(string key)
		{
			if (key.StartsWith("MALE."))
			{
				return Sexo.masculino;
			}
			if (key.StartsWith("FEMA."))
			{
				return Sexo.femenino;
			}
			throw new ArgumentOutOfRangeException();
		}

		public static string GenerarIdPrimaria(int conversationID, int entryID, bool dialogueOrMenu, Sexo hablando)
		{
			return ((hablando == Sexo.masculino) ? "MALE" : "FEMA") + "." + conversationID + "." + entryID + "." + (dialogueOrMenu ? "d" : "m");
		}

		public static (string secondaryID, string find, string replace) Parser(Character conversant, Personalidad conversantPersonalidad, LastUsedParameters lastUsed, string luaCode)
		{
			Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina = conversantPersonalidad.ObtenerTipoDeRespuestaSegunPersonalidadYEmociones();
			RestriccionDeEdad restriccionDeEdad = conversantPersonalidad?.ObtenerRestriccion() ?? RestriccionDeEdad.adolecentes;
			switch (luaCode)
			{
			case "Variable[\"Actor\"]":
				return (secondaryID: "PlayerName", find: "{MALE_FULLNAME}", replace: "LUA_CALL");
			case "Actor[\"Player\"].Name":
				return (secondaryID: "PlayerName", find: "{MALE_FULLNAME}", replace: "LUA_CALL");
			case "Variable[\"Conversant\"]":
				return (secondaryID: "HeroineName", find: "{FEMALE_FULLNAME}", replace: "LUA_CALL");
			case "Variable[\"ActorFirst\"]":
				return (secondaryID: "PlayerPriName", find: "{MALE_NAME}", replace: "LUA_CALL");
			case "Variable[\"ConversantFirst\"]":
				return (secondaryID: "HeroinePriName", find: "{FEMALE_NAME}", replace: "LUA_CALL");
			case "Variable[\"SALARIO_OFERTA\"]":
				return (secondaryID: "Sal_Offe", find: "{SALARY_OFFER}", replace: "LUA_CALL");
			case "Variable[\"SALARIO_CONTRA_OFERTA\"]":
				return (secondaryID: "Sal_C_Offe", find: "{SALARY_VS_OFFER}", replace: "LUA_CALL");
			case "Variable[\"SALARIO_RESULT\"]":
				return (secondaryID: "Sal_Re", find: "{SALARY_RESULT}", replace: "LUA_CALL");
			case "Variable[\"COMISION_OFERTA\"]":
				return (secondaryID: "Com_Offe", find: "{COMMISSION_OFFER}", replace: "LUA_CALL");
			case "Variable[\"COMISION_CONTRA_OFERTA\"]":
				return (secondaryID: "Com_C_Offe", find: "{COMMISSION_COUNTER_OFFER}", replace: "LUA_CALL");
			case "Variable[\"COMISION_RESULT\"]":
				return (secondaryID: "Com_Re", find: "{COMMISSION_RESULT}", replace: "LUA_CALL");
			case "tostring(Variable[\"CANTIDAD_DE_PAGO\"])":
				return (secondaryID: "Sob_Pago", find: "{PAYMENT_AMOUNT}", replace: "LUA_CALL");
			case "tostring(Variable[\"CANTIDAD_DE_NECESARIA\"])":
				return (secondaryID: "Sob_Nece", find: "{PAYMENT_NEED}", replace: "LUA_CALL");
			case "PartesConsentidasCariciaStringCheat(Variable[\"ConversantID\"])":
				return (secondaryID: "PartesConsentidasCariciaStringCheat_Conversant", find: "{PLAYER_ACTION_A}", replace: "LUA_CALL");
			case "PartesConsentidasCoitoStringCheat(Variable[\"ConversantID\"])":
				return (secondaryID: "PartesConsentidasCoitoStringCheat_Conversant", find: "{PLAYER_ACTION_A}", replace: "LUA_CALL");
			case "PartesConsentidasClutchStringCheat(Variable[\"ConversantID\"])":
				return (secondaryID: "PartesConsentidasClutchStringCheat_Conversant", find: "{PLAYER_ACTION_B}", replace: "LUA_CALL");
			case "PartesConsentidasHumpStringCheat(Variable[\"ConversantID\"])":
				return (secondaryID: "PartesConsentidasHumpStringCheat_Conversant", find: "{PLAYER_ACTION_C}", replace: "LUA_CALL");
			case "PartesConsentidasCummingStringCheat(Variable[\"ConversantID\"])":
				return (secondaryID: "PartesConsentidasCummingStringCheat_Conversant", find: "{PLAYER_ACTION_D}", replace: "LUA_CALL");
			case "NombreDeLaAgenciaSeleccionadaParaEnviarla()":
				return (secondaryID: "AgenciaName", find: "{AGENCY_NAME}", replace: "LUA_CALL");
			case "Variable[\"toHeroNombreDeAccion\"]":
				return (secondaryID: "toHeroNombreDeAccion_" + 1 + "_" + DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsInt, find: null, replace: null);
			case "Variable[\"toHeroNombreDeAccionPasado\"]":
				return (secondaryID: "toHeroNombreDeAccionPasado_" + 1 + "_" + DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsInt, find: null, replace: null);
			case "Variable[\"toHeroNombreDeAccionPresente\"]":
				return (secondaryID: "toHeroNombreDeAccionPresente_" + 1 + "_" + DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsInt, find: null, replace: null);
			case "Variable[\"toHeroinaNombreDeAccion\"]":
			{
				int conversantParte = (int)tipoDeRespuestaDeDialogoDeHeroina;
				return (secondaryID: "toHeroinaNombreDeAccion_" + conversantParte + "_" + DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsInt, find: null, replace: null);
			}
			case "Variable[\"toHeroinaNombreDeAccionPasado\"]":
			{
				int conversantParte = (int)tipoDeRespuestaDeDialogoDeHeroina;
				return (secondaryID: "toHeroinaNombreDeAccionPasado_" + conversantParte + "_" + DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsInt, find: null, replace: null);
			}
			case "Variable[\"toHeroinaNombreDeAccionPresente\"]":
			{
				int conversantParte = (int)tipoDeRespuestaDeDialogoDeHeroina;
				return (secondaryID: "toHeroinaNombreDeAccionPresente_" + conversantParte + "_" + DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsInt, find: null, replace: null);
			}
			case "Variable[\"toHeroinaNombreDeAccionesConjugado\"]":
			{
				int conversantParte = (int)tipoDeRespuestaDeDialogoDeHeroina;
				return (secondaryID: "toHeroinaNombreDeAccionesConjugado_" + conversantParte + "_" + DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsInt, find: null, replace: null);
			}
			case "DesvestirPartePosesivoSeg(Variable[\"ConversantID\"])":
			{
				RopaCubre ropaCubre3 = conversant.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				int conversantParte = (int)ropaCubre3;
				return (secondaryID: "DesvestirPartePosesivoSeg_Conversant_" + conversantParte, find: null, replace: null);
			}
			case "DesvestirParteNombreFemDesdeMale(Variable[\"ConversantID\"])":
			{
				RopaCubre ropaCubre2 = conversant.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				int conversantParte = (int)ropaCubre2;
				return (secondaryID: "DesvestirParteNombreFemDesdeMale_Conversant_" + conversantParte, find: null, replace: null);
			}
			case "DesvestirPartePosesivoPri(Variable[\"ConversantID\"])":
			{
				RopaCubre ropaCubre4 = conversant.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				int conversantParte = (int)ropaCubre4;
				return (secondaryID: "DesvestirPartePosesivoPri_Conversant_" + conversantParte, find: null, replace: null);
			}
			case "DesvestirParteNombreF(Variable[\"ConversantID\"])":
			{
				RopaCubre ropaCubre = conversant.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				int conversantParte = (int)ropaCubre;
				return (secondaryID: "DesvestirParteNombreF_Conversant_" + conversantParte, find: null, replace: null);
			}
			case "DesvestirPiezaPosesivoSeg(Variable[\"ConversantID\"])":
			{
				string ropaId3 = conversant.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				MapaDeRopa.RopaData ropaData2 = AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(ropaId3);
				return (secondaryID: "DesvestirPiezaPosesivoSeg_Conversant_" + ropaData2.nombreEsPlural, find: null, replace: null);
			}
			case "DesvestirPiezaNombre(Variable[\"ConversantID\"])":
			{
				OpcionesDeTHSDonaDePiezaDeRopaPuesta componentInChildren = conversant.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>();
				string ropaId2 = componentInChildren.selectedKeys.Last();
				bool nombreEsPlural = AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(ropaId2).nombreEsPlural;
				string item3 = componentInChildren.selected.Last().text.ToLowerInvariant();
				if (nombreEsPlural)
				{
					return (secondaryID: "DesvestirPiezaNombre_Conversant_" + true + "_Plural", find: "{CLOTHES_NAME}", replace: item3);
				}
				return (secondaryID: "DesvestirPiezaNombre_Conversant_" + false + "_Singular", find: "{PIECE_OF_CLOTHING_NAME}", replace: item3);
			}
			case "DesvestirPiezaPosesivoPri(Variable[\"ConversantID\"])":
			{
				string ropaId = conversant.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				MapaDeRopa.RopaData ropaData = AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(ropaId);
				return (secondaryID: "DesvestirPiezaPosesivoPri_Conversant_" + ropaData.nombreEsPlural, find: null, replace: null);
			}
			case "GotoArticulo(Variable[\"ConversantID\"])":
				return (secondaryID: "GotoArticulo_Conversant_Goto", find: null, replace: null);
			case "GotoNombre(Variable[\"ConversantID\"])":
			{
				string id = conversant.GetComponentInChildren<OpcionesDeTHSDonaDeGoToDisponibles>().selectedKeys.Last();
				string item2 = Singleton<GoToScenaManager>.instance.Obtener(id).nombrable.nombre.GetLocalizedText().FirstLetterToLowerCase();
				return (secondaryID: "GotoNombre_Conversant_Goto", find: "{GOTO_NAME}", replace: item2);
			}
			case "CambioDePoseNombreSeg(Variable[\"ConversantID\"])":
			{
				InteraccionStrings component = conversant.GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerBase(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt).instancia.GetComponent<InteraccionStrings>();
				string item;
				if (component == null)
				{
					item = DialogueLua.GetVariable("SELECTED_POSE_TEXTO").AsString.ToLowerInvariant();
				}
				else
				{
					bool asBool = DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool;
					item = component.segunda.CurrentTextLower(asBool);
				}
				return (secondaryID: "CambioDePoseNombreSeg_Conversant_Pose", find: "{POSE_NAME}", replace: item);
			}
			case "CambioDePoseNombrePri(Variable[\"ConversantID\"])":
				return (secondaryID: "CambioDePoseNombrePri_Conversant_Pose", find: null, replace: null);
			case "ParteAtadaPosesivoPri(Variable[\"ConversantID\"],Variable[\"ParteAtada\"])":
			{
				int conversantParte = (int)lastUsed.parteAtada;
				return (secondaryID: "ParteAtadaPosesivoPri_Conversant_" + conversantParte, find: null, replace: null);
			}
			case "ParteAtadaNombre(Variable[\"ConversantID\"],Variable[\"ParteAtada\"])":
			{
				int conversantParte = (int)lastUsed.parteAtada;
				return (secondaryID: "ParteAtadaNombre_Conversant_" + conversantParte, find: null, replace: null);
			}
			case "MiParteNoConsentidoLocalizado()":
			{
				int conversantParte;
				if (lastUsed.miParteWasFemale)
				{
					conversantParte = (int)lastUsed.miParte;
					string text4 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "MiParteNoConsentidoLocalizado_Fem_" + text4 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.miParte;
				return (secondaryID: "MiParteNoConsentidoLocalizado_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "YourPartLocalizado(Variable[\"ConversantID\"], Variable[\"PARTE_SELEC_MAIN\"])":
			case "YourPartLocalizado(Variable[\"ConversantID\"], Variable[\"PARTE_LAST_SELEC_MAIN\"])":
			{
				int conversantParte;
				if (lastUsed.yourParteWasFemale)
				{
					conversantParte = (int)lastUsed.yourParte;
					string text3 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "YourPartLocalizado_Conversant_Fem_" + text3 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.yourParte;
				return (secondaryID: "YourPartLocalizado_Conversant_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "MiPartLocalizado(Variable[\"ConversantID\"], Variable[\"PARTE_SELEC_MAIN\"])":
			{
				int conversantParte;
				if (lastUsed.miParteWasFemale)
				{
					conversantParte = (int)lastUsed.miParte;
					string text2 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "MiPartLocalizado_Conversant_Fem_" + text2 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.miParte;
				return (secondaryID: "MiPartLocalizado_Conversant_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "EsoCosaLocalizado( Variable[\"PARTE_SELEC_MAIN\"])":
			{
				int conversantParte = (int)lastUsed.esoCosa;
				return (secondaryID: "EsoCosaLocalizado_" + conversantParte, find: null, replace: null);
			}
			case "MiPartLocalizadoPosing()":
			{
				int conversantParte;
				if (lastUsed.miParteWasFemale)
				{
					conversantParte = (int)lastUsed.miParte;
					string text12 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "MiPartLocalizadoPosing_Fem_" + text12 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.miParte;
				return (secondaryID: "MiPartLocalizadoPosing_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "MiHuesoNoConsentidoLocalizado()":
			{
				int conversantParte;
				if (lastUsed.miHuesoWasFemale)
				{
					conversantParte = (int)lastUsed.miHueso;
					string text11 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "MiHuesoNoConsentidoLocalizado_Fem_" + text11 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.miHueso;
				return (secondaryID: "MiHuesoNoConsentidoLocalizado_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "MiParteMasNoConsentidoLocalizado()":
			{
				int conversantParte;
				if (lastUsed.miParteWasFemale)
				{
					conversantParte = (int)lastUsed.miParte;
					string text10 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "MiParteMasNoConsentidoLocalizado_Fem_" + text10 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.miParte;
				return (secondaryID: "MiParteMasNoConsentidoLocalizado_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPasado()":
			{
				int num23 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num24 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj11 = new string[12]
				{
					"ResAcPaEstiNegDeAgeAcPas_",
					num23.ToString(),
					"_",
					num24.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj11[5] = conversantParte.ToString();
				obj11[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj11[7] = conversantParte.ToString();
				obj11[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj11[9] = conversantParte.ToString();
				obj11[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj11[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj11), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPasado()":
			{
				int num19 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num20 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj9 = new string[12]
				{
					"ResAcPaEstiNegGrosDeAgeAcPas_",
					num19.ToString(),
					"_",
					num20.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj9[5] = conversantParte.ToString();
				obj9[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj9[7] = conversantParte.ToString();
				obj9[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj9[9] = conversantParte.ToString();
				obj9[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj9[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj9), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPasado()":
			{
				int num13 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num14 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj7 = new string[12]
				{
					"ResAcPaEstiNegTimiDeAgeAcPas_",
					num13.ToString(),
					"_",
					num14.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj7[5] = conversantParte.ToString();
				obj7[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj7[7] = conversantParte.ToString();
				obj7[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj7[9] = conversantParte.ToString();
				obj7[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj7[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj7), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPresente()":
			{
				int num11 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num12 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj6 = new string[12]
				{
					"ResAcPaEstiNegGrosDeAgeAcPre_",
					num11.ToString(),
					"_",
					num12.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj6[5] = conversantParte.ToString();
				obj6[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj6[7] = conversantParte.ToString();
				obj6[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj6[9] = conversantParte.ToString();
				obj6[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj6[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj6), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion3Persona()":
			{
				int num7 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num8 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj4 = new string[12]
				{
					"ReAcPaEstiNegTimiDeAgeAc3Per_",
					num7.ToString(),
					"_",
					num8.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj4[5] = conversantParte.ToString();
				obj4[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj4[7] = conversantParte.ToString();
				obj4[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj4[9] = conversantParte.ToString();
				obj4[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj4[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj4), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion()":
			{
				int num3 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num4 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj2 = new string[12]
				{
					"ResAcPaEstiNegDeAgeAc_",
					num3.ToString(),
					"_",
					num4.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj2[5] = conversantParte.ToString();
				obj2[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj2[7] = conversantParte.ToString();
				obj2[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj2[9] = conversantParte.ToString();
				obj2[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj2[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj2), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion()":
			{
				int num27 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num28 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj13 = new string[12]
				{
					"ResAcPaEstiNegGrosDeAgAc_",
					num27.ToString(),
					"_",
					num28.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj13[5] = conversantParte.ToString();
				obj13[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj13[7] = conversantParte.ToString();
				obj13[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj13[9] = conversantParte.ToString();
				obj13[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj13[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj13), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion()":
			{
				int num25 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num26 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj12 = new string[12]
				{
					"ResAcPaEstiNegTimiDeAgAc_",
					num25.ToString(),
					"_",
					num26.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj12[5] = conversantParte.ToString();
				obj12[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj12[7] = conversantParte.ToString();
				obj12[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj12[9] = conversantParte.ToString();
				obj12[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj12[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj12), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPasado()":
			{
				int num21 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num22 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj10 = new string[12]
				{
					"ResAcPaEstiPosDeAgAcPas_",
					num21.ToString(),
					"_",
					num22.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj10[5] = conversantParte.ToString();
				obj10[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj10[7] = conversantParte.ToString();
				obj10[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj10[9] = conversantParte.ToString();
				obj10[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj10[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj10), find: null, replace: null);
			}
			case "RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion()":
			{
				int num17 = ((!lastUsed.agencias.usaParteDelCuerpoHumano) ? 1 : 0);
				int num18 = ((lastUsed.agencias.tag == "golpe") ? 1 : 0);
				string[] obj8 = new string[12]
				{
					"ResAcPaEstiPosiDeAgAc_",
					num17.ToString(),
					"_",
					num18.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.agencias.tipoDeEstimulo;
				obj8[5] = conversantParte.ToString();
				obj8[6] = "_";
				conversantParte = (int)lastUsed.agencias.direccion;
				obj8[7] = conversantParte.ToString();
				obj8[8] = "_";
				conversantParte = (int)lastUsed.agencias.estimulada;
				obj8[9] = conversantParte.ToString();
				obj8[10] = "_";
				conversantParte = (int)lastUsed.agencias.estimulante;
				obj8[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj8), find: null, replace: null);
			}
			case "RespuestaDeAgenciaTipoDePersonajeEntimulanteWithIndefiniteArticle()":
			{
				int num16 = ((!lastUsed.agencias.TipoDePersonajeEsPlural) ? 1 : 0);
				int conversantParte = num16;
				string text9 = conversantParte.ToString();
				conversantParte = (int)lastUsed.agencias.tipoDePersonaje;
				return (secondaryID: "RespDeAgeTipoDePersoEntiWithIndefArti_" + text9 + "_" + conversantParte, find: null, replace: null);
			}
			case "RespuestaDeAgenciaTipoDePersonajeEntimulante()":
			{
				int num15 = ((!lastUsed.agencias.TipoDePersonajeEsPlural) ? 1 : 0);
				int conversantParte = num15;
				string text8 = conversantParte.ToString();
				conversantParte = (int)lastUsed.agencias.tipoDePersonaje;
				return (secondaryID: "ResDeAgeTipoDePersoEnti_" + text8 + "_" + conversantParte, find: null, replace: null);
			}
			case "MiParteNoConsentidoParaOutfitLocalizadoConMedio(\"naked\")":
			{
				int conversantParte;
				if (lastUsed.miParteWasFemale)
				{
					conversantParte = (int)lastUsed.miParte;
					string text7 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "MiPartNoConsenParaOutfitLocalConMedio_naked_Fem_" + text7 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.miParte;
				return (secondaryID: "MiPartNoConsenParaOutfitLocalConMedio_naked_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "MiParteNoConsentidoParaOutfitLocalizadoConMedio(\" bare\")":
			{
				int conversantParte;
				if (lastUsed.miParteWasFemale)
				{
					conversantParte = (int)lastUsed.miParte;
					string text6 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "MiPartNoConsenParaOutfitLocalConMedio_bare_Fem_" + text6 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.miParte;
				return (secondaryID: "MiPartNoConsenParaOutfitLocalConMedio_bare_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "MiParteNoConsentidoParaOutfitLocalizado()":
			{
				int conversantParte;
				if (lastUsed.miParteWasFemale)
				{
					conversantParte = (int)lastUsed.miParte;
					string text5 = conversantParte.ToString();
					conversantParte = (int)restriccionDeEdad;
					return (secondaryID: "MiPartNoConsenParaOutfitLocal_Fem_" + text5 + "_" + conversantParte, find: null, replace: null);
				}
				conversantParte = (int)lastUsed.miParte;
				return (secondaryID: "MiPartNoConsenParaOutfitLocal_Male_" + conversantParte + "_" + 4, find: null, replace: null);
			}
			case "AccionPresenteRecibidaDialogue()":
			{
				int num9 = ((!lastUsed.divergencia.usaParteEstimulada) ? 1 : 0);
				int num10 = ((lastUsed.divergencia.tag == "golpe") ? 1 : 0);
				string[] obj5 = new string[12]
				{
					"AcPreReciDia_",
					num9.ToString(),
					"_",
					num10.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.divergencia.tipoDeEstimulo;
				obj5[5] = conversantParte.ToString();
				obj5[6] = "_";
				conversantParte = (int)lastUsed.divergencia.reaccionHumana;
				obj5[7] = conversantParte.ToString();
				obj5[8] = "_";
				conversantParte = (int)lastUsed.divergencia.estimulada;
				obj5[9] = conversantParte.ToString();
				obj5[10] = "_";
				conversantParte = (int)lastUsed.divergencia.estimulante;
				obj5[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj5), find: null, replace: null);
			}
			case "AccionPresenteDadaDialogue()":
			{
				int num5 = ((!lastUsed.divergencia.usaParteEstimulada) ? 1 : 0);
				int num6 = ((lastUsed.divergencia.tag == "golpe") ? 1 : 0);
				string[] obj3 = new string[12]
				{
					"AcPreDadaDia_",
					num5.ToString(),
					"_",
					num6.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.divergencia.tipoDeEstimulo;
				obj3[5] = conversantParte.ToString();
				obj3[6] = "_";
				conversantParte = (int)lastUsed.divergencia.reaccionHumana;
				obj3[7] = conversantParte.ToString();
				obj3[8] = "_";
				conversantParte = (int)lastUsed.divergencia.estimulada;
				obj3[9] = conversantParte.ToString();
				obj3[10] = "_";
				conversantParte = (int)lastUsed.divergencia.estimulante;
				obj3[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj3), find: null, replace: null);
			}
			case "AccionPasadoDadaDialogue()":
			{
				int num = ((!lastUsed.divergencia.usaParteEstimulada) ? 1 : 0);
				int num2 = ((lastUsed.divergencia.tag == "golpe") ? 1 : 0);
				string[] obj = new string[12]
				{
					"AcPasDadaDia_",
					num.ToString(),
					"_",
					num2.ToString(),
					"_",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				int conversantParte = (int)lastUsed.divergencia.tipoDeEstimulo;
				obj[5] = conversantParte.ToString();
				obj[6] = "_";
				conversantParte = (int)lastUsed.divergencia.reaccionHumana;
				obj[7] = conversantParte.ToString();
				obj[8] = "_";
				conversantParte = (int)lastUsed.divergencia.estimulada;
				obj[9] = conversantParte.ToString();
				obj[10] = "_";
				conversantParte = (int)lastUsed.divergencia.estimulante;
				obj[11] = conversantParte.ToString();
				return (secondaryID: string.Concat(obj), find: null, replace: null);
			}
			case "Actor_BodyPartsDialog(Variable[\"SELECTED_BODYPART\"],\"masculino\")":
			{
				int conversantParte = (int)lastUsed.actorParte;
				return (secondaryID: "Actor_BodyPartsDialog_Male_Male_" + conversantParte, find: null, replace: null);
			}
			case "Conversant_BodyPartsDialog(Variable[\"SELECTED_BODYPART\"],\"masculino\")":
			{
				int conversantParte = (int)lastUsed.conversantParte;
				string text = conversantParte.ToString();
				conversantParte = (int)restriccionDeEdad;
				return (secondaryID: "Conversant_BodyPartsDialog_Fem_Male_" + text + "_" + conversantParte, find: null, replace: null);
			}
			default:
				throw new ArgumentOutOfRangeException(luaCode.ToString());
			}
		}
	}
}
