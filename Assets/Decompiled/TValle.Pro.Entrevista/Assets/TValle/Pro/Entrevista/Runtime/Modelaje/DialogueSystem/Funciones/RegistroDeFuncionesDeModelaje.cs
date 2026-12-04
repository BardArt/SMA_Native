using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Oficinas;
using Assets.TValle.Tools.Runtime.Moddding;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.CharacterMemoria;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.DialogueSystem.Funciones
{
	public class RegistroDeFuncionesDeModelaje : CustomMonobehaviour
	{
		private class ResumePracticaEstado
		{
			public Character target;

			public MemoriaDeCharacterGeneralTemporal targetMem;

			public IFemaleCharacterPracticanteDeModelaje practicante;

			public bool esResume;

			public bool esStart;
		}

		static RegistroDeFuncionesDeModelaje()
		{
			LuaAutoRegisterAttribute.Load(MethodBase.GetCurrentMethod().DeclaringType);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			LuaAutoRegisterAttribute.Register(this);
			Lua.RegisterFunction("ModeloActualInteresadaEnModelajeScore", this, GetType().GetMethod("ModeloActualInteresadaEnModelajeScore"));
			Lua.RegisterFunction("ModeloActualInteresadaEnModelajeUnderScore", this, GetType().GetMethod("ModeloActualInteresadaEnModelajeUnderScore"));
			Lua.RegisterFunction("ModeloActualInteresadaEnModelajeEroScore", this, GetType().GetMethod("ModeloActualInteresadaEnModelajeEroScore"));
			Lua.RegisterFunction("ModeloActualInteresadaEnModelaje", this, GetType().GetMethod("ModeloActualInteresadaEnModelaje"));
			Lua.RegisterFunction("ModeloActualInteresadaEnModelajeUnder", this, GetType().GetMethod("ModeloActualInteresadaEnModelajeUnder"));
			Lua.RegisterFunction("ModeloActualInteresadaEnModelajeEro", this, GetType().GetMethod("ModeloActualInteresadaEnModelajeEro"));
			Lua.RegisterFunction("ModeloHabloSobreTipoDeModelaje", this, GetType().GetMethod("ModeloHabloSobreTipoDeModelaje"));
			Lua.RegisterFunction("AceptoModelajeFotografias", this, GetType().GetMethod("AceptoModelajeFotografias"));
			Lua.RegisterFunction("AceptoModelaje", this, GetType().GetMethod("AceptoModelaje"));
			Lua.RegisterFunction("AceptoModelajeUndies", this, GetType().GetMethod("AceptoModelajeUndies"));
			Lua.RegisterFunction("AceptoModelajeEro", this, GetType().GetMethod("AceptoModelajeEro"));
			Lua.RegisterFunction("ModeloQuierePasarDeModelajeFotograficoAModelajePoses", this, GetType().GetMethod("ModeloQuierePasarDeModelajeFotograficoAModelajePoses"));
			Lua.RegisterFunction("ModeloQuierePasarDeModelajePosesAModelajeUndies", this, GetType().GetMethod("ModeloQuierePasarDeModelajePosesAModelajeUndies"));
			Lua.RegisterFunction("ModeloQuierePasarDeModelajeUndiesAModelajeEro", this, GetType().GetMethod("ModeloQuierePasarDeModelajeUndiesAModelajeEro"));
			Lua.RegisterFunction("YaPreguntoModelajeFotosAPoses", this, GetType().GetMethod("YaPreguntoModelajeFotosAPoses"));
			Lua.RegisterFunction("ResgistrarPreguntoModelajeFotosAPoses", this, GetType().GetMethod("ResgistrarPreguntoModelajeFotosAPoses"));
			Lua.RegisterFunction("YaPreguntoModelajePosesAUndies", this, GetType().GetMethod("YaPreguntoModelajePosesAUndies"));
			Lua.RegisterFunction("ResgistrarPreguntoModelajePosesAUndies", this, GetType().GetMethod("ResgistrarPreguntoModelajePosesAUndies"));
			Lua.RegisterFunction("YaPreguntoModelajeUndiesAEro", this, GetType().GetMethod("YaPreguntoModelajeUndiesAEro"));
			Lua.RegisterFunction("ResgistrarPreguntoModelajeUndiesAEro", this, GetType().GetMethod("ResgistrarPreguntoModelajeUndiesAEro"));
			Lua.RegisterFunction("AceptoAvanzarModelajeFotografiasAPoses", this, GetType().GetMethod("AceptoAvanzarModelajeFotografiasAPoses"));
			Lua.RegisterFunction("AceptoAvanzarModelajePoseAUndies", this, GetType().GetMethod("AceptoAvanzarModelajePoseAUndies"));
			Lua.RegisterFunction("AceptoAvanzarModelajeUndiesAEro", this, GetType().GetMethod("AceptoAvanzarModelajeUndiesAEro"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			LuaAutoRegisterAttribute.Unregister(this);
			Lua.UnregisterFunction("ModeloActualInteresadaEnModelajeScore");
			Lua.UnregisterFunction("ModeloActualInteresadaEnModelajeUnderScore");
			Lua.UnregisterFunction("ModeloActualInteresadaEnModelajeEroScore");
			Lua.UnregisterFunction("ModeloActualInteresadaEnModelaje");
			Lua.UnregisterFunction("ModeloActualInteresadaEnModelajeUnder");
			Lua.UnregisterFunction("ModeloActualInteresadaEnModelajeEro");
			Lua.UnregisterFunction("ModeloHabloSobreTipoDeModelaje");
			Lua.UnregisterFunction("AceptoModelajeFotografias");
			Lua.UnregisterFunction("AceptoModelaje");
			Lua.UnregisterFunction("AceptoModelajeUndies");
			Lua.UnregisterFunction("AceptoModelajeEro");
			Lua.UnregisterFunction("ModeloQuierePasarDeModelajeFotograficoAModelajePoses");
			Lua.UnregisterFunction("ModeloQuierePasarDeModelajePosesAModelajeUndies");
			Lua.UnregisterFunction("ModeloQuierePasarDeModelajeUndiesAModelajeEro");
			Lua.UnregisterFunction("YaPreguntoModelajeFotosAPoses");
			Lua.UnregisterFunction("ResgistrarPreguntoModelajeFotosAPoses");
			Lua.UnregisterFunction("YaPreguntoModelajePosesAUndies");
			Lua.UnregisterFunction("ResgistrarPreguntoModelajePosesAUndies");
			Lua.UnregisterFunction("YaPreguntoModelajeUndiesAEro");
			Lua.UnregisterFunction("ResgistrarPreguntoModelajeUndiesAEro");
			Lua.UnregisterFunction("AceptoAvanzarModelajeFotografiasAPoses");
			Lua.UnregisterFunction("AceptoAvanzarModelajePoseAUndies");
			Lua.UnregisterFunction("AceptoAvanzarModelajeUndiesAEro");
		}

		[LuaAutoRegister]
		public void ModeloAceptoMasajeEnPies()
		{
			string text = "tvalle.officeobj.massajeFeet";
			try
			{
				MemoriaDeCharacterGeneralTemporal mem = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant();
				MemoriaDeCharacterBase.RegistrarDeep(mem, null, "MassageFeetOfered", data: true);
				Actividad.running.mainNonPlayerCharacter.GetComponentEnRoot<IFemaleCharacterRelajanteMasajeable>().ComenzarEn(RelajanteMasajeableTipo.pies);
				GenerarAgreementDeTratoMassagePies_Office();
				InGameObjectiveText objectiveText = Singleton<OficinaManager>.instance.GetObjectiveText(text, ModdingParser.GetLanguage());
				if (objectiveText != null)
				{
					GameplayObjectives.SingleActionObjective objetive = new GameplayObjectives.SingleActionObjective(text, objectiveText.desc, checkAfterCompleted: false, () => MemoriaDeCharacterBase.LeerDeepBoolean(mem, null, "MassageFeetEnded", defaultValue: false));
					Singleton<GameplayObjectives>.instance.AddObjetive(objetive, required: false, msgOnComplete: false);
					Singleton<GameplayObjectives>.instance.Refresh();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void ModeloAceptoMasajeEnHombros()
		{
			string text = "tvalle.officeobj.massajeShoulders";
			try
			{
				MemoriaDeCharacterGeneralTemporal mem = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant();
				MemoriaDeCharacterBase.RegistrarDeep(mem, null, "MassageShoulderOfered", data: true);
				Actividad.running.mainNonPlayerCharacter.GetComponentEnRoot<IFemaleCharacterRelajanteMasajeable>().ComenzarEn(RelajanteMasajeableTipo.hombros);
				GenerarAgreementDeTratoMassageHombros_Office();
				InGameObjectiveText objectiveText = Singleton<OficinaManager>.instance.GetObjectiveText(text, ModdingParser.GetLanguage());
				if (objectiveText != null)
				{
					GameplayObjectives.SingleActionObjective objetive = new GameplayObjectives.SingleActionObjective(text, objectiveText.desc, checkAfterCompleted: false, () => MemoriaDeCharacterBase.LeerDeepBoolean(mem, null, "MassageShoulderEnded", defaultValue: false));
					Singleton<GameplayObjectives>.instance.AddObjetive(objetive, required: false, msgOnComplete: false);
					Singleton<GameplayObjectives>.instance.Refresh();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void ModeloTerminoMasajeEnPies()
		{
			try
			{
				BorrarAgreementDeTrato_Office();
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "MassageFeetEnded", data: true);
				SetFatigueYArousalDeMassajeRelajante();
				UpdateBuffDeGustosDeModelaje();
				UpdateBuff();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void ModeloTerminoMasajeEnHombros()
		{
			try
			{
				BorrarAgreementDeTrato_Office();
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "MassageShoulderEnded", data: true);
				SetFatigueYArousalDeMassajeRelajante();
				UpdateBuffDeGustosDeModelaje();
				UpdateBuff();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private void SetFatigueYArousalDeMassajeRelajante()
		{
			Character mainNonPlayerCharacter = Actividad.running.mainNonPlayerCharacter;
			float fatigue = MemoriaDeNpc.GetFatigue(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.ID_UnicoString, 0f);
			float t = UnityEngine.Random.value.OutPow(2f);
			float num = Mathf.Lerp(10f, 5f, t);
			float num2 = fatigue - num;
			MemoriaDeNpc.SetFatigue(GlobalSingletonV2<MemoriaJson>.instance, mainNonPlayerCharacter.ID_UnicoString, (num2 < 0f) ? 0f : num2);
			mainNonPlayerCharacter.GetComponentInChildren<ConsentToHero>().IncreaseValueNextUpdate(num * 0.5f);
			mainNonPlayerCharacter.GetComponentInChildren<Arousal>().IncreaseValueNextUpdate(num * 0.2f);
		}

		private void UpdateBuffDeGustosDeModelaje()
		{
			BuffDeCharacter componentInChildren = Actividad.running.mainNonPlayerCharacter.GetComponentInChildren<BuffDeCharacter>();
			if (componentInChildren.eventos.Contains("Tvalle.Buff.MinFavorabilityByModelingCareerChoice"))
			{
				BuffEvento buffEvento = componentInChildren.eventos.Get("Tvalle.Buff.MinFavorabilityByModelingCareerChoice");
				buffEvento.ForceRemoverEfecto();
				buffEvento.ForceApplyEfecto();
			}
		}

		private void UpdateBuff()
		{
			Actividad.running.mainNonPlayerCharacter.GetComponentInChildren<EmocionesGainByFatigue>()?.ReApply();
		}

		[LuaAutoRegister]
		public void GenerarAgreementDeTratoMassageHombros_Office()
		{
			try
			{
				BorrarAgreementDeTrato_Office();
				BuffDeCharacter componentEnRoot = Actividad.running.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
				if (componentEnRoot == null)
				{
					Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
				}
				GenerarAgreementBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument, out var painMap, out var painArgument, out var painIncreaseMap, out var painIncreaseArgument, out var pleasureMap, out var pleasureArgument, out var pleasureExpandMap, out var pleasureExpandArgument);
				List<GenericDataOfInteractionArg> dataInclusionesMassagesHombros = GetDataInclusionesMassagesHombros();
				List<GenericDataExclusiveOfInteractionArg> list = new List<GenericDataExclusiveOfInteractionArg>();
				FillExclusionesDataTratoMassage(list);
				FillExclusionesDataTratoMassage_Hombros(list);
				favArgument.InyectData(dataInclusionesMassagesHombros);
				favArgument.InyectExclusiveData(list);
				desArgument.InyectData(dataInclusionesMassagesHombros);
				painArgument.InyectData(dataInclusionesMassagesHombros);
				painIncreaseArgument.InyectData(dataInclusionesMassagesHombros);
				pleasureArgument.InyectData(dataInclusionesMassagesHombros);
				pleasureExpandArgument.InyectData(dataInclusionesMassagesHombros);
				AddBuffToCharacterIgnoringFatigue(componentEnRoot, favMap, favArgument, desMap, desArgument, painMap, painArgument, painIncreaseMap, painIncreaseArgument, pleasureMap, pleasureArgument, pleasureExpandMap, pleasureExpandArgument);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void GenerarAgreementDeTratoMassagePies_Office()
		{
			try
			{
				BorrarAgreementDeTrato_Office();
				BuffDeCharacter componentEnRoot = Actividad.running.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
				if (componentEnRoot == null)
				{
					Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
				}
				GenerarAgreementBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument, out var painMap, out var painArgument, out var painIncreaseMap, out var painIncreaseArgument, out var pleasureMap, out var pleasureArgument, out var pleasureExpandMap, out var pleasureExpandArgument);
				List<GenericDataOfInteractionArg> dataInclusionesMassagesPies = GetDataInclusionesMassagesPies();
				List<GenericDataExclusiveOfInteractionArg> list = new List<GenericDataExclusiveOfInteractionArg>();
				FillExclusionesDataTratoMassage(list);
				FillExclusionesDataTratoMassage_pies(list);
				favArgument.InyectData(dataInclusionesMassagesPies);
				favArgument.InyectExclusiveData(list);
				desArgument.InyectData(dataInclusionesMassagesPies);
				painArgument.InyectData(dataInclusionesMassagesPies);
				painIncreaseArgument.InyectData(dataInclusionesMassagesPies);
				pleasureArgument.InyectData(dataInclusionesMassagesPies);
				pleasureExpandArgument.InyectData(dataInclusionesMassagesPies);
				AddBuffToCharacterIgnoringFatigue(componentEnRoot, favMap, favArgument, desMap, desArgument, painMap, painArgument, painIncreaseMap, painIncreaseArgument, pleasureMap, pleasureArgument, pleasureExpandMap, pleasureExpandArgument);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void BorrarAgreementDeTrato_Office()
		{
			try
			{
				BuffDeCharacter componentEnRoot = Actividad.running.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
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

		private List<GenericDataOfInteractionArg> GetDataInclusionesMassagesHombros()
		{
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			FillInclusiveDataTratoMassageOverrall(list);
			FillInclusiveDataTratoMassageHombros(list);
			return list;
		}

		private List<GenericDataOfInteractionArg> GetDataInclusionesMassagesPies()
		{
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			FillInclusiveDataTratoMassageOverrall(list);
			FillInclusiveDataTratoMassagePies(list);
			return list;
		}

		private void FillInclusiveDataTratoMassageOverrall(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.caderas
			}.Concat(ParteDelCuerpoHumanoHelper.partesDeBrazos).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.caderas
			}.Concat(ParteDelCuerpoHumanoHelper.partesDeBrazos).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg3.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg3);
		}

		private void FillInclusiveDataTratoMassageHombros(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[5]
			{
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.brazos,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.cuello
			};
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.boca;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[5]
			{
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.brazos,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.cuello
			};
			ToInyecData.Add(genericDataOfInteractionArg2);
		}

		private void FillInclusiveDataTratoMassagePies(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.pies,
				ParteDelCuerpoHumano.canillas
			};
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.boca;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[3]
			{
				ParteDelCuerpoHumano.pies,
				ParteDelCuerpoHumano.canillas,
				ParteDelCuerpoHumano.piernas
			};
			ToInyecData.Add(genericDataOfInteractionArg2);
		}

		private void FillExclusionesDataTratoMassage(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.2f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.2f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.2f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
		}

		private void FillExclusionesDataTratoMassage_Hombros(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			HashSet<ParteDelCuerpoHumano> e = new HashSet<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.brazos,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.cuello
			};
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.1f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.1f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.desvestidura;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.1f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.1f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.ejecucionDePose;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.1f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.peticionEjecucionDePose;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
		}

		private void FillExclusionesDataTratoMassage_pies(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			HashSet<ParteDelCuerpoHumano> e = new HashSet<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.pies,
				ParteDelCuerpoHumano.canillas
			};
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.1f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.1f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.desvestidura;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.1f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.1f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.ejecucionDePose;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.1f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.peticionEjecucionDePose;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg5.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !e.Contains(p)
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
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

		private void AddBuffToCharacterIgnoringFatigue(BuffDeCharacter m_BuffDeCharacter, BuffMap favMap, BuffOnMinFavorabilityValueArg favArgument, BuffMap desMap, BuffOnDeshieloDeEstimuloEnPartesArg desArgument, BuffMap painMap, BuffOnEmotionGainOfInteractionArg painArgument, BuffMap painIncreaseMap, BuffOnEmotionIntervalIncreaseOfInteractionArg painIncreaseArgument, BuffMap pleasureMap, BuffOnEmotionGainOfInteractionArg pleasureArgument, BuffMap pleasureExpandMap, BuffOnEmotionIntervalExpandOfInteractionArg pleasureExpandArgument)
		{
			favArgument.changedByFatigue = false;
			favArgument.force = true;
			desArgument.value = 100f;
			painArgument.changedByFatigue = false;
			painArgument.gain = 0.25f;
			painArgument.emo = ReaccionHumana.dolor;
			painIncreaseArgument.changedByFatigue = false;
			painIncreaseArgument.increase = 4f;
			painIncreaseArgument.emo = ReaccionHumana.dolor;
			painIncreaseArgument.tipo = BuffOnEmotionIntervalIncreaseOfInteractionArg.Tipo.max;
			pleasureArgument.changedByFatigue = false;
			pleasureArgument.gain = 0.25f;
			pleasureArgument.emo = ReaccionHumana.placer;
			pleasureExpandArgument.changedByFatigue = false;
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

		[LuaAutoRegister]
		public bool ModeloYaPractico()
		{
			try
			{
				if (MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "PracticeEnded", defaultValue: false))
				{
					return true;
				}
				IFemaleCharacterPracticanteDeModelaje componentEnRoot = Actividad.running.mainNonPlayerCharacter.GetComponentEnRoot<IFemaleCharacterPracticanteDeModelaje>();
				return componentEnRoot == null || !componentEnRoot.sessionEsPracticable || componentEnRoot.completed || componentEnRoot.Concluido();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}

		[LuaAutoRegister]
		public void ModeloTerminoPracticar()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "PracticeEnded", data: true);
				InteraccionesBasicasDeFemale componentEnRoot = Actividad.running.mainNonPlayerCharacter.GetComponentEnRoot<InteraccionesBasicasDeFemale>();
				InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = componentEnRoot.Obtener(InteraccionPrimariaName.customA.GetInteractionID());
				InteraccionDeCharacterFemenino interaccionDeCharacterFemenino2 = componentEnRoot.Obtener(InteraccionPrimariaName.customB.GetInteractionID());
				if (interaccionDeCharacterFemenino.instancia.ejecutandose)
				{
					interaccionDeCharacterFemenino.instancia.Detener();
				}
				if (interaccionDeCharacterFemenino2.instancia.ejecutandose)
				{
					interaccionDeCharacterFemenino2.instancia.Detener();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public void ModeloAceptoPracticar()
		{
			try
			{
				modeloAceptoPracticar(esStart: true, esResume: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		[LuaAutoRegister]
		public bool ModeloNoHabiaResumidoPracticar()
		{
			try
			{
				return !MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "PracticeResumedBefore", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}

		[LuaAutoRegister]
		public void ModeloAceptoResumePracticar()
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant(), null, "PracticeResumedBefore", data: true);
				modeloAceptoPracticar(esStart: false, esResume: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private void modeloAceptoPracticar(bool esStart, bool esResume)
		{
			MemoriaDeCharacterGeneralTemporal memoriaDeCharacterGeneralTemporal = RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaGeneralTemporalDeConversant();
			if (MemoriaDeCharacterBase.LeerDeepBoolean(memoriaDeCharacterGeneralTemporal, null, "PracticeTryingResume", defaultValue: false))
			{
				Debug.LogError("intentando comenzar a practicar dos veces");
				return;
			}
			Character mainNonPlayerCharacter = Actividad.running.mainNonPlayerCharacter;
			IFemaleCharacterPracticanteDeModelaje componentEnRoot = mainNonPlayerCharacter.GetComponentEnRoot<IFemaleCharacterPracticanteDeModelaje>();
			if (componentEnRoot == null || !componentEnRoot.sessionEsPracticable || componentEnRoot.completed)
			{
				Debug.LogError("session no es practicable o ya se completo, no deberia poder volver a intentar");
				return;
			}
			MemoriaDeCharacterBase.RegistrarDeep(memoriaDeCharacterGeneralTemporal, null, "PracticeTryingResume", data: true);
			ResumePracticaEstado estado = new ResumePracticaEstado
			{
				target = mainNonPlayerCharacter,
				targetMem = memoriaDeCharacterGeneralTemporal,
				practicante = componentEnRoot,
				esStart = esStart,
				esResume = esResume
			};
			GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, estado, mainNonPlayerCharacter, ResumePracticaRutine(estado), OnResumePracticaRutineEnd);
		}

		private void OnResumePracticaRutineEnd(ResumePracticaEstado estado, MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			MemoriaDeCharacterBase.RegistrarDeep(estado.targetMem, null, "PracticeTryingResume", data: false);
		}

		private IEnumerator ResumePracticaRutine(ResumePracticaEstado estado)
		{
			Transform animatorRootMotionTransform = estado.target.animatorRootMotionTransform;
			IInteraccionesDeCharacterFemenino interacciones = estado.target.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>();
			bool OnlyStrafe = false;
			float maxMagnitude = 1f;
			GoToScenaManager.GoTo GoTo = Singleton<GoToScenaManager>.instance.Obtener(estado.practicante.practiceGotoID);
			ICharacterNavegable navegable = estado.target.GetComponentEnRoot<ICharacterNavegable>();
			if (!Singleton<GoToScenaManager>.instance.IsOn(estado.practicante.practiceGotoID, animatorRootMotionTransform.position, animatorRootMotionTransform.rotation, null))
			{
				yield return null;
				Interaccion ejecutandose = interacciones.ObtenerFirstEjecutandosePrimaria()?.instancia;
				if (ejecutandose != null && ejecutandose.ejecutandose)
				{
					ejecutandose.Detener(force: true);
					while (ejecutandose.currentEstado.EstadosTimerWeigthPromedio() > 0f)
					{
						yield return null;
					}
				}
				yield return null;
				yield return null;
				Singleton<GoToScenaManager>.instance.NavTo(navegable, isTurnedAround: false, GoTo, maxMagnitude, 1f, OnlyStrafe);
				while (navegable.isGoingToNavite || navegable.isNavigating)
				{
					yield return null;
				}
			}
			if (Singleton<GoToScenaManager>.instance.IsOn(estado.practicante.practiceGotoID, animatorRootMotionTransform.position, animatorRootMotionTransform.rotation, null))
			{
				if (estado.practicante != null && estado.practicante.sessionEsPracticable && !estado.practicante.completed)
				{
					estado.practicante.Comenzar();
				}
				if (estado.esStart)
				{
					MemoriaDeCharacterBase.RegistrarDeep(estado.targetMem, null, "PracticeStared", data: true);
				}
				if (estado.esResume)
				{
					MemoriaDeCharacterBase.RegistrarDeep(estado.targetMem, null, "PracticeResumedBefore", data: true);
				}
			}
		}

		public static void SetContratoDeCarreraParaLvl1(ConsentPorGustosDeModelaje consentPorModelaje)
		{
			List<BuffOnMinFavorabilityValueArg.Data> list = new List<BuffOnMinFavorabilityValueArg.Data>();
			List<BuffOnMinFavorabilityValueArg.ExclusionData> list2 = new List<BuffOnMinFavorabilityValueArg.ExclusionData>();
			SetInclusionesDeFotografiasLvl1(list);
			SetExclusionesDeFotografiasLvl1(list2);
			SetExclusionesDeModelajeLvl1(list2);
			SetExclusionesDeLingerieLvl1_2(list2);
			SetExclusionesDeEroticTouchesLvl1_2_3(list2);
			SetExclusionesDePenetracionesLvl1_2_3_4(list2);
			consentPorModelaje.Change(list, list2);
		}

		public static void SetContratoDeCarreraParaLvl2(ConsentPorGustosDeModelaje consentPorModelaje)
		{
			List<BuffOnMinFavorabilityValueArg.Data> list = new List<BuffOnMinFavorabilityValueArg.Data>();
			List<BuffOnMinFavorabilityValueArg.ExclusionData> list2 = new List<BuffOnMinFavorabilityValueArg.ExclusionData>();
			SetInclusionesDeFotografiasLvl2(list);
			SetInclusionesDeModelajeLvl2(list);
			SetExclusionesDeFotografiasLvl2(list2);
			SetExclusionesDeModelajeLvl2(list2);
			SetExclusionesDeLingerieLvl1_2(list2);
			SetExclusionesDeEroticTouchesLvl1_2_3(list2);
			SetExclusionesDePenetracionesLvl1_2_3_4(list2);
			consentPorModelaje.Change(list, list2);
		}

		public static void SetContratoDeCarreraParaLvl3(ConsentPorGustosDeModelaje consentPorModelaje)
		{
			List<BuffOnMinFavorabilityValueArg.Data> list = new List<BuffOnMinFavorabilityValueArg.Data>();
			List<BuffOnMinFavorabilityValueArg.ExclusionData> list2 = new List<BuffOnMinFavorabilityValueArg.ExclusionData>();
			SetInclusionesDeFotografiasLvl3(list);
			SetInclusionesDeModelajeLvl3(list);
			SetInclusionesDeLingerieLvl3(list);
			SetExclusionesDeFotografiasLvl3(list2);
			SetExclusionesDeModelajeLvl3(list2);
			SetExclusionesDeLingerieLvl3(list2);
			SetExclusionesDeEroticTouchesLvl1_2_3(list2);
			SetExclusionesDePenetracionesLvl1_2_3_4(list2);
			consentPorModelaje.Change(list, list2);
		}

		public static void SetContratoDeCarreraParaLvl4(ConsentPorGustosDeModelaje consentPorModelaje)
		{
			List<BuffOnMinFavorabilityValueArg.Data> list = new List<BuffOnMinFavorabilityValueArg.Data>();
			List<BuffOnMinFavorabilityValueArg.ExclusionData> list2 = new List<BuffOnMinFavorabilityValueArg.ExclusionData>();
			SetInclusionesDeFotografiasLvl4(list);
			SetInclusionesDeModelajeLvl4(list);
			SetInclusionesDeLingerieLvl4(list);
			SetInclusionesDeEroticTouchesLvl4(list);
			SetExclusionesDeFotografiasLvl4(list2);
			SetExclusionesDeModelajeLvl4(list2);
			SetExclusionesDeLingerieLvl4(list2);
			SetExclusionesDeEroticTouchesLvl4(list2);
			SetExclusionesDePenetracionesLvl1_2_3_4(list2);
			consentPorModelaje.Change(list, list2);
		}

		public bool ModeloActualInteresadaEnModelaje()
		{
			try
			{
				Personalidad personalidad = RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic();
				if (personalidad.InterestedInEroticModeling(out var _))
				{
					return false;
				}
				if (personalidad.InterestedInLingerieModeling(out var _))
				{
					return false;
				}
				float modelingScore;
				return personalidad.InterestedInModeling(out modelingScore);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ModeloActualInteresadaEnModelajeUnder()
		{
			try
			{
				Personalidad personalidad = RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic();
				if (personalidad.InterestedInEroticModeling(out var _))
				{
					return false;
				}
				float lingerieModelingScore;
				return personalidad.InterestedInLingerieModeling(out lingerieModelingScore);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ModeloActualInteresadaEnModelajeEro()
		{
			try
			{
				float eroticModelingScore;
				return RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic().InterestedInEroticModeling(out eroticModelingScore);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ModeloHabloSobreTipoDeModelaje()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				return MemoriaDeSMAModelosFemeninas.HabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, asString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void AceptoModelajeFotografias()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				SetContratoDeCarreraParaLvl1(character.GetComponentInChildren<ConsentPorGustosDeModelaje>());
				MemoriaDeSMAModelosFemeninas.RegistrarHabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void AceptoModelaje()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				SetContratoDeCarreraParaLvl2(character.GetComponentInChildren<ConsentPorGustosDeModelaje>());
				MemoriaDeSMAModelosFemeninas.RegistrarHabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void AceptoModelajeUndies()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				SetContratoDeCarreraParaLvl3(character.GetComponentInChildren<ConsentPorGustosDeModelaje>());
				MemoriaDeSMAModelosFemeninas.RegistrarHabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoLingerie(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void AceptoModelajeEro()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				SetContratoDeCarreraParaLvl4(character.GetComponentInChildren<ConsentPorGustosDeModelaje>());
				MemoriaDeSMAModelosFemeninas.RegistrarHabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoLingerie(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoErotico(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public int ModeloQuierePasarDeModelajeFotograficoAModelajePoses()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				ConsentNecesario componentInChildren = character.GetComponentInChildren<ConsentNecesario>();
				FemaleCharacterModelo componentInChildren2 = character.GetComponentInChildren<FemaleCharacterModelo>();
				List<BuffOnMinFavorabilityValueArg.Data> list = new List<BuffOnMinFavorabilityValueArg.Data>();
				SetInclusionesDeFotografiasLvl2(list);
				SetInclusionesDeModelajeLvl2(list);
				float maxConsentNecesarioParaInteraccion = GetMaxConsentNecesarioParaInteraccion(componentInChildren, list);
				if (componentInChildren.consentToHero.valorNoLimitado >= maxConsentNecesarioParaInteraccion * 1.001f)
				{
					return 1;
				}
				float modelingExp = componentInChildren2.GetModelingExp();
				if (modelingExp >= 2f)
				{
					return 1;
				}
				if (modelingExp >= 1f)
				{
					return 0;
				}
				return -1;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return -1;
			}
		}

		public int ModeloQuierePasarDeModelajePosesAModelajeUndies()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				ConsentNecesario componentInChildren = character.GetComponentInChildren<ConsentNecesario>();
				FemaleCharacterModelo componentInChildren2 = character.GetComponentInChildren<FemaleCharacterModelo>();
				List<BuffOnMinFavorabilityValueArg.Data> list = new List<BuffOnMinFavorabilityValueArg.Data>();
				SetInclusionesDeFotografiasLvl3(list);
				SetInclusionesDeModelajeLvl3(list);
				SetInclusionesDeLingerieLvl3(list);
				float maxConsentNecesarioParaInteraccion = GetMaxConsentNecesarioParaInteraccion(componentInChildren, list);
				if (componentInChildren.consentToHero.valorNoLimitado >= maxConsentNecesarioParaInteraccion * 1.001f)
				{
					return 1;
				}
				float modelingExp = componentInChildren2.GetModelingExp();
				if (modelingExp >= 3f)
				{
					return 1;
				}
				if (modelingExp >= 2f)
				{
					return 0;
				}
				return -1;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return -1;
			}
		}

		public int ModeloQuierePasarDeModelajeUndiesAModelajeEro()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				ConsentNecesario componentInChildren = character.GetComponentInChildren<ConsentNecesario>();
				FemaleCharacterModelo componentInChildren2 = character.GetComponentInChildren<FemaleCharacterModelo>();
				List<BuffOnMinFavorabilityValueArg.Data> list = new List<BuffOnMinFavorabilityValueArg.Data>();
				SetInclusionesDeFotografiasLvl4(list);
				SetInclusionesDeModelajeLvl4(list);
				SetInclusionesDeLingerieLvl4(list);
				SetInclusionesDeEroticTouchesLvl4(list);
				float maxConsentNecesarioParaInteraccion = GetMaxConsentNecesarioParaInteraccion(componentInChildren, list);
				if (componentInChildren.consentToHero.valorNoLimitado >= maxConsentNecesarioParaInteraccion * 1.001f)
				{
					return 1;
				}
				float modelingExp = componentInChildren2.GetModelingExp();
				if (modelingExp >= 4f)
				{
					return 1;
				}
				if (modelingExp >= 3f)
				{
					return 0;
				}
				return -1;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return -1;
			}
		}

		public void AceptoAvanzarModelajeFotografiasAPoses()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				SetContratoDeCarreraParaLvl2(character.GetComponentInChildren<ConsentPorGustosDeModelaje>());
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void AceptoAvanzarModelajePoseAUndies()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				SetContratoDeCarreraParaLvl3(character.GetComponentInChildren<ConsentPorGustosDeModelaje>());
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoLingerie(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void AceptoAvanzarModelajeUndiesAEro()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				SetContratoDeCarreraParaLvl4(character.GetComponentInChildren<ConsentPorGustosDeModelaje>());
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoLingerie(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoErotico(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void ResgistrarPreguntoModelajeFotosAPoses()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				Guid id = Guid.Parse(asString);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString), null, "TalkedAboutPicsToPoses", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void ResgistrarPreguntoModelajePosesAUndies()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				Guid id = Guid.Parse(asString);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString), null, "TalkedAboutPosesToUndies", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void ResgistrarPreguntoModelajeUndiesAEro()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				Guid id = Guid.Parse(asString);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				MemoriaDeCharacterBase.RegistrarDeep(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString), null, "TalkedAboutUndiesToEro", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public float ModeloActualInteresadaEnModelajeScore()
		{
			try
			{
				RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic().InterestedInModeling(out var modelingScore);
				return modelingScore;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public float ModeloActualInteresadaEnModelajeUnderScore()
		{
			try
			{
				RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic().InterestedInLingerieModeling(out var lingerieModelingScore);
				return lingerieModelingScore;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public float ModeloActualInteresadaEnModelajeEroScore()
		{
			try
			{
				RegistroDeFuncionesDeAI.PersonalidadDeConversantStatic().InterestedInEroticModeling(out var eroticModelingScore);
				return eroticModelingScore;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public bool YaPreguntoModelajeFotosAPoses()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				Guid id = Guid.Parse(asString);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				return MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString), null, "TalkedAboutPicsToPoses", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool YaPreguntoModelajePosesAUndies()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				Guid id = Guid.Parse(asString);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				return MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString), null, "TalkedAboutPosesToUndies", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool YaPreguntoModelajeUndiesAEro()
		{
			try
			{
				string asString = DialogueLua.GetVariable("ConversantID").AsString;
				Guid id = Guid.Parse(asString);
				Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				return MemoriaDeCharacterBase.LeerDeepBoolean(RegistroDeFuncionesDeCharacterMemoria.ObtenerMemoriaDeCharacterGeneralPermanente(asString), null, "TalkedAboutUndiesToEro", defaultValue: false);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		private static void SetInclusionesDeFotografiasLvl1(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.ojos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.ojos,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
		}

		private static void SetExclusionesDeFotografiasLvl1(List<BuffOnMinFavorabilityValueArg.ExclusionData> exclusiones)
		{
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.ojos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.pene,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.semen,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
		}

		private static void SetInclusionesDeFotografiasLvl2(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.ojos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.ojos,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
		}

		private static void SetExclusionesDeFotografiasLvl2(List<BuffOnMinFavorabilityValueArg.ExclusionData> exclusiones)
		{
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.ojos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.pene,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.semen,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
		}

		private static void SetInclusionesDeFotografiasLvl3(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.ojos,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.ojos,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
		}

		private static void SetExclusionesDeFotografiasLvl3(List<BuffOnMinFavorabilityValueArg.ExclusionData> exclusiones)
		{
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.pene,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
			exclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.001f,
				tipo = TipoDeEstimulo.visual,
				direccion = DireccionDeEstimulo.dada,
				estiulante = ParteQuePuedeEstimular.semen,
				estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos }
			});
		}

		private static void SetInclusionesDeFotografiasLvl4(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			SetInclusionesDeFotografiasLvl3(inclusiones);
		}

		private static void SetExclusionesDeFotografiasLvl4(List<BuffOnMinFavorabilityValueArg.ExclusionData> exclusiones)
		{
			SetExclusionesDeFotografiasLvl3(exclusiones);
		}

		private static void SetExclusionesDeModelajeLvl1(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.peticionEjecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.guiandoBone,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.manipulandoBone,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
		}

		private static void SetInclusionesDeModelajeLvl2(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.peticionEjecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.guiandoBone,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
		}

		private static void SetExclusionesDeModelajeLvl2(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.peticionEjecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.manipulandoBone,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
		}

		private static void SetInclusionesDeModelajeLvl3(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.peticionEjecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.guiandoBone,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
		}

		private static void SetExclusionesDeModelajeLvl3(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.peticionEjecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.002f,
				tipo = TipoDeEstimulo.manipulandoBone,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
		}

		private static void SetInclusionesDeModelajeLvl4(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.peticionEjecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.ejecucionDePose,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.guiandoBone,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.manipulandoBone,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
		}

		private static void SetExclusionesDeModelajeLvl4(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
		}

		private static void SetExclusionesDeLingerieLvl1_2(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.003f,
				tipo = TipoDeEstimulo.peticionDesvestidura,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.003f,
				tipo = TipoDeEstimulo.desvestidura,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
		}

		private static void SetInclusionesDeLingerieLvl3(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.peticionDesvestidura,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
		}

		private static void SetExclusionesDeLingerieLvl3(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.003f,
				tipo = TipoDeEstimulo.peticionDesvestidura,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.003f,
				tipo = TipoDeEstimulo.desvestidura,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteVisual()
					select p).ToArray()
			});
		}

		private static void SetInclusionesDeLingerieLvl4(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.peticionDesvestidura,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.desvestidura,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
		}

		private static void SetExclusionesDeLingerieLvl4(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.003f,
				tipo = TipoDeEstimulo.desvestidura,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsMuyPrivadaSocialmenteVisual()
					select p).ToArray()
			});
		}

		private static void SetExclusionesDeEroticTouchesLvl1_2_3(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.torzo,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.piernas,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.pene,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.dedo,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.semen,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.lengua,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
		}

		private static void SetInclusionesDeEroticTouchesLvl4(List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsPrivadaSocialmenteTactil()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.torzo,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsPrivadaSocialmenteTactil()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.Data
			{
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.piernas,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where !p.EsPrivadaSocialmenteTactil()
					select p).ToArray()
			});
		}

		private static void SetExclusionesDeEroticTouchesLvl4(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.manos,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteTactil()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.torzo,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteTactil()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.piernas,
				estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.EsPrivadaSocialmenteTactil()
					select p).ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.pene,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.dedo,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.semen,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.boca,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.004f,
				tipo = TipoDeEstimulo.tactil,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.lengua,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
		}

		private static void SetExclusionesDePenetracionesLvl1_2_3_4(List<BuffOnMinFavorabilityValueArg.ExclusionData> inclusiones)
		{
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.005f,
				tipo = TipoDeEstimulo.coital,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.noEspecificada,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.005f,
				tipo = TipoDeEstimulo.coital,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.pene,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.005f,
				tipo = TipoDeEstimulo.coital,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.propSexToy,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.005f,
				tipo = TipoDeEstimulo.coital,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.lengua,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.005f,
				tipo = TipoDeEstimulo.coital,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.semen,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
			inclusiones.Add(new BuffOnMinFavorabilityValueArg.ExclusionData
			{
				weight = 1.005f,
				tipo = TipoDeEstimulo.coital,
				direccion = DireccionDeEstimulo.recibida,
				estiulante = ParteQuePuedeEstimular.dedo,
				estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
			});
		}

		private static float GetMaxConsentNecesarioParaInteraccion(ConsentNecesario consentNecesario, List<BuffOnMinFavorabilityValueArg.Data> inclusiones)
		{
			float num = float.MinValue;
			EmocionesFemeninasValues emptyValid = EmocionesFemeninasValues.emptyValid;
			for (int i = 0; i < inclusiones.Count; i++)
			{
				BuffOnMinFavorabilityValueArg.Data data = inclusiones[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					ParteDelCuerpoHumano estimulada = data.estimuladas[j];
					float num2 = consentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.buff, data.tipo, data.direccion, estimulada, data.estiulante, emptyValid);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}
	}
}
