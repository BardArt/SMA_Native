using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Modelaje.DialogueSystem.Funciones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores
{
	public sealed class ConsentPorGustosDeModelaje : CustomUpdatedMonobehaviourBase
	{
		private ConsentToHero m_ConsentToHero;

		private BuffDeCharacter m_BuffDeCharacter;

		private Character m_Character;

		private CoroutineCapsule m_checkFatigueChangesCoroutine;

		private CoroutineCapsule m_UpdateContractConstantCoroutine;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConsentToHero = this.GetComponentEnRoot<ConsentToHero>();
			if (m_ConsentToHero == null)
			{
				throw new ArgumentNullException("m_ConsentToHero", "m_ConsentToHero null reference.");
			}
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_BuffDeCharacter = this.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			m_checkFatigueChangesCoroutine = new CoroutineCapsule(CheckFatigueChangesRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			m_UpdateContractConstantCoroutine = new CoroutineCapsule(UpdateContractConstantementeRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			SetYieldStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_Character.isBinded)
			{
				yield return null;
			}
			while (!m_BuffDeCharacter.isStared)
			{
				yield return null;
			}
			yield return UpdateContratoIfValidRutine(waitForActivity: true);
		}

		private IEnumerator UpdateContratoIfValidRutine(bool waitForActivity)
		{
			Remove();
			if (waitForActivity)
			{
				while (!Singleton<ActividadesManager>.IsInScene)
				{
					yield return null;
				}
				while (Singleton<ActividadesManager>.instance.current == null)
				{
					yield return null;
				}
			}
			IModelingActivity modelingActivity = (Singleton<ActividadesManager>.IsInScene ? (Singleton<ActividadesManager>.instance.current as IModelingActivity) : null);
			if (modelingActivity != null && modelingActivity.requireModelingContract)
			{
				updateContrato();
			}
		}

		public void ForzeUpdateContrato()
		{
			if (base.isStared)
			{
				updateContrato();
			}
		}

		private void updateContrato()
		{
			MemoriaJson instance = GlobalSingletonV2<MemoriaJson>.instance;
			if (MemoriaDeSMAModelosFemeninas.AceptoErotico(instance, m_Character.ID_UnicoString))
			{
				RegistroDeFuncionesDeModelaje.SetContratoDeCarreraParaLvl4(this);
			}
			else if (MemoriaDeSMAModelosFemeninas.AceptoLingerie(instance, m_Character.ID_UnicoString))
			{
				RegistroDeFuncionesDeModelaje.SetContratoDeCarreraParaLvl3(this);
			}
			else if (MemoriaDeSMAModelosFemeninas.AceptoModelar(instance, m_Character.ID_UnicoString))
			{
				RegistroDeFuncionesDeModelaje.SetContratoDeCarreraParaLvl2(this);
			}
			else if (MemoriaDeSMAModelosFemeninas.AceptoFotografias(instance, m_Character.ID_UnicoString))
			{
				RegistroDeFuncionesDeModelaje.SetContratoDeCarreraParaLvl1(this);
			}
		}

		private IEnumerator UpdateContractConstantementeRutine()
		{
			while (!base.isStared)
			{
				yield return null;
			}
			WaitForSeconds w = new WaitForSeconds(5f);
			while (true)
			{
				yield return w;
				yield return UpdateContratoIfValidRutine(waitForActivity: false);
			}
		}

		private IEnumerator CheckFatigueChangesRutine()
		{
			while (!base.isStared)
			{
				yield return null;
			}
			float sFatigue = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, m_Character.ID_UnicoString, 1f);
			WaitForSeconds w = new WaitForSeconds(1.5f);
			while (true)
			{
				yield return w;
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, m_Character.ID_UnicoString, 1f);
				if (!sFatigue.AlmostEqualV2(applyableFatigueMod, 0.01f))
				{
					sFatigue = applyableFatigueMod;
					yield return UpdateContratoIfValidRutine(waitForActivity: false);
				}
			}
		}

		public void Change(IReadOnlyList<IDataOfInteractionArg> inclusiones, IReadOnlyList<IDataExlusiveOfInteractionArg> exclusiones)
		{
			ChangeMinConsentTo(inclusiones, exclusiones);
			ChangeDeshieloToMax(inclusiones);
		}

		private void Remove()
		{
			string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.DeshieloByModelingCareerChoice", string.Empty);
			m_BuffDeCharacter.eventos.Remove(eventoID);
			string eventoID2 = BuffMap.GenerateBuffID("Tvalle.Buff.MinFavorabilityByModelingCareerChoice", string.Empty);
			m_BuffDeCharacter.eventos.Remove(eventoID2);
		}

		private void ChangeDeshieloToMax(IReadOnlyList<IDataOfInteractionArg> inclusiones)
		{
			string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.DeshieloByModelingCareerChoice", string.Empty);
			m_BuffDeCharacter.eventos.Remove(eventoID);
			BuffMap map = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.DeshieloByModelingCareerChoice");
			if (map == null)
			{
				Debug.LogException(new ArgumentNullException("map", "map null reference."));
			}
			Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnDeshieloDeEstimuloEnPartesArg>(efecto.argumentoID, out var instance))
			{
				Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
			instance.value = 100f;
			instance.InyectData(inclusiones);
			BuffEvento eventoBuff = map.GetEventoBuff(Singleton<TiempoDeJuego>.instance.now, string.Empty, instance);
			if (eventoBuff == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
			}
			m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
		}

		private void ChangeMinConsentTo(IReadOnlyList<IDataOfInteractionArg> inclusiones, IReadOnlyList<IDataExlusiveOfInteractionArg> exclusiones)
		{
			string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.MinFavorabilityByModelingCareerChoice", string.Empty);
			m_BuffDeCharacter.eventos.Remove(eventoID);
			BuffMap map = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.MinFavorabilityByModelingCareerChoice");
			if (map == null)
			{
				Debug.LogException(new ArgumentNullException("map", "map null reference."));
			}
			Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnMinFavorabilityValueArg>(efecto.argumentoID, out var instance))
			{
				Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
			instance.InyectData(inclusiones);
			instance.InyectExclusiveData(exclusiones);
			instance.force = true;
			instance.contexto = ConsentNecesario.Contexto.rol;
			instance.changedByFatigue = true;
			DisplayableBuff eventoBuff = map.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, string.Empty, instance);
			if (eventoBuff == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
			}
			eventoBuff.showSmallMsgOnApplied = false;
			eventoBuff.showSmallMsgOnEnd = false;
			eventoBuff.showSmallMsgOnStart = false;
			m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
		}

		[Obsolete("usar el otro metodo q crea buff", true)]
		public void Cambiar(float valor)
		{
		}
	}
}
