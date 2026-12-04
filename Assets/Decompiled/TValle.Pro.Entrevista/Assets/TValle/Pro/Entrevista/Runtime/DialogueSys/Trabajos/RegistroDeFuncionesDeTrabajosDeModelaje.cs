using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.Memory;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.CharacterMemoria;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Trabajos
{
	public class RegistroDeFuncionesDeTrabajosDeModelaje : CustomMonobehaviour
	{
		public interface ISpaListiner
		{
			void AceptoMassageEnParte(ParteDelCuerpoHumano parte, RegistroDeFuncionesDeTrabajosDeModelaje sender);

			void AceptoHappyEnding(RegistroDeFuncionesDeTrabajosDeModelaje sender);

			void AceptoGetOnTopEnding(float aceptacionOral, float aceptacionVaginal, float aceptacionAnal, RegistroDeFuncionesDeTrabajosDeModelaje sender);
		}

		public interface ISPListiner
		{
			void SeleccionoExamen(int examenID, RegistroDeFuncionesDeTrabajosDeModelaje sender);

			void EnvioACamilla(RegistroDeFuncionesDeTrabajosDeModelaje sender);

			void SeleccionoEspionaje(bool quiereEspiar, RegistroDeFuncionesDeTrabajosDeModelaje sender);

			void HizoDiagnostico(SPDiagnostico diagnostico, string ComoCondicionMedicaID, SPDiagnosticoRecetaModo recetaModo, SPDiagnosticoReceta recetas, RegistroDeFuncionesDeTrabajosDeModelaje sender);
		}

		[Flags]
		public enum SPDiagnosticoRecetaModo
		{
			None = 0,
			oral = 1,
			inyectable = 2
		}

		[Flags]
		public enum SPDiagnosticoReceta
		{
			None = 0,
			sexHormones = 1,
			stressVitamines = 2,
			estrogenos = 4,
			hormonaCrecimiento = 8,
			quemadorasDeGrasa = 0x10,
			aumentadorDeApetito = 0x20,
			Analgesic = 0x40,
			AntiInflammatory = 0x80,
			Antibiotic = 0x100,
			Laxative = 0x200,
			Antispasmodic = 0x400,
			Antipyretic = 0x800,
			Diuretic = 0x1000,
			Vasoconstrictor = 0x2000
		}

		public enum SPDiagnostico
		{
			sana,
			inconcluso,
			condicion
		}

		private HashSet<ISpaListiner> m_SpaListiners = new HashSet<ISpaListiner>();

		public const string SelectedBodyPartVarName = "SELECTED_BODYPART";

		private HashSet<ISPListiner> m_SPListiners = new HashSet<ISPListiner>();

		private const string MedicinasSelectedName = "SP.MedicinasSelected";

		private const string CondicionSelectedName = "SP.CondicionSelected";

		public const int maxCantidadDeMedicidas = 3;

		public static string currentSelectedBodyPart => DialogueLua.GetVariable("SELECTED_BODYPART").AsString;

		static RegistroDeFuncionesDeTrabajosDeModelaje()
		{
			LuaAutoRegisterAttribute.Load(MethodBase.GetCurrentMethod().DeclaringType);
		}

		public void AddListiner(ISpaListiner listiner)
		{
			m_SpaListiners.Add(listiner);
		}

		public void RemoveListiner(ISpaListiner listiner)
		{
			m_SpaListiners.Remove(listiner);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			LuaAutoRegisterAttribute.Register(this);
			Lua.RegisterFunction("TrabajosDeModelajeTesting", this, GetType().GetMethod("TrabajosDeModelajeTesting"));
			Lua.RegisterFunction("ConversantConoceEmpleador", this, GetType().GetMethod("ConversantConoceEmpleador"));
			Lua.RegisterFunction("ConversantConoceCliente", this, GetType().GetMethod("ConversantConoceCliente"));
			Lua.RegisterFunction("ConversantConoceEmpleadorComoEmpleador", this, GetType().GetMethod("ConversantConoceEmpleadorComoEmpleador"));
			Lua.RegisterFunction("ConversantConocioOtroEmpleador", this, GetType().GetMethod("ConversantConocioOtroEmpleador"));
			Lua.RegisterFunction("RegistrarActorComoCurrentClientEnConversant", this, GetType().GetMethod("RegistrarActorComoCurrentClientEnConversant"));
			Lua.RegisterFunction("RegistrarActorComoCurrentEmpleadorEnConversant", this, GetType().GetMethod("RegistrarActorComoCurrentEmpleadorEnConversant"));
			Lua.RegisterFunction("FirstTimeDeConversant", this, GetType().GetMethod("FirstTimeDeConversant"));
			Lua.RegisterFunction("CantidadSesionesLaboralesDeConversant", this, GetType().GetMethod("CantidadSesionesLaboralesDeConversant"));
			Lua.RegisterFunction("RegistrarSesionesLaboralEnConversant", this, GetType().GetMethod("RegistrarSesionesLaboralEnConversant"));
			Lua.RegisterFunction("TerminarJobSelf", this, GetType().GetMethod("TerminarJobSelf"));
			Lua.RegisterFunction("TerminarJobUser", this, GetType().GetMethod("TerminarJobUser"));
			Lua.RegisterFunction("SelectBodyPart", this, GetType().GetMethod("SelectBodyPart"));
			Lua.RegisterFunction("GetSelectedBodyPart", this, GetType().GetMethod("GetSelectedBodyPart"));
			Lua.RegisterFunction("AceptacionSexualSegunDeseosMaxParaHandJob", this, GetType().GetMethod("AceptacionSexualSegunDeseosMaxParaHandJob"));
			Lua.RegisterFunction("AceptacionTeasingSegunDeseosMax", this, GetType().GetMethod("AceptacionTeasingSegunDeseosMax"));
			Lua.RegisterFunction("GenerarAgreementDeTratoExplicitoOral", this, GetType().GetMethod("GenerarAgreementDeTratoExplicitoOral"));
			Lua.RegisterFunction("GenerarAgreementDeTratoExplicitoAnal", this, GetType().GetMethod("GenerarAgreementDeTratoExplicitoAnal"));
			Lua.RegisterFunction("GenerarAgreementDeTratoExplicitoVag", this, GetType().GetMethod("GenerarAgreementDeTratoExplicitoVag"));
			Lua.RegisterFunction("GenerarAgreementDeTratoMassage", this, GetType().GetMethod("GenerarAgreementDeTratoMassage"));
			Lua.RegisterFunction("BorrarAgreementDeTrato", this, GetType().GetMethod("BorrarAgreementDeTrato"));
			Lua.RegisterFunction("AceptacionSexualAnalSegunDeseosMax", this, GetType().GetMethod("AceptacionSexualAnalSegunDeseosMax"));
			Lua.RegisterFunction("AceptacionSexualVaginalSegunDeseosMax", this, GetType().GetMethod("AceptacionSexualVaginalSegunDeseosMax"));
			Lua.RegisterFunction("AceptacionSexualOralSegunDeseosMax", this, GetType().GetMethod("AceptacionSexualOralSegunDeseosMax"));
			Lua.RegisterFunction("RegistrarAceptoSpaMassageEn", this, GetType().GetMethod("RegistrarAceptoSpaMassageEn"));
			Lua.RegisterFunction("RegistrarAceptoSpaHappyEnding", this, GetType().GetMethod("RegistrarAceptoSpaHappyEnding"));
			Lua.RegisterFunction("RegistrarAceptoSpaGetOnTopEnding", this, GetType().GetMethod("RegistrarAceptoSpaGetOnTopEnding"));
			Lua.RegisterFunction("HasHandjobInteraction", this, GetType().GetMethod("HasHandjobInteraction"));
			Lua.RegisterFunction("HandjobConsentido", this, GetType().GetMethod("HandjobConsentido"));
			Lua.RegisterFunction("IncreaseHandjobSpeed", this, GetType().GetMethod("IncreaseHandjobSpeed"));
			Lua.RegisterFunction("DecreaseHandjobSpeed", this, GetType().GetMethod("DecreaseHandjobSpeed"));
			Lua.RegisterFunction("StartHandjob", this, GetType().GetMethod("StartHandjob"));
			Lua.RegisterFunction("StopHandjob", this, GetType().GetMethod("StopHandjob"));
			Lua.RegisterFunction("MainPlayerDickIsOut", this, GetType().GetMethod("MainPlayerDickIsOut"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			LuaAutoRegisterAttribute.Unregister(this);
			Lua.UnregisterFunction("TrabajosDeModelajeTesting");
			Lua.UnregisterFunction("ConversantConoceEmpleador");
			Lua.UnregisterFunction("ConversantConoceCliente");
			Lua.UnregisterFunction("ConversantConoceEmpleadorComoEmpleador");
			Lua.UnregisterFunction("ConversantConocioOtroEmpleador");
			Lua.UnregisterFunction("RegistrarActorComoCurrentClientEnConversant");
			Lua.UnregisterFunction("RegistrarActorComoCurrentEmpleadorEnConversant");
			Lua.UnregisterFunction("FirstTimeDeConversant");
			Lua.UnregisterFunction("CantidadSesionesLaboralesDeConversant");
			Lua.UnregisterFunction("RegistrarSesionesLaboralEnConversant");
			Lua.UnregisterFunction("TerminarJobSelf");
			Lua.UnregisterFunction("TerminarJobUser");
			Lua.UnregisterFunction("SelectBodyPart");
			Lua.UnregisterFunction("GetSelectedBodyPart");
			Lua.UnregisterFunction("AceptacionSexualSegunDeseosMaxParaHandJob");
			Lua.UnregisterFunction("AceptacionTeasingSegunDeseosMax");
			Lua.UnregisterFunction("GenerarAgreementDeTratoExplicitoOral");
			Lua.UnregisterFunction("GenerarAgreementDeTratoExplicitoVag");
			Lua.UnregisterFunction("GenerarAgreementDeTratoExplicitoAnal");
			Lua.UnregisterFunction("GenerarAgreementDeTratoMassage");
			Lua.UnregisterFunction("BorrarAgreementDeTrato");
			Lua.UnregisterFunction("AceptacionSexualAnalSegunDeseosMax");
			Lua.UnregisterFunction("AceptacionSexualVaginalSegunDeseosMax");
			Lua.UnregisterFunction("AceptacionSexualOralSegunDeseosMax");
			Lua.UnregisterFunction("RegistrarAceptoSpaMassageEn");
			Lua.UnregisterFunction("RegistrarAceptoSpaHappyEnding");
			Lua.UnregisterFunction("RegistrarAceptoSpaGetOnTopEnding");
			Lua.UnregisterFunction("HasHandjobInteraction");
			Lua.UnregisterFunction("HandjobConsentido");
			Lua.UnregisterFunction("IncreaseHandjobSpeed");
			Lua.UnregisterFunction("DecreaseHandjobSpeed");
			Lua.UnregisterFunction("StartHandjob");
			Lua.UnregisterFunction("StopHandjob");
			Lua.UnregisterFunction("MainPlayerDickIsOut");
		}

		public static IContextMemory GetConversantMemoriaEnContextoDeTrabajo()
		{
			return GetMemoriaDeCharacterEnContextoDeTrabajo(DialogueLua.GetVariable("ConversantID").AsString);
		}

		public static IContextMemory GetMemoriaDeCharacterEnContextoDeTrabajo(string idCharacter)
		{
			SceneCharacter character = ObtenerSceneCharacter(idCharacter);
			ISMAJob current = AsyncSingleton<JobsManager>.instance.current;
			return AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(current, character);
		}

		public static IContextMemory GetMemoriaDeDeTrabajo()
		{
			ISMAJob current = AsyncSingleton<JobsManager>.instance.current;
			return AsyncSingleton<JobsManager>.instance.GetMemory(current);
		}

		public static SceneCharacter ObtenerSceneCharacter(string idCharacter)
		{
			Guid id = Guid.Parse(idCharacter);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponent<SceneCharacter>();
		}

		public static Deseos ObtenerDesesoDeNonPlayer()
		{
			return AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter?.GetComponentInChildren<Deseos>();
		}

		public static Personalidad ObtenePersonalidadDeNonPlayer()
		{
			return AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter?.GetComponentInChildren<Personalidad>();
		}

		public void TrabajosDeModelajeTesting()
		{
		}

		public bool HasHandjobInteraction()
		{
			try
			{
				return Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>().Obtener("tvalle.inter.HandJobInMaleR".GetHashCode())?.instancia != null;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool MainPlayerDickIsOut()
		{
			try
			{
				Penis componentEnRoot = Singleton<ActividadesManager>.instance.current.mainPlayerCharacter.GetComponentEnRoot<Penis>();
				return !componentEnRoot.hidden && !componentEnRoot.wasBlocked;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool HandjobConsentido()
		{
			try
			{
				float offsetMod;
				float necesario;
				return Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<ConsentNecesario>().EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.manos, ParteQuePuedeEstimular.pene, out offsetMod, out necesario);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void IncreaseHandjobSpeed()
		{
			try
			{
				HandJobController.Orden orden = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<HandJobController>().currentStado.FirstOrDefaultEjecutandose();
				if (orden != null)
				{
					orden.velocidad = Mathf.Clamp(orden.velocidad * 1.2f, 0.25f, 5f);
					orden.slowDownVelocity = orden.velocidad / 60f;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void DecreaseHandjobSpeed()
		{
			try
			{
				HandJobController.Orden orden = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<HandJobController>().currentStado.FirstOrDefaultEjecutandose();
				if (orden != null)
				{
					orden.velocidad = Mathf.Clamp(orden.velocidad / 1.2f, 0.25f, 5f);
					orden.slowDownVelocity = orden.velocidad / 60f;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void StartHandjob()
		{
			try
			{
				HandJobController componentEnRoot = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<HandJobController>();
				float num = 0.5f;
				componentEnRoot.DoToConApoyoAutomatico(slowDownVelocity: num / 60f, todo: Singleton<ActividadesManager>.instance.current.mainPlayerCharacter.GetComponent<MaleChar>(), handJobSide: Side.R, velocidad: num, duracion: -1f, prioridad: 0, priConfig: ControllerPrioridadConfig.interrumpir);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void StopHandjob()
		{
			try
			{
				Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<HandJobController>()?.DetenerOrdenes();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private void GenerarAgreementBuffes(BuffDeCharacter m_BuffDeCharacter, out BuffMap favMap, out BuffOnMinFavorabilityValueArg favArgument, out BuffMap desMap, out BuffOnDeshieloDeEstimuloEnPartesArg desArgument, out BuffMap painMap, out BuffOnEmotionGainOfInteractionArg painArgument, out BuffMap painIncreaseMap, out BuffOnEmotionIntervalIncreaseOfInteractionArg painIncreaseArgument, out BuffMap pleasureMap, out BuffOnEmotionGainOfInteractionArg pleasureArgument, out BuffMap pleasureExpandMap, out BuffOnEmotionIntervalExpandOfInteractionArg pleasureExpandArgument)
		{
			string text = BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityByJobAgreement", string.Empty);
			m_BuffDeCharacter.eventos.Remove(text);
			favMap = Singleton<BuffManager>.instance.GetMap(text);
			if (favMap == null)
			{
				Debug.LogException(new ArgumentNullException("favMap", "favMap null reference."));
			}
			Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(favMap.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnMinFavorabilityValueArg>(efecto.argumentoID, out favArgument))
			{
				Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
			favArgument.contexto = ConsentNecesario.Contexto.acuerdo;
			string text2 = BuffMap.GenerateBuffID("Tvalle.Buff.DeshieloByJobAgreement", string.Empty);
			m_BuffDeCharacter.eventos.Remove(text2);
			desMap = Singleton<BuffManager>.instance.GetMap(text2);
			if (desMap == null)
			{
				Debug.LogException(new ArgumentNullException("desMap", "desMap null reference."));
			}
			Efecto efecto2 = Singleton<EfectosManager>.instance.GetEfecto(desMap.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnDeshieloDeEstimuloEnPartesArg>(efecto2.argumentoID, out desArgument))
			{
				Debug.LogError("arg id :" + efecto2.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
			BuffAndDebuffGeneratorHelper.GenerarAgreementBuffes<BuffOnEmotionGainOfInteractionArg>(m_BuffDeCharacter, "Tvalle.Buff.PainResistanceByJobAgreement", out painMap, out painArgument);
			BuffAndDebuffGeneratorHelper.GenerarAgreementBuffes<BuffOnEmotionIntervalIncreaseOfInteractionArg>(m_BuffDeCharacter, "Tvalle.Buff.PainIntervalIncreaseByJobAgreement", out painIncreaseMap, out painIncreaseArgument);
			BuffAndDebuffGeneratorHelper.GenerarAgreementBuffes<BuffOnEmotionGainOfInteractionArg>(m_BuffDeCharacter, "Tvalle.Buff.PleasureResistanceByJobAgreement", out pleasureMap, out pleasureArgument);
			BuffAndDebuffGeneratorHelper.GenerarAgreementBuffes<BuffOnEmotionIntervalExpandOfInteractionArg>(m_BuffDeCharacter, "Tvalle.Buff.PleasureIntervalExpandByJobAgreement", out pleasureExpandMap, out pleasureExpandArgument);
		}

		private void FillInclusiveDataTratoEspecialOverrall(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg2.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg4.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg6);
		}

		private void FillInclusiveDataTratoExplicitoOverrallPose(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.ejecucionDePose;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.ejecucionDePose;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.boca;
			genericDataOfInteractionArg2.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.peticionEjecucionDePose;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.boca;
			genericDataOfInteractionArg3.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.manipulandoBone;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsSkeleto()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.guiandoBone;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.boca;
			genericDataOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsSkeleto()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg5);
		}

		private void FillInclusiveDataTratoExplicitoOral(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.bocaInterno };
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFacial()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFacial()
				where p != ParteDelCuerpoHumano.ojos && p != ParteDelCuerpoHumano.globosOculares && p != ParteDelCuerpoHumano.cabeza
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFacial()
				where p != ParteDelCuerpoHumano.ojos && p != ParteDelCuerpoHumano.globosOculares && p != ParteDelCuerpoHumano.cabeza
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFacial()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.desvestidura;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg6.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFacial()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.boca;
			genericDataOfInteractionArg7.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsFacial()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg7);
		}

		private void FillInclusiveDataTratoExplicitoVaginalV2(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.vag };
			ToInyecData.Add(genericDataOfInteractionArg);
		}

		private void FillInclusiveDataTratoExplicitoAnalV2(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataOfInteractionArg);
		}

		private void FillInclusiveDataTratoExplicitoCoital(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsEntrepierna() || p.EsTrasero()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsEntrepierna() || p.EsTrasero()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsEntrepierna() || p.EsTrasero()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsEntrepierna() || p.EsTrasero()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.desvestidura;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsEntrepierna() || p.EsTrasero()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.boca;
			genericDataOfInteractionArg6.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsEntrepierna() || p.EsTrasero()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg6);
		}

		private void FillInclusiveDataTratoEspecialMassageCamilla(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg2.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
		}

		private void FillExclusionesDataTratoExplicitoOral(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.ano
			};
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.ano
			};
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
		}

		private void FillExclusionesDataTratoExplicitoVag(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
		}

		private void FillExclusionesDataTratoExplicitoAnal(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
		}

		private void FillExclusionesDataTratoEspecialMassage(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg3.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.desvestidura;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg4.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg5.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.ejecucionDePose;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg6.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg7 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg7.weight = 1f;
			genericDataExclusiveOfInteractionArg7.tipo = TipoDeEstimulo.peticionEjecucionDePose;
			genericDataExclusiveOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg7.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg7.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg7);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg8 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg8.weight = 1f;
			genericDataExclusiveOfInteractionArg8.tipo = TipoDeEstimulo.manipulandoBone;
			genericDataExclusiveOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg8.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg8.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsSkeleto()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg8);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg9 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg9.weight = 1f;
			genericDataExclusiveOfInteractionArg9.tipo = TipoDeEstimulo.guiandoBone;
			genericDataExclusiveOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg9.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg9.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsSkeleto()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg9);
		}

		private void AddBuffToCharacter(BuffDeCharacter m_BuffDeCharacter, BuffMap favMap, BuffOnMinFavorabilityValueArg favArgument, BuffMap desMap, BuffOnDeshieloDeEstimuloEnPartesArg desArgument, BuffMap painMap, BuffOnEmotionGainOfInteractionArg painArgument, BuffMap painIncreaseMap, BuffOnEmotionIntervalIncreaseOfInteractionArg painIncreaseArgument, BuffMap pleasureMap, BuffOnEmotionGainOfInteractionArg pleasureArgument, BuffMap pleasureExpandMap, BuffOnEmotionIntervalExpandOfInteractionArg pleasureExpandArgument)
		{
			favArgument.changedByFatigue = true;
			favArgument.force = true;
			desArgument.value = 100f;
			painArgument.changedByFatigue = true;
			painArgument.gain = 0.25f;
			painArgument.emo = ReaccionHumana.dolor;
			painIncreaseArgument.changedByFatigue = true;
			painIncreaseArgument.increase = 4f;
			painIncreaseArgument.emo = ReaccionHumana.dolor;
			painIncreaseArgument.tipo = BuffOnEmotionIntervalIncreaseOfInteractionArg.Tipo.max;
			pleasureArgument.changedByFatigue = true;
			pleasureArgument.gain = 0.9f;
			pleasureArgument.emo = ReaccionHumana.placer;
			pleasureExpandArgument.changedByFatigue = true;
			pleasureExpandArgument.expand = 4f;
			pleasureExpandArgument.emo = ReaccionHumana.placer;
			DisplayableBuff eventoBuff = favMap.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, string.Empty, favArgument);
			if (eventoBuff == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
			}
			eventoBuff.showSmallMsgOnApplied = false;
			eventoBuff.showSmallMsgOnEnd = false;
			eventoBuff.showSmallMsgOnStart = false;
			m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
			DisplayableBuff eventoBuff2 = desMap.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, string.Empty, desArgument);
			if (eventoBuff2 == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
			}
			eventoBuff2.showSmallMsgOnApplied = false;
			eventoBuff2.showSmallMsgOnEnd = false;
			eventoBuff2.showSmallMsgOnStart = false;
			m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuff2, sortAfter: false, UpdateStartTimeAndEndTime: false);
			BuffAndDebuffGeneratorHelper.AddBuff(m_BuffDeCharacter, painMap, painArgument);
			BuffAndDebuffGeneratorHelper.AddBuff(m_BuffDeCharacter, painIncreaseMap, painIncreaseArgument);
			BuffAndDebuffGeneratorHelper.AddBuff(m_BuffDeCharacter, pleasureMap, pleasureArgument);
			BuffAndDebuffGeneratorHelper.AddBuff(m_BuffDeCharacter, pleasureExpandMap, pleasureExpandArgument);
		}

		private List<GenericDataOfInteractionArg> GetDataInclusionesExplicitoOral()
		{
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			FillInclusiveDataTratoEspecialOverrall(list);
			FillInclusiveDataTratoExplicitoOverrallPose(list);
			FillInclusiveDataTratoExplicitoOral(list);
			return list;
		}

		private List<GenericDataOfInteractionArg> GetDataInclusionesExplicitoVag()
		{
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			FillInclusiveDataTratoEspecialOverrall(list);
			FillInclusiveDataTratoExplicitoOverrallPose(list);
			FillInclusiveDataTratoExplicitoCoital(list);
			FillInclusiveDataTratoExplicitoVaginalV2(list);
			return list;
		}

		private List<GenericDataOfInteractionArg> GetDataInclusionesExplicitoAnal()
		{
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			FillInclusiveDataTratoEspecialOverrall(list);
			FillInclusiveDataTratoExplicitoOverrallPose(list);
			FillInclusiveDataTratoExplicitoCoital(list);
			FillInclusiveDataTratoExplicitoAnalV2(list);
			return list;
		}

		private List<GenericDataOfInteractionArg> GetDataInclusionesExplicitoMassagesAndHandJob()
		{
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			FillInclusiveDataTratoEspecialOverrall(list);
			FillInclusiveDataTratoEspecialMassageCamilla(list);
			return list;
		}

		public void GenerarAgreementDeTratoMassage()
		{
			try
			{
				BorrarAgreementDeTrato();
				BuffDeCharacter componentEnRoot = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
				if (componentEnRoot == null)
				{
					Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
				}
				GenerarAgreementBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument, out var painMap, out var painArgument, out var painIncreaseMap, out var painIncreaseArgument, out var pleasureMap, out var pleasureArgument, out var pleasureExpandMap, out var pleasureExpandArgument);
				List<GenericDataOfInteractionArg> dataInclusionesExplicitoMassagesAndHandJob = GetDataInclusionesExplicitoMassagesAndHandJob();
				List<GenericDataExclusiveOfInteractionArg> list = new List<GenericDataExclusiveOfInteractionArg>();
				FillExclusionesDataTratoEspecialMassage(list);
				favArgument.InyectData(dataInclusionesExplicitoMassagesAndHandJob);
				favArgument.InyectExclusiveData(list);
				desArgument.InyectData(dataInclusionesExplicitoMassagesAndHandJob);
				painArgument.InyectData(dataInclusionesExplicitoMassagesAndHandJob);
				painIncreaseArgument.InyectData(dataInclusionesExplicitoMassagesAndHandJob);
				pleasureArgument.InyectData(dataInclusionesExplicitoMassagesAndHandJob);
				pleasureExpandArgument.InyectData(dataInclusionesExplicitoMassagesAndHandJob);
				AddBuffToCharacter(componentEnRoot, favMap, favArgument, desMap, desArgument, painMap, painArgument, painIncreaseMap, painIncreaseArgument, pleasureMap, pleasureArgument, pleasureExpandMap, pleasureExpandArgument);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void GenerarAgreementDeTratoExplicitoOral()
		{
			try
			{
				BorrarAgreementDeTrato();
				BuffDeCharacter componentEnRoot = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
				if (componentEnRoot == null)
				{
					Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
				}
				GenerarAgreementBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument, out var painMap, out var painArgument, out var painIncreaseMap, out var painIncreaseArgument, out var pleasureMap, out var pleasureArgument, out var pleasureExpandMap, out var pleasureExpandArgument);
				List<GenericDataOfInteractionArg> dataInclusionesExplicitoOral = GetDataInclusionesExplicitoOral();
				List<GenericDataExclusiveOfInteractionArg> list = new List<GenericDataExclusiveOfInteractionArg>();
				FillExclusionesDataTratoExplicitoOral(list);
				favArgument.InyectData(dataInclusionesExplicitoOral);
				favArgument.InyectExclusiveData(list);
				desArgument.InyectData(dataInclusionesExplicitoOral);
				painArgument.InyectData(dataInclusionesExplicitoOral);
				painIncreaseArgument.InyectData(dataInclusionesExplicitoOral);
				pleasureArgument.InyectData(dataInclusionesExplicitoOral);
				pleasureExpandArgument.InyectData(dataInclusionesExplicitoOral);
				AddBuffToCharacter(componentEnRoot, favMap, favArgument, desMap, desArgument, painMap, painArgument, painIncreaseMap, painIncreaseArgument, pleasureMap, pleasureArgument, pleasureExpandMap, pleasureExpandArgument);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void GenerarAgreementDeTratoExplicitoVag()
		{
			try
			{
				BorrarAgreementDeTrato();
				BuffDeCharacter componentEnRoot = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
				if (componentEnRoot == null)
				{
					Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
				}
				GenerarAgreementBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument, out var painMap, out var painArgument, out var painIncreaseMap, out var painIncreaseArgument, out var pleasureMap, out var pleasureArgument, out var pleasureExpandMap, out var pleasureExpandArgument);
				List<GenericDataOfInteractionArg> dataInclusionesExplicitoVag = GetDataInclusionesExplicitoVag();
				FillInclusiveDataTratoExplicitoAnalV2(dataInclusionesExplicitoVag);
				List<GenericDataExclusiveOfInteractionArg> list = new List<GenericDataExclusiveOfInteractionArg>();
				FillExclusionesDataTratoExplicitoVag(list);
				favArgument.InyectData(dataInclusionesExplicitoVag);
				favArgument.InyectExclusiveData(list);
				desArgument.InyectData(dataInclusionesExplicitoVag);
				painArgument.InyectData(dataInclusionesExplicitoVag);
				painIncreaseArgument.InyectData(dataInclusionesExplicitoVag);
				pleasureArgument.InyectData(dataInclusionesExplicitoVag);
				pleasureExpandArgument.InyectData(dataInclusionesExplicitoVag);
				AddBuffToCharacter(componentEnRoot, favMap, favArgument, desMap, desArgument, painMap, painArgument, painIncreaseMap, painIncreaseArgument, pleasureMap, pleasureArgument, pleasureExpandMap, pleasureExpandArgument);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void GenerarAgreementDeTratoExplicitoAnal()
		{
			try
			{
				BorrarAgreementDeTrato();
				BuffDeCharacter componentEnRoot = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
				if (componentEnRoot == null)
				{
					Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
				}
				GenerarAgreementBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument, out var painMap, out var painArgument, out var painIncreaseMap, out var painIncreaseArgument, out var pleasureMap, out var pleasureArgument, out var pleasureExpandMap, out var pleasureExpandArgument);
				List<GenericDataOfInteractionArg> dataInclusionesExplicitoAnal = GetDataInclusionesExplicitoAnal();
				FillInclusiveDataTratoExplicitoVaginalV2(dataInclusionesExplicitoAnal);
				List<GenericDataExclusiveOfInteractionArg> list = new List<GenericDataExclusiveOfInteractionArg>();
				FillExclusionesDataTratoExplicitoAnal(list);
				favArgument.InyectData(dataInclusionesExplicitoAnal);
				favArgument.InyectExclusiveData(list);
				desArgument.InyectData(dataInclusionesExplicitoAnal);
				painArgument.InyectData(dataInclusionesExplicitoAnal);
				painIncreaseArgument.InyectData(dataInclusionesExplicitoAnal);
				pleasureArgument.InyectData(dataInclusionesExplicitoAnal);
				pleasureExpandArgument.InyectData(dataInclusionesExplicitoAnal);
				AddBuffToCharacter(componentEnRoot, favMap, favArgument, desMap, desArgument, painMap, painArgument, painIncreaseMap, painIncreaseArgument, pleasureMap, pleasureArgument, pleasureExpandMap, pleasureExpandArgument);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void BorrarAgreementDeTrato()
		{
			try
			{
				BuffDeCharacter componentEnRoot = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
				if (componentEnRoot == null)
				{
					Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
				}
				string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityByJobAgreement", string.Empty);
				componentEnRoot.eventos.Remove(eventoID);
				string eventoID2 = BuffMap.GenerateBuffID("Tvalle.Buff.DeshieloByJobAgreement", string.Empty);
				componentEnRoot.eventos.Remove(eventoID2);
				string eventoID3 = BuffMap.GenerateBuffID("Tvalle.Buff.PainResistanceByJobAgreement", string.Empty);
				componentEnRoot.eventos.Remove(eventoID3);
				string eventoID4 = BuffMap.GenerateBuffID("Tvalle.Buff.PainIntervalIncreaseByJobAgreement", string.Empty);
				componentEnRoot.eventos.Remove(eventoID4);
				string eventoID5 = BuffMap.GenerateBuffID("Tvalle.Buff.PleasureResistanceByJobAgreement", string.Empty);
				componentEnRoot.eventos.Remove(eventoID5);
				string eventoID6 = BuffMap.GenerateBuffID("Tvalle.Buff.PleasureIntervalExpandByJobAgreement", string.Empty);
				componentEnRoot.eventos.Remove(eventoID6);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public float AceptacionSexualAnalSegunDeseosMax(float ModByFatigue, bool usePersonalityTraits)
		{
			try
			{
				SceneCharacter mainNonPlayerCharacter = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter;
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.stringID, 2f);
				AceptacionSexualSegunDeseos(out var _, out var _, out var _, out var assW);
				bool esConsentidoNaturalmente;
				float a = GetConcentCorrompidoPorDeseoW(assW, mainNonPlayerCharacter, GetDataInclusionesExplicitoAnal(), out esConsentidoNaturalmente);
				if (usePersonalityTraits && !esConsentidoNaturalmente)
				{
					ObtenePersonalidadDeNonPlayer().GetPreferredTreatmentForClientsWeights(out var _, out var _, out var hardcore);
					if (hardcore <= 0f)
					{
						a = -1f;
					}
				}
				return Mathf.Lerp(a, -1f, applyableFatigueMod * ModByFatigue);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		private float GetConcentCorrompidoPorDeseoW(float deseoAUsar, SceneCharacter nonPlayer, List<GenericDataOfInteractionArg> paraSimular, out bool esConsentidoNaturalmente)
		{
			ConsentNecesario componentEnRoot = nonPlayer.GetComponentEnRoot<ConsentNecesario>();
			Arousal componentEnRoot2 = nonPlayer.GetComponentEnRoot<Arousal>();
			EmocionesFemeninasValues emptyValid = EmocionesFemeninasValues.emptyValid;
			emptyValid.arousal = componentEnRoot2.value.mod;
			float num = BuffOnMinFavorabilityValueEffecto.SimularMaximoValor(paraSimular, componentEnRoot, emptyValid) * 1.001f;
			float consentActual = componentEnRoot.consentActual;
			esConsentidoNaturalmente = consentActual >= num;
			if (deseoAUsar < 0f)
			{
				return deseoAUsar;
			}
			if (esConsentidoNaturalmente)
			{
				return 1f;
			}
			float b = Mathf.Max(100f, num);
			float value = Mathf.Max(Mathf.Lerp(0f, b, deseoAUsar), consentActual);
			return Mathf.InverseLerp(0f, num, value);
		}

		public float AceptacionSexualVaginalSegunDeseosMax(float ModByFatigue, bool usePersonalityTraits)
		{
			try
			{
				SceneCharacter mainNonPlayerCharacter = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter;
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.stringID, 2f);
				AceptacionSexualSegunDeseos(out var _, out var _, out var vagW, out var _);
				bool esConsentidoNaturalmente;
				float a = GetConcentCorrompidoPorDeseoW(vagW, mainNonPlayerCharacter, GetDataInclusionesExplicitoVag(), out esConsentidoNaturalmente);
				if (usePersonalityTraits && !esConsentidoNaturalmente)
				{
					ObtenePersonalidadDeNonPlayer().GetPreferredTreatmentForClientsWeights(out var _, out var _, out var hardcore);
					if (hardcore <= 0f)
					{
						a = -1f;
					}
				}
				return Mathf.Lerp(a, -1f, applyableFatigueMod * ModByFatigue);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public float AceptacionSexualOralSegunDeseosMax(float ModByFatigue, bool usePersonalityTraits)
		{
			try
			{
				SceneCharacter mainNonPlayerCharacter = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter;
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.stringID, 2f);
				AceptacionSexualSegunDeseos(out var labiosW, out var _, out var _, out var _);
				bool esConsentidoNaturalmente;
				float a = GetConcentCorrompidoPorDeseoW(labiosW, mainNonPlayerCharacter, GetDataInclusionesExplicitoOral(), out esConsentidoNaturalmente);
				if (usePersonalityTraits && !esConsentidoNaturalmente)
				{
					ObtenePersonalidadDeNonPlayer().GetPreferredTreatmentForClientsWeights(out var _, out var softCore, out var _);
					if (softCore <= 0f)
					{
						a = -1f;
					}
				}
				return Mathf.Lerp(a, -1f, applyableFatigueMod * ModByFatigue);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public float AceptacionSexualSegunDeseosMaxParaHandJob(float ModByFatigue, bool usePersonalityTraits)
		{
			try
			{
				SceneCharacter mainNonPlayerCharacter = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter;
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.stringID, 2f);
				AceptacionSexualSegunDeseos(out var labiosW, out var senosW, out var vagW, out var assW);
				bool esConsentidoNaturalmente;
				float a = GetConcentCorrompidoPorDeseoW(Mathf.Max(assW, Mathf.Max(vagW, Mathf.Max(labiosW, senosW))), mainNonPlayerCharacter, GetDataInclusionesExplicitoMassagesAndHandJob(), out esConsentidoNaturalmente);
				if (usePersonalityTraits && !esConsentidoNaturalmente)
				{
					ObtenePersonalidadDeNonPlayer().GetPreferredTreatmentForClientsWeights(out var _, out var softCore, out var _);
					if (softCore <= 0f)
					{
						a = -1f;
					}
				}
				return Mathf.Lerp(a, -1f, applyableFatigueMod * ModByFatigue);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public float AceptacionTeasingSegunDeseosMax(float ModByFatigue, bool usePersonalityTraits)
		{
			try
			{
				SceneCharacter mainNonPlayerCharacter = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter;
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.stringID, 2f);
				AceptacionTeasingSegunDeseos(out var labiosW, out var senosW, out var vagW, out var assW);
				float a = Mathf.Max(assW, Mathf.Max(vagW, Mathf.Max(labiosW, senosW)));
				if (usePersonalityTraits)
				{
					ObtenePersonalidadDeNonPlayer().GetPreferredTreatmentForClientsWeights(out var nonSexual, out var _, out var _);
					if (nonSexual <= 0f)
					{
						nonSexual = -1f;
					}
				}
				return Mathf.Lerp(a, -1f, applyableFatigueMod * ModByFatigue);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		private void AceptacionSexualSegunDeseos(out float labiosW, out float senosW, out float vagW, out float assW)
		{
			Deseos deseos = ObtenerDesesoDeNonPlayer();
			labiosW = deseos.valores.labiosModBySexThresholds;
			senosW = deseos.valores.senosModBySexThresholds;
			vagW = deseos.valores.entrepiernaModBySexThresholds;
			assW = deseos.valores.traseroModBySexThresholds;
		}

		private void AceptacionTeasingSegunDeseos(out float labiosW, out float senosW, out float vagW, out float assW)
		{
			Deseos deseos = ObtenerDesesoDeNonPlayer();
			labiosW = deseos.valores.labiosModByTeasingThresholds;
			senosW = deseos.valores.senosModByTeasingThresholds;
			vagW = deseos.valores.entrepiernaModByTeasingThresholds;
			assW = deseos.valores.traseroModByTeasingThresholds;
		}

		public void SelectBodyPart(string bodyPart)
		{
			try
			{
				if (!Enum.TryParse<ParteDelCuerpoHumano>(bodyPart, out var result))
				{
					throw new InvalidOperationException();
				}
				DialogueLua.SetVariable("SELECTED_BODYPART", result.ToString());
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public string GetSelectedBodyPart()
		{
			try
			{
				if (!Enum.TryParse<ParteDelCuerpoHumano>(DialogueLua.GetVariable("SELECTED_BODYPART").AsString, out var result))
				{
					throw new InvalidOperationException();
				}
				return result.ToString();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public void RegistrarAceptoSpaMassageEn(string parteString)
		{
			try
			{
				if (!Enum.TryParse<ParteDelCuerpoHumano>(parteString, out var result))
				{
					throw new InvalidOperationException();
				}
				foreach (ISpaListiner spaListiner in m_SpaListiners)
				{
					spaListiner.AceptoMassageEnParte(result, this);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarAceptoSpaHappyEnding()
		{
			try
			{
				foreach (ISpaListiner spaListiner in m_SpaListiners)
				{
					spaListiner.AceptoHappyEnding(this);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarAceptoSpaGetOnTopEnding(float aceptacionOral, float aceptacionVaginal, float aceptacionAnal)
		{
			try
			{
				foreach (ISpaListiner spaListiner in m_SpaListiners)
				{
					spaListiner.AceptoGetOnTopEnding(aceptacionOral, aceptacionVaginal, aceptacionAnal, this);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void AddListiner(ISPListiner listiner)
		{
			m_SPListiners.Add(listiner);
		}

		public void RemoveListiner(ISPListiner listiner)
		{
			m_SPListiners.Remove(listiner);
		}

		[LuaAutoRegister]
		public bool SP_CantidadDeMedicinasSuficiente()
		{
			try
			{
				return LuaListUtility.Count("SP.MedicinasSelected") > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}

		[LuaAutoRegister]
		public bool SP_PuedeSeleccionarMedicina(string medicina)
		{
			try
			{
				return LuaListUtility.CanAdd("SP.MedicinasSelected", medicina, 3);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		[LuaAutoRegister]
		public void SP_DeclararMedicina(string medicina)
		{
			try
			{
				LuaListUtility.AddUniqueWithLimit("SP.MedicinasSelected", medicina, 3);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void SP_DeclararCondicion(string condicion)
		{
			try
			{
				DialogueLua.SetVariable("SP.CondicionSelected", condicion);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void SP_Diagnosticar(string diagnostico, string recetaModoS)
		{
			try
			{
				SPDiagnostico diagnostico2 = Enum.Parse<SPDiagnostico>(diagnostico);
				SPDiagnosticoRecetaModo recetaModo = Enum.Parse<SPDiagnosticoRecetaModo>(recetaModoS);
				SPDiagnosticoReceta sPDiagnosticoReceta = SPDiagnosticoReceta.None;
				string asString = DialogueLua.GetVariable("SP.MedicinasSelected").AsString;
				if (!LuaListUtility.IsLuaNullOrEmpty(asString))
				{
					foreach (string item in asString.Split('|').ToList())
					{
						sPDiagnosticoReceta |= Enum.Parse<SPDiagnosticoReceta>(item.ToString());
					}
				}
				string asString2 = DialogueLua.GetVariable("SP.CondicionSelected").AsString;
				asString2 = (LuaListUtility.IsLuaNullOrEmpty(asString2) ? string.Empty : asString2);
				foreach (ISPListiner sPListiner in m_SPListiners)
				{
					sPListiner.HizoDiagnostico(diagnostico2, asString2, recetaModo, sPDiagnosticoReceta, this);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
			finally
			{
				DialogueLua.SetVariable("SP.MedicinasSelected", string.Empty);
				DialogueLua.SetVariable("SP.CondicionSelected", string.Empty);
			}
		}

		[LuaAutoRegister]
		public int SP_EsLvl()
		{
			try
			{
				return AsyncSingleton<JobsManager>.instance.current.lvl;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0;
			}
		}

		[LuaAutoRegister]
		public bool SP_PuedeInyectar()
		{
			try
			{
				return (AsyncSingleton<JobsManager>.instance.current as StandardizedPatientJob).doctorLvl > 0.666f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		[LuaAutoRegister]
		public int SP_ExamenTipoZona()
		{
			try
			{
				int asInt = DialogueLua.GetVariable("TVALLE.SP.EXAMEN_SELECTED").AsInt;
				switch (asInt)
				{
				case 0:
				case 3:
				case 5:
					return 0;
				case 1:
					return 1;
				case 2:
				case 4:
					return 2;
				case 7:
				case 9:
				case 11:
				case 13:
				case 15:
					return 3;
				case 6:
				case 8:
				case 10:
				case 12:
				case 14:
					return 4;
				default:
					Debug.LogError("no se encontro categoria para examen " + asInt);
					return 0;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0;
			}
		}

		[LuaAutoRegister]
		public void SP_EnvioACamilla()
		{
			try
			{
				foreach (ISPListiner sPListiner in m_SPListiners)
				{
					sPListiner.EnvioACamilla(this);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void RegistrarSP_Espiar(bool quiereEspiar)
		{
			try
			{
				foreach (ISPListiner sPListiner in m_SPListiners)
				{
					sPListiner.SeleccionoEspionaje(quiereEspiar, this);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void RegistrarSP_Examen(float examenIDf)
		{
			try
			{
				int num = Mathf.RoundToInt(examenIDf);
				DialogueLua.SetVariable("TVALLE.SP.EXAMEN_SELECTED", num);
				foreach (ISPListiner sPListiner in m_SPListiners)
				{
					sPListiner.SeleccionoExamen(num, this);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public int GetSP_Examen()
		{
			try
			{
				return DialogueLua.GetVariable("TVALLE.SP.EXAMEN_SELECTED").AsInt;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return -1;
			}
		}

		public bool ConversantConoceEmpleador()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				MemoriaDeCharacterGeneralPermanente memoriaDeCharacterGeneralPermanente = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString);
				MemoriaDeCharacterGeneralTemporal memoriaDeCharacterGeneralTemporal = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralTemporal(asString);
				return memoriaDeCharacterGeneralPermanente.ConoceACurrentMainCharacter() || memoriaDeCharacterGeneralTemporal.ConoceACurrentMainCharacter();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantConoceCliente()
		{
			return ConversantConoceEmpleador();
		}

		public bool ConversantConoceEmpleadorComoEmpleador()
		{
			try
			{
				IContextMemory conversantMemoriaEnContextoDeTrabajo = GetConversantMemoriaEnContextoDeTrabajo();
				string asString = DialogueLua.GetVariable("ActorID").AsString;
				return MemoriaDeSMAJobs.ConoceCharacterComoEmpleador(conversantMemoriaEnContextoDeTrabajo, asString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantConocioOtroEmpleador()
		{
			try
			{
				IContextMemory conversantMemoriaEnContextoDeTrabajo = GetConversantMemoriaEnContextoDeTrabajo();
				string asString = DialogueLua.GetVariable("ActorID").AsString;
				return !MemoriaDeSMAJobs.CharacterEsCurrentEmpleador(conversantMemoriaEnContextoDeTrabajo, asString, defaultValue: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegistrarActorComoCurrentClientEnConversant()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				if (AsyncSingleton<JobsManager>.instance.current.nonPlayerCharacterWillRememberPlayerCharacter)
				{
					RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString).RegistrarCurrentMainCharacterComoConocido();
					IContextMemory conversantMemoriaEnContextoDeTrabajo = GetConversantMemoriaEnContextoDeTrabajo();
					string asString2 = DialogueLua.GetVariable("ActorID").AsString;
					MemoriaDeSMAJobs.RegistrarCharacterComoCliente(conversantMemoriaEnContextoDeTrabajo, asString2);
					MemoriaDeSMAJobs.RegistrarCharacterComoLastClient(conversantMemoriaEnContextoDeTrabajo, asString2);
				}
				else
				{
					RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralTemporal(asString).RegistrarCurrentMainCharacterComoConocido();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void RegistrarActorComoCurrentEmpleadorEnConversant()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				if (AsyncSingleton<JobsManager>.instance.current.nonPlayerCharacterWillRememberPlayerCharacter)
				{
					RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString).RegistrarCurrentMainCharacterComoConocido();
					IContextMemory conversantMemoriaEnContextoDeTrabajo = GetConversantMemoriaEnContextoDeTrabajo();
					string asString2 = DialogueLua.GetVariable("ActorID").AsString;
					MemoriaDeSMAJobs.RegistrarCharacterComoEmpleador(conversantMemoriaEnContextoDeTrabajo, asString2);
					MemoriaDeSMAJobs.RegistrarCharacterComoCurrentEmpleador(conversantMemoriaEnContextoDeTrabajo, asString2);
				}
				else
				{
					RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralTemporal(asString).RegistrarCurrentMainCharacterComoConocido();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool FirstTimeDeConversant()
		{
			try
			{
				return CantidadSesionesLaboralesDeConversant() == 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public int CantidadSesionesLaboralesDeConversant()
		{
			try
			{
				return MemoriaDeSMAJobs.SesionesLaboralesDeCharacter(GetConversantMemoriaEnContextoDeTrabajo());
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0;
			}
		}

		public void RegistrarSesionesLaboralEnConversant()
		{
			try
			{
				MemoriaDeSMAJobs.RegistrarNewSesionesLaboralDeCharacter(GetConversantMemoriaEnContextoDeTrabajo());
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void TerminarJobSelf(object reaccionObj)
		{
			try
			{
				if (!Enum.TryParse<ReaccionHumana>(reaccionObj.ToString(), out var result))
				{
					Debug.LogException(new InvalidOperationException(), this);
				}
				else
				{
					ModelDespachadaSelf(result);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void TerminarJobUser()
		{
			try
			{
				DialogueManager.Instance.StopConversation();
				AsyncSingleton<JobsManager>.instance.EndCurrentJob();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void ModelDespachada()
		{
		}

		public void ModelDespachadaSelf(ReaccionHumana reaccion)
		{
			SceneCharacter currentFemaleCharacter = ObtenerSceneCharacter(DialogueLua.GetVariable("ConversantID").AsString);
			CameraFade.FadeOutMain(1f);
			GlobalUpdater.instancia.Invokar(delegate
			{
				currentFemaleCharacter.gameObject.SetActive(value: false);
			}, 1.1f);
			GlobalUpdater.instancia.Invokar(delegate
			{
				CameraFade.FadeInMain(1f);
			}, 1.2f);
		}
	}
}
