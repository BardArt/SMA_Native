using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Productos.Juegos.Reception;
using Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles;
using Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.General.Scenas;
using Assets.TValle.Pro.Entrevista.Tiempo.Runtime.Genetica;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Scenes;
using Assets._ReusableScripts.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.Globales
{
	public class SMAGameplayController : Singleton<SMAGameplayController>
	{
		[Serializable]
		public class ConfigEmplyment
		{
			[NonSerialized]
			[Obsolete]
			public int vacanciesPerLvl = 1;
		}

		[Serializable]
		public class ConfigCampaing
		{
			public int freeforAllSujetosCount = 12;

			public int amateurSujetosCount = 24;

			public int professionalSujetosCount = 36;
		}

		public enum CampaingType
		{
			[DescripcionLocalizado("Open to everyone", "US")]
			free,
			[DescripcionLocalizado("Only amateurs are allowed", "US")]
			amateur,
			[DescripcionLocalizado("Exclusive to professionals", "US")]
			professional,
			testing
		}

		public const string campaingTypeSaveName = "Type";

		public const string campaingPhasesCountSaveName = "PhasesC";

		public const string campaingCurrentPhasesSaveName = "PhaseI";

		public const int freeforAllSujetosLvl = 0;

		public const int amateurSujetosLvl = 1;

		public const int professionalSujetosLvl = 2;

		public ConfigEmplyment configEmplyment = new ConfigEmplyment();

		public ConfigCampaing configCampaing = new ConfigCampaing();

		[SerializeField]
		private int m_officeLvl;

		[SerializeField]
		private ModificadorDeBool m_inputMod;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_CampaingCambiado;

		[SerializeField]
		[ReadOnlyUI]
		private float m_costoCampaing;

		[SerializeField]
		private bool m_forzarCampaingTESTING;

		private ModificadorDeBool m_hidingLoadingUI;

		private static readonly int[] m_maxModelsPerOffice = new int[5] { 1, 3, 5, 7, 10 };

		protected override void DoAwake()
		{
			base.DoAwake();
		}

		private void Start()
		{
			if (Singleton<PlayerInputProxy>.IsInScene)
			{
				m_inputMod = Singleton<PlayerInputProxy>.instance.activoModificableOverallAND.ObtenerModificadorNotNull(this);
			}
			m_hidingLoadingUI = Singleton<LoadingPanel>.instance.hidingModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (Singleton<PlayerInputProxy>.IsInScene)
			{
				m_inputMod?.TryRemoverDeOwner();
			}
			if (Singleton<LoadingPanel>.IsInScene)
			{
				m_hidingLoadingUI?.TryRemoverDeOwner();
			}
		}

		public int GetCurrentMaxPosibleModelsEmployees()
		{
			m_officeLvl = MemoriaDeSMAGamePlay.GetCurrentOfficeLvl(GlobalSingletonV2<MemoriaJson>.instance);
			if (m_maxModelsPerOffice.ContieneIndex(m_officeLvl))
			{
				return m_maxModelsPerOffice[m_officeLvl];
			}
			return m_maxModelsPerOffice.Last();
		}

		public bool IsHired(string npcID)
		{
			List<string> list = new List<string>();
			MemoriaDeSMAModelosFemeninas.HiredNPCs(GlobalSingletonV2<MemoriaJson>.instance, list);
			return list.Contains(npcID);
		}

		public bool CanBeHired(string npcID, bool checkIfIsAlreadyHired)
		{
			if (checkIfIsAlreadyHired && IsHired(npcID))
			{
				return false;
			}
			return true;
		}

		public bool HayVacantesDisponibles()
		{
			int num = MemoriaDeSMAModelosFemeninas.HiredNPCCount(GlobalSingletonV2<MemoriaJson>.instance);
			int currentMaxPosibleModelsEmployees = GetCurrentMaxPosibleModelsEmployees();
			return num < currentMaxPosibleModelsEmployees;
		}

		public int VacantesDisponibles()
		{
			int num = MemoriaDeSMAModelosFemeninas.HiredNPCCount(GlobalSingletonV2<MemoriaJson>.instance);
			return GetCurrentMaxPosibleModelsEmployees() - num;
		}

		public bool TryHire(string npcID, float salario, float comision, Texture2D portrait = null, bool disposePortrait = false, ICharacter character = null)
		{
			ISujetoIdentificableNpc sujetoIdentificableNpc = LoaderDeNpcFemeninos.ReadFromMemoryNPC(npcID, GlobalSingletonV2<MemoriaJson>.instance);
			try
			{
				LoaderDeNpcFemeninos.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, sujetoIdentificableNpc, character, portrait);
				if (!MemoriaDeSMAModelosFemeninas.TryWriteNPCAsHired(GlobalSingletonV2<MemoriaJson>.instance, npcID, salario, comision))
				{
					MemoriaDeSujetosNpcFemenina.BorrarNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, npcID, forzar: false);
					return false;
				}
				Singleton<PiscinaDeCampaingActual>.instance.RemoveHiredNPCIDFromPoolMem(npcID);
				return true;
			}
			finally
			{
				sujetoIdentificableNpc?.Destruir();
				if (disposePortrait && portrait != null)
				{
					UnityEngine.Object.Destroy(portrait);
				}
			}
		}

		public bool TryFire(string npcID, out float salary)
		{
			MemoriaDeSMAModelosFemeninas.GetModeSalaryAndCommission(GlobalSingletonV2<MemoriaJson>.instance, npcID, out salary, out var _);
			MemoriaDeSMAModelosFemeninas.EraseNPCAsHired(GlobalSingletonV2<MemoriaJson>.instance, npcID);
			MemoriaDeSujetosNpcFemenina.BorrarNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, npcID, forzar: false);
			return true;
		}

		public bool CampaingExiste()
		{
			bool flag = Singleton<SimplifiedAutoRatings>.instance.autoRatingProfile != null;
			bool flag2 = Singleton<PiscinaDeCampaingActual>.instance.CampaingExiste();
			if (!flag || !flag2)
			{
				if (flag != flag2)
				{
					EndCampaing();
				}
				return false;
			}
			return true;
		}

		public void EndCampaing()
		{
			Singleton<SimplifiedAutoRatings>.instance.RemoveProfile(saveToMemory: true);
			Singleton<PiscinaDeCampaingActual>.instance.EndCampaing();
			GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/").ClearData();
		}

		public int GetCantidadMaximaDePhasesDeCampaing()
		{
			return GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/").FindDataInt("PhasesC", 3);
		}

		public int GetCantidadMaximaDeNextPhasesDeCampaing()
		{
			return GetCantidadMaximaDePhasesDeCampaing() - 1;
		}

		public int GetCurrentIndexDePhasesDeCampaing()
		{
			return GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/").FindDataInt("PhaseI", 0);
		}

		public CampaingType GetCurrentCampaingType()
		{
			return (CampaingType)GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/").FindDataInt("Type", 0);
		}

		public int GetInterviwedModelsCountInCurrentCampaing()
		{
			int num = 0;
			foreach (ISujetoIdentificableNpc item in (IEnumerable<ISujetoIdentificableNpc>)Singleton<PiscinaDeCampaingActual>.instance)
			{
				if (item is ISujetoCalificable { interviewed: not false })
				{
					num++;
				}
			}
			return num;
		}

		public int GetModelsCountInCurrentCampaing()
		{
			return Singleton<PiscinaDeCampaingActual>.instance.Count;
		}

		public void StartCampaing(CampaingType type, string autoRatingProfile, float cost)
		{
			if (m_forzarCampaingTESTING && Application.isEditor)
			{
				type = CampaingType.testing;
			}
			if (m_CampaingCambiado)
			{
				throw new InvalidOperationException("Primero se debe terminanrse el proceso actual");
			}
			if (CampaingExiste())
			{
				throw new InvalidOperationException("Primero se debe finalizar la campaña pasada");
			}
			try
			{
				SaveLoadProfilePortraits.Cargar(autoRatingProfile, out var image, out var extradata);
				AutoRatingWraper autoRatingWraper = JsonUtility.FromJson<AutoRatingWraper>(Encoding.UTF8.GetString(extradata));
				Singleton<SimplifiedAutoRatings>.instance.ChangeProfile(autoRatingWraper.modo, autoRatingProfile, ref autoRatingWraper.simple, ref autoRatingWraper.completa, image, saveToMemory: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return;
			}
			int phasesDeTypo = GetPhasesDeTypo(type);
			int count;
			int num;
			switch (type)
			{
			case CampaingType.free:
				count = configCampaing.freeforAllSujetosCount;
				num = 0;
				break;
			case CampaingType.amateur:
				count = configCampaing.amateurSujetosCount;
				num = 1;
				break;
			case CampaingType.professional:
				count = configCampaing.professionalSujetosCount;
				num = 2;
				break;
			case CampaingType.testing:
				count = 100;
				num = 0;
				break;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			}
			int rondas = num + 1;
			m_costoCampaing = cost;
			m_CampaingCambiado = true;
			m_inputMod.valor.valor = false;
			GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, this, CreatingPoolAndStartCampaingRutine(type, phasesDeTypo, count, rondas, OnCampaingStartResult), OnCampaingStartRutineEnded);
		}

		private IEnumerator CreatingPoolAndStartCampaingRutine(CampaingType type, int phases, int count, int rondas, Action<bool> resultado)
		{
			bool errorInCampaing = false;
			ManualCorrutina.OnEndedHandler onEndedCampaing = delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				if (error != null)
				{
					Debug.LogError("no se pudo completar la Campaing", this);
					errorInCampaing = true;
				}
			};
			m_hidingLoadingUI.valor.valor = false;
			yield return null;
			if (Singleton<LoadingPanel>.IsInScene)
			{
				LoadingPanel loadingPanel = Singleton<LoadingPanel>.instance;
				loadingPanel.nextUserText = loadingPanel.defaultText + " Creating Pool...";
			}
			for (int i = 0; i < 10; i++)
			{
				yield return null;
			}
			Singleton<PiscinaDeCampaingActual>.instance.StartCampaing(count);
			int num = 0;
			IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/");
			node.AddData("Type", (int)type);
			node.AddData("PhasesC", phases);
			node.AddData("PhaseI", num);
			if (Singleton<LoadingPanel>.IsInScene)
			{
				LoadingPanel loadingPanel2 = Singleton<LoadingPanel>.instance;
				loadingPanel2.nextUserText = loadingPanel2.defaultText + " Creating Models...";
			}
			GlobalUpdater.Corrutina startCampaingRutine = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, StartOrGoNextPhaseCampaingRutine(type, num, rondas, puedeReproducir: true, resultado), onEndedCampaing);
			while (!startCampaingRutine.finalizada)
			{
				yield return null;
			}
			if (errorInCampaing)
			{
				Debug.LogError("Error stating Campaing, campaing will be terminated", this);
				resultado(obj: false);
			}
		}

		private IEnumerator StartOrGoNextPhaseCampaingRutine(CampaingType type, int phaseActual, int rounds, bool puedeReproducir, Action<bool> resultado)
		{
			m_hidingLoadingUI.valor.valor = false;
			bool ratingSceneLoaded = false;
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 9;
			pedido.doLoadOrDoUnload = true;
			pedido.onPedidoFinalizado += delegate
			{
				ratingSceneLoaded = true;
			};
			Singleton<SceneLoader>.instance.AddPedido(pedido);
			while (!ratingSceneLoaded)
			{
				yield return null;
			}
			yield return null;
			Scene ratingSceneStruck = SceneManager.GetSceneByBuildIndex(9);
			StandAloneRatingScene ratingScene = SceneSingletonV2<StandAloneRatingScene>.Instance(ratingSceneStruck);
			if (ratingScene == null)
			{
				Debug.LogError("no existe StandAloneRatingScene", this);
				resultado(obj: false);
				yield break;
			}
			bool errorInRounds = false;
			ManualCorrutina.OnEndedHandler onEndedRound = delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				if (error != null)
				{
					Debug.LogError("no se completar ronda de rating", this);
					errorInRounds = true;
				}
			};
			float currentProgress = 0f;
			Action<float> onUpdateProgress = delegate(float adding)
			{
				currentProgress += adding;
				if (Singleton<LoadingPanel>.IsInScene)
				{
					LoadingPanel loadingPanel = Singleton<LoadingPanel>.instance;
					loadingPanel.nextUserText = loadingPanel.defaultText + " Creating Models... (" + currentProgress.ToString("0.0") + "%)";
				}
			};
			float loadingProgressPerRound = 100f / (float)rounds;
			for (int i = 0; i < rounds; i++)
			{
				bool isLastRound = i.IsLastIndex(rounds);
				GlobalUpdater.Corrutina roundRutine = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update2, this, RateModelsInCampaingRutine(ratingScene, ratingSceneStruck, type, phaseActual, isLastRound, loadingProgressPerRound, onUpdateProgress, resultado), onEndedRound);
				while (!roundRutine.finalizada)
				{
					yield return null;
				}
				yield return null;
				if (Singleton<PiscinaDeCampaingActual>.instance.ObtenerSujetoNonRated() != null)
				{
					Debug.LogError("no se lograron calificar todos los npc", this);
					resultado(obj: false);
					yield break;
				}
				if (!isLastRound && puedeReproducir)
				{
					Singleton<PiscinaDeCampaingActual>.instance.Reproducir();
				}
			}
			if (errorInRounds)
			{
				Debug.LogError("Error rating models in round, campaing will be terminated", this);
				resultado(obj: false);
				yield break;
			}
			bool ratingSceneUnLoaded = false;
			SceneLoader.Pedido pedido2 = SceneLoader.Pedido.@default;
			pedido2.scene.index = 9;
			pedido2.doLoadOrDoUnload = false;
			pedido2.onPedidoFinalizado += delegate
			{
				ratingSceneUnLoaded = true;
			};
			Singleton<SceneLoader>.instance.AddPedido(pedido2);
			while (!ratingSceneUnLoaded)
			{
				yield return null;
			}
			resultado(obj: true);
		}

		private IEnumerator RateModelsInCampaingRutine(StandAloneRatingScene ratingScene, Scene scene, CampaingType type, int phaseActual, bool isLastRound, float loadingProgressPerRound, Action<float> updateProgress, Action<bool> resultado)
		{
			_ = Singleton<PiscinaDeCampaingActual>.instance.Count;
			int slots = 12;
			bool errorRatingNpcs = false;
			ManualCorrutina.OnEndedHandler onEndedRating = delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				if (error != null)
				{
					Debug.LogError("no se puto ratear un npc", this);
					errorRatingNpcs = true;
				}
				slots++;
			};
			float loadingProgressPerModel = loadingProgressPerRound / (float)Singleton<PiscinaDeCampaingActual>.instance.Count;
			List<GlobalUpdater.Corrutina> RateNPCRutinas = new List<GlobalUpdater.Corrutina>();
			List<IFemaleCharInfoPromediable> infosResult = new List<IFemaleCharInfoPromediable>();
			int modelIndex = 0;
			foreach (ISujetoIdentificableNpc npc in (IEnumerable<ISujetoIdentificableNpc>)Singleton<PiscinaDeCampaingActual>.instance)
			{
				_ = slots;
				while (slots <= 0)
				{
					yield return null;
				}
				yield return null;
				GlobalUpdater.Corrutina item = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update3, this, RateNPCRutine(ratingScene, scene, npc, type, phaseActual, isLastRound, loadingProgressPerModel, infosResult, updateProgress), onEndedRating);
				RateNPCRutinas.Add(item);
				slots--;
				modelIndex++;
			}
			for (int i = 0; i < RateNPCRutinas.Count; i++)
			{
				while (!RateNPCRutinas[i].finalizada)
				{
					yield return null;
				}
			}
			if (Application.isEditor && infosResult.Count > 0)
			{
				IFemaleCharInfoPromediable obj = infosResult.Promedio();
				Debug.LogWarning("Individuos: " + infosResult.Count + "\n" + JsonUtility.ToJson(obj, prettyPrint: true));
			}
			if (errorRatingNpcs)
			{
				Debug.LogError("Error rating models, campaing will be terminated", this);
				resultado(obj: false);
			}
		}

		private IEnumerator RateNPCRutine(StandAloneRatingScene ratingScene, Scene scene, ISujetoIdentificableNpc npc, CampaingType type, int phaseActual, bool loadInfo, float loadingProgressPerModel, IList<IFemaleCharInfoPromediable> infosResult, Action<float> updateProgress)
		{
			float loadingProgressPerProcedimiento = loadingProgressPerModel / 4f;
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(0.025f);
			StandAloneRatingScene.Slot slot = ratingScene.GetSlot();
			slot.SetData(npc);
			slot.Instantiate(scene);
			updateProgress(loadingProgressPerProcedimiento);
			yield return w;
			slot.LoadNPCToFemaleChar();
			updateProgress(loadingProgressPerProcedimiento);
			yield return w;
			yield return w;
			yield return w;
			if (loadInfo)
			{
				bool terminoInfoLoading = false;
				Action<bool> result = delegate(bool r)
				{
					if (!r)
					{
						Debug.LogError("Fallo generando info de npc: " + npc.NpcID.ToString(), this);
					}
					terminoInfoLoading = true;
				};
				CurriculumVitaeSmallInfo info = new CurriculumVitaeSmallInfo();
				StartCoroutine(LoadSmallInfoRutine(slot.instantiatedFemale, info, infosResult, result));
				while (!terminoInfoLoading)
				{
					yield return null;
				}
				MemoriaDeSujetosNpcFemenina.EscribirPortraitDeNpcAMemoria(GlobalSingletonV2<MemoriaJson>.instance, npc, info.imagen);
				npc.dataContainer.AddData("height", info.height);
				npc.dataContainer.AddData("chest", info.chest);
				npc.dataContainer.AddData("waist", info.waist);
				npc.dataContainer.AddData("hips", info.hips);
				OverrideGenes(npc, type, phaseActual);
			}
			updateProgress(loadingProgressPerProcedimiento);
			slot.DoAutoRating(out var aparienciaRatingResult, out var personalidadRatingResult);
			foreach (KeyValuePair<string, float> item in aparienciaRatingResult)
			{
				Singleton<PiscinaDeCampaingActual>.instance.flagScoreAparienciaCurrentFemaleV2.AddOrReplase(item.Key, item.Value);
			}
			foreach (KeyValuePair<string, float> item2 in personalidadRatingResult)
			{
				Singleton<PiscinaDeCampaingActual>.instance.flagScorePersonalidadCurrentFemaleV2.AddOrReplase(item2.Key, item2.Value);
			}
			Singleton<PiscinaDeCampaingActual>.instance.SetFemaleRate(npc.NpcID);
			updateProgress(loadingProgressPerProcedimiento);
			yield return null;
			slot.Destroy();
			yield return null;
		}

		private int GetPhasesDeTypo(CampaingType type)
		{
			switch (type)
			{
			case CampaingType.free:
			case CampaingType.testing:
				return 2;
			case CampaingType.amateur:
				return 3;
			case CampaingType.professional:
				return 4;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			}
		}

		private void OverrideGenes(ISujetoIdentificableNpc npc, CampaingType type, int phaseActual)
		{
			float num;
			float num2;
			float num3;
			float outPow;
			float outPow2;
			float outPow3;
			switch (type)
			{
			case CampaingType.free:
			case CampaingType.testing:
				num = 0f;
				num2 = 1f;
				num3 = 3f;
				outPow = 1f;
				outPow2 = 1f;
				outPow3 = 1f;
				break;
			case CampaingType.amateur:
				num = 0.5f;
				num2 = 2f;
				num3 = 2f;
				outPow = 3f;
				outPow2 = 3f;
				outPow3 = 1f;
				break;
			case CampaingType.professional:
				num = 1f;
				num2 = 3f;
				num3 = 1f;
				outPow = 99f;
				outPow2 = 6f;
				outPow3 = 1.4f;
				break;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			}
			MapaDeAlteracionesPersonalidadFemeninaBase mapaDeAlteracionesPersonalidadFemeninaBase = (npc.personalidad as SujetoAlteradoresPersonalidadFemeninos).@base;
			mapaDeAlteracionesPersonalidadFemeninaBase.PrepareAlteradoresDicc();
			ModificadoresDeAlterador mod = mapaDeAlteracionesPersonalidadFemeninaBase.preparedAlteradoresDicc[AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.pobreza]];
			ModificadoresDeAlterador mod2 = mapaDeAlteracionesPersonalidadFemeninaBase.preparedAlteradoresDicc[AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorDinero]];
			OverrideGeneDeTrait(mod, num3, num2, 1f - num);
			OverrideGeneDeTrait(mod2, num2, num3, num);
			ModificadoresDeAlterador mod3 = mapaDeAlteracionesPersonalidadFemeninaBase.preparedAlteradoresDicc[AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorModelaje]];
			ModificadoresDeAlterador mod4 = mapaDeAlteracionesPersonalidadFemeninaBase.preparedAlteradoresDicc[AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorModelajeUnderwear]];
			ModificadoresDeAlterador mod5 = mapaDeAlteracionesPersonalidadFemeninaBase.preparedAlteradoresDicc[AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorModelajeHerotico]];
			OverrideGeneDeTrait(mod3, outPow);
			OverrideGeneDeTrait(mod4, outPow2);
			OverrideGeneDeTrait(mod5, outPow3);
			ModificadoresDeAlterador mod6 = mapaDeAlteracionesPersonalidadFemeninaBase.preparedAlteradoresDicc[AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorTratoDeClientes]];
			ModificadoresDeAlterador mod7 = mapaDeAlteracionesPersonalidadFemeninaBase.preparedAlteradoresDicc[AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorTratoEspecialDeClientes]];
			ModificadoresDeAlterador mod8 = mapaDeAlteracionesPersonalidadFemeninaBase.preparedAlteradoresDicc[AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorTratoExplicitoDeClientes]];
			OverrideGeneDeTrait(mod6, 3f);
			OverrideGeneDeTrait(mod7, 0.5f);
			OverrideGeneDeTrait(mod8, 0.25f);
		}

		private void OverrideGeneDeTrait(ModificadoresDeAlterador mod, float outPowToMiddle, float inPowToMiddle, float middle)
		{
			for (int i = 0; i < mod.modificadores.Length; i++)
			{
				float t = UnityEngine.Random.value.InInOutOutPowInverted(outPowToMiddle, inPowToMiddle, middle);
				mod.modificadores[i] = Mathf.Lerp(0.05f, 1f, t);
			}
		}

		private void OverrideGeneDeTrait(ModificadoresDeAlterador mod, float outPow)
		{
			for (int i = 0; i < mod.modificadores.Length; i++)
			{
				float t = UnityEngine.Random.value.OutPow(outPow);
				mod.modificadores[i] = Mathf.Lerp(0.05f, 1f, t);
			}
		}

		private IEnumerator LoadSmallInfoRutine(Character character, CurriculumVitaeSmallInfo infoResult, IList<IFemaleCharInfoPromediable> infosResult, Action<bool> result)
		{
			SelfPortraitCamera selfPortraitCamera = character.GetComponentInChildren<SelfPortraitCamera>();
			if (selfPortraitCamera == null)
			{
				Debug.LogError("Character: " + character.nombreCompleto + " no tiene SelfPortraitCamera", character);
				result(obj: false);
				yield break;
			}
			selfPortraitCamera.TurnOnFlash();
			yield return new WaitForSeconds(0.333f);
			IFemaleCharInfo componentInChildren = character.GetComponentInChildren<IFemaleCharInfo>();
			if (componentInChildren == null)
			{
				Debug.LogError("Character: " + character.nombreCompleto + " no tiene IFemaleCharInfo", character);
				result(obj: false);
				yield break;
			}
			componentInChildren.ActualizarInfo();
			infoResult.height = Mathf.RoundToInt(character.estatura * 100f) + " cm";
			infoResult.chest = componentInChildren.chest + "(" + componentInChildren.cup + " Cup) cm";
			infoResult.waist = componentInChildren.waist + " cm";
			infoResult.hips = componentInChildren.hips + " cm";
			if (Application.isEditor)
			{
				infosResult.Add(componentInChildren.GetPromediableData());
			}
			yield return new WaitForEndOfFrame();
			infoResult.imagen = selfPortraitCamera.TakeFemalePortrait();
			result(obj: true);
		}

		private void OnCampaingStartResult(bool exito)
		{
			if (!exito)
			{
				Debug.LogError("Could not start a new campaign", this);
				EndCampaing();
			}
		}

		private void OnCampaingStartRutineEnded(MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			m_CampaingCambiado = false;
			m_inputMod.valor.valor = true;
			m_hidingLoadingUI.valor.valor = true;
			CharacterWallet characterWallet = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<CharacterWallet>();
			if (characterWallet != null)
			{
				characterWallet.Change("fiat", 0f - m_costoCampaing, "Latest campaign expense");
			}
			m_costoCampaing = 0f;
			if (error != null)
			{
				Debug.LogException(error, this);
				OnCampaingStartResult(exito: false);
			}
			else
			{
				Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
				Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType);
				Singleton<MainCanvas>.instance.MostrartMsg("", "A new campaign was launched.", 5f, waitInFront: true);
			}
		}

		public void GoNextCampaingPhase()
		{
			if (m_CampaingCambiado)
			{
				throw new InvalidOperationException("Primero se debe terminanrse el proceso actual");
			}
			if (!CampaingExiste())
			{
				throw new InvalidOperationException("Primero se debe comenzar una campaña");
			}
			try
			{
				Singleton<PiscinaDeCampaingActual>.instance.Reproducir();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return;
			}
			int rounds = 1;
			m_CampaingCambiado = true;
			m_inputMod.valor.valor = false;
			IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/");
			CampaingType type = (CampaingType)node.FindDataInt("Type", 0);
			int num = node.FindDataInt("PhaseI", 0) + 1;
			node.AddData("PhaseI", num);
			GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, StartOrGoNextPhaseCampaingRutine(type, num, rounds, puedeReproducir: false, OnGoNextCampaingPhaseResult), OnGoNextCampaingPhaseEnded);
		}

		private void OnGoNextCampaingPhaseResult(bool exito)
		{
			if (!exito)
			{
				Debug.LogError("Could not Go Next campaign Phase", this);
				EndCampaing();
			}
		}

		private void OnGoNextCampaingPhaseEnded(MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			m_CampaingCambiado = false;
			m_inputMod.valor.valor = true;
			m_hidingLoadingUI.valor.valor = true;
			if (error != null)
			{
				Debug.LogException(error, this);
				OnCampaingStartResult(exito: false);
			}
			else
			{
				Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
				Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType);
				Singleton<MainCanvas>.instance.MostrartMsg("", "A new campaign phase started.", 5f, waitInFront: true);
			}
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			foreach (ISujetoIdentificableNpc item in (IEnumerable<ISujetoIdentificableNpc>)Singleton<PiscinaDeCampaingActual>.instance)
			{
				Singleton<PiscinaDeCampaingActual>.instance.SetFemaleAsInterviewed(item.NpcID);
			}
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "DEBUG flag all as interviewd",
				editorTimeVisible = false
			};
		}
	}
}
