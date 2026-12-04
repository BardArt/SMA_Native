using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.Tools.Runtime.Moddding;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps
{
	[CreateAssetMenu(fileName = "SMAJobMap", menuName = "TValle/SMA/Modding/Jobs/SMAJobMap")]
	public class SMAJobMap : ModdingMap
	{
		[Serializable]
		public class Level
		{
			[Tooltip("Income Per Session")]
			public float incomePerSession;

			[Tooltip("(Optional)You can get this data in-game with the id.")]
			public SMAJobObjectivesTextForLevelMap objectivesTextMap;

			[Tooltip("(Optional)Clear color to ignore. (0,0,0,0)")]
			public Color customColor = Color.clear;

			[Header("Model Requirements")]
			[Tooltip("Only models that accept modeling can be deployed to this level.")]
			public bool requiresModelingCareer;

			[Tooltip("Only models that accept lingerie modeling can be deployed to this level.")]
			public bool requiresLingerieModeling;

			[Tooltip("Only models that accept erotic modeling can be deployed to this level.")]
			public bool requiresEroticModeling;

			[Tooltip("")]
			public bool requiresNonSexualInterest;

			[Tooltip("")]
			public bool requiresSoftcoreInterest;

			[Tooltip("")]
			public bool requiresHardcoreInterest;

			public string requiresJobId;

			public int requiresJobLvl;

			[Header("Text")]
			[Tooltip("How this level will be described in the game in the UI.")]
			public List<InGameNameDesc> inGameDescription;
		}

		public enum OtherPlayerType
		{
			selfAdmin,
			employer_FromPool,
			client_FromPool,
			stranger_FromPool
		}

		[Header("--- Job Info -----------------------------------------------------------------------")]
		[Header("Scenes")]
		[Space]
		[Tooltip("This scene is always forced to load; the other references to scenes are only loaded on demand.")]
		public AssetReference mainScene;

		[Space]
		[Tooltip("(Optional) These scenes are set as active scenes right after being loaded, meaning that they are used for lighting. (The first field to the left is for a string ID, so you can get the asset reference (second field to the right) in the logic script.)")]
		public AssetReferenceDictionary lightingAndGeometricsScenes = new AssetReferenceDictionary();

		[Space]
		[Tooltip("(Optional) these scenes are simply loaded additively. (The first field to the left is for a string ID, so you can get the asset reference (second field to the right) in the logic script.)")]
		public AssetReferenceDictionary additionalScenes = new AssetReferenceDictionary();

		[Header("Assets")]
		[Space]
		[Tooltip("An image (16:9) of the scenery for this job. (A 100KB image is enough)")]
		public AssetReferenceTexture portrait;

		[Space]
		[Tooltip("The first field to the left is for a string ID, so you can get the asset reference (second field to the right) in the logic script.")]
		public AssetReferenceDictionary extrasResources = new AssetReferenceDictionary();

		[Header("Logic")]
		public OtherPlayerType otherPlayerType;

		public int otherPlayersFromPoolsAmount = -1;

		[Space]
		[Tooltip("(Optional)You can get this data in-game with the id.")]
		public SMAJobObjectivesTextForLevelMap generalObjectivesTextMap;

		[Space]
		[Tooltip("(Index Zero is the initial or default level.) Job-related degrees of difficulty: for instance, a photo shoot may involve models wearing casual clothing, underwear, or nothing at all, for a 3-level total.")]
		public List<Level> levels = new List<Level>();

		[Tooltip("Must implement ISMAJob")]
		[AssemblyQualifiedName(implementingClass = typeof(Component), implementingInterface = typeof(ISMAJob))]
		public string mainLogic;

		[Space]
		[Tooltip("(Optional) Must implement ISMAUnlockableJob")]
		[AssemblyQualifiedName(implementingClass = typeof(Component), implementingInterface = typeof(ISMAUnlockableJob))]
		public string IsUnlockedLogic;

		public bool IsSMAJobMapValid()
		{
			if (!string.IsNullOrWhiteSpace(mainScene?.AssetGUID) && !string.IsNullOrWhiteSpace(portrait?.AssetGUID) && !string.IsNullOrWhiteSpace(mainLogic))
			{
				return otherPlayersFromPoolsAmount != 0;
			}
			return false;
		}

		public InGameNameDesc GetLevelDesc(int level, Language language)
		{
			if (level < levels.Count)
			{
				InGameNameDesc inGameNameDesc = levels[level].inGameDescription.FirstOrDefault((InGameNameDesc d) => d.language == language);
				if (inGameNameDesc != null)
				{
					return inGameNameDesc;
				}
				return levels[level].inGameDescription.FirstOrDefault();
			}
			return null;
		}

		public InGameObjectiveText GetObjectiveText(int level, string objectiveID, Language language)
		{
			if (level < levels.Count)
			{
				Level level2 = levels[level];
				if (level2.objectivesTextMap == null)
				{
					return null;
				}
				SMAJobObjectivesTextForLevelMap.ObjectiveText objectiveText = level2.objectivesTextMap.text.FirstOrDefault((SMAJobObjectivesTextForLevelMap.ObjectiveText ob) => ob.id == objectiveID);
				if (objectiveText == null)
				{
					return null;
				}
				InGameObjectiveText inGameObjectiveText = objectiveText.inGameDescription.FirstOrDefault((InGameObjectiveText tx) => tx.language == language);
				if (inGameObjectiveText != null)
				{
					return inGameObjectiveText;
				}
				return objectiveText.inGameDescription.FirstOrDefault((InGameObjectiveText tx) => tx.language == Language.None);
			}
			return null;
		}

		public InGameObjectiveText GetObjectiveText(string objectiveID, Language language)
		{
			InGameObjectiveText inGameObjectiveText = null;
			if (generalObjectivesTextMap != null)
			{
				SMAJobObjectivesTextForLevelMap.ObjectiveText objectiveText = generalObjectivesTextMap.text.FirstOrDefault((SMAJobObjectivesTextForLevelMap.ObjectiveText ob) => ob.id == objectiveID);
				if (objectiveText != null)
				{
					inGameObjectiveText = objectiveText.inGameDescription.FirstOrDefault((InGameObjectiveText tx) => tx.language == language);
					if (inGameObjectiveText == null)
					{
						inGameObjectiveText = objectiveText.inGameDescription.FirstOrDefault((InGameObjectiveText tx) => tx.language == Language.None);
					}
					if (inGameObjectiveText != null)
					{
						return inGameObjectiveText;
					}
				}
			}
			for (int num = 0; num < levels.Count; num++)
			{
				inGameObjectiveText = GetObjectiveText(num, objectiveID, language);
				if (inGameObjectiveText != null)
				{
					return inGameObjectiveText;
				}
			}
			return null;
		}
	}
}
