using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.Atts;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scenas.BuffAndDebuff
{
	public static class DefaultBuffAndDebuffGenerator
	{
		private static float GetAddByDamageDone(ref Interaction inter, float minValue, float maxValue, float maxDamageDone, float minDamageDone)
		{
			if (!inter.isValid)
			{
				return 0f;
			}
			return GetAddByDamageDone(inter.damagePercentageDone, minValue, maxValue, maxDamageDone, minDamageDone);
		}

		private static float GetAddByDamageDone(float damageDone, float minValue, float maxValue, float maxDamageDone, float minDamageDone)
		{
			if (minValue == 0f)
			{
				Debug.LogError("usando funcion incorrecta, debe usarse una funcion sin medio");
			}
			float t = Mathf.InverseLerp(minDamageDone, maxDamageDone, damageDone);
			return MathfExtension.LerpConMedio(minValue, 0f, maxValue, t);
		}

		private static float GetAddByDamageDonePositive(float damageDone, float maxValue, float maxDamageDone)
		{
			float t = Mathf.InverseLerp(0f, maxDamageDone, damageDone);
			return Mathf.Lerp(0f, maxValue, t);
		}

		private static float GetAddByTimes(int times, float minValue, float maxValue, float maxTimes, float minTimes)
		{
			if (minValue == 0f)
			{
				Debug.LogError("usando funcion incorrecta, debe usarse una funcion sin medio");
			}
			float t = Mathf.InverseLerp(minTimes, maxTimes, times);
			return MathfExtension.LerpConMedio(minValue, 0f, maxValue, t);
		}

		private static float GetModByTimes(int times, float minPercentage, float maxPercentage, float maxTimes, float minTimes)
		{
			if (minPercentage == 100f)
			{
				Debug.LogError("usando funcion incorrecta, debe usarse una funcion sin medio");
			}
			float t = Mathf.InverseLerp(minTimes, maxTimes, times);
			return MathfExtension.LerpConMedio(minPercentage, 100f, maxPercentage, t) / 100f;
		}

		private static float GetModByTimes(ref Interaction inter, float minPercentage, float maxPercentage, float maxTimes, float minTimes)
		{
			if (!inter.isValid)
			{
				return 1f;
			}
			return GetModByTimes(inter.times, minPercentage, maxPercentage, maxTimes, minTimes);
		}

		private static float GetModByTimesPositive(int times, float maxPercentage, float maxTimes)
		{
			float t = Mathf.InverseLerp(0f, maxTimes, times);
			return Mathf.Lerp(100f, maxPercentage, t) / 100f;
		}

		private static float GetModByTimesPositive(ref Interaction inter, float maxPercentage, float maxTimes)
		{
			if (!inter.isValid)
			{
				return 1f;
			}
			return GetModByTimesPositive(inter.times, maxPercentage, maxTimes);
		}

		private static float GetModByDamageDonePositive(float damageDone, float maxPercentage, float maxDamageDone)
		{
			float t = Mathf.InverseLerp(0f, maxDamageDone, damageDone);
			return Mathf.Lerp(100f, maxPercentage, t) / 100f;
		}

		private static float GetModByDamageDonePositive(ref Interaction inter, float maxPercentage, float maxDamageDone, float damagePercentageDoneMod = 1f)
		{
			if (!inter.isValid)
			{
				return 1f;
			}
			return GetModByDamageDonePositive(inter.damagePercentageDone * damagePercentageDoneMod, maxPercentage, maxDamageDone);
		}

		private static float GetModByDamageDone(float damageDone, float minPercentage, float maxPercentage, float maxDamageDone, float minDamageDone)
		{
			if (minPercentage == 100f)
			{
				Debug.LogError("usando funcion incorrecta, debe usarse una funcion sin medio");
			}
			float t = Mathf.InverseLerp(minDamageDone, maxDamageDone, damageDone);
			return MathfExtension.LerpConMedio(minPercentage, 100f, maxPercentage, t) / 100f;
		}

		private static float GetModByDamageDone(ref Interaction inter, float minPercentage, float maxPercentage, float maxDamageDone, float minDamageDone)
		{
			if (!inter.isValid)
			{
				return 1f;
			}
			return GetModByDamageDone(inter.damagePercentageDone, minPercentage, maxPercentage, maxDamageDone, minDamageDone);
		}

		private static float GetModByDamageDoneAndScorePositive(ref Interaction inter, ICharactersSceneInteractionsArchived archivedInteractions, float maxPercentage, float maxDamageDone, float damagePercentageDoneMod = 1f)
		{
			if (!inter.isValid)
			{
				return 1f;
			}
			return GetModByDamageDonePositive(inter.GetScoredAndAddedDamagePercentageDone(damagePercentageDoneMod, GetPleasureDamageAddByDurationAndTimes(ref inter, archivedInteractions)), maxPercentage, maxDamageDone);
		}

		private static float GetModByDamageDoneAndScore(ref Interaction inter, ICharactersSceneInteractionsArchived archivedInteractions, float minPercentage, float maxPercentage, float maxDamageDone, float minDamageDone)
		{
			if (!inter.isValid)
			{
				return 1f;
			}
			return GetModByDamageDone(inter.GetScoredAndAddedDamagePercentageDone(1f, GetPleasureDamageAddByDurationAndTimes(ref inter, archivedInteractions)), minPercentage, maxPercentage, maxDamageDone, minDamageDone);
		}

		private static void GetStackedDamageDoneAnyRange(ICharactersSceneInteractionsArchived archivedInteractions, Emotion main, Emotion secondary, EmotionPercentageRange secondaryStart, EmotionPercentageRange secondaryEnd, out float damageDone)
		{
			GetStackedAnyRange(archivedInteractions, main, secondary, secondaryStart, secondaryEnd, out var _, out damageDone, out var _);
		}

		private static void GetStackedDamageDoneScoredAnyRange(ICharactersSceneInteractionsArchived archivedInteractions, Emotion main, Emotion secondary, EmotionPercentageRange secondaryStart, EmotionPercentageRange secondaryEnd, out float damageDone, out float damageDoneScore)
		{
			GetStackedAnyRange(archivedInteractions, main, secondary, secondaryStart, secondaryEnd, out var _, out damageDone, out damageDoneScore);
		}

		private static void GetStackedTimesAnyRange(ICharactersSceneInteractionsArchived archivedInteractions, Emotion main, Emotion secondary, EmotionPercentageRange secondaryStart, EmotionPercentageRange secondaryEnd, out int times)
		{
			GetStackedAnyRange(archivedInteractions, main, secondary, secondaryStart, secondaryEnd, out times, out var _, out var _);
		}

		private static void GetStackedAnyRange(ICharactersSceneInteractionsArchived archivedInteractions, Emotion main, Emotion secondary, EmotionPercentageRange secondaryStart, EmotionPercentageRange secondaryEnd, out int times, out float damageDone, out float damageDoneScore)
		{
			ICollection enumValoresObject = typeof(EmotionPercentageRange).GetEnumValoresObject();
			times = 0;
			damageDone = 0f;
			damageDoneScore = 0f;
			foreach (EmotionPercentageRange item in enumValoresObject)
			{
				if (item == EmotionPercentageRange.All || item < secondaryStart || item > secondaryEnd)
				{
					continue;
				}
				foreach (EmotionPercentageRange item2 in enumValoresObject)
				{
					if (item2 != EmotionPercentageRange.All)
					{
						archivedInteractions.PeekEmotionDamagePair(main, item2, secondary, item, out var emotionDamagePair);
						if (emotionDamagePair.isValid)
						{
							times += emotionDamagePair.times;
							damageDone += emotionDamagePair.damagePercentageTotal;
							damageDoneScore += emotionDamagePair.damageScoreTotal;
						}
					}
				}
			}
			if (times != 0)
			{
				damageDoneScore /= times;
			}
		}

		private static void GetStackedTimes(ICharactersSceneInteractionsArchived archivedInteractions, Emotion main, EmotionPercentageRange mainRange, Emotion secondary, EmotionPercentageRange secondaryStart, EmotionPercentageRange secondaryEnd, out int times)
		{
			GetStacked(archivedInteractions, main, mainRange, secondary, secondaryStart, secondaryEnd, out times, out var _, out var _);
		}

		private static void GetStacked(ICharactersSceneInteractionsArchived archivedInteractions, Emotion main, EmotionPercentageRange mainRange, Emotion secondary, EmotionPercentageRange secondaryStart, EmotionPercentageRange secondaryEnd, out int times, out float damageDone, out float damageDoneScore)
		{
			ICollection enumValoresObject = typeof(EmotionPercentageRange).GetEnumValoresObject();
			times = 0;
			damageDone = 0f;
			damageDoneScore = 0f;
			foreach (EmotionPercentageRange item in enumValoresObject)
			{
				if (item >= secondaryStart && item <= secondaryEnd)
				{
					archivedInteractions.PeekEmotionDamagePair(main, mainRange, secondary, item, out var emotionDamagePair);
					if (emotionDamagePair.isValid)
					{
						times += emotionDamagePair.times;
						damageDone += emotionDamagePair.damagePercentageTotal;
						damageDoneScore += emotionDamagePair.damageScoreTotal;
					}
				}
			}
			if (times != 0)
			{
				damageDoneScore /= times;
			}
		}

		private static void GenerateBuffOnDesiresBySceneInteractionsOnFemaleInverted(ISceneInteractions sceneInteractions, Guid male, Guid female, IReadOnlyDictionary<ITuple, BuffOnDesires> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(female, male);
			IEnumerable<TriggeringBodyPart> enumerable = typeof(TriggeringBodyPart).GetEnumValoresLimpiosObject().Cast<TriggeringBodyPart>();
			List<Desires> list = new List<Desires>();
			foreach (TriggeringBodyPart item in enumerable)
			{
				try
				{
					float num;
					switch (item)
					{
					default:
						goto end_IL_0035;
					case TriggeringBodyPart.notSpecified:
					case TriggeringBodyPart.toy:
					case TriggeringBodyPart.tool:
						num = 0.027775f;
						list.Add(Desires.Breast);
						list.Add(Desires.Mouth);
						list.Add(Desires.Ass);
						list.Add(Desires.Crotch);
						break;
					case TriggeringBodyPart.eyes:
						num = 0.08325f;
						list.Add(Desires.Breast);
						list.Add(Desires.Mouth);
						list.Add(Desires.Ass);
						list.Add(Desires.Crotch);
						break;
					case TriggeringBodyPart.hand:
					case TriggeringBodyPart.finger:
						num = 0.25f;
						list.Add(Desires.Breast);
						list.Add(Desires.Mouth);
						list.Add(Desires.Ass);
						list.Add(Desires.Crotch);
						break;
					case TriggeringBodyPart.torso:
						num = 0.333f;
						list.Add(Desires.Breast);
						break;
					case TriggeringBodyPart.mouth:
					case TriggeringBodyPart.tongue:
						num = 1f;
						list.Add(Desires.Mouth);
						break;
					case TriggeringBodyPart.anus:
						num = 1f;
						list.Add(Desires.Ass);
						break;
					case TriggeringBodyPart.vagina:
						num = 1f;
						list.Add(Desires.Crotch);
						break;
					case TriggeringBodyPart.leg:
						num = 0.1665f;
						list.Add(Desires.Ass);
						list.Add(Desires.Crotch);
						break;
					case TriggeringBodyPart.penis:
					case TriggeringBodyPart.semen:
					case TriggeringBodyPart.water:
					case TriggeringBodyPart.lubricant:
					case TriggeringBodyPart.orine:
					case TriggeringBodyPart.toyApplicator:
						goto end_IL_0035;
					}
					mainArchivedInteractions.Peek(item, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.All, reachedMaxValue: false, out var interaction);
					float durationScore = GetDurationScore(ref interaction, num);
					float damageAdd = GetDamageAdd(ref interaction, num, mainArchivedInteractions);
					foreach (Desires item2 in list)
					{
						ProdocudeAndAddBuff(r, item2, durationScore, damageAdd);
					}
					end_IL_0035:;
				}
				finally
				{
					list.Clear();
				}
			}
			static float GetDamageAdd(ref Interaction reference, float damageMod, ICharactersSceneInteractionsArchived archivedInvertedInteractions)
			{
				return GetAddByDamageDonePositive((reference.damagePercentageDone + GetDamageAddByDurationAndTimes(ref reference, archivedInvertedInteractions)) * damageMod, 2f, 100f);
			}
			static float GetDurationScore(ref Interaction reference, float durationMod)
			{
				return Mathf.Clamp(reference.duration * durationMod, 0f, 90f) / 90f;
			}
			static void ProdocudeAndAddBuff(IReadOnlyDictionary<ITuple, BuffOnDesires> dicc, Desires desire, float t, float value)
			{
				BuffOnDesires other = new BuffOnDesires
				{
					desires = desire,
					modifier = EmotionModifier.defaultValue,
					operation = Operation.add,
					endHour = -1,
					value = value
				};
				AddOrStack(dicc, ref other);
				BuffOnDesires other2 = new BuffOnDesires
				{
					desires = desire,
					modifier = EmotionModifier.maxValue,
					operation = Operation.add,
					endHour = -1,
					value = Mathf.Lerp(0f, 2f, t)
				};
				AddOrStack(dicc, ref other2);
			}
		}

		private static void GenerateBuffOnDesiresBySceneInteractionsOnCharacterTo(Desires desire, IReadOnlyDictionary<ITuple, BuffOnDesires> r, ICharactersSceneInteractionsArchived archivedInteractions, IReadOnlyList<SensitiveBodyPart> partesTarget, IReadOnlyList<TriggeringBodyPart> puedenPenetrar, IReadOnlyList<TriggeringBodyPart> noPuedenPenetrar)
		{
			foreach (SensitiveBodyPart item in partesTarget)
			{
				archivedInteractions.Peek(TriggeringBodyPart.All, item, InterationReceivedType.All, Emotion.pleasure, reachedMaxValue: true, out var interaction);
				archivedInteractions.Peek(TriggeringBodyPart.All, item, InterationReceivedType.All, Emotion.pleasure, reachedMaxValue: false, out var interaction2);
				archivedInteractions.Peek(TriggeringBodyPart.All, item, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false, out var interaction3);
				float damageDone = interaction2.GetScoredAndAddedDamagePercentageDone(interaction.isValid ? ((float)(interaction.times + 1)) : 1f, GetPleasureDamageAddByDurationAndTimes(ref interaction2, archivedInteractions)) * GetEmoDamageMod(Emotion.pleasure) - interaction3.damagePercentageDone * GetEmoDamageMod(Emotion.pain);
				float modByDamageDone = GetModByDamageDone(damageDone, 90f, 110f, 1000f, -1000f);
				BuffOnDesires other = new BuffOnDesires
				{
					desires = desire,
					modifier = EmotionModifier.gain,
					operation = Operation.mult,
					endHour = -1,
					value = modByDamageDone
				};
				AddOrStack(r, ref other);
				float addByDamageDone = GetAddByDamageDone(damageDone, -10f, 10f, 500f, -500f);
				BuffOnDesires other2 = new BuffOnDesires
				{
					desires = desire,
					modifier = EmotionModifier.maxValue,
					operation = Operation.add,
					endHour = -1,
					value = addByDamageDone
				};
				AddOrStack(r, ref other2);
				if (!item.CanBePenetrated())
				{
					continue;
				}
				foreach (TriggeringBodyPart item2 in puedenPenetrar)
				{
					archivedInteractions.Peek(item2, item, InterationReceivedType.All, Emotion.pleasure, reachedMaxValue: true, out var interaction4);
					archivedInteractions.Peek(item2, item, InterationReceivedType.All, Emotion.pleasure, reachedMaxValue: false, out var interaction5);
					archivedInteractions.Peek(item2, item, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false, out var interaction6);
					float addByDamageDone2 = GetAddByDamageDone(interaction5.GetScoredAndAddedDamagePercentageDone(interaction4.isValid ? ((float)(interaction4.times + 1)) : 1f, GetPleasureDamageAddByDurationAndTimes(ref interaction2, archivedInteractions)) * GetEmoDamageMod(Emotion.pleasure) - interaction6.damagePercentageDone * GetEmoDamageMod(Emotion.pain), -10f, 10f, 5000f, -5000f);
					BuffOnDesires other3 = new BuffOnDesires
					{
						desires = desire,
						modifier = EmotionModifier.defaultValue,
						operation = Operation.add,
						endHour = -1,
						value = addByDamageDone2
					};
					AddOrStack(r, ref other3);
				}
				foreach (TriggeringBodyPart item3 in noPuedenPenetrar)
				{
					archivedInteractions.Peek(item3, item, InterationReceivedType.All, Emotion.pleasure, reachedMaxValue: true, out var interaction7);
					archivedInteractions.Peek(item3, item, InterationReceivedType.All, Emotion.pleasure, reachedMaxValue: false, out var interaction8);
					archivedInteractions.Peek(item3, item, InterationReceivedType.All, Emotion.pain, reachedMaxValue: false, out var interaction9);
					float addByDamageDone3 = GetAddByDamageDone(interaction8.GetScoredAndAddedDamagePercentageDone(interaction7.isValid ? ((float)(interaction7.times + 1)) : 1f, GetPleasureDamageAddByDurationAndTimes(ref interaction2, archivedInteractions)) * GetEmoDamageMod(Emotion.pleasure) - interaction9.damagePercentageDone * GetEmoDamageMod(Emotion.pain), -10f, 10f, 10000f, -10000f);
					BuffOnDesires other4 = new BuffOnDesires
					{
						desires = desire,
						modifier = EmotionModifier.defaultValue,
						operation = Operation.add,
						endHour = -1,
						value = addByDamageDone3
					};
					AddOrStack(r, ref other4);
				}
			}
		}

		private static bool SucecionParaFavorabilityReq(InterationReceivedType entrante, out InterationReceivedType saliente, out TriggeringBodyPart estimulante)
		{
			saliente = InterationReceivedType.None;
			estimulante = TriggeringBodyPart.None;
			switch (entrante)
			{
			case InterationReceivedType.lookAt:
			case InterationReceivedType.photoshoot:
			case InterationReceivedType.pouringOn:
				estimulante = TriggeringBodyPart.hand;
				saliente = InterationReceivedType.caress;
				return true;
			case InterationReceivedType.caress:
			case InterationReceivedType.kiss:
			case InterationReceivedType.hump:
			case InterationReceivedType.poke:
			case InterationReceivedType.dryhump:
			case InterationReceivedType.lick:
				estimulante = TriggeringBodyPart.hand;
				saliente = InterationReceivedType.expose;
				return true;
			case InterationReceivedType.fingering:
			case InterationReceivedType.propped:
				estimulante = TriggeringBodyPart.penis;
				saliente = InterationReceivedType.penetration;
				return true;
			case InterationReceivedType.expose:
				estimulante = TriggeringBodyPart.mouth;
				saliente = InterationReceivedType.askToExpose;
				return true;
			case InterationReceivedType.askToExpose:
				estimulante = TriggeringBodyPart.hand;
				saliente = InterationReceivedType.expose;
				return true;
			case InterationReceivedType.forcePose:
				estimulante = TriggeringBodyPart.mouth;
				saliente = InterationReceivedType.askToPose;
				return true;
			case InterationReceivedType.askToPose:
				estimulante = TriggeringBodyPart.hand;
				saliente = InterationReceivedType.forcePose;
				return true;
			case InterationReceivedType.manipulateBody:
				estimulante = TriggeringBodyPart.mouth;
				saliente = InterationReceivedType.guideBody;
				return true;
			case InterationReceivedType.guideBody:
				estimulante = TriggeringBodyPart.hand;
				saliente = InterationReceivedType.manipulateBody;
				return true;
			case InterationReceivedType.handJob:
				estimulante = TriggeringBodyPart.penis;
				saliente = InterationReceivedType.penetration;
				return true;
			default:
				return false;
			}
		}

		private static float GetEmoDamageMod(Emotion emo)
		{
			return emo switch
			{
				Emotion.disappointment => 0.080000006f, 
				Emotion.rage => 0.2f, 
				Emotion.pain => 0.4f, 
				Emotion.fear => 0.008f, 
				_ => 1f, 
			};
		}

		private static float GetPleasureDamageAddByDurationAndTimes(ref Interaction pleasureInter, ICharactersSceneInteractionsArchived archivedInteractions)
		{
			if (pleasureInter.emotion != Emotion.pleasure)
			{
				return 0f;
			}
			float num = 1f;
			if (pleasureInter.fromPart == TriggeringBodyPart.All)
			{
				num *= (float)archivedInteractions.PeekTriggeringBodyPartCount(pleasureInter.toPart, pleasureInter.interationReceivedType, pleasureInter.emotion, pleasureInter.triggerMaxValue);
			}
			if (pleasureInter.toPart == SensitiveBodyPart.All)
			{
				num *= (float)archivedInteractions.PeekSensitiveBodyPartCount(pleasureInter.fromPart, pleasureInter.interationReceivedType, pleasureInter.emotion, pleasureInter.triggerMaxValue);
			}
			if (pleasureInter.interationReceivedType == InterationReceivedType.All)
			{
				num *= (float)archivedInteractions.PeekInterationReceivedTypeCount(pleasureInter.fromPart, pleasureInter.toPart, pleasureInter.emotion, pleasureInter.triggerMaxValue);
			}
			float num2 = pleasureInter.duration / (10f * num);
			float num3 = (float)pleasureInter.times / (2f * num);
			if (!float.IsFinite(num2))
			{
				num2 = 0f;
			}
			if (!float.IsFinite(num3))
			{
				num3 = 0f;
			}
			return num2 * 10f + num3 * 10f;
		}

		private static float GetDamageAddByDurationAndTimes(ref Interaction inter, ICharactersSceneInteractionsArchived archivedInteractions)
		{
			float num = 1f;
			if (inter.fromPart == TriggeringBodyPart.All)
			{
				num *= (float)archivedInteractions.PeekTriggeringBodyPartCount(inter.toPart, inter.interationReceivedType, inter.emotion, inter.triggerMaxValue);
			}
			if (inter.toPart == SensitiveBodyPart.All)
			{
				num *= (float)archivedInteractions.PeekSensitiveBodyPartCount(inter.fromPart, inter.interationReceivedType, inter.emotion, inter.triggerMaxValue);
			}
			if (inter.interationReceivedType == InterationReceivedType.All)
			{
				num *= (float)archivedInteractions.PeekInterationReceivedTypeCount(inter.fromPart, inter.toPart, inter.emotion, inter.triggerMaxValue);
			}
			float num2 = inter.duration / (10f * num);
			float num3 = (float)inter.times / (2f * num);
			if (!float.IsFinite(num2))
			{
				num2 = 0f;
			}
			if (!float.IsFinite(num3))
			{
				num3 = 0f;
			}
			return num2 * 10f + num3 * 10f;
		}

		public static void GenerateBuffOnOxygenDemandBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnOxygenDemand> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(female, male);
			mainArchivedInteractions.Peek(TriggeringBodyPart.hand, SensitiveBodyPart.All, InterationReceivedType.caress, Emotion.All, reachedMaxValue: false, out var interaction);
			mainArchivedInteractions.Peek(TriggeringBodyPart.hand, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.handJob, Emotion.All, reachedMaxValue: false, out var interaction2);
			mainArchivedInteractions.Peek(TriggeringBodyPart.mouth, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false, out var interaction3);
			mainArchivedInteractions.Peek(TriggeringBodyPart.vagina, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false, out var interaction4);
			mainArchivedInteractions.Peek(TriggeringBodyPart.anus, SensitiveBodyPart.clitorisOrPenis, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false, out var interaction5);
			ProdocudeAndAddBuff(r, GetScore(ref interaction, 0.85f));
			ProdocudeAndAddBuff(r, GetScore(ref interaction2, 0.9f));
			ProdocudeAndAddBuff(r, GetScore(ref interaction3, 0.95f));
			ProdocudeAndAddBuff(r, GetScore(ref interaction4, 1f));
			ProdocudeAndAddBuff(r, GetScore(ref interaction5, 1f));
			static float GetScore(ref Interaction reference, float durationMod)
			{
				return Mathf.Clamp(reference.duration * durationMod, 0f, 240f) / 240f;
			}
			static void ProdocudeAndAddBuff(IReadOnlyDictionary<ITuple, BuffOnOxygenDemand> dicc, float score)
			{
				BuffOnOxygenDemand other = new BuffOnOxygenDemand
				{
					modifier = SimpleModifier.value,
					operation = ProductOperation.mult,
					endHour = -1,
					value = Mathf.LerpUnclamped(1f, 0.9f, score)
				};
				AddOrStack(dicc, ref other);
			}
		}

		public static void GenerateBuffOnPersonalityTraitBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnPersonalityTrait> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			GetStackedTimes(mainArchivedInteractions, Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.rage, EmotionPercentageRange.fiftyToSixty, EmotionPercentageRange.ninetyToOneHundred, out var times);
			GetStackedTimes(mainArchivedInteractions, Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.rage, EmotionPercentageRange.zero, EmotionPercentageRange.fortyToFifty, out var times2);
			float addByTimes = GetAddByTimes(Mathf.FloorToInt((float)times - (float)times2 * 0.25f), -5f, 5f, 100f, -100f);
			BuffOnPersonalityTrait other = new BuffOnPersonalityTrait
			{
				trait = PersonalityTraits.Dominant,
				modifier = SimpleModifier.value,
				operation = Operation.add,
				endHour = -1,
				value = addByTimes
			};
			AddOrStack(r, ref other);
			GetStackedDamageDoneAnyRange(mainArchivedInteractions, Emotion.pleasure, Emotion.rage, EmotionPercentageRange.fiftyToSixty, EmotionPercentageRange.ninetyToOneHundred, out var damageDone);
			GetStackedDamageDoneAnyRange(mainArchivedInteractions, Emotion.pleasure, Emotion.rage, EmotionPercentageRange.zero, EmotionPercentageRange.fortyToFifty, out var damageDone2);
			float addByDamageDone = GetAddByDamageDone(damageDone - damageDone2 * 0.25f, -5f, 5f, 10000f, -10000f);
			BuffOnPersonalityTrait other2 = new BuffOnPersonalityTrait
			{
				trait = PersonalityTraits.Dominant,
				modifier = SimpleModifier.value,
				operation = Operation.add,
				endHour = -1,
				value = addByDamageDone
			};
			AddOrStack(r, ref other2);
			GetStackedTimes(mainArchivedInteractions, Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.pain, EmotionPercentageRange.fiftyToSixty, EmotionPercentageRange.ninetyToOneHundred, out var times3);
			GetStackedTimes(mainArchivedInteractions, Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.pain, EmotionPercentageRange.zero, EmotionPercentageRange.fortyToFifty, out var times4);
			float addByTimes2 = GetAddByTimes(Mathf.FloorToInt((float)times3 - (float)times4 * 0.25f), -5f, 5f, 100f, -100f);
			BuffOnPersonalityTrait other3 = new BuffOnPersonalityTrait
			{
				trait = PersonalityTraits.sensitive,
				modifier = SimpleModifier.value,
				operation = Operation.add,
				endHour = -1,
				value = addByTimes2
			};
			AddOrStack(r, ref other3);
			GetStackedDamageDoneAnyRange(mainArchivedInteractions, Emotion.pleasure, Emotion.pain, EmotionPercentageRange.fiftyToSixty, EmotionPercentageRange.ninetyToOneHundred, out var damageDone3);
			GetStackedDamageDoneAnyRange(mainArchivedInteractions, Emotion.pleasure, Emotion.pain, EmotionPercentageRange.zero, EmotionPercentageRange.fortyToFifty, out var damageDone4);
			float addByDamageDone2 = GetAddByDamageDone(damageDone3 - damageDone4 * 0.25f, -5f, 5f, 10000f, -10000f);
			BuffOnPersonalityTrait other4 = new BuffOnPersonalityTrait
			{
				trait = PersonalityTraits.sensitive,
				modifier = SimpleModifier.value,
				operation = Operation.add,
				endHour = -1,
				value = addByDamageDone2
			};
			AddOrStack(r, ref other4);
			GetStackedTimes(mainArchivedInteractions, Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.fear, EmotionPercentageRange.fiftyToSixty, EmotionPercentageRange.ninetyToOneHundred, out var times5);
			GetStackedTimes(mainArchivedInteractions, Emotion.pleasure, EmotionPercentageRange.oneHundred, Emotion.fear, EmotionPercentageRange.zero, EmotionPercentageRange.fortyToFifty, out var times6);
			float addByTimes3 = GetAddByTimes(Mathf.FloorToInt((float)times5 - (float)times6 * 0.25f), -5f, 5f, 100f, -100f);
			BuffOnPersonalityTrait other5 = new BuffOnPersonalityTrait
			{
				trait = PersonalityTraits.Concerned,
				modifier = SimpleModifier.value,
				operation = Operation.add,
				endHour = -1,
				value = addByTimes3
			};
			AddOrStack(r, ref other5);
			GetStackedDamageDoneAnyRange(mainArchivedInteractions, Emotion.pleasure, Emotion.fear, EmotionPercentageRange.fiftyToSixty, EmotionPercentageRange.ninetyToOneHundred, out var damageDone5);
			GetStackedDamageDoneAnyRange(mainArchivedInteractions, Emotion.pleasure, Emotion.fear, EmotionPercentageRange.zero, EmotionPercentageRange.fortyToFifty, out var damageDone6);
			float addByDamageDone3 = GetAddByDamageDone(damageDone5 - damageDone6 * 0.25f, -5f, 5f, 10000f, -10000f);
			BuffOnPersonalityTrait other6 = new BuffOnPersonalityTrait
			{
				trait = PersonalityTraits.Concerned,
				modifier = SimpleModifier.value,
				operation = Operation.add,
				endHour = -1,
				value = addByDamageDone3
			};
			AddOrStack(r, ref other6);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.expose, Emotion.pleasure, reachedMaxValue: false, out var interaction);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.askToExpose, Emotion.pleasure, reachedMaxValue: false, out var interaction2);
			float num = (float)interaction.times - (float)interaction2.times * 0.25f;
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.forcePose, Emotion.pleasure, reachedMaxValue: false, out var interaction3);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.askToPose, Emotion.pleasure, reachedMaxValue: false, out var interaction4);
			float num2 = (float)interaction3.times - (float)interaction4.times * 0.25f;
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.manipulateBody, Emotion.pleasure, reachedMaxValue: false, out var interaction5);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.guideBody, Emotion.pleasure, reachedMaxValue: false, out var interaction6);
			float num3 = (float)interaction5.times - (float)interaction6.times * 0.25f;
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.pouringOn, Emotion.pleasure, reachedMaxValue: false, out var interaction7);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.pouringIn, Emotion.pleasure, reachedMaxValue: false, out var interaction8);
			float num4 = (float)interaction7.times - (float)interaction8.times * 0.25f;
			float f = num * 0.2f + num2 * 0.65f + num3 * 0.1f + num4 * 0.05f;
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.punch, Emotion.pain, reachedMaxValue: false, out var interaction9);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.slap, Emotion.pain, reachedMaxValue: false, out var interaction10);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.caress, Emotion.pleasure, reachedMaxValue: false, out var interaction11);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.kiss, Emotion.pleasure, reachedMaxValue: false, out var interaction12);
			float num5 = interaction9.damagePercentageDone + interaction10.damagePercentageDone - (interaction11.damagePercentageDone + interaction12.damagePercentageDone) * 0.25f;
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.anus, InterationReceivedType.penetration, Emotion.pleasure, reachedMaxValue: false, out var interaction13);
			mainArchivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.vag, InterationReceivedType.penetration, Emotion.pleasure, reachedMaxValue: false, out var interaction14);
			float num6 = interaction13.damagePercentageDone - interaction14.damagePercentageDone * 0.25f;
			float damageDone7 = num5 * 0.6f + num6 * 0.4f;
			float addByTimes4 = GetAddByTimes(Mathf.FloorToInt(f), -5f, 5f, 100f, -100f);
			BuffOnPersonalityTrait other7 = new BuffOnPersonalityTrait
			{
				trait = PersonalityTraits.submissive,
				modifier = SimpleModifier.value,
				operation = Operation.add,
				endHour = -1,
				value = addByTimes4
			};
			AddOrStack(r, ref other7);
			float addByDamageDone4 = GetAddByDamageDone(damageDone7, -5f, 5f, 10000f, -10000f);
			BuffOnPersonalityTrait other8 = new BuffOnPersonalityTrait
			{
				trait = PersonalityTraits.submissive,
				modifier = SimpleModifier.value,
				operation = Operation.add,
				endHour = -1,
				value = addByDamageDone4
			};
			AddOrStack(r, ref other8);
		}

		public static void GenerateBuffOnDesiresBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnDesires> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			IReadOnlyList<TriggeringBodyPart> canPenetrateParts = TriggeringBodyPartHelper.canPenetrateParts;
			TriggeringBodyPart[] noPuedenPenetrar = (from t in typeof(TriggeringBodyPart).GetEnumValoresLimpiosObject().Cast<TriggeringBodyPart>().Except(canPenetrateParts)
				where t != TriggeringBodyPart.All && t != TriggeringBodyPart.None
				select t).ToArray();
			GenerateBuffOnDesiresBySceneInteractionsOnCharacterTo(Desires.Ass, r, mainArchivedInteractions, SensitiveBodyPartHelper.assParts, canPenetrateParts, noPuedenPenetrar);
			GenerateBuffOnDesiresBySceneInteractionsOnCharacterTo(Desires.Crotch, r, mainArchivedInteractions, SensitiveBodyPartHelper.crotchParts, canPenetrateParts, noPuedenPenetrar);
			GenerateBuffOnDesiresBySceneInteractionsOnCharacterTo(Desires.Breast, r, mainArchivedInteractions, SensitiveBodyPartHelper.breastParts, canPenetrateParts, noPuedenPenetrar);
			GenerateBuffOnDesiresBySceneInteractionsOnCharacterTo(Desires.Mouth, r, mainArchivedInteractions, SensitiveBodyPartHelper.facialParts, canPenetrateParts, noPuedenPenetrar);
			GenerateBuffOnDesiresBySceneInteractionsOnFemaleInverted(sceneInteractions, male, female, r);
		}

		public static void GenerateBuffOnFavorabilityReqOfInteractionBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnFavorabilityReqOfInteraction> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			ICollection enumValoresLimpiosObject = typeof(InterationReceivedType).GetEnumValoresLimpiosObject();
			ICollection enumValoresLimpiosObject2 = typeof(TriggeringBodyPart).GetEnumValoresLimpiosObject();
			ICollection enumValoresLimpiosObject3 = typeof(SensitiveBodyPart).GetEnumValoresLimpiosObject();
			foreach (InterationReceivedType item in enumValoresLimpiosObject)
			{
				foreach (TriggeringBodyPart item2 in enumValoresLimpiosObject2)
				{
					foreach (SensitiveBodyPart item3 in enumValoresLimpiosObject3)
					{
						mainArchivedInteractions.Peek(item2, item3, item, Emotion.pleasure, reachedMaxValue: false, out var interaction);
						float num = interaction.GetScoredAndAddedDamagePercentageDone(1f, GetPleasureDamageAddByDurationAndTimes(ref interaction, mainArchivedInteractions)) * GetEmoDamageMod(Emotion.pleasure);
						if (num > 0f)
						{
							float modByDamageDonePositive = GetModByDamageDonePositive(num, 110f, 1000f);
							float value = 1f / modByDamageDonePositive;
							BuffOnFavorabilityReqOfInteraction other = new BuffOnFavorabilityReqOfInteraction
							{
								interationReceivedType = item,
								fromPart = item2,
								toPart = item3,
								modifier = SimpleModifier.value,
								operation = Operation.mult,
								endHour = -1,
								value = value
							};
							AddOrStack(r, ref other);
							if (SucecionParaFavorabilityReq(item, out var saliente, out var estimulante))
							{
								BuffOnFavorabilityReqOfInteraction other2 = new BuffOnFavorabilityReqOfInteraction
								{
									interationReceivedType = saliente,
									fromPart = estimulante,
									toPart = item3,
									modifier = SimpleModifier.value,
									operation = Operation.mult,
									endHour = -1,
									value = value
								};
								AddOrStack(r, ref other2);
							}
						}
						mainArchivedInteractions.Peek(item2, item3, item, Emotion.rage, reachedMaxValue: false, out var interaction2);
						if (interaction2.damagePercentageDone * GetEmoDamageMod(Emotion.rage) > 0f)
						{
							float modByDamageDonePositive2 = GetModByDamageDonePositive(interaction2.damagePercentageDone, 110f, 1000f);
							BuffOnFavorabilityReqOfInteraction other3 = new BuffOnFavorabilityReqOfInteraction
							{
								interationReceivedType = item,
								fromPart = item2,
								toPart = item3,
								modifier = SimpleModifier.value,
								operation = Operation.mult,
								endHour = -1,
								value = modByDamageDonePositive2
							};
							AddOrStack(r, ref other3);
						}
					}
				}
			}
			ICharactersSceneInteractionsArchived mainArchivedInteractions2 = sceneInteractions.GetMainArchivedInteractions(female, male);
			foreach (InterationReceivedType item4 in enumValoresLimpiosObject)
			{
				if (!item4.TryInverse(out var interInversed))
				{
					continue;
				}
				foreach (TriggeringBodyPart item5 in enumValoresLimpiosObject2)
				{
					if (!item5.TryInverse(out var sensitiveBodyPart))
					{
						continue;
					}
					foreach (SensitiveBodyPart item6 in enumValoresLimpiosObject3)
					{
						if (item6.TryInverse(out var triggeringBodyPart2))
						{
							mainArchivedInteractions2.Peek(item5, item6, item4, Emotion.pleasure, reachedMaxValue: false, out var interaction3);
							if (interaction3.times > 0 && interaction3.duration > 0f)
							{
								float modByDamageDoneAndScorePositive = GetModByDamageDoneAndScorePositive(ref interaction3, mainArchivedInteractions2, 101f, 100f, GetEmoDamageMod(Emotion.pleasure));
								BuffOnFavorabilityReqOfInteraction other4 = new BuffOnFavorabilityReqOfInteraction
								{
									interationReceivedType = interInversed,
									fromPart = triggeringBodyPart2,
									toPart = sensitiveBodyPart,
									modifier = SimpleModifier.value,
									operation = Operation.mult,
									endHour = -1,
									value = 1f / modByDamageDoneAndScorePositive
								};
								AddOrStack(r, ref other4);
							}
						}
					}
				}
			}
		}

		public static void GenerateBuffOnInteractionBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnInteraction> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			ICollection enumValoresLimpiosObject = typeof(InterationReceivedType).GetEnumValoresLimpiosObject();
			ICollection enumValoresLimpiosObject2 = typeof(TriggeringBodyPart).GetEnumValoresLimpiosObject();
			ICollection enumValoresLimpiosObject3 = typeof(SensitiveBodyPart).GetEnumValoresLimpiosObject();
			foreach (InterationReceivedType item in enumValoresLimpiosObject)
			{
				foreach (TriggeringBodyPart item2 in enumValoresLimpiosObject2)
				{
					foreach (SensitiveBodyPart item3 in enumValoresLimpiosObject3)
					{
						mainArchivedInteractions.Peek(item2, item3, item, Emotion.pleasure, reachedMaxValue: false, out var interaction);
						if (interaction.isValid)
						{
							float modByDamageDoneAndScorePositive = GetModByDamageDoneAndScorePositive(ref interaction, mainArchivedInteractions, 110f, 500f);
							if (modByDamageDoneAndScorePositive != 1f)
							{
								BuffOnInteraction other = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pleasure,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = modByDamageDoneAndScorePositive
								};
								AddOrStack(r, ref other);
								BuffOnInteraction other2 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pleasure,
									modifier = InteractionModifier.gainIntervalExpand,
									operation = ProductOperation.mult,
									endHour = -1,
									value = Mathf.Lerp(1f, modByDamageDoneAndScorePositive, 0.5f)
								};
								AddOrStack(r, ref other2);
							}
						}
						if (interaction.isValid)
						{
							float modByDamageDoneAndScorePositive2 = GetModByDamageDoneAndScorePositive(ref interaction, mainArchivedInteractions, 110f, 500f);
							float num = 1f / modByDamageDoneAndScorePositive2;
							if (num != 1f)
							{
								BuffOnInteraction other3 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.fear,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = num
								};
								AddOrStack(r, ref other3);
							}
						}
						if (interaction.isValid)
						{
							float modByDamageDoneAndScorePositive3 = GetModByDamageDoneAndScorePositive(ref interaction, mainArchivedInteractions, 110f, 500f);
							float num2 = 1f / modByDamageDoneAndScorePositive3;
							if (num2 != 1f)
							{
								BuffOnInteraction other4 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.disappointment,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = num2
								};
								AddOrStack(r, ref other4);
							}
						}
						if (interaction.isValid)
						{
							float modByDamageDoneAndScorePositive4 = GetModByDamageDoneAndScorePositive(ref interaction, mainArchivedInteractions, 110f, 500f);
							float value = 1f / modByDamageDoneAndScorePositive4;
							if (modByDamageDoneAndScorePositive4 != 1f)
							{
								BuffOnInteraction other5 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pain,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = value
								};
								AddOrStack(r, ref other5);
								BuffOnInteraction other6 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pain,
									modifier = InteractionModifier.gainMaxIntervalPosition,
									operation = ProductOperation.mult,
									endHour = -1,
									value = Mathf.Lerp(1f, modByDamageDoneAndScorePositive4, 0.5f)
								};
								AddOrStack(r, ref other6);
							}
						}
						mainArchivedInteractions.Peek(item2, item3, item, Emotion.disappointment, reachedMaxValue: false, out var interaction2);
						if (interaction2.isValid)
						{
							float modByDamageDonePositive = GetModByDamageDonePositive(ref interaction2, 110f, 500f, GetEmoDamageMod(Emotion.disappointment));
							float value2 = 1f / modByDamageDonePositive;
							if (modByDamageDonePositive != 1f)
							{
								BuffOnInteraction other7 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.disappointment,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = modByDamageDonePositive
								};
								AddOrStack(r, ref other7);
								BuffOnInteraction other8 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pleasure,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = value2
								};
								AddOrStack(r, ref other8);
							}
						}
						mainArchivedInteractions.Peek(item2, item3, item, Emotion.fear, reachedMaxValue: false, out var interaction3);
						if (interaction3.isValid)
						{
							float modByDamageDonePositive2 = GetModByDamageDonePositive(ref interaction2, 110f, 500f, GetEmoDamageMod(Emotion.fear));
							if (modByDamageDonePositive2 != 1f)
							{
								BuffOnInteraction other9 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.fear,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = modByDamageDonePositive2
								};
								AddOrStack(r, ref other9);
							}
						}
						mainArchivedInteractions.Peek(item2, item3, item, Emotion.pain, reachedMaxValue: false, out var interaction4);
						if (interaction4.isValid)
						{
							float modByDamageDonePositive3 = GetModByDamageDonePositive(ref interaction4, 110f, 500f, GetEmoDamageMod(Emotion.pain));
							float num3 = 1f / modByDamageDonePositive3;
							if (modByDamageDonePositive3 != 1f)
							{
								BuffOnInteraction other10 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pain,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = modByDamageDonePositive3
								};
								AddOrStack(r, ref other10);
								BuffOnInteraction other11 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pleasure,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = num3
								};
								AddOrStack(r, ref other11);
								BuffOnInteraction other12 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pleasure,
									modifier = InteractionModifier.gainIntervalExpand,
									operation = ProductOperation.mult,
									endHour = -1,
									value = Mathf.Lerp(1f, num3, 0.5f)
								};
								AddOrStack(r, ref other12);
								BuffOnInteraction other13 = new BuffOnInteraction
								{
									interationReceivedType = item,
									fromPart = item2,
									toPart = item3,
									emotion = Emotion.pain,
									modifier = InteractionModifier.gainMinIntervalPosition,
									operation = ProductOperation.mult,
									endHour = -1,
									value = Mathf.Lerp(1f, num3, 0.5f)
								};
								AddOrStack(r, ref other13);
							}
						}
					}
				}
			}
			ICharactersSceneInteractionsArchived mainArchivedInteractions2 = sceneInteractions.GetMainArchivedInteractions(female, male);
			foreach (InterationReceivedType item4 in enumValoresLimpiosObject)
			{
				if (!item4.TryInverse(out var _))
				{
					continue;
				}
				foreach (TriggeringBodyPart item5 in enumValoresLimpiosObject2)
				{
					if (!item5.TryInverse(out var _))
					{
						continue;
					}
					foreach (SensitiveBodyPart item6 in enumValoresLimpiosObject3)
					{
						if (item6.TryInverse(out var _))
						{
							mainArchivedInteractions2.Peek(item5, item6, item4, Emotion.pleasure, reachedMaxValue: false, out var interaction5);
							if (interaction5.times > 0 && interaction5.duration > 0f)
							{
								float modByDamageDoneAndScorePositive5 = GetModByDamageDoneAndScorePositive(ref interaction5, mainArchivedInteractions2, 101f, 100f, GetEmoDamageMod(Emotion.pleasure));
								float value3 = 1f / modByDamageDoneAndScorePositive5;
								BuffOnInteraction other14 = new BuffOnInteraction
								{
									interationReceivedType = item4,
									fromPart = item5,
									toPart = item6,
									emotion = Emotion.fear,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = value3
								};
								AddOrStack(r, ref other14);
								BuffOnInteraction other15 = new BuffOnInteraction
								{
									interationReceivedType = item4,
									fromPart = item5,
									toPart = item6,
									emotion = Emotion.pain,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = value3
								};
								AddOrStack(r, ref other15);
								BuffOnInteraction other16 = new BuffOnInteraction
								{
									interationReceivedType = item4,
									fromPart = item5,
									toPart = item6,
									emotion = Emotion.disappointment,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = value3
								};
								AddOrStack(r, ref other16);
								BuffOnInteraction other17 = new BuffOnInteraction
								{
									interationReceivedType = item4,
									fromPart = item5,
									toPart = item6,
									emotion = Emotion.disappointment,
									modifier = InteractionModifier.damage,
									operation = ProductOperation.mult,
									endHour = -1,
									value = modByDamageDoneAndScorePositive5
								};
								AddOrStack(r, ref other17);
							}
						}
					}
				}
			}
		}

		public static void GenerateBuffOnEmotionTowardCharacterBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnEmotionTowardCharacter> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			float num = 0f;
			Emotion[] emotionsWithDefaultValueBuff = EmotionExt.emotionsWithDefaultValueBuff;
			foreach (Emotion emotion in emotionsWithDefaultValueBuff)
			{
				EmotionInteraction(mainArchivedInteractions, emotion, maxValue: false, out var interaction);
				float emoDamageMod = GetEmoDamageMod(emotion);
				if (emotion.IsGood())
				{
					if (interaction.isValid)
					{
						num += ((emotion == Emotion.pleasure) ? interaction.GetScoredAndAddedDamagePercentageDone(1f, GetPleasureDamageAddByDurationAndTimes(ref interaction, mainArchivedInteractions)) : interaction.damagePercentageDone) * emoDamageMod;
					}
				}
				else if (interaction.isValid)
				{
					num -= interaction.damagePercentageDone * emoDamageMod;
				}
				if (!emotion.IsGood())
				{
					BuffOnEmotionTowardCharacter other = new BuffOnEmotionTowardCharacter
					{
						towardID = male.ToString(),
						emotion = emotion,
						modifier = EmotionModifier.defaultValue,
						operation = Operation.add,
						endHour = now.DaysToBuffEndHour(1),
						value = interaction.damagePercentageDone * GetEmoDamageMod(emotion)
					};
					AddOrStack(r, ref other);
				}
			}
			if (num != 0f)
			{
				float addByDamageDone = GetAddByDamageDone(num, -10f, 20f, 1000f, -1000f);
				BuffOnEmotionTowardCharacter other2 = new BuffOnEmotionTowardCharacter
				{
					towardID = male.ToString(),
					emotion = Emotion.favorability,
					modifier = EmotionModifier.defaultValue,
					operation = Operation.add,
					endHour = -1,
					value = addByDamageDone
				};
				AddOrStack(r, ref other2);
			}
			EmotionInteraction(mainArchivedInteractions, Emotion.favorability, maxValue: false, out var interaction2);
			EmotionInteraction(mainArchivedInteractions, Emotion.favorability, maxValue: true, out var interaction3);
			float addByDamageDone2 = GetAddByDamageDone(interaction2.damagePercentageDone + interaction3.damagePercentageDone, -10f, 30f, 100f, -100f);
			if (addByDamageDone2 != 0f)
			{
				BuffOnEmotionTowardCharacter other3 = new BuffOnEmotionTowardCharacter
				{
					towardID = male.ToString(),
					emotion = Emotion.favorability,
					modifier = EmotionModifier.defaultValue,
					operation = Operation.add,
					endHour = -1,
					value = addByDamageDone2
				};
				AddOrStack(r, ref other3);
			}
		}

		public static void GenerateBuffOnHoleWearingWallsBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnHoleWearingWalls> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			BuffOnHoleWearingWalls other = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.vagWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vagWalls, 0.1f, 150f)
			};
			AddOrStack(r, ref other);
			BuffOnHoleWearingWalls other2 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.vagWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vagWalls, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other2);
			BuffOnHoleWearingWalls other3 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.vagWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vagWalls, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other3);
			BuffOnHoleWearingWalls other4 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.vagWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vagWalls, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other4);
			BuffOnHoleWearingWalls other5 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.anusWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anusWalls, 0.1f, 200f)
			};
			AddOrStack(r, ref other5);
			BuffOnHoleWearingWalls other6 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.anusWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anusWalls, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other6);
			BuffOnHoleWearingWalls other7 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.anusWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anusWalls, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other7);
			BuffOnHoleWearingWalls other8 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.anusWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anusWalls, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other8);
			BuffOnHoleWearingWalls other9 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.throatWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throatWalls, 0.1f, 25f)
			};
			AddOrStack(r, ref other9);
			BuffOnHoleWearingWalls other10 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.throatWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throatWalls, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other10);
			BuffOnHoleWearingWalls other11 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.throatWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throatWalls, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other11);
			BuffOnHoleWearingWalls other12 = new BuffOnHoleWearingWalls
			{
				toPart = SensitiveFemaleHoleWalls.throatWalls,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throatWalls, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other12);
		}

		public static void GenerateBuffOnHoleWearingBottomBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnHoleWearingBottom> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			BuffOnHoleWearingBottom other = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.vagBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vagBottom, 0.1f, 200f)
			};
			AddOrStack(r, ref other);
			BuffOnHoleWearingBottom other2 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.vagBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vagBottom, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other2);
			BuffOnHoleWearingBottom other3 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.vagBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vagBottom, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other3);
			BuffOnHoleWearingBottom other4 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.vagBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vagBottom, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other4);
			BuffOnHoleWearingBottom other5 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.anusBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anusBottom, 0.1f, 150f)
			};
			AddOrStack(r, ref other5);
			BuffOnHoleWearingBottom other6 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.anusBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anusBottom, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other6);
			BuffOnHoleWearingBottom other7 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.anusBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anusBottom, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other7);
			BuffOnHoleWearingBottom other8 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.anusBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anusBottom, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other8);
			BuffOnHoleWearingBottom other9 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.throatBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throatBottom, 0.1f, 25f)
			};
			AddOrStack(r, ref other9);
			BuffOnHoleWearingBottom other10 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.throatBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throatBottom, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other10);
			BuffOnHoleWearingBottom other11 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.throatBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throatBottom, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other11);
			BuffOnHoleWearingBottom other12 = new BuffOnHoleWearingBottom
			{
				toPart = SensitiveFemaleHoleBottom.throatBottom,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throatBottom, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other12);
		}

		public static void GenerateBuffOnHoleWearingMotionBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnHoleWearingMotion> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			BuffOnHoleWearingMotion other = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.vag,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vag, 0.1f, 150f)
			};
			AddOrStack(r, ref other);
			BuffOnHoleWearingMotion other2 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.vag,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vag, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other2);
			BuffOnHoleWearingMotion other3 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.vag,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vag, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other3);
			BuffOnHoleWearingMotion other4 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.vag,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.vag, 1f / 30f, 150f)
			};
			AddOrStack(r, ref other4);
			BuffOnHoleWearingMotion other5 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.anus,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anus, 0.1f, 200f)
			};
			AddOrStack(r, ref other5);
			BuffOnHoleWearingMotion other6 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.anus,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anus, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other6);
			BuffOnHoleWearingMotion other7 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.anus,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anus, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other7);
			BuffOnHoleWearingMotion other8 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.anus,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.anus, 1f / 30f, 200f)
			};
			AddOrStack(r, ref other8);
			BuffOnHoleWearingMotion other9 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.throat,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(1),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throat, 0.1f, 25f)
			};
			AddOrStack(r, ref other9);
			BuffOnHoleWearingMotion other10 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.throat,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(3),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throat, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other10);
			BuffOnHoleWearingMotion other11 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.throat,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = now.DaysToBuffEndHour(7),
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throat, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other11);
			BuffOnHoleWearingMotion other12 = new BuffOnHoleWearingMotion
			{
				toPart = SensitiveFemaleHole.throat,
				modifier = SimpleModifier.value,
				operation = AddOperation.add,
				endHour = -1,
				value = GetHoleWearing(mainArchivedInteractions, SensitiveBodyPart.throat, 1f / 30f, 25f)
			};
			AddOrStack(r, ref other12);
		}

		public static void GenerateBuffOnKarmaBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnKarma> r)
		{
		}

		public static void GenerateBuffOnEmotionAuraBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnEmotionAura> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			EmotionInteraction(mainArchivedInteractions, Emotion.pleasure, maxValue: false, out var interaction);
			EmotionInteraction(mainArchivedInteractions, Emotion.enjoyment, maxValue: false, out var interaction2);
			EmotionInteraction(mainArchivedInteractions, Emotion.relief, maxValue: false, out var interaction3);
			EmotionInteraction(mainArchivedInteractions, Emotion.favorability, maxValue: false, out var interaction4);
			EmotionInteraction(mainArchivedInteractions, Emotion.arousal, maxValue: false, out var interaction5);
			EmotionInteraction(mainArchivedInteractions, Emotion.rage, maxValue: false, out var interaction6);
			EmotionInteraction(mainArchivedInteractions, Emotion.pain, maxValue: false, out var interaction7);
			EmotionInteraction(mainArchivedInteractions, Emotion.disappointment, maxValue: false, out var interaction8);
			EmotionInteraction(mainArchivedInteractions, Emotion.fear, maxValue: false, out var interaction9);
			EmotionInteraction(mainArchivedInteractions, Emotion.disgust, maxValue: false, out var interaction10);
			float num = interaction.GetScoredAndAddedDamagePercentageDone(1f, GetPleasureDamageAddByDurationAndTimes(ref interaction, mainArchivedInteractions)) * GetEmoDamageMod(Emotion.pleasure);
			float num2 = interaction2.damagePercentageDone * GetEmoDamageMod(Emotion.enjoyment);
			float num3 = interaction3.damagePercentageDone * GetEmoDamageMod(Emotion.relief);
			float num4 = interaction4.damagePercentageDone * GetEmoDamageMod(Emotion.favorability);
			float num5 = interaction5.damagePercentageDone * GetEmoDamageMod(Emotion.arousal);
			float num6 = interaction6.damagePercentageDone * GetEmoDamageMod(Emotion.rage);
			float num7 = interaction7.damagePercentageDone * GetEmoDamageMod(Emotion.pain);
			float num8 = interaction8.damagePercentageDone * GetEmoDamageMod(Emotion.disappointment);
			float num9 = interaction9.damagePercentageDone * GetEmoDamageMod(Emotion.fear);
			float num10 = interaction10.damagePercentageDone * GetEmoDamageMod(Emotion.disgust);
			float num11 = num + num2 + num3 + num4 + num5;
			float num12 = num6 + num7 + num8 + num9 + num10;
			mainArchivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringIn, Emotion.pleasure, reachedMaxValue: false, out var interaction11);
			mainArchivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringOn, Emotion.pleasure, reachedMaxValue: false, out var interaction12);
			if (interaction12.isValid)
			{
				BuffOnEmotionAura other = new BuffOnEmotionAura
				{
					emotion = Emotion.pleasure,
					modifier = SimpleEmotionModifier.defaultValue,
					operation = Operation.add,
					endHour = -1,
					value = (float)interaction12.times / 20f
				};
				AddOrStack(r, ref other);
			}
			if (interaction11.isValid)
			{
				BuffOnEmotionAura other2 = new BuffOnEmotionAura
				{
					emotion = Emotion.pleasure,
					modifier = SimpleEmotionModifier.defaultValue,
					operation = Operation.add,
					endHour = -1,
					value = (float)interaction11.times / 10f
				};
				AddOrStack(r, ref other2);
			}
			float num13 = num12 - num11;
			float modByDamageDone = GetModByDamageDone(num13, 90f, 110f, 1000f, -1000f);
			if (num13 != 0f)
			{
				BuffOnEmotionAura other3 = new BuffOnEmotionAura
				{
					emotion = Emotion.disgust,
					modifier = SimpleEmotionModifier.gain,
					operation = Operation.mult,
					endHour = -1,
					value = modByDamageDone
				};
				AddOrStack(r, ref other3);
			}
		}

		public static void GenerateBuffOnEmotionBySceneInteractionsForFemales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnEmotion> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			foreach (Emotion item in typeof(Emotion).GetEnumValoresLimpiosObject())
			{
				EmotionInteraction(mainArchivedInteractions, item, maxValue: false, out var interaction);
				if (interaction.isValid)
				{
					float value = ((item == Emotion.pleasure) ? GetModByDamageDoneAndScorePositive(ref interaction, mainArchivedInteractions, 110f, 2000f, GetEmoDamageMod(item)) : GetModByDamageDonePositive(ref interaction, 110f, 2000f, GetEmoDamageMod(item)));
					BuffOnEmotion other = new BuffOnEmotion
					{
						emotion = item,
						modifier = EmotionModifier.gain,
						operation = Operation.mult,
						endHour = -1,
						value = value
					};
					AddOrStack(r, ref other);
				}
			}
			EmotionInteraction(mainArchivedInteractions, Emotion.pleasure, maxValue: false, out var interaction2);
			EmotionInteraction(mainArchivedInteractions, Emotion.enjoyment, maxValue: false, out var interaction3);
			EmotionInteraction(mainArchivedInteractions, Emotion.relief, maxValue: false, out var interaction4);
			EmotionInteraction(mainArchivedInteractions, Emotion.favorability, maxValue: false, out var interaction5);
			EmotionInteraction(mainArchivedInteractions, Emotion.arousal, maxValue: false, out var interaction6);
			EmotionInteraction(mainArchivedInteractions, Emotion.rage, maxValue: false, out var interaction7);
			EmotionInteraction(mainArchivedInteractions, Emotion.pain, maxValue: false, out var interaction8);
			EmotionInteraction(mainArchivedInteractions, Emotion.disappointment, maxValue: false, out var interaction9);
			EmotionInteraction(mainArchivedInteractions, Emotion.fear, maxValue: false, out var interaction10);
			EmotionInteraction(mainArchivedInteractions, Emotion.disgust, maxValue: false, out var interaction11);
			float num = interaction2.GetScoredAndAddedDamagePercentageDone(1f, GetPleasureDamageAddByDurationAndTimes(ref interaction2, mainArchivedInteractions)) * GetEmoDamageMod(Emotion.pleasure);
			float num2 = interaction3.damagePercentageDone * GetEmoDamageMod(Emotion.enjoyment);
			float num3 = interaction4.damagePercentageDone * GetEmoDamageMod(Emotion.relief);
			float num4 = interaction5.damagePercentageDone * GetEmoDamageMod(Emotion.favorability);
			float num5 = interaction6.damagePercentageDone * GetEmoDamageMod(Emotion.arousal);
			float num6 = interaction7.damagePercentageDone * GetEmoDamageMod(Emotion.rage);
			float num7 = interaction8.damagePercentageDone * GetEmoDamageMod(Emotion.pain);
			float num8 = interaction9.damagePercentageDone * GetEmoDamageMod(Emotion.disappointment);
			float num9 = interaction10.damagePercentageDone * GetEmoDamageMod(Emotion.fear);
			float num10 = interaction11.damagePercentageDone * GetEmoDamageMod(Emotion.disgust);
			float num11 = num + num2 + num3 + num4 + num5;
			float num12 = num6 + num7 + num8 + num9 + num10;
			float num13 = num - num12;
			float num14 = num2 - num12;
			float num15 = num3 - num12;
			float num16 = num4 - num12;
			float num17 = num5 - num12;
			float num18 = num6 - num11;
			float num19 = num7 - num11;
			float num20 = num8 - num11;
			float num21 = num9 - num11;
			float num22 = num10 - num11;
			if (num13 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.pleasure, num13, r);
			}
			if (num14 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.enjoyment, num14, r);
			}
			if (num15 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.relief, num15, r);
			}
			if (num16 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.favorability, num16, r);
			}
			if (num17 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.arousal, num17, r);
			}
			if (num18 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.rage, num18, r);
			}
			if (num19 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.pain, num19, r);
			}
			if (num20 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.disappointment, num20, r);
			}
			if (num21 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.fear, num21, r);
			}
			if (num22 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.disgust, num22, r);
			}
			Emotion[] emotionsWithDefaultValueBuff = EmotionExt.emotionsWithDefaultValueBuff;
			foreach (Emotion emotion2 in emotionsWithDefaultValueBuff)
			{
				if (!emotion2.IsGood())
				{
					EmotionInteraction(mainArchivedInteractions, emotion2, maxValue: false, out var interaction12);
					float emoDamageMod = GetEmoDamageMod(emotion2);
					BuffOnEmotion other2 = new BuffOnEmotion
					{
						emotion = emotion2,
						modifier = EmotionModifier.defaultValue,
						operation = Operation.add,
						endHour = now.DaysToBuffEndHour(1),
						value = interaction12.damagePercentageDone * emoDamageMod * 0.2f
					};
					AddOrStack(r, ref other2);
					BuffOnEmotion other3 = new BuffOnEmotion
					{
						emotion = emotion2,
						modifier = EmotionModifier.defaultValue,
						operation = Operation.add,
						endHour = now.DaysToBuffEndHour(3),
						value = interaction12.damagePercentageDone * emoDamageMod * 0.1f
					};
					AddOrStack(r, ref other3);
				}
			}
			EmotionInteraction(mainArchivedInteractions, Emotion.pleasure, maxValue: true, out var interaction13);
			if (interaction13.isValid)
			{
				BuffOnEmotion other4 = new BuffOnEmotion
				{
					emotion = Emotion.arousal,
					modifier = EmotionModifier.defaultValue,
					operation = Operation.add,
					endHour = -1,
					value = (float)interaction13.times * 0.1f
				};
				BuffOnEmotion other5 = new BuffOnEmotion
				{
					emotion = Emotion.arousal,
					modifier = EmotionModifier.defaultValue,
					operation = Operation.add,
					endHour = now.DaysToBuffEndHour(1),
					value = (float)interaction13.times * 0.2f
				};
				AddOrStack(r, ref other4);
				AddOrStack(r, ref other5);
			}
			static void GenerateGainBuffandAdd(Emotion emo, float score, IReadOnlyDictionary<ITuple, BuffOnEmotion> dicc)
			{
				if (emo.IsFemale())
				{
					BuffOnEmotion other6 = new BuffOnEmotion
					{
						emotion = emo,
						modifier = EmotionModifier.gain,
						operation = Operation.mult,
						endHour = -1,
						value = GetModByDamageDone(score, 90f, 110f, 2000f, -2000f)
					};
					AddOrStack(dicc, ref other6);
				}
			}
		}

		public static void GenerateBuffOnEmotionAuraBySceneInteractionsForMales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnEmotionAura> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			EmotionInteraction(mainArchivedInteractions, Emotion.pleasure, maxValue: false, out var interaction);
			EmotionInteraction(mainArchivedInteractions, Emotion.enjoyment, maxValue: false, out var interaction2);
			EmotionInteraction(mainArchivedInteractions, Emotion.relief, maxValue: false, out var interaction3);
			EmotionInteraction(mainArchivedInteractions, Emotion.favorability, maxValue: false, out var interaction4);
			EmotionInteraction(mainArchivedInteractions, Emotion.arousal, maxValue: false, out var interaction5);
			EmotionInteraction(mainArchivedInteractions, Emotion.rage, maxValue: false, out var interaction6);
			EmotionInteraction(mainArchivedInteractions, Emotion.pain, maxValue: false, out var interaction7);
			EmotionInteraction(mainArchivedInteractions, Emotion.disappointment, maxValue: false, out var interaction8);
			EmotionInteraction(mainArchivedInteractions, Emotion.fear, maxValue: false, out var interaction9);
			EmotionInteraction(mainArchivedInteractions, Emotion.disgust, maxValue: false, out var interaction10);
			float num = interaction.GetScoredAndAddedDamagePercentageDone(1f, GetPleasureDamageAddByDurationAndTimes(ref interaction, mainArchivedInteractions)) * GetEmoDamageMod(Emotion.pleasure);
			float num2 = interaction2.damagePercentageDone * GetEmoDamageMod(Emotion.enjoyment);
			float num3 = interaction3.damagePercentageDone * GetEmoDamageMod(Emotion.relief);
			float num4 = interaction4.damagePercentageDone * GetEmoDamageMod(Emotion.favorability);
			float num5 = interaction5.damagePercentageDone * GetEmoDamageMod(Emotion.arousal);
			float num6 = interaction6.damagePercentageDone * GetEmoDamageMod(Emotion.rage);
			float num7 = interaction7.damagePercentageDone * GetEmoDamageMod(Emotion.pain);
			float num8 = interaction8.damagePercentageDone * GetEmoDamageMod(Emotion.disappointment);
			float num9 = interaction9.damagePercentageDone * GetEmoDamageMod(Emotion.fear);
			float num10 = interaction10.damagePercentageDone * GetEmoDamageMod(Emotion.disgust);
			float num11 = num + num2 + num3 + num4 + num5;
			float num12 = num6 + num7 + num8 + num9 + num10;
			float num13 = num - num12;
			float num14 = num2 - num12;
			float num15 = num3 - num12;
			float num16 = num4 - num12;
			float num17 = num5 - num12;
			float num18 = num6 - num11;
			float num19 = num7 - num11;
			float num20 = num8 - num11;
			float num21 = num9 - num11;
			float num22 = num10 - num11;
			if (num13 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.pleasure, num13, r);
			}
			if (num14 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.enjoyment, num14, r);
			}
			if (num15 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.relief, num15, r);
			}
			if (num16 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.favorability, num16, r);
			}
			if (num17 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.arousal, num17, r);
			}
			if (num18 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.rage, num18, r);
			}
			if (num19 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.pain, num19, r);
			}
			if (num20 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.disappointment, num20, r);
			}
			if (num21 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.fear, num21, r);
			}
			if (num22 != 0f)
			{
				GenerateGainBuffandAdd(Emotion.disgust, num22, r);
			}
			static void GenerateGainBuffandAdd(Emotion emo, float score, IReadOnlyDictionary<ITuple, BuffOnEmotionAura> dicc)
			{
				if (emo.IsFemale())
				{
					BuffOnEmotionAura other = new BuffOnEmotionAura
					{
						emotion = emo,
						modifier = SimpleEmotionModifier.gain,
						operation = Operation.mult,
						endHour = -1,
						value = GetModByDamageDone(score, 90f, 110f, 2000f, -2000f)
					};
					AddOrStack(dicc, ref other);
				}
			}
		}

		public static void GenerateBuffOnKarmaBySceneInteractionsForMales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnKarma> r)
		{
		}

		public static void GenerateBuffOnEmotionBySceneInteractionsForMales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnEmotion> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			mainArchivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringIn, Emotion.All, reachedMaxValue: false, out var interaction);
			mainArchivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false, out var interaction2);
			int num = interaction.times + interaction2.times;
			if (num > 0)
			{
				float modByTimesPositive = GetModByTimesPositive(num, 125f, 100f);
				BuffOnEmotion other = new BuffOnEmotion
				{
					emotion = Emotion.disgust,
					modifier = EmotionModifier.gain,
					operation = Operation.mult,
					endHour = -1,
					value = 1f / modByTimesPositive
				};
				AddOrStack(r, ref other);
			}
			GenerateGainBySexOrganAndAdd(mainArchivedInteractions, TriggeringBodyPart.penis, r);
			static void GenerateGainBySexOrganAndAdd(ICharactersSceneInteractionsArchived archivedInteractions, TriggeringBodyPart organ, IReadOnlyDictionary<ITuple, BuffOnEmotion> dicc)
			{
				archivedInteractions.Peek(organ, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.All, reachedMaxValue: false, out var interaction3);
				if (interaction3.isValid)
				{
					float value = 1f / (GetEmoDamageMod(Emotion.pleasure) * GetModByDamageDonePositive(interaction3.GetScoredAndAddedDamagePercentageDone(1f, GetPleasureDamageAddByDurationAndTimes(ref interaction3, archivedInteractions)), 110f, 1000f));
					BuffOnEmotion other2 = new BuffOnEmotion
					{
						emotion = Emotion.pleasure,
						modifier = EmotionModifier.gain,
						operation = Operation.mult,
						endHour = -1,
						value = value
					};
					AddOrStack(dicc, ref other2);
				}
			}
		}

		public static void GenerateBuffOnEyacTimesBySceneInteractionsForMales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnEyaculationTimes> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			mainArchivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringIn, Emotion.All, reachedMaxValue: false, out var interaction);
			mainArchivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false, out var interaction2);
			int num = interaction.times + interaction2.times;
			if (num > 0)
			{
				float modByTimesPositive = GetModByTimesPositive(num, 125f, 100f);
				BuffOnEyaculationTimes other = new BuffOnEyaculationTimes
				{
					modifier = SimpleModifier.value,
					operation = ProductOperation.mult,
					endHour = -1,
					value = modByTimesPositive
				};
				AddOrStack(r, ref other);
			}
		}

		public static void GenerateBuffOnEyacAmountBySceneInteractionsForMales(ISceneInteractions sceneInteractions, Guid male, Guid female, bool sceneAborted, DateTime now, IReadOnlyDictionary<ITuple, BuffOnEyaculationAmount> r)
		{
			ICharactersSceneInteractionsArchived mainArchivedInteractions = sceneInteractions.GetMainArchivedInteractions(male, female);
			mainArchivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringIn, Emotion.All, reachedMaxValue: false, out var interaction);
			mainArchivedInteractions.Peek(TriggeringBodyPart.semen, SensitiveBodyPart.All, InterationReceivedType.pouringOn, Emotion.All, reachedMaxValue: false, out var interaction2);
			int num = interaction.times + interaction2.times;
			if (num > 0)
			{
				float modByTimesPositive = GetModByTimesPositive(num, 125f, 100f);
				BuffOnEyaculationAmount other = new BuffOnEyaculationAmount
				{
					modifier = SimpleModifier.value,
					operation = ProductOperation.mult,
					endHour = -1,
					value = modByTimesPositive
				};
				AddOrStack(r, ref other);
			}
		}

		private static float GetHoleWearing(ICharactersSceneInteractionsArchived archivedInteractions, SensitiveBodyPart hole, float maxValue, float maxDamageDone)
		{
			ICollection enumValoresLimpiosObject = typeof(IntercouseInterationReceivedType).GetEnumValoresLimpiosObject();
			float num = 0f;
			foreach (InterationReceivedType item in enumValoresLimpiosObject)
			{
				archivedInteractions.Peek(TriggeringBodyPart.All, hole, item, Emotion.pain, reachedMaxValue: false, out var interaction);
				num += interaction.damagePercentageDone;
			}
			return GetAddByDamageDonePositive(num, maxValue, maxDamageDone);
		}

		private static void EmotionInteraction(ICharactersSceneInteractions archivedInteractions, Emotion emo, bool maxValue, out Interaction interaction)
		{
			archivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, emo, maxValue, out interaction);
		}

		private static void AddOrStack<TKey, TBuff>(IReadOnlyDictionary<TKey, TBuff> dicc2, ref TBuff other) where TKey : struct, ITuple where TBuff : IIdentifiableBuff<TKey>, IFloatValuableBuff, IStackableBuff<TBuff>, IPrintableBuff, IContextValidableBuff
		{
			Dictionary<TKey, TBuff> dictionary = dicc2 as Dictionary<TKey, TBuff>;
			if (other.buffValue != 0f && other.isContextValid)
			{
				if (dictionary.TryGetValue(other.valueId, out var value))
				{
					value.StackToSelf(ref other);
					dictionary[other.valueId] = value;
				}
				else if (other.ValueIsValid())
				{
					dictionary.Add(other.valueId, other);
				}
			}
		}

		[Obsolete("ahora se debe cargar un diccionario , entonces pueden haber collisiones", true)]
		private static void OnlyAdd<TKey, TBuff>(IReadOnlyDictionary<TKey, TBuff> dicc2, ref TBuff other) where TKey : struct, ITuple where TBuff : IIdentifiableBuff<TKey>, IFloatValuableBuff, IStackableBuff<TBuff>
		{
			Dictionary<TKey, TBuff> dictionary = dicc2 as Dictionary<TKey, TBuff>;
			if (other.buffValue == 0f)
			{
				if (dictionary.ContainsKey(other.valueId))
				{
					Debug.LogError("Diccionario ya tiene id: " + other.valueId);
				}
			}
			else
			{
				dictionary.Add(other.valueId, other);
			}
		}

		private static void AddOrStack<TBuff>(IReadOnlyDictionary<ITuple, TBuff> dicc2, ref TBuff other) where TBuff : IIdentifiableBuff, IFloatValuableBuff, IStackableBuff<TBuff>, IPrintableBuff, IContextValidableBuff
		{
			Dictionary<ITuple, TBuff> dictionary = dicc2 as Dictionary<ITuple, TBuff>;
			if (other.buffValue != 0f && other.isContextValid)
			{
				ITuple id = other.id;
				if (dictionary.TryGetValue(id, out var value))
				{
					value.StackToSelf(ref other);
					dictionary[id] = value;
				}
				else if (other.ValueIsValid())
				{
					dictionary.Add(id, other);
				}
			}
		}

		[Obsolete("ahora se debe cargar un diccionario , entonces pueden haber collisiones", true)]
		private static void OnlyAdd<TBuff>(IReadOnlyDictionary<ITuple, TBuff> dicc2, ref TBuff other) where TBuff : IIdentifiableBuff, IFloatValuableBuff, IStackableBuff<TBuff>
		{
			Dictionary<ITuple, TBuff> dictionary = dicc2 as Dictionary<ITuple, TBuff>;
			ITuple id = other.id;
			if (other.buffValue == 0f)
			{
				if (dictionary.ContainsKey(id))
				{
					Debug.LogError("Diccionario ya tiene id: " + other.id);
				}
			}
			else
			{
				dictionary.Add(id, other);
			}
		}
	}
}
