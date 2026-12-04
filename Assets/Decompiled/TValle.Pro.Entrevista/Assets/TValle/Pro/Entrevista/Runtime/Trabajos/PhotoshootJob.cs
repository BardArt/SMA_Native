using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.CustomMonoBehaviours.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Trabajos;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.Menus.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.Memory;
using Assets.TValle.Tools.Runtime.Moddding.Clothing.Maps;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.UI;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos
{
	public sealed class PhotoshootJob : TValleSMAJob, ISMAJob
	{
		[SerializeField]
		private List<GameplayObjectives.Objective> m_actividadObjectivesRequired = new List<GameplayObjectives.Objective>();

		[SerializeField]
		private List<GameplayObjectives.Objective> m_actividadObjectivesOptional = new List<GameplayObjectives.Objective>();

		private JobWithEmployerDefaultMenuModel m_mainMenuModel;

		private JobWithEmployerModelGoneDefaultMenuModel m_mainMenuModelGone;

		public override bool requiresModelingContract => true;

		public override bool showModelingExpGainProgress => base.lvl < 3;

		public override bool alwaysDoModelingPractice => base.lvl < 3;

		public override bool showModelingExpGainProgressOnlyIfGameObjectivesIsShowing => true;

		public override float maxModelingExpGainPerSession => 0.333f;

		public override string modelingPracticeGotoID => "Platform_GoTo";

		protected override bool tryToKeepScenesAlive => true;

		protected override SceneLoadOrder initialLoadOrder => SceneLoadOrder.Pre_Main_Lighting_Post;

		protected override float phoneAndCameraScreenEmissionModifier => 1000f;

		public override bool nonPlayerCharacterWillRememberPlayerCharacter => true;

		public override IEnumerator DoStart()
		{
			base.gameObject.AddComponent<CheckRegistroDeFuncionesDeAI>();
			base.gameObject.AddComponent<CheckRegistroDeFuncionesDeTrabajosDeModelaje>();
			GoToScenaManager.GoTo podioGOTO = Singleton<GoToScenaManager>.instance.Obtener(modelingPracticeGotoID);
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener("Camera_GoTo");
			Action<SceneCharacter> beforeAwake = delegate(SceneCharacter sc)
			{
				CharacterWallet componentEnRoot = sc.GetComponentEnRoot<CharacterWallet>();
				if (componentEnRoot != null)
				{
					componentEnRoot.msgChanges = false;
				}
			};
			IContextMemory jobMem = AsyncSingleton<JobsManager>.instance.GetMemory(this);
			m_mainPlayerCharacterID = MemoriaDeSMAJobs.GetEmpleadorID(jobMem);
			bool requiereGuardarEmpleador = m_mainPlayerCharacterID == Guid.Empty;
			yield return LoadMaleCharacter(overriderIfGenerated: new LoaderDeNpcMasculinos.RandomGeneratorOverrider
			{
				dickSize = Mathf.Lerp(0.666f, 1f, UnityEngine.Random.value),
				dickGirth = Mathf.Lerp(0.25f, 1f, UnityEngine.Random.value),
				eyacTimes = Mathf.Lerp(0.5f, 1f, UnityEngine.Random.value),
				eyacAmount = Mathf.Lerp(0.5f, 1f, UnityEngine.Random.value)
			}, id: m_mainPlayerCharacterID, feetPosition: goTo.transform.position, bodyForwardDirection: goTo.transform.forward, result: null, beforeAwake: beforeAwake, setAsMain: true);
			if (requiereGuardarEmpleador)
			{
				MemoriaDeSMAJobs.AddOrReplaceEmpleadorID(jobMem, m_mainPlayerCharacterID);
			}
			yield return LoadFemaleCharacter(m_mainNonPlayerCharacterID, podioGOTO.transform.position, podioGOTO.transform.forward, null, setAsMain: true);
			yield return null;
			Singleton<ActividadesManager>.instance.AddExtraComponentsAndConfigToCharacters();
			AsyncSingleton<RadialMenusForActivities>.instance.AddRadialMenus(m_jobManager.current.mainNonPlayerCharacter.GetComponent<Character>(), "GOTOS", "EXPRESSIONS", "MAKEOVER", "OUTFIT", "POSES", "SERVICING");
			m_jobManager.UI.showMenuKeyReleased += UI_showMenuKeyReleased;
		}

		public override IEnumerator Introduce()
		{
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: false);
			m_actividadObjectivesRequired.Clear();
			m_actividadObjectivesOptional.Clear();
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			JobsManager instance = AsyncSingleton<JobsManager>.instance;
			ICharactersSceneInteractionsArchived m_archivedInteractions = m_jobManager.interactions.GetMainAndSecondaryArchivedInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractions m_currentInteractions = m_jobManager.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainPlayerCharacter, instance.current.mainNonPlayerCharacter);
			ICharactersSceneInteractions m_currentInteractionsInverted = m_jobManager.interactions.GetTakingPlaceInteractionsNotNull(instance.current.mainNonPlayerCharacter, instance.current.mainPlayerCharacter);
			(string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction)[] enumerable = new(string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction)[3]
			{
				("tvalle.modelingjob.breastPosePic", UnityEngine.Random.Range(1, 1), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = Mathf.Max(m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.askToPose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.forcePose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.nipples, InterationReceivedType.askToPose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.nipples, InterationReceivedType.forcePose, Emotion.All, reachedMaxValue: false));
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.assPosePic", UnityEngine.Random.Range(1, 3), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = Mathf.Max(m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.askToPose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.forcePose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.askToPose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.forcePose, Emotion.All, reachedMaxValue: false));
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.crotchPosePic", UnityEngine.Random.Range(1, 3), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = Mathf.Max(m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.crotch, InterationReceivedType.askToPose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.crotch, InterationReceivedType.forcePose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.vag, InterationReceivedType.askToPose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.vag, InterationReceivedType.forcePose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.askToPose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.forcePose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.askToPose, Emotion.All, reachedMaxValue: false), m_archivedInteractions.PeekEndFrame(TriggeringBodyPart.All, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.forcePose, Emotion.All, reachedMaxValue: false));
					return (num == 0) ? null : num.ToString();
				})
			};
			(string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction)[] array = new(string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction)[6]
			{
				("tvalle.modelingjob.facePic", UnityEngine.Random.Range(1, 10), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = Mathf.Max(m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.eyes, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false), m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.nose, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false), m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.lips, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false), m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.jaw, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false), m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.cheeks, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false), m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.forehead, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false), m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.head, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false));
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.handsPic", UnityEngine.Random.Range(1, 2), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.hands, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false);
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.breastPic", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false);
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.crotchPic", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false);
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.assPic", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false);
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.feetPic", UnityEngine.Random.Range(1, 2), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.feet, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false);
					return (num == 0) ? null : num.ToString();
				})
			};
			(string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction)[] enumerable2 = new(string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction)[3]
			{
				("tvalle.modelingjob.breastPicWearing", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.nipples, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_jobManager.outfits.CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer(SensitiveBodyPart.breasts);
					if (num > 1)
					{
						return (string)null;
					}
					if (num == 1)
					{
						ClothingItemMap.Type firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer = m_jobManager.outfits.GetFirstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer(SensitiveBodyPart.breasts);
						if (firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.lowerBodyUnderwear && firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.upperBodyUnderwear && firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.swimsuit)
						{
							return (string)null;
						}
					}
					return Mathf.Max(m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false), m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.nipples, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false)).ToString();
				}),
				("tvalle.modelingjob.crotchPicWearing", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_jobManager.outfits.CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer(SensitiveBodyPart.clitorisOrPenis);
					if (num > 1)
					{
						return (string)null;
					}
					if (num == 1)
					{
						ClothingItemMap.Type firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer = m_jobManager.outfits.GetFirstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer(SensitiveBodyPart.clitorisOrPenis);
						if (firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.lowerBodyUnderwear && firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.upperBodyUnderwear && firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.swimsuit)
						{
							return (string)null;
						}
					}
					return m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false).ToString();
				}),
				("tvalle.modelingjob.assPicWearing", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_jobManager.outfits.CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer(SensitiveBodyPart.buttocks);
					if (num > 1)
					{
						return (string)null;
					}
					if (num == 1)
					{
						ClothingItemMap.Type firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer = m_jobManager.outfits.GetFirstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer(SensitiveBodyPart.buttocks);
						if (firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.lowerBodyUnderwear && firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.upperBodyUnderwear && firstOrDefaultClothingPiecesCoveringTypeOfMainNonPlayer != ClothingItemMap.Type.swimsuit)
						{
							return (string)null;
						}
					}
					return m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false).ToString();
				})
			};
			(string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction)[] enumerable3 = new(string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction)[4]
			{
				("tvalle.modelingjob.breastPicNude", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false))
					{
						return (string)null;
					}
					return (m_jobManager.outfits.CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer(SensitiveBodyPart.breasts) > 0) ? null : m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false).ToString();
				}),
				("tvalle.modelingjob.crotchPicNude", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false))
					{
						return (string)null;
					}
					return (m_jobManager.outfits.CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer(SensitiveBodyPart.clitorisOrPenis) > 0) ? null : m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false).ToString();
				}),
				("tvalle.modelingjob.assPicNude", UnityEngine.Random.Range(1, 5), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false))
					{
						return (string)null;
					}
					return (m_jobManager.outfits.CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer(SensitiveBodyPart.buttocks) > 0) ? null : m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false).ToString();
				}),
				("tvalle.modelingjob.feetPicNude", UnityEngine.Random.Range(1, 2), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.feet, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false))
					{
						return (string)null;
					}
					return (m_jobManager.outfits.CountOfClothingPiecesCoveringBodyPartOfMainNonPlayer(SensitiveBodyPart.feet) > 0) ? null : m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.feet, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false).ToString();
				})
			};
			(string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction)[] enumerable4 = new(string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction)[3]
			{
				("tvalle.modelingjob.nipplesPic", UnityEngine.Random.Range(1, 2), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.nipples, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false);
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.assholePic", UnityEngine.Random.Range(1, 2), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false);
					return (num == 0) ? null : num.ToString();
				}),
				("tvalle.modelingjob.pussyPic", UnityEngine.Random.Range(1, 2), true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return (string)null;
					}
					int num = Mathf.Max(m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.vag, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false), m_currentInteractions.PeekStartFrame(TriggeringBodyPart.All, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.photoshoot, Emotion.pleasure, reachedMaxValue: false));
					return (num == 0) ? null : num.ToString();
				})
			};
			(string, bool RealTime, ObjectiveCheckerHandler)[] enumerable5 = new(string, bool, ObjectiveCheckerHandler)[3]
			{
				("tvalle.modelingjob.tittsHumpPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.nipples, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.chest, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return (m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.breasts, InterationReceivedType.poke, Emotion.All, reachedMaxValue: false) || m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.nipples, InterationReceivedType.poke, Emotion.All, reachedMaxValue: false)) ? true : false;
				}),
				("tvalle.modelingjob.assHumpPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.back, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.crotch, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.belly, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.legs, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.hips, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.perineum, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return (m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.buttocks, InterationReceivedType.poke, Emotion.All, reachedMaxValue: false) || m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.anus, InterationReceivedType.poke, Emotion.All, reachedMaxValue: false)) ? true : false;
				}),
				("tvalle.modelingjob.crotchHumpPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.crotch, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.belly, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.legs, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.hips, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.back, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.perineum, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return (m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.crotch, InterationReceivedType.poke, Emotion.All, reachedMaxValue: false) || m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.poke, Emotion.All, reachedMaxValue: false) || m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.poke, Emotion.All, reachedMaxValue: false)) ? true : false;
				})
			};
			(string, bool RealTime, ObjectiveCheckerHandler)[] array2 = new(string, bool, ObjectiveCheckerHandler)[3]
			{
				("tvalle.modelingjob.oralSexPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.eyes, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.nose, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.lips, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.jaw, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.cheeks, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.forehead, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.head, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.throat, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false) ? true : false;
				}),
				("tvalle.modelingjob.vagSexPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.back, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.crotch, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.belly, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.legs, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.hips, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.perineum, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.vag, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false) ? true : false;
				}),
				("tvalle.modelingjob.analSexPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.back, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.crotch, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.belly, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.legs, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.hips, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.perineum, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.anus, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false) ? true : false;
				})
			};
			(string, bool RealTime, ObjectiveCheckerHandler)[] array3 = new(string, bool, ObjectiveCheckerHandler)[4]
			{
				("tvalle.modelingjob.bodySemenPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) ? true : false;
				}),
				("tvalle.modelingjob.tittsSemenPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.breasts, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.nipples, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.chest, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return (m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.breasts, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) || m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.nipples, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false)) ? true : false;
				}),
				("tvalle.modelingjob.assSemenPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.buttocks, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.back, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.crotch, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.vaginalLipsOrBalls, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.belly, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.legs, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.hips, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.perineum, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return (m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.buttocks, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) || m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.anus, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false)) ? true : false;
				}),
				("tvalle.modelingjob.faceSemenPic", true, delegate
				{
					if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.eyes, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.nose, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.lips, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.jaw, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.cheeks, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.forehead, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false) && !m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.head, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
					{
						return false;
					}
					return (m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.eyes, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) || m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.nose, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) || m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.lips, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) || m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.jaw, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) || m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.cheeks, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) || m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.forehead, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) || m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.head, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false)) ? true : false;
				})
			};
			(string, bool RealTime, ObjectiveCheckerHandler)[] enumerable6 = new(string, bool, ObjectiveCheckerHandler)[2]
			{
				("tvalle.modelingjob.oralSex_Serv", false, () => m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.throat, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false) ? true : false),
				("tvalle.modelingjob.handJob_Serv", false, () => m_currentInteractionsInverted.PeekIsValid(TriggeringBodyPart.hand, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.handJob, Emotion.All, reachedMaxValue: false) ? true : false)
			};
			(string, bool RealTime, ObjectiveCheckerHandler)[] enumerable7 = new(string, bool, ObjectiveCheckerHandler)[1] { ("tvalle.modelingjob.bodySemen_Serv", false, () => m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false) ? true : false) };
			(string, bool RealTime, ObjectiveCheckerHandler)[] array4 = new(string, bool, ObjectiveCheckerHandler)[2]
			{
				("tvalle.modelingjob.HardcoreSex", false, () => m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.vag, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false) ? true : false),
				("tvalle.modelingjob.HardcoreAnalSex", false, () => m_currentInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.anus, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false) ? true : false)
			};
			(string, bool RealTime, ObjectiveCheckerHandler)[] array5 = new(string, bool, ObjectiveCheckerHandler)[2]
			{
				("tvalle.modelingjob.CreamVag", false, () => m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.vag, InterationReceivedType.pouringIn, Emotion.All, reachedMaxValue: false) ? true : false),
				("tvalle.modelingjob.CreamAnal", false, () => m_archivedInteractions.PeekIsValid(TriggeringBodyPart.semen, SensitiveBodyPart.anus, InterationReceivedType.pouringIn, Emotion.All, reachedMaxValue: false) ? true : false)
			};
			(string, bool RealTime, ObjectiveCheckerHandler)[] array6 = new(string, bool, ObjectiveCheckerHandler)[2]
			{
				("tvalle.modelingjob.FemOrgasm", false, () => m_archivedInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.pleasure, reachedMaxValue: true)),
				("tvalle.modelingjob.SimultaneoOrgasm", false, delegate
				{
					m_archivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.pleasure, reachedMaxValue: true, out var interaction);
					if (!interaction.isValid)
					{
						return false;
					}
					m_archivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.All, reachedMaxValue: false, out var interaction2);
					if (!interaction2.isValid)
					{
						return false;
					}
					return !(Mathf.Abs(interaction.endTime - interaction2.endTime) > 3f);
				})
			};
			if (base.lvl < 3)
			{
				(string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data = (from par in enumerable.RandomTake(1)
					select ((string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler))(par.Item1, false, par.Item2, par.Item4, par.RealTime, null, null)).ToArray();
				GameplayObjectives.CountOfUniqueActionObjective[] collection = CreateObjectives(data);
				m_actividadObjectivesRequired.AddRange(collection);
			}
			bool instanciarLube = false;
			bool activarSofa = false;
			switch (base.lvl)
			{
			case 0:
			{
				(string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data11 = (from par in array.RandomTake(3)
					select ((string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler))(par.Item1, false, par.Item2, par.Item4, par.RealTime, null, null)).ToArray();
				GameplayObjectives.CountOfUniqueActionObjective[] collection19 = CreateObjectives(data11);
				m_actividadObjectivesRequired.AddRange(collection19);
				(string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data12 = (from par in enumerable4.RandomTake(1)
					select ((string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler))(par.Item1, false, par.Item2, par.Item4, par.RealTime, null, null)).ToArray();
				GameplayObjectives.CountOfUniqueActionObjective[] collection20 = CreateObjectives(data12);
				m_actividadObjectivesOptional.AddRange(collection20);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data13 = (from par in enumerable5.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection21 = CreateObjectives(data13);
				m_actividadObjectivesOptional.AddRange(collection21);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data14 = (from par in array2.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection22 = CreateObjectives(data14);
				m_actividadObjectivesOptional.AddRange(collection22);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data15 = (from par in array3.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection23 = CreateObjectives(data15);
				m_actividadObjectivesOptional.AddRange(collection23);
				break;
			}
			case 1:
			{
				(string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data16 = new(string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction)[1] { array[0] }.Select(((string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction) par) => ((string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler))(par.Item1, false, par.Item2, par.Item4, par.RealTime, null, null)).ToArray();
				GameplayObjectives.CountOfUniqueActionObjective[] collection24 = CreateObjectives(data16);
				m_actividadObjectivesRequired.AddRange(collection24);
				(string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data17 = (from par in enumerable2.RandomTake(3)
					select ((string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler))(par.Item1, false, par.Item2, par.Item4, par.RealTime, null, null)).ToArray();
				GameplayObjectives.CountOfUniqueActionObjective[] collection25 = CreateObjectives(data17);
				m_actividadObjectivesRequired.AddRange(collection25);
				(string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data18 = (from par in enumerable4.RandomTake(1)
					select ((string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler))(par.Item1, false, par.Item2, par.Item4, par.RealTime, null, null)).ToArray();
				GameplayObjectives.CountOfUniqueActionObjective[] collection26 = CreateObjectives(data18);
				m_actividadObjectivesOptional.AddRange(collection26);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data19 = (from par in enumerable5.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection27 = CreateObjectives(data19);
				m_actividadObjectivesOptional.AddRange(collection27);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data20 = (from par in array2.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection28 = CreateObjectives(data20);
				m_actividadObjectivesOptional.AddRange(collection28);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data21 = (from par in array3.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection29 = CreateObjectives(data21);
				m_actividadObjectivesOptional.AddRange(collection29);
				break;
			}
			case 2:
			{
				(string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data6 = new(string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction)[1] { array[0] }.Select(((string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction) par) => ((string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler))(par.Item1, false, par.Item2, par.Item4, par.RealTime, null, null)).ToArray();
				GameplayObjectives.CountOfUniqueActionObjective[] collection14 = CreateObjectives(data6);
				m_actividadObjectivesRequired.AddRange(collection14);
				(string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler)[] data7 = (from par in enumerable3.RandomTake(3)
					select ((string, bool, int, ObjectiveCheckerHandler_GetLastUniqueAction, bool, IReadOnlyList<GameplayObjectives.Objective>, ObjectiveCountChandedHandler))(par.Item1, false, par.Item2, par.Item4, par.RealTime, null, null)).ToArray();
				GameplayObjectives.CountOfUniqueActionObjective[] collection15 = CreateObjectives(data7);
				m_actividadObjectivesRequired.AddRange(collection15);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data8 = (from par in enumerable5.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection16 = CreateObjectives(data8);
				m_actividadObjectivesOptional.AddRange(collection16);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data9 = (from par in array2.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection17 = CreateObjectives(data9);
				m_actividadObjectivesOptional.AddRange(collection17);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data10 = (from par in array3.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection18 = CreateObjectives(data10);
				m_actividadObjectivesOptional.AddRange(collection18);
				break;
			}
			case 3:
			{
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data2 = (from par in enumerable6.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection10 = CreateObjectives(data2);
				m_actividadObjectivesRequired.AddRange(collection10);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data3 = (from par in enumerable7.RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection11 = CreateObjectives(data3);
				m_actividadObjectivesRequired.AddRange(collection11);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data4 = (from par in array3.Where(((string, bool RealTime, ObjectiveCheckerHandler) par) => par.Item1 != "tvalle.modelingjob.bodySemenPic").RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection12 = CreateObjectives(data4);
				m_actividadObjectivesOptional.AddRange(collection12);
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>)[] data5 = (from par in array2.Where(((string, bool RealTime, ObjectiveCheckerHandler) par) => par.Item1 != "tvalle.modelingjob.oralSexPic").RandomTake(1)
					select ((string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>))(par.Item1, false, par.Item3, par.RealTime, null)).ToArray();
				GameplayObjectives.SingleActionObjective[] collection13 = CreateObjectives(data5);
				m_actividadObjectivesOptional.AddRange(collection13);
				break;
			}
			case 4:
			{
				activarSofa = true;
				instanciarLube = true;
				(string, bool, ObjectiveCheckerHandler) tuple9 = array4[0];
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>) tuple10 = (tuple9.Item1, false, tuple9.Item3, tuple9.Item2, null);
				GameplayObjectives.SingleActionObjective[] collection6 = CreateObjectives(tuple10);
				m_actividadObjectivesRequired.AddRange(collection6);
				(string, bool, ObjectiveCheckerHandler) tuple11 = array5[0];
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>) tuple12 = (tuple11.Item1, false, tuple11.Item3, tuple11.Item2, null);
				GameplayObjectives.SingleActionObjective[] collection7 = CreateObjectives(tuple12);
				m_actividadObjectivesOptional.AddRange(collection7);
				(string, bool, ObjectiveCheckerHandler) tuple13 = array6[0];
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>) tuple14 = (tuple13.Item1, false, tuple13.Item3, tuple13.Item2, null);
				GameplayObjectives.SingleActionObjective[] collection8 = CreateObjectives(tuple14);
				m_actividadObjectivesOptional.AddRange(collection8);
				(string, bool, ObjectiveCheckerHandler) tuple15 = array6[1];
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>) tuple16 = (tuple15.Item1, false, tuple15.Item3, tuple15.Item2, null);
				GameplayObjectives.SingleActionObjective[] collection9 = CreateObjectives(tuple16);
				m_actividadObjectivesOptional.AddRange(collection9);
				break;
			}
			case 5:
			{
				activarSofa = true;
				instanciarLube = true;
				(string, bool, ObjectiveCheckerHandler) tuple = array4[1];
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>) tuple2 = (tuple.Item1, false, tuple.Item3, tuple.Item2, null);
				GameplayObjectives.SingleActionObjective[] collection2 = CreateObjectives(tuple2);
				m_actividadObjectivesRequired.AddRange(collection2);
				(string, bool, ObjectiveCheckerHandler) tuple3 = array5[1];
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>) tuple4 = (tuple3.Item1, false, tuple3.Item3, tuple3.Item2, null);
				GameplayObjectives.SingleActionObjective[] collection3 = CreateObjectives(tuple4);
				m_actividadObjectivesOptional.AddRange(collection3);
				(string, bool, ObjectiveCheckerHandler) tuple5 = array6[0];
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>) tuple6 = (tuple5.Item1, false, tuple5.Item3, tuple5.Item2, null);
				GameplayObjectives.SingleActionObjective[] collection4 = CreateObjectives(tuple6);
				m_actividadObjectivesOptional.AddRange(collection4);
				(string, bool, ObjectiveCheckerHandler) tuple7 = array6[1];
				(string, bool, ObjectiveCheckerHandler, bool, IReadOnlyList<GameplayObjectives.Objective>) tuple8 = (tuple7.Item1, false, tuple7.Item3, tuple7.Item2, null);
				GameplayObjectives.SingleActionObjective[] collection5 = CreateObjectives(tuple8);
				m_actividadObjectivesOptional.AddRange(collection5);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(base.lvl.ToString());
			}
			m_jobManager.objectives.AddObjectives(m_actividadObjectivesRequired, required: true);
			m_jobManager.objectives.AddObjectives(m_actividadObjectivesOptional, required: false);
			if (instanciarLube)
			{
				yield return InstanciarLube();
			}
			if (activarSofa)
			{
				InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.Photo.Sofa").SetActive(value: true);
				yield return null;
			}
			yield return GenerarBuffDeConsentPorContrato(base.lvl);
			if (instanciarLube)
			{
				BoneStretchedChain boneStretchedChain = base.lvl switch
				{
					4 => base.mainNonPlayerCharacter.GetComponentInChildren<VagHole>(), 
					5 => base.mainNonPlayerCharacter.GetComponentInChildren<AnusHole>(), 
					_ => throw new ArgumentOutOfRangeException(base.lvl.ToString()), 
				};
				if (!boneStretchedChain.TryGetComponent<ISemenAcumulable>(out var component))
				{
					Debug.LogError("hole: " + boneStretchedChain.name + " no puede acumular semen", this);
				}
				else
				{
					component.Acumular(null, TipoDeSemen.lubricante, 100, 1f, Vector3.zero);
				}
			}
			string welcomeConversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("photoshoot.welcome");
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, welcomeConversation))
			{
				yield return null;
			}
			IAnimatorCharacter componentEnRoot = m_jobManager.current.mainNonPlayerCharacter.GetComponentEnRoot<IAnimatorCharacter>();
			Singleton<CurrentMainChar>.instance.camara.Ver(componentEnRoot.bones.head.posicionFinal);
			m_jobManager.current.mainPlayerCharacter.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
			actividadesManager.SetUIInputsActive(active: true);
			while (DialogueManager.IsConversationActive)
			{
				yield return null;
			}
			if (base.lvl < 3)
			{
				StartAutoPosing();
			}
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: true);
			void StartAutoPosing()
			{
				IFemaleCharacterPracticanteDeModelaje componentEnRoot2 = actividadesManager.current.mainNonPlayerCharacter.GetComponentEnRoot<IFemaleCharacterPracticanteDeModelaje>();
				MemoriaDeCharacterGeneralTemporal componentEnRoot3 = actividadesManager.current.mainNonPlayerCharacter.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
				componentEnRoot2.Comenzar();
				MemoriaDeCharacterBase.RegistrarDeep(componentEnRoot3, null, "PracticeStared", data: true);
			}
		}

		private IEnumerator InstanciarLube()
		{
			List<string> aInstanciarEnMesitaDeHerramientas = new List<string> { "Tvalle.Photo.Lube", "Tvalle.Photo.Lube", "Tvalle.Photo.Lube" };
			MesitaParaHerramientasConSlots mesita = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject("Tvalle.PhotoShoot.Mesita").GetComponent<MesitaParaHerramientasConSlots>();
			mesita.gameObject.SetActive(value: true);
			yield return null;
			for (int i = 0; i < aInstanciarEnMesitaDeHerramientas.Count; i++)
			{
				string id = aInstanciarEnMesitaDeHerramientas[i];
				GameObject original = InstantiatedSingleton<ColleccionDeObjetosSP>.instance.GetObject(id);
				int nextSlotIndex = mesita.GetNextSlotIndex();
				Transform slot = mesita.GetSlot(nextSlotIndex);
				GameObject instance = UnityEngine.Object.Instantiate(original, slot.position, slot.rotation);
				mesita.SetSlot(nextSlotIndex, instance);
				yield return null;
				SceneManager.MoveGameObjectToScene(instance, base.gameObject.scene);
				yield return null;
				instance.GetComponentNotNull<HerramientasVuelveASuSlot>().SetSlot(slot);
				yield return null;
			}
		}

		private IEnumerator GenerarBuffDeConsentPorContrato(int lvl)
		{
			BuffDeCharacter componentEnRoot = base.mainNonPlayerCharacter.GetComponentEnRoot<BuffDeCharacter>();
			if (componentEnRoot == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityByJobContract", string.Empty);
			componentEnRoot.eventos.Remove(eventoID);
			BuffMap map = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.FavorabilityByJobContract");
			if (map == null)
			{
				Debug.LogException(new ArgumentNullException("map", "map null reference."));
			}
			Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnMinFavorabilityValueArg>(efecto.argumentoID, out var instance))
			{
				Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
			switch (lvl)
			{
			case 0:
				instance.data = new BuffOnMinFavorabilityValueArg.Data[3]
				{
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.visual,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.propSexToy,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where !p.EsMuyPrivadaSocialmenteVisual()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.guiandoBone,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsSkeleto()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.peticionEjecucionDePose,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
					}
				};
				instance.dataExcluir = new BuffOnMinFavorabilityValueArg.ExclusionData[7]
				{
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.01f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.manos,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.02f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.dedo,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.03f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.pene,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.04f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.semen,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.05f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.dedo,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.06f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.pene,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.07f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.propSexToy,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					}
				};
				break;
			case 1:
				instance.data = new BuffOnMinFavorabilityValueArg.Data[4]
				{
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.visual,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.propSexToy,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where !p.EsMuyPrivadaSocialmenteVisual()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.guiandoBone,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsSkeleto()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.peticionEjecucionDePose,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.peticionDesvestidura,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where !p.EsMuyPrivadaSocialmenteVisual()
							select p).ToArray()
					}
				};
				instance.dataExcluir = new BuffOnMinFavorabilityValueArg.ExclusionData[7]
				{
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.01f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.manos,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.02f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.dedo,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.03f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.pene,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.04f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.semen,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.05f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.dedo,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.06f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.pene,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.07f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.propSexToy,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					}
				};
				break;
			case 2:
				instance.data = new BuffOnMinFavorabilityValueArg.Data[7]
				{
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.visual,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.propSexToy,
						estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.guiandoBone,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsSkeleto()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.peticionEjecucionDePose,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.peticionDesvestidura,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.peticionDesvestidura,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.manos,
						estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.desvestidura,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.boca,
						estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
					},
					new BuffOnMinFavorabilityValueArg.Data
					{
						tipo = TipoDeEstimulo.desvestidura,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.manos,
						estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
					}
				};
				instance.dataExcluir = new BuffOnMinFavorabilityValueArg.ExclusionData[7]
				{
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.01f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.manos,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.02f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.dedo,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.03f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.pene,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.04f,
						tipo = TipoDeEstimulo.tactil,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.semen,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsPrivadaSocialmenteTactil() || p.EsSemiPrivadaSocialmenteTactil()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.05f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.dedo,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.06f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.pene,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					},
					new BuffOnMinFavorabilityValueArg.ExclusionData
					{
						weight = 1.07f,
						tipo = TipoDeEstimulo.coital,
						direccion = DireccionDeEstimulo.recibida,
						estiulante = ParteQuePuedeEstimular.propSexToy,
						estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
							where p.EsHole()
							select p).ToArray()
					}
				};
				break;
			case 3:
			{
				List<GenericDataOfInteractionArg> list2 = new List<GenericDataOfInteractionArg>();
				List<GenericDataExclusiveOfInteractionArg> list3 = new List<GenericDataExclusiveOfInteractionArg>();
				list2.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.visual,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.propSexToy,
					estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
				});
				list2.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.guiandoBone,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.boca,
					estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
						where p.EsSkeleto()
						select p).ToArray()
				});
				list2.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.peticionEjecucionDePose,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.boca,
					estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
				});
				FillInclusiveDataTratoEspecialOverrall(list2);
				FillExclusionesDataTratoEspecialMassage(list3);
				instance.InyectData(list2);
				instance.InyectExclusiveData(list3);
				Deseos componentEnRoot3 = base.mainNonPlayerCharacter.GetComponentEnRoot<Deseos>();
				float num2 = -100f - componentEnRoot3.thresholdsNegativo.labios.deseoParaRechazarSex;
				num2 *= -1f;
				num2 *= 1.1f;
				componentEnRoot3.AumentarDeseoLabios(num2, modificar: false, 1f);
				break;
			}
			case 4:
			{
				List<GenericDataOfInteractionArg> list4 = new List<GenericDataOfInteractionArg>();
				List<GenericDataExclusiveOfInteractionArg> list5 = new List<GenericDataExclusiveOfInteractionArg>();
				list4.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.visual,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.propSexToy,
					estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
				});
				list4.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.guiandoBone,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.boca,
					estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
						where p.EsSkeleto()
						select p).ToArray()
				});
				list4.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.peticionEjecucionDePose,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.boca,
					estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
				});
				FillInclusiveDataHardCore_Vag(list4);
				FillExclusionesDataHardCore_Vag(list5);
				instance.InyectData(list4);
				instance.InyectExclusiveData(list5);
				Deseos componentEnRoot4 = base.mainNonPlayerCharacter.GetComponentEnRoot<Deseos>();
				float num3 = -100f - componentEnRoot4.thresholdsNegativo.entrepierna.deseoParaRechazarSex;
				num3 *= -1f;
				num3 *= 1.1f;
				componentEnRoot4.AumentarDeseoEntrepierna(num3, modificar: false, 1f);
				break;
			}
			case 5:
			{
				List<GenericDataOfInteractionArg> list = new List<GenericDataOfInteractionArg>();
				List<GenericDataExclusiveOfInteractionArg> inyected = new List<GenericDataExclusiveOfInteractionArg>();
				list.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.visual,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.propSexToy,
					estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
				});
				list.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.guiandoBone,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.boca,
					estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
						where p.EsSkeleto()
						select p).ToArray()
				});
				list.Add(new GenericDataOfInteractionArg
				{
					tipo = TipoDeEstimulo.peticionEjecucionDePose,
					direccion = DireccionDeEstimulo.recibida,
					estiulante = ParteQuePuedeEstimular.boca,
					estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray()
				});
				FillInclusiveDataHardCore_Anal(list);
				instance.InyectData(list);
				instance.InyectExclusiveData(inyected);
				Deseos componentEnRoot2 = base.mainNonPlayerCharacter.GetComponentEnRoot<Deseos>();
				float num = -100f - componentEnRoot2.thresholdsNegativo.trasero.deseoParaRechazarSex;
				num *= -1f;
				num *= 1.1f;
				componentEnRoot2.AumentarDeseoNalgas(num, modificar: false, 1f);
				break;
			}
			}
			instance.changedByFatigue = true;
			instance.force = true;
			instance.contexto = ConsentNecesario.Contexto.contrato;
			DisplayableBuff eventoBuff = map.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, string.Empty, instance);
			if (eventoBuff == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
			}
			eventoBuff.showSmallMsgOnApplied = true;
			eventoBuff.showSmallMsgOnEnd = false;
			eventoBuff.showSmallMsgOnStart = false;
			yield return componentEnRoot.eventos.AddOrStackUpAfterStart(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
		}

		private void FillInclusiveDataTratoEspecialOverrall(List<GenericDataOfInteractionArg> ToInyecData)
		{
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.torzo;
			genericDataOfInteractionArg.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.piernas;
			genericDataOfInteractionArg2.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg3.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.manos;
			genericDataOfInteractionArg4.estimuladas = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
				where !p.EsMuyPrivadaSocialmenteTactil()
				select p).ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
			GenericDataOfInteractionArg genericDataOfInteractionArg5 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg5.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg5.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg5.estiulante = ParteQuePuedeEstimular.ojos;
			genericDataOfInteractionArg5.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg5);
			GenericDataOfInteractionArg genericDataOfInteractionArg6 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg6.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg6.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg6.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg6.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg6);
			GenericDataOfInteractionArg genericDataOfInteractionArg7 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg7.tipo = TipoDeEstimulo.visual;
			genericDataOfInteractionArg7.direccion = DireccionDeEstimulo.dada;
			genericDataOfInteractionArg7.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg7.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ojos };
			ToInyecData.Add(genericDataOfInteractionArg7);
			GenericDataOfInteractionArg genericDataOfInteractionArg8 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg8.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg8.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg8.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg8.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg8);
			GenericDataOfInteractionArg genericDataOfInteractionArg9 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg9.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg9.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg9.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg9.estimuladas = typeof(ParteDelCuerpoHumano).GetEnumValoresObject().Cast<ParteDelCuerpoHumano>().ToArray();
			ToInyecData.Add(genericDataOfInteractionArg9);
			GenericDataOfInteractionArg genericDataOfInteractionArg10 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg10.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg10.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg10.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg10.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.bocaInterno };
			ToInyecData.Add(genericDataOfInteractionArg10);
			GenericDataOfInteractionArg genericDataOfInteractionArg11 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg11.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg11.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg11.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataOfInteractionArg11.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.bocaInterno };
			ToInyecData.Add(genericDataOfInteractionArg11);
		}

		private void FillExclusionesDataTratoEspecialMassage(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.ano
			};
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg2 = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg2.weight = 1.01f;
			genericDataExclusiveOfInteractionArg2.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg2.estiulante = ParteQuePuedeEstimular.dedo;
			genericDataExclusiveOfInteractionArg2.estimuladas = new ParteDelCuerpoHumano[2]
			{
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.ano
			};
			ToInyecData.Add(genericDataExclusiveOfInteractionArg2);
		}

		private void FillInclusiveDataHardCore_Vag(List<GenericDataOfInteractionArg> ToInyecData)
		{
			FillInclusiveDataTratoEspecialOverrall(ToInyecData);
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.vag };
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg2.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
			GenericDataOfInteractionArg genericDataOfInteractionArg3 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg3.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg3.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg3.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg3.estimuladas = ParteDelCuerpoHumanoHelper.partesDeEntrepierna.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg3);
			GenericDataOfInteractionArg genericDataOfInteractionArg4 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg4.tipo = TipoDeEstimulo.tactil;
			genericDataOfInteractionArg4.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg4.estiulante = ParteQuePuedeEstimular.semen;
			genericDataOfInteractionArg4.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg4);
		}

		private void FillInclusiveDataHardCore_Anal(List<GenericDataOfInteractionArg> ToInyecData)
		{
			FillInclusiveDataHardCore_Vag(ToInyecData);
			GenericDataOfInteractionArg genericDataOfInteractionArg = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataOfInteractionArg);
			GenericDataOfInteractionArg genericDataOfInteractionArg2 = new GenericDataOfInteractionArg();
			genericDataOfInteractionArg2.tipo = TipoDeEstimulo.coital;
			genericDataOfInteractionArg2.direccion = DireccionDeEstimulo.recibida;
			genericDataOfInteractionArg2.estiulante = ParteQuePuedeEstimular.propSexToy;
			genericDataOfInteractionArg2.estimuladas = ParteDelCuerpoHumanoHelper.partesDeTrasero.ToArray();
			ToInyecData.Add(genericDataOfInteractionArg2);
		}

		private void FillExclusionesDataHardCore_Vag(List<GenericDataExclusiveOfInteractionArg> ToInyecData)
		{
			GenericDataExclusiveOfInteractionArg genericDataExclusiveOfInteractionArg = new GenericDataExclusiveOfInteractionArg();
			genericDataExclusiveOfInteractionArg.weight = 1.01f;
			genericDataExclusiveOfInteractionArg.tipo = TipoDeEstimulo.coital;
			genericDataExclusiveOfInteractionArg.direccion = DireccionDeEstimulo.recibida;
			genericDataExclusiveOfInteractionArg.estiulante = ParteQuePuedeEstimular.pene;
			genericDataExclusiveOfInteractionArg.estimuladas = new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.ano };
			ToInyecData.Add(genericDataExclusiveOfInteractionArg);
		}

		public override void OnNonPlayerMaxEmotionValue(Emotion emotion)
		{
		}

		public override bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			switch (emotion)
			{
			case Emotion.disappointment:
			{
				ActividadesManager instance4 = Singleton<ActividadesManager>.instance;
				string conversationID4 = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("photoshoot.boredMax");
				return instance4.current.mainNonPlayerCharacter.TrySerConversarzado(instance4.current.mainPlayerCharacter, conversationID4);
			}
			case Emotion.rage:
			{
				ActividadesManager instance3 = Singleton<ActividadesManager>.instance;
				string conversationID3 = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("photoshoot.rageMax");
				return instance3.current.mainNonPlayerCharacter.TrySerConversarzado(instance3.current.mainPlayerCharacter, conversationID3);
			}
			case Emotion.pain:
			{
				ActividadesManager instance2 = Singleton<ActividadesManager>.instance;
				string conversationID2 = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("photoshoot.painMax");
				return instance2.current.mainNonPlayerCharacter.TrySerConversarzado(instance2.current.mainPlayerCharacter, conversationID2);
			}
			case Emotion.fear:
			{
				ActividadesManager instance = Singleton<ActividadesManager>.instance;
				string conversationID = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("photoshoot.fearMax");
				return instance.current.mainNonPlayerCharacter.TrySerConversarzado(instance.current.mainPlayerCharacter, conversationID);
			}
			default:
				return true;
			}
		}

		public override void OnPlayerMaxEmotionValue(Emotion emotion)
		{
		}

		public override bool OnPlayerMaxEmotionValueBuffer(Emotion emotion)
		{
			return true;
		}

		private object GetMenuModel()
		{
			if (base.mainNonPlayerCharacter.gameObject.activeInHierarchy)
			{
				if (m_mainMenuModel == null)
				{
					m_mainMenuModel = new JobWithEmployerDefaultMenuModel();
					m_mainMenuModel.onModelDismissed += M_mainMenuModel_onModelDismissed;
					m_mainMenuModel.onShowEmployerInfo += M_mainMenuModel_onShowEmployerInfo;
					m_mainMenuModel.onShowModelInfo += M_mainMenuModel_onShowModelInfo;
				}
				return m_mainMenuModel;
			}
			if (m_mainMenuModelGone == null)
			{
				m_mainMenuModelGone = new JobWithEmployerModelGoneDefaultMenuModel();
				m_mainMenuModelGone.onShowEmployerInfo += M_mainMenuModel_onShowEmployerInfo;
				m_mainMenuModelGone.onEndSession += M_mainMenuModelGone_onEndSession;
			}
			return m_mainMenuModelGone;
		}

		private void M_mainMenuModel_onShowModelInfo()
		{
			m_jobManager.UI.CloseFloatingPanel();
			m_jobManager.UI.ShowMainNonPlayerCharacterInfo();
		}

		private void M_mainMenuModel_onShowEmployerInfo()
		{
			m_jobManager.UI.CloseFloatingPanel();
			m_jobManager.UI.ShowMainPlayerCharacterInfo();
		}

		private void M_mainMenuModel_onModelDismissed()
		{
			string conversationID = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID("photoshoot.dispatch");
			if (!DialogueManager.IsConversationActive && !string.IsNullOrWhiteSpace(conversationID))
			{
				ActividadesManager instance = Singleton<ActividadesManager>.instance;
				IAnimatorCharacter componentEnRoot = m_jobManager.current.mainNonPlayerCharacter.GetComponentEnRoot<IAnimatorCharacter>();
				if (componentEnRoot != null && instance.current.mainNonPlayerCharacter.TrySerConversarzado(instance.current.mainPlayerCharacter, conversationID))
				{
					EndAutoPosing();
					m_jobManager.UI.CloseFloatingPanel();
					Singleton<CurrentMainChar>.instance.camara.Ver(componentEnRoot.bones.head.posicionFinal);
					m_jobManager.current.mainPlayerCharacter.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
				}
			}
			static void EndAutoPosing()
			{
				IFemaleCharacterPracticanteDeModelaje componentEnRoot2 = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<IFemaleCharacterPracticanteDeModelaje>();
				MemoriaDeCharacterGeneralTemporal componentEnRoot3 = Singleton<ActividadesManager>.instance.current.mainNonPlayerCharacter.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
				componentEnRoot2.ForzarTerminar(detenerPose: true);
				MemoriaDeCharacterBase.RegistrarDeep(componentEnRoot3, null, "PracticeEnded", data: true);
			}
		}

		private void M_mainMenuModelGone_onEndSession()
		{
			m_jobManager.UI.CloseFloatingPanel();
			AsyncSingleton<JobsManager>.instance.AbortCurrentJob();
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
		}

		public override IEnumerator Conclude()
		{
			m_jobManager.UI.ShowCurrentJobSessionObjetives(show: false, force: true);
			base.isAborted = base.isAborted || Actividad.running.aborted || !m_jobManager.objectives.CheckCompleted();
			m_jobManager.interactions.FinalizeTakingPlaceInteractions();
			ICharactersSceneInteractionsArchived mainArchivedInteractions = m_jobManager.interactions.GetMainArchivedInteractions(m_jobManager.current.mainPlayerCharacter.ID, m_jobManager.current.mainNonPlayerCharacter.ID);
			float fatigueGain = CalcularFatiga(mainArchivedInteractions);
			float num = m_jobManager.CalculeModelingExp(maxModelingExpGainPerSession);
			m_jobManager.interactions.DefaultBuffAndDebuffGenerate(m_jobManager.current.mainPlayerCharacter, m_jobManager.current.mainNonPlayerCharacter, base.isAborted, base.date, out var BuffAndDebuffOnFrom, out var BuffAndDebuffOnTo);
			MemoriaDeSMAJobs.RegistrarNewSesionesLaboralDeCharacter(AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(this, AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter));
			m_jobManager.objectives.Status(out var totalRequiredObjectives, out var completedRequiredObjectives, out var totalOptionalObjectives, out var completedOptionalObjectives);
			float expGain = DefaultExpGainCalcule(base.lvl, totalRequiredObjectives, completedRequiredObjectives, totalOptionalObjectives, 1f, 3, 6, 9, 6, 3, 3);
			SetExpToMainCharacters(expGain, num, out var activityExpGain, out var activityExp, out var modelingExpTotal, out var managerExpTotal);
			SetFatigueToMainCharacters(ref fatigueGain, out var modelFatigue, base.lvl, 5f, 7.5f, 10f, 10f, 15f, 15f);
			SetFatigueToJob(33f, out var _);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesRequired);
			m_jobManager.objectives.RemoveObjectives(m_actividadObjectivesOptional);
			float income = m_jobManager.PayMoneyToManager((base.isAborted ? 0.666f : 1f) * ((float)(completedRequiredObjectives + completedOptionalObjectives) / (float)totalRequiredObjectives), 0f);
			Singleton<ActividadesManager>.instance.SetUIInputsActive(active: true);
			yield return m_jobManager.UI.ShowDefaultEndSessionPanel(base.isAborted, income, activityExpGain, activityExp, num, modelingExpTotal, num, managerExpTotal, fatigueGain, modelFatigue, BuffAndDebuffOnFrom, BuffAndDebuffOnTo);
			BuffAndDebuffOnFrom.Apply();
			BuffAndDebuffOnTo.Apply();
		}

		public override IEnumerator End()
		{
			m_jobManager.UI.showMenuKeyReleased -= UI_showMenuKeyReleased;
			if (!m_jobManager.TrySaveFemaleCharacterApparenceToMemory(base.mainNonPlayerCharacter))
			{
				Debug.LogError("no se puedo gardar la apariencia del personaje, buff de apariencia fisica no se aplicaran o no se limpiaran");
			}
			m_jobManager.UpdateCharacterMemory(base.mainNonPlayerCharacter);
			m_jobManager.UpdateCharacterMemory(base.mainPlayerCharacter);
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
	}
}
