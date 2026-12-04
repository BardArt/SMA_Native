using System;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class EntrevistaConFemaleCharacter : ActividadConMaleAndFemaleCharacter, IModelingPracticeActivity, IModelingActivity
	{
		public delegate void FemalePresenciaChangedHandler(FemalePresencia last, FemalePresencia current, EntrevistaConFemaleCharacter sender);

		public enum FemalePresencia
		{
			presente,
			retiradaPorUserInteresado,
			retiradaPorUserNoInteresado,
			retiradaPorSiMismaDolor,
			retiradaPorSiMismaRabia,
			retiradaPorSiMismaDecepcion,
			retiradaPorSiMismaArousal,
			retiradaAOtraAgencia,
			retiradaPorSiMismaMiedo,
			retiradaPorUser
		}

		[Header("-> Entrevista Con Female Characteres <-")]
		[SerializeField]
		[ReadOnlyUI]
		private FemalePresencia m_LastFemalePresencia;

		private ModificadorDeBool m_ownPuedeConversarModificador;

		private ConsentNecesario m_ConcentNecesarioDeFemale;

		[SerializeField]
		[ReadOnlyUI]
		private EntrevistaConFemaleCharacterConfigAndData m_EntrevistaConFemaleCharacterConfigAndData;

		public FemalePresencia femalePresencia
		{
			get
			{
				return m_EntrevistaConFemaleCharacterConfigAndData.femalePresencia;
			}
			set
			{
				m_EntrevistaConFemaleCharacterConfigAndData.femalePresencia = value;
			}
		}

		public virtual bool showProgress => true;

		public virtual bool showProgressOnlyIfGameObjectivesIsShowing => false;

		public virtual bool showProgressOnlyIfDefaultGoto => true;

		public virtual float maxSessionModelingExpGain => -1f;

		public virtual bool conversationOnProgressCompleted => true;

		public virtual bool showProgressOnlyIfModelIsInPractice => true;

		public abstract string practiceGotoID { get; }

		public bool alwaysPractice => false;

		public virtual bool requireModelingContract => true;

		public event FemalePresenciaChangedHandler femalePresenciaChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_EntrevistaConFemaleCharacterConfigAndData = GetComponentInChildren<EntrevistaConFemaleCharacterConfigAndData>();
			if (m_EntrevistaConFemaleCharacterConfigAndData == null)
			{
				throw new ArgumentNullException("m_EntrevistaConFemaleCharacterConfigAndData", "m_EntrevistaConFemaleCharacterConfigAndData null reference.");
			}
			m_LastFemalePresencia = m_EntrevistaConFemaleCharacterConfigAndData.femalePresencia;
		}

		protected override void OnCharacterLoaded()
		{
			m_EntrevistaConFemaleCharacterConfigAndData.femalePresencia = FemalePresencia.presente;
		}

		protected override void OnScenaAndFemaleCharacterLoaded(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			m_ConcentNecesarioDeFemale = base.currentFemaleCharacter.GetComponentInChildren<ConsentNecesario>();
			if (m_ConcentNecesarioDeFemale == null)
			{
				throw new ArgumentNullException("m_ConcentNecesarioDeFemale", "m_ConcentNecesarioDeFemale null reference.");
			}
			m_ownPuedeConversarModificador?.TryRemoverDeOwner();
			m_ownPuedeConversarModificador = base.puedeConversarModificable.ObtenerModificadorNotNull(this);
		}

		public override void AfterAnimationsUpdate()
		{
			if (m_EntrevistaConFemaleCharacterConfigAndData.femalePresencia != m_LastFemalePresencia)
			{
				FemalePresencia lastFemalePresencia = m_LastFemalePresencia;
				m_LastFemalePresencia = m_EntrevistaConFemaleCharacterConfigAndData.femalePresencia;
				OnPresenciaChanged(lastFemalePresencia);
			}
		}

		private void OnPresenciaChanged(FemalePresencia last)
		{
			this.femalePresenciaChanged?.Invoke(last, m_EntrevistaConFemaleCharacterConfigAndData.femalePresencia, this);
			if (m_EntrevistaConFemaleCharacterConfigAndData.femalePresencia != FemalePresencia.presente)
			{
				OnPresenciaNoPresente();
			}
		}

		private void OnPresenciaNoPresente()
		{
			MaleCharInterpretacionesMemory maleCharInterpretacionesMemory = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<MaleCharInterpretacionesMemory>();
			if (maleCharInterpretacionesMemory != null)
			{
				InterpretadorDeFemales componentEnRoot = base.currentFemaleCharacter.GetComponentEnRoot<InterpretadorDeFemales>();
				if (componentEnRoot != null)
				{
					componentEnRoot.Interpretar();
					maleCharInterpretacionesMemory.RegistrarInterpretacion(base.currentFemaleCharacter, ref componentEnRoot.interpretacion);
				}
			}
			else
			{
				Debug.LogWarning("No existe memoria de interpretacion, los desblockeadores de agecnias no funcionaran");
			}
			if (m_EntrevistaConFemaleCharacterConfigAndData.femalePuedeRetirarse)
			{
				OnFemaleRetirandose();
				m_ownPuedeConversarModificador.valor.valor = false;
				CameraFade.FadeOutMain(1f);
				GlobalUpdater.instancia.Invokar(delegate
				{
					base.currentFemaleCharacter.gameObject.SetActive(value: false);
				}, 1.1f);
				GlobalUpdater.instancia.Invokar(delegate
				{
					CameraFade.FadeInMain(1f);
				}, 1.2f);
			}
		}

		protected virtual void OnFemaleRetirandose()
		{
		}
	}
}
