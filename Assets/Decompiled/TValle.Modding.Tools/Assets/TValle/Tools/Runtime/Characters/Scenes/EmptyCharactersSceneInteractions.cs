using System.Collections.Generic;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;

namespace Assets.TValle.Tools.Runtime.Characters.Scenes
{
	public class EmptyCharactersSceneInteractions : ICharactersSceneInteractions, ICharactersSceneInteractionsArchived, ICharactersSceneInteractionsClearable
	{
		public static EmptyCharactersSceneInteractions Instance { get; private set; }

		public event OnInteractionHandler onInteraction
		{
			add
			{
			}
			remove
			{
			}
		}

		public event OnInteractionStackHandler onStackingInteraction
		{
			add
			{
			}
			remove
			{
			}
		}

		public event OnInteractionStackHandler onInteractionStacked
		{
			add
			{
			}
			remove
			{
			}
		}

		static EmptyCharactersSceneInteractions()
		{
			Instance = new EmptyCharactersSceneInteractions();
		}

		private EmptyCharactersSceneInteractions()
		{
		}

		public void Clear()
		{
		}

		public IReadOnlyList<Interaction> Peek()
		{
			return new List<Interaction>();
		}

		public void Peek(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue, out Interaction interaction)
		{
			interaction = default(Interaction);
		}

		public void PeekEmotionDamagePair(Emotion main, EmotionPercentageRange mainRange, Emotion secondary, EmotionPercentageRange secondaryRange, out EmotionDamagePair emotionDamagePair)
		{
			emotionDamagePair = default(EmotionDamagePair);
		}

		public int PeekEndFrame(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return 0;
		}

		public bool PeekIsValid(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return false;
		}

		public IReadOnlyList<Interaction> PeekMany(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return new List<Interaction>();
		}

		public int PeekStartFrame(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return 0;
		}

		public int PeekTimes(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return 0;
		}

		public float PeekDuration(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return 0f;
		}

		public float PeekDamagePercentageDone(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return 0f;
		}

		public int PeekTriggeringBodyPartCount(SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return 0;
		}

		public int PeekSensitiveBodyPartCount(TriggeringBodyPart fromPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
		{
			return 0;
		}

		public int PeekInterationReceivedTypeCount(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, Emotion emotion, bool reachedMaxValue)
		{
			return 0;
		}

		public int PeekEmotionCount(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, bool reachedMaxValue)
		{
			return 0;
		}
	}
}
