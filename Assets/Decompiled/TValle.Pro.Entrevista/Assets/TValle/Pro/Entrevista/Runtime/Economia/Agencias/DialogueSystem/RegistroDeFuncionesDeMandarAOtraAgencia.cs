using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Mapas;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.CharacterMemoria;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Textos;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.DialogueSystem
{
	public class RegistroDeFuncionesDeMandarAOtraAgencia : AplicableCustomMonobehaviour
	{
		[Serializable]
		public class Par
		{
			public TipoDePersonaje tipoDePersonaje;

			public bool esMultiple;

			public DialogosLocalizadosDeTipoDeRespuesta respuestas;
		}

		[SerializeField]
		private ObtenerDialogosUtil m_ObtenerDialogosUtil = new ObtenerDialogosUtil();

		[SerializeField]
		private AgenciasHelper.Respuesta m_respuestaDeModeloSeraAceptada = new AgenciasHelper.Respuesta();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("YaHabiaQueridoEnviarlaALaMismaAgenciaAntes", this, GetType().GetMethod("YaHabiaQueridoEnviarlaALaMismaAgenciaAntes"));
			Lua.RegisterFunction("NombreDeLaAgenciaSeleccionadaParaEnviarla", this, GetType().GetMethod("NombreDeLaAgenciaSeleccionadaParaEnviarla"));
			Lua.RegisterFunction("CalcularProbDeIrAAgenciaSeleccionada", this, GetType().GetMethod("CalcularProbDeIrAAgenciaSeleccionada"));
			Lua.RegisterFunction("IrAAgenciaEsConsentido", this, GetType().GetMethod("IrAAgenciaEsConsentido"));
			Lua.RegisterFunction("ProcDeQuererIrAAgencia", this, GetType().GetMethod("ProcDeQuererIrAAgencia"));
			Lua.RegisterFunction("TipoDePersonajeDeAgenciaEsPlural", this, GetType().GetMethod("TipoDePersonajeDeAgenciaEsPlural"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion3Persona", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion3Persona"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPasado", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPasado"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPresente", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPresente"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion3Persona", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion3Persona"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPasado", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPasado"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPresente", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPresente"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion3Persona", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion3Persona"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPasado", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPasado"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPresente", this, GetType().GetMethod("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPresente"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion", this, GetType().GetMethod("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion3Persona", this, GetType().GetMethod("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion3Persona"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPasado", this, GetType().GetMethod("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPasado"));
			Lua.RegisterFunction("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPresente", this, GetType().GetMethod("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPresente"));
			Lua.RegisterFunction("RespuestaDeAgenciaTipoDePersonajeEntimulante", this, GetType().GetMethod("RespuestaDeAgenciaTipoDePersonajeEntimulante"));
			Lua.RegisterFunction("RespuestaDeAgenciaTipoDePersonajeEntimulanteWithIndefiniteArticle", this, GetType().GetMethod("RespuestaDeAgenciaTipoDePersonajeEntimulanteWithIndefiniteArticle"));
			Lua.RegisterFunction("ResgistrarPreguntoSiEsApta", this, GetType().GetMethod("ResgistrarPreguntoSiEsApta"));
			Lua.RegisterFunction("LeerPreguntoSiEsApta", this, GetType().GetMethod("LeerPreguntoSiEsApta"));
			Lua.RegisterFunction("ModeloSeraAceptadaPorAgenciaSeleccionada", this, GetType().GetMethod("ModeloSeraAceptadaPorAgenciaSeleccionada"));
			Lua.RegisterFunction("ModeloForzadaAIrAAgencia", this, GetType().GetMethod("ModeloForzadaAIrAAgencia"));
			Lua.RegisterFunction("ModeloDespachadaAAgencia", this, GetType().GetMethod("ModeloDespachadaAAgencia"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("YaHabiaQueridoEnviarlaALaMismaAgenciaAntes");
			Lua.UnregisterFunction("NombreDeLaAgenciaSeleccionadaParaEnviarla");
			Lua.UnregisterFunction("CalcularProbDeIrAAgenciaSeleccionada");
			Lua.UnregisterFunction("IrAAgenciaEsConsentido");
			Lua.UnregisterFunction("ProcDeQuererIrAAgencia");
			Lua.UnregisterFunction("TipoDePersonajeDeAgenciaEsPlural");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion3Persona");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPasado");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPresente");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion3Persona");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPasado");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPresente");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion3Persona");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPasado");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPresente");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion3Persona");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPasado");
			Lua.UnregisterFunction("RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPresente");
			Lua.UnregisterFunction("RespuestaDeAgenciaTipoDePersonajeEntimulante");
			Lua.UnregisterFunction("RespuestaDeAgenciaTipoDePersonajeEntimulanteWithIndefiniteArticle");
			Lua.UnregisterFunction("ResgistrarPreguntoSiEsApta");
			Lua.UnregisterFunction("LeerPreguntoSiEsApta");
			Lua.UnregisterFunction("ModeloSeraAceptadaPorAgenciaSeleccionada");
			Lua.UnregisterFunction("ModeloForzadaAIrAAgencia");
			Lua.UnregisterFunction("ModeloDespachadaAAgencia");
		}

		public void ModeloDespachadaAAgencia()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				string asString2 = DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString;
				Guid id = Guid.Parse(asString);
				Character modelo = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				MemoriaDeCharacterGeneralPermanente memoria = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString);
				IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias/" + asString2, crear: true);
				jsonMemoryNode.AddData("Used", data: true);
				Agencia agencia = Singleton<OtrasAgencias>.instance.ObtenerAgencia(asString2);
				string ruta = "Agencias/" + DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString;
				bool flag = MemoriaDeCharacterBase.LeerDeepBoolean(memoria, ruta, "Consentida", defaultValue: false);
				float x = MemoriaDeCharacterBase.LeerDeepFloat(memoria, ruta, "DudaProc", 0f);
				OtrasAgencias instance = Singleton<OtrasAgencias>.instance;
				bool num = flag || x.OutPow(2f).ProcMod();
				EmailModelResponseFromAgencyEvento emailModelResponseFromAgencyEvento = new EmailModelResponseFromAgencyEvento
				{
					agencyID = asString2,
					id = asString,
					nombre = agencia.nombre,
					showMessageOnStart = false,
					startDateTime = Singleton<TiempoDeJuego>.instance.tiempoActual + new TimeSpan(1, 0, 0, 0),
					endDateTime = Singleton<TiempoDeJuego>.instance.tiempoActual + new TimeSpan(8, 0, 0, 0)
				};
				if (!num)
				{
					emailModelResponseFromAgencyEvento.msg = instance.GetMsgModeloNoAsistio(asString2, asString);
					emailModelResponseFromAgencyEvento.incomeChangeWithAgencyBuffID = null;
					emailModelResponseFromAgencyEvento.bonusDesblokeados = new List<string>();
					emailModelResponseFromAgencyEvento.acepted = false;
					emailModelResponseFromAgencyEvento.incomeEfectoID = null;
					emailModelResponseFromAgencyEvento.incomeEfectoArgID = null;
					emailModelResponseFromAgencyEvento.incomeEfectoArg = null;
				}
				else
				{
					AgenciasHelper.ModeloEsAceptadaPorAgencia(modelo, agencia, jsonMemoryNode, ref m_respuestaDeModeloSeraAceptada);
					string incomeChangeWithAgencyBuffID;
					string incomeChangeWithAgencyBuffID2;
					if (m_respuestaDeModeloSeraAceptada.esAceptada)
					{
						incomeChangeWithAgencyBuffID = instance.incomeChangeBuffAndDebuff.smallIncrease;
						incomeChangeWithAgencyBuffID2 = instance.incomeChangeBuffAndDebuff.increase;
					}
					else
					{
						incomeChangeWithAgencyBuffID = instance.incomeChangeBuffAndDebuff.smallDecrease;
						incomeChangeWithAgencyBuffID2 = instance.incomeChangeBuffAndDebuff.decrease;
					}
					emailModelResponseFromAgencyEvento.acepted = m_respuestaDeModeloSeraAceptada.esAceptada;
					if (emailModelResponseFromAgencyEvento.acepted)
					{
						emailModelResponseFromAgencyEvento.incomeEfectoID = Efecto<AgencyEarningsEfecto, AgencyEarningsArg>.ID;
						emailModelResponseFromAgencyEvento.incomeEfectoArgID = Efecto<AgencyEarningsEfecto, AgencyEarningsArg>.ID_Arg;
						emailModelResponseFromAgencyEvento.incomeEfectoArg = new AgencyEarningsArg
						{
							income = agencia.incomeConfig.defaultIncome,
							bonusMod = agencia.incomeConfig.bonusMod,
							antiBonusMod = agencia.incomeConfig.antiBonusMod,
							bonuses = m_respuestaDeModeloSeraAceptada.bonusesActivados.Count,
							antiBonuses = m_respuestaDeModeloSeraAceptada.antiBonusesActivados.Count
						};
					}
					else
					{
						emailModelResponseFromAgencyEvento.incomeEfectoID = null;
						emailModelResponseFromAgencyEvento.incomeEfectoArgID = null;
						emailModelResponseFromAgencyEvento.incomeEfectoArg = null;
					}
					switch (agencia.incomeConfig.rewardTier)
					{
					case 0:
						emailModelResponseFromAgencyEvento.incomeChangeWithAgencyBuffID = incomeChangeWithAgencyBuffID;
						break;
					case 1:
						emailModelResponseFromAgencyEvento.incomeChangeWithAgencyBuffID = incomeChangeWithAgencyBuffID2;
						break;
					default:
						throw new ArgumentOutOfRangeException(agencia.incomeConfig.rewardTier.ToString());
					}
					emailModelResponseFromAgencyEvento.msg = instance.GetMsgModelo(asString2, asString, m_respuestaDeModeloSeraAceptada);
					IEnumerable<string> first = from b in m_respuestaDeModeloSeraAceptada.bonusesActivados
						where !b.estaDesblokeado
						select b.bonus.rutaV2;
					IEnumerable<string> second = from b in m_respuestaDeModeloSeraAceptada.antiBonusesActivados
						where !b.estaDesblokeado
						select b.bonus.rutaV2;
					emailModelResponseFromAgencyEvento.bonusDesblokeados = first.Concat(second).Distinct().ToList();
				}
				string asString3 = DialogueLua.GetVariable("ActorID").AsString;
				Singleton<CharacteresActivos>.instance.Obtener<Character>(asString3).GetComponentEnRoot<EmailsInbox>().eventos.Add(emailModelResponseFromAgencyEvento, sortAfter: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
			finally
			{
				m_respuestaDeModeloSeraAceptada.Clear();
			}
		}

		public bool ModeloSeraAceptadaPorAgenciaSeleccionada()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				string asString2 = DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString;
				Guid id = Guid.Parse(asString);
				Character modelo = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				Agencia agencia = Singleton<OtrasAgencias>.instance.ObtenerAgencia(asString2);
				AgenciasHelper.ModeloEsAceptadaPorAgencia(modelo, agencia, null, ref m_respuestaDeModeloSeraAceptada);
				return m_respuestaDeModeloSeraAceptada.esAceptada;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
			finally
			{
				m_respuestaDeModeloSeraAceptada.Clear();
			}
		}

		public bool YaHabiaQueridoEnviarlaALaMismaAgenciaAntes()
		{
			try
			{
				return MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(DialogueLua.GetVariable("ConversantID").AsString), "Agencias/" + DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString, "Ofertada", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string NombreDeLaAgenciaSeleccionadaParaEnviarla()
		{
			try
			{
				return DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_NAME").AsString;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public void CalcularProbDeIrAAgenciaSeleccionada()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				string asString2 = DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString;
				Guid id = Guid.Parse(asString);
				Character modelo = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				MemoriaDeCharacterGeneralPermanente memoria = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString);
				Agencia agencia = Singleton<OtrasAgencias>.instance.ObtenerAgencia(asString2);
				AgenciasHelper.ModeloQuiereIrAgencia(modelo, agencia, out var parTarget, out var estimuladaTarget, out var _, out var ConsentOffsetParaParTargetModificado, out var _, out var _, out var _, out var _, out var EsConsentidoIrAAgenciaNoModificado);
				float num = FemaleCharacterModelo.ProbDeIrAOtraAgencia(MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(npcID: DialogueLua.GetVariable("ActorID").AsString, memoria: GlobalSingletonV2<MemoriaJson>.instance, defaultValue: 0f), ConsentOffsetParaParTargetModificado);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_CONSENTIDA", EsConsentidoIrAAgenciaNoModificado);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_CONSENT_PROC", num);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_TIPO_PERSONAJE", (int)parTarget.tipoDePersonaje);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_TIPO_ESTIMULO", (int)parTarget.tipoDeEstimulo);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_TIPO_DIRECCION", (int)parTarget.direccion);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_USE_ESTIMULADA", parTarget.estimuladas.Count > 0);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_ESTIMULADA", (int)estimuladaTarget);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_ESTIMULANTE", (int)parTarget.estimulante);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_TIPO_RESPUESTA", (int)parTarget.tipoDeRespuesta);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_TAG", parTarget.tag);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_TIPO_PERSONAJE_PLURAL", parTarget.TipoDePersonajeEsPlural);
				DialogueSystemLocalization.LastUsedParameters.Agencias agencias = Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.agencias;
				agencias.usaParteDelCuerpoHumano = parTarget.estimuladas.Count > 0;
				agencias.tipoDeEstimulo = parTarget.tipoDeEstimulo;
				agencias.direccion = parTarget.direccion;
				agencias.estimulada = estimuladaTarget;
				agencias.estimulante = parTarget.estimulante;
				agencias.tag = parTarget.tag;
				agencias.TipoDePersonajeEsPlural = parTarget.TipoDePersonajeEsPlural;
				agencias.tipoDePersonaje = parTarget.tipoDePersonaje;
				string ruta = "Agencias/" + DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString;
				MemoriaDeCharacterBase.RegistrarDeep(memoria, ruta, "Ofertada", data: true);
				MemoriaDeCharacterBase.RegistrarDeep(memoria, ruta, "Consentida", EsConsentidoIrAAgenciaNoModificado);
				MemoriaDeCharacterBase.RegistrarDeep(memoria, ruta, "DudaProc", num);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool IrAAgenciaEsConsentido()
		{
			try
			{
				return DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_CONSENTIDA").AsBool;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public float ProcDeQuererIrAAgencia()
		{
			try
			{
				return DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_CONSENT_PROC").AsFloat;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public void ModeloForzadaAIrAAgencia()
		{
			try
			{
				MemoriaDeCharacterGeneralPermanente memoria = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(DialogueLua.GetVariable("ConversantID").AsString);
				string ruta = "Agencias/" + DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString;
				MemoriaDeCharacterBase.RegistrarDeep(memoria, ruta, "DudaProc", 1);
				DialogueLua.SetVariable("SELECTED_AGENCY_BY_USER_CONSENT_PROC", 1);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool TipoDePersonajeDeAgenciaEsPlural()
		{
			try
			{
				return DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_TIPO_PERSONAJE_PLURAL").AsBool;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccion3Persona()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPasado()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaGroseraDeAgenciaAccionPresente()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccion3Persona()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPasado()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaTimidaDeAgenciaAccionPresente()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaDeAgenciaAccion3Persona()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPasado()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaNegativaDeAgenciaAccionPresente()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.rabia, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.placer, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaPositivaDeAgenciaAccion3Persona()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.placer, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPasado()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.placer, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaAccionParteEstimuladaPositivaDeAgenciaAccionPresente()
		{
			try
			{
				return ObtenerDialogo(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, m_ObtenerDialogosUtil, ReaccionHumana.placer, ignorarRedundancia: true, ignorarContextoErrado: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		[Obsolete("si pregunta por confirmacion se puede volver tedioso para el jugador")]
		public void ResgistrarPreguntoSiEsApta()
		{
			try
			{
				MemoriaDeCharacterGeneralPermanente memoria = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(DialogueLua.GetVariable("ConversantID").AsString);
				string ruta = "Agencias/" + DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString;
				MemoriaDeCharacterBase.RegistrarDeep(memoria, ruta, "Puedo", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[Obsolete("si pregunta por confirmacion se puede volver tedioso para el jugador")]
		public bool LeerPreguntoSiEsApta()
		{
			try
			{
				MemoriaDeCharacterGeneralPermanente memoria = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(DialogueLua.GetVariable("ConversantID").AsString);
				string ruta = "Agencias/" + DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ID").AsString;
				return MemoriaDeCharacterBase.LeerDeepBoolean(memoria, ruta, "Puedo", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}

		private static Personalidad.TipoDeRespuestaDeDialogoDeHeroina ObtenerTipoDeRespuestaDeConversant()
		{
			return RegistroDeFuncionesDeAI.MaxTipoDePersonalidadDeConversantStatic(Personalidad.Tipo.timido, Personalidad.Tipo.extrovertido, Personalidad.Tipo.pervertido, Personalidad.Tipo.respetuoso, Personalidad.Tipo.grosero).Parse();
		}

		public string RespuestaDeAgenciaTipoDePersonajeEntimulanteWithIndefiniteArticle()
		{
			try
			{
				string text = RespuestaDeAgenciaTipoDePersonajeEntimulante();
				if (!DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_TIPO_PERSONAJE_PLURAL").AsBool)
				{
					if ("aeiouAEIOU".IndexOf(text.First()) >= 0)
					{
						return "an " + text;
					}
					return "a " + text;
				}
				return text;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string RespuestaDeAgenciaTipoDePersonajeEntimulante()
		{
			try
			{
				bool asBool = DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_TIPO_PERSONAJE_PLURAL").AsBool;
				TipoDePersonaje asInt = (TipoDePersonaje)DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_TIPO_PERSONAJE").AsInt;
				return Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.ObtenerDialogoTipoDePersonaje(asInt, asBool);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public static string ObtenerDialogo(UnityEngine.Object contexto, DialogosLocalizadosGenericos sinCosaPropia, DialogosLocalizadosGenericos conCosaPropia, ObtenerDialogosUtil Util, ReaccionHumana reaccionHumana, bool ignorarRedundancia, bool ignorarContextoErrado)
		{
			DialogosLocalizadosGenericos lista = (DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_USE_ESTIMULADA").AsBool ? conCosaPropia : sinCosaPropia);
			return ObtenerDialogo(contexto, lista, Util, reaccionHumana, ignorarRedundancia, ignorarContextoErrado);
		}

		private static string ObtenerDialogo(UnityEngine.Object contexto, DialogosLocalizadosGenericos lista, ObtenerDialogosUtil Util, ReaccionHumana reaccionHumana, bool ignorarRedundancia, bool ignorarContextoErrado)
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			Character modelo = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
			TipoDeEstimulo asInt = (TipoDeEstimulo)DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_TIPO_ESTIMULO").AsInt;
			DireccionDeEstimulo asInt2 = (DireccionDeEstimulo)DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_TIPO_DIRECCION").AsInt;
			ParteDelCuerpoHumano asInt3 = (ParteDelCuerpoHumano)DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ESTIMULADA").AsInt;
			ParteQuePuedeEstimular asInt4 = (ParteQuePuedeEstimular)DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_ESTIMULANTE").AsInt;
			string asString = DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_TAG").AsString;
			return ObtenerDialogo(contexto, lista, Util, modelo, reaccionHumana, asInt2, asInt, asInt3, asInt4, asString, ignorarRedundancia, ignorarContextoErrado, null);
		}

		private static string ObtenerDialogo(UnityEngine.Object contexto, DialogosLocalizadosGenericos lista, ObtenerDialogosUtil Util, Character modelo, ReaccionHumana reaccionHumana, DireccionDeEstimulo direccion, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag, bool ignorarRedundancia, bool ignorarContextoErrado, RestriccionDeEdad? restriccion)
		{
			Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)DialogueLua.GetVariable("SELECTED_AGENCY_BY_USER_TIPO_RESPUESTA").AsInt;
			if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
			{
				tipoDeRespuestaDeDialogoDeHeroina = ObtenerTipoDeRespuestaDeConversant();
			}
			return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogo(contexto, lista, Util, modelo, reaccionHumana, direccion, tipoDeEstimulo, estimulada, estimulante, tag, ignorarRedundancia, ignorarContextoErrado, tipoDeRespuestaDeDialogoDeHeroina, restriccion);
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			if (DialogueManager.IsConversationActive)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "print all agency dialogues"
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			Character current = TargetChar.current;
			DialogueLua.SetVariable("ConversantID", current.ID_Unico.ToString());
			ReaccionHumana[] obj = new ReaccionHumana[2]
			{
				ReaccionHumana.rabia,
				ReaccionHumana.placer
			};
			HashSet<string> hashSet = new HashSet<string>();
			ReaccionHumana[] array = obj;
			foreach (ReaccionHumana reaccionHumana in array)
			{
				foreach (Agencia agencia in Singleton<OtrasAgencias>.instance.agencias)
				{
					foreach (Agencia.AI.Par equivalente in agencia.aI.equivalentes)
					{
						string text = Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.ObtenerDialogoTipoDePersonaje(equivalente.tipoDePersonaje, equivalente.TipoDePersonajeEsPlural);
						Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina = equivalente.tipoDeRespuesta;
						if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
						{
							tipoDeRespuestaDeDialogoDeHeroina = ObtenerTipoDeRespuestaDeConversant();
						}
						if (equivalente.estimuladas.Count > 0)
						{
							foreach (ParteDelCuerpoHumano estimulada2 in equivalente.estimuladas)
							{
								string text2 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia, m_ObtenerDialogosUtil, current, tipoDeRespuestaDeDialogoDeHeroina, reaccionHumana, equivalente.direccion, equivalente.tipoDeEstimulo, usaParteEstimulada: true, estimulada2, equivalente.estimulante, equivalente.tag, ignorarRedundancia: false, ignorarContextoErrado: false, null);
								hashSet.Add(text2 + " Por: " + text + " agencia: " + agencia.ID);
								string text3 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, m_ObtenerDialogosUtil, current, tipoDeRespuestaDeDialogoDeHeroina, reaccionHumana, equivalente.direccion, equivalente.tipoDeEstimulo, usaParteEstimulada: true, estimulada2, equivalente.estimulante, equivalente.tag, ignorarRedundancia: false, ignorarContextoErrado: false, null);
								hashSet.Add(text3 + " Por: " + text + " agencia: " + agencia.ID);
								string text4 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, m_ObtenerDialogosUtil, current, tipoDeRespuestaDeDialogoDeHeroina, reaccionHumana, equivalente.direccion, equivalente.tipoDeEstimulo, usaParteEstimulada: true, estimulada2, equivalente.estimulante, equivalente.tag, ignorarRedundancia: true, ignorarContextoErrado: true, null);
								hashSet.Add(text4 + " Por: " + text + " agencia: " + agencia.ID);
								string text5 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia, m_ObtenerDialogosUtil, current, tipoDeRespuestaDeDialogoDeHeroina, reaccionHumana, equivalente.direccion, equivalente.tipoDeEstimulo, usaParteEstimulada: true, estimulada2, equivalente.estimulante, equivalente.tag, ignorarRedundancia: false, ignorarContextoErrado: false, null);
								hashSet.Add(text5 + " Por: " + text + " agencia: " + agencia.ID);
							}
						}
						else
						{
							ParteDelCuerpoHumano estimulada = AgenciasHelper.ParteConMenosConsentNesesaria(current, equivalente.tipoDeEstimulo, DireccionDeEstimulo.recibida, equivalente.estimulante, equivalente.tag);
							string text6 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia, m_ObtenerDialogosUtil, current, tipoDeRespuestaDeDialogoDeHeroina, reaccionHumana, equivalente.direccion, equivalente.tipoDeEstimulo, usaParteEstimulada: false, estimulada, equivalente.estimulante, equivalente.tag, ignorarRedundancia: false, ignorarContextoErrado: false, null);
							hashSet.Add(text6 + " Por: " + text + " agencia: " + agencia.ID);
							string text7 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, m_ObtenerDialogosUtil, current, tipoDeRespuestaDeDialogoDeHeroina, reaccionHumana, equivalente.direccion, equivalente.tipoDeEstimulo, usaParteEstimulada: false, estimulada, equivalente.estimulante, equivalente.tag, ignorarRedundancia: false, ignorarContextoErrado: false, null);
							hashSet.Add(text7 + " Por: " + text + " agencia: " + agencia.ID);
							string text8 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, m_ObtenerDialogosUtil, current, tipoDeRespuestaDeDialogoDeHeroina, reaccionHumana, equivalente.direccion, equivalente.tipoDeEstimulo, usaParteEstimulada: false, estimulada, equivalente.estimulante, equivalente.tag, ignorarRedundancia: true, ignorarContextoErrado: true, null);
							hashSet.Add(text8 + " Por: " + text + " agencia: " + agencia.ID);
							string text9 = GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(this, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia, m_ObtenerDialogosUtil, current, tipoDeRespuestaDeDialogoDeHeroina, reaccionHumana, equivalente.direccion, equivalente.tipoDeEstimulo, usaParteEstimulada: false, estimulada, equivalente.estimulante, equivalente.tag, ignorarRedundancia: false, ignorarContextoErrado: false, null);
							hashSet.Add(text9 + " Por: " + text + " agencia: " + agencia.ID);
						}
					}
				}
			}
			foreach (string item in hashSet)
			{
				MonoBehaviour.print(item);
			}
		}
	}
}
