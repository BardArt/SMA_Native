using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.CharacterMemoria;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Sobornaje.DialogueSystem.Funciones
{
	public class RegistroDeFuncionesDeSobornos : CustomMonobehaviour
	{
		public const float downPaymentAmount = 50f;

		private const float maxValorAnal = 5000f;

		private const float minValorAnal = 500f;

		private const float maxValorVaginal = 2500f;

		private const float minValorVaginal = 250f;

		private const float maxValorOral = 1250f;

		private const float minValorOral = 125f;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("ObtenerDownPaymentAmount", this, GetType().GetMethod("ObtenerDownPaymentAmount"));
			Lua.RegisterFunction("ActorTieneCantidadDeDinero", this, GetType().GetMethod("ActorTieneCantidadDeDinero"));
			Lua.RegisterFunction("DescontarDineroAActor", this, GetType().GetMethod("DescontarDineroAActor"));
			Lua.RegisterFunction("RegistrarHablaronSobreDownPayment", this, GetType().GetMethod("RegistrarHablaronSobreDownPayment"));
			Lua.RegisterFunction("RegistrarConversanteRecibioDownPayment", this, GetType().GetMethod("RegistrarConversanteRecibioDownPayment"));
			Lua.RegisterFunction("EsConversanteSobornable0", this, GetType().GetMethod("EsConversanteSobornable0"));
			Lua.RegisterFunction("EsConversanteSobornable1", this, GetType().GetMethod("EsConversanteSobornable1"));
			Lua.RegisterFunction("RegistrarConversanteAceptoSerSobornable1", this, GetType().GetMethod("RegistrarConversanteAceptoSerSobornable1"));
			Lua.RegisterFunction("RegistrarConversantePreguntadoSobornable1", this, GetType().GetMethod("RegistrarConversantePreguntadoSobornable1"));
			Lua.RegisterFunction("ConversanteAceptaSobornoExplicito", this, GetType().GetMethod("ConversanteAceptaSobornoExplicito"));
			Lua.RegisterFunction("ConversanteAceptaSobornoEspecial", this, GetType().GetMethod("ConversanteAceptaSobornoEspecial"));
			Lua.RegisterFunction("ConversanteAnalEsConsentido", this, GetType().GetMethod("ConversanteAnalEsConsentido"));
			Lua.RegisterFunction("CantidadNecesariaParaConversanteAnal", this, GetType().GetMethod("CantidadNecesariaParaConversanteAnal"));
			Lua.RegisterFunction("LeerCantidadFijadaPorConversanteSobornoAnal", this, GetType().GetMethod("LeerCantidadFijadaPorConversanteSobornoAnal"));
			Lua.RegisterFunction("LeerConversanteFuePreguntadaPorSobornoAnal", this, GetType().GetMethod("LeerConversanteFuePreguntadaPorSobornoAnal"));
			Lua.RegisterFunction("RegistrarConversanteFuePreguntadaPorSobornoAnal", this, GetType().GetMethod("RegistrarConversanteFuePreguntadaPorSobornoAnal"));
			Lua.RegisterFunction("RegistrarConversanteFueOfrecidaAnal", this, GetType().GetMethod("RegistrarConversanteFueOfrecidaAnal"));
			Lua.RegisterFunction("RegistrarConversanteFijoPrecioAnal", this, GetType().GetMethod("RegistrarConversanteFijoPrecioAnal"));
			Lua.RegisterFunction("ConversanteAceptoSobornoAnal", this, GetType().GetMethod("ConversanteAceptoSobornoAnal"));
			Lua.RegisterFunction("ConversanteVaginalEsConsentido", this, GetType().GetMethod("ConversanteVaginalEsConsentido"));
			Lua.RegisterFunction("CantidadNecesariaParaConversanteVaginal", this, GetType().GetMethod("CantidadNecesariaParaConversanteVaginal"));
			Lua.RegisterFunction("LeerCantidadFijadaPorConversanteSobornoVaginal", this, GetType().GetMethod("LeerCantidadFijadaPorConversanteSobornoVaginal"));
			Lua.RegisterFunction("LeerConversanteFuePreguntadaPorSobornoVaginal", this, GetType().GetMethod("LeerConversanteFuePreguntadaPorSobornoVaginal"));
			Lua.RegisterFunction("RegistrarConversanteFuePreguntadaPorSobornoVaginal", this, GetType().GetMethod("RegistrarConversanteFuePreguntadaPorSobornoVaginal"));
			Lua.RegisterFunction("RegistrarConversanteFueOfrecidaVaginal", this, GetType().GetMethod("RegistrarConversanteFueOfrecidaVaginal"));
			Lua.RegisterFunction("RegistrarConversanteFijoPrecioVaginal", this, GetType().GetMethod("RegistrarConversanteFijoPrecioVaginal"));
			Lua.RegisterFunction("ConversanteAceptoSobornoVaginal", this, GetType().GetMethod("ConversanteAceptoSobornoVaginal"));
			Lua.RegisterFunction("ConversanteOralEsConsentido", this, GetType().GetMethod("ConversanteOralEsConsentido"));
			Lua.RegisterFunction("CantidadNecesariaParaConversanteOral", this, GetType().GetMethod("CantidadNecesariaParaConversanteOral"));
			Lua.RegisterFunction("LeerCantidadFijadaPorConversanteSobornoOral", this, GetType().GetMethod("LeerCantidadFijadaPorConversanteSobornoOral"));
			Lua.RegisterFunction("LeerConversanteFuePreguntadaPorSobornoOral", this, GetType().GetMethod("LeerConversanteFuePreguntadaPorSobornoOral"));
			Lua.RegisterFunction("RegistrarConversanteFuePreguntadaPorSobornoOral", this, GetType().GetMethod("RegistrarConversanteFuePreguntadaPorSobornoOral"));
			Lua.RegisterFunction("RegistrarConversanteFueOfrecidaOral", this, GetType().GetMethod("RegistrarConversanteFueOfrecidaOral"));
			Lua.RegisterFunction("RegistrarConversanteFijoPrecioOral", this, GetType().GetMethod("RegistrarConversanteFijoPrecioOral"));
			Lua.RegisterFunction("ConversanteAceptoSobornoOral", this, GetType().GetMethod("ConversanteAceptoSobornoOral"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("ObtenerDownPaymentAmount");
			Lua.UnregisterFunction("ActorTieneCantidadDeDinero");
			Lua.UnregisterFunction("DescontarDineroAActor");
			Lua.UnregisterFunction("RegistrarHablaronSobreDownPayment");
			Lua.UnregisterFunction("RegistrarConversanteRecibioDownPayment");
			Lua.UnregisterFunction("EsConversanteSobornable0");
			Lua.UnregisterFunction("EsConversanteSobornable1");
			Lua.UnregisterFunction("RegistrarConversanteAceptoSerSobornable1");
			Lua.UnregisterFunction("RegistrarConversantePreguntadoSobornable1");
			Lua.UnregisterFunction("ConversanteAceptaSobornoExplicito");
			Lua.UnregisterFunction("ConversanteAceptaSobornoEspecial");
			Lua.UnregisterFunction("ConversanteAnalEsConsentido");
			Lua.UnregisterFunction("CantidadNecesariaParaConversanteAnal");
			Lua.UnregisterFunction("LeerCantidadFijadaPorConversanteSobornoAnal");
			Lua.UnregisterFunction("LeerConversanteFuePreguntadaPorSobornoAnal");
			Lua.UnregisterFunction("RegistrarConversanteFuePreguntadaPorSobornoAnal");
			Lua.UnregisterFunction("RegistrarConversanteFueOfrecidaAnal");
			Lua.UnregisterFunction("RegistrarConversanteFijoPrecioAnal");
			Lua.UnregisterFunction("ConversanteAceptoSobornoAnal");
			Lua.UnregisterFunction("ConversanteVaginalEsConsentido");
			Lua.UnregisterFunction("CantidadNecesariaParaConversanteVaginal");
			Lua.UnregisterFunction("LeerCantidadFijadaPorConversanteSobornoVaginal");
			Lua.UnregisterFunction("LeerConversanteFuePreguntadaPorSobornoVaginal");
			Lua.UnregisterFunction("RegistrarConversanteFuePreguntadaPorSobornoVaginal");
			Lua.UnregisterFunction("RegistrarConversanteFueOfrecidaVaginal");
			Lua.UnregisterFunction("RegistrarConversanteFijoPrecioVaginal");
			Lua.UnregisterFunction("ConversanteAceptoSobornoVaginal");
			Lua.UnregisterFunction("ConversanteOralEsConsentido");
			Lua.UnregisterFunction("CantidadNecesariaParaConversanteOral");
			Lua.UnregisterFunction("LeerCantidadFijadaPorConversanteSobornoOral");
			Lua.UnregisterFunction("LeerConversanteFuePreguntadaPorSobornoOral");
			Lua.UnregisterFunction("RegistrarConversanteFuePreguntadaPorSobornoOral");
			Lua.UnregisterFunction("RegistrarConversanteFueOfrecidaOral");
			Lua.UnregisterFunction("RegistrarConversanteFijoPrecioOral");
			Lua.UnregisterFunction("ConversanteAceptoSobornoOral");
		}

		public static CharacterWallet GetActorWallet()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ActorID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<CharacterWallet>();
		}

		private static Character GetConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
		}

		public float ObtenerDownPaymentAmount()
		{
			try
			{
				return 50f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 5000f;
			}
		}

		public bool ActorTieneCantidadDeDinero(float cantidad)
		{
			try
			{
				return (GetActorWallet()?.Current("fiat") ?? 0f) >= cantidad;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void DescontarDineroAActor(float cantidad)
		{
			try
			{
				GetActorWallet()?.Change("fiat", 0f - cantidad, GetConversant()?.nombreCompleto);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarHablaronSobreDownPayment()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "DownPaymentTalked", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarConversanteRecibioDownPayment()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "DownPaymentPaid", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool EsConversanteSobornable0()
		{
			try
			{
				Personalidad personalidad = RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic();
				float weigthDeScore = personalidad.GetTraitScore(TraitHumano.gustoPorTratoDeClientes).GetWeigthDeScore();
				float weigthDeScore2 = personalidad.GetTraitScore(TraitHumano.gustoPorTratoEspecialDeClientes).GetWeigthDeScore();
				float weigthDeScore3 = personalidad.GetTraitScore(TraitHumano.gustoPorTratoExplicitoDeClientes).GetWeigthDeScore();
				float weigthDeScore4 = personalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
				float weigthDeScore5 = personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore();
				return (weigthDeScore + weigthDeScore2 + weigthDeScore3 + weigthDeScore4 + weigthDeScore5) / 5f >= 0.5f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsConversanteSobornable1()
		{
			try
			{
				Personalidad personalidad = RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic();
				float weigthDeScore = personalidad.GetTraitScore(TraitHumano.gustoPorTratoEspecialDeClientes).GetWeigthDeScore();
				float weigthDeScore2 = personalidad.GetTraitScore(TraitHumano.gustoPorTratoExplicitoDeClientes).GetWeigthDeScore();
				return weigthDeScore >= 0.5f || weigthDeScore2 >= 0.5f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegistrarConversantePreguntadoSobornable1()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "BribableAsked", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarConversanteAceptoSerSobornable1()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "BribableAny", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool ConversanteAceptaSobornoExplicito()
		{
			try
			{
				return RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic().GetTraitScore(TraitHumano.gustoPorTratoExplicitoDeClientes).GetWeigthDeScore() >= 0.5f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversanteAceptaSobornoEspecial()
		{
			try
			{
				if (ConversanteAceptaSobornoExplicito())
				{
					return true;
				}
				return RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic().GetTraitScore(TraitHumano.gustoPorTratoEspecialDeClientes).GetWeigthDeScore() >= 0.5f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversanteAnalEsConsentido()
		{
			try
			{
				float offsetMod;
				float necesario;
				return RegistroDeFuncionesDeAI.ObtenerConsentNecesarioDeConversante().EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, out offsetMod, out necesario);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public float CantidadNecesariaParaConversanteAnal()
		{
			try
			{
				Personalidad personalidad = RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic();
				RegistroDeFuncionesDeAI.ObtenerConsentNecesarioDeConversante().EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, out var offsetMod, out var _);
				if (offsetMod >= 1f)
				{
					return 500f;
				}
				float num = Mathf.Lerp(5000f, 500f, offsetMod.InPow(2f));
				float weigthDeScore = personalidad.GetTraitScore(TraitHumano.gustoPorTratoExplicitoDeClientes).GetWeigthDeScore();
				float weigthDeScore2 = personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore();
				float t = 1f - personalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
				num = Mathf.Lerp(num, num * 0.666f, weigthDeScore);
				num = Mathf.Lerp(num * 0.666f, num, weigthDeScore2);
				num = Mathf.Lerp(num * 0.666f, num, t);
				num = Mathf.Clamp(num, 500f, 5000f);
				return Mathf.Ceil(num);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 5000f;
			}
		}

		public float LeerCantidadFijadaPorConversanteSobornoAnal()
		{
			try
			{
				return MemoriaDeCharacterBase.LeerDeepFloat(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "AnalBribeCost", 5000f);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 5000f;
			}
		}

		public bool LeerConversanteFuePreguntadaPorSobornoAnal()
		{
			try
			{
				return MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "AnalBribeAsked", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegistrarConversanteFuePreguntadaPorSobornoAnal()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "AnalBribeAsked", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarConversanteFueOfrecidaAnal(float cantidadOfrecida)
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "AnalBribeOffer", cantidadOfrecida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarConversanteFijoPrecioAnal(float cantidadFijada)
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "AnalBribeCost", cantidadFijada);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void ConversanteAceptoSobornoAnal()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "AnalBribed", data: true);
				float asFloat = DialogueLua.GetVariable("CANTIDAD_DE_PAGO").AsFloat;
				if (asFloat > 0f)
				{
					DescontarDineroAActor(asFloat);
				}
				IReadOnlyCollection<ConsensualTree.Data> readOnlyCollection = RegistroDeFuncionesDeAI.ObtenerConsentForzadoDeConversante().CorruptEstimulo(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, null);
				DesHielo desHielo = RegistroDeFuncionesDeAI.DesHieloDeConversantStatic();
				foreach (ConsensualTree.Data item in readOnlyCollection)
				{
					desHielo.SetTo(100f, item.tipoDeEstimulo, item.parteEstimulada, item.direccion, item.parteEstimulante);
				}
				Deseos deseos = RegistroDeFuncionesDeAI.ObtenerDeseosDeConversante();
				if (deseos.valores.traseroPercentage < 0f)
				{
					deseos.AumentarDeseoNalgas(0f - deseos.valores.traseroPercentage, modificar: false, 1f);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool ConversanteVaginalEsConsentido()
		{
			try
			{
				float offsetMod;
				float necesario;
				return RegistroDeFuncionesDeAI.ObtenerConsentNecesarioDeConversante().EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, out offsetMod, out necesario);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public float CantidadNecesariaParaConversanteVaginal()
		{
			try
			{
				Personalidad personalidad = RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic();
				RegistroDeFuncionesDeAI.ObtenerConsentNecesarioDeConversante().EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, out var offsetMod, out var _);
				if (offsetMod >= 1f)
				{
					return 250f;
				}
				float num = Mathf.Lerp(2500f, 250f, offsetMod.InPow(2f));
				float weigthDeScore = personalidad.GetTraitScore(TraitHumano.gustoPorTratoExplicitoDeClientes).GetWeigthDeScore();
				float weigthDeScore2 = personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore();
				float t = 1f - personalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
				num = Mathf.Lerp(num, num * 0.666f, weigthDeScore);
				num = Mathf.Lerp(num * 0.666f, num, weigthDeScore2);
				num = Mathf.Lerp(num * 0.666f, num, t);
				num = Mathf.Clamp(num, 250f, 2500f);
				return Mathf.Ceil(num);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 2500f;
			}
		}

		public float LeerCantidadFijadaPorConversanteSobornoVaginal()
		{
			try
			{
				return MemoriaDeCharacterBase.LeerDeepFloat(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "VaginalBribeCost", 2500f);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 2500f;
			}
		}

		public bool LeerConversanteFuePreguntadaPorSobornoVaginal()
		{
			try
			{
				return MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "VaginalBribeAsked", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegistrarConversanteFuePreguntadaPorSobornoVaginal()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "VaginalBribeAsked", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarConversanteFueOfrecidaVaginal(float cantidadOfrecida)
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "VaginalBribeOffer", cantidadOfrecida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarConversanteFijoPrecioVaginal(float cantidadFijada)
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "VaginalBribeCost", cantidadFijada);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void ConversanteAceptoSobornoVaginal()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "VaginalBribed", data: true);
				float asFloat = DialogueLua.GetVariable("CANTIDAD_DE_PAGO").AsFloat;
				if (asFloat > 0f)
				{
					DescontarDineroAActor(asFloat);
				}
				IReadOnlyCollection<ConsensualTree.Data> readOnlyCollection = RegistroDeFuncionesDeAI.ObtenerConsentForzadoDeConversante().CorruptEstimulo(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, null);
				DesHielo desHielo = RegistroDeFuncionesDeAI.DesHieloDeConversantStatic();
				foreach (ConsensualTree.Data item in readOnlyCollection)
				{
					desHielo.SetTo(100f, item.tipoDeEstimulo, item.parteEstimulada, item.direccion, item.parteEstimulante);
				}
				Deseos deseos = RegistroDeFuncionesDeAI.ObtenerDeseosDeConversante();
				if (deseos.valores.entrepiernaPercentage < 0f)
				{
					deseos.AumentarDeseoEntrepierna(0f - deseos.valores.entrepiernaPercentage, modificar: false, 1f);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool ConversanteOralEsConsentido()
		{
			try
			{
				float offsetMod;
				float necesario;
				return RegistroDeFuncionesDeAI.ObtenerConsentNecesarioDeConversante().EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, out offsetMod, out necesario);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public float CantidadNecesariaParaConversanteOral()
		{
			try
			{
				Personalidad personalidad = RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic();
				RegistroDeFuncionesDeAI.ObtenerConsentNecesarioDeConversante().EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, out var offsetMod, out var _);
				if (offsetMod >= 1f)
				{
					return 125f;
				}
				float num = Mathf.Lerp(1250f, 125f, offsetMod.InPow(2f));
				float weigthDeScore = personalidad.GetTraitScore(TraitHumano.gustoPorTratoEspecialDeClientes).GetWeigthDeScore();
				float weigthDeScore2 = personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore();
				float t = 1f - personalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
				num = Mathf.Lerp(num, num * 0.666f, weigthDeScore);
				num = Mathf.Lerp(num * 0.666f, num, weigthDeScore2);
				num = Mathf.Lerp(num * 0.666f, num, t);
				num = Mathf.Clamp(num, 125f, 1250f);
				return Mathf.Ceil(num);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 1250f;
			}
		}

		public float LeerCantidadFijadaPorConversanteSobornoOral()
		{
			try
			{
				return MemoriaDeCharacterBase.LeerDeepFloat(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "OralBribeCost", 1250f);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 1250f;
			}
		}

		public bool LeerConversanteFuePreguntadaPorSobornoOral()
		{
			try
			{
				return MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "OralBribeAsked", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegistrarConversanteFuePreguntadaPorSobornoOral()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "OralBribeAsked", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarConversanteFueOfrecidaOral(float cantidadOfrecida)
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "OralBribeOffer", cantidadOfrecida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarConversanteFijoPrecioOral(float cantidadFijada)
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "OralBribeCost", cantidadFijada);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void ConversanteAceptoSobornoOral()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "OralBribed", data: true);
				float asFloat = DialogueLua.GetVariable("CANTIDAD_DE_PAGO").AsFloat;
				if (asFloat > 0f)
				{
					DescontarDineroAActor(asFloat);
				}
				IReadOnlyCollection<ConsensualTree.Data> readOnlyCollection = RegistroDeFuncionesDeAI.ObtenerConsentForzadoDeConversante().CorruptEstimulo(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, null);
				DesHielo desHielo = RegistroDeFuncionesDeAI.DesHieloDeConversantStatic();
				foreach (ConsensualTree.Data item in readOnlyCollection)
				{
					desHielo.SetTo(100f, item.tipoDeEstimulo, item.parteEstimulada, item.direccion, item.parteEstimulante);
				}
				Deseos deseos = RegistroDeFuncionesDeAI.ObtenerDeseosDeConversante();
				if (deseos.valores.labiosPercentage < 0f)
				{
					deseos.AumentarDeseoLabios(0f - deseos.valores.labiosPercentage, modificar: false, 1f);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}
	}
}
