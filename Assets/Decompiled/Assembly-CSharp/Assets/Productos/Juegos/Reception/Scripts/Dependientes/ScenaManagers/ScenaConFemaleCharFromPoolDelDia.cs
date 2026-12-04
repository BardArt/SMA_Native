using System;
using System.Linq;
using Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Genetica;
using Assets.TValle.Pro.Entrevista.Tiempo.Runtime.Genetica;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.ScenaManagers
{
	[Obsolete("", true)]
	public class ScenaConFemaleCharFromPoolDelDia : EntrevistaConFemale
	{
		[Serializable]
		public class ConfigDePiscinas
		{
			public bool loadFromPool;
		}

		[Header("-> Entrevista con Pool Female Characteres <-")]
		public ConfigDePiscinas configDePiscinas = new ConfigDePiscinas();

		[SerializeField]
		private int femaleCharacterEnScenaLvl;

		[ReadOnlyUI]
		[SerializeField]
		private PiscinaDeNpcsManager piscinaManager;

		[ReadOnlyUI]
		[SerializeField]
		private EventoDiarioHorario m_currentEvento;

		public int currentFemaleCharacterLvl => femaleCharacterEnScenaLvl;

		public PiscinaDeNpcsManager currentPiscinaManager => piscinaManager;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void OnScenaAndFemaleCharacterLoaded(LoadSceneMode loadSceneMode, FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			base.OnScenaAndFemaleCharacterLoaded(loadSceneMode, characterEnScena, rootForManagerLogicInCharacter);
			if (configDePiscinas.loadFromPool)
			{
				LoadSujetoFromPool(characterEnScena, rootForManagerLogicInCharacter);
			}
		}

		public virtual void LoadSujetoFromPool(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			piscinaManager = Singleton<PiscinaDeCampaingActual>.instance.ObtenerPiscinaDeCurrentEvento(forzar: true, out m_currentEvento);
			if (piscinaManager == null)
			{
				throw new ArgumentNullException("piscinaManager", "piscinaManager null reference.");
			}
			string npcSlectedByPlayer = PlayerPrefs.GetString("SelectedNPCFromCampaing");
			ISujetoIdentificableNpc sujetoIdentificableNpc = (ISujetoIdentificableNpc)piscinaManager.NPCs.FirstOrDefault((UnityEngine.Object n) => ((ISujetoIdentificableNpc)n).NpcID.ToString() == npcSlectedByPlayer);
			if (sujetoIdentificableNpc == null)
			{
				sujetoIdentificableNpc = piscinaManager.ObtenerSujetoAleatorioAgrupadoNonInterviewedHigherRated();
				if (sujetoIdentificableNpc == null)
				{
					sujetoIdentificableNpc = piscinaManager.ObtenerSujetoNonInterviewed();
				}
			}
			if (sujetoIdentificableNpc == null)
			{
				throw new ArgumentNullException("npc", "npc null reference.");
			}
			femaleCharacterEnScenaLvl = ((sujetoIdentificableNpc as ISujetoNivel)?.nivel).GetValueOrDefault();
			LoaderDeNpcFemeninos.Load(characterEnScena, sujetoIdentificableNpc, updateNombrables: false, GlobalSingletonV2<MemoriaJson>.instance);
			rootForManagerLogicInCharacter.GetComponentNotNull<PiscinaNpcDeSujetoComponent>().Bind(piscinaManager, sujetoIdentificableNpc as SujetoIdentificableNpcAlteradoresFemeninos);
			GlobalUpdater.instancia.Invokar(delegate
			{
				characterEnScena?.GetComponentInChildren<AutoRatingFemaleLogic>()?.DoAutoRating();
			}, 1f);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Re Add Conversaciones",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			AddConversaciones();
		}
	}
}
