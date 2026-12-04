using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.Base.CustomMonoBehaviours.Runtime;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Ropa;
using Assets.TValle.BeachGirl.Runtime.Camaras;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Trabajos;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.Menus.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.UI;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers.GoTo;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen.Heredacion;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Globales;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.UI;
using Battlehub.RTCommon;
using PixelCrushers.DialogueSystem;
using RootMotion.Dynamics;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs
{
	public class SpaJob : TValleSMAJob, ISMAJob, RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner
	{
		[Serializable]
		internal class PhaseEndCountDown
		{
			public float duration;

			public float startTime;

			public GlobalUpdater.Corrutina waitFor;

			[SerializeField]
			private bool m_flagedToStop;

			[SerializeField]
			private bool m_ended;

			public bool ended => m_ended;

			public bool flagedToStop => m_flagedToStop;

			public bool isWaitingForCorrutina
			{
				get
				{
					if (waitFor != null)
					{
						return !waitFor.finalizada;
					}
					return false;
				}
			}

			internal static void Replace(ref PhaseEndCountDown old, float duration)
			{
				if (old != null && !old.ended)
				{
					Debug.LogError("last PhaseEndCountDown was not finished");
				}
				old = new PhaseEndCountDown();
				old.duration = duration;
			}

			private PhaseEndCountDown()
			{
			}

			public void FlagToStop()
			{
				m_flagedToStop = true;
			}

			public void SetEnded()
			{
				m_ended = true;
				waitFor = null;
				m_flagedToStop = false;
			}
		}

		[Serializable]
		public class MassageRequestState
		{
			public bool finished;

			public ParteDelCuerpoHumano selected;

			public RegistroDeFuncionesDeTrabajosDeModelaje registro;

			public void Clear()
			{
				selected = ParteDelCuerpoHumano.vag;
				finished = false;
				registro = null;
			}
		}

		[Serializable]
		public class MassageHappySexRequestState
		{
			public bool finished;

			public bool massageAccepted;

			public bool happyAccepted;

			public bool sexAccepted;

			public ParteDelCuerpoHumano selected;

			public float analAceptance;

			public float vagAceptance;

			public float oralAceptance;

			public RegistroDeFuncionesDeTrabajosDeModelaje registro;

			public void Clear()
			{
				selected = ParteDelCuerpoHumano.vag;
				finished = false;
				registro = null;
				massageAccepted = false;
				happyAccepted = false;
				sexAccepted = false;
				analAceptance = 0f;
				vagAceptance = 0f;
				oralAceptance = 0f;
			}
		}

		public enum GamePlayEstadoEspecifico
		{
			None,
			introduciendo,
			enCelo,
			esperandoCamilla,
			esperandoRopaYCamilla,
			enPhase1,
			enPhase2,
			enPhase3,
			enPhase3Massage,
			enPhase3Happy,
			enPhase3Oral,
			enPhase3Sex,
			enPhase3SexInv,
			despachadoPorEmoNegativa,
			despachadoPorSatisfecho,
			despachadoPorTiempo,
			despachadoPorSex,
			retirando
		}

		public enum GamePlayEstadoGeneral
		{
			None,
			introduciendo,
			enCelo,
			esperandoRopaYCamilla,
			enPhase1,
			enPhase2,
			enPhase3,
			despachando,
			retirando
		}

		private JobWithClientDefaultMenuModel m_mainMenuModel;

		public const string clafGOTOID = "GOTO.Massage.Calf";

		public const string legsGOTOID = "GOTO.Massage.Legs";

		public const string groinGOTOID = "GOTO.Massage.Groin";

		public const string absGOTOID = "GOTO.Massage.Abs";

		public const string chestGOTOID = "GOTO.Massage.Chest";

		public const string sholdersGOTOID = "GOTO.Massage.Shoulders";

		public const string clafInterID = "tvalle.inter.massageFullBodyPose.Calf";

		public const string legsInterID = "tvalle.inter.massageFullBodyPose.Legs";

		public const string groinInterID = "tvalle.inter.massageFullBodyPose.Groin";

		public const string absInterID = "tvalle.inter.massageFullBodyPose.Abs";

		public const string chestInterID = "tvalle.inter.massageFullBodyPose.Chest";

		public const string sholdersInterID = "tvalle.inter.massageFullBodyPose.Shoulders";

		public const string maleOpenedLegsInterID = "tvalle.inter.MaleRestCamillaBigOpenLegs";

		public const string maleClosedLegsInterID = "tvalle.inter.MaleRestCamillaBigClosedLegs";

		public const string femaleCeloBocaArribaInterID = "tvalle.inter.massageFullBodyPose.CeloBocaArriba";

		public const string femaleCeloBocaAbajoInterID = "tvalle.inter.massageFullBodyPose.CeloBocaAbajo";

		public const string femaleCeloDoggyInterID = "tvalle.inter.massageFullBodyPose.CeloDoggy";

		public const string handJobGOTOID = "GOTO.camillaHandJob";

		public const string camillaHandJobInterID = "tvalle.inter.camillaHandJob";

		public const string oralGOTOID = "GOTO.Massage.CamillaBig.OnOral";

		public const string sexGOTOID = "GOTO.Massage.CamillaBig.OnSex";

		public const string sexInvGOTOID = "GOTO.Massage.CamillaBig.Inv.OnSex";

		public const string femCamillaMainOffGOTOID = "GOTO.Massage.CamillaMain.FemOff";

		public const string maleCamillaMainOffGOTOID = "GOTO.Massage.CamillaMain.MaleOff";

		public const string femCamillaBigOffGOTOID = "GOTO.Massage.CamillaBig.FemOff";

		public const string maleCamillaBigOnGOTOID = "GOTO.Massage.CamillaBig.MaleOn";

		public const string maleCamillaBigOffGOTOID = "GOTO.Massage.CamillaBig.MaleOff";

		public const string camillaMainID = "TValle.Camilla.Main";

		public const string camillaBigID = "TValle.Camilla.Big";

		[Header("DEBUG")]
		[SerializeField]
		private RecorridoDeMassgeOnMaleBody.Recorrido m_recorridoDEBUG;

		[SerializeField]
		private float m_velocidadDEBUG = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private bool isDebugging;

		[SerializeField]
		[ReadOnlyUI]
		private SpaDebugger m_SpaDebugger;

		private const float clientMaxMoney = 320f;

		private const float clientMinMoney = 80f;

		private const float maxTipTotalAmount_Massage = 60f;

		private const float maxTipTotalAmount_HandJob = 100f;

		private const float tipAmount = 7.5f;

		private const float initialMassageVelocity = 0.25f;

		private const float initialHandJobVelocity = 0.25f;

		private const string camillaInterName = "tvalle.inter.MaleRestCamilla";

		[SerializeField]
		private GamePlayEstadoEspecifico m_estadoEspecifico;

		[SerializeField]
		private GamePlayEstadoGeneral m_estadoGeneral;

		[SerializeField]
		private int m_clientsToGo;

		[SerializeField]
		private int m_clientsCount;

		[SerializeField]
		private MassageRequestState m_MassageRequestState = new MassageRequestState();

		[SerializeField]
		private MassageHappySexRequestState m_MassageHappySexRequestState = new MassageHappySexRequestState();

		private GlobalUpdater.Corrutina m_introduciendo;

		private GlobalUpdater.Corrutina m_enCelo;

		private GlobalUpdater.Corrutina m_esperandoCamilla;

		private GlobalUpdater.Corrutina m_esperandoRopaYCamilla;

		private GlobalUpdater.Corrutina m_enPhase1;

		private GlobalUpdater.Corrutina m_enPhase2;

		private GlobalUpdater.Corrutina m_enPhase3;

		private GlobalUpdater.Corrutina m_enPhase3Massage;

		private GlobalUpdater.Corrutina m_enPhase3Happy;

		private GlobalUpdater.Corrutina m_enPhase3AnySex;

		private GlobalUpdater.Corrutina m_despachadoPorEmoNegativa;

		private GlobalUpdater.Corrutina m_despachadoPorSatisfecho;

		private GlobalUpdater.Corrutina m_despachadoPorTiempo;

		private GlobalUpdater.Corrutina m_despachadoPorSex;

		private GlobalUpdater.Corrutina m_Retirar;

		public float massageDuration = 30f;

		public float happyDuration = 60f;

		public float oralDuration = 240f;

		public float sexDuration = 240f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentTipTotalAmount;

		[SerializeField]
		[ReadOnlyUI]
		private float m_totalJobTipTotalAmount;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_flagCantRestoreOutfit;

		[SerializeField]
		[ReadOnlyUI]
		private int despachadosPorEmoNegativa;

		[SerializeField]
		[ReadOnlyUI]
		private int despachadosPorSatisfecho;

		[SerializeField]
		[ReadOnlyUI]
		private int despachadosPorTiempo;

		[SerializeField]
		[ReadOnlyUI]
		private int despachadosPorSex;

		private List<Guid> m_clientsIDs = new List<Guid>();

		[SerializeField]
		[ReadOnlyUI]
		private RecorridoDeMassgeOnMaleBody.Recorrido m_lastSelectedRecorrido;

		private CoolDown m_TipCoolDonw = new CoolDown();

		[SerializeReference]
		private PhaseEndCountDown m_currentCountDown;

		[SerializeField]
		private List<GameplayObjectives.Objective> m_actividadObjectivesRequired = new List<GameplayObjectives.Objective>();

		[SerializeField]
		private List<GameplayObjectives.Objective> m_actividadObjectivesOptional = new List<GameplayObjectives.Objective>();

		private static readonly Dictionary<DisplayLocalizacion, string[]> textos = new Dictionary<DisplayLocalizacion, string[]>
		{
			{
				DisplayLocalizacion.US,
				new string[3] { "Lie down on the stretcher so the session can begin.", "Undress completely to allow for a proper full-body massage.", "Offer her tips during the massage. The more you tip, the more effort she will put into pleasing you." }
			},
			{
				DisplayLocalizacion.ES,
				new string[3] { "Acuéstate en la camilla para que pueda comenzar la sesión.", "Desnúdate por completo para permitir un masaje de cuerpo completo adecuado.", "Dale propinas durante el masaje. Cuanto más le des, más esfuerzo pondrá en complacerte." }
			},
			{
				DisplayLocalizacion.CH,
				new string[3] { "躺在床上，让按摩开始。", "完全脱掉衣服，以便进行完整的全身按摩。", "按摩期间给她小费。你给得越多，她就会越努力地取悦你。" }
			},
			{
				DisplayLocalizacion.TW,
				new string[3] { "躺在床上，讓按摩開始。", "完全脫掉衣服，以便進行完整的全身按摩。", "按摩期間給她小費。你給得越多，她就會越努力地取悅你。" }
			},
			{
				DisplayLocalizacion.RU,
				new string[3] { "Лягте на кушетку, чтобы начать сеанс.", "Полностью разденьтесь, чтобы можно было провести полноценный массаж всего тела.", "Давайте ей чаевые во время массажа. Чем больше вы дадите, тем больше усилий она будет прилагать, чтобы доставить вам удовольствие." }
			}
		};

		public override bool requiresModelingContract => false;

		public override bool alwaysDoModelingPractice => false;

		public override bool showModelingExpGainProgress => false;

		public override bool showModelingExpGainProgressOnlyIfGameObjectivesIsShowing => false;

		public override float maxModelingExpGainPerSession => 0.05f;

		public override string modelingPracticeGotoID => string.Empty;

		protected override bool tryToKeepScenesAlive => true;

		public override bool nonPlayerCharacterWillRememberPlayerCharacter => false;

		protected override SceneLoadOrder initialLoadOrder => SceneLoadOrder.Pre_Main_Lighting_Post;

		protected override float phoneAndCameraScreenEmissionModifier => 1f;

		private void SubscribeToRegistroDeFuncionesDeTrabajosDeModelaje(RegistroDeFuncionesDeTrabajosDeModelaje registro)
		{
			registro.AddListiner(this);
		}

		private void UnsubscribeToRegistroDeFuncionesDeTrabajosDeModelaje(RegistroDeFuncionesDeTrabajosDeModelaje registro)
		{
			registro.RemoveListiner(this);
		}

		private void OnHeroineLoaded_DEBUG()
		{
		}

		private void OnHeroLoaded_DEBUG()
		{
		}

		private void Update_DEBUG()
		{
		}

		public override IEnumerator DoStart()
		{
			base.gameObject.AddComponent<CheckRegistroDeFuncionesDeAI>();
			base.gameObject.AddComponent<CheckRegistroDeFuncionesDeTrabajosDeModelaje>();
			RegistroDeFuncionesDeTrabajosDeModelaje registro = CheckRegistroDeFunciones.TryGetRegistroDeFunciones<RegistroDeFuncionesDeTrabajosDeModelaje>();
			SubscribeToRegistroDeFuncionesDeTrabajosDeModelaje(registro);
			GoToScenaManager.GoTo femGOTO = Singleton<GoToScenaManager>.instance.Obtener("WelcomeWorker_GoTo");
			yield return ResetMainCamera();
			CameraFade.FadeOutMain(0.0001f);
			yield return LoadFemaleCharacter(m_mainNonPlayerCharacterID, femGOTO.transform.position, femGOTO.transform.forward, null, setAsMain: true);
			yield return null;
			Singleton<ActividadesManager>.instance.AddExtraComponentsAndConfigToNonPlayerCharacter();
			m_jobManager.GetPreferredTreatmentForClientsWeights(m_mainNonPlayerCharacterID, out var _, out var _, out var hardcore);
			MapaConjuntoDeRopa conjunto = ((!(hardcore > 0f)) ? AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto("spa.nursePantsAndShirt") : AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto("spa.tubeDress"));
			yield return AsyncSingleton<RopaParaAvatarUnificado>.TryIniciar();
			yield return AsyncSingleton<MaterialesParaRopa>.TryIniciar();
			yield return AsyncSingleton<ConjuntosDeRopa>.TryIniciar();
			yield return Singleton<ActividadesManager>.instance.SetOutfitAndWait(m_mainNonPlayerCharacterID, conjunto);
			AddMenus();
			m_clientsCount = (m_clientsToGo = 1 + base.lvl * 2);
			OnHeroineLoaded_DEBUG();
			m_jobManager.UI.showMenuKeyReleased += UI_showMenuKeyReleased;
		}

		private IEnumerator ResetMainCamera()
		{
			GoToScenaManager.GoTo maleGOTO = Singleton<GoToScenaManager>.instance.Obtener("WelcomeClient_GoTo");
			yield return CheckMainCamera();
			InstantiatedSingleton<MainCameraRig>.instance.transform.SetPositionAndRotation(maleGOTO.transform.position, maleGOTO.transform.rotation);
			InstantiatedSingleton<MainCameraRig>.instance.transform.position = InstantiatedSingleton<MainCameraRig>.instance.transform.position + new Vector3(0f, 2f, 0f);
		}

		public override IEnumerator Introduce()
		{
			Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<Deseos>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false).reduccionDeDeseosPorOrgasmosSumable.ObtenerModificadorNotNull(this).valor.valor = 0.5f;
			m_introduciendo = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, IntroduceToNewClientRutine(), OnEndedRutine);
			yield break;
		}

		private void AddMenus()
		{
			RadialMenusForActivities instance = AsyncSingleton<RadialMenusForActivities>.instance;
			Character component = m_jobManager.current.mainNonPlayerCharacter.GetComponent<Character>();
			IClickableSelectableTHSDonaItem clickableSelectableTHSDonaItem = instance.AddRadialMenu(component, "FAST_TIP");
			clickableSelectableTHSDonaItem.onOpcionClicked.AddListener(OnMenuTipClicked);
			((IGreyableTHSDonaItem)clickableSelectableTHSDonaItem).onCheckGreyOutEvent.AddListener(MenuTipIsGrayOut);
			IClickableSelectableTHSDonaItem clickableSelectableTHSDonaItem2 = instance.AddRadialMenu(component, "SPA_MOVE_ON");
			clickableSelectableTHSDonaItem2.onOpcionClicked.AddListener(OnMenuMoveOnPhaseClicked);
			((IGreyableTHSDonaItem)clickableSelectableTHSDonaItem2).onCheckGreyOutEvent.AddListener(MenuMoveOnIsGrayOut);
			IClickableSelectableTHSDonaItem clickableSelectableTHSDonaItem3 = instance.AddRadialMenu(component, "FAST_GUIDEHER");
			clickableSelectableTHSDonaItem3.onOpcionClicked.AddListener(OnMenuGuideHerClicked);
			((IGreyableTHSDonaItem)clickableSelectableTHSDonaItem3).onCheckGreyOutEvent.AddListener(MenuGuideHerIsGrayOut);
		}

		private void UI_showMenuKeyReleased(ISMAJobsUIManager obj)
		{
			if (!m_jobManager.UI.floatingMainMenuIsShowing)
			{
				m_jobManager.UI.DrawFloatingMainMenuPanel(GetMenuModel(), out var _, OnHided);
				if (m_jobManager.UI.floatingMainMenuIsShowing)
				{
					m_jobManager.UI.ShowCurrentJobSessionObjetives(show: true, force: false);
				}
			}
			else
			{
				m_jobManager.UI.CloseFloatingPanel();
				m_jobManager.UI.ShowCurrentJobSessionObjetives(show: false, force: false);
			}
		}

		private void OnHided()
		{
			m_jobManager.UI.ShowCurrentJobSessionObjetives(show: false, force: false);
		}

		private object GetMenuModel()
		{
			if (base.mainNonPlayerCharacter.gameObject.activeInHierarchy)
			{
				if (m_mainMenuModel == null)
				{
					m_mainMenuModel = new JobWithClientDefaultMenuModel();
					m_mainMenuModel.onShowModelInfo += M_mainMenuModel_onShowModelInfo;
					m_mainMenuModel.onShowClientInfo += M_mainMenuModel_onShowClientInfo;
					m_mainMenuModel.onLeave += M_mainMenuModel_onLeave;
				}
				return m_mainMenuModel;
			}
			throw new InvalidOperationException("si es job con cliente, la female no deberia retirarse, al menos en este job");
		}

		private void M_mainMenuModel_onLeave(JobWithClientDefaultMenuModel obj)
		{
			m_jobManager.UI.CloseFloatingPanel();
			AsyncSingleton<JobsManager>.instance.AbortCurrentJob();
		}

		private void M_mainMenuModel_onShowClientInfo(JobWithClientDefaultMenuModel obj)
		{
			m_jobManager.UI.CloseFloatingPanel();
			m_jobManager.UI.ShowMainPlayerCharacterInfo();
		}

		private void M_mainMenuModel_onShowModelInfo(JobWithClientDefaultMenuModel obj)
		{
			m_jobManager.UI.CloseFloatingPanel();
			m_jobManager.UI.ShowMainNonPlayerCharacterInfo();
		}

		public override void BeforeAnimationsUpdate()
		{
		}

		public override void AfterAnimationsUpdate()
		{
		}

		public override void BeforePhysicsUpdate()
		{
		}

		public override void AfterPhysicsUpdate()
		{
		}

		public override void BeforeAIUpdate()
		{
		}

		public override void AfterAIUpdate()
		{
			Update_DEBUG();
		}

		public override IEnumerator Conclude()
		{
			m_jobManager.UI.ShowCurrentJobSessionObjetives(show: false, force: true);
			base.isAborted = base.isAborted || Actividad.running.aborted || !m_jobManager.objectives.CheckCompleted();
			m_jobManager.interactions.FinalizeTakingPlaceInteractions();
			List<SceneCharacterFromToBuffAndDebuff> list = new List<SceneCharacterFromToBuffAndDebuff>();
			float fatigueGain = 0f;
			float num = 0f;
			foreach (Guid clientsID in m_clientsIDs)
			{
				ICharactersSceneInteractionsArchived mainArchivedInteractions = m_jobManager.interactions.GetMainArchivedInteractions(clientsID, m_jobManager.current.mainNonPlayerCharacter.ID);
				fatigueGain += CalcularFatiga(mainArchivedInteractions);
				m_jobManager.interactions.DefaultBuffAndDebuffGenerateOnlyFemale(clientsID, m_jobManager.current.mainNonPlayerCharacter, base.isAborted, base.date, out var femaleBuffByInteractions);
				list.Add(femaleBuffByInteractions);
				num += m_jobManager.CalculeModelingExp(maxModelingExpGainPerSession, (clientsID, m_jobManager.current.mainNonPlayerCharacter.ID));
			}
			SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnFemale = SceneCharacterFromToBuffAndDebuff.Combine(list);
			MemoriaDeSMAJobs.RegistrarNewSesionesLaboralDeCharacter(AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(this, AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter));
			float expGain = DefaultExpGainCalcule(base.lvl, m_clientsCount, despachadosPorSatisfecho + despachadosPorTiempo + despachadosPorSex, despachadosPorSatisfecho + despachadosPorSex * 2, 0.25f, 3, 6, 9);
			SetExpToMainCharacters(expGain, num, out var activityExpGain, out var activityExp, out var modelingExpTotal, out var managerExpTotal);
			SetFatigueToMainCharacters(ref fatigueGain, out var modelFatigue, base.lvl, 5f, 15f, 30f);
			SetFatigueToJob(0f, out var _);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			float num2 = (float)(despachadosPorSatisfecho + despachadosPorTiempo + despachadosPorSex) / (float)m_clientsCount;
			float income = m_jobManager.PayMoneyToManager((base.isAborted ? 0.666f : 1f) * num2, m_totalJobTipTotalAmount * 0.5f);
			Singleton<ActividadesManager>.instance.SetUIInputsActive(active: true);
			yield return m_jobManager.UI.ShowDefaultEndSessionPanel(base.isAborted, income, activityExpGain, activityExp, num, modelingExpTotal, num, managerExpTotal, fatigueGain, modelFatigue, null, BuffAndDebuffOnFemale);
			RemoverBuffDeConsentPorContrato();
			BuffAndDebuffOnFemale.Apply();
		}

		public override IEnumerator End()
		{
			RegistroDeFuncionesDeTrabajosDeModelaje registro = CheckRegistroDeFunciones.TryGetRegistroDeFunciones<RegistroDeFuncionesDeTrabajosDeModelaje>();
			UnsubscribeToRegistroDeFuncionesDeTrabajosDeModelaje(registro);
			m_jobManager.UI.showMenuKeyReleased -= UI_showMenuKeyReleased;
			if (!m_jobManager.TrySaveFemaleCharacterApparenceToMemory(base.mainNonPlayerCharacter))
			{
				Debug.LogError("no se puedo gardar la apariencia del personaje, buff de apariencia fisica no se aplicaran o no se limpiaran");
			}
			m_jobManager.UpdateCharacterMemory(base.mainNonPlayerCharacter);
			yield break;
		}

		protected override IEnumerator LoadingInitialScences()
		{
			yield break;
		}

		protected override AssetReference GetMainSceneAssetReference()
		{
			return m_map.mainScene;
		}

		protected override int GetMainSceneBuildIndex()
		{
			return -1;
		}

		protected override void OnMainSceneLoaded(Scene scene, bool success)
		{
		}

		protected override AssetReference GetLightingAndGeometricsSceneAssetReferenceToLoadOnLoadJob(out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			AssetReference result = m_map.lightingAndGeometricsScenes["Act1"];
			onSceneLoadedCallback = null;
			return result;
		}

		protected override int GetLightingAndGeometricsSceneBuildIndexToLoadOnLoadJob(out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
			return -1;
		}

		protected override void GetPreSceneAssetReferencesToLoadOnLoadJob(List<AssetReference> AdditionalScenesToLoad, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		protected override void GetPreSceneBuildIndexToLoadOnLoadJob(List<int> BuildIndex, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		protected override void GetPostSceneAssetReferencesToLoadOnLoadJob(List<AssetReference> AdditionalScenesToLoad, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		protected override void GetPostSceneBuildIndexToLoadOnLoadJob(List<int> BuildIndex, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		private void RemoverBuffDeConsentPorContrato()
		{
			BuffDeCharacter componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			if (componentEnRoot == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			componentEnRoot.eventos.Remove(BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityByJobContract", string.Empty));
			componentEnRoot.eventos.Remove(BuffMap.GenerateBuffID("Tvalle.Buff.DeshieloByJobContract", string.Empty));
		}

		private IEnumerator WaitForContractable()
		{
			BuffDeCharacter m_BuffDeCharacter = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			while (!m_BuffDeCharacter.isStared)
			{
				yield return null;
			}
		}

		private void GenerarBuffDeConsentPorContrato()
		{
			RemoverBuffDeConsentPorContrato();
			BuffDeCharacter componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			if (componentEnRoot == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			GenerarAgreementBuffes(componentEnRoot, out var favMap, out var favArgument, out var desMap, out var desArgument);
			List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
			List<GenericDataExclusiveOfInteractionArg> list2 = new List<GenericDataExclusiveOfInteractionArg>();
			FillInclusiveData(list);
			FillExclusionesData(list2);
			favArgument.InyectData(list);
			favArgument.InyectExclusiveData(list2);
			desArgument.InyectData(list);
			AddBuffToCharacter(componentEnRoot, favMap, favArgument, desMap, desArgument);
		}

		private void AddBuffToCharacter(BuffDeCharacter m_BuffDeCharacter, BuffMap favMap, BuffOnMinFavorabilityValueArg favArgument, BuffMap desMap, BuffOnDeshieloDeEstimuloEnPartesArg desArgument)
		{
			favArgument.changedByFatigue = true;
			favArgument.force = true;
			desArgument.value = 100f;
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
		}

		private void FillInclusiveData(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg3.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg3);
		}

		private void FillExclusionesData(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.visual;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataExclusiveOfInteractionArg.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsPrivadaSocialmenteVisual()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg2.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg3 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg3.weight = 1.01f;
			genericDataExclusiveOfInteractionArg3.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg3.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg3.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsHole()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg3);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg4 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg4.weight = 1.01f;
			genericDataExclusiveOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataExclusiveOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg4.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg4);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg5 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg5.weight = 1.01f;
			genericDataExclusiveOfInteractionArg5.tipo = TipoDeEstimulo.desvestidura;
			genericDataExclusiveOfInteractionArg5.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg5.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg5.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg5);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg6 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg6.weight = 1.01f;
			genericDataExclusiveOfInteractionArg6.tipo = TipoDeEstimulo.peticionDesvestidura;
			genericDataExclusiveOfInteractionArg6.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg6.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg6.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg6);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg7 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg7.weight = 1.01f;
			genericDataExclusiveOfInteractionArg7.tipo = TipoDeEstimulo.ejecucionDePose;
			genericDataExclusiveOfInteractionArg7.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg7.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg7.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg7);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg8 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg8.weight = 1.01f;
			genericDataExclusiveOfInteractionArg8.tipo = TipoDeEstimulo.peticionEjecucionDePose;
			genericDataExclusiveOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg8.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg8.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg8);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg9 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg9.weight = 1.01f;
			genericDataExclusiveOfInteractionArg9.tipo = TipoDeEstimulo.manipulandoBone;
			genericDataExclusiveOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg9.estiulante = ParteQuePuedeEstimular.manos;
			genericDataExclusiveOfInteractionArg9.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsSkeleto()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg9);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg10 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg10.weight = 1.01f;
			genericDataExclusiveOfInteractionArg10.tipo = TipoDeEstimulo.guiandoBone;
			genericDataExclusiveOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg10.estiulante = ParteQuePuedeEstimular.boca;
			genericDataExclusiveOfInteractionArg10.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where p.EsSkeleto()
				select p).ToArray();
			ToInyecData.Add(genericDataExclusiveOfInteractionArg10);
		}

		private void GenerarAgreementBuffes(BuffDeCharacter m_BuffDeCharacter, out BuffMap favMap, out BuffOnMinFavorabilityValueArg favArgument, out BuffMap desMap, out BuffOnDeshieloDeEstimuloEnPartesArg desArgument)
		{
			string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityByJobContract", string.Empty);
			m_BuffDeCharacter.eventos.Remove(eventoID);
			favMap = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.FavorabilityByJobContract");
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
			string eventoID2 = BuffMap.GenerateBuffID("Tvalle.Buff.DeshieloByJobContract", string.Empty);
			m_BuffDeCharacter.eventos.Remove(eventoID2);
			desMap = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.DeshieloByJobContract");
			if (desMap == null)
			{
				Debug.LogException(new ArgumentNullException("desMap", "desMap null reference."));
			}
			Efecto efecto2 = Singleton<EfectosManager>.instance.GetEfecto(desMap.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnDeshieloDeEstimuloEnPartesArg>(efecto2.argumentoID, out desArgument))
			{
				Debug.LogError("arg id :" + efecto2.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
		}

		private IEnumerator ExposeConjuntoDeRopa()
		{
			m_jobManager.GetPreferredTreatmentForClientsWeights(m_mainNonPlayerCharacterID, out var _, out var _, out var hardcore);
			MapaConjuntoDeRopa conjunto = ((!(hardcore > 0f)) ? AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto("spa.nursePantsAndShirt.Exposed") : AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto("spa.tubeDress.Exposed"));
			IRopaManager ropaManager = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<IRopaManager>(m_mainNonPlayerCharacterID, includeInactive: true);
			yield return HeredarHelper.DowngradeConjuntoDeRopa(conjunto, ropaManager, this);
		}

		private IEnumerator RestoreConjuntoDeRopa()
		{
			m_jobManager.GetPreferredTreatmentForClientsWeights(m_mainNonPlayerCharacterID, out var _, out var _, out var hardcore);
			MapaConjuntoDeRopa conjunto = ((!(hardcore > 0f)) ? AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto("spa.nursePantsAndShirt") : AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto("spa.tubeDress"));
			IRopaManager ropaManager = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<IRopaManager>(m_mainNonPlayerCharacterID, includeInactive: true);
			yield return HeredarHelper.RestoreConjuntoDeRopa(conjunto, ropaManager, this);
		}

		private IEnumerator CoverExposedParts()
		{
			IRopaManager ropaManager = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<IRopaManager>(m_mainNonPlayerCharacterID, includeInactive: true);
			InteraccionesBasicasDeFemale interaccionesBasicasDeFemale = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<InteraccionesBasicasDeFemale>(m_mainNonPlayerCharacterID, includeInactive: true);
			bool flag = ropaManager.CantidadPiezasCubriendo(RopaCubre.vientreBajo, ignorarOcultas: true) <= 1;
			bool flag2 = ropaManager.CantidadPiezasCubriendo(RopaCubre.nalgas, ignorarOcultas: true) <= 0;
			bool num = ropaManager.CantidadPiezasCubriendo(RopaCubre.pectorales, ignorarOcultas: true) <= 0;
			List<Interaccion> toWait = new List<Interaccion>();
			Interaccion interaccion2;
			if (flag)
			{
				if (interaccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparVagConManoDerecha, out var interaccion) && interaccion != null && interaccion.Ejecutar(1, 60f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
				{
					toWait.Add(interaccion);
				}
			}
			else if (flag2 && interaccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparColaConManoDerecha, out interaccion2) && interaccion2 != null && interaccion2.Ejecutar(1, 60f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				toWait.Add(interaccion2);
			}
			if (num && interaccionesBasicasDeFemale.TryObtenerSiEsValida(InteraccionSegundariaName.taparSenosConManoIzquierda, out var interaccion3) && interaccion3 != null && interaccion3.Ejecutar(1, 60f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				toWait.Add(interaccion3);
			}
			bool flag3;
			do
			{
				yield return null;
				flag3 = true;
				for (int i = 0; i < toWait.Count; i++)
				{
					if (toWait[i].currentEstado.EstadosTimerWeigthPromedio() < 0.75f)
					{
						flag3 = false;
						break;
					}
				}
			}
			while (!flag3);
		}

		private IEnumerator StopInteractions(FemaleChar heroine, bool stopAnimPoses, bool waitForInteractionsToStop)
		{
			MassageController componentInChildren = heroine.GetComponentInChildren<MassageController>();
			HandJobController componentInChildren2 = heroine.GetComponentInChildren<HandJobController>();
			componentInChildren?.DetenerOrdenes();
			componentInChildren2?.DetenerOrdenes();
			yield return null;
			IInteraccionesDeCharacterFemenino interaccionesDeFemale = heroine.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>();
			foreach (InteraccionDeCharacterFemenino interaccione in interaccionesDeFemale.interacciones)
			{
				if (interaccione?.instancia != null)
				{
					interaccione.instancia.Detener();
				}
			}
			if (waitForInteractionsToStop)
			{
				do
				{
					yield return null;
				}
				while (interaccionesDeFemale.interaccionesPrimarias.FirstOrDefault((InteraccionDeCharacterFemenino inter) => inter?.instancia?.ejecutandose == true) != null);
			}
			yield return null;
			if (!stopAnimPoses)
			{
				yield break;
			}
			FemaleAnimController componentEnRoot = heroine.GetComponentEnRoot<FemaleAnimController>();
			if (componentEnRoot.animatedPoseID != FemaleAnimatedPoseIDs.None)
			{
				componentEnRoot.animatedPoseID = FemaleAnimatedPoseIDs.None;
				if (waitForInteractionsToStop)
				{
					yield return EsperarTransicionDeAnimPoses(heroine);
					yield return EsperarStateDeAnimPoses(heroine);
				}
				yield return null;
			}
		}

		private IEnumerator StopInteractions(MaleChar hero)
		{
			IInteraccionesDeCharacterMale componentEnRoot = hero.GetComponentEnRoot<IInteraccionesDeCharacterMale>();
			componentEnRoot?.Obtener("tvalle.inter.MaleRestCamillaBigOpenLegs".GetHashCode())?.instancia?.Detener();
			componentEnRoot?.Obtener("tvalle.inter.MaleRestCamillaBigClosedLegs".GetHashCode())?.instancia?.Detener();
			yield return null;
		}

		private IEnumerator CamillaSexRutine(GamePlayEstadoEspecifico estado, FemaleAnimatedPoseIDs animPoseToUse, string camillaID, FemaleChar heroine, MaleChar target)
		{
			IMaleSkins componentEnRoot = base.mainPlayerCharacter.GetComponentEnRoot<IMaleSkins>();
			ModificadorDeBool maleSkinsEnabledModificador = componentEnRoot.enableHitSkinsOR.ObtenerModificadorNotNull(this);
			maleSkinsEnabledModificador.valor.valor = false;
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: false);
			actividadesManager.SetUIInputsActive(active: false);
			yield return StopFullBodyPoseRutine(heroine);
			CameraFade.FadeOutMain(0.75f);
			yield return new ManualCorrutina.TValleWaitForSeconds(0.8f);
			yield return ExposeConjuntoDeRopa();
			TeleportToGOTO(heroine, "WelcomeWorker_GoTo");
			yield return null;
			PuppetMaster malePuppet = target.GetComponentEnRoot<PuppetMaster>();
			malePuppet.mode = PuppetMaster.Mode.Disabled;
			while (malePuppet.isBlending)
			{
				yield return null;
			}
			Camilla camilla = InstantiatedSingleton<ColleccionDeCamillas>.instance.GetCamilla(camillaID, updatedGotos: true);
			if (camilla == null)
			{
				throw new NullReferenceException("camilla is null");
			}
			IInteraccionesDeCharacterMale interaccionesDeMale = target.GetComponentEnRoot<IInteraccionesDeCharacterMale>();
			yield return StopFullBodyPoseRutineMale(target);
			TeleportToCamillaGOTO(target, "GOTO.Massage.CamillaBig.MaleOn", camillaID);
			yield return null;
			string maleInterID;
			switch (estado)
			{
			case GamePlayEstadoEspecifico.enPhase3Oral:
				maleInterID = "tvalle.inter.MaleRestCamillaBigOpenLegs";
				break;
			case GamePlayEstadoEspecifico.enPhase3Sex:
			case GamePlayEstadoEspecifico.enPhase3SexInv:
				maleInterID = "tvalle.inter.MaleRestCamillaBigClosedLegs";
				break;
			default:
				throw new ArgumentOutOfRangeException(estado.ToString());
			}
			InteraccionAdderOnRange[] maleAdders = (from inter in camilla.GetComponentsInChildren<InteracionMalePrimariaExterna>()
				select inter.GetComponentInChildren<InteraccionAdderOnRange>()).ToArray();
			while (!interaccionesDeMale.Contiene(maleInterID.GetHashCode()))
			{
				maleAdders.ForEach(delegate(InteraccionAdderOnRange adder)
				{
					adder.DoUpdate();
				});
				yield return null;
			}
			yield return EjecutarFullBodyPoseRutineMale(target, maleInterID, 10f, 10f, 1f);
			yield return new ManualCorrutina.TValleWaitForSeconds(0.1f);
			ModificadorDeBool penisBlocker = target.pene.isBlockedOR.ObtenerModificadorNotNull(this);
			penisBlocker.valor.valor = true;
			target.pene.Hide();
			yield return new ManualCorrutina.TValleWaitForSeconds(0.25f);
			TeleportToCamillaGOTO(heroine, estado switch
			{
				GamePlayEstadoEspecifico.enPhase3Oral => "GOTO.Massage.CamillaBig.OnOral", 
				GamePlayEstadoEspecifico.enPhase3Sex => "GOTO.Massage.CamillaBig.OnSex", 
				GamePlayEstadoEspecifico.enPhase3SexInv => "GOTO.Massage.CamillaBig.Inv.OnSex", 
				_ => throw new ArgumentOutOfRangeException(estado.ToString()), 
			}, camillaID);
			yield return null;
			heroine.GetComponentEnRoot<FemaleAnimController>().animatedPoseID = animPoseToUse;
			yield return EsperarTransicionDeAnimPoses(heroine);
			maleSkinsEnabledModificador.valor.valor = true;
			penisBlocker?.TryRemoverDeOwner();
			target.pene.SetErectionTarget(100f);
			yield return new ManualCorrutina.TValleWaitForSeconds(0.2f);
			CameraFade.FadeInMain(1f);
			yield return EsperarStateDeAnimPoses(heroine);
			yield return null;
			yield return FixSexPoseWitCustomPose(estado, heroine, target);
			malePuppet.mode = PuppetMaster.Mode.Active;
			while (malePuppet.isBlending)
			{
				yield return null;
			}
			actividadesManager.SetUIInputsActive(active: true);
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: true);
		}

		private IEnumerator CamillaCeloSexRutine(FemaleChar heroine, MaleChar target)
		{
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			yield return StopFullBodyPoseRutine(heroine);
			CameraFade.FadeOutMain(0.75f);
			yield return new ManualCorrutina.TValleWaitForSeconds(0.8f);
			yield return ExposeConjuntoDeRopa();
			string femaleInterID = new List<string> { "tvalle.inter.massageFullBodyPose.CeloBocaAbajo", "tvalle.inter.massageFullBodyPose.CeloBocaArriba", "tvalle.inter.massageFullBodyPose.CeloDoggy" }.RandomItem();
			TeleportToGOTO(heroine, "CeloWorker_GoTo", femaleInterID == "tvalle.inter.massageFullBodyPose.CeloBocaArriba");
			yield return null;
			TeleportToGOTO(target, "CeloClient_GoTo");
			yield return null;
			IInteraccionesDeCharacterFemenino interaccionesDeFemale = heroine.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>();
			yield return StopFullBodyPoseRutineMale(target);
			InteraccionAdderOnRange[] femaleAdders = (from inter in InstantiatedSingleton<ColleccionDeCamillas>.instance.interaccionesDeCeloRoot.GetComponentsInChildren<InteracionPrimariaExterna>()
				select inter.GetComponentInChildren<InteraccionAdderOnRange>()).ToArray();
			while (!interaccionesDeFemale.Contiene(femaleInterID.GetHashCode()))
			{
				femaleAdders.ForEach(delegate(InteraccionAdderOnRange adder)
				{
					adder.DoUpdate();
				});
				yield return null;
			}
			yield return EjecutarFullBodyPoseRutine(heroine, femaleInterID, 1f, 10f, 10f);
			target.pene.SetErectionTarget(100f);
			yield return new ManualCorrutina.TValleWaitForSeconds(1.5f);
			CameraFade.FadeInMain(1f);
			yield return EsperarStateDeAnimPoses(heroine);
			yield return null;
			yield return FixSexPoseWitCustomPose(GamePlayEstadoEspecifico.None, heroine, target);
			actividadesManager.SetUIInputsActive(active: true);
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: true);
		}

		private IEnumerator EsperarTransicionDeAnimPoses(FemaleChar heroine)
		{
			float inTRansitionTime = 0f;
			while (!heroine.animator.IsInTransition(0) && inTRansitionTime < 2f)
			{
				yield return null;
				inTRansitionTime += Time.deltaTime;
			}
			if (inTRansitionTime >= 2f)
			{
				Debug.LogError("Heroina Animator, Never when to transition mode", this);
			}
			inTRansitionTime = 0f;
			while (heroine.animator.IsInTransition(0) && inTRansitionTime < 2f)
			{
				yield return null;
				inTRansitionTime += Time.deltaTime;
			}
			if (inTRansitionTime >= 2f)
			{
				Debug.LogError("Heroina Animator, Never stoped transitioning", this);
			}
		}

		private IEnumerator EsperarStateDeAnimPoses(FemaleChar heroine)
		{
			AnimatorStateInfo currentAnimatorStateInfo;
			do
			{
				yield return null;
				currentAnimatorStateInfo = heroine.animator.GetCurrentAnimatorStateInfo(0);
			}
			while (!currentAnimatorStateInfo.loop && currentAnimatorStateInfo.normalizedTime < 1f);
		}

		private IEnumerator FixSexPoseWitCustomPose(GamePlayEstadoEspecifico estado, FemaleChar heroine, MaleChar target)
		{
			Singleton<SkeletonEditorMode>.instance.inputs.enabled = false;
			yield return null;
			BoneGuiable.ActivateSkeletonEditorMode(heroine, fastSwitch: true, invisibleMode: true);
			yield return null;
			if (estado == GamePlayEstadoEspecifico.enPhase3Sex || estado == GamePlayEstadoEspecifico.enPhase3SexInv)
			{
				GizmoDeBoneRMInfo hipGizmoBone = Singleton<SkeletonEditorMode>.instance.skeletonActivos.First().mainBones.First(delegate(Transform t)
				{
					GizmoDeBoneRMInfo component = t.GetComponent<GizmoDeBoneRMInfo>();
					return component != null && component.isHumanBone && component.humanBone == HumanBodyBones.Hips;
				}).GetComponent<GizmoDeBoneRMInfo>();
				GizmoDeBoneRMInfo handLGizmoBone = Singleton<SkeletonEditorMode>.instance.skeletonActivos.First().mainBones.First(delegate(Transform t)
				{
					GizmoDeBoneRMInfo component = t.GetComponent<GizmoDeBoneRMInfo>();
					return component != null && component.isHumanBone && component.humanBone == HumanBodyBones.LeftHand;
				}).GetComponent<GizmoDeBoneRMInfo>();
				GizmoDeBoneRMInfo handRGizmoBone = Singleton<SkeletonEditorMode>.instance.skeletonActivos.First().mainBones.First(delegate(Transform t)
				{
					GizmoDeBoneRMInfo component = t.GetComponent<GizmoDeBoneRMInfo>();
					return component != null && component.isHumanBone && component.humanBone == HumanBodyBones.RightHand;
				}).GetComponent<GizmoDeBoneRMInfo>();
				Singleton<SkeletonEditorMode>.instance.editor.Selection.Select(null, null);
				while (Singleton<SkeletonEditorMode>.instance.editor.Tools.Current != RuntimeTool.Move || !Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.IsPositionHandleEnabled || !Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.gameObject.activeInHierarchy || Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.Targets == null || Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.Targets.Length == 0)
				{
					Singleton<SkeletonEditorMode>.instance.editor.Selection.Select(hipGizmoBone.gameObject, new UnityEngine.Object[1] { hipGizmoBone.gameObject });
					Singleton<SkeletonEditorMode>.instance.editor.Tools.Current = RuntimeTool.Move;
					Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.IsPositionHandleEnabled = true;
					yield return null;
				}
				Vector3 hipVsHoleEntranceOffset = heroine.bones.hips.transform.position - heroine.vagHole.entrada.position;
				Vector3 startAnimHipsPosition = hipGizmoBone.transform.position;
				Vector3 position2;
				Vector3 vector;
				do
				{
					yield return null;
					Quaternion quaternion = target.pene.skinSurfaceTransform.rotation * target.armatureOrientationOffSet;
					Vector3 position = target.pene.penisLinearChain.puntoBaseTransform.position;
					float num = 0.02f * Mathf.Clamp(target.pene.worldScaleIgnorandoEreccion, 0.33f, 1.5f) * ((float)target.pene.partesEnOrden.Count + 5f);
					Vector3 point = position + quaternion * Vector3.forward * num;
					point = Math3d.ProjectPointOnLine(heroine.posicion, heroine.rotacion * Vector3.up, point);
					position2 = hipGizmoBone.transform.position;
					vector = point + hipVsHoleEntranceOffset;
					Vector3 worldPos = Vector3.MoveTowards(position2, vector, Time.deltaTime * 0.05f * heroine.escala);
					Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.EmulateDragTo(worldPos);
				}
				while (!ExtendedMonoBehaviour.AlmostEqual(position2, vector));
				Vector3 b = vector - startAnimHipsPosition;
				Vector3 effectiveHipsDisplacement = Vector3.Lerp(Vector3.zero, b, (b.y < 0f) ? 0.3f : 0.15f);
				Singleton<SkeletonEditorMode>.instance.editor.Selection.Select(null, null);
				Singleton<SkeletonEditorMode>.instance.editor.Selection.Select(handLGizmoBone.gameObject, new UnityEngine.Object[1] { handLGizmoBone.gameObject });
				Vector3 animHandPositionToReach = handLGizmoBone.transform.position + effectiveHipsDisplacement;
				Vector3 position3;
				do
				{
					yield return null;
					position3 = handLGizmoBone.transform.position;
					Vector3 worldPos2 = Vector3.MoveTowards(position3, animHandPositionToReach, Time.deltaTime * 0.05f * heroine.escala);
					Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.EmulateDragTo(worldPos2);
				}
				while (!ExtendedMonoBehaviour.AlmostEqual(position3, animHandPositionToReach));
				Singleton<SkeletonEditorMode>.instance.editor.Selection.Select(null, null);
				Singleton<SkeletonEditorMode>.instance.editor.Selection.Select(handRGizmoBone.gameObject, new UnityEngine.Object[1] { handRGizmoBone.gameObject });
				animHandPositionToReach = handRGizmoBone.transform.position + effectiveHipsDisplacement;
				do
				{
					yield return null;
					position3 = handRGizmoBone.transform.position;
					Vector3 worldPos3 = Vector3.MoveTowards(position3, animHandPositionToReach, Time.deltaTime * 0.05f * heroine.escala);
					Singleton<SkeletonEditorMode>.instance.runtimeSceneComponent.PositionHandle.EmulateDragTo(worldPos3);
				}
				while (!ExtendedMonoBehaviour.AlmostEqual(position3, animHandPositionToReach));
			}
			Singleton<SkeletonEditorMode>.instance.DesactivarParaTodos(fastSwitch: true);
			yield return null;
			Singleton<SkeletonEditorMode>.instance.inputs.enabled = true;
		}

		private IEnumerator CamillaHandJobRutine(string camillaID, float velocity, FemaleChar heroine, MaleChar target)
		{
			HandJobController controller = heroine.GetComponentInChildren<HandJobController>();
			if (!(controller == null))
			{
				yield return NavToCamillaGOTORutine(heroine, "GOTO.camillaHandJob", camillaID, OnlyStrafe: true);
				yield return EjecutarFullBodyPoseRutine(heroine, "tvalle.inter.camillaHandJob", 0.5f);
				while (!controller.DoToConApoyoAutomatico(target, Side.R, velocity, Mathf.Clamp(velocity / 30f, 0f, 1f / 30f), -1f, 1, ControllerPrioridadConfig.interrumpir))
				{
					yield return null;
				}
			}
		}

		private IEnumerator CamillaSideR_MassagePartRutine(string camillaID, RecorridoDeMassgeOnMaleBody.Recorrido recorrido, float velocity, ICharacter heroine, ICharacter target)
		{
			MassageController controller = heroine.GetComponentInChildren<MassageController>();
			if (controller == null)
			{
				throw new ArgumentNullException("MassageController", "MassageController null reference.");
			}
			MaleChar toDo = target.GetComponentEnRoot<MaleChar>();
			if (toDo == null)
			{
				throw new ArgumentNullException("toDo", "toDo null reference.");
			}
			string text;
			string InterID;
			switch (recorrido)
			{
			case RecorridoDeMassgeOnMaleBody.Recorrido.None:
				text = string.Empty;
				InterID = string.Empty;
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Chest:
			case RecorridoDeMassgeOnMaleBody.Recorrido.Nipple:
				text = "GOTO.Massage.Shoulders";
				InterID = "tvalle.inter.massageFullBodyPose.Shoulders";
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Shoulder:
				text = "GOTO.Massage.Chest";
				InterID = "tvalle.inter.massageFullBodyPose.Chest";
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Abdomen:
				text = "GOTO.Massage.Abs";
				InterID = "tvalle.inter.massageFullBodyPose.Abs";
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Groin:
				text = "GOTO.Massage.Groin";
				InterID = "tvalle.inter.massageFullBodyPose.Groin";
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Leg:
				text = "GOTO.Massage.Legs";
				InterID = "tvalle.inter.massageFullBodyPose.Legs";
				break;
			case RecorridoDeMassgeOnMaleBody.Recorrido.Calf:
				text = "GOTO.Massage.Calf";
				InterID = "tvalle.inter.massageFullBodyPose.Calf";
				break;
			default:
				throw new ArgumentOutOfRangeException(recorrido.ToString());
			}
			if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(InterID))
			{
				throw new ArgumentNullException("gotoID or InterID", "gotoID or InterID null reference.");
			}
			yield return NavToCamillaGOTORutine(heroine, text, camillaID, OnlyStrafe: true);
			yield return null;
			yield return EjecutarFullBodyPoseRutine(heroine as IFemaleChar, InterID, 0.666f);
			yield return null;
			while (!controller.DoToConApoyoAutomaticoLadoDerecho(toDo, recorrido, velocity, Mathf.Clamp(velocity / 25f, 0f, 0.04f), -1f, 1, ControllerPrioridadConfig.interrumpir))
			{
				yield return null;
			}
		}

		private IEnumerator StopFullBodyPoseRutine(IFemaleChar poser, float waitingForWeigth = 0f)
		{
			IInteraccionesDeCharacterFemenino componentEnRoot = poser.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>();
			Interaccion ejecutandose = componentEnRoot.ObtenerFirstEjecutandosePrimaria()?.instancia;
			if (ejecutandose != null && ejecutandose.ejecutandose)
			{
				ejecutandose.Detener(force: true);
				while (ejecutandose.currentEstado.EstadosTimerWeigthPromedio() > waitingForWeigth)
				{
					yield return null;
				}
			}
			yield return null;
			yield return null;
		}

		private IEnumerator EjecutarFullBodyPoseRutine(IFemaleChar poser, string InterID, float waitingForWeigth = 0.333f, float inVelocity = 1f, float outVelocity = 1f)
		{
			InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = (poser.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>() ?? throw new ArgumentNullException("IInteraccionesInteraccionharacterFemenino", "IInteraccionesDeCharacterFemenino null reference.")).Obtener(InterID.GetHashCode());
			if (interaccionDeCharacterFemenino?.instancia == null)
			{
				throw new ArgumentNullException("Interaccion", "Interaccion null reference.");
			}
			Interaccion fullbodyInter = interaccionDeCharacterFemenino.instancia;
			while (!fullbodyInter.ejecutandose && !fullbodyInter.EsperandoEjecutarse())
			{
				yield return null;
				fullbodyInter.Ejecutar(1, -1f, ControllerPrioridadConfig.interrumpir, inVelocity, outVelocity, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: true);
			}
			while (fullbodyInter.currentEstado.EstadosTimerWeigthPromedio() < waitingForWeigth)
			{
				yield return null;
			}
		}

		private IEnumerator StopFullBodyPoseRutineMale(IMaleCharacter poser, float waitingForWeigth = 0f)
		{
			IInteraccionesDeCharacterMale componentEnRoot = poser.GetComponentEnRoot<IInteraccionesDeCharacterMale>();
			Interaccion ejecutandose = componentEnRoot.ObtenerFirstEjecutandosePrimaria()?.instancia;
			if (ejecutandose != null && ejecutandose.ejecutandose)
			{
				ejecutandose.Detener(force: true);
				while (ejecutandose.currentEstado.EstadosTimerWeigthPromedio() > waitingForWeigth)
				{
					yield return null;
				}
			}
			yield return null;
			yield return null;
		}

		private IEnumerator EjecutarFullBodyPoseRutineMale(IMaleCharacter poser, string InterID, float inVelocity = 1f, float outVelocity = 1f, float waitingForWeigth = 0.333f)
		{
			InteraccionDeCharacter interaccionDeCharacter = (poser.GetComponentEnRoot<IInteraccionesDeCharacterMale>() ?? throw new ArgumentNullException("IInteraccionesInteraccionharacterFemenino", "IInteraccionesDeCharacterFemenino null reference.")).Obtener(InterID.GetHashCode());
			if (interaccionDeCharacter?.instancia == null)
			{
				throw new ArgumentNullException("Interaccion", "Interaccion null reference.");
			}
			Interaccion fullbodyInter = interaccionDeCharacter.instancia;
			while (!fullbodyInter.ejecutandose && !fullbodyInter.EsperandoEjecutarse())
			{
				yield return null;
				fullbodyInter.Ejecutar(1, -1f, ControllerPrioridadConfig.interrumpir, inVelocity, outVelocity, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: true);
			}
			while (fullbodyInter.currentEstado.EstadosTimerWeigthPromedio() < waitingForWeigth)
			{
				yield return null;
			}
		}

		private IEnumerator NavToCamillaGOTORutine(ICharacter navigator, string gotoID, string camillaID, bool OnlyStrafe)
		{
			Camilla camilla = InstantiatedSingleton<ColleccionDeCamillas>.instance.GetCamilla(camillaID, updatedGotos: true);
			if (camilla == null)
			{
				throw new NullReferenceException("camilla is null");
			}
			GoToTarget GoTo = camilla.GetGoTo(gotoID);
			if (GoTo?.data == null)
			{
				throw new NullReferenceException("goto is null");
			}
			ICharacterNavegable femNavegable = navigator.GetComponentEnRoot<ICharacterNavegable>();
			if (femNavegable == null)
			{
				throw new NullReferenceException("ICharacterNavegable is null");
			}
			Transform animatorRootMotionTransform = navigator.animatorRootMotionTransform;
			if (animatorRootMotionTransform == null)
			{
				throw new NullReferenceException("root animator is null");
			}
			while (!Singleton<GoToScenaManager>.instance.IsOn(gotoID, animatorRootMotionTransform.position, animatorRootMotionTransform.rotation, false, 0.2f, 22.5f))
			{
				yield return null;
				Singleton<GoToScenaManager>.instance.NavTo(femNavegable, isTurnedAround: false, GoTo.data, 1f, 0.2f, OnlyStrafe);
				while (femNavegable.isGoingToNavite || femNavegable.isNavigating)
				{
					yield return null;
				}
			}
		}

		private bool EstaEnCamllia(FemaleChar character, out string camillaID, out string offCamillaGotoID)
		{
			offCamillaGotoID = null;
			camillaID = null;
			Transform animatorRootMotionTransform = character.animatorRootMotionTransform;
			foreach (Camilla camilla in InstantiatedSingleton<ColleccionDeCamillas>.instance.camillas)
			{
				foreach (GoToTarget @goto in camilla.gotos)
				{
					if (Singleton<GoToScenaManager>.instance.IsOn(@goto.data, animatorRootMotionTransform.position, animatorRootMotionTransform.rotation, false, 0.4f, 90f))
					{
						camillaID = camilla.id;
						break;
					}
				}
				if (camillaID != null)
				{
					break;
				}
			}
			if (camillaID == null)
			{
				return false;
			}
			if (camillaID == "TValle.Camilla.Main")
			{
				offCamillaGotoID = "GOTO.Massage.CamillaMain.FemOff";
			}
			else
			{
				if (!(camillaID == "TValle.Camilla.Big"))
				{
					throw new ArgumentOutOfRangeException();
				}
				offCamillaGotoID = "GOTO.Massage.CamillaBig.FemOff";
			}
			return true;
		}

		private void TeleportToCamillaGOTO(ICharacter navigator, string gotoID, string camillaID)
		{
			Camilla camilla = InstantiatedSingleton<ColleccionDeCamillas>.instance.GetCamilla(camillaID, updatedGotos: true);
			if (camilla == null)
			{
				throw new NullReferenceException("camilla is null");
			}
			GoToTarget goTo = camilla.GetGoTo(gotoID);
			if (goTo?.data == null)
			{
				throw new NullReferenceException("goto is null");
			}
			Singleton<GoToScenaManager>.instance.Apply(navigator, isTurnedAround: false, goTo.data);
		}

		private void TeleportToGOTO(ICharacter navigator, string gotoID, bool isTurnedAround = false)
		{
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener(gotoID);
			if (goTo == null)
			{
				throw new NullReferenceException("goto is null");
			}
			Singleton<GoToScenaManager>.instance.Apply(navigator, isTurnedAround, goTo);
		}

		private void ResetInputs()
		{
			Singleton<ActividadesManager>.instance.SetUIInputsActive(active: true);
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: true);
		}

		private void ResetPlayerState()
		{
			ResetInputs();
			Singleton<ActividadesManager>.instance.current.mainPlayerCharacter.GetComponentEnRoot<PuppetMaster>().mode = PuppetMaster.Mode.Active;
			Singleton<SkeletonEditorMode>.instance.DesactivarParaTodos(fastSwitch: false);
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			StartCoroutine(CamillaSideR_MassagePartRutine("TValle.Camilla.Main", m_recorridoDEBUG, m_velocidadDEBUG, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character as FemaleChar, CurrentMainCharacter<CurrentMainChar, MainChar>.current.character as MaleChar));
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				text = "Debug Massage"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			StartCoroutine(CamillaHandJobRutine("TValle.Camilla.Main", m_velocidadDEBUG, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character as FemaleChar, CurrentMainCharacter<CurrentMainChar, MainChar>.current.character as MaleChar));
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				text = "Debug Handjob"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			StartCoroutine(StopInteractions(CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character as FemaleChar, stopAnimPoses: true, waitForInteractionsToStop: true));
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				text = "Debug Stop All"
			};
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (Application.isEditor)
			{
				m_SpaDebugger = UnityEngine.Object.FindAnyObjectByType<SpaDebugger>();
			}
			isDebugging = m_SpaDebugger?.activado == true;
		}

		protected override void OnAplicar6()
		{
			base.OnAplicar6();
			m_jobManager.interactions.FinalizeTakingPlaceInteractions();
			List<SceneCharacterFromToBuffAndDebuff> list = new List<SceneCharacterFromToBuffAndDebuff>();
			float num = 0f;
			foreach (Guid clientsID in m_clientsIDs)
			{
				ICharactersSceneInteractionsArchived mainArchivedInteractions = m_jobManager.interactions.GetMainArchivedInteractions(clientsID, m_jobManager.current.mainNonPlayerCharacter.ID);
				num += CalcularFatiga(mainArchivedInteractions);
				m_jobManager.interactions.DefaultBuffAndDebuffGenerateOnlyFemale(clientsID, m_jobManager.current.mainNonPlayerCharacter, base.isAborted, base.date, out var femaleBuffByInteractions);
				list.Add(femaleBuffByInteractions);
			}
			SceneCharacterFromToBuffAndDebuff.Combine(list);
		}

		protected override CustomMonobehaviourBotonConfig Boton6()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Generar Dummy Buff",
				editorTimeVisible = false
			};
		}

		private void PhaseStarting_DEBUG()
		{
		}

		void RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner.AceptoMassageEnParte(ParteDelCuerpoHumano parte, RegistroDeFuncionesDeTrabajosDeModelaje sender)
		{
			m_MassageRequestState.finished = true;
			m_MassageRequestState.selected = parte;
			m_MassageRequestState.registro = sender;
			m_MassageHappySexRequestState.finished = true;
			m_MassageHappySexRequestState.massageAccepted = true;
			m_MassageHappySexRequestState.selected = parte;
			m_MassageHappySexRequestState.registro = sender;
		}

		void RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner.AceptoHappyEnding(RegistroDeFuncionesDeTrabajosDeModelaje sender)
		{
			m_MassageHappySexRequestState.finished = true;
			m_MassageHappySexRequestState.happyAccepted = true;
			m_MassageHappySexRequestState.registro = sender;
		}

		void RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner.AceptoGetOnTopEnding(float aceptacionOral, float aceptacionVaginal, float aceptacionAnal, RegistroDeFuncionesDeTrabajosDeModelaje sender)
		{
			m_MassageHappySexRequestState.finished = true;
			m_MassageHappySexRequestState.sexAccepted = true;
			m_MassageHappySexRequestState.analAceptance = aceptacionAnal;
			m_MassageHappySexRequestState.vagAceptance = aceptacionVaginal;
			m_MassageHappySexRequestState.oralAceptance = aceptacionOral;
			m_MassageHappySexRequestState.registro = sender;
		}

		private void MenuTipIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			args.esGreyOut = m_estadoGeneral != GamePlayEstadoGeneral.enPhase1 && m_estadoGeneral != GamePlayEstadoGeneral.enPhase2 && m_estadoGeneral != GamePlayEstadoGeneral.enPhase3;
			if (args.esGreyOut)
			{
				return;
			}
			args.esGreyOut = m_currentCountDown == null || m_currentCountDown.ended || m_currentCountDown.isWaitingForCorrutina || m_currentCountDown.flagedToStop;
			if (!args.esGreyOut)
			{
				ActividadesManager instance = Singleton<ActividadesManager>.instance;
				FemaleChar femaleChar = instance.current.mainNonPlayerCharacter as FemaleChar;
				_ = instance.current.mainPlayerCharacter;
				HandJobController componentEnRoot = femaleChar.GetComponentEnRoot<HandJobController>();
				MassageController componentEnRoot2 = femaleChar.GetComponentEnRoot<MassageController>();
				if (!componentEnRoot.AlgunaOrndeEjecutandose() && !componentEnRoot2.AlgunaOrndeEjecutandose())
				{
					args.esGreyOut = true;
				}
				if (!args.esGreyOut)
				{
					float num = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<CharacterWallet>(AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.ID, includeInactive: false).Current("fiat");
					args.esGreyOut = num < 7.5f;
				}
			}
		}

		private void MenuMoveOnIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			args.esGreyOut = m_estadoGeneral != GamePlayEstadoGeneral.enPhase1 && m_estadoGeneral != GamePlayEstadoGeneral.enPhase2 && m_estadoGeneral != GamePlayEstadoGeneral.enPhase3;
			if (!args.esGreyOut)
			{
				args.esGreyOut = m_currentCountDown == null || m_currentCountDown.ended || m_currentCountDown.flagedToStop;
			}
		}

		private void MenuGuideHerIsGrayOut(EsGreyOutEventArgs args, object sender)
		{
			args.esGreyOut = m_estadoEspecifico != GamePlayEstadoEspecifico.enPhase3Sex && m_estadoEspecifico != GamePlayEstadoEspecifico.enPhase3SexInv && m_estadoEspecifico != GamePlayEstadoEspecifico.enPhase3Oral && m_estadoEspecifico != GamePlayEstadoEspecifico.enCelo;
		}

		private void OnMenuTipClicked(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			if (m_TipCoolDonw.isOn || m_currentCountDown == null || m_currentCountDown.ended || m_currentCountDown.flagedToStop || m_currentCountDown.isWaitingForCorrutina)
			{
				return;
			}
			m_TipCoolDonw.ApplyNext(0.5f);
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
			CharacterWallet characterWallet = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<CharacterWallet>(AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.ID, includeInactive: false);
			float num = characterWallet.Current("fiat");
			if (num <= 0f)
			{
				return;
			}
			float num2 = Mathf.Min(num, 7.5f);
			SimpleWallet simpleWallet = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<SimpleWallet>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false);
			characterWallet?.Change("fiat", 0f - num2, "Tip");
			simpleWallet?.Change("fiat", num2, AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.fullName);
			m_currentTipTotalAmount += num2;
			m_totalJobTipTotalAmount += num2;
			ActividadesManager instance = Singleton<ActividadesManager>.instance;
			FemaleChar femaleChar = instance.current.mainNonPlayerCharacter as FemaleChar;
			MaleChar target = instance.current.mainPlayerCharacter as MaleChar;
			HandJobController componentEnRoot = femaleChar.GetComponentEnRoot<HandJobController>();
			MassageController componentEnRoot2 = femaleChar.GetComponentEnRoot<MassageController>();
			ICharacterRespirador characterRespirador = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<ICharacterRespirador>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false);
			Deseos deseos = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<Deseos>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false);
			float num3 = num2 / 5f;
			deseos.AumentarDeseoEntrepierna(num3 + UnityEngine.Random.value, modificar: true, 0.333f);
			deseos.AumentarDeseoNalgas(num3 + UnityEngine.Random.value, modificar: true, 0.333f);
			deseos.AumentarDeseoLabios(num3 + UnityEngine.Random.value, modificar: true, 0.333f);
			deseos.AumentarDeseoSenos(num3 + UnityEngine.Random.value, modificar: true, 0.333f);
			IEnumerator enumerator = null;
			float num4 = 0f;
			if (m_estadoEspecifico == GamePlayEstadoEspecifico.enPhase3Happy)
			{
				if (componentEnRoot.AlgunaOrndeEjecutandose())
				{
					num4 = GetVelocityByCurrentPropina(m_currentTipTotalAmount, 100f, 0.25f, 1f, 5f);
					enumerator = CamillaHandJobRutine("TValle.Camilla.Main", num4, femaleChar, target);
				}
				characterRespirador?.ChangeSaturacionNext(0.5f);
			}
			else
			{
				if (m_estadoEspecifico != GamePlayEstadoEspecifico.enPhase3Massage && m_estadoEspecifico != GamePlayEstadoEspecifico.enPhase1 && m_estadoEspecifico != GamePlayEstadoEspecifico.enPhase2)
				{
					Debug.LogException(new ArgumentOutOfRangeException());
					return;
				}
				if (componentEnRoot2.AlgunaOrndeEjecutandose())
				{
					num4 = GetVelocityByCurrentPropina(m_currentTipTotalAmount, 60f, 0.25f, 1f, 5f);
					enumerator = CamillaSideR_MassagePartRutine("TValle.Camilla.Main", m_lastSelectedRecorrido, num4, femaleChar, target);
				}
				characterRespirador?.ChangeSaturacionNext(2f);
			}
			InstantiatedSingleton<SpaSounds>.instance?.tip?.Play();
			if (enumerator != null)
			{
				GlobalUpdater.Corrutina waitFor = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, this, enumerator, OnEndedRutine);
				if (m_currentCountDown != null)
				{
					m_currentCountDown.waitFor = waitFor;
				}
			}
		}

		private void OnMenuMoveOnPhaseClicked(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			if (m_currentCountDown != null && !m_currentCountDown.ended && !m_currentCountDown.flagedToStop)
			{
				if (THSDonaController.instance.enUso)
				{
					THSDonaController.instance.StopDrawing();
				}
				m_currentCountDown.FlagToStop();
			}
		}

		private void OnMenuGuideHerClicked(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
			BoneGuiable.ActivateSkeletonEditorMode(Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter, fastSwitch: false, invisibleMode: false);
		}

		private static float GetVelocityByCurrentPropina(float currentTipTotalAmount, float maxTipTotalAmount, float minVelocity, float medVelocity, float maxVelocity)
		{
			float x = currentTipTotalAmount / maxTipTotalAmount;
			x = x.InInOutOutPowInverted(2f, 2f, 0.5f);
			return MathfExtension.LerpConMedio(minVelocity, medVelocity, maxVelocity, x);
		}

		private void OnEndedRutine(MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			ResetInputs();
			if (error != null)
			{
				RetirarPorError();
			}
		}

		private void OnEndedRutineMassage(MassageRequestState state, MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			ResetInputs();
			if (error != null)
			{
				RetirarPorError();
			}
		}

		private void OnEndedRutineMassageHappySex(MassageHappySexRequestState state, MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			ResetInputs();
			if (error != null)
			{
				RetirarPorError();
			}
		}

		private void RetirarPorError()
		{
			StopAllStates();
			m_Retirar = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, this, RetirarRutine());
		}

		private IEnumerator IntroduceToNewClientRutine()
		{
			m_currentTipTotalAmount = 0f;
			SetEstado(GamePlayEstadoEspecifico.introduciendo, changeContract: true);
			yield return null;
			Camilla camilla = InstantiatedSingleton<ColleccionDeCamillas>.instance.GetCamilla("TValle.Camilla.Main", updatedGotos: true);
			GenericUsable usableDeMainCamilla = camilla.GetComponentInChildren<GenericUsable>();
			usableDeMainCamilla.enabled = true;
			Arousal arousal = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<Arousal>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false);
			ModificadorDeFloat arousalMod = arousal.sumadorDeValor.ObtenerModificadorNotNull(this);
			arousalMod.valor.valor = 0f;
			LoaderDeNpcMasculinos.RandomGeneratorOverrider randomGeneratorOverrider = default(LoaderDeNpcMasculinos.RandomGeneratorOverrider);
			float a = MathfExtension.InverseLerpConMedio(150f, 750f, 2500f, 149.99998f);
			float b = MathfExtension.InverseLerpConMedio(150f, 750f, 2500f, 599.99994f);
			float num = UnityEngine.Random.value.InInOutOutPowInverted(2f, 2f, 0.5f);
			float value = Mathf.Lerp(a, b, num);
			randomGeneratorOverrider.money = value;
			randomGeneratorOverrider.moneyMod = 8f / 15f;
			randomGeneratorOverrider.clothes = num;
			randomGeneratorOverrider.pleasureGain = Mathf.Lerp(0.1f, 1f, UnityEngine.Random.value);
			randomGeneratorOverrider.pleasureInterExp = Mathf.Lerp(0.25f, 1f, UnityEngine.Random.value);
			randomGeneratorOverrider.pleasureInterInc = Mathf.Lerp(0f, 0.75f, UnityEngine.Random.value);
			randomGeneratorOverrider.pleasureMaxValue = Mathf.Lerp(0.5f, 1f, UnityEngine.Random.value);
			randomGeneratorOverrider.eyacTimes = Mathf.Lerp(0.333f, 1f, UnityEngine.Random.value);
			randomGeneratorOverrider.eyacAmount = Mathf.Lerp(0.333f, 1f, UnityEngine.Random.value);
			Action<SceneCharacter> beforeAwake = delegate(SceneCharacter sc)
			{
				CharacterWallet componentEnRoot2 = sc.GetComponentEnRoot<CharacterWallet>();
				if (componentEnRoot2 != null)
				{
					componentEnRoot2.msgChanges = false;
				}
			};
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener("WelcomeClient_GoTo");
			yield return GenerarMaleCharacter(goTo.transform.position, goTo.transform.forward, randomGeneratorOverrider, null, beforeAwake, setAsMain: true, null);
			yield return WaitForContractable();
			GenerarBuffDeConsentPorContrato();
			yield return null;
			OnHeroLoaded_DEBUG();
			Singleton<ActividadesManager>.instance.AddExtraComponentsAndConfigToPlayerCharacter();
			yield return null;
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: false);
			m_clientsIDs.Add(actividadesManager.current.mainPlayerCharacter.ID_Unico);
			if (m_clientsIDs.Last() == Guid.Empty)
			{
				Debug.LogError("Clien ID was not generated");
			}
			CameraFade.FadeInMain(0.75f);
			Deseos deseos = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<Deseos>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false);
			ConsentNecesario consentNecesario = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<ConsentNecesario>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false);
			bool flag = deseos.valores.entrepiernaModBySexThresholds >= 0.999f || deseos.valores.traseroModBySexThresholds >= 0.999f;
			bool flag2 = consentNecesario.consentToHero.valorNoLimitado >= 100f || consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene) || consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene);
			bool estaEnCelo = flag && flag2;
			bool num2 = !isDebugging || !m_SpaDebugger.ignoreWelcomeDialogue;
			string conversationID = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.welcome");
			string conversationID2 = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.welcomeCelo");
			string welcomeConversation = (estaEnCelo ? conversationID2 : conversationID);
			if (num2)
			{
				while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, welcomeConversation))
				{
					yield return null;
				}
			}
			IAnimatorCharacter componentEnRoot = m_jobManager.current.mainNonPlayerCharacter.GetComponentEnRoot<IAnimatorCharacter>();
			Singleton<CurrentMainChar>.instance.camara.Ver(componentEnRoot.bones.head.posicionFinal);
			m_jobManager.current.mainPlayerCharacter.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
			actividadesManager.SetUIInputsActive(active: true);
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			IRopaManager ropa = base.mainPlayerCharacter.GetComponentEnRoot<IRopaManager>();
			while (ropa.isLoadingConjunto)
			{
				yield return null;
			}
			GenerarObjetives();
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: true);
			if (estaEnCelo)
			{
				arousalMod.valor.valor = 9999f;
				usableDeMainCamilla.enabled = false;
				m_enCelo = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, WaitForPlayerResolveCeloRutine(), OnEndedRutine);
			}
			else
			{
				m_esperandoCamilla = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, WaitForPlayerToTheStretcherRutine(), OnEndedRutine);
			}
		}

		private IEnumerator WaitForPlayerResolveCeloRutine()
		{
			RegistroDeFuncionesDeTrabajosDeModelaje sender = CheckRegistroDeFunciones.TryGetRegistroDeFunciones<RegistroDeFuncionesDeTrabajosDeModelaje>();
			((RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner)this).AceptoGetOnTopEnding(-1f, -1f, 1f, sender);
			m_MassageHappySexRequestState.registro.GenerarAgreementDeTratoExplicitoAnal();
			float duration = sexDuration * 4f;
			SetEstado(GamePlayEstadoEspecifico.enCelo, changeContract: true);
			yield return null;
			GamePlayEstadoEspecifico fromEstado = m_estadoEspecifico;
			yield return null;
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			yield return CamillaCeloSexRutine(actividadesManager.current.mainNonPlayerCharacter as FemaleChar, actividadesManager.current.mainPlayerCharacter as MaleChar);
			yield return null;
			string welcomeConversationEnCelo2 = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.welcomeCelo2");
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, welcomeConversationEnCelo2))
			{
				yield return null;
			}
			IAnimatorCharacter componentEnRoot = m_jobManager.current.mainNonPlayerCharacter.GetComponentEnRoot<IAnimatorCharacter>();
			Singleton<CurrentMainChar>.instance.camara.Ver(componentEnRoot.bones.head.posicionFinal);
			m_jobManager.current.mainPlayerCharacter.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			CharacterWallet characterWallet = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<CharacterWallet>(AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.ID, includeInactive: false);
			SimpleWallet simpleWallet = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<SimpleWallet>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false);
			float valueOrDefault = (characterWallet?.Current("fiat")).GetValueOrDefault();
			characterWallet?.Change("fiat", 0f - valueOrDefault, "Tip");
			simpleWallet?.Change("fiat", valueOrDefault, AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.fullName);
			m_currentTipTotalAmount += valueOrDefault;
			m_totalJobTipTotalAmount += valueOrDefault;
			InstantiatedSingleton<SpaSounds>.instance?.tip?.Play();
			PhaseEndCountDown.Replace(ref m_currentCountDown, duration);
			yield return EsperandoPhaceEndSex(m_currentCountDown, isLastPhase: true);
			m_currentCountDown = null;
			m_despachadoPorSex = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, EsperandoRetirarsePorSexRutine(fromEstado, stopfemaleInteractions: false), OnEndedRutine);
		}

		private IEnumerator WaitForPlayerToTheStretcherRutine()
		{
			SetEstado(GamePlayEstadoEspecifico.esperandoCamilla, changeContract: true);
			yield return null;
			IInteraccionesDeCharacter inters = base.mainPlayerCharacter.GetComponentEnRoot<IInteraccionesDeCharacter>();
			while (!inters.EstaEjecutandose("tvalle.inter.MaleRestCamilla".GetHashCode()))
			{
				yield return null;
			}
			base.mainPlayerCharacter.GetComponentEnRoot<IMaleSkins>().enableHitSkinsOR.ObtenerModificadorNotNull(this).valor.valor = true;
			yield return NavToCamillaGOTORutine(Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter, "GOTO.Massage.Groin", "TValle.Camilla.Main", OnlyStrafe: false);
			m_esperandoRopaYCamilla = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update3, this, WaitForPlayerToGetNakedAndToTheStretcherRutine(), OnEndedRutine);
		}

		private IEnumerator WaitForPlayerToGetNakedAndToTheStretcherRutine()
		{
			SetEstado(GamePlayEstadoEspecifico.esperandoRopaYCamilla, changeContract: true);
			yield return null;
			IRopaManager ropa = base.mainPlayerCharacter.GetComponentEnRoot<IRopaManager>();
			IInteraccionesDeCharacter inters = base.mainPlayerCharacter.GetComponentEnRoot<IInteraccionesDeCharacter>();
			while (!inters.EstaEjecutandose("tvalle.inter.MaleRestCamilla".GetHashCode()))
			{
				yield return null;
			}
			int cubriendoFlags;
			int enumValue;
			do
			{
				yield return null;
				cubriendoFlags = (int)ropa.cubriendoFlags;
				enumValue = 2048;
			}
			while (cubriendoFlags.HasFlag(enumValue));
			ropa.OcultarPiezasCubriendo((RopaCubre)(-1), ocultar: true);
			if (isDebugging && m_SpaDebugger.startWithEnding != SpaDebugger.StartWithEnding.Default)
			{
				m_MassageHappySexRequestState.Clear();
				RegistroDeFuncionesDeTrabajosDeModelaje sender = CheckRegistroDeFunciones.TryGetRegistroDeFunciones<RegistroDeFuncionesDeTrabajosDeModelaje>();
				switch (m_SpaDebugger.startWithEnding)
				{
				case SpaDebugger.StartWithEnding.MassageEnding:
					((RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner)this).AceptoMassageEnParte(ParteDelCuerpoHumano.vientreBajo, sender);
					m_enPhase3Massage = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3MassageRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
					break;
				case SpaDebugger.StartWithEnding.HappyEnding:
					((RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner)this).AceptoHappyEnding(sender);
					m_enPhase3Happy = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3HappyRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
					break;
				case SpaDebugger.StartWithEnding.OralEnding:
					((RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner)this).AceptoGetOnTopEnding(1f, -1f, -1f, sender);
					m_enPhase3AnySex = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3AnySexRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
					break;
				case SpaDebugger.StartWithEnding.SexVaginalEnding:
					((RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner)this).AceptoGetOnTopEnding(-1f, 1f, -1f, sender);
					m_enPhase3AnySex = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3AnySexRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
					break;
				case SpaDebugger.StartWithEnding.SexAnalEnding:
					((RegistroDeFuncionesDeTrabajosDeModelaje.ISpaListiner)this).AceptoGetOnTopEnding(-1f, -1f, 1f, sender);
					m_enPhase3AnySex = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3AnySexRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
					break;
				default:
					throw new ArgumentOutOfRangeException(m_SpaDebugger.startWithEnding.ToString());
				}
			}
			else
			{
				base.mainPlayerCharacter.GetComponentEnRoot<ToggleMalePenisUserController>().enabled = false;
				m_MassageRequestState.Clear();
				m_enPhase1 = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageRequestState, this, Face1Rutine(m_MassageRequestState), OnEndedRutineMassage);
			}
		}

		private IEnumerator Face1Rutine(MassageRequestState requestState)
		{
			m_currentTipTotalAmount *= 0.5f;
			PhaseStarting_DEBUG();
			SetEstado(GamePlayEstadoEspecifico.enPhase1, changeContract: false);
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.phase1");
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
			while (DialogueManager.IsConversationActive || !requestState.finished)
			{
				yield return null;
			}
			ChangeContractByStado(GamePlayEstadoEspecifico.enPhase1);
			requestState.registro.GenerarAgreementDeTratoMassage();
			switch (requestState.selected)
			{
			case ParteDelCuerpoHumano.hombros:
				m_lastSelectedRecorrido = RecorridoDeMassgeOnMaleBody.Recorrido.Shoulder;
				break;
			case ParteDelCuerpoHumano.canillas:
				m_lastSelectedRecorrido = RecorridoDeMassgeOnMaleBody.Recorrido.Calf;
				break;
			default:
				throw new ArgumentOutOfRangeException(requestState.selected.ToString());
			}
			float velocityByCurrentPropina = GetVelocityByCurrentPropina(m_currentTipTotalAmount, 60f, 0.25f, 1f, 5f);
			yield return CamillaSideR_MassagePartRutine("TValle.Camilla.Main", m_lastSelectedRecorrido, velocityByCurrentPropina, actividadesManager.current.mainNonPlayerCharacter, actividadesManager.current.mainPlayerCharacter);
			PhaseEndCountDown.Replace(ref m_currentCountDown, massageDuration);
			yield return EsperandoPhaceEndMassage(m_currentCountDown, isLastPhase: false);
			m_currentCountDown = null;
			yield return StopInteractions(base.mainNonPlayerCharacter.GetComponent<FemaleChar>(), stopAnimPoses: true, waitForInteractionsToStop: false);
			requestState.registro.BorrarAgreementDeTrato();
			requestState.Clear();
			m_enPhase2 = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, requestState, this, Face2Rutine(requestState), OnEndedRutineMassage);
		}

		private IEnumerator Face2Rutine(MassageRequestState requestState)
		{
			m_currentTipTotalAmount *= 0.5f;
			PhaseStarting_DEBUG();
			SetEstado(GamePlayEstadoEspecifico.enPhase2, changeContract: false);
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.phase2");
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
			while (DialogueManager.IsConversationActive || !requestState.finished)
			{
				yield return null;
			}
			ChangeContractByStado(GamePlayEstadoEspecifico.enPhase1);
			requestState.registro.GenerarAgreementDeTratoMassage();
			switch (requestState.selected)
			{
			case ParteDelCuerpoHumano.pecho:
				m_lastSelectedRecorrido = RecorridoDeMassgeOnMaleBody.Recorrido.Chest;
				break;
			case ParteDelCuerpoHumano.piernas:
				m_lastSelectedRecorrido = RecorridoDeMassgeOnMaleBody.Recorrido.Leg;
				break;
			case ParteDelCuerpoHumano.abdomen:
				m_lastSelectedRecorrido = RecorridoDeMassgeOnMaleBody.Recorrido.Abdomen;
				break;
			default:
				throw new ArgumentOutOfRangeException(requestState.selected.ToString());
			}
			float velocityByCurrentPropina = GetVelocityByCurrentPropina(m_currentTipTotalAmount, 60f, 0.25f, 1f, 5f);
			yield return CamillaSideR_MassagePartRutine("TValle.Camilla.Main", m_lastSelectedRecorrido, velocityByCurrentPropina, actividadesManager.current.mainNonPlayerCharacter, actividadesManager.current.mainPlayerCharacter);
			PhaseEndCountDown.Replace(ref m_currentCountDown, massageDuration);
			yield return EsperandoPhaceEndMassage(m_currentCountDown, isLastPhase: false);
			m_currentCountDown = null;
			yield return StopInteractions(base.mainNonPlayerCharacter.GetComponent<FemaleChar>(), stopAnimPoses: true, waitForInteractionsToStop: false);
			requestState.registro.BorrarAgreementDeTrato();
			requestState.Clear();
			m_MassageHappySexRequestState.Clear();
			m_enPhase3 = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update3, m_MassageHappySexRequestState, this, Face3Rutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
		}

		private IEnumerator Face3Rutine(MassageHappySexRequestState requestState)
		{
			m_currentTipTotalAmount *= 0.5f;
			PhaseStarting_DEBUG();
			SetEstado(GamePlayEstadoEspecifico.enPhase3, changeContract: true);
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.phase3");
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
			while (DialogueManager.IsConversationActive || !requestState.finished)
			{
				yield return null;
			}
			if (requestState.sexAccepted)
			{
				m_enPhase3AnySex = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3AnySexRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
				yield break;
			}
			if (requestState.happyAccepted)
			{
				m_enPhase3Happy = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3HappyRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
				yield break;
			}
			if (requestState.massageAccepted)
			{
				m_enPhase3Massage = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3MassageRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
				yield break;
			}
			throw new ArgumentOutOfRangeException();
		}

		private IEnumerator Face3MassageRutine(MassageHappySexRequestState requestState)
		{
			PhaseStarting_DEBUG();
			SetEstado(GamePlayEstadoEspecifico.enPhase3Massage, changeContract: true);
			requestState.registro.GenerarAgreementDeTratoMassage();
			switch (requestState.selected)
			{
			case ParteDelCuerpoHumano.vientreBajo:
				m_lastSelectedRecorrido = RecorridoDeMassgeOnMaleBody.Recorrido.Groin;
				break;
			case ParteDelCuerpoHumano.pezones:
				m_lastSelectedRecorrido = RecorridoDeMassgeOnMaleBody.Recorrido.Nipple;
				break;
			default:
				throw new ArgumentOutOfRangeException(requestState.selected.ToString());
			}
			ActividadesManager instance = Singleton<ActividadesManager>.instance;
			float velocityByCurrentPropina = GetVelocityByCurrentPropina(m_currentTipTotalAmount, 60f, 0.25f, 1f, 5f);
			yield return CamillaSideR_MassagePartRutine("TValle.Camilla.Main", m_lastSelectedRecorrido, velocityByCurrentPropina, instance.current.mainNonPlayerCharacter, instance.current.mainPlayerCharacter);
			PhaseEndCountDown.Replace(ref m_currentCountDown, massageDuration);
			yield return EsperandoPhaceEndMassage(m_currentCountDown, isLastPhase: true);
			m_currentCountDown = null;
			m_despachadoPorTiempo = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, EsperandoRetirarsePorTiempoRutine(GamePlayEstadoEspecifico.enPhase3Massage), OnEndedRutine);
		}

		private IEnumerator Face3HappyRutine(MassageHappySexRequestState requestState)
		{
			PhaseStarting_DEBUG();
			SetEstado(GamePlayEstadoEspecifico.enPhase3Happy, changeContract: true);
			requestState.registro.GenerarAgreementDeTratoMassage();
			ActividadesManager instance = Singleton<ActividadesManager>.instance;
			float velocityByCurrentPropina = GetVelocityByCurrentPropina(m_currentTipTotalAmount, 100f, 0.25f, 1f, 5f);
			yield return CamillaHandJobRutine("TValle.Camilla.Main", velocityByCurrentPropina, instance.current.mainNonPlayerCharacter as FemaleChar, instance.current.mainPlayerCharacter as MaleChar);
			PhaseEndCountDown.Replace(ref m_currentCountDown, happyDuration);
			yield return EsperandoPhaceEndMassage(m_currentCountDown, isLastPhase: true);
			m_currentCountDown = null;
			m_despachadoPorTiempo = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, EsperandoRetirarsePorTiempoRutine(GamePlayEstadoEspecifico.enPhase3Happy), OnEndedRutine);
		}

		private IEnumerator Face3AnySexRutine(MassageHappySexRequestState requestState)
		{
			PhaseStarting_DEBUG();
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			bool flag = requestState.oralAceptance >= requestState.vagAceptance && requestState.oralAceptance >= requestState.analAceptance;
			bool flag2 = requestState.vagAceptance >= requestState.oralAceptance && requestState.vagAceptance >= requestState.analAceptance;
			FemaleAnimatedPoseIDs animPoseToUse;
			if (requestState.analAceptance >= requestState.oralAceptance && requestState.analAceptance >= requestState.vagAceptance)
			{
				animPoseToUse = FemaleAnimatedPoseIDs.camillaCowInv;
			}
			else if (flag2)
			{
				animPoseToUse = FemaleAnimatedPoseIDs.camillaCow;
			}
			else
			{
				if (!flag)
				{
					Debug.LogError("no se pudo definir q calse de GetON es");
					m_enPhase3Massage = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, m_MassageHappySexRequestState, this, Face3MassageRutine(m_MassageHappySexRequestState), OnEndedRutineMassageHappySex);
					yield break;
				}
				float escala = actividadesManager.current.mainNonPlayerCharacter.escala;
				animPoseToUse = ((actividadesManager.current.mainPlayerCharacter.escala >= 1f && escala <= 1f) ? FemaleAnimatedPoseIDs.camillaOralSmall : FemaleAnimatedPoseIDs.camillaOralBig);
			}
			float duration;
			switch (animPoseToUse)
			{
			case FemaleAnimatedPoseIDs.camillaOralSmall:
			case FemaleAnimatedPoseIDs.camillaOralBig:
				SetEstado(GamePlayEstadoEspecifico.enPhase3Oral, changeContract: true);
				requestState.registro.GenerarAgreementDeTratoExplicitoOral();
				duration = oralDuration;
				break;
			case FemaleAnimatedPoseIDs.camillaCow:
				SetEstado(GamePlayEstadoEspecifico.enPhase3Sex, changeContract: true);
				requestState.registro.GenerarAgreementDeTratoExplicitoVag();
				duration = sexDuration;
				break;
			case FemaleAnimatedPoseIDs.camillaCowInv:
				SetEstado(GamePlayEstadoEspecifico.enPhase3SexInv, changeContract: true);
				requestState.registro.GenerarAgreementDeTratoExplicitoAnal();
				duration = sexDuration;
				break;
			default:
				throw new ArgumentOutOfRangeException(animPoseToUse.ToString());
			}
			yield return null;
			GamePlayEstadoEspecifico fromEstado = m_estadoEspecifico;
			yield return null;
			CharacterWallet characterWallet = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<CharacterWallet>(AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.ID, includeInactive: false);
			SimpleWallet simpleWallet = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<SimpleWallet>(AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.ID, includeInactive: false);
			float valueOrDefault = (characterWallet?.Current("fiat")).GetValueOrDefault();
			characterWallet?.Change("fiat", 0f - valueOrDefault, "Tip");
			simpleWallet?.Change("fiat", valueOrDefault, AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.fullName);
			m_currentTipTotalAmount += valueOrDefault;
			m_totalJobTipTotalAmount += valueOrDefault;
			InstantiatedSingleton<SpaSounds>.instance?.tip?.Play();
			yield return CamillaSexRutine(m_estadoEspecifico, animPoseToUse, "TValle.Camilla.Big", actividadesManager.current.mainNonPlayerCharacter as FemaleChar, actividadesManager.current.mainPlayerCharacter as MaleChar);
			PhaseEndCountDown.Replace(ref m_currentCountDown, duration);
			yield return EsperandoPhaceEndSex(m_currentCountDown, isLastPhase: true);
			m_currentCountDown = null;
			m_despachadoPorSex = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, EsperandoRetirarsePorSexRutine(fromEstado, stopfemaleInteractions: true), OnEndedRutine);
		}

		private IEnumerator EsperandoPhaceEndMassage(PhaseEndCountDown countDown, bool isLastPhase)
		{
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(1f);
			countDown.startTime = Time.time;
			while (Time.time - countDown.startTime < countDown.duration)
			{
				yield return w;
				if (countDown.flagedToStop)
				{
					if (isLastPhase)
					{
						AudioSource audioSource = InstantiatedSingleton<SpaSounds>.instance?.alarm;
						if (audioSource != null && !audioSource.isPlaying)
						{
							audioSource.Play();
						}
					}
					break;
				}
				if (countDown.startTime + countDown.duration - Time.time < 5f && isLastPhase)
				{
					m_flagCantRestoreOutfit = true;
					AudioSource audioSource2 = InstantiatedSingleton<SpaSounds>.instance?.alarm;
					if (audioSource2 != null && !audioSource2.isPlaying)
					{
						audioSource2.Play();
					}
				}
			}
			while (countDown.isWaitingForCorrutina)
			{
				yield return w;
			}
			countDown.SetEnded();
		}

		private IEnumerator EsperandoPhaceEndSex(PhaseEndCountDown countDown, bool isLastPhase)
		{
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(0.5f);
			countDown.startTime = Time.time;
			while (Singleton<SkeletonEditorMode>.instance.activado || Time.time - countDown.startTime < countDown.duration)
			{
				yield return w;
				if (countDown.flagedToStop)
				{
					if (isLastPhase)
					{
						AudioSource audioSource = InstantiatedSingleton<SpaSounds>.instance?.alarm;
						if (audioSource != null && !audioSource.isPlaying)
						{
							audioSource.Play();
						}
					}
					break;
				}
				FemaleChar femaleChar = actividadesManager.current.mainNonPlayerCharacter as FemaleChar;
				if ((!femaleChar.vagHole.isPenetrated && !femaleChar.anusHole.isPenetrated && !femaleChar.bocaHole.isPenetrated) || Singleton<SkeletonEditorMode>.instance.activado)
				{
					countDown.startTime += 0.5f;
				}
				if (countDown.startTime + countDown.duration - Time.time < 5f && isLastPhase)
				{
					m_flagCantRestoreOutfit = true;
					AudioSource audioSource2 = InstantiatedSingleton<SpaSounds>.instance?.alarm;
					if (audioSource2 != null && !audioSource2.isPlaying)
					{
						audioSource2.Play();
					}
				}
			}
			while (countDown.isWaitingForCorrutina)
			{
				yield return w;
			}
			countDown.SetEnded();
		}

		private IEnumerator EsperandoRetirarsePorMaxEmocionNegativaRutine(Emotion emotion, GamePlayEstadoEspecifico fromEstado)
		{
			SetEstado(GamePlayEstadoEspecifico.despachadoPorEmoNegativa, changeContract: true);
			despachadosPorEmoNegativa++;
			MaleChar male = base.mainPlayerCharacter.GetComponent<MaleChar>();
			FemaleChar fem = base.mainNonPlayerCharacter.GetComponent<FemaleChar>();
			male.GetComponentEnRoot<PuppetMaster>();
			yield return StopServicing(fem, male, waitEyaculation: false, killPenis: false);
			yield return GetBothOffCamillaFadingCamera(fem, male, fromEstado);
			string id = emotion switch
			{
				Emotion.disappointment => "spa.boredMax", 
				Emotion.rage => "spa.rageMax", 
				Emotion.pain => "spa.painMax", 
				Emotion.fear => "spa.fearMax", 
				_ => throw new ArgumentOutOfRangeException(emotion.ToString()), 
			};
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(id);
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			m_Retirar = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, RetirarRutine(), OnEndedRutine);
		}

		private IEnumerator EsperandoRetirarsePorSexRutine(GamePlayEstadoEspecifico fromEstado, bool stopfemaleInteractions)
		{
			SetEstado(GamePlayEstadoEspecifico.despachadoPorSex, changeContract: true);
			despachadosPorSex++;
			yield return null;
			FemaleChar fem = base.mainNonPlayerCharacter.GetComponent<FemaleChar>();
			MaleChar male = base.mainPlayerCharacter.GetComponent<MaleChar>();
			AsyncSingleton<JobsManager>.instance.DropAllProps(male.ID_Unico);
			yield return null;
			yield return StopServicing(fem, male, waitEyaculation: true, male.GetComponentEnRoot<SemenParaPene>()?.eyaculando == true, stopfemaleInteractions);
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.SexEnded");
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			yield return GetBothOffCamillaFadingCamera(fem, male, fromEstado);
			m_Retirar = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, RetirarRutine(), OnEndedRutine);
		}

		private IEnumerator EsperandoRetirarsePorTiempoRutine(GamePlayEstadoEspecifico fromEstado)
		{
			SetEstado(GamePlayEstadoEspecifico.despachadoPorTiempo, changeContract: true);
			despachadosPorTiempo++;
			yield return null;
			FemaleChar fem = base.mainNonPlayerCharacter.GetComponent<FemaleChar>();
			MaleChar male = base.mainPlayerCharacter.GetComponent<MaleChar>();
			yield return StopServicing(fem, male, waitEyaculation: true, killPenis: false);
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.TimeUp");
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			yield return GetBothOffCamillaFadingCamera(fem, male, fromEstado);
			m_Retirar = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, RetirarRutine(), OnEndedRutine);
		}

		private IEnumerator EsperandoRetirarsePorSatisfechoRutine(GamePlayEstadoEspecifico fromEstado)
		{
			SetEstado(GamePlayEstadoEspecifico.despachadoPorSatisfecho, changeContract: true);
			despachadosPorSatisfecho++;
			yield return null;
			FemaleChar fem = base.mainNonPlayerCharacter.GetComponent<FemaleChar>();
			MaleChar male = base.mainPlayerCharacter.GetComponent<MaleChar>();
			yield return StopServicing(fem, male, waitEyaculation: true, killPenis: true);
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("spa.Eyaculated");
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			yield return GetBothOffCamillaFadingCamera(fem, male, fromEstado);
			m_Retirar = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, RetirarRutine(), OnEndedRutine);
		}

		private IEnumerator RetirarRutine()
		{
			InstantiatedSingleton<SpaSounds>.instance?.alarm?.Stop();
			SetEstado(GamePlayEstadoEspecifico.retirando, changeContract: true);
			FemaleChar fem = base.mainNonPlayerCharacter.GetComponent<FemaleChar>();
			MaleChar male = base.mainPlayerCharacter.GetComponent<MaleChar>();
			yield return StopServicing(fem, male, waitEyaculation: true, killPenis: true);
			yield return StopInteractions(fem, stopAnimPoses: true, waitForInteractionsToStop: true);
			yield return StopFullBodyPoseRutineMale(male);
			base.mainPlayerCharacter.GetComponentEnRoot<IMaleSkins>().enableHitSkinsOR.ObtenerModificadorNotNull(this).TryRemoverDeOwner();
			base.mainPlayerCharacter.GetComponentEnRoot<Penis>()?.erectionModificable?.RemoverModificador(this);
			CheckRegistroDeFunciones.TryGetRegistroDeFunciones<RegistroDeFuncionesDeTrabajosDeModelaje>()?.BorrarAgreementDeTrato();
			yield return null;
			male.gameObject.SetActive(value: false);
			yield return null;
			m_jobManager.DeleteAndDestroyCharacter(m_mainPlayerCharacterID);
			yield return null;
			m_clientsToGo--;
			if (m_clientsToGo <= 0)
			{
				DialogueManager.Instance.StopConversation();
				AsyncSingleton<JobsManager>.instance.EndCurrentJob();
			}
			else
			{
				SetEstado(GamePlayEstadoEspecifico.None, changeContract: true);
				GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, this, Restart());
				StopAllStates();
			}
		}

		private IEnumerator Restart()
		{
			yield return null;
			CameraFade.FadeOutMain(0.75f);
			yield return new ManualCorrutina.TValleWaitForSeconds(0.8f);
			if (!m_flagCantRestoreOutfit)
			{
				yield return RestoreConjuntoDeRopa();
			}
			else
			{
				yield return CoverExposedParts();
			}
			m_flagCantRestoreOutfit = false;
			yield return null;
			FemaleChar component = base.mainNonPlayerCharacter.GetComponent<FemaleChar>();
			TeleportToGOTO(component, "WelcomeWorker_GoTo");
			yield return ResetMainCamera();
			yield return null;
			m_introduciendo = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, IntroduceToNewClientRutine(), OnEndedRutine);
		}

		private IEnumerator StopServicing(FemaleChar fem, MaleChar male, bool waitEyaculation, bool killPenis, bool stopFemaleInteractions = true)
		{
			if (waitEyaculation)
			{
				SemenParaPene semenParaPene = male.GetComponentEnRoot<SemenParaPene>();
				while (semenParaPene?.eyaculando == true)
				{
					yield return null;
				}
			}
			Penis penis = base.mainPlayerCharacter.GetComponentEnRoot<Penis>();
			if (killPenis)
			{
				penis.erectionModificable.ObtenerModificadorNotNull(this).valor.valor = 0f;
			}
			bool waitALiitle = false;
			HandJobController handJobController = fem.GetComponentEnRoot<HandJobController>();
			HandJobController.Orden orden;
			while (handJobController.currentStado.Ejecutandose(0, out orden) && orden.velocidad > 0.25f)
			{
				orden.velocidad = (0f - orden.velocidad) * Time.deltaTime * 0.333f;
				waitALiitle = true;
				yield return null;
			}
			MassageController massageController = fem.GetComponentEnRoot<MassageController>();
			MassageController.Orden orden2;
			while (massageController.currentStado.Ejecutandose(0, out orden2) && orden2.velocidad > 0.25f)
			{
				orden2.velocidad = (0f - orden2.velocidad) * Time.deltaTime * 0.333f;
				yield return null;
			}
			ControlladorDeAutoSexV2 autoSexController = fem.GetComponentEnRoot<ControlladorDeAutoSexV2>();
			ControlladorDeAutoSexV2.Orden orden3;
			while (autoSexController.currentStado.Ejecutandose(0, out orden3) && orden3.weight > 0f)
			{
				orden3.weight = (0f - orden3.weight) * Time.deltaTime * 0.333f;
				orden3.weight = Mathf.Clamp01(orden3.weight);
				yield return null;
			}
			if (killPenis)
			{
				while (penis.currentRealErectionValue > 1f)
				{
					yield return null;
				}
			}
			if (waitALiitle)
			{
				yield return new ManualCorrutina.TValleWaitForSeconds(5f);
			}
			while (fem.vagHole.isPenetrated || fem.anusHole.isPenetrated || fem.bocaHole.isPenetrated)
			{
				fem.vagHole.ExpulsarPenes();
				fem.anusHole.ExpulsarPenes();
				fem.bocaHole.ExpulsarPenes();
				yield return null;
			}
			if (stopFemaleInteractions)
			{
				yield return StopInteractions(fem, stopAnimPoses: false, waitForInteractionsToStop: false);
			}
		}

		private IEnumerator GetBothOffCamillaFadingCamera(FemaleChar fem, MaleChar male, GamePlayEstadoEspecifico fromEstado)
		{
			PuppetMaster malePuppet = male.GetComponentEnRoot<PuppetMaster>();
			IMaleSkins maleSkins = base.mainPlayerCharacter.GetComponentEnRoot<IMaleSkins>();
			bool estaEnCamillaGrande = fromEstado == GamePlayEstadoEspecifico.enPhase3Sex || fromEstado == GamePlayEstadoEspecifico.enPhase3SexInv || fromEstado == GamePlayEstadoEspecifico.enPhase3Oral || fromEstado == GamePlayEstadoEspecifico.enCelo;
			bool estaEnCamillaPeque = fromEstado == GamePlayEstadoEspecifico.esperandoRopaYCamilla || fromEstado == GamePlayEstadoEspecifico.enPhase1 || fromEstado == GamePlayEstadoEspecifico.enPhase2 || fromEstado == GamePlayEstadoEspecifico.enPhase3 || fromEstado == GamePlayEstadoEspecifico.enPhase3Massage || fromEstado == GamePlayEstadoEspecifico.enPhase3Happy;
			bool fadeInCamera;
			if (estaEnCamillaGrande)
			{
				fadeInCamera = true;
				CameraFade.FadeOutMain(0.75f);
				yield return new ManualCorrutina.TValleWaitForSeconds(0.8f);
				if (fromEstado == GamePlayEstadoEspecifico.enCelo)
				{
					yield return null;
					TeleportToGOTO(male, "GOTO.Massage.CamillaBig.MaleOff");
					yield return null;
				}
				maleSkins.enableHitSkinsOR.ObtenerModificadorNotNull(this).valor.valor = false;
				malePuppet.mode = PuppetMaster.Mode.Disabled;
				while (malePuppet.isBlending)
				{
					yield return null;
				}
				yield return StopInteractions(fem, stopAnimPoses: true, waitForInteractionsToStop: true);
			}
			else if (estaEnCamillaPeque)
			{
				yield return StopInteractions(fem, stopAnimPoses: true, waitForInteractionsToStop: true);
				fadeInCamera = true;
				CameraFade.FadeOutMain(0.75f);
				yield return new ManualCorrutina.TValleWaitForSeconds(0.8f);
				maleSkins.enableHitSkinsOR.ObtenerModificadorNotNull(this).valor.valor = false;
			}
			else
			{
				yield return StopInteractions(fem, stopAnimPoses: true, waitForInteractionsToStop: true);
				fadeInCamera = false;
			}
			if ((estaEnCamillaGrande || estaEnCamillaPeque) && EstaEnCamllia(fem, out var camillaID, out var offCamillaGotoID))
			{
				TeleportToCamillaGOTO(fem, offCamillaGotoID, camillaID);
				yield return null;
			}
			else if (fromEstado == GamePlayEstadoEspecifico.enCelo)
			{
				yield return null;
				TeleportToGOTO(fem, "GOTO.Massage.CamillaBig.FemOff");
				yield return null;
			}
			yield return StopFullBodyPoseRutineMale(male);
			malePuppet.mode = PuppetMaster.Mode.Active;
			while (malePuppet.isBlending)
			{
				yield return null;
			}
			yield return null;
			if (fadeInCamera)
			{
				CameraFade.FadeInMain(0.75f);
			}
		}

		public override void OnNonPlayerMaxEmotionValue(Emotion emotion)
		{
		}

		public override bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			if (DialogueManager.IsConversationActive)
			{
				return false;
			}
			if ((uint)(emotion - 6) > 3u)
			{
				return true;
			}
			GamePlayEstadoEspecifico estadoEspecifico = m_estadoEspecifico;
			StopAllGamePlayStates();
			if (m_estadoGeneral != GamePlayEstadoGeneral.despachando && m_estadoGeneral != GamePlayEstadoGeneral.retirando && (m_despachadoPorEmoNegativa == null || !m_despachadoPorEmoNegativa.alive))
			{
				SetEstado(GamePlayEstadoEspecifico.despachadoPorEmoNegativa, changeContract: true);
				m_despachadoPorEmoNegativa = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, EsperandoRetirarsePorMaxEmocionNegativaRutine(emotion, estadoEspecifico), OnEndedRutine);
			}
			return m_estadoGeneral == GamePlayEstadoGeneral.retirando;
		}

		public override void OnPlayerMaxEmotionValue(Emotion emotion)
		{
		}

		public override bool OnPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			if (DialogueManager.IsConversationActive)
			{
				return false;
			}
			if (emotion != Emotion.pleasure)
			{
				return true;
			}
			GamePlayEstadoEspecifico estadoEspecifico = m_estadoEspecifico;
			StopAllGamePlayStates();
			if (m_estadoGeneral != GamePlayEstadoGeneral.despachando && m_estadoGeneral != GamePlayEstadoGeneral.retirando)
			{
				if (m_estadoEspecifico == GamePlayEstadoEspecifico.enPhase3Sex || m_estadoEspecifico == GamePlayEstadoEspecifico.enPhase3SexInv || m_estadoEspecifico == GamePlayEstadoEspecifico.enPhase3Oral || m_estadoEspecifico == GamePlayEstadoEspecifico.enCelo)
				{
					if (m_despachadoPorSex == null || !m_despachadoPorSex.alive)
					{
						bool flag = m_estadoEspecifico == GamePlayEstadoEspecifico.enCelo;
						SetEstado(GamePlayEstadoEspecifico.despachadoPorSex, changeContract: true);
						m_despachadoPorSex = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, EsperandoRetirarsePorSexRutine(estadoEspecifico, !flag), OnEndedRutine);
					}
				}
				else if (m_despachadoPorSatisfecho == null || !m_despachadoPorSatisfecho.alive)
				{
					SetEstado(GamePlayEstadoEspecifico.despachadoPorSatisfecho, changeContract: true);
					m_despachadoPorSatisfecho = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, EsperandoRetirarsePorSatisfechoRutine(estadoEspecifico), OnEndedRutine);
				}
			}
			return m_estadoGeneral == GamePlayEstadoGeneral.retirando;
		}

		private void StopAllGamePlayStates()
		{
			if (m_currentCountDown != null)
			{
				m_currentCountDown.SetEnded();
			}
			if (m_introduciendo?.alive == true)
			{
				m_introduciendo.Stop();
			}
			if (m_enCelo?.alive == true)
			{
				m_enCelo.Stop();
			}
			if (m_esperandoCamilla?.alive == true)
			{
				m_esperandoCamilla.Stop();
			}
			if (m_esperandoRopaYCamilla?.alive == true)
			{
				m_esperandoRopaYCamilla.Stop();
			}
			if (m_enPhase1?.alive == true)
			{
				m_enPhase1.Stop();
			}
			if (m_enPhase2?.alive == true)
			{
				m_enPhase2.Stop();
			}
			if (m_enPhase3?.alive == true)
			{
				m_enPhase3.Stop();
			}
			if (m_enPhase3Massage?.alive == true)
			{
				m_enPhase3Massage.Stop();
			}
			if (m_enPhase3Happy?.alive == true)
			{
				m_enPhase3Happy.Stop();
			}
			if (m_enPhase3AnySex?.alive == true)
			{
				m_enPhase3AnySex.Stop();
			}
			m_introduciendo = null;
			m_enCelo = null;
			m_esperandoCamilla = null;
			m_esperandoRopaYCamilla = null;
			m_enPhase1 = null;
			m_enPhase2 = null;
			m_enPhase3 = null;
			m_enPhase3Massage = null;
			m_enPhase3Happy = null;
			m_enPhase3AnySex = null;
		}

		private void StopAllStates()
		{
			StopAllGamePlayStates();
			if (m_despachadoPorEmoNegativa?.alive == true)
			{
				m_despachadoPorEmoNegativa.Stop();
			}
			if (m_despachadoPorSatisfecho?.alive == true)
			{
				m_despachadoPorSatisfecho.Stop();
			}
			if (m_despachadoPorTiempo?.alive == true)
			{
				m_despachadoPorTiempo.Stop();
			}
			if (m_despachadoPorSex?.alive == true)
			{
				m_despachadoPorSex.Stop();
			}
			if (m_Retirar?.alive == true)
			{
				m_Retirar.Stop();
			}
			m_despachadoPorEmoNegativa = null;
			m_despachadoPorSatisfecho = null;
			m_despachadoPorTiempo = null;
			m_despachadoPorSex = null;
			m_Retirar = null;
		}

		private void ChangeLuzByStado(GamePlayEstadoEspecifico newEstado)
		{
			switch (newEstado)
			{
			case GamePlayEstadoEspecifico.introduciendo:
			case GamePlayEstadoEspecifico.esperandoCamilla:
			case GamePlayEstadoEspecifico.esperandoRopaYCamilla:
			case GamePlayEstadoEspecifico.enPhase1:
			case GamePlayEstadoEspecifico.enPhase2:
			case GamePlayEstadoEspecifico.enPhase3:
			case GamePlayEstadoEspecifico.enPhase3Massage:
			case GamePlayEstadoEspecifico.enPhase3Happy:
				InstantiatedSingleton<ColleccionDeCamillas>.instance.UsandoCamillaNormal();
				break;
			case GamePlayEstadoEspecifico.enCelo:
			case GamePlayEstadoEspecifico.enPhase3Oral:
			case GamePlayEstadoEspecifico.enPhase3Sex:
			case GamePlayEstadoEspecifico.enPhase3SexInv:
				InstantiatedSingleton<ColleccionDeCamillas>.instance.UsandoCamillaGrande();
				break;
			default:
				throw new ArgumentOutOfRangeException(newEstado.ToString());
			case GamePlayEstadoEspecifico.None:
			case GamePlayEstadoEspecifico.despachadoPorEmoNegativa:
			case GamePlayEstadoEspecifico.despachadoPorSatisfecho:
			case GamePlayEstadoEspecifico.despachadoPorTiempo:
			case GamePlayEstadoEspecifico.despachadoPorSex:
			case GamePlayEstadoEspecifico.retirando:
				break;
			}
		}

		private void ChangeContractByStado(GamePlayEstadoEspecifico newEstado)
		{
			if (newEstado == GamePlayEstadoEspecifico.enCelo || (uint)(newEstado - 5) <= 7u)
			{
				RemoverBuffDeConsentPorContrato();
			}
			else
			{
				GenerarBuffDeConsentPorContrato();
			}
		}

		private void SetEstado(GamePlayEstadoEspecifico estado, bool changeContract)
		{
			if (changeContract && estado != m_estadoEspecifico)
			{
				try
				{
					ChangeLuzByStado(estado);
					ChangeContractByStado(estado);
				}
				catch (Exception)
				{
					throw;
				}
			}
			m_estadoEspecifico = estado;
			switch (estado)
			{
			case GamePlayEstadoEspecifico.None:
				m_estadoGeneral = GamePlayEstadoGeneral.None;
				break;
			case GamePlayEstadoEspecifico.introduciendo:
				m_estadoGeneral = GamePlayEstadoGeneral.introduciendo;
				break;
			case GamePlayEstadoEspecifico.enCelo:
				m_estadoGeneral = GamePlayEstadoGeneral.enCelo;
				break;
			case GamePlayEstadoEspecifico.esperandoCamilla:
			case GamePlayEstadoEspecifico.esperandoRopaYCamilla:
				m_estadoGeneral = GamePlayEstadoGeneral.esperandoRopaYCamilla;
				break;
			case GamePlayEstadoEspecifico.enPhase1:
				m_estadoGeneral = GamePlayEstadoGeneral.enPhase1;
				break;
			case GamePlayEstadoEspecifico.enPhase2:
				m_estadoGeneral = GamePlayEstadoGeneral.enPhase2;
				break;
			case GamePlayEstadoEspecifico.enPhase3:
			case GamePlayEstadoEspecifico.enPhase3Massage:
			case GamePlayEstadoEspecifico.enPhase3Happy:
			case GamePlayEstadoEspecifico.enPhase3Oral:
			case GamePlayEstadoEspecifico.enPhase3Sex:
			case GamePlayEstadoEspecifico.enPhase3SexInv:
				m_estadoGeneral = GamePlayEstadoGeneral.enPhase3;
				break;
			case GamePlayEstadoEspecifico.despachadoPorEmoNegativa:
			case GamePlayEstadoEspecifico.despachadoPorSatisfecho:
			case GamePlayEstadoEspecifico.despachadoPorTiempo:
			case GamePlayEstadoEspecifico.despachadoPorSex:
				m_estadoGeneral = GamePlayEstadoGeneral.despachando;
				break;
			case GamePlayEstadoEspecifico.retirando:
				m_estadoGeneral = GamePlayEstadoGeneral.retirando;
				break;
			default:
				throw new ArgumentOutOfRangeException(estado.ToString());
			}
		}

		private void GenerarObjetives()
		{
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			IRopaManager maleRopa = base.mainPlayerCharacter.GetComponentEnRoot<IRopaManager>();
			IInteraccionesDeCharacter inters = base.mainPlayerCharacter.GetComponentEnRoot<IInteraccionesDeCharacter>();
			ISMAJobObjective iSMAJobObjective = instance.objectives.CreateObjective("tvalle.SpaJob.GetOnStrecher", GetTexto(0), checkAfterCompleted: false, () => inters.EstaEjecutandose("tvalle.inter.MaleRestCamilla".GetHashCode()), ObjectiveCheckFrequency.delayed);
			ISMAJobObjective iSMAJobObjective2 = instance.objectives.CreateObjective("tvalle.SpaJob.GetNaked", GetTexto(1), checkAfterCompleted: false, () => maleRopa.cubriendoFlags == RopaCubre.None, ObjectiveCheckFrequency.delayed);
			ISMAJobObjective iSMAJobObjective3 = instance.objectives.CreateObjective("tvalle.SpaJob.TipGer", GetTexto(2), checkAfterCompleted: false, () => m_currentTipTotalAmount > 0f, ObjectiveCheckFrequency.delayed);
			m_actividadObjectivesOptional.Add((GameplayObjectives.Objective)iSMAJobObjective);
			m_actividadObjectivesOptional.Add((GameplayObjectives.Objective)iSMAJobObjective2);
			m_actividadObjectivesOptional.Add((GameplayObjectives.Objective)iSMAJobObjective3);
			m_jobManager.objectives.AddObjectives(m_actividadObjectivesRequired, required: true);
			m_jobManager.objectives.AddObjectives(m_actividadObjectivesOptional, required: false);
		}

		private static string GetTexto(int index)
		{
			DisplayLocalizacion displayId = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId;
			if (textos.TryGetValue(displayId, out var value) && index >= 0 && index < value.Length)
			{
				return value[index];
			}
			return string.Empty;
		}
	}
}
