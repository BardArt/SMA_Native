using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.Scenes
{
	[Serializable]
	public class SceneCharacterFromToBuffAndDebuff
	{
		[SerializeField]
		[JustToReadUI]
		private SceneCharacter m_character;

		public Dictionary<ITuple, BuffOnKarma> BuffOnKarma;

		public Dictionary<ITuple, BuffOnPersonalityTrait> BuffOnPersonalityTrait;

		public Dictionary<ITuple, BuffOnDesires> BuffOnDesires;

		public Dictionary<ITuple, BuffOnFavorabilityReqOfInteraction> BuffOnFavorabilityReqOfInteraction;

		public Dictionary<ITuple, BuffOnInteraction> BuffOnInteraction;

		public Dictionary<ITuple, BuffOnEmotionAura> BuffOnEmotionAura;

		public Dictionary<ITuple, BuffOnEmotionTowardCharacter> BuffOnEmotionTowardCharacter;

		public Dictionary<ITuple, BuffOnEmotion> BuffOnEmotion;

		public Dictionary<ITuple, BuffOnHoleWearingWalls> BuffOnHoleWearingWalls;

		public Dictionary<ITuple, BuffOnHoleWearingBottom> BuffOnHoleWearingBottom;

		public Dictionary<ITuple, BuffOnHoleWearingMotion> BuffOnHoleWearingMotion;

		public Dictionary<ITuple, BuffOnOxygenDemand> BuffOnOxygenDemand;

		public Dictionary<ITuple, BuffOnEyaculationTimes> BuffOnEyaculationTimes;

		public Dictionary<ITuple, BuffOnEyaculationAmount> BuffOnEyaculationAmount;

		public SceneCharacter character => m_character;

		public static SceneCharacterFromToBuffAndDebuff Combine(IReadOnlyList<SceneCharacterFromToBuffAndDebuff> items)
		{
			if (items == null || items.Count == 0)
			{
				return null;
			}
			SceneCharacterFromToBuffAndDebuff sceneCharacterFromToBuffAndDebuff = items[0];
			if (items.Count == 1)
			{
				return sceneCharacterFromToBuffAndDebuff;
			}
			for (int i = 1; i < items.Count; i++)
			{
				Combine(sceneCharacterFromToBuffAndDebuff, items[i]);
			}
			return sceneCharacterFromToBuffAndDebuff;
		}

		private static void Combine(SceneCharacterFromToBuffAndDebuff main, SceneCharacterFromToBuffAndDebuff other)
		{
			if (main.character != other.character)
			{
				Debug.LogError("Trying to Combine Buff data from different characters");
			}
			Combine(ref main.BuffOnKarma, other.BuffOnKarma);
			Combine(ref main.BuffOnPersonalityTrait, other.BuffOnPersonalityTrait);
			Combine(ref main.BuffOnDesires, other.BuffOnDesires);
			Combine(ref main.BuffOnFavorabilityReqOfInteraction, other.BuffOnFavorabilityReqOfInteraction);
			Combine(ref main.BuffOnInteraction, other.BuffOnInteraction);
			Combine(ref main.BuffOnEmotionAura, other.BuffOnEmotionAura);
			Combine(ref main.BuffOnEmotionTowardCharacter, other.BuffOnEmotionTowardCharacter);
			Combine(ref main.BuffOnEmotion, other.BuffOnEmotion);
			Combine(ref main.BuffOnHoleWearingWalls, other.BuffOnHoleWearingWalls);
			Combine(ref main.BuffOnHoleWearingBottom, other.BuffOnHoleWearingBottom);
			Combine(ref main.BuffOnHoleWearingMotion, other.BuffOnHoleWearingMotion);
			Combine(ref main.BuffOnOxygenDemand, other.BuffOnOxygenDemand);
		}

		private static void Combine<TBuff>(ref Dictionary<ITuple, TBuff> main, Dictionary<ITuple, TBuff> other) where TBuff : IStackableBuff<TBuff>, IIdentifiableBuff
		{
			if (other == null || other.Count == 0)
			{
				return;
			}
			if (main == null)
			{
				main = new Dictionary<ITuple, TBuff>();
			}
			foreach (KeyValuePair<ITuple, TBuff> item in other)
			{
				if (!main.TryAdd(item.Key, item.Value))
				{
					TBuff value = main[item.Key];
					TBuff Other = item.Value;
					if (!value.IsStackableWith(ref Other))
					{
						Debug.LogError("cant stack buff: " + item.Key.ToString());
						continue;
					}
					value.StackToSelf(ref Other);
					main[item.Key] = value;
				}
			}
		}

		public SceneCharacterFromToBuffAndDebuff(SceneCharacter Character)
		{
			if (Character == null)
			{
				throw new ArgumentNullException("Character", "Character null reference.");
			}
			m_character = Character;
		}

		public void Apply()
		{
			m_character?.GetComponentInChildren<IBuffableBySceneInteractionsCharacter>()?.Apply(this);
		}

		public List<IPrintableBuff> GetAllPrintables()
		{
			return GetPrintables(BuffOnKarma).Concat(GetPrintables(BuffOnPersonalityTrait)).Concat(GetPrintables(BuffOnDesires)).Concat(GetPrintables(BuffOnFavorabilityReqOfInteraction))
				.Concat(GetPrintables(BuffOnInteraction))
				.Concat(GetPrintables(BuffOnEmotionAura))
				.Concat(GetPrintables(BuffOnEmotionTowardCharacter))
				.Concat(GetPrintables(BuffOnEmotion))
				.Concat(GetPrintables(BuffOnHoleWearingWalls))
				.Concat(GetPrintables(BuffOnHoleWearingBottom))
				.Concat(GetPrintables(BuffOnHoleWearingMotion))
				.Concat(GetPrintables(BuffOnOxygenDemand))
				.ToList();
		}

		private static IEnumerable<IPrintableBuff> GetPrintables<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dicc) where TValue : IPrintableBuff, IValidableBuff, IFloatValuableBuff
		{
			return (dicc?.Values ?? Array.Empty<TValue>()).Where((TValue buff) => buff.isValid && buff.buffValue != 0f).Cast<IPrintableBuff>();
		}

		public void DebugPrint()
		{
			DebugPrint(m_character, BuffOnKarma);
			DebugPrint(m_character, BuffOnPersonalityTrait);
			DebugPrint(m_character, BuffOnDesires);
			DebugPrint(m_character, BuffOnFavorabilityReqOfInteraction);
			DebugPrint(m_character, BuffOnInteraction);
			DebugPrint(m_character, BuffOnEmotionAura);
			DebugPrint(m_character, BuffOnEmotionTowardCharacter);
			DebugPrint(m_character, BuffOnEmotion);
			DebugPrint(m_character, BuffOnHoleWearingWalls);
			DebugPrint(m_character, BuffOnHoleWearingBottom);
			DebugPrint(m_character, BuffOnHoleWearingMotion);
			DebugPrint(m_character, BuffOnOxygenDemand);
		}

		private static void DebugPrint<TKey, TValue>(SceneCharacter character, Dictionary<TKey, TValue> dicc) where TValue : IPrintableBuff
		{
			if (dicc == null)
			{
				return;
			}
			foreach (KeyValuePair<TKey, TValue> item in dicc)
			{
				Debug.LogWarning(character.fullName + " " + typeof(TValue).Name + " " + item.Value.DebugPrint());
			}
		}
	}
}
