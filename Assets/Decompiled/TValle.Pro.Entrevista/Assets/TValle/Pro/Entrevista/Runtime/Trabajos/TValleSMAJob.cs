using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.Moddding;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos
{
	public abstract class TValleSMAJob : ActividadScenesLoader, ISMAJob
	{
		[SerializeField]
		[ReadOnlyUI]
		protected bool m_isInit;

		[SerializeField]
		[ReadOnlyUI]
		protected bool m_isAborted;

		[SerializeField]
		[ReadOnlyUI]
		protected Guid m_mainPlayerCharacterID;

		[SerializeField]
		[ReadOnlyUI]
		protected Guid m_mainNonPlayerCharacterID;

		[SerializeField]
		[ReadOnlyUI]
		protected SMAJobMap m_map;

		[SerializeField]
		[ReadOnlyUI]
		private int m_lvl;

		protected ISMAJobsManager m_jobManager;

		private DateTime m_date;

		[SerializeField]
		[ReadOnlyUI]
		private SceneCharacter m_mainPlayerCharacter;

		[SerializeField]
		[ReadOnlyUI]
		private SceneCharacter m_mainNonPlayerCharacter;

		public abstract bool nonPlayerCharacterWillRememberPlayerCharacter { get; }

		public string ID => m_map.id;

		public string Name
		{
			get
			{
				bool isPlural;
				return m_map.GetIngameName(m_jobManager.gameLanguage, out isPlural);
			}
		}

		public bool isInit => m_isInit;

		public bool isAborted
		{
			get
			{
				return m_isAborted;
			}
			set
			{
				m_isAborted = value;
			}
		}

		public DateTime date => m_date;

		public int lvl => m_lvl;

		public SceneCharacter mainPlayerCharacter => m_mainPlayerCharacter;

		public SceneCharacter mainNonPlayerCharacter => m_mainNonPlayerCharacter;

		public abstract bool showModelingExpGainProgress { get; }

		public abstract bool showModelingExpGainProgressOnlyIfGameObjectivesIsShowing { get; }

		public abstract float maxModelingExpGainPerSession { get; }

		public abstract string modelingPracticeGotoID { get; }

		public abstract bool alwaysDoModelingPractice { get; }

		public abstract bool requiresModelingContract { get; }

		public event ISMAJob.CharacterChangedHandler mainPlayerChanged;

		public event ISMAJob.CharacterChangedHandler mainNonPlayerChanged;

		public virtual void Init(ISMAJobsManager jobManager, SMAJobMap map, int Lvl, Guid mainPlayerCharacterID, Guid mainNonPlayerCharacterID, DateTime inGameDate)
		{
			if (map == null)
			{
				throw new ArgumentNullException("map", "map null reference.");
			}
			m_date = inGameDate;
			m_map = map;
			m_lvl = Lvl;
			m_jobManager = jobManager;
			m_mainPlayerCharacterID = mainPlayerCharacterID;
			m_mainNonPlayerCharacterID = mainNonPlayerCharacterID;
			m_isInit = true;
		}

		public IEnumerator Load()
		{
			yield return DoLoad();
		}

		public IEnumerator UnLoad()
		{
			yield return DoUnLoad();
		}

		public abstract IEnumerator DoStart();

		public abstract IEnumerator Introduce();

		public abstract void BeforeAnimationsUpdate();

		public abstract void AfterAnimationsUpdate();

		public abstract void OnNonPlayerMaxEmotionValue(Emotion emotion);

		public abstract bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion);

		public abstract void OnPlayerMaxEmotionValue(Emotion emotion);

		public abstract bool OnPlayerMaxEmotionValueBuffer(Emotion emotion);

		public abstract void BeforePhysicsUpdate();

		public abstract void AfterPhysicsUpdate();

		public abstract void BeforeAIUpdate();

		public abstract void AfterAIUpdate();

		public abstract IEnumerator Conclude();

		public abstract IEnumerator End();

		protected GameplayObjectives.SingleActionObjective CreateObjective((string, bool checkAfteCompleted, ObjectiveCheckerHandler, bool RealTime, IReadOnlyList<GameplayObjectives.Objective>) data)
		{
			InGameObjectiveText objectiveText = m_map.GetObjectiveText(data.Item1, m_jobManager.gameLanguage);
			if (objectiveText == null)
			{
				Debug.LogError("can load objective text: " + data.Item1, this);
				return null;
			}
			return (GameplayObjectives.SingleActionObjective)m_jobManager.objectives.CreateObjective(data.Item1, objectiveText.desc, data.checkAfteCompleted, data.Item3, data.RealTime ? ObjectiveCheckFrequency.eachFrame : ObjectiveCheckFrequency.delayed, data.Item5, objectiveText.tips);
		}

		protected GameplayObjectives.SingleActionObjective[] CreateObjectives(params (string, bool checkAfteCompleted, ObjectiveCheckerHandler, bool RealTime, IReadOnlyList<GameplayObjectives.Objective>)[] data)
		{
			return (from p in data
				select CreateObjective(p) into oj
				where oj != null
				select oj).ToArray();
		}

		protected GameplayObjectives.CountOfSingleActionObjective CreateObjective((string, bool checkAfteCompleted, int, ObjectiveCheckerHandler_CurrentCount, bool RealTime, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler) data)
		{
			InGameObjectiveText objectiveText = m_map.GetObjectiveText(data.Item1, m_jobManager.gameLanguage);
			if (objectiveText == null)
			{
				Debug.LogError("can load objective text: " + data.Item1, this);
				return null;
			}
			return (GameplayObjectives.CountOfSingleActionObjective)m_jobManager.objectives.CreateCountOfSingleActionObjective(data.Item1, objectiveText.desc, data.checkAfteCompleted, data.Item3, data.Item4, data.RealTime ? ObjectiveCheckFrequency.eachFrame : ObjectiveCheckFrequency.delayed, data.Item6, objectiveText.tips, data.Item7);
		}

		protected GameplayObjectives.CountOfSingleActionObjective[] CreateObjectives(params (string, bool checkAfteCompleted, int, ObjectiveCheckerHandler_CurrentCount, bool RealTime, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data)
		{
			return (from p in data
				select CreateObjective(p) into oj
				where oj != null
				select oj).ToArray();
		}

		protected GameplayObjectives.CountOfUniqueActionObjective CreateObjective((string, bool checkAfteCompleted, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool RealTime, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler) data)
		{
			InGameObjectiveText objectiveText = m_map.GetObjectiveText(data.Item1, m_jobManager.gameLanguage);
			if (objectiveText == null)
			{
				Debug.LogError("can load objective text: " + data.Item1, this);
				return null;
			}
			return (GameplayObjectives.CountOfUniqueActionObjective)m_jobManager.objectives.CreateUniqueActionsCountObjective(data.Item1, objectiveText.desc, data.checkAfteCompleted, data.Item3, data.Item4, data.RealTime ? ObjectiveCheckFrequency.eachFrame : ObjectiveCheckFrequency.delayed, data.Item6, objectiveText.tips, data.Item7);
		}

		protected GameplayObjectives.CountOfUniqueActionObjective[] CreateObjectives(params (string, bool checkAfteCompleted, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool RealTime, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data)
		{
			return (from p in data
				select CreateObjective(p) into oj
				where oj != null
				select oj).ToArray();
		}

		protected IEnumerator CheckMainCamera()
		{
			yield return m_jobManager.CheckMainCamera();
		}

		protected IEnumerator GenerarMaleCharacter(Vector3 feetPosition, Vector3 bodyForwardDirection, IMaleRandomGeneratorOverrider overrider, Action<SceneCharacter> result, Action<SceneCharacter> beforeAwake, bool setAsMain, string conjuntoID)
		{
			SceneCharacter loaded = null;
			yield return m_jobManager.GenerateMaleCharacter(feetPosition, bodyForwardDirection, overrider, delegate(SceneCharacter r)
			{
				loaded = r;
			}, beforeAwake, conjuntoID);
			if (setAsMain)
			{
				SceneCharacter oldOne = m_mainPlayerCharacter;
				m_mainPlayerCharacter = loaded;
				m_mainPlayerCharacterID = loaded.ID;
				this.mainPlayerChanged?.Invoke(m_mainPlayerCharacter, oldOne, this);
			}
			result?.Invoke(loaded);
		}

		protected IEnumerator LoadMaleCharacter(Guid id, Vector3 feetPosition, Vector3 bodyForwardDirection, Action<SceneCharacter> result, Action<SceneCharacter> beforeAwake, bool setAsMain, IMaleRandomGeneratorOverrider overriderIfGenerated = null)
		{
			SceneCharacter loaded = null;
			yield return m_jobManager.LoadMaleCharacter(id, feetPosition, bodyForwardDirection, delegate(SceneCharacter r)
			{
				loaded = r;
			}, beforeAwake, overriderIfGenerated);
			if (setAsMain)
			{
				SceneCharacter oldOne = m_mainPlayerCharacter;
				m_mainPlayerCharacter = loaded;
				m_mainPlayerCharacterID = loaded.ID;
				this.mainPlayerChanged?.Invoke(m_mainPlayerCharacter, oldOne, this);
			}
			result?.Invoke(loaded);
		}

		protected IEnumerator LoadFemaleCharacter(Guid id, Vector3 feetPosition, Vector3 bodyForwardDirection, Action<SceneCharacter> result, bool setAsMain, Action<SceneCharacter> onLoading = null)
		{
			SceneCharacter loaded = null;
			yield return m_jobManager.LoadFemaleCharacter(id, feetPosition, bodyForwardDirection, delegate(SceneCharacter r)
			{
				loaded = r;
			}, onLoading);
			if (setAsMain)
			{
				SceneCharacter oldOne = m_mainNonPlayerCharacter;
				m_mainNonPlayerCharacter = loaded;
				m_mainNonPlayerCharacterID = loaded.ID;
				this.mainNonPlayerChanged?.Invoke(m_mainNonPlayerCharacter, oldOne, this);
			}
			result?.Invoke(loaded);
		}

		protected float CalcularFatiga(ICharactersSceneInteractionsArchived archivedInteractions)
		{
			return ActividadesManager.CalculeFatigueGain(archivedInteractions);
		}

		protected float DefaultExpGainCalcule(int LVL, int totalRequiredObjectives, int completedRequiredObjectives, int completedOptionalObjectives, float expModPerOptionalObjective, params int[] sessionPerLvlToLevelUp)
		{
			if (totalRequiredObjectives == 0)
			{
				return 0f;
			}
			float num = sessionPerLvlToLevelUp[LVL];
			float num2 = 1f / num / (float)totalRequiredObjectives;
			float num3 = num2 * (float)completedRequiredObjectives;
			float num4 = num2 * (float)completedOptionalObjectives * expModPerOptionalObjective;
			float num5 = (isAborted ? 0.1f : 1f);
			return (num3 + num4) * num5;
		}

		protected float ModExpGainBySandBagging(int LVL, int currentLvl)
		{
			if (LVL >= currentLvl)
			{
				return 1f;
			}
			return Mathf.Pow(0.1f, currentLvl - LVL);
		}

		protected void SetExpToMainCharacters(float expGain, float modelingExpGain, out float activityExpGain, out float activityExp, out float modelingExpTotal, out float managerExpTotal, float SandBaggingW = 1f)
		{
			int currentLvl = Mathf.FloorToInt(m_jobManager.GetExpToMainNonPlayerInCurrentJob());
			int currentLvl2 = Mathf.FloorToInt(m_jobManager.GetExpToMainPlayerInCurrentJob());
			float b = ModExpGainBySandBagging(lvl, currentLvl);
			float b2 = ModExpGainBySandBagging(lvl, currentLvl2);
			b = Mathf.Lerp(1f, b, SandBaggingW);
			b2 = Mathf.Lerp(1f, b2, SandBaggingW);
			modelingExpTotal = m_jobManager.AddModelingExpToMainNonPlayer(modelingExpGain, out var _);
			m_jobManager.AddModelingExpToMainPlayer(modelingExpGain);
			managerExpTotal = m_jobManager.AddModelingExpToHeroPlayer(modelingExpGain);
			activityExpGain = expGain * b;
			activityExp = m_jobManager.AddExpToMainNonPlayerInCurrentJob(activityExpGain);
			float levels = expGain * b;
			m_jobManager.AddExpToMainPlayerInCurrentJob(levels);
		}

		protected void SetFatigueToMainCharacters(ref float fatigueGain, out float modelFatigue, int lvl, params float[] minFatigueGainPerLvl)
		{
			fatigueGain = Mathf.Max(fatigueGain, minFatigueGainPerLvl[lvl]);
			modelFatigue = m_jobManager.AddFatigueToMainNonPlayer(fatigueGain);
		}

		protected void SetFatigueToJob(float jobFatigueGain, out float jobFatigue)
		{
			jobFatigue = m_jobManager.AddFatigueToCurrentJob(jobFatigueGain);
		}

		protected void SetFatigueToMainNonPlayerInJob(float jobFatigueGain, out float jobFatigue)
		{
			jobFatigue = m_jobManager.AddFatigueToMainNonPlayerInJob(jobFatigueGain);
		}
	}
}
