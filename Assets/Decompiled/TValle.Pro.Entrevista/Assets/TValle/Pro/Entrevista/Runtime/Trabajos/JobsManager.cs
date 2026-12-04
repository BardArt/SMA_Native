using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos;
using Assets.TValle.Pro.Entrevista.Runtime.General.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.Clothing;
using Assets.TValle.Tools.Runtime.Memory;
using Assets.TValle.Tools.Runtime.Moddding.Clothing.Maps;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii.Inputs;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using InterfaceFields;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos
{
	public class JobsManager : AsyncSingleton<JobsManager>, ISMAJobsManager
	{
		public class Outfits : ISMAJobsOutfits
		{
			private JobsManager m_manager;

			public void Init(JobsManager manager)
			{
				m_manager = manager;
			}

			public int CountOfClothingPiecesCoveringBodyPartOfMainPlayer(SensitiveBodyPart bodyPart)
			{
				int num = Singleton<CurrentMainChar>.instance.GetCachedComponentInCharacter<IRopaManager>()?.CantidadPiezasCubriendo(bodyPart.GetPart().Parce(), ignorarOcultas: true) ?? (-1);
				if (num < 0)
				{
					Debug.LogError("CountOfClothingPiecesCoveringBodyPartOfMainPlayer Error", m_manager);
				}
				return num;
			}

			public int CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer(SensitiveBodyPart bodyPart)
			{
				int num = Singleton<CurrentTargetChar>.instance.GetCachedComponentInCharacter<IRopaManager>()?.CantidadPiezasCubriendo(bodyPart.GetPart().Parce(), ignorarOcultas: true) ?? (-1);
				if (num < 0)
				{
					Debug.LogError("CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer Error", m_manager);
				}
				return num;
			}

			public ClothingItemMap.Type GetFirstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer(SensitiveBodyPart bodyPart)
			{
				List<string> list = new List<string>();
				if ((Singleton<CurrentTargetChar>.instance.GetCachedComponentInCharacter<IRopaManager>()?.CantidadPiezasCubriendo(bodyPart.GetPart().Parce(), ignorarOcultas: true, list) ?? (-1)) < 0)
				{
					Debug.LogError("CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer Error", m_manager);
				}
				if (list.Count == 0)
				{
					return ClothingItemMap.Type.None;
				}
				return (ClothingItemMap.Type)AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerFirstRootData(list[0]).tipoDePrenda;
			}
		}

		public class Objectives : ISMAJobsObjectives
		{
			private JobsManager m_manager;

			public void Init(JobsManager manager)
			{
				m_manager = manager;
			}

			public ISMAJobObjective CreateObjective(string ID, string description, bool checkAfterCompleted, ObjectiveCheckerHandler checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null)
			{
				return new GameplayObjectives.SingleActionObjective(ID, description, checkAfterCompleted, checkDelegate, checkFrequency == ObjectiveCheckFrequency.eachFrame, (from ob in subObjectives?.Select((ISMAJobObjective sub) => sub as GameplayObjectives.Objective)
					where ob != null
					select ob).ToArray(), tips);
			}

			public ISMAJobObjective CreatePercentageObjective(string ID, string description, bool checkAfterCompleted, ObjectiveCheckerHandler_RecalculateWeight checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null, PercentageObjectiveProgressWeightChandedHandler callback = null)
			{
				GameplayObjectives.PercentageObjective percentageObjective = new GameplayObjectives.PercentageObjective(ID, description, checkAfterCompleted, checkDelegate, checkFrequency == ObjectiveCheckFrequency.eachFrame, (from ob in subObjectives?.Select((ISMAJobObjective sub) => sub as GameplayObjectives.Objective)
					where ob != null
					select ob).ToArray(), tips);
				if (callback != null)
				{
					percentageObjective.progressWeightChanged2 += callback;
				}
				return percentageObjective;
			}

			public ISMAJobObjective CreateFlagsObjective(string ID, string description, bool checkAfterCompleted, IReadOnlyList<string> Flags, ObjectiveCheckerHandler_IsFlagSet checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null, ObjectiveFlagsChandedHandler callback = null)
			{
				GameplayObjectives.FlagsObjective flagsObjective = new GameplayObjectives.FlagsObjective(ID, description, checkAfterCompleted, Flags, checkDelegate, checkFrequency == ObjectiveCheckFrequency.eachFrame, (from ob in subObjectives?.Select((ISMAJobObjective sub) => sub as GameplayObjectives.Objective)
					where ob != null
					select ob).ToArray(), tips);
				if (callback != null)
				{
					flagsObjective.flagsChanged2 += callback;
				}
				return flagsObjective;
			}

			public ISMAJobObjective CreateUniqueActionsCountObjective(string ID, string description, bool checkAfterCompleted, int Capacity, ObjectiveCheckerHandler_GetLastUniqueAction checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null, ObjectiveCountChandedHandler callback = null)
			{
				GameplayObjectives.CountOfUniqueActionObjective countOfUniqueActionObjective = new GameplayObjectives.CountOfUniqueActionObjective(ID, description, checkAfterCompleted, Capacity, checkDelegate, checkFrequency == ObjectiveCheckFrequency.eachFrame, (from ob in subObjectives?.Select((ISMAJobObjective sub) => sub as GameplayObjectives.Objective)
					where ob != null
					select ob).ToArray(), tips);
				if (callback != null)
				{
					countOfUniqueActionObjective.countChanded2 += callback;
				}
				return countOfUniqueActionObjective;
			}

			public ISMAJobObjective CreateCountOfSingleActionObjective(string ID, string description, bool checkAfterCompleted, int Capacity, ObjectiveCheckerHandler_CurrentCount checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, string tips = null, ObjectiveCountChandedHandler callback = null)
			{
				GameplayObjectives.CountOfSingleActionObjective countOfSingleActionObjective = new GameplayObjectives.CountOfSingleActionObjective(ID, description, checkAfterCompleted, Capacity, checkDelegate, checkFrequency == ObjectiveCheckFrequency.eachFrame, (from ob in subObjectives?.Select((ISMAJobObjective sub) => sub as GameplayObjectives.Objective)
					where ob != null
					select ob).ToArray(), tips);
				if (callback != null)
				{
					countOfSingleActionObjective.countChanded2 += callback;
				}
				return countOfSingleActionObjective;
			}

			public void AddObjective(ISMAJobObjective objective, bool required, bool msgOnComplete)
			{
				Singleton<GameplayObjectives>.instance.AddObjetive(objective as GameplayObjectives.Objective, required, msgOnComplete);
			}

			public void RemoveObjective(ISMAJobObjective objective)
			{
				Singleton<GameplayObjectives>.instance.RemoveObjetive(objective as GameplayObjectives.Objective);
			}

			public void AddObjectives(IReadOnlyList<ISMAJobObjective> objective, bool required)
			{
				Singleton<GameplayObjectives>.instance.AddObjetives((from ob in objective?.Select((ISMAJobObjective sub) => sub as GameplayObjectives.Objective)
					where ob != null
					select ob).ToArray(), required);
			}

			public void RefreshUI()
			{
				Singleton<GameplayObjectives>.instance.Refresh();
			}

			public void RemoveObjectives(IReadOnlyList<ISMAJobObjective> objective)
			{
				Singleton<GameplayObjectives>.instance.RemoveObjetives((from ob in objective?.Select((ISMAJobObjective sub) => sub as GameplayObjectives.Objective)
					where ob != null
					select ob).ToArray());
			}

			public bool CheckCompleted()
			{
				return Singleton<GameplayObjectives>.instance.AllRequiredObjectivesCompleted();
			}

			public void Status(out int totalRequiredObjectives, out int completedRequiredObjectives, out int totalOptionalObjectives, out int completedOptionalObjectives)
			{
				Singleton<GameplayObjectives>.instance.Status(out totalRequiredObjectives, out completedRequiredObjectives, out totalOptionalObjectives, out completedOptionalObjectives);
			}

			public void StartSession()
			{
				Singleton<GameplayObjectives>.instance.StartSession();
			}

			public void SessionStatus(out int totalRequiredObjectives, out int completedRequiredObjectives, out int totalOptionalObjectives, out int completedOptionalObjectives)
			{
				Singleton<GameplayObjectives>.instance.SessionStatus(out totalRequiredObjectives, out completedRequiredObjectives, out totalOptionalObjectives, out completedOptionalObjectives);
			}

			public void EndSession()
			{
				Singleton<GameplayObjectives>.instance.EndSession();
			}
		}

		public class JobContextMemory : IContextMemory
		{
			private string m_JobId;

			private ActividadesManager.ContextMemory m_mem;

			public string jobId => m_JobId;

			string IContextMemory.id => m_JobId;

			public JobContextMemory(ActividadesManager.ContextMemory mem, string JobId)
			{
				m_JobId = JobId;
				m_mem = mem;
			}

			public void AddData(string id, string data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public string FindData(string id, string defaultValue)
			{
				return m_mem.FindData(id, defaultValue);
			}

			public void AddData(string id, bool data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public bool FindDataBool(string id, bool defaultValue)
			{
				return m_mem.FindDataBool(id, defaultValue);
			}

			public void AddData(string id, int data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public int FindDataInt(string id, int defaultValue)
			{
				return m_mem.FindDataInt(id, defaultValue);
			}

			public void AddData(int id, int data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public int FindDataInt(int id, int defaultValue)
			{
				return m_mem.FindDataInt(id, defaultValue);
			}

			public bool TryFindDataInt(string id, out int value)
			{
				return m_mem.TryFindDataInt(id, out value);
			}

			public bool TryFindDataInt(int id, out int value)
			{
				return m_mem.TryFindDataInt(id, out value);
			}

			public void AddData(string id, float data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public void AddData(int id, float data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public float FindDataFloat(string id, float defaultValue)
			{
				return m_mem.FindDataFloat(id, defaultValue);
			}

			public float FindDataFloat(int id, float defaultValue)
			{
				return m_mem.FindDataFloat(id, defaultValue);
			}

			public bool TryFindDataFloat(int id, out float value)
			{
				return m_mem.TryFindDataFloat(id, out value);
			}

			public bool TryFindDataFloat(string id, out float value)
			{
				return m_mem.TryFindDataFloat(id, out value);
			}

			public void AddData<T>(string id, List<T> data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public bool TryFindDataArrayEmpty<T>(string id, out List<T> value)
			{
				return m_mem.TryFindDataArrayEmpty<T>(id, out value);
			}

			public bool TryFindDataArrayNull<T>(string id, out List<T> value)
			{
				return m_mem.TryFindDataArrayNull<T>(id, out value);
			}

			public void AddData<T>(string id, T[] data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public bool TryFindDataArrayEmpty<T>(string id, out T[] value)
			{
				return m_mem.TryFindDataArrayEmpty<T>(id, out value);
			}

			public bool TryFindDataArrayNull<T>(string id, out T[] value)
			{
				return m_mem.TryFindDataArrayNull<T>(id, out value);
			}

			public void AddData(string id, Texture2D data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public Texture2D FindDataImage(string id)
			{
				return m_mem.FindDataImage(id);
			}

			public bool TryFindDataImage(string id, ref Texture2D result)
			{
				return m_mem.TryFindDataImage(id, ref result);
			}

			public void AddDataObject<TKey, TValue>(TKey id, TValue data, bool replace = true)
			{
				m_mem.AddDataObject(id, data, replace);
			}

			public bool TryFindDataObject<TKey, TValue>(string id, out TKey key, out TValue value, TKey defaultKey, TValue defaultValue)
			{
				return m_mem.TryFindDataObject(id, out key, out value, defaultKey, defaultValue);
			}

			public void AddDataObject<T>(string id, T data, bool replace = true)
			{
				m_mem.AddDataObject(id, data, replace);
			}

			public bool TryFindDataObject<T>(string id, out T value, T defaultValue)
			{
				return m_mem.TryFindDataObject(id, out value, defaultValue);
			}

			public bool TryFindDataObject<T>(string id, Type type, out T value, T defaultValue) where T : class
			{
				return m_mem.TryFindDataObject(id, type, out value, defaultValue);
			}

			public bool TryFindDataObject(string id, Type type, out object value, object defaultValue)
			{
				return m_mem.TryFindDataObject(id, type, out value, defaultValue);
			}

			public bool RemoveData(string id)
			{
				return m_mem.RemoveData(id);
			}

			public void Clear()
			{
				m_mem.Clear();
			}
		}

		[SerializeField]
		private List<SMAJobMap> m_allGameJobs = new List<SMAJobMap>();

		[NonSerialized]
		private Dictionary<string, SMAJobMap> m_GameJobs;

		[SerializeField]
		private Objectives m_Objectives = new Objectives();

		[SerializeField]
		private Outfits m_Outfits = new Outfits();

		[ConstraintType(typeof(ISMAJob), true)]
		[SerializeField]
		private UnityEngine.Object m_currentJob;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_loadingJob;

		private Dictionary<string, JobContextMemory> m_actividadMem = new Dictionary<string, JobContextMemory>();

		private Dictionary<string, JobContextMemory> m_CharsInActividadMem = new Dictionary<string, JobContextMemory>();

		private JobsUIManager m_JobsUIManager;

		[Header("Testing")]
		[SerializeField]
		private SMAJobMap m_mapToTest;

		[SerializeField]
		private bool m_testMapAtStart;

		[SerializeField]
		private int m_testMapLvl;

		public ISMAJobsUIManager UI => m_JobsUIManager;

		public ISceneInteractions interactions => Singleton<InteraccionesEnScena>.instance;

		public ISMAJobsObjectives objectives => m_Objectives;

		public ISMAJobsOutfits outfits => m_Outfits;

		public bool isloadingJob
		{
			get
			{
				if (!m_loadingJob)
				{
					return Singleton<ActividadesManager>.instance.isloadingActividad;
				}
				return true;
			}
		}

		public SmaLanguage gameLanguage => ModdingParser.GetLanguage();

		public ISMAJob current => currentJob;

		private ISMAJob currentJob
		{
			get
			{
				return m_currentJob as ISMAJob;
			}
			set
			{
				m_currentJob = value as UnityEngine.Object;
			}
		}

		protected override void Awaking()
		{
			base.Awaking();
			m_JobsUIManager = GetComponent<JobsUIManager>();
			if (m_JobsUIManager == null)
			{
				throw new ArgumentNullException("m_JobsUIManager", "m_JobsUIManager null reference.");
			}
			m_Objectives.Init(this);
			m_Outfits.Init(this);
		}

		protected override void InitSyncData(bool esEditorTime)
		{
			m_GameJobs = new Dictionary<string, SMAJobMap>();
			foreach (SMAJobMap allGameJob in m_allGameJobs)
			{
				if (m_GameJobs.ContainsKey(allGameJob.id))
				{
					Debug.LogError("job repetido TODO");
				}
				else
				{
					m_GameJobs.Add(allGameJob.id, allGameJob);
				}
			}
		}

		protected override IEnumerator PreInitData()
		{
			while (!Singleton<ActividadesManager>.IsInScene)
			{
				yield return null;
			}
		}

		protected override void DoAwake()
		{
			base.DoAwake();
		}

		protected override void Initiated()
		{
			base.Initiated();
			if (m_testMapAtStart && (bool)m_mapToTest)
			{
				Aplicar1();
			}
		}

		public IContextMemory GetMemory(ISMAJob job)
		{
			return GetMemory(job.ID);
		}

		public IContextMemory GetMemory(string jobID)
		{
			string key = "root/Activity/" + jobID;
			if (!m_actividadMem.TryGetValue(key, out var value))
			{
				value = new JobContextMemory(Singleton<ActividadesManager>.instance.GetMemory(jobID), jobID);
				m_actividadMem.Add(key, value);
			}
			return value;
		}

		public IContextMemory GetCharacterInMemory(ISMAJob job, SceneCharacter character)
		{
			return GetCharacterInMemory(job.ID, character.ID.ToString());
		}

		public IContextMemory GetCharacterInMemory(string jobID, string characterID)
		{
			string key = $"root/NPC/{characterID}/Activity/{jobID}/";
			if (!m_CharsInActividadMem.TryGetValue(key, out var value))
			{
				value = new JobContextMemory(Singleton<ActividadesManager>.instance.GetCharacterInMemory(jobID, characterID), jobID);
				m_CharsInActividadMem.Add(key, value);
			}
			return value;
		}

		public void UpdateCharacterMemory(SceneCharacter character)
		{
			LoaderDeNpc.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, character.GetComponentEnRoot<ICharacter>());
		}

		public bool TrySaveFemaleCharacterApparenceToMemory(SceneCharacter femaleCharacter)
		{
			return Singleton<ActividadesManager>.instance.TrySaveFemaleCharacterApparenceToMemory(femaleCharacter.ID);
		}

		public void StartJob(string id, int Lvl, Guid male, Guid female, Action<Exception> OnStaredJobRutine = null)
		{
			if (isloadingJob)
			{
				throw new InvalidOperationException();
			}
			if (!AsyncSingleton<JobsGetter>.instance.jobsDisponibles.ContainsKey(id))
			{
				Debug.LogError("job: " + id + " is not in game", this);
				return;
			}
			SMAJobMap jobMap = AsyncSingleton<JobsGetter>.instance.jobsDisponibles[id];
			StartJob(jobMap, Lvl, male, female, OnStaredJobRutine);
		}

		public void EndCurrentJob(Action<Exception> OnEndedJobRutine = null)
		{
			if (isloadingJob)
			{
				throw new InvalidOperationException();
			}
			Action<Exception> action = OnEndedEndJobRutine;
			if (OnEndedJobRutine != null)
			{
				action = (Action<Exception>)Delegate.Combine(action, OnEndedJobRutine);
			}
			StartCoroutine(EndJobRutine(abortando: false, action));
		}

		public void AbortCurrentJob(Action<Exception> OnAbortedJobRutine = null)
		{
			if (isloadingJob)
			{
				throw new InvalidOperationException();
			}
			Action<Exception> action = OnEndedEndJobRutine;
			if (OnAbortedJobRutine != null)
			{
				action = (Action<Exception>)Delegate.Combine(action, OnAbortedJobRutine);
			}
			StartCoroutine(EndJobRutine(abortando: true, action));
		}

		private IEnumerator EndJobRutine(bool abortando, Action<Exception> OnEndedJobRutine)
		{
			CameraFade.FadeOutMain(1f);
			yield return new WaitForSeconds(1.1f);
			ICharacterUnico[] array = Singleton<CharacteresActivos>.instance.characteres.ToArray();
			foreach (ICharacterUnico characterUnico in array)
			{
				if (characterUnico is FemaleChar)
				{
					characterUnico.transform.gameObject.SetActive(value: false);
				}
			}
			yield return null;
			yield return null;
			CameraFade.FadeInMain(1f);
			GlobalUpdater.Corrutina endRutine = (abortando ? Singleton<ActividadesManager>.instance.AbortarCurrentActividad(OnEndedJobRutine) : Singleton<ActividadesManager>.instance.EndCurrentActividad(OnEndedJobRutine));
			while (!endRutine.finalizada)
			{
				yield return null;
			}
			currentJob = null;
			Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
			Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType);
		}

		private void StartJob(SMAJobMap jobMap, int Lvl, Guid male, Guid female, Action<Exception> OnStaredJobRutine = null)
		{
			if (isloadingJob)
			{
				throw new InvalidOperationException();
			}
			Action<JobActivityLoader> onLoaderInstantiated = delegate(JobActivityLoader l)
			{
				l.SetData(jobMap, Lvl, male, female, OnJobInit);
			};
			m_loadingJob = true;
			OnStaredJobRutine = (Action<Exception>)Delegate.Combine(OnStaredJobRutine, new Action<Exception>(OnEndedStartJobRutine));
			Singleton<ActividadesManager>.instance.StartActividad(jobMap.name, onLoaderInstantiated, OnStaredJobRutine);
		}

		private void OnJobInit(ISMAJob mainLogic)
		{
			currentJob = mainLogic;
		}

		private void OnEndedStartJobRutine(Exception error)
		{
			m_loadingJob = false;
		}

		private void OnEndedEndJobRutine(Exception error)
		{
			m_loadingJob = false;
		}

		public float AddExpToMainPlayerInCurrentJob(float levels)
		{
			ISMAJob iSMAJob = current;
			if (iSMAJob == null)
			{
				return 0f;
			}
			IContextMemory characterInMemory = GetCharacterInMemory(iSMAJob, current.mainPlayerCharacter);
			float num = characterInMemory.FindDataFloat("Exp", 0f) + levels;
			characterInMemory.AddData("Exp", num);
			return num;
		}

		public float AddExpToMainNonPlayerInCurrentJob(float levels)
		{
			ISMAJob iSMAJob = current;
			if (iSMAJob == null)
			{
				return 0f;
			}
			IContextMemory characterInMemory = GetCharacterInMemory(iSMAJob, current.mainNonPlayerCharacter);
			float num = characterInMemory.FindDataFloat("Exp", 0f);
			int num2 = Mathf.FloorToInt(num);
			float num3 = num + levels;
			int num4 = Mathf.FloorToInt(num3);
			characterInMemory.AddData("Exp", num3);
			if (num4 > num2)
			{
				string text = Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString();
				MemoriaDeNpc.GetNombres(GlobalSingletonV2<MemoriaJson>.instance, text, out var _, out var _, out var nombreCompleto);
				EmailModelLvlIncreased emailModelLvlIncreased = new EmailModelLvlIncreased();
				emailModelLvlIncreased.jobID = iSMAJob.ID;
				emailModelLvlIncreased.modelID = current.mainNonPlayerCharacter.ID.ToString();
				emailModelLvlIncreased.lvl = num4;
				emailModelLvlIncreased.id = BuffMap.GenerateIdSegundaria(emailModelLvlIncreased.jobID, emailModelLvlIncreased.modelID, "Lvl", num4.ToString(CultureInfo.InvariantCulture));
				emailModelLvlIncreased.nombre = current.mainNonPlayerCharacter.fullName;
				emailModelLvlIncreased.showMessageOnStart = false;
				emailModelLvlIncreased.startDateTime = Singleton<TiempoDeJuego>.instance.tiempoActual;
				emailModelLvlIncreased.endDateTime = Singleton<TiempoDeJuego>.instance.tiempoActual + new TimeSpan(14, 0, 0, 0);
				emailModelLvlIncreased.msg = "Model Lvl Up Notice:".GetLocalizedText() + " " + current.mainNonPlayerCharacter.fullName + " – " + iSMAJob.Name + "\r\n\r\n" + "Dear".GetLocalizedText() + " " + nombreCompleto + ",\r\n\r\n" + "I hope this message finds you well.".GetLocalizedText() + "\r\n\r\n" + "We're pleased to inform you that our model".GetLocalizedText() + ", " + current.mainNonPlayerCharacter.fullName + ",\r\n\r\n" + "has shown remarkable development in her professional performance.".GetLocalizedText() + " \r\n\r\n" + "This improvement positions her for more challenging assignments.".GetLocalizedText() + "\r\n\r\n" + "Best regards,".GetLocalizedText() + "\r\n" + current.mainPlayerCharacter.fullName;
				EmailsInbox.Add(emailModelLvlIncreased, text, this);
			}
			return num3;
		}

		public float AddModelingExpToMainNonPlayer(float levels, out float totalEnMemoria)
		{
			string npcID = current.mainNonPlayerCharacter.ID.ToString();
			float num = MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, npcID, 0f);
			totalEnMemoria = num + levels;
			MemoriaDeSMAModelosFemeninas.SetModelingExp(GlobalSingletonV2<MemoriaJson>.instance, npcID, totalEnMemoria);
			FemaleCharacterModelo componentEnRoot = current.mainNonPlayerCharacter.GetComponentEnRoot<FemaleCharacterModelo>();
			if (componentEnRoot == null)
			{
				return totalEnMemoria;
			}
			return componentEnRoot.GetModelingExp();
		}

		public float AddModelingExpToMainPlayer(float levels)
		{
			string npcID = current.mainPlayerCharacter.ID.ToString();
			float num = MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, npcID, 0f) + levels;
			MemoriaDeSMAModelosFemeninas.SetModelingExp(GlobalSingletonV2<MemoriaJson>.instance, npcID, num);
			return num;
		}

		public float AddModelingExpToHeroPlayer(float levels)
		{
			string npcID = Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString();
			float num = MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, npcID, 0f) + levels;
			MemoriaDeSMAModelosFemeninas.SetModelingExp(GlobalSingletonV2<MemoriaJson>.instance, npcID, num);
			return num;
		}

		public float AddFatigueToCurrentJob(float percentage)
		{
			if (current == null)
			{
				return 0f;
			}
			return MemoriaDeSMAModelosFemeninas.AddJobFatige(current.ID, percentage);
		}

		public float AddFatigueToMainNonPlayerInJob(float percentage)
		{
			if (current == null)
			{
				return 0f;
			}
			return MemoriaDeSMAModelosFemeninas.AddNpcFatigeInJob(current.ID, current.mainNonPlayerCharacter.ID.ToString(), percentage);
		}

		public float AddFatigueToMainNonPlayer(float percentage)
		{
			return MemoriaDeNpc.AddFatigue(GlobalSingletonV2<MemoriaJson>.instance, current.mainNonPlayerCharacter.ID.ToString(), percentage);
		}

		public float GetExpToMainPlayerInCurrentJob()
		{
			ISMAJob iSMAJob = current;
			if (iSMAJob == null)
			{
				return 0f;
			}
			return GetCharacterInMemory(iSMAJob, current.mainPlayerCharacter).FindDataFloat("Exp", 0f);
		}

		public float GetExpToMainNonPlayerInCurrentJob()
		{
			ISMAJob iSMAJob = current;
			if (iSMAJob == null)
			{
				return 0f;
			}
			return GetCharacterInMemory(iSMAJob, current.mainNonPlayerCharacter).FindDataFloat("Exp", 0f);
		}

		public float PayMoneyToManager(float paymnentAmountModifier, float paymnentAmountAddBonus)
		{
			ISMAJob iSMAJob = current;
			if (iSMAJob == null)
			{
				return 0f;
			}
			if (!float.IsFinite(paymnentAmountModifier) || !float.IsFinite(paymnentAmountAddBonus))
			{
				return 0f;
			}
			string npcID = current.mainNonPlayerCharacter.ID.ToString();
			string characterID = Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString();
			float nextJobIncome = MemoriaDeSMAModelosFemeninas.GetNextJobIncome(npcID, iSMAJob.ID, 0f);
			MemoriaDeSMAModelosFemeninas.SetNextJobIncome(npcID, iSMAJob.ID, 0f);
			float num = nextJobIncome * paymnentAmountModifier + paymnentAmountAddBonus;
			CharacterWallet.Change(characterID, "fiat", num, iSMAJob.Name, Singleton<TiempoDeJuego>.instance.now);
			MemoriaDeSMAModelosFemeninas.GetModeSalaryAndCommission(GlobalSingletonV2<MemoriaJson>.instance, npcID, out var _, out var commission);
			float num2 = num * (commission / 100f);
			CharacterWallet.Change(characterID, "fiat", 0f - num2, current.mainNonPlayerCharacter.fullName, Singleton<TiempoDeJuego>.instance.now);
			return num;
		}

		public void DropAllProps(Guid characterID)
		{
			Singleton<ActividadesManager>.instance.DropAllProps(characterID);
		}

		public IEnumerator CheckMainCamera()
		{
			return Singleton<ActividadesManager>.instance.CheckMainCamera();
		}

		public IEnumerator LoadFemaleCharacter(Guid id, Vector3 feetPosition, Vector3 bodyForwardDirection, Action<SceneCharacter> result, Action<SceneCharacter> onLoading = null)
		{
			return Singleton<ActividadesManager>.instance.LoadFemaleCharacter(id, feetPosition, bodyForwardDirection, delegate(Character cr)
			{
				result?.Invoke(cr.GetComponent<SceneCharacter>());
			}, (onLoading != null) ? ((Action<ICharacterIdentificable>)delegate(ICharacterIdentificable cr)
			{
				onLoading?.Invoke(cr.GetComponent<SceneCharacter>());
			}) : null);
		}

		public IEnumerator GenerateMaleCharacter(Vector3 feetPosition, Vector3 bodyForwardDirection, IMaleRandomGeneratorOverrider overrider, Action<SceneCharacter> result, Action<SceneCharacter> beforeAwake, string conjuntoID)
		{
			return Singleton<ActividadesManager>.instance.GenerarMaleCharacter(feetPosition, bodyForwardDirection, overrider, delegate(Character cr)
			{
				result?.Invoke(cr.GetComponent<SceneCharacter>());
			}, delegate(Character cr)
			{
				beforeAwake?.Invoke(cr.GetComponent<SceneCharacter>());
			}, conjuntoID);
		}

		public IEnumerator LoadMaleCharacter(Guid id, Vector3 feetPosition, Vector3 bodyForwardDirection, Action<SceneCharacter> result, Action<SceneCharacter> beforeAwake, IMaleRandomGeneratorOverrider overriderIfGenerated = null)
		{
			return Singleton<ActividadesManager>.instance.LoadMaleCharacter(id, feetPosition, bodyForwardDirection, delegate(Character cr)
			{
				result?.Invoke(cr.GetComponent<SceneCharacter>());
			}, delegate(Character cr)
			{
				beforeAwake?.Invoke(cr.GetComponent<SceneCharacter>());
			}, overriderIfGenerated);
		}

		public void DestroyCharacter(Guid id)
		{
			Singleton<ActividadesManager>.instance.DestroyCharacter(id);
		}

		public void DeleteAndDestroyCharacter(Guid id)
		{
			Singleton<ActividadesManager>.instance.DeleteAndDestroyCharacter(id);
		}

		public void AddAdditinalLogicToScene(Scene scene, float phoneAndCameraScreenEmissionModifier)
		{
			Singleton<ActividadesManager>.instance.AddAdditinalLogicToScene(scene, phoneAndCameraScreenEmissionModifier);
		}

		public void SetMainPlayerCharacterInputsActive(bool value)
		{
			SceneCharacter sceneCharacter = current?.mainPlayerCharacter;
			if (!(sceneCharacter == null))
			{
				PausePlayerInputs componentEnRoot = sceneCharacter.GetComponentEnRoot<PausePlayerInputs>();
				if (!(componentEnRoot == null))
				{
					componentEnRoot.puedeMoverseModificable.ObtenerModificadorNotNull(this).valor.valor = value;
				}
			}
		}

		public void GetPreferredTreatmentForClientsWeights(Guid characterID, out float nonSexual, out float softCore, out float hardcore)
		{
			Singleton<ActividadesManager>.instance.GetPreferredTreatmentForClientsWeights(characterID, out nonSexual, out softCore, out hardcore);
		}

		public void SetOutfit(Guid characterID, ITValleOutfit outfit)
		{
			ConjuntoDeRopa outfit2 = ConjuntoDeRopa.FromOutif(outfit);
			Singleton<ActividadesManager>.instance.SetOutfit(characterID, outfit2);
		}

		public IEnumerator SetOutfitAndWait(Guid characterID, ITValleOutfit outfit)
		{
			ConjuntoDeRopa outfit2 = ConjuntoDeRopa.FromOutif(outfit);
			yield return Singleton<ActividadesManager>.instance.SetOutfitAndWait(characterID, outfit2);
		}

		public float CalculeModelingExp(float maxSessionExpGain, (Guid from, Guid to)? charactersOverrider = null)
		{
			return Singleton<ActividadesManager>.instance.CalculeModelingExp(maxSessionExpGain, charactersOverrider);
		}

		public override SingletonEditorBotones Boton1()
		{
			if (m_mapToTest != null)
			{
				return new SingletonEditorBotones
				{
					text = "Test Job Map",
					editorTimeVisible = false
				};
			}
			return base.Boton1();
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			StartJob(m_mapToTest, m_testMapLvl, Guid.Empty, Guid.Empty);
		}
	}
}
