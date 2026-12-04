using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Textos;
using Language.Lua;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Funciones
{
	public sealed class RegistroDeFuncionesDeCanEstimular : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		private class Wrapper<T>
		{
			public T[] partes;
		}

		private RegistroDeFuncionesDeAI m_RegistroDeFuncionesDeAI;

		[ConversationPopup(false)]
		public string conversationDeMultipleCanI;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_flagCheckPreguntandoFaltantes;

		[ReadOnlyUI]
		[SerializeField]
		private int m_preguntandoMainsIndex = -1;

		[ReadOnlyUI]
		[SerializeField]
		private List<string> m_preguntandoMains = new List<string>();

		[ReadOnlyUI]
		[SerializeField]
		private Character m_actor;

		[ReadOnlyUI]
		[SerializeField]
		private Character m_conversant;

		[ReadOnlyUI]
		[SerializeField]
		private ModificadorDeBool m_conversantPuedeConversar;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public static DialogoInfoParteDelCuerpo DialogoLocalParteDelCuerpo_NombreReal(ParteDelCuerpoHumano parte)
		{
			return Singleton<NombresLocalizadosDePartes>.instance.ObtenerRealDeCurrentLocalization(parte);
		}

		public static DialogoInfoParteDelCuerpo DialogoLocalParteDelCuerpo(ParteDelCuerpoHumano parte, bool usarPrimero)
		{
			if (usarPrimero)
			{
				return Singleton<NombresLocalizadosDePartes>.instance.ObtenerPrimeroDeCurrentLocalization(parte);
			}
			return Singleton<NombresLocalizadosDePartes>.instance.ObtenerDeCurrentLocalization(parte);
		}

		public static string NombreLocalizadoMutadoDeParteDelCuerpoHumano(RestriccionDeEdad restriccion, Sexo sexRestriction, ParteDelCuerpoHumano parte, bool usarPrimero)
		{
			return NombreLocalizadoMutadoDeParteDelCuerpoHumano(DialogoLocalParteDelCuerpo(parte, usarPrimero), restriccion, sexRestriction, parte);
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

		public static ParteDelCuerpoHumano ObtenerParteDelCuerpoHumano(string parte)
		{
			if (Enum.TryParse<ParteDelCuerpoHumano>(parte, out var result))
			{
				return result;
			}
			Debug.LogError("No se pudo convertir string: " + parte + " a enum.");
			return ParteDelCuerpoHumano.pecho;
		}

		public static bool TryObtenerParteDelCuerpoHumano(string parte, out ParteDelCuerpoHumano main, out ParteDelCuerpoHumano[] otras)
		{
			otras = null;
			parte = parte.Replace("\"", "");
			int num = parte.IndexOf('{');
			int num2 = parte.IndexOf('}');
			HashSet<ParteDelCuerpoHumano> hashSet = new HashSet<ParteDelCuerpoHumano>();
			string text = null;
			bool flag;
			if (num < 0 || num2 < 0)
			{
				flag = parte.TryObtenerParteDelCuerpoHumano(out main);
			}
			else
			{
				flag = parte.Substring(0, num).TryObtenerParteDelCuerpoHumano(out main);
				text = parte.Substring(num, num2 - num + 1);
			}
			if (flag)
			{
				hashSet.Add(main);
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = text.Replace("{", "[\"").Replace("}", "\"]").Replace(",", "\",\"");
				string json = "{ \"partes\" : " + text2 + "}";
				Wrapper<string> wrapper = null;
				try
				{
					wrapper = JsonUtility.FromJson<Wrapper<string>>(json);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
				if (wrapper != null)
				{
					for (int i = 0; i < wrapper.partes.Length; i++)
					{
						if (wrapper.partes[i].TryObtenerParteDelCuerpoHumano(out var r))
						{
							hashSet.Add(r);
						}
					}
				}
			}
			otras = hashSet.ToArray();
			return flag;
		}

		public static Character ObtenerCharacter(string id)
		{
			Guid id2;
			try
			{
				id2 = Guid.Parse(id);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_RegistroDeFuncionesDeAI = DialogueManager.Instance.GetComponentInChildren<RegistroDeFuncionesDeAI>();
			if (m_RegistroDeFuncionesDeAI == null)
			{
				throw new ArgumentNullException("m_RegistroDeFuncionesDeAI", "m_RegistroDeFuncionesDeAI null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<MainDialogueSystemEvents>.instance.conversacionStart += Instance_conversacionStart;
			Singleton<MainDialogueSystemEvents>.instance.conversacionEnd += Instance_conversacionEnd;
			Lua.RegisterFunction("ParteGeneralSeleccionada", this, GetType().GetMethod("ParteGeneralSeleccionada"));
			Lua.RegisterFunction("YourPartLocalizado", this, GetType().GetMethod("YourPartLocalizado"));
			Lua.RegisterFunction("MiPartLocalizado", this, GetType().GetMethod("MiPartLocalizado"));
			Lua.RegisterFunction("EsoCosaLocalizado", this, GetType().GetMethod("EsoCosaLocalizado"));
			Lua.RegisterFunction("PartLocalizado", this, GetType().GetMethod("PartLocalizado"));
			Lua.RegisterFunction("ChangeTextDePartesDesdeMale", this, GetType().GetMethod("ChangeTextDePartesDesdeMale"));
			Lua.RegisterFunction("EsConsentidoRespuestaSeraDiferente", this, GetType().GetMethod("EsConsentidoRespuestaSeraDiferente"));
			Lua.RegisterFunction("EstimuloEsConsentidoOffset", this, GetType().GetMethod("EstimuloEsConsentidoOffset"));
			Lua.RegisterFunction("EstimuloLastOffset", this, GetType().GetMethod("EstimuloLastOffset"));
			Lua.RegisterFunction("AskedEstimuloRegistrar", this, GetType().GetMethod("AskedEstimuloRegistrar"));
			Lua.RegisterFunction("RemoverEstimuloDesHieloDeSelected", this, GetType().GetMethod("RemoverEstimuloDesHieloDeSelected"));
			Lua.RegisterFunction("TodosEstimulosConsentidos", this, GetType().GetMethod("TodosEstimulosConsentidos"));
			Lua.RegisterFunction("NingunaEstimuloConsentidos", this, GetType().GetMethod("NingunaEstimuloConsentidos"));
			Lua.RegisterFunction("OnMultiplePreguntasConsecutivas", this, GetType().GetMethod("OnMultiplePreguntasConsecutivas"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<MainDialogueSystemEvents>.IsInScene)
			{
				Singleton<MainDialogueSystemEvents>.instance.conversacionStart -= Instance_conversacionStart;
				Singleton<MainDialogueSystemEvents>.instance.conversacionEnd -= Instance_conversacionEnd;
			}
			Lua.UnregisterFunction("ParteGeneralSeleccionada");
			Lua.UnregisterFunction("YourPartLocalizado");
			Lua.UnregisterFunction("MiPartLocalizado");
			Lua.UnregisterFunction("EsoCosaLocalizado");
			Lua.UnregisterFunction("PartLocalizado");
			Lua.UnregisterFunction("ChangeTextDePartesDesdeMale");
			Lua.UnregisterFunction("EsConsentidoRespuestaSeraDiferente");
			Lua.UnregisterFunction("EstimuloEsConsentidoOffset");
			Lua.UnregisterFunction("EstimuloLastOffset");
			Lua.UnregisterFunction("AskedEstimuloRegistrar");
			Lua.UnregisterFunction("RemoverEstimuloDesHieloDeSelected");
			Lua.UnregisterFunction("TodosEstimulosConsentidos");
			Lua.UnregisterFunction("NingunaEstimuloConsentidos");
			Lua.UnregisterFunction("OnMultiplePreguntasConsecutivas");
			Clear();
		}

		private void Instance_conversacionStart()
		{
		}

		private void Clear()
		{
			m_actor = null;
			m_conversant = null;
			m_preguntandoMains?.Clear();
			m_preguntandoMainsIndex = -1;
			m_conversantPuedeConversar?.TryRemoverDeOwner();
		}

		private void Instance_conversacionEnd()
		{
			m_flagCheckPreguntandoFaltantes = true;
		}

		public override void OnUpdateEvent1()
		{
			if (!m_flagCheckPreguntandoFaltantes)
			{
				return;
			}
			m_flagCheckPreguntandoFaltantes = false;
			if (m_preguntandoMainsIndex < 0)
			{
				Clear();
				return;
			}
			IReadOnlyList<int> keySelectedVariables = OpcionesDeTHSDonaDeCanIDisponiblesQInicianDialogoTactil.GetKeySelectedVariables();
			int preguntandoMainsIndex = m_preguntandoMainsIndex;
			m_preguntandoMainsIndex++;
			if (!keySelectedVariables.ContieneIndexReadOnly(m_preguntandoMainsIndex))
			{
				Clear();
				return;
			}
			LuaTable luaTable = new LuaTable();
			luaTable.AddValue(new LuaString("timido"));
			luaTable.AddValue(new LuaString("extrovertido"));
			luaTable.AddValue(new LuaString("pervertido"));
			luaTable.AddValue(new LuaString("respetuoso"));
			luaTable.AddValue(new LuaString("grosero"));
			string text = m_RegistroDeFuncionesDeAI.MaxTipoDePersonalidad(Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID, luaTable);
			bool flag = m_RegistroDeFuncionesDeAI.EsDeshonesto(Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID);
			if (text == "grosero" || flag)
			{
				Clear();
				return;
			}
			if (NingunaEstimuloConsentidos() || TodosEstimulosConsentidos())
			{
				Clear();
				return;
			}
			OpcionesDeTHSDonaDeCanIDisponiblesQInicianDialogoTactil.SetLastVariables(keySelectedVariables, preguntandoMainsIndex);
			OpcionesDeTHSDonaDeCanIDisponiblesQInicianDialogoTactil.SetVariables(m_conversant.GetComponentInChildren<Personalidad>(), OpcionesDeTHSDonaDeCanIDisponiblesQInicianDialogoTactil.GetTipoDeEstimuloTactil(), keySelectedVariables, m_preguntandoMainsIndex, m_actor, m_conversant);
			Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<IPuppetManipulator>(m_actor.ID_Unico, includeInactive: false)?.Drop();
			Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<IPuppetManipulator>(m_conversant.ID_Unico, includeInactive: false)?.Drop();
			DialogueManager.Instance.StartConversation(conversationDeMultipleCanI, m_actor.bodyAnimator.transform, m_conversant.bodyAnimator.transform);
		}

		public void OnMultiplePreguntasConsecutivas(string actor, string conversant)
		{
			try
			{
				m_actor = ObtenerCharacter(actor);
				m_conversant = ObtenerCharacter(conversant);
				if (m_actor == null)
				{
					throw new ArgumentNullException("m_actor", "m_actor null reference.");
				}
				if (m_conversant == null)
				{
					throw new ArgumentNullException("m_conversant", "m_conversant null reference.");
				}
				m_preguntandoMainsIndex = 0;
				m_conversantPuedeConversar = m_conversant.GetComponentInChildren<CharacterPuedeConversar>()?.puedeConversarModificable.ObtenerModificadorNotNull(this);
				if (m_conversantPuedeConversar != null)
				{
					m_conversantPuedeConversar.valor.valor = false;
				}
				m_preguntandoMains.Clear();
				if (!Application.isEditor)
				{
					return;
				}
				foreach (int keySelectedVariable in OpcionesDeTHSDonaDeCanIDisponiblesQInicianDialogoTactil.GetKeySelectedVariables())
				{
					m_preguntandoMains.Add(OpcionesDeTHSDonaDeCanIDisponibles.mainSelectedTactiles[keySelectedVariable].ToString());
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public string ParteGeneralSeleccionada(string id)
		{
			try
			{
				float asFloat = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				int tipoEspecifico = Convert.ToInt32(asFloat);
				Guid id2 = Guid.Parse(id);
				OpcionesDeTHSDonaDeCanIDisponibles opcionesDeTHSDonaDeCanIDisponibles = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentsInChildren<OpcionesDeTHSDonaDeCanIDisponibles>().FirstOrDefault((OpcionesDeTHSDonaDeCanIDisponibles o) => o.TipoID == tipoEspecifico);
				if (opcionesDeTHSDonaDeCanIDisponibles == null)
				{
					throw new ArgumentNullException("currentOpciones", "currentOpciones null reference.");
				}
				int key = opcionesDeTHSDonaDeCanIDisponibles.selectedKeys.Last();
				return OpcionesDeTHSDonaDeCanIDisponibles.opcionesTactiles[key].ToLowerInvariant();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string EsoCosaLocalizado(string parteString)
		{
			try
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.esoCosa = parteDelCuerpoHumano;
				return ObtenerDialogosUtil.ObtenerEsoCosa(DialogoLocalParteDelCuerpo(parteDelCuerpoHumano, usarPrimero: false).plural, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string YourPartLocalizado(string id, string parteString)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = DialogoLocalParteDelCuerpo(parteDelCuerpoHumano, usarPrimero: false);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.yourParte = parteDelCuerpoHumano;
				string text;
				if (character is FemaleChar)
				{
					text = NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, character.GetComponentInChildren<Personalidad>()?.ObtenerRestriccion() ?? RestriccionDeEdad.adolecentes, Sexo.noDefinido, parteDelCuerpoHumano);
					Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.yourParteWasFemale = true;
				}
				else
				{
					text = NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, RestriccionDeEdad.adultos, Sexo.noDefinido, parteDelCuerpoHumano);
					Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.yourParteWasFemale = false;
				}
				return ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(dialogoInfoParteDelCuerpo.plural, DireccionDeEstimulo.dada) + " " + text;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string MiPartLocalizado(string id, string parteString)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				ParteDelCuerpoHumano parteDelCuerpoHumano = ObtenerParteDelCuerpoHumano(parteString);
				DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = DialogoLocalParteDelCuerpo(parteDelCuerpoHumano, usarPrimero: false);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParte = parteDelCuerpoHumano;
				string text;
				if (character is FemaleChar)
				{
					text = NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, character.GetComponentInChildren<Personalidad>()?.ObtenerRestriccion() ?? RestriccionDeEdad.adolecentes, Sexo.noDefinido, parteDelCuerpoHumano);
					Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParteWasFemale = true;
				}
				else
				{
					text = NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, (UnityEngine.Random.value > 0.5f) ? RestriccionDeEdad.adultos : RestriccionDeEdad.adolecentes, Sexo.noDefinido, parteDelCuerpoHumano);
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

		public string PartLocalizado(string id, string parteString)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				ParteDelCuerpoHumano parte = ObtenerParteDelCuerpoHumano(parteString);
				DialogoInfoParteDelCuerpo diag = DialogoLocalParteDelCuerpo(parte, usarPrimero: false);
				return (!(character is FemaleChar)) ? NombreLocalizadoMutadoDeParteDelCuerpoHumano(diag, (UnityEngine.Random.value > 0.5f) ? RestriccionDeEdad.adultos : RestriccionDeEdad.adolecentes, Sexo.noDefinido, parte) : NombreLocalizadoMutadoDeParteDelCuerpoHumano(diag, character.GetComponentInChildren<Personalidad>()?.ObtenerRestriccion() ?? RestriccionDeEdad.adolecentes, Sexo.noDefinido, parte);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		[Obsolete("", true)]
		public void AskedTouchPartMany(string id, float currentOffset, LuaTable seleccion)
		{
			try
			{
				if (seleccion.Length == 0)
				{
					return;
				}
				List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>(seleccion.Length);
				foreach (LuaValue listValue in seleccion.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r))
					{
						list.Add(r);
					}
				}
				if (list.Count != 0)
				{
					ObtenerCharacter(id).GetComponentInChildrenNotNull<MemoriaDeRegistroDeCanI>().RegistrarCaressOffset(list, currentOffset);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[Obsolete("", true)]
		public void RemoverCaressDesHieloDeSelected(string id, LuaTable seleccion)
		{
			try
			{
				if (seleccion.Length == 0)
				{
					return;
				}
				List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>(seleccion.Length);
				foreach (LuaValue listValue in seleccion.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r))
					{
						list.Add(r);
					}
				}
				if (list.Count != 0)
				{
					DesHielo componentInChildrenNotNull = ObtenerCharacter(id).GetComponentInChildrenNotNull<DesHielo>();
					for (int i = 0; i < list.Count; i++)
					{
						componentInChildrenNotNull.SetTactilTo(100f, list[i], DireccionDeEstimulo.recibida, TipoDeEstimuloTactil.caricia);
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[Obsolete("", true)]
		public float CaressLastOffset(string id, LuaTable partes)
		{
			try
			{
				List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>(partes.Length);
				foreach (LuaValue listValue in partes.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r))
					{
						list.Add(r);
					}
				}
				if (list.Count == 0)
				{
					return 0f;
				}
				return ObtenerCharacter(id).GetComponentInChildrenNotNull<MemoriaDeRegistroDeCanI>().ObtenerCaressOffsetRegistrado(list);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public bool EsConsentidoRespuestaSeraDiferente(float last, float current)
		{
			try
			{
				if (last < 0f)
				{
					return false;
				}
				if (last < 0.8f && current >= 0.8f)
				{
					return true;
				}
				if (last >= 0.8f && last < 0.95f && (current >= 0.95f || current < 0.8f))
				{
					return true;
				}
				if (last >= 0.95f && last < 1.05f && (current >= 1.05f || current < 0.95f))
				{
					return true;
				}
				if (last >= 1.05f && last < 1.25f && (current >= 1.25f || current < 1.05f))
				{
					return true;
				}
				if (last >= 1.25f && current < 1.25f)
				{
					return true;
				}
				return false;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}

		public float EstimuloEsConsentidoOffset(LuaTable partes)
		{
			try
			{
				string lastConversantID = Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID;
				float asFloat = DialogueLua.GetVariable("TipoDeEstimulo").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				TipoDeEstimulo tipoDeEstimulo = (TipoDeEstimulo)Convert.ToInt32(asFloat);
				ParteQuePuedeEstimular estimulante = Convert.ToInt32(asFloat2).ObtenerEstimulanteDeTipoDeEstimuloEspecifico(tipoDeEstimulo);
				List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>(partes.Length);
				foreach (LuaValue listValue in partes.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r))
					{
						list.Add(r);
					}
				}
				if (list.Count == 0)
				{
					return 0f;
				}
				ConsentNecesario componentInChildren = ObtenerCharacter(lastConversantID).GetComponentInChildren<ConsentNecesario>();
				if (componentInChildren == null)
				{
					throw new ArgumentNullException("consentNecesario", "consentNecesario null reference.");
				}
				float num = float.MaxValue;
				foreach (ParteDelCuerpoHumano item in list)
				{
					componentInChildren.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, tipoDeEstimulo, DireccionDeEstimulo.recibida, item, estimulante, out var offsetMod, out var _);
					num = Mathf.Min(num, offsetMod);
				}
				return num;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public float EstimuloLastOffset(LuaTable partes)
		{
			try
			{
				string lastConversantID = Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID;
				float asFloat = DialogueLua.GetVariable("TipoDeEstimulo").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				TipoDeEstimulo tipoDeEstimulo = (TipoDeEstimulo)Convert.ToInt32(asFloat);
				int tipoDeEstimuloEspecifico = Convert.ToInt32(asFloat2);
				List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>(partes.Length);
				foreach (LuaValue listValue in partes.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r))
					{
						list.Add(r);
					}
				}
				if (list.Count == 0)
				{
					return 0f;
				}
				return ObtenerCharacter(lastConversantID).GetComponentInChildrenNotNull<MemoriaDeRegistroDeCanI>().ObtenerEstimuloOffsetRegistrado(list, tipoDeEstimulo, tipoDeEstimuloEspecifico);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public void AskedEstimuloRegistrar(float currentOffset, LuaTable seleccion)
		{
			try
			{
				if (seleccion.Length == 0)
				{
					return;
				}
				string lastConversantID = Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID;
				float asFloat = DialogueLua.GetVariable("TipoDeEstimulo").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				TipoDeEstimulo tipoDeEstimulo = (TipoDeEstimulo)Convert.ToInt32(asFloat);
				int tipoDeEstimuloEspecifico = Convert.ToInt32(asFloat2);
				List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>(seleccion.Length);
				foreach (LuaValue listValue in seleccion.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r))
					{
						list.Add(r);
					}
				}
				if (list.Count != 0)
				{
					ObtenerCharacter(lastConversantID).GetComponentInChildrenNotNull<MemoriaDeRegistroDeCanI>().RegistrarEstimuloffset(list, tipoDeEstimulo, tipoDeEstimuloEspecifico, currentOffset);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RemoverEstimuloDesHieloDeSelected(LuaTable seleccion)
		{
			try
			{
				if (seleccion.Length == 0)
				{
					return;
				}
				string lastConversantID = Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID;
				float asFloat = DialogueLua.GetVariable("TipoDeEstimulo").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				TipoDeEstimulo tipoDeEstimulo = (TipoDeEstimulo)Convert.ToInt32(asFloat);
				Convert.ToInt32(asFloat2);
				List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>(seleccion.Length);
				foreach (LuaValue listValue in seleccion.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r))
					{
						list.Add(r);
					}
				}
				if (list.Count == 0)
				{
					return;
				}
				DesHielo componentInChildrenNotNull = ObtenerCharacter(lastConversantID).GetComponentInChildrenNotNull<DesHielo>();
				for (int i = 0; i < list.Count; i++)
				{
					switch (tipoDeEstimulo)
					{
					case TipoDeEstimulo.tactil:
						componentInChildrenNotNull.SetTactilTo(100f, list[i], DireccionDeEstimulo.recibida, (TipoDeEstimuloTactil)asFloat2);
						break;
					case TipoDeEstimulo.visual:
						componentInChildrenNotNull.SetVisualTo(100f, list[i], DireccionDeEstimulo.recibida, (TipoDeEstimuloVisual)asFloat2);
						break;
					case TipoDeEstimulo.coital:
						componentInChildrenNotNull.SetCoitalTo(100f, list[i], DireccionDeEstimulo.recibida, (TipoDeEstimuloCoital)asFloat2);
						break;
					default:
						throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool TodosEstimulosConsentidos()
		{
			try
			{
				string lastConversantID = Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID;
				float asFloat = DialogueLua.GetVariable("TipoDeEstimulo").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				TipoDeEstimulo tipoDeEstimulo = (TipoDeEstimulo)Convert.ToInt32(asFloat);
				int tipoDeEstimuloEspecifico = Convert.ToInt32(asFloat2);
				return ObtenerCharacter(lastConversantID).GetComponentInChildren<ConsentNecesario>().TodosConsentidosSinJerarquia(ConsentNecesario.Contextos.All, tipoDeEstimulo, DireccionDeEstimulo.recibida, tipoDeEstimuloEspecifico.ObtenerEstimulanteDeTipoDeEstimuloEspecifico(tipoDeEstimulo));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool NingunaEstimuloConsentidos()
		{
			try
			{
				string lastConversantID = Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID;
				float asFloat = DialogueLua.GetVariable("TipoDeEstimulo").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				TipoDeEstimulo tipoDeEstimulo = (TipoDeEstimulo)Convert.ToInt32(asFloat);
				int tipoDeEstimuloEspecifico = Convert.ToInt32(asFloat2);
				return !ObtenerCharacter(lastConversantID).GetComponentInChildren<ConsentNecesario>().AlgunoConsentidoSinJerarquia(ConsentNecesario.Contextos.All, tipoDeEstimulo, DireccionDeEstimulo.recibida, tipoDeEstimuloEspecifico.ObtenerEstimulanteDeTipoDeEstimuloEspecifico(tipoDeEstimulo));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void ChangeTextDePartesDesdeMale()
		{
			try
			{
				Action<DialogueEntry, ParteDelCuerpoHumano[], ParteDelCuerpoHumano> onChanged = delegate(DialogueEntry diag, ParteDelCuerpoHumano[] partes, ParteDelCuerpoHumano main)
				{
					if (partes.Length == 1)
					{
						ParteDelCuerpoHumano parteDelCuerpoHumano = partes[0];
						string userScript = "Variable[\"PARTE_SELEC_MAIN\"]=\"" + main.ToString() + "\";\nVariable[\"PARTES_SELEC\"]={\"" + parteDelCuerpoHumano.ToString() + "\"};";
						diag.userScript = userScript;
					}
					else if (partes.Length > 1)
					{
						StringBuilder stringBuilder = new StringBuilder();
						for (int i = 0; i < partes.Length; i++)
						{
							stringBuilder.Append('"');
							stringBuilder.Append(partes[i].ToString());
							stringBuilder.Append('"');
							if (!i.IsLastIndex(partes.Length))
							{
								stringBuilder.Append(',');
							}
						}
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append('{');
						stringBuilder2.Append(stringBuilder);
						stringBuilder2.Append('}');
						string text = stringBuilder2.ToString();
						string userScript2 = "Variable[\"PARTE_SELEC_MAIN\"]=\"" + main.ToString() + "\";\nVariable[\"PARTES_SELEC\"]=" + text + ";";
						diag.userScript = userScript2;
					}
				};
				ConversationState currentConversationState = DialogueManager.CurrentConversationState;
				ChangeParteText(currentConversationState.subtitle.dialogueEntry, (UnityEngine.Random.value > 0.5f) ? RestriccionDeEdad.adultos : RestriccionDeEdad.adolecentes, Sexo.noDefinido, enLaMismaConversacion: true, onChanged);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private void ChangeParteText(DialogueEntry entry, RestriccionDeEdad restriccion, Sexo sexRestriction, bool enLaMismaConversacion, Action<DialogueEntry, ParteDelCuerpoHumano[], ParteDelCuerpoHumano> onChanged)
		{
			if (entry == null)
			{
				throw new ArgumentNullException("entry", "entry null reference.");
			}
			if (PixelCrushers.DialogueSystem.Field.FieldExists(entry.fields, "ParteDelCuerpoHumano") && TryObtenerParteDelCuerpoHumano(entry.Title, out var main, out var otras))
			{
				string s = NombreLocalizadoMutadoDeParteDelCuerpoHumano(restriccion, sexRestriction, main, usarPrimero: false);
				s = (entry.MenuText = (entry.DefaultMenuText = s.FirstLetterOrDefaultToUpperCaseOthersToLower()));
				entry.LocalizedMenuText = s;
				entry.DefaultDialogueText = "...";
				entry.DialogueText = "...";
				entry.LocalizedDialogueText = "...";
				onChanged?.Invoke(entry, otras, main);
			}
			int conversationID = entry.conversationID;
			for (int i = 0; i < entry.outgoingLinks.Count; i++)
			{
				Link link = entry.outgoingLinks[i];
				if (!enLaMismaConversacion || link.destinationConversationID == conversationID)
				{
					DialogueEntry dialogueEntry = DialogueManager.MasterDatabase.GetDialogueEntry(link.destinationConversationID, link.destinationDialogueID);
					ChangeParteText(dialogueEntry, restriccion, sexRestriction, enLaMismaConversacion, onChanged);
				}
			}
		}
	}
}
