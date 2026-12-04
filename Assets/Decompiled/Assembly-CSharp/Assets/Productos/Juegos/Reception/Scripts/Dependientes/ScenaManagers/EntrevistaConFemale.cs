using System;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.ScenaManagers
{
	public class EntrevistaConFemale : ScenaConFemaleChar
	{
		public delegate void FemalePresenciaChangedHandler(FemalePresencia last, FemalePresencia current, EntrevistaConFemale sender);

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
			retiradaPorSiMismaMiedo
		}

		[Header("-> Entrevista Con Female Characteres <-")]
		public bool femalePuedeRetirarse = true;

		public FemalePresencia femalePresencia;

		private FemalePresencia m_LastFemalePresencia;

		[NonSerialized]
		[Obsolete("", true)]
		public float modCoitalRecibido = 1f;

		[NonSerialized]
		[Obsolete("", true)]
		public float modTactilRecibido = 1f;

		[NonSerialized]
		[Obsolete("", true)]
		public float modVisualRecibido = 1f;

		[NonSerialized]
		[Obsolete("", true)]
		public float modVisualDada = 1f;

		[SerializeField]
		private ModificadorDeBool m_ownPuedeConversarModificador;

		private ConsentNecesario m_ConcentNecesarioDeFemale;

		public override int updateEvent1Index => 6;

		public event FemalePresenciaChangedHandler femalePresenciaChanged;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void OnAwake()
		{
			base.OnAwake();
			m_LastFemalePresencia = femalePresencia;
		}

		protected override void OnCharacterLoaded()
		{
			base.OnCharacterLoaded();
			femalePresencia = FemalePresencia.presente;
		}

		protected override void OnScenaAndFemaleCharacterLoaded(LoadSceneMode loadSceneMode, FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			base.OnScenaAndFemaleCharacterLoaded(loadSceneMode, characterEnScena, rootForManagerLogicInCharacter);
			m_ConcentNecesarioDeFemale = base.currentFemaleCharacter.GetComponentInChildren<ConsentNecesario>();
			if (m_ConcentNecesarioDeFemale == null)
			{
				throw new ArgumentNullException("m_ConcentNecesarioDeFemale", "m_ConcentNecesarioDeFemale null reference.");
			}
			m_ownPuedeConversarModificador?.TryRemoverDeOwner();
			m_ownPuedeConversarModificador = base.puedeConversarModificable.ObtenerModificadorNotNull(this);
		}

		public override void OnUpdateEvent1()
		{
			if (femalePresencia != m_LastFemalePresencia)
			{
				FemalePresencia lastFemalePresencia = m_LastFemalePresencia;
				m_LastFemalePresencia = femalePresencia;
				OnPresenciaChanged(lastFemalePresencia);
			}
		}

		private void OnPresenciaChanged(FemalePresencia last)
		{
			this.femalePresenciaChanged?.Invoke(last, femalePresencia, this);
			if (femalePresencia != FemalePresencia.presente)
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
			if (femalePuedeRetirarse)
			{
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
	}
}
