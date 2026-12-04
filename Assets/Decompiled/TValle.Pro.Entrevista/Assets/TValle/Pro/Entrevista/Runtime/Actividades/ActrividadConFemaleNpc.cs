using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Productos.Juegos.Reception;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.Moddding;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class ActrividadConFemaleNpc : EntrevistaConFemaleCharacter
	{
		[Header("-> Actrividad Con Female Npc <-")]
		[ReadOnlyUI]
		[SerializeField]
		private int m_femaleCharacterEnScenaLvl;

		[ConstraintType(typeof(ISujetoIdentificableNpc), true)]
		[SerializeField]
		private UnityEngine.Object m_npc;

		public List<InGameObjectiveText> entrevistaObjetivo_HireOrSend = new List<InGameObjectiveText>
		{
			new InGameObjectiveText
			{
				language = SmaLanguage.en
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.es
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ch
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.tw
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ru
			}
		};

		public List<InGameObjectiveText> entrevistaObjetivo_OverrideScore = new List<InGameObjectiveText>
		{
			new InGameObjectiveText
			{
				language = SmaLanguage.en
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.es
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ch
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.tw
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ru
			}
		};

		[Space]
		public List<InGameObjectiveText> meettingObjetivo_BodyPics = new List<InGameObjectiveText>
		{
			new InGameObjectiveText
			{
				language = SmaLanguage.en
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.es
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ch
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.tw
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ru
			}
		};

		public List<InGameObjectiveText> meettingObjetivo_ExposingPics = new List<InGameObjectiveText>
		{
			new InGameObjectiveText
			{
				language = SmaLanguage.en
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.es
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ch
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.tw
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ru
			}
		};

		public List<InGameObjectiveText> meettingObjetivo_ExposingByPosePics = new List<InGameObjectiveText>
		{
			new InGameObjectiveText
			{
				language = SmaLanguage.en
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.es
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ch
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.tw
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ru
			}
		};

		[Space]
		public List<InGameObjectiveText> objetivo_modelingPractice = new List<InGameObjectiveText>
		{
			new InGameObjectiveText
			{
				language = SmaLanguage.en
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.es
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ch
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.tw
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ru
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.pt
			},
			new InGameObjectiveText
			{
				language = SmaLanguage.ko
			}
		};

		protected abstract bool destruirNpcOnEndAvtivity { get; }

		protected abstract bool deleteFromMemNpcOnEndAvtivity { get; }

		protected abstract bool saveNpcOnEndAvtivity { get; }

		protected abstract bool DoLoadNpc { get; }

		public int currentFemaleCharacterLvl => m_femaleCharacterEnScenaLvl;

		public ISujetoIdentificableNpc npc
		{
			get
			{
				return m_npc as ISujetoIdentificableNpc;
			}
			private set
			{
				m_npc = value as UnityEngine.Object;
			}
		}

		protected sealed override void OnScenaAndFemaleCharacterLoaded(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			base.OnScenaAndFemaleCharacterLoaded(characterEnScena, rootForManagerLogicInCharacter);
			if (DoLoadNpc)
			{
				LoadingNPC(characterEnScena, rootForManagerLogicInCharacter);
				npc = LoadNpc(characterEnScena, rootForManagerLogicInCharacter);
				if (npc == null)
				{
					throw new ArgumentNullException("npc", "npc null reference.");
				}
				m_femaleCharacterEnScenaLvl = ((npc as ISujetoNivel)?.nivel).GetValueOrDefault();
			}
		}

		protected abstract void LoadingNPC(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter);

		protected abstract ISujetoIdentificableNpc LoadNpc(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter);

		protected override void OnFemaleRetirandose()
		{
			base.OnFemaleRetirandose();
			if (saveNpcOnEndAvtivity)
			{
				LoaderDeNpcFemeninos.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, npc, base.currentFemaleCharacter);
			}
		}

		protected override IEnumerator OnEnd()
		{
			if (saveNpcOnEndAvtivity && deleteFromMemNpcOnEndAvtivity)
			{
				Debug.LogError("se quiere borrar y guardar npc al mismo tiempo", this);
			}
			LoaderDeNpcMasculinos.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, base.currentMaleCharacter);
			if (saveNpcOnEndAvtivity)
			{
				if (base.currentFemaleCharacterAlteradoresApariencia.mapaDeValores != null)
				{
					base.currentFemaleCharacterAlteradoresApariencia.Save();
				}
				if (base.currentFemaleCharacterAlteradoresPersonalidad.mapaDeValores != null)
				{
					base.currentFemaleCharacterAlteradoresPersonalidad.Save();
				}
				LoaderDeNpcFemeninos.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, npc, base.currentFemaleCharacter);
			}
			Guid npcID = npc.NpcID;
			if (destruirNpcOnEndAvtivity)
			{
				LoaderDeNpcFemeninos.DestroyNPC(npcID.ToString());
				m_npc = null;
			}
			if (deleteFromMemNpcOnEndAvtivity)
			{
				LoaderDeNpcFemeninos.EraseNPCFromGameMemory(npcID.ToString());
			}
			yield break;
		}

		protected void GetDefaultMeetingObjectivesData(out (string id, int cantidad, bool RealTime, ObjectiveCheckerHandler_CurrentCount) bodyPics, out (string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction) exposingPics, out (string, int, bool RealTime, ObjectiveCheckerHandler_GetLastUniqueAction) exposingByPosePics)
		{
			ICharactersSceneInteractionsArchived m_archivedInteractions = Singleton<InteraccionesEnScena>.instance.GetMainAndSecondaryArchivedInteractionsNotNull(mainPlayerCharacter, mainNonPlayerCharacter);
			ICharactersSceneInteractions m_currentInteractions = Singleton<InteraccionesEnScena>.instance.GetTakingPlaceInteractionsNotNull(mainPlayerCharacter, mainNonPlayerCharacter);
			IRopaManager ropaManager = mainNonPlayerCharacter.GetComponentEnRoot<IRopaManager>();
			bodyPics = (id: "tvalle.InterviewingMeeting.bodyPics", cantidad: 5, RealTime: false, (int capacity, int count) => m_archivedInteractions.PeekTimes(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false));
			exposingPics = ("tvalle.InterviewingMeeting.exposingPics", 3, RealTime: true, delegate
			{
				if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
				{
					return (string)null;
				}
				int cubriendoFlags = (int)ropaManager.cubriendoFlags;
				return (from enumInt in typeof(RopaCubre).GetEnumValoresInt()
					where cubriendoFlags.HasFlag(enumInt)
					select enumInt).Distinct().Count().ToString();
			});
			exposingByPosePics = ("tvalle.InterviewingMeeting.exposingByPosePics", 2, RealTime: true, delegate
			{
				if (!m_currentInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.photoshoot, Emotion.All, reachedMaxValue: false))
				{
					return (string)null;
				}
				IOrderedEnumerable<Interaction> source = from inter in typeof(SensitiveBodyPart).GetEnumValoresLimpiosObject().Cast<SensitiveBodyPart>().SelectMany(delegate(SensitiveBodyPart sp)
					{
						m_archivedInteractions.Peek(TriggeringBodyPart.All, sp, InterationReceivedType.askToPose, Emotion.pleasure, reachedMaxValue: false, out var interaction2);
						m_archivedInteractions.Peek(TriggeringBodyPart.All, sp, InterationReceivedType.forcePose, Emotion.pleasure, reachedMaxValue: false, out var interaction3);
						return new Interaction[2] { interaction2, interaction3 };
					})
					where inter.isValid
					orderby inter.endFrame descending
					select inter;
				Interaction most = source.FirstOrDefault();
				Interaction interaction = source.Where((Interaction x) => x.endFrame == most.endFrame).RandomTake(1).FirstOrDefault();
				return (!interaction.isValid) ? null : interaction.toPart.ToString();
			});
		}

		protected void GetDefaultAskToModelObjectivesData(out (string id, bool RealTime, ObjectiveCheckerHandler) askedToModel)
		{
			askedToModel = (id: "tvalle.InterviewingMeeting.AskedToModel", RealTime: false, () => MemoriaDeCharacterBase.LeerDeepBoolean(base.currentFemaleCharacterMemoriaTemporal, null, "PracticeStared", defaultValue: false));
		}

		protected void GetDefaultInterviewingObjectivesData(Func<bool> isTryingToHireOrDispatchDelegate, Func<bool> didScoreOverride, out (string id, bool RealTime, ObjectiveCheckerHandler) hireOrDispatchToOtherAgency, out (string id, bool RealTime, ObjectiveCheckerHandler) overrideScore)
		{
			hireOrDispatchToOtherAgency = (id: "tvalle.InterviewingMeeting.hireOrDispatch", RealTime: false, () => isTryingToHireOrDispatchDelegate());
			overrideScore = (id: "tvalle.InterviewingMeeting.overrideScore", RealTime: false, () => didScoreOverride());
		}

		protected void GetDefaultObjctivesInterviewing(Func<bool> isTryingToHireOrDispatchDelegate, Func<bool> didScoreOverride, out GameplayObjectives.SingleActionObjective hireOrDispatchToOtherAgency, out GameplayObjectives.SingleActionObjective overrideScore, out GameplayObjectives.SingleActionObjective askedToModel)
		{
			GetDefaultInterviewingObjectivesData(isTryingToHireOrDispatchDelegate, didScoreOverride, out (string, bool, ObjectiveCheckerHandler) hireOrDispatchToOtherAgency2, out (string, bool, ObjectiveCheckerHandler) overrideScore2);
			GetDefaultAskToModelObjectivesData(out (string, bool, ObjectiveCheckerHandler) askedToModel2);
			string description = entrevistaObjetivo_HireOrSend.FirstOrDefault((InGameObjectiveText ob) => ob.language == ModdingParser.GetLanguage())?.desc ?? string.Empty;
			string description2 = entrevistaObjetivo_OverrideScore.FirstOrDefault((InGameObjectiveText ob) => ob.language == ModdingParser.GetLanguage())?.desc ?? string.Empty;
			string description3 = objetivo_modelingPractice.FirstOrDefault((InGameObjectiveText ob) => ob.language == ModdingParser.GetLanguage())?.desc ?? string.Empty;
			hireOrDispatchToOtherAgency = new GameplayObjectives.SingleActionObjective(hireOrDispatchToOtherAgency2.Item1, description, checkAfterCompleted: false, hireOrDispatchToOtherAgency2.Item3, RealTime: false, null, string.Empty);
			overrideScore = new GameplayObjectives.SingleActionObjective(overrideScore2.Item1, description2, checkAfterCompleted: false, overrideScore2.Item3, RealTime: true, null, string.Empty);
			askedToModel = new GameplayObjectives.SingleActionObjective(askedToModel2.Item1, description3, checkAfterCompleted: false, askedToModel2.Item3, RealTime: false, null, string.Empty);
		}

		protected void GetDefaultObjctivesMeeting(out GameplayObjectives.CountOfSingleActionObjective bodyPicsObj, out GameplayObjectives.CountOfUniqueActionObjective exposingPicsObj, out GameplayObjectives.CountOfUniqueActionObjective exposingByPosePicsObj, out GameplayObjectives.SingleActionObjective askedToModel)
		{
			GetDefaultMeetingObjectivesData(out (string, int, bool, ObjectiveCheckerHandler_CurrentCount) bodyPics, out (string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction) exposingPics, out (string, int, bool, ObjectiveCheckerHandler_GetLastUniqueAction) exposingByPosePics);
			GetDefaultAskToModelObjectivesData(out (string, bool, ObjectiveCheckerHandler) askedToModel2);
			string description = meettingObjetivo_BodyPics.FirstOrDefault((InGameObjectiveText ob) => ob.language == ModdingParser.GetLanguage())?.desc ?? string.Empty;
			string description2 = meettingObjetivo_ExposingPics.FirstOrDefault((InGameObjectiveText ob) => ob.language == ModdingParser.GetLanguage())?.desc ?? string.Empty;
			string description3 = meettingObjetivo_ExposingByPosePics.FirstOrDefault((InGameObjectiveText ob) => ob.language == ModdingParser.GetLanguage())?.desc ?? string.Empty;
			string description4 = objetivo_modelingPractice.FirstOrDefault((InGameObjectiveText ob) => ob.language == ModdingParser.GetLanguage())?.desc ?? string.Empty;
			bodyPicsObj = new GameplayObjectives.CountOfSingleActionObjective(bodyPics.Item1, description, checkAfterCompleted: false, bodyPics.Item2, bodyPics.Item4);
			exposingPicsObj = new GameplayObjectives.CountOfUniqueActionObjective(exposingPics.Item1, description2, checkAfterCompleted: false, exposingPics.Item2, exposingPics.Item4, RealTime: true);
			exposingByPosePicsObj = new GameplayObjectives.CountOfUniqueActionObjective(exposingByPosePics.Item1, description3, checkAfterCompleted: false, exposingByPosePics.Item2, exposingByPosePics.Item4, RealTime: true);
			askedToModel = new GameplayObjectives.SingleActionObjective(askedToModel2.Item1, description4, checkAfterCompleted: false, askedToModel2.Item3, RealTime: false, null, string.Empty);
		}
	}
}
