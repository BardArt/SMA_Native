using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales.Updater;
using Language.Lua;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI
{
	public class RegistroDeFuncionesDeAIP2 : CustomMonobehaviour
	{
		[Serializable]
		public class Pedido
		{
			public Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta;

			public ReaccionHumana reaccionHumana;

			public TipoDeEstimulo tipoDeEstimulo;

			public bool usaParteEstimulada;

			public ParteDelCuerpoHumano estimulada;

			public ParteQuePuedeEstimular estimulante;

			public string tag;

			public bool ignorarRedundancia;

			public bool ignorarContextoErrado;

			public static bool EsValido(ReaccionHumana reaccionHumana, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag)
			{
				if (reaccionHumana != ReaccionHumana.placer && reaccionHumana != ReaccionHumana.rabia)
				{
					return false;
				}
				if (!tipoDeEstimulo.UsadoPorSMA())
				{
					return false;
				}
				if (!Importante(estimulada))
				{
					return false;
				}
				int num = estimulante.ObtenerTipoDeEstimulo(tipoDeEstimulo, estimulada, tag == "golpe");
				switch (tipoDeEstimulo)
				{
				case TipoDeEstimulo.tactil:
				{
					TipoDeEstimuloTactil tipoDeEstimuloTactil = (TipoDeEstimuloTactil)num;
					switch (tipoDeEstimuloTactil)
					{
					case TipoDeEstimuloTactil.None:
					case TipoDeEstimuloTactil.derramamientoDentro:
					case TipoDeEstimuloTactil.poking:
					case TipoDeEstimuloTactil.humping:
					case TipoDeEstimuloTactil.dryHump:
						return false;
					default:
						throw new ArgumentOutOfRangeException(tipoDeEstimuloTactil.ToString());
					case TipoDeEstimuloTactil.caricia:
					case TipoDeEstimuloTactil.golpe:
					case TipoDeEstimuloTactil.beso:
					case TipoDeEstimuloTactil.lambida:
					case TipoDeEstimuloTactil.derramamientoSobre:
					case TipoDeEstimuloTactil.slapping:
						break;
					}
					break;
				}
				case TipoDeEstimulo.coital:
				{
					TipoDeEstimuloCoital tipoDeEstimuloCoital = (TipoDeEstimuloCoital)num;
					switch (tipoDeEstimuloCoital)
					{
					case TipoDeEstimuloCoital.None:
					case TipoDeEstimuloCoital.conDedo:
					case TipoDeEstimuloCoital.otros:
						return false;
					default:
						throw new ArgumentOutOfRangeException(tipoDeEstimuloCoital.ToString());
					case TipoDeEstimuloCoital.conPene:
						break;
					}
					break;
				}
				}
				return true;
			}

			public static bool EsValido(Pedido pedido)
			{
				return EsValido(pedido.reaccionHumana, pedido.tipoDeEstimulo, pedido.estimulada, pedido.estimulante, pedido.tag);
			}

			public static bool Importante(ParteDelCuerpoHumano parte)
			{
				switch (parte)
				{
				case ParteDelCuerpoHumano.mandibula:
				case ParteDelCuerpoHumano.globosOculares:
				case ParteDelCuerpoHumano.cejas:
				case ParteDelCuerpoHumano.cienes:
				case ParteDelCuerpoHumano.frente:
				case ParteDelCuerpoHumano.coxis:
				case ParteDelCuerpoHumano.perineo:
				case ParteDelCuerpoHumano.orejas:
				case ParteDelCuerpoHumano.testiculos:
					return false;
				case ParteDelCuerpoHumano.pecho:
				case ParteDelCuerpoHumano.espalda:
				case ParteDelCuerpoHumano.abdomen:
				case ParteDelCuerpoHumano.cintura:
				case ParteDelCuerpoHumano.caderas:
				case ParteDelCuerpoHumano.cabeza:
				case ParteDelCuerpoHumano.cuello:
				case ParteDelCuerpoHumano.labios:
				case ParteDelCuerpoHumano.bocaInterno:
				case ParteDelCuerpoHumano.nariz:
				case ParteDelCuerpoHumano.mejillas:
				case ParteDelCuerpoHumano.ojos:
				case ParteDelCuerpoHumano.hombros:
				case ParteDelCuerpoHumano.axilas:
				case ParteDelCuerpoHumano.brazos:
				case ParteDelCuerpoHumano.anteBrazos:
				case ParteDelCuerpoHumano.manos:
				case ParteDelCuerpoHumano.senos:
				case ParteDelCuerpoHumano.pezones:
				case ParteDelCuerpoHumano.vientre:
				case ParteDelCuerpoHumano.nalgas:
				case ParteDelCuerpoHumano.vientreBajo:
				case ParteDelCuerpoHumano.labiosVaginales:
				case ParteDelCuerpoHumano.clitoris:
				case ParteDelCuerpoHumano.ano:
				case ParteDelCuerpoHumano.vag:
				case ParteDelCuerpoHumano.hombligo:
				case ParteDelCuerpoHumano.piernas:
				case ParteDelCuerpoHumano.rodillas:
				case ParteDelCuerpoHumano.canillas:
				case ParteDelCuerpoHumano.pies:
				case ParteDelCuerpoHumano.lengua:
				case ParteDelCuerpoHumano.pene:
					return true;
				default:
					throw new ArgumentOutOfRangeException(parte.ToString());
				}
			}
		}

		public const string idSumisaPerdonada = "Perdonada";

		public const string idSumisaFrozada = "Frozada";

		[SerializeField]
		private ObtenerDialogosUtil m_ObtenerDialogosUtil = new ObtenerDialogosUtil();

		[SerializeReference]
		private Pedido m_Pedido;

		private Dictionary<string, List<(LuaFunc, LuaTable)>> m_endDelegados = new Dictionary<string, List<(LuaFunc, LuaTable)>>();

		static RegistroDeFuncionesDeAIP2()
		{
			LuaAutoRegisterAttribute.Load(MethodBase.GetCurrentMethod().DeclaringType);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			LuaAutoRegisterAttribute.Register(this);
			Lua.RegisterFunction("DivergenciaSumisaSetTargetInteraction", this, GetType().GetMethod("DivergenciaSumisaSetTargetInteraction"));
			Lua.RegisterFunction("DivergenciaSumisaSetTargetInteractionConEstimulada", this, GetType().GetMethod("DivergenciaSumisaSetTargetInteractionConEstimulada"));
			Lua.RegisterFunction("DivergenciaAddEndDelegado", this, GetType().GetMethod("DivergenciaAddEndDelegado"));
			Lua.RegisterFunction("DivergenciaEnd", this, GetType().GetMethod("DivergenciaEnd"));
			Lua.RegisterFunction("AccionDadaDialogue", this, GetType().GetMethod("AccionDadaDialogue"));
			Lua.RegisterFunction("Accion3PersonaDadaDialogue", this, GetType().GetMethod("Accion3PersonaDadaDialogue"));
			Lua.RegisterFunction("AccionPasadoDadaDialogue", this, GetType().GetMethod("AccionPasadoDadaDialogue"));
			Lua.RegisterFunction("AccionPresenteDadaDialogue", this, GetType().GetMethod("AccionPresenteDadaDialogue"));
			Lua.RegisterFunction("AccionRecibidaDialogue", this, GetType().GetMethod("AccionRecibidaDialogue"));
			Lua.RegisterFunction("Accion3PersonaRecibidaDialogue", this, GetType().GetMethod("Accion3PersonaRecibidaDialogue"));
			Lua.RegisterFunction("AccionPasadoRecibidaDialogue", this, GetType().GetMethod("AccionPasadoRecibidaDialogue"));
			Lua.RegisterFunction("AccionPresenteRecibidaDialogue", this, GetType().GetMethod("AccionPresenteRecibidaDialogue"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			LuaAutoRegisterAttribute.Unregister(this);
			Lua.UnregisterFunction("DivergenciaSumisaSetTargetInteraction");
			Lua.UnregisterFunction("DivergenciaSumisaSetTargetInteractionConEstimulada");
			Lua.UnregisterFunction("DivergenciaAddEndDelegado");
			Lua.UnregisterFunction("DivergenciaEnd");
			Lua.UnregisterFunction("AccionDadaDialogue");
			Lua.UnregisterFunction("Accion3PersonaDadaDialogue");
			Lua.UnregisterFunction("AccionPasadoDadaDialogue");
			Lua.UnregisterFunction("AccionPresenteDadaDialogue");
			Lua.UnregisterFunction("AccionRecibidaDialogue");
			Lua.UnregisterFunction("Accion3PersonaRecibidaDialogue");
			Lua.UnregisterFunction("AccionPasadoRecibidaDialogue");
			Lua.UnregisterFunction("AccionPresenteRecibidaDialogue");
		}

		[LuaAutoRegister]
		public void GoToDivergenciaSumisaBY_YOU()
		{
			try
			{
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				Character actor = RegistroDeFuncionesDeAI.GetActor();
				GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, conversant, GoToDivergenciaRutine("Divergencias.Sumisa.BY_YOU", conversant, actor));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private IEnumerator GoToDivergenciaRutine(string dialogueID, Character conversant, Character actor)
		{
			yield return null;
			string converTitle = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(dialogueID);
			while (DialogueManager.IsConversationActive || !conversant.TrySerConversarzado(actor, converTitle))
			{
				yield return null;
			}
		}

		public void DivergenciaSumisaSetTargetInteraction(string tipoDeEstimuloString, string estimulanteString)
		{
			try
			{
				if (m_Pedido != null)
				{
					throw new InvalidOperationException("pedido anterior no fue finalizado");
				}
				if (!Enum.TryParse<TipoDeEstimulo>(tipoDeEstimuloString, out var result))
				{
					throw new InvalidOperationException(tipoDeEstimuloString + " is invalid enum if " + typeof(TipoDeEstimulo).Name);
				}
				if (!Enum.TryParse<ParteQuePuedeEstimular>(estimulanteString, out var result2))
				{
					throw new InvalidOperationException(estimulanteString + " is invalid enum if " + typeof(ParteQuePuedeEstimular).Name);
				}
				m_Pedido = new Pedido();
				m_Pedido.tipoDeRespuesta = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.timida;
				m_Pedido.reaccionHumana = ReaccionHumana.placer;
				m_Pedido.tipoDeEstimulo = result;
				m_Pedido.usaParteEstimulada = false;
				m_Pedido.estimulada = ParteDelCuerpoHumano.pecho;
				m_Pedido.estimulante = result2;
				m_Pedido.tag = null;
				m_Pedido.ignorarRedundancia = true;
				m_Pedido.ignorarContextoErrado = true;
				if (!Pedido.EsValido(m_Pedido))
				{
					Debug.LogError("verificar q sea valido");
				}
				DialogueSystemLocalization.LastUsedParameters.Divergencia divergencia = Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.divergencia;
				divergencia.tipoDeRespuesta = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.timida;
				divergencia.reaccionHumana = ReaccionHumana.placer;
				divergencia.tipoDeEstimulo = result;
				divergencia.usaParteEstimulada = false;
				divergencia.estimulada = ParteDelCuerpoHumano.pecho;
				divergencia.estimulante = result2;
				divergencia.tag = null;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void DivergenciaSumisaSetTargetInteractionConEstimulada(string tipoDeEstimuloString, string estimulanteString, string estimuladaString)
		{
			try
			{
				if (m_Pedido != null)
				{
					throw new InvalidOperationException("pedido anterior no fue finalizado");
				}
				if (!Enum.TryParse<TipoDeEstimulo>(tipoDeEstimuloString, out var result))
				{
					throw new InvalidOperationException(tipoDeEstimuloString + " is invalid enum if " + typeof(TipoDeEstimulo).Name);
				}
				if (!Enum.TryParse<ParteQuePuedeEstimular>(estimulanteString, out var result2))
				{
					throw new InvalidOperationException(estimulanteString + " is invalid enum if " + typeof(ParteQuePuedeEstimular).Name);
				}
				if (!Enum.TryParse<ParteDelCuerpoHumano>(estimuladaString, out var result3))
				{
					throw new InvalidOperationException(estimuladaString + " is invalid enum if " + typeof(ParteDelCuerpoHumano).Name);
				}
				m_Pedido = new Pedido();
				m_Pedido.tipoDeRespuesta = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.timida;
				m_Pedido.reaccionHumana = ReaccionHumana.placer;
				m_Pedido.tipoDeEstimulo = result;
				m_Pedido.usaParteEstimulada = true;
				m_Pedido.estimulada = result3;
				m_Pedido.estimulante = result2;
				m_Pedido.tag = null;
				m_Pedido.ignorarRedundancia = true;
				m_Pedido.ignorarContextoErrado = true;
				if (!Pedido.EsValido(m_Pedido))
				{
					Debug.LogError("verificar q sea valido");
				}
				DialogueSystemLocalization.LastUsedParameters.Divergencia divergencia = Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.divergencia;
				divergencia.tipoDeRespuesta = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.timida;
				divergencia.reaccionHumana = ReaccionHumana.placer;
				divergencia.tipoDeEstimulo = result;
				divergencia.usaParteEstimulada = true;
				divergencia.estimulada = result3;
				divergencia.estimulante = result2;
				divergencia.tag = null;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void DivergenciaAddEndDelegado(string ending, LuaFunc delegado, LuaTable args)
		{
			try
			{
				m_endDelegados.GetValueNotNull(ending).Add((delegado, args));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void DivergenciaEnd(string ending)
		{
			try
			{
				foreach (var (luaFunc, luaTable) in m_endDelegados[ending])
				{
					luaFunc((luaTable?.ListValues != null) ? luaTable.ListValues.ToArray() : new LuaValue[0]);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
			finally
			{
				m_Pedido = null;
				m_endDelegados?.Clear();
			}
		}

		public string AccionDadaDialogue()
		{
			try
			{
				if (m_Pedido == null)
				{
					throw new ArgumentNullException("m_Pedido", "m_Pedido null reference.");
				}
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(conversant, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia, m_ObtenerDialogosUtil, conversant, m_Pedido.tipoDeRespuesta, m_Pedido.reaccionHumana, DireccionDeEstimulo.dada, m_Pedido.tipoDeEstimulo, m_Pedido.usaParteEstimulada, m_Pedido.estimulada, m_Pedido.estimulante, m_Pedido.tag, m_Pedido.ignorarRedundancia, m_Pedido.ignorarContextoErrado, null);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string Accion3PersonaDadaDialogue()
		{
			try
			{
				if (m_Pedido == null)
				{
					throw new ArgumentNullException("m_Pedido", "m_Pedido null reference.");
				}
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(conversant, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia, m_ObtenerDialogosUtil, conversant, m_Pedido.tipoDeRespuesta, m_Pedido.reaccionHumana, DireccionDeEstimulo.dada, m_Pedido.tipoDeEstimulo, m_Pedido.usaParteEstimulada, m_Pedido.estimulada, m_Pedido.estimulante, m_Pedido.tag, m_Pedido.ignorarRedundancia, m_Pedido.ignorarContextoErrado, null);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string AccionPasadoDadaDialogue()
		{
			try
			{
				if (m_Pedido == null)
				{
					throw new ArgumentNullException("m_Pedido", "m_Pedido null reference.");
				}
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(conversant, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, m_ObtenerDialogosUtil, conversant, m_Pedido.tipoDeRespuesta, m_Pedido.reaccionHumana, DireccionDeEstimulo.dada, m_Pedido.tipoDeEstimulo, m_Pedido.usaParteEstimulada, m_Pedido.estimulada, m_Pedido.estimulante, m_Pedido.tag, m_Pedido.ignorarRedundancia, m_Pedido.ignorarContextoErrado, null);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string AccionPresenteDadaDialogue()
		{
			try
			{
				if (m_Pedido == null)
				{
					throw new ArgumentNullException("m_Pedido", "m_Pedido null reference.");
				}
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(conversant, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, m_ObtenerDialogosUtil, conversant, m_Pedido.tipoDeRespuesta, m_Pedido.reaccionHumana, DireccionDeEstimulo.dada, m_Pedido.tipoDeEstimulo, m_Pedido.usaParteEstimulada, m_Pedido.estimulada, m_Pedido.estimulante, m_Pedido.tag, m_Pedido.ignorarRedundancia, m_Pedido.ignorarContextoErrado, null);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string AccionRecibidaDialogue()
		{
			try
			{
				if (m_Pedido == null)
				{
					throw new ArgumentNullException("m_Pedido", "m_Pedido null reference.");
				}
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(conversant, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionConCosaPropia, m_ObtenerDialogosUtil, conversant, m_Pedido.tipoDeRespuesta, m_Pedido.reaccionHumana, DireccionDeEstimulo.recibida, m_Pedido.tipoDeEstimulo, m_Pedido.usaParteEstimulada, m_Pedido.estimulada, m_Pedido.estimulante, m_Pedido.tag, m_Pedido.ignorarRedundancia, m_Pedido.ignorarContextoErrado, null);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string Accion3PersonaRecibidaDialogue()
		{
			try
			{
				if (m_Pedido == null)
				{
					throw new ArgumentNullException("m_Pedido", "m_Pedido null reference.");
				}
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(conversant, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3Persona, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccion3PersonaConCosaPropia, m_ObtenerDialogosUtil, conversant, m_Pedido.tipoDeRespuesta, m_Pedido.reaccionHumana, DireccionDeEstimulo.recibida, m_Pedido.tipoDeEstimulo, m_Pedido.usaParteEstimulada, m_Pedido.estimulada, m_Pedido.estimulante, m_Pedido.tag, m_Pedido.ignorarRedundancia, m_Pedido.ignorarContextoErrado, null);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string AccionPasadoRecibidaDialogue()
		{
			try
			{
				if (m_Pedido == null)
				{
					throw new ArgumentNullException("m_Pedido", "m_Pedido null reference.");
				}
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(conversant, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasado, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPasadoConCosaPropia, m_ObtenerDialogosUtil, conversant, m_Pedido.tipoDeRespuesta, m_Pedido.reaccionHumana, DireccionDeEstimulo.recibida, m_Pedido.tipoDeEstimulo, m_Pedido.usaParteEstimulada, m_Pedido.estimulada, m_Pedido.estimulante, m_Pedido.tag, m_Pedido.ignorarRedundancia, m_Pedido.ignorarContextoErrado, null);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string AccionPresenteRecibidaDialogue()
		{
			try
			{
				if (m_Pedido == null)
				{
					throw new ArgumentNullException("m_Pedido", "m_Pedido null reference.");
				}
				Character conversant = RegistroDeFuncionesDeAI.GetConversant();
				return GeneradorDeDialogosGenericosDeInteracciones.ObtenerDialogoGeneric(conversant, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresente, Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.dialogosAccionPresenteConCosaPropia, m_ObtenerDialogosUtil, conversant, m_Pedido.tipoDeRespuesta, m_Pedido.reaccionHumana, DireccionDeEstimulo.recibida, m_Pedido.tipoDeEstimulo, m_Pedido.usaParteEstimulada, m_Pedido.estimulada, m_Pedido.estimulante, m_Pedido.tag, m_Pedido.ignorarRedundancia, m_Pedido.ignorarContextoErrado, null);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}
	}
}
