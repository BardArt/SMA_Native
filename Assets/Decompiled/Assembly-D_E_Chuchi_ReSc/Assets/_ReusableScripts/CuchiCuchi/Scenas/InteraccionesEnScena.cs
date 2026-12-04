using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Scenas.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scenas
{
	public class InteraccionesEnScena : Singleton<InteraccionesEnScena>, ISceneInteractions
	{
		internal delegate void OnInteractionCompletedHandler(InteraccionesEntreCharacters interaccionesEntreCharacters, (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, Interaccion interaccion, Guid estimulo, ref EmocionesHumanasValues emocionesHumanasValues);

		internal delegate void OnCombinationHandler(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) combination, Interaccion interaction, Interaccion result);

		[Serializable]
		public class InteraccionesEntreCharacters
		{
			[Serializable]
			public class BufferedInteraccion : ICharactersSceneInteractions
			{
				private InteraccionesEntreCharacters m_self;

				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Guid> m_bindedEstimuloIDDeKey = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Guid>();

				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Guid> m_lastBindedEstimuloIDDeKey = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Guid>();

				private Dictionary<Guid, int> m_cantidadDeUsosActualesDeEstimuloID = new Dictionary<Guid, int>();

				[SerializeField]
				private List<Interaccion> m_buffered = new List<Interaccion>();

				[SerializeField]
				private List<float> m_inactiveTimes = new List<float>();

				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> m_singleBufferedDeKeyCombinations = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion>();

				[Obsolete]
				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), HashSet<Interaccion>> m_allBufferedDeKeyCombinations = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), HashSet<Interaccion>>();

				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> m_bufferedDeKey = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion>();

				public event OnInteractionHandler onInteraction;

				public event OnInteractionStackHandler onStackingInteraction;

				public event OnInteractionStackHandler onInteractionStacked;

				public BufferedInteraccion(InteraccionesEntreCharacters self)
				{
					m_self = self;
				}

				internal bool IsBuffered((TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, out Interaccion interaccion)
				{
					return m_bufferedDeKey.TryGetValue(key, out interaccion);
				}

				internal void FlagTimeOut(HashSet<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool)> frameInteraccion)
				{
					for (int num = m_buffered.Count - 1; num >= 0; num--)
					{
						m_inactiveTimes[num] = 1.7014117E+38f;
					}
					frameInteraccion?.Clear();
				}

				internal void RemoveTimeOut(IReadOnlyCollection<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool)> frameInteraccion, InteraccionesEntreCharacters owner, OnInteractionCompletedHandler onRemoved)
				{
					for (int num = m_buffered.Count - 1; num >= 0; num--)
					{
						Interaccion interaccion = m_buffered[num];
						float num2 = m_inactiveTimes[num];
						(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = (interaccion.toReport.fromPart, interaccion.toReport.toPart, interaccion.toReport.interationReceivedType, interaccion.toReport.emotion, interaccion.toReport.triggerMaxValue);
						bool num3 = !frameInteraccion.Contains(key);
						if (num3)
						{
							m_inactiveTimes[num] = num2 + Time.deltaTime;
						}
						else
						{
							m_inactiveTimes[num] = 0f;
						}
						if (num3 && num2 > 0.3333f)
						{
							Guid key2 = m_bindedEstimuloIDDeKey[key];
							m_inactiveTimes.RemoveAt(num);
							m_buffered.RemoveAt(num);
							m_bufferedDeKey.Remove(key);
							m_bindedEstimuloIDDeKey.Remove(key);
							m_lastBindedEstimuloIDDeKey.AddOrReplase(key, key2);
							if (m_cantidadDeUsosActualesDeEstimuloID.Plus(ref key2, -1) <= 0)
							{
								m_cantidadDeUsosActualesDeEstimuloID.Remove(key2);
							}
							RemoveKeyConbinationsToSingle(interaccion, ref key, m_singleBufferedDeKeyCombinations, m_self.m_owner.m_poolDeInteracciones);
							onRemoved?.Invoke(owner, key, interaccion, key2, ref m_self.emocionesHumanasValues);
							m_self.m_owner.m_poolDeInteracciones.ReturnItem(interaccion);
						}
					}
				}

				private void UsarActualEstimuloID0Revivir(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, ref Guid EstimuloId)
				{
					if (m_lastBindedEstimuloIDDeKey.TryGetValue(key, out var value) && m_cantidadDeUsosActualesDeEstimuloID.TryGetValue(value, out var value2) && value2 > 0)
					{
						EstimuloId = value;
					}
				}

				internal void Add(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, Interaccion nueva, ref Guid EstimuloId)
				{
					if (m_bufferedDeKey.TryAdd(key, nueva))
					{
						UsarActualEstimuloID0Revivir(ref key, ref EstimuloId);
						m_buffered.Add(nueva);
						m_inactiveTimes.Add(0f);
						m_bindedEstimuloIDDeKey.AddOrReplase(key, EstimuloId);
						m_cantidadDeUsosActualesDeEstimuloID.Plus(ref EstimuloId, 1);
						AddKeyConbinationsToSingle(nueva, ref key, ref EstimuloId, m_singleBufferedDeKeyCombinations, null, canAddTimes: false, fixStartTime: false, m_self.m_owner.m_poolDeInteracciones, null);
						this.onInteraction?.Invoke(ref nueva.toReport, this);
					}
				}

				internal void StackDuplicated(ICalculoDeEstimuloBuffeador calculo, Interaccion existente, Interaccion nueva, ref UmbralBasico.Estado estado, int cantidadDePartesEstimuladas)
				{
					this.onStackingInteraction?.Invoke(ref existente.toReport, this);
					existente.canProduceBuff &= calculo?.canProduceBuff ?? true;
					existente.toReport.times = existente.toReport.times + 1;
					existente.toReport.stacks = existente.toReport.stacks + 1;
					existente.toReport.emotionAtMaxValueTimes = (existente.toReport.emotionAtMaxValue ? (existente.toReport.emotionAtMaxValueTimes + 1) : existente.toReport.emotionAtMaxValueTimes);
					existente.toReport.triggerMaxValueTimes = (existente.toReport.triggerMaxValue ? (existente.toReport.triggerMaxValueTimes + 1) : existente.toReport.triggerMaxValueTimes);
					existente.toReport.damagePercentageDone += estado.estimulacionGeneradaEnFrame / (float)cantidadDePartesEstimuladas;
					existente.toReport.overshootOrUndershootTotal += estado.offsetMod;
					existente.toReport.damageScoreTotal += estado.spotScore.SpotScoreToWeight();
					(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = existente.GetKey();
					Guid EstimuloID = m_bindedEstimuloIDDeKey[key];
					AddKeyConbinationsToSingle(nueva, ref key, ref EstimuloID, m_singleBufferedDeKeyCombinations, null, canAddTimes: false, fixStartTime: false, m_self.m_owner.m_poolDeInteracciones, null);
					this.onInteractionStacked?.Invoke(ref existente.toReport, this);
				}

				internal void Stack(ICalculoDeEstimuloBuffeador calculo, Interaccion existente, Interaccion nueva, ref UmbralBasico.Estado estado, int cantidadDePartesEstimuladas)
				{
					this.onStackingInteraction?.Invoke(ref existente.toReport, this);
					existente.canProduceBuff &= calculo?.canProduceBuff ?? true;
					existente.toReport.times = existente.toReport.times + 1;
					existente.toReport.stacks = existente.toReport.stacks + 1;
					existente.toReport.endTime = m_self.m_owner.sceneTime;
					existente.toReport.endFrame = m_self.m_owner.sceneFrames;
					existente.toReport.emotionAtMaxValueTimes = (existente.toReport.emotionAtMaxValue ? (existente.toReport.emotionAtMaxValueTimes + 1) : existente.toReport.emotionAtMaxValueTimes);
					existente.toReport.triggerMaxValueTimes = (existente.toReport.triggerMaxValue ? (existente.toReport.triggerMaxValueTimes + 1) : existente.toReport.triggerMaxValueTimes);
					existente.toReport.damagePercentageDone += estado.estimulacionGeneradaEnFrame / (float)cantidadDePartesEstimuladas;
					existente.toReport.overshootOrUndershootTotal += estado.offsetMod;
					existente.toReport.damageScoreTotal += estado.spotScore.SpotScoreToWeight();
					(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = existente.GetKey();
					Guid EstimuloID = m_bindedEstimuloIDDeKey[key];
					AddKeyConbinationsToSingle(nueva, ref key, ref EstimuloID, m_singleBufferedDeKeyCombinations, null, canAddTimes: false, fixStartTime: false, m_self.m_owner.m_poolDeInteracciones, null);
					this.onInteractionStacked?.Invoke(ref existente.toReport, this);
				}

				public void Clear()
				{
					for (int i = 0; i < m_buffered.Count; i++)
					{
						m_self.m_owner.m_poolDeInteracciones.ReturnItem(m_buffered[i]);
					}
					m_buffered.Clear();
					m_bufferedDeKey.Clear();
					m_inactiveTimes.Clear();
					m_allBufferedDeKeyCombinations.Clear();
					foreach (KeyValuePair<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> singleBufferedDeKeyCombination in m_singleBufferedDeKeyCombinations)
					{
						m_self.m_owner.m_poolDeInteracciones.ReturnItem(singleBufferedDeKeyCombination.Value);
					}
					m_singleBufferedDeKeyCombinations.Clear();
				}

				public IReadOnlyList<Interaction> Peek()
				{
					return m_buffered.Select((Interaccion i) => i.toReport).ToArray();
				}

				internal void Peek(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue, out Interaccion interaction)
				{
					if (m_singleBufferedDeKeyCombinations.TryGetValue((fromPart, toPart, interationReceivedType, emotion, reachedMaxValue), out var value))
					{
						interaction = value;
					}
					else
					{
						interaction = null;
					}
				}

				public void Peek(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue, out Interaction interaction)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction2);
					interaction = interaction2?.toReport ?? default(Interaction);
				}

				public int PeekTimes(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.times ?? 0;
				}

				public bool PeekIsValid(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.isValid ?? false;
				}

				public int PeekEndFrame(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.endFrame ?? 0;
				}

				public int PeekStartFrame(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.startFrame ?? 0;
				}

				public float PeekDuration(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.duration ?? 0f;
				}

				public float PeekDamagePercentageDone(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.damagePercentageDone ?? 0f;
				}

				[Obsolete("", true)]
				public IReadOnlyList<Interaction> PeekMany(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					if (fromPart != TriggeringBodyPart.All && toPart != SensitiveBodyPart.All && interationReceivedType != InterationReceivedType.All && emotion != Emotion.All)
					{
						Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaction interaction);
						return new Interaction[1] { interaction };
					}
					(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = (fromPart, toPart, interationReceivedType, emotion, reachedMaxValue);
					if (m_allBufferedDeKeyCombinations.TryGetValue(key, out var value))
					{
						return value.Select((Interaccion i) => i.toReport).ToArray();
					}
					return Array.Empty<Interaction>();
				}
			}

			[Serializable]
			public class Stacked : ICharactersSceneInteractionsArchived, ICharactersSceneInteractionsClearable, ICharactersSceneInteractions
			{
				private InteraccionesEntreCharacters m_self;

				private OnCombinationHandler m_onCombination;

				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Guid> m_lastEstimuloIDDeCombinacion = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Guid>();

				[SerializeField]
				private List<Interaccion> m_stackedEDITOR = new List<Interaccion>();

				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> m_singleStackedDeKeyCombinations = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion>();

				[Obsolete]
				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), HashSet<Interaccion>> m_allStackedDeKeyCombinations = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), HashSet<Interaccion>>();

				private Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> m_stackedDeKey = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion>();

				private Dictionary<(Emotion, EmotionPercentageRange, Emotion, EmotionPercentageRange), EmotionDamagePair> m_stackedEmotionDamagePairs = new Dictionary<(Emotion, EmotionPercentageRange, Emotion, EmotionPercentageRange), EmotionDamagePair>();

				public event OnInteractionHandler onInteraction;

				public event OnInteractionStackHandler onStackingInteraction;

				public event OnInteractionStackHandler onInteractionStacked;

				internal event OnCombinationHandler onCombination;

				public Stacked(InteraccionesEntreCharacters self)
				{
					m_self = self;
					m_onCombination = CallOnCombinationEvent;
				}

				private void CallOnCombinationEvent(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) combination, Interaccion interaction, Interaccion result)
				{
					m_self.m_owner.CallOnCombinationEvent(ref combination, interaction, result, m_self, this);
					this.onCombination?.Invoke(ref combination, interaction, result);
				}

				internal bool IsStacked((TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, out Interaccion interaccion)
				{
					return m_stackedDeKey.TryGetValue(key, out interaccion);
				}

				public void Clear()
				{
					foreach (Interaccion value in m_stackedDeKey.Values)
					{
						m_self.m_owner.m_poolDeInteracciones.ReturnItem(value);
					}
					m_stackedDeKey.Clear();
					m_allStackedDeKeyCombinations.Clear();
					m_stackedEmotionDamagePairs.Clear();
					foreach (KeyValuePair<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> singleStackedDeKeyCombination in m_singleStackedDeKeyCombinations)
					{
						m_self.m_owner.m_poolDeInteracciones.ReturnItem(singleStackedDeKeyCombination.Value);
					}
					m_singleStackedDeKeyCombinations.Clear();
				}

				internal bool Add((TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, Interaccion interaccion)
				{
					if (m_stackedDeKey.TryAdd(key, interaccion))
					{
						return true;
					}
					return false;
				}

				internal void Stack(Interaccion stackedInteraccion, Interaccion buffered, ref Guid EstimuloIDBindedToIK, ref EmocionesHumanasValues emocionesHumanasValues)
				{
					this.onInteraction?.Invoke(ref buffered.toReport, this);
					this.onStackingInteraction?.Invoke(ref stackedInteraccion.toReport, this);
					stackedInteraccion.StackOnMe(buffered, addTimes: true, fixStartTime: true);
					if (emocionesHumanasValues.loaded)
					{
						Emotion emotion = buffered.toReport.emotion;
						float emoValue = EmotionMod(emotion, ref emocionesHumanasValues) * 100f;
						EmotionPercentageRange range = GetRange(emoValue, buffered.toReport.triggerMaxValue);
						float damagePercentageDone = buffered.toReport.damagePercentageDone;
						float damageScoreTotal = buffered.toReport.damageScoreTotal;
						for (int i = 0; i < EmotionExt.femaleEmotions.Length; i++)
						{
							Emotion emotion2 = EmotionExt.femaleEmotions[i];
							float emoValue2 = EmotionMod(emotion2, ref emocionesHumanasValues) * 100f;
							EmotionPercentageRange range2 = GetRange(emoValue2, triggerMaxValue: false);
							EmotionDamagePair Other = new EmotionDamagePair
							{
								main = emotion,
								mainRange = range,
								secondary = emotion2,
								secondaryRange = range2,
								times = 1,
								damagePercentageTotal = damagePercentageDone,
								damageScoreTotal = damageScoreTotal
							};
							(Emotion, EmotionPercentageRange, Emotion, EmotionPercentageRange) key = (emotion, range, emotion2, range2);
							if (!m_stackedEmotionDamagePairs.TryGetValue(key, out var value))
							{
								m_stackedEmotionDamagePairs.Add(key, Other);
								continue;
							}
							value.StackToSelf(ref Other);
							m_stackedEmotionDamagePairs[key] = value;
						}
					}
					(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key2 = buffered.GetKey();
					AddKeyConbinationsToSingle(buffered, ref key2, ref EstimuloIDBindedToIK, m_singleStackedDeKeyCombinations, m_lastEstimuloIDDeCombinacion, canAddTimes: true, fixStartTime: true, m_self.m_owner.m_poolDeInteracciones, m_onCombination);
					this.onInteractionStacked?.Invoke(ref stackedInteraccion.toReport, this);
				}

				public IReadOnlyList<Interaction> Peek()
				{
					return m_stackedDeKey.Values.Select((Interaccion i) => i.toReport).ToArray();
				}

				[Obsolete("", true)]
				public IList<Interaction> Get()
				{
					List<Interaction> result = m_stackedDeKey.Values.Select((Interaccion i) => i.toReport).ToList();
					Clear();
					return result;
				}

				internal void Peek(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue, out Interaccion interaction)
				{
					if (m_singleStackedDeKeyCombinations.TryGetValue((fromPart, toPart, interationReceivedType, emotion, reachedMaxValue), out var value))
					{
						interaction = value;
					}
					else
					{
						interaction = null;
					}
				}

				public void Peek(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue, out Interaction interaction)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction2);
					interaction = interaction2?.toReport ?? default(Interaction);
				}

				public int PeekTimes(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.times ?? 0;
				}

				public float PeekDuration(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.duration ?? 0f;
				}

				public float PeekDamagePercentageDone(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.damagePercentageDone ?? 0f;
				}

				public bool PeekIsValid(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.isValid ?? false;
				}

				public int PeekEndFrame(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.endFrame ?? 0;
				}

				public int PeekStartFrame(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaccion interaction);
					return interaction?.toReport.startFrame ?? 0;
				}

				public int PeekTriggeringBodyPartCount(SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					int num = 0;
					foreach (TriggeringBodyPart item in typeof(TriggeringBodyPart).GetEnumValoresLimpiosObject())
					{
						if (m_singleStackedDeKeyCombinations.ContainsKey((item, toPart, interationReceivedType, emotion, reachedMaxValue)))
						{
							num++;
						}
					}
					return num;
				}

				public int PeekSensitiveBodyPartCount(TriggeringBodyPart fromPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					int num = 0;
					foreach (SensitiveBodyPart item in typeof(SensitiveBodyPart).GetEnumValoresLimpiosObject())
					{
						if (m_singleStackedDeKeyCombinations.ContainsKey((fromPart, item, interationReceivedType, emotion, reachedMaxValue)))
						{
							num++;
						}
					}
					return num;
				}

				public int PeekInterationReceivedTypeCount(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, Emotion emotion, bool reachedMaxValue)
				{
					int num = 0;
					foreach (InterationReceivedType item in typeof(InterationReceivedType).GetEnumValoresLimpiosObject())
					{
						if (m_singleStackedDeKeyCombinations.ContainsKey((fromPart, toPart, item, emotion, reachedMaxValue)))
						{
							num++;
						}
					}
					return num;
				}

				public int PeekEmotionCount(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, bool reachedMaxValue)
				{
					int num = 0;
					foreach (Emotion item in typeof(Emotion).GetEnumValoresLimpiosObject())
					{
						if (m_singleStackedDeKeyCombinations.ContainsKey((fromPart, toPart, interationReceivedType, item, reachedMaxValue)))
						{
							num++;
						}
					}
					return num;
				}

				[Obsolete("", true)]
				public IReadOnlyList<Interaction> PeekMany(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					if (fromPart != TriggeringBodyPart.All && toPart != SensitiveBodyPart.All && interationReceivedType != InterationReceivedType.All && emotion != Emotion.All)
					{
						Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaction interaction);
						return new Interaction[1] { interaction };
					}
					(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = (fromPart, toPart, interationReceivedType, emotion, reachedMaxValue);
					if (m_allStackedDeKeyCombinations.TryGetValue(key, out var value))
					{
						return value.Select((Interaccion i) => i.toReport).ToArray();
					}
					return Array.Empty<Interaction>();
				}

				public void PeekEmotionDamagePair(Emotion main, EmotionPercentageRange mainRange, Emotion secondary, EmotionPercentageRange secondaryRange, out EmotionDamagePair emotionDamagePair)
				{
					if (main == Emotion.All || secondary == Emotion.All || mainRange == EmotionPercentageRange.All || secondaryRange == EmotionPercentageRange.All)
					{
						throw new InvalidOperationException();
					}
					(Emotion, EmotionPercentageRange, Emotion, EmotionPercentageRange) key = (main, mainRange, secondary, secondaryRange);
					m_stackedEmotionDamagePairs.TryGetValue(key, out emotionDamagePair);
				}

				private float EmotionMod(Emotion emo, ref EmocionesHumanasValues emocionesHumanasValues)
				{
					return emo switch
					{
						Emotion.enjoyment => emocionesHumanasValues.alegria, 
						Emotion.relief => emocionesHumanasValues.alivio, 
						Emotion.favorability => emocionesHumanasValues.consentToHero, 
						Emotion.pleasure => emocionesHumanasValues.placer, 
						Emotion.arousal => emocionesHumanasValues.arousal, 
						Emotion.disappointment => emocionesHumanasValues.decepcion, 
						Emotion.rage => emocionesHumanasValues.rage, 
						Emotion.pain => emocionesHumanasValues.dolor, 
						Emotion.fear => emocionesHumanasValues.fear, 
						Emotion.disgust => emocionesHumanasValues.fear, 
						_ => throw new ArgumentOutOfRangeException(emo.ToString()), 
					};
				}

				private EmotionPercentageRange GetRange(float emoValue, bool triggerMaxValue)
				{
					if (triggerMaxValue)
					{
						return EmotionPercentageRange.oneHundred;
					}
					if (emoValue <= 0f)
					{
						return EmotionPercentageRange.zero;
					}
					if (emoValue > 0f && emoValue < 10f)
					{
						return EmotionPercentageRange.zeroToTen;
					}
					if (emoValue >= 10f && emoValue < 20f)
					{
						return EmotionPercentageRange.tenToTwenty;
					}
					if (emoValue >= 20f && emoValue < 30f)
					{
						return EmotionPercentageRange.twentyToThirty;
					}
					if (emoValue >= 30f && emoValue < 40f)
					{
						return EmotionPercentageRange.thirtyToForty;
					}
					if (emoValue >= 40f && emoValue < 50f)
					{
						return EmotionPercentageRange.fortyToFifty;
					}
					if (emoValue >= 50f && emoValue < 60f)
					{
						return EmotionPercentageRange.fiftyToSixty;
					}
					if (emoValue >= 60f && emoValue < 70f)
					{
						return EmotionPercentageRange.sixtyToSeventy;
					}
					if (emoValue >= 70f && emoValue < 80f)
					{
						return EmotionPercentageRange.seventyToEighty;
					}
					if (emoValue >= 80f && emoValue < 90f)
					{
						return EmotionPercentageRange.eightyToNinety;
					}
					if (emoValue >= 90f && emoValue <= 100f)
					{
						return EmotionPercentageRange.ninetyToOneHundred;
					}
					throw new ArgumentOutOfRangeException();
				}

				private EmotionPercentageRange GetRange(Emocion emo, bool triggerMaxValue)
				{
					float value = emo.value.value;
					float num = value;
					if (num <= 0f)
					{
						return EmotionPercentageRange.zero;
					}
					float num2 = num;
					if (num2 > 0f && num2 < 10f)
					{
						return EmotionPercentageRange.zeroToTen;
					}
					float num3 = num;
					if (num3 >= 10f && num3 < 20f)
					{
						return EmotionPercentageRange.tenToTwenty;
					}
					float num4 = num;
					if (num4 >= 20f && num4 < 30f)
					{
						return EmotionPercentageRange.twentyToThirty;
					}
					float num5 = num;
					if (num5 >= 30f && num5 < 40f)
					{
						return EmotionPercentageRange.thirtyToForty;
					}
					float num6 = num;
					if (num6 >= 40f && num6 < 50f)
					{
						return EmotionPercentageRange.fortyToFifty;
					}
					float num7 = num;
					if (num7 >= 50f && num7 < 60f)
					{
						return EmotionPercentageRange.fiftyToSixty;
					}
					float num8 = num;
					if (num8 >= 60f && num8 < 70f)
					{
						return EmotionPercentageRange.sixtyToSeventy;
					}
					float num9 = num;
					if (num9 >= 70f && num9 < 80f)
					{
						return EmotionPercentageRange.seventyToEighty;
					}
					float num10 = num;
					if (num10 >= 80f && num10 < 90f)
					{
						return EmotionPercentageRange.eightyToNinety;
					}
					float num11 = num;
					if (num11 >= 90f && num11 <= 100f)
					{
						if (value >= 100f && triggerMaxValue)
						{
							return EmotionPercentageRange.oneHundred;
						}
						return EmotionPercentageRange.ninetyToOneHundred;
					}
					throw new ArgumentOutOfRangeException(emo.value.value.ToString());
				}

				[Obsolete("", true)]
				private Emocion GetToEmotion(Emotion emo)
				{
					return m_self.m_ToEmocionesFemeninas.ObtenerEmocion(Parse(emo));
				}

				[Obsolete("", true)]
				private ReaccionHumana Parse(Emotion emo)
				{
					return emo switch
					{
						Emotion.All => ReaccionHumana.All, 
						Emotion.None => ReaccionHumana.None, 
						Emotion.enjoyment => ReaccionHumana.alegria, 
						Emotion.relief => ReaccionHumana.alivio, 
						Emotion.favorability => ReaccionHumana.concentToHero, 
						Emotion.pleasure => ReaccionHumana.placer, 
						Emotion.arousal => ReaccionHumana.arousal, 
						Emotion.disappointment => ReaccionHumana.decepcion, 
						Emotion.rage => ReaccionHumana.rabia, 
						Emotion.pain => ReaccionHumana.dolor, 
						Emotion.fear => ReaccionHumana.miedo, 
						Emotion.disgust => ReaccionHumana.asco, 
						_ => throw new ArgumentOutOfRangeException(emo.ToString()), 
					};
				}
			}

			[Serializable]
			public class StackedMainSec : ICharactersSceneInteractionsArchived, ICharactersSceneInteractionsClearable, ICharactersSceneInteractions
			{
				private InteraccionesEntreCharacters m_self;

				private Stacked m_Main;

				private Stacked m_Sec;

				public event OnInteractionHandler onInteraction;

				public event OnInteractionStackHandler onStackingInteraction;

				public event OnInteractionStackHandler onInteractionStacked;

				public StackedMainSec(InteraccionesEntreCharacters self, Stacked Main, Stacked Sec)
				{
					m_self = self;
					m_Main = Main;
					m_Sec = Sec;
				}

				public IReadOnlyList<Interaction> Peek()
				{
					return m_Main.Peek().Concat(m_Sec.Peek()).ToArray();
				}

				public void Peek(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue, out Interaction interaction)
				{
					m_Main.Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaction interaction2);
					m_Sec.Peek(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue, out Interaction interaction3);
					if (interaction2.isValid && interaction3.isValid)
					{
						interaction = interaction2;
						Interaction.AddFromSameRecording(ref interaction, ref interaction3);
					}
					else if (interaction2.isValid)
					{
						interaction = interaction2;
					}
					else if (interaction3.isValid)
					{
						interaction = interaction3;
					}
					else
					{
						interaction = default(Interaction);
					}
				}

				public void PeekEmotionDamagePair(Emotion main, EmotionPercentageRange mainRange, Emotion secondary, EmotionPercentageRange secondaryRange, out EmotionDamagePair emotionDamagePair)
				{
					m_Main.PeekEmotionDamagePair(main, mainRange, secondary, secondaryRange, out var emotionDamagePair2);
					m_Sec.PeekEmotionDamagePair(main, mainRange, secondary, secondaryRange, out var emotionDamagePair3);
					if (emotionDamagePair2.isValid && emotionDamagePair3.isValid)
					{
						emotionDamagePair = emotionDamagePair2;
						emotionDamagePair.StackToSelf(ref emotionDamagePair3);
					}
					else if (emotionDamagePair2.isValid)
					{
						emotionDamagePair = emotionDamagePair2;
					}
					else if (emotionDamagePair3.isValid)
					{
						emotionDamagePair = emotionDamagePair3;
					}
					else
					{
						emotionDamagePair = default(EmotionDamagePair);
					}
				}

				public int PeekTimes(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					return m_Main.PeekTimes(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue) + m_Sec.PeekTimes(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue);
				}

				public float PeekDuration(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					return m_Main.PeekDuration(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue) + m_Sec.PeekDuration(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue);
				}

				public float PeekDamagePercentageDone(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					return m_Main.PeekDamagePercentageDone(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue) + m_Sec.PeekDamagePercentageDone(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue);
				}

				public bool PeekIsValid(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					if (!m_Main.PeekIsValid(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue))
					{
						return m_Sec.PeekIsValid(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue);
					}
					return true;
				}

				public int PeekEndFrame(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					return Mathf.Max(m_Main.PeekEndFrame(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue), m_Sec.PeekEndFrame(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue));
				}

				public int PeekTriggeringBodyPartCount(SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					return m_Main.PeekTriggeringBodyPartCount(toPart, interationReceivedType, emotion, reachedMaxValue) + m_Sec.PeekTriggeringBodyPartCount(toPart, interationReceivedType, emotion, reachedMaxValue);
				}

				public int PeekSensitiveBodyPartCount(TriggeringBodyPart fromPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					return m_Main.PeekSensitiveBodyPartCount(fromPart, interationReceivedType, emotion, reachedMaxValue) + m_Sec.PeekSensitiveBodyPartCount(fromPart, interationReceivedType, emotion, reachedMaxValue);
				}

				public int PeekInterationReceivedTypeCount(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, Emotion emotion, bool reachedMaxValue)
				{
					return m_Main.PeekInterationReceivedTypeCount(fromPart, toPart, emotion, reachedMaxValue) + m_Sec.PeekInterationReceivedTypeCount(fromPart, toPart, emotion, reachedMaxValue);
				}

				public int PeekEmotionCount(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, bool reachedMaxValue)
				{
					return m_Main.PeekEmotionCount(fromPart, toPart, interationReceivedType, reachedMaxValue) + m_Sec.PeekEmotionCount(fromPart, toPart, interationReceivedType, reachedMaxValue);
				}

				[Obsolete("", true)]
				public IReadOnlyList<Interaction> PeekMany(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					return m_Main.PeekMany(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue).Concat(m_Sec.PeekMany(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue)).ToArray();
				}

				public void Clear()
				{
					m_Main?.Clear();
					m_Sec?.Clear();
				}

				public int PeekStartFrame(TriggeringBodyPart fromPart, SensitiveBodyPart toPart, InterationReceivedType interationReceivedType, Emotion emotion, bool reachedMaxValue)
				{
					return Mathf.Max(m_Main.PeekStartFrame(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue), m_Sec.PeekStartFrame(fromPart, toPart, interationReceivedType, emotion, reachedMaxValue));
				}
			}

			public EmocionesHumanasValues emocionesHumanasValues;

			public readonly SceneCharacterWrapper from;

			public readonly SceneCharacterWrapper to;

			public readonly Guid fromID;

			public readonly Guid toID;

			public readonly string fromStringID;

			public readonly string toStringID;

			private EmocionesFemeninasBase m_ToEmocionesFemeninas;

			private InteraccionesEnScena m_owner;

			public Stacked stackedMain;

			public Stacked stackedSec;

			public StackedMainSec stackedMainSec;

			public BufferedInteraccion bufferedInteraccion;

			public HashSet<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool)> frameInteraccion = new HashSet<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool)>();

			public event OnInteractionStackHandler onInteraction;

			public InteraccionesEntreCharacters(InteraccionesEnScena owner, ICharacterUnico From, ICharacterUnico To)
			{
				if (From == null)
				{
					throw new ArgumentNullException("From", "From null reference.");
				}
				if (To == null)
				{
					throw new ArgumentNullException("To", "To null reference.");
				}
				m_owner = owner;
				m_ToEmocionesFemeninas = To.GetComponentEnRoot<EmocionesFemeninasBase>();
				SceneCharacter componentInChildren = From.GetComponentInChildren<SceneCharacter>();
				SceneCharacter componentInChildren2 = To.GetComponentInChildren<SceneCharacter>();
				if (componentInChildren == null)
				{
					throw new ArgumentNullException("m_fromSceneCharacter", "m_fromSceneCharacter null reference.");
				}
				if (componentInChildren2 == null)
				{
					throw new ArgumentNullException("m_toSceneCharacter", "m_toSceneCharacter null reference.");
				}
				from = new SceneCharacterWrapper(componentInChildren);
				to = new SceneCharacterWrapper(componentInChildren2);
				fromID = componentInChildren.ID;
				toID = componentInChildren2.ID;
				fromStringID = componentInChildren.stringID;
				toStringID = componentInChildren2.stringID;
				stackedMain = new Stacked(this);
				stackedSec = new Stacked(this);
				stackedMainSec = new StackedMainSec(this, stackedMain, stackedSec);
				bufferedInteraccion = new BufferedInteraccion(this);
				if (m_ToEmocionesFemeninas != null)
				{
					m_ToEmocionesFemeninas.updateEmociones2Base += M_ToEmociones_updateEmociones2;
				}
			}

			private void M_ToEmociones_updateEmociones2(EmocionesHumanasBase obj)
			{
				emocionesHumanasValues = m_ToEmocionesFemeninas.ObtenerModsHumanos();
			}

			public void Add()
			{
			}

			public void Dispose()
			{
				bufferedInteraccion?.Clear();
				stackedMain?.Clear();
				stackedSec?.Clear();
				stackedMainSec?.Clear();
				Clear();
			}

			public void Clear()
			{
				frameInteraccion.Clear();
			}
		}

		[Serializable]
		internal class Interaccion : IClearable
		{
			[ReadOnlyUI]
			[SerializeField]
			private bool m_init;

			private SceneCharacterWrapper m_from;

			private SceneCharacterWrapper m_to;

			[ReadOnlyUI]
			[SerializeField]
			private string m_fromID;

			[ReadOnlyUI]
			[SerializeField]
			private string m_toID;

			public Interaction toReport;

			public bool canProduceBuff = true;

			public SceneCharacter from => m_from.sceneCharacter;

			public SceneCharacter to => m_to.sceneCharacter;

			public string fromID => m_fromID;

			public string toID => m_toID;

			internal void Initiate(ICharacterUnico From, ICharacterUnico To)
			{
				SceneCharacter componentInChildren = From.GetComponentInChildren<SceneCharacter>();
				SceneCharacter componentInChildren2 = To.GetComponentInChildren<SceneCharacter>();
				if (componentInChildren == null)
				{
					throw new ArgumentNullException("m_fromSceneCharacter", "m_fromSceneCharacter null reference.");
				}
				if (componentInChildren2 == null)
				{
					throw new ArgumentNullException("m_toSceneCharacter", "m_toSceneCharacter null reference.");
				}
				Initiate(componentInChildren, componentInChildren2);
			}

			internal void Initiate(SceneCharacter From, SceneCharacter To)
			{
				if (m_init)
				{
					Debug.LogError("Interaccion ya estaba iniciada y se intento usar nueva mente");
					throw new InvalidOperationException();
				}
				m_from = new SceneCharacterWrapper(From);
				m_to = new SceneCharacterWrapper(To);
				m_fromID = From.stringID;
				m_toID = To.stringID;
				m_init = true;
			}

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) GetKey()
			{
				return (toReport.fromPart, toReport.toPart, toReport.interationReceivedType, toReport.emotion, toReport.triggerMaxValue);
			}

			public void Clear()
			{
				m_fromID = null;
				m_toID = null;
				m_init = false;
				canProduceBuff = true;
				m_from = null;
				m_to = null;
				toReport.fromID = null;
				toReport.toID = null;
			}

			public void CheckIDs()
			{
				if (m_fromID != toReport.fromID)
				{
					Debug.LogError("ids de from no son iguales");
				}
				if (m_toID != toReport.toID)
				{
					Debug.LogError("ids de from no son iguales");
				}
			}

			public void StackOnMe(Interaccion newInteraccion, bool addTimes, bool fixStartTime)
			{
				Interaction.StackFromSameRecording(ref toReport, ref newInteraccion.toReport, addTimes, fixStartTime);
			}

			public void UnStackOnMe(Interaccion oldInteraccion, bool removeTimes)
			{
				Interaction.UnStack(ref toReport, ref oldInteraccion.toReport, removeTimes);
			}
		}

		public class Combonaciones
		{
			public readonly (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) aaaa;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) aaab;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) aaba;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) aabb;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) abaa;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) abab;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) abba;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) abbb;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) baaa;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) baab;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) baba;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) babb;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) bbaa;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) bbab;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) bbba;

			public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) bbbb;

			public Combonaciones((TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) Key)
			{
				key = Key;
				aaaa = (TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.All, key.Item5);
				aaab = (TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, key.Item4, key.Item5);
				aaba = (TriggeringBodyPart.All, SensitiveBodyPart.All, key.Item3, Emotion.All, key.Item5);
				aabb = (TriggeringBodyPart.All, SensitiveBodyPart.All, key.Item3, key.Item4, key.Item5);
				abaa = (TriggeringBodyPart.All, key.Item2, InterationReceivedType.All, Emotion.All, key.Item5);
				abab = (TriggeringBodyPart.All, key.Item2, InterationReceivedType.All, key.Item4, key.Item5);
				abba = (TriggeringBodyPart.All, key.Item2, key.Item3, Emotion.All, key.Item5);
				abbb = (TriggeringBodyPart.All, key.Item2, key.Item3, key.Item4, key.Item5);
				baaa = (key.Item1, SensitiveBodyPart.All, InterationReceivedType.All, Emotion.All, key.Item5);
				baab = (key.Item1, SensitiveBodyPart.All, InterationReceivedType.All, key.Item4, key.Item5);
				baba = (key.Item1, SensitiveBodyPart.All, key.Item3, Emotion.All, key.Item5);
				babb = (key.Item1, SensitiveBodyPart.All, key.Item3, key.Item4, key.Item5);
				bbaa = (key.Item1, key.Item2, InterationReceivedType.All, Emotion.All, key.Item5);
				bbab = (key.Item1, key.Item2, InterationReceivedType.All, key.Item4, key.Item5);
				bbba = (key.Item1, key.Item2, key.Item3, Emotion.All, key.Item5);
				bbbb = (key.Item1, key.Item2, key.Item3, key.Item4, key.Item5);
			}
		}

		public const float maxIncativeTime = 0.3333f;

		[SerializeField]
		private bool m_isRecording;

		[SerializeField]
		private float m_startTime;

		[SerializeField]
		private int m_startFrame;

		[SerializeField]
		private DateTime m_sceneDate;

		[SerializeField]
		private List<InteraccionesEntreCharacters> m_todasLasInteraccionesEntreCharacters = new List<InteraccionesEntreCharacters>();

		[Obsolete("", true)]
		private Dictionary<(ICharacterUnico, ICharacterUnico), int> m_intexDePar = new Dictionary<(ICharacterUnico, ICharacterUnico), int>();

		private Dictionary<(Guid, Guid), int> m_indexDePar = new Dictionary<(Guid, Guid), int>();

		private SimplePoolDeClearables<Interaccion> m_poolDeInteracciones = new SimplePoolDeClearables<Interaccion>();

		[Obsolete("", true)]
		private SimplePool<Dictionary<Guid, int>> m_poolDeEstimulosDeCombinacion = new SimplePool<Dictionary<Guid, int>>();

		private OnInteractionCompletedHandler m_onInteractionCompleted;

		private static readonly Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Combonaciones> CombinacionesDeKey = new Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Combonaciones>();

		public bool isRecording => m_isRecording;

		public float sceneTime => Time.time - m_startTime;

		public int sceneFrames => Time.frameCount - m_startFrame;

		public event OnCharactersInteractionHandler onInteraction;

		public event OnRegisterChangedHandler onRegister;

		protected override void DoAwake()
		{
			base.DoAwake();
			m_onInteractionCompleted = OnInteractionCompleted;
			m_poolDeInteracciones.IncrementarDeudaBy(5L);
		}

		private void CallOnCombinationEvent(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) combination, Interaccion interaction, Interaccion result, InteraccionesEntreCharacters interaccionesEntreCharacters, InteraccionesEntreCharacters.Stacked sender)
		{
			this.onRegister?.Invoke(ref result.toReport, sender, interaccionesEntreCharacters.from.sceneCharacter, interaccionesEntreCharacters.to.sceneCharacter, this);
		}

		public void StartRecording()
		{
			Clear();
			m_isRecording = true;
			m_startTime = Time.time;
			m_startFrame = Time.frameCount;
			m_sceneDate = Singleton<TiempoDeJuego>.instance.tiempoActual;
		}

		public void FinalizeTakingPlaceInteractions()
		{
			for (int i = 0; i < m_todasLasInteraccionesEntreCharacters.Count; i++)
			{
				InteraccionesEntreCharacters interaccionesEntreCharacters = m_todasLasInteraccionesEntreCharacters[i];
				interaccionesEntreCharacters.bufferedInteraccion.FlagTimeOut(interaccionesEntreCharacters.frameInteraccion);
			}
			UpdateBuffered();
		}

		public ICharactersSceneInteractions GetTakingPlaceInteractions(SceneCharacter from, SceneCharacter to)
		{
			if (from == null || to == null || !TryGetInteractionesEntreChars(from.ID, to.ID, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.bufferedInteraccion;
		}

		public ICharactersSceneInteractions GetTakingPlaceInteractionsNotNull(SceneCharacter from, SceneCharacter to)
		{
			if (from == null || to == null)
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return GetInteractionesNotNullEntreChars(from.GetComponent<ICharacterUnico>(), to.GetComponent<ICharacterUnico>()).bufferedInteraccion;
		}

		public ICharactersSceneInteractions GetTakingPlaceInteractions(Guid from, Guid to)
		{
			if (!TryGetInteractionesEntreChars(from, to, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.bufferedInteraccion;
		}

		public ICharactersSceneInteractionsArchived GetMainArchivedInteractions(Guid from, Guid to)
		{
			if (!TryGetInteractionesEntreChars(ref from, ref to, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedMain;
		}

		public ICharactersSceneInteractionsArchived GetSecondaryArchivedInteractions(Guid from, Guid to)
		{
			if (!TryGetInteractionesEntreChars(ref from, ref to, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedSec;
		}

		public ICharactersSceneInteractionsArchived GetMainAndSecondaryArchivedInteractions(Guid from, Guid to)
		{
			if (!TryGetInteractionesEntreChars(ref from, ref to, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedMainSec;
		}

		public ICharactersSceneInteractionsArchived GetMainAndSecondaryArchivedInteractionsNotNull(SceneCharacter from, SceneCharacter to)
		{
			if (from == null || to == null)
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return GetInteractionesNotNullEntreChars(from.GetComponent<ICharacterUnico>(), to.GetComponent<ICharacterUnico>()).stackedMainSec;
		}

		public ICharactersSceneInteractionsArchived GetMainArchivedInteractions(SceneCharacter from, SceneCharacter to)
		{
			if (from == null || to == null || !TryGetInteractionesEntreChars(from.ID, to.ID, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedMain;
		}

		public ICharactersSceneInteractionsArchived GetSecondaryArchivedInteractions(SceneCharacter from, SceneCharacter to)
		{
			if (from == null || to == null || !TryGetInteractionesEntreChars(from.ID, to.ID, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedSec;
		}

		public ICharactersSceneInteractionsArchived GetMainAndSecondaryArchivedInteractions(SceneCharacter from, SceneCharacter to)
		{
			if (from == null || to == null || !TryGetInteractionesEntreChars(from.ID, to.ID, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedMainSec;
		}

		public ICharactersSceneInteractions GetTakingPlaceInteractions(ICharacterUnico from, ICharacterUnico to)
		{
			if (from == null || to == null || !TryGetInteractionesEntreChars(from.ID_Unico, to.ID_Unico, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.bufferedInteraccion;
		}

		public ICharactersSceneInteractions GetTakingPlaceInteractionsNotNull(ICharacterUnico from, ICharacterUnico to)
		{
			if (from == null || to == null)
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return GetInteractionesNotNullEntreChars(from, to).bufferedInteraccion;
		}

		public ICharactersSceneInteractionsArchived GetMainArchivedInteractions(ICharacterUnico from, ICharacterUnico to)
		{
			if (from == null || to == null || !TryGetInteractionesEntreChars(from.ID_Unico, to.ID_Unico, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedMain;
		}

		public ICharactersSceneInteractionsArchived GetSecondaryArchivedInteractions(ICharacterUnico from, ICharacterUnico to)
		{
			if (from == null || to == null || !TryGetInteractionesEntreChars(from.ID_Unico, to.ID_Unico, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedSec;
		}

		public ICharactersSceneInteractionsArchived GetMainAndSecondaryArchivedInteractions(ICharacterUnico from, ICharacterUnico to)
		{
			if (from == null || to == null || !TryGetInteractionesEntreChars(from.ID_Unico, to.ID_Unico, out var interaccionesEntreCharacters))
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return interaccionesEntreCharacters.stackedMainSec;
		}

		public ICharactersSceneInteractionsArchived GetMainAndSecondaryArchivedInteractionsNotNull(ICharacterUnico from, ICharacterUnico to)
		{
			if (from == null || to == null)
			{
				return EmptyCharactersSceneInteractions.Instance;
			}
			return GetInteractionesNotNullEntreChars(from, to).stackedMainSec;
		}

		public void EndRecordign()
		{
			m_isRecording = false;
		}

		public void Clear()
		{
			for (int i = 0; i < m_todasLasInteraccionesEntreCharacters.Count; i++)
			{
				m_todasLasInteraccionesEntreCharacters[i].Dispose();
			}
			m_todasLasInteraccionesEntreCharacters.Clear();
			m_indexDePar.Clear();
		}

		public void UpdateBuffered()
		{
			for (int i = 0; i < m_todasLasInteraccionesEntreCharacters.Count; i++)
			{
				InteraccionesEntreCharacters interaccionesEntreCharacters = m_todasLasInteraccionesEntreCharacters[i];
				interaccionesEntreCharacters.bufferedInteraccion.RemoveTimeOut(interaccionesEntreCharacters.frameInteraccion, interaccionesEntreCharacters, m_onInteractionCompleted);
				interaccionesEntreCharacters.frameInteraccion.Clear();
			}
		}

		public void Registrar(ICharacterUnico from, SceneCharacter fromSceneCharacter, ICharacterUnico to, SceneCharacter toSceneCharacter, ICalculoDeEstimuloCompleto calculo)
		{
			if (!m_isRecording || calculo.emocion.reaccion == ReaccionHumana.desHielo || (calculo.tipo != TipoDeCalculoDeEstimulo.frame && calculo.emocion.reaccion != ReaccionHumana.concentToHero))
			{
				return;
			}
			if (calculo.estimulanteParte == ParteQuePuedeEstimular.None)
			{
				throw new NotImplementedException();
			}
			if (calculo == null || from == null || to == null || toSceneCharacter == null || fromSceneCharacter == null)
			{
				throw new ArgumentNullException();
			}
			if (from == to || fromSceneCharacter == toSceneCharacter)
			{
				throw new ArgumentNullException();
			}
			if (calculo.emocion.reaccion.TryParse(out var emo))
			{
				RegistrarEstimulo(from, fromSceneCharacter, to, toSceneCharacter, calculo, emo, calculo.estimuloBasico, calculo.estimulanteParte);
				if (calculo.estimuloBasico.tieneCopiaInvertida && calculo.estimulanteParteInvertido != ParteQuePuedeEstimular.None)
				{
					RegistrarEstimulo(to, toSceneCharacter, from, fromSceneCharacter, calculo, emo, calculo.estimuloInvertidoBasico, calculo.estimulanteParteInvertido);
				}
			}
		}

		private void RegistrarEstimulo(ICharacterUnico from, SceneCharacter fromSceneCharacter, ICharacterUnico to, SceneCharacter toSceneCharacter, ICalculoDeEstimuloConEstado calculo, Emotion emotion, InteracionEstimulanteBasica estimulo, ParteQuePuedeEstimular estimulante)
		{
			switch (estimulo.tipoDeEstimulo)
			{
			case TipoDeEstimulo.None:
				throw new NotSupportedException();
			case TipoDeEstimulo.tactil:
				RegistrarTactiles(from, fromSceneCharacter, to, toSceneCharacter, calculo, emotion, estimulo, estimulante);
				break;
			case TipoDeEstimulo.coital:
				RegistrarCoitales(from, fromSceneCharacter, to, toSceneCharacter, calculo, emotion, estimulo, estimulante);
				break;
			default:
				RegistrarGeneric(from, fromSceneCharacter, to, toSceneCharacter, calculo, emotion, estimulo, estimulante);
				break;
			}
		}

		private void RegistrarTactiles(ICharacterUnico from, SceneCharacter fromSceneCharacter, ICharacterUnico to, SceneCharacter toSceneCharacter, ICalculoDeEstimuloConEstado calculo, Emotion emotion, InteracionEstimulanteBasica estimulo, ParteQuePuedeEstimular estimulante)
		{
			if (!calculo.esSingleEstado)
			{
				Debug.LogError("no se puede procesar la cantidad real de estados", this);
			}
			calculo.GetSingleEstado(out var estado);
			InterationReceivedType? overrideInterationReceivedType = null;
			int? overrideSubtipo = null;
			if (estimulo is EstimuloTactilDeSemen)
			{
				EstimuloTactilDeSemen estimuloTactilDeSemen = (EstimuloTactilDeSemen)estimulo;
				overrideSubtipo = (int)estimuloTactilDeSemen.tipoDeSemen;
				switch (estimuloTactilDeSemen.tipoDeEstimuloTactil)
				{
				case TipoDeEstimuloTactil.derramamientoSobre:
					overrideInterationReceivedType = InterationReceivedType.pouringOn;
					break;
				case TipoDeEstimuloTactil.derramamientoDentro:
					overrideInterationReceivedType = InterationReceivedType.pouringIn;
					break;
				}
			}
			else if (estimulo is EstimuloTactil)
			{
				EstimuloTactil estimuloTactil = (EstimuloTactil)estimulo;
				switch (estimuloTactil.tipoDeEstimuloTactilInvertido)
				{
				case TipoDeEstimuloTactilInvertido.None:
					overrideInterationReceivedType = null;
					break;
				case TipoDeEstimuloTactilInvertido.massage:
					overrideInterationReceivedType = InterationReceivedType.caress;
					overrideSubtipo = -1;
					break;
				case TipoDeEstimuloTactilInvertido.handjob:
					overrideInterationReceivedType = InterationReceivedType.handJob;
					overrideSubtipo = -1;
					break;
				default:
					throw new ArgumentOutOfRangeException(estimuloTactil.tipoDeEstimuloTactilInvertido.ToString());
				}
			}
			RegistrarMultiple(estimulo.partesDelCuerpoHumanoEstimuladas, from, fromSceneCharacter, to, toSceneCharacter, calculo, estimulo, estimulante, overrideSubtipo, overrideInterationReceivedType, emotion, ref estado);
		}

		private void RegistrarCoitales(ICharacterUnico from, SceneCharacter fromSceneCharacter, ICharacterUnico to, SceneCharacter toSceneCharacter, ICalculoDeEstimuloConEstado calculo, Emotion emotion, InteracionEstimulanteBasica estimulo, ParteQuePuedeEstimular estimulante)
		{
			ParteDelCuerpoHumano parteDelCuerpoHumano = calculo.PartePrincipalEstimulada(estimulo);
			int num = ((estimulo.tipo == DireccionDeEstimulo.dada) ? ((int)parteDelCuerpoHumano.ObtenerTipoDeEstimuloCoitalInvertido()) : estimulante.ObtenerTipoDeEstimulo(estimulo.tipoDeEstimulo, parteDelCuerpoHumano, calculo.tag == "golpe", estimulo));
			InterationReceivedType interationReceivedType = estimulo.tipoDeEstimulo.GetInterationReceivedType(num, estimulo.tipo, parteDelCuerpoHumano, estimulante);
			for (int i = 0; i < calculo.cantidadDeEstados; i++)
			{
				TipoDeEstimuloCoitalSegundaria tipoDeEstimuloCoitalSegundaria = calculo.ObtenerTipoDeEstimuloCoitalSegundaria(i);
				SensitiveFemaleHoleType type;
				switch (tipoDeEstimuloCoitalSegundaria)
				{
				case TipoDeEstimuloCoitalSegundaria.velocidad:
					type = SensitiveFemaleHoleType.hole;
					break;
				case TipoDeEstimuloCoitalSegundaria.profundidad:
					type = SensitiveFemaleHoleType.bottom;
					break;
				case TipoDeEstimuloCoitalSegundaria.anchura:
					type = SensitiveFemaleHoleType.walls;
					break;
				default:
					throw new ArgumentOutOfRangeException(tipoDeEstimuloCoitalSegundaria.ToString());
				case TipoDeEstimuloCoitalSegundaria.None:
				case TipoDeEstimuloCoitalSegundaria.apertura:
				case TipoDeEstimuloCoitalSegundaria.movimientoDeCentro:
					continue;
				}
				calculo.GetEstadoCopia(i, out var estado);
				SensitiveBodyPart sensitiveBodyPart = ((estimulo.tipo == DireccionDeEstimulo.recibida) ? ModdingParser.GetHolePart(parteDelCuerpoHumano, type) : parteDelCuerpoHumano.GetPart());
				TriggeringBodyPart partComplete = estimulante.GetPartComplete(estimulo.tipo, estimulo.tipoDeEstimulo, num, estimulo.GetRealEstimulante, puedeSErParticulaDeSemen: true);
				RegistrarSingle(from, fromSceneCharacter, to, toSceneCharacter, calculo, estimulo, partComplete, sensitiveBodyPart, interationReceivedType, emotion, ref estado, 1);
			}
		}

		private void RegistrarGeneric(ICharacterUnico from, SceneCharacter fromSceneCharacter, ICharacterUnico to, SceneCharacter toSceneCharacter, ICalculoDeEstimuloConEstado calculo, Emotion emotion, InteracionEstimulanteBasica estimulo, ParteQuePuedeEstimular estimulante)
		{
			if (!calculo.esSingleEstado)
			{
				Debug.LogError("no se puede procesar la cantidad real de estados", this);
			}
			calculo.GetSingleEstado(out var estado);
			RegistrarMultiple(estimulo.partesDelCuerpoHumanoEstimuladas, from, fromSceneCharacter, to, toSceneCharacter, calculo, estimulo, estimulante, null, null, emotion, ref estado);
		}

		private void RegistrarMultiple(IReadOnlyList<ParteDelCuerpoHumano> estimuladas, ICharacterUnico from, SceneCharacter fromSceneCharacter, ICharacterUnico to, SceneCharacter toSceneCharacter, ICalculoDeEstimulo calculo, InteracionEstimulanteBasica estimulo, ParteQuePuedeEstimular estimulante, int? overrideSubtipo, InterationReceivedType? overrideInterationReceivedType, Emotion emotion, ref UmbralBasico.Estado estado)
		{
			for (int i = 0; i < estimuladas.Count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano = estimuladas[i];
				int num = overrideSubtipo ?? estimulante.ObtenerTipoDeEstimulo(estimulo.tipoDeEstimulo, parteDelCuerpoHumano, calculo.tag == "golpe", estimulo);
				InterationReceivedType interationReceivedType = overrideInterationReceivedType ?? estimulo.tipoDeEstimulo.GetInterationReceivedType(num, estimulo.tipo, parteDelCuerpoHumano, estimulante);
				SensitiveBodyPart part = parteDelCuerpoHumano.GetPart();
				TriggeringBodyPart partComplete = estimulante.GetPartComplete(estimulo.tipo, estimulo.tipoDeEstimulo, num, estimulo.GetRealEstimulante, puedeSErParticulaDeSemen: true);
				RegistrarSingle(from, fromSceneCharacter, to, toSceneCharacter, calculo, estimulo, partComplete, part, interationReceivedType, emotion, ref estado, estimuladas.Count);
			}
		}

		public static void CoitalRecibidaParser(ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular estimulante, SensitiveFemaleHoleType holeTipo, out InterationReceivedType interationReceivedType, out SensitiveBodyPart sensitiveBodyPart, out TriggeringBodyPart triggeringBodyPart)
		{
			TipoDeEstimuloCoital tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
			interationReceivedType = TipoDeEstimulo.coital.GetInterationReceivedType((int)tipoDeEstimuloCoital, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, estimulante);
			sensitiveBodyPart = ModdingParser.GetHolePart(parteDelCuerpoHumano, holeTipo);
			triggeringBodyPart = estimulante.GetPartComplete(DireccionDeEstimulo.recibida, TipoDeEstimulo.coital, (int)tipoDeEstimuloCoital, null);
		}

		public static void GenericParser(InteracionEstimulanteBasica estimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular estimulante, bool esGolpe, SensitiveFemaleHoleType? siParteDelCuerpoHumanoEsHole, out InterationReceivedType interationReceivedType, out SensitiveBodyPart sensitiveBodyPart, out TriggeringBodyPart triggeringBodyPart)
		{
			switch (estimulo.tipoDeEstimulo)
			{
			case TipoDeEstimulo.None:
				throw new NotSupportedException();
			case TipoDeEstimulo.tactil:
			{
				InterationReceivedType? interationReceivedType2 = null;
				int? num2 = null;
				if (estimulo is EstimuloTactilDeSemen)
				{
					EstimuloTactilDeSemen estimuloTactilDeSemen = (EstimuloTactilDeSemen)estimulo;
					num2 = (int)estimuloTactilDeSemen.tipoDeSemen;
					switch (estimuloTactilDeSemen.tipoDeEstimuloTactil)
					{
					case TipoDeEstimuloTactil.derramamientoSobre:
						interationReceivedType2 = InterationReceivedType.pouringOn;
						break;
					case TipoDeEstimuloTactil.derramamientoDentro:
						interationReceivedType2 = InterationReceivedType.pouringIn;
						break;
					}
				}
				else if (estimulo is EstimuloTactil)
				{
					EstimuloTactil estimuloTactil = (EstimuloTactil)estimulo;
					switch (estimuloTactil.tipoDeEstimuloTactilInvertido)
					{
					case TipoDeEstimuloTactilInvertido.None:
						interationReceivedType2 = null;
						break;
					case TipoDeEstimuloTactilInvertido.massage:
						interationReceivedType2 = InterationReceivedType.caress;
						num2 = -1;
						break;
					case TipoDeEstimuloTactilInvertido.handjob:
						interationReceivedType2 = InterationReceivedType.handJob;
						num2 = -1;
						break;
					default:
						throw new ArgumentOutOfRangeException(estimuloTactil.tipoDeEstimuloTactilInvertido.ToString());
					}
				}
				int num3 = num2 ?? estimulante.ObtenerTipoDeEstimulo(estimulo.tipoDeEstimulo, parteDelCuerpoHumano, esGolpe, estimulo);
				interationReceivedType = interationReceivedType2 ?? estimulo.tipoDeEstimulo.GetInterationReceivedType(num3, estimulo.tipo, parteDelCuerpoHumano, estimulante);
				sensitiveBodyPart = parteDelCuerpoHumano.GetPart();
				triggeringBodyPart = estimulante.GetPartComplete(estimulo.tipo, estimulo.tipoDeEstimulo, num3, estimulo.GetRealEstimulante, estimulo is EstimuloTactilDeSemen);
				return;
			}
			case TipoDeEstimulo.coital:
				if (siParteDelCuerpoHumanoEsHole.HasValue)
				{
					int num = ((estimulo.tipo == DireccionDeEstimulo.dada) ? ((int)parteDelCuerpoHumano.ObtenerTipoDeEstimuloCoitalInvertido()) : estimulante.ObtenerTipoDeEstimulo(estimulo.tipoDeEstimulo, parteDelCuerpoHumano, esGolpe, estimulo));
					interationReceivedType = estimulo.tipoDeEstimulo.GetInterationReceivedType(num, estimulo.tipo, parteDelCuerpoHumano, estimulante);
					sensitiveBodyPart = ((estimulo.tipo == DireccionDeEstimulo.recibida) ? ModdingParser.GetHolePart(parteDelCuerpoHumano, siParteDelCuerpoHumanoEsHole.Value) : parteDelCuerpoHumano.GetPart());
					triggeringBodyPart = estimulante.GetPartComplete(estimulo.tipo, estimulo.tipoDeEstimulo, num, estimulo.GetRealEstimulante);
					return;
				}
				break;
			}
			int num4 = estimulante.ObtenerTipoDeEstimulo(estimulo.tipoDeEstimulo, parteDelCuerpoHumano, esGolpe, estimulo);
			interationReceivedType = estimulo.tipoDeEstimulo.GetInterationReceivedType(num4, estimulo.tipo, parteDelCuerpoHumano, estimulante);
			sensitiveBodyPart = parteDelCuerpoHumano.GetPart();
			triggeringBodyPart = estimulante.GetPartComplete(estimulo.tipo, estimulo.tipoDeEstimulo, num4, estimulo.GetRealEstimulante);
		}

		public static void GenericParser(TipoDeEstimulo tipo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular estimulante, DireccionDeEstimulo direccion, out InterationReceivedType interationReceivedType, out SensitiveBodyPart sensitiveBodyPart, out TriggeringBodyPart triggeringBodyPart)
		{
			int num = estimulante.ObtenerTipoDeEstimulo(tipo, parteDelCuerpoHumano);
			interationReceivedType = tipo.GetInterationReceivedType(num, direccion, parteDelCuerpoHumano, estimulante);
			sensitiveBodyPart = parteDelCuerpoHumano.GetPart();
			triggeringBodyPart = estimulante.GetPartComplete(direccion, tipo, num, null);
		}

		private void RegistrarSingle(ICharacterUnico from, SceneCharacter fromSceneCharacter, ICharacterUnico to, SceneCharacter toSceneCharacter, ICalculoDeEstimulo calculo, InteracionEstimulanteBasica estimulo, TriggeringBodyPart triggeringBodyPart, SensitiveBodyPart sensitiveBodyPart, InterationReceivedType interationReceivedType, Emotion emotion, ref UmbralBasico.Estado estado, int cantidadDePartesEstimuladas)
		{
			InteraccionesEntreCharacters interactionesNotNullEntreChars = GetInteractionesNotNullEntreChars(from, to);
			(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = (triggeringBodyPart, sensitiveBodyPart, interationReceivedType, emotion, calculo.causoMaxValue);
			if (interactionesNotNullEntreChars.bufferedInteraccion.IsBuffered(key, out var interaccion))
			{
				Interaccion interaccion2 = ProducirNewInteraccion(calculo, from, to, fromSceneCharacter, toSceneCharacter, ref key, ref estado, cantidadDePartesEstimuladas);
				if (interactionesNotNullEntreChars.frameInteraccion.Contains(key))
				{
					interactionesNotNullEntreChars.bufferedInteraccion.StackDuplicated(calculo as ICalculoDeEstimuloBuffeador, interaccion, interaccion2, ref estado, cantidadDePartesEstimuladas);
				}
				else
				{
					interactionesNotNullEntreChars.bufferedInteraccion.Stack(calculo as ICalculoDeEstimuloBuffeador, interaccion, interaccion2, ref estado, cantidadDePartesEstimuladas);
				}
				m_poolDeInteracciones.ReturnItem(interaccion2);
			}
			else
			{
				RegistrarNewInteraction(calculo, estimulo, interactionesNotNullEntreChars, from, to, fromSceneCharacter, toSceneCharacter, ref key, ref estado, cantidadDePartesEstimuladas);
			}
			interactionesNotNullEntreChars.frameInteraccion.Add(key);
		}

		private void RegistrarNewInteraction(ICalculoDeEstimulo calculo, InteracionEstimulanteBasica estimulo, InteraccionesEntreCharacters interaccionesEntreCharacters, ICharacterUnico from, ICharacterUnico to, SceneCharacter fromSceneCharacter, SceneCharacter toSceneCharacter, ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, ref UmbralBasico.Estado estado, int cantidadDePartesEstimuladas)
		{
			if (fromSceneCharacter == null)
			{
				throw new ArgumentNullException("fromSceneCharacter", "fromSceneCharacter null reference.");
			}
			if (toSceneCharacter == null)
			{
				throw new ArgumentNullException("toSceneCharacter", "toSceneCharacter null reference.");
			}
			Interaccion nueva = ProducirNewInteraccion(calculo, from, to, fromSceneCharacter, toSceneCharacter, ref key, ref estado, cantidadDePartesEstimuladas);
			Guid EstimuloId = estimulo.estimuloID;
			interaccionesEntreCharacters.bufferedInteraccion.Add(ref key, nueva, ref EstimuloId);
		}

		private Interaccion ProducirNewInteraccion(ICalculoDeEstimulo calculo, ICharacterUnico from, ICharacterUnico to, SceneCharacter fromSceneCharacter, SceneCharacter toSceneCharacter, ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, ref UmbralBasico.Estado estado, int cantidadDePartesEstimuladas)
		{
			if (fromSceneCharacter == null)
			{
				throw new ArgumentNullException("fromSceneCharacter", "fromSceneCharacter null reference.");
			}
			if (toSceneCharacter == null)
			{
				throw new ArgumentNullException("toSceneCharacter", "toSceneCharacter null reference.");
			}
			Interaccion item = m_poolDeInteracciones.GetItem();
			item.Initiate(from, to);
			item.canProduceBuff = (calculo as ICalculoDeEstimuloBuffeador)?.canProduceBuff ?? true;
			item.toReport.fromID = fromSceneCharacter.ID.ToString();
			item.toReport.toID = toSceneCharacter.ID.ToString();
			item.toReport.fromPart = key.Item1;
			item.toReport.toPart = key.Item2;
			item.toReport.interationReceivedType = key.Item3;
			item.toReport.emotion = key.Item4;
			item.toReport.date = m_sceneDate;
			item.toReport.times = 1;
			item.toReport.stacks = 1;
			item.toReport.startTime = sceneTime;
			item.toReport.endTime = sceneTime + Time.deltaTime;
			item.toReport.startFrame = sceneFrames;
			item.toReport.endFrame = sceneFrames + 1;
			item.toReport.emotionAtMaxValueTimes = (calculo.emocion.valueAtMax ? 1 : 0);
			item.toReport.triggerMaxValueTimes = (calculo.causoMaxValue ? 1 : 0);
			item.toReport.damagePercentageDone = estado.estimulacionGeneradaEnFrame / (float)cantidadDePartesEstimuladas;
			item.toReport.overshootOrUndershootTotal = estado.offsetMod;
			item.toReport.damageScoreTotal = estado.spotScore.SpotScoreToWeight();
			return item;
		}

		private bool TryGetInteractionesEntreChars(ref Guid from, ref Guid to, out InteraccionesEntreCharacters interaccionesEntreCharacters)
		{
			(Guid, Guid) key = (from, to);
			return TryGetInteractionesEntreChars(ref key, out interaccionesEntreCharacters);
		}

		private bool TryGetInteractionesEntreChars(Guid from, Guid to, out InteraccionesEntreCharacters interaccionesEntreCharacters)
		{
			(Guid, Guid) key = (from, to);
			return TryGetInteractionesEntreChars(ref key, out interaccionesEntreCharacters);
		}

		private bool TryGetInteractionesEntreChars(ref (Guid from, Guid to) key, out InteraccionesEntreCharacters interaccionesEntreCharacters)
		{
			if (!m_indexDePar.TryGetValue(key, out var value))
			{
				interaccionesEntreCharacters = null;
				return false;
			}
			interaccionesEntreCharacters = m_todasLasInteraccionesEntreCharacters[value];
			return true;
		}

		private InteraccionesEntreCharacters GetInteractionesNotNullEntreChars(ICharacterUnico from, ICharacterUnico to)
		{
			if (from == to)
			{
				throw new InvalidOperationException();
			}
			(Guid, Guid) key = (from.ID_Unico, to.ID_Unico);
			InteraccionesEntreCharacters interaccionesEntreCharacters;
			if (!m_indexDePar.TryGetValue(key, out var value))
			{
				interaccionesEntreCharacters = new InteraccionesEntreCharacters(this, from, to);
				value = m_todasLasInteraccionesEntreCharacters.Count;
				m_indexDePar.Add(key, value);
				m_todasLasInteraccionesEntreCharacters.Add(interaccionesEntreCharacters);
			}
			else
			{
				interaccionesEntreCharacters = m_todasLasInteraccionesEntreCharacters[value];
			}
			return interaccionesEntreCharacters;
		}

		private void DEBUG_GenerateStackedRandom(float badInteractionTimesMod = 1f, float goodInteractionTimesMod = 1f, float badEmotionDamageMod = 1f, float goodEmotionDamageMod = 1f)
		{
			Character current = MainChar.current;
			Character current2 = TargetChar.current;
			SceneCharacter component = current.GetComponent<SceneCharacter>();
			SceneCharacter component2 = current2.GetComponent<SceneCharacter>();
			InteraccionesEntreCharacters interactionesNotNullEntreChars = GetInteractionesNotNullEntreChars(current, current2);
			EmocionesHumanasValues emocionesHumanasValues = EmocionesHumanasValues.emptyValid;
			foreach (InterationReceivedType item in typeof(InterationReceivedType).GetEnumValoresObject())
			{
				if (item <= InterationReceivedType.None)
				{
					continue;
				}
				float num;
				float num2;
				switch (item)
				{
				case InterationReceivedType.lookAt:
					num = 10000f;
					num2 = 0.1f;
					break;
				case InterationReceivedType.photoshoot:
					num = 1000f;
					num2 = 1f;
					break;
				case InterationReceivedType.putInFront:
					num = 1000f;
					num2 = 0.1f;
					break;
				case InterationReceivedType.caress:
					num = 2000f * goodInteractionTimesMod;
					num2 = 1f;
					break;
				case InterationReceivedType.kiss:
					num = 200f * goodInteractionTimesMod;
					num2 = 2f;
					break;
				case InterationReceivedType.slap:
					num = 50f * badInteractionTimesMod;
					num2 = 50f;
					break;
				case InterationReceivedType.hump:
					num = 2000f;
					num2 = 0.5f;
					break;
				case InterationReceivedType.poke:
					num = 200f;
					num2 = 2f;
					break;
				case InterationReceivedType.dryhump:
					num = 200f;
					num2 = 2f;
					break;
				case InterationReceivedType.lick:
					num = 500f;
					num2 = 2f;
					break;
				case InterationReceivedType.pouringOn:
					num = 1000f;
					num2 = 10f;
					break;
				case InterationReceivedType.pouringIn:
					num = 1000f;
					num2 = 5f;
					break;
				case InterationReceivedType.punch:
					num = 50f * badInteractionTimesMod;
					num2 = 75f;
					break;
				case InterationReceivedType.penetration:
					num = 1000f;
					num2 = 10f;
					break;
				case InterationReceivedType.fingering:
					num = 100f;
					num2 = 3f;
					break;
				case InterationReceivedType.propped:
					num = 50f;
					num2 = 10f;
					break;
				case InterationReceivedType.expose:
					num = 200f * badInteractionTimesMod;
					num2 = 30f;
					break;
				case InterationReceivedType.askToExpose:
					num = 500f * goodInteractionTimesMod;
					num2 = 1f;
					break;
				case InterationReceivedType.forcePose:
					num = 200f * badInteractionTimesMod;
					num2 = 30f;
					break;
				case InterationReceivedType.askToPose:
					num = 500f * goodInteractionTimesMod;
					num2 = 1f;
					break;
				case InterationReceivedType.manipulateBody:
					num = 200f * badInteractionTimesMod;
					num2 = 30f;
					break;
				case InterationReceivedType.guideBody:
					num = 500f * goodInteractionTimesMod;
					num2 = 1f;
					break;
				default:
					throw new ArgumentOutOfRangeException(item.ToString());
				}
				int num3 = Mathf.FloorToInt(num * UnityEngine.Random.Range(0.1f, 1f));
				for (int i = 0; i < num3; i++)
				{
					TriggeringBodyPart triggeringBodyPart = (TriggeringBodyPart)typeof(TriggeringBodyPart).GetEnumRandom();
					SensitiveBodyPart sensitiveBodyPart = (SensitiveBodyPart)typeof(SensitiveBodyPart).GetEnumRandom();
					Emotion emotion = (Emotion)typeof(Emotion).GetEnumRandom();
					if (triggeringBodyPart > TriggeringBodyPart.None && sensitiveBodyPart > SensitiveBodyPart.None && emotion > Emotion.None && EmotionExt.femaleEmotions.Contains(emotion))
					{
						num2 *= (emotion.IsGood() ? goodEmotionDamageMod : badEmotionDamageMod);
						Interaction toReport = default(Interaction);
						toReport.fromID = component.ID.ToString();
						toReport.toID = component2.ID.ToString();
						toReport.fromPart = triggeringBodyPart;
						toReport.toPart = sensitiveBodyPart;
						toReport.interationReceivedType = item;
						toReport.emotion = emotion;
						toReport.date = Singleton<TiempoDeJuego>.instance.now;
						toReport.startTime = sceneTime;
						toReport.endTime = sceneTime + 10f * UnityEngine.Random.value;
						toReport.startFrame = sceneFrames;
						toReport.endFrame = sceneFrames + Mathf.CeilToInt(toReport.duration * 60f);
						toReport.times = Mathf.CeilToInt(10f * UnityEngine.Random.value);
						toReport.damagePercentageDone = num2 * UnityEngine.Random.value;
						toReport.overshootOrUndershootTotal = 1f;
						toReport.damageScoreTotal = 0.5f * (float)toReport.times;
						toReport.emotionAtMaxValueTimes = (DEBUG_DamageEmotions(emotion, toReport.damagePercentageDone, ref emocionesHumanasValues) ? 1 : 0);
						toReport.triggerMaxValueTimes = toReport.emotionAtMaxValueTimes;
						Interaccion interaccion = new Interaccion();
						interaccion.toReport = toReport;
						interaccion.Initiate(current, current2);
						OnInteractionCompleted(interactionesNotNullEntreChars, interaccion.GetKey(), interaccion, Guid.NewGuid(), ref emocionesHumanasValues);
					}
				}
			}
		}

		private static bool DEBUG_DamageEmotions(Emotion emotion, float damage, ref EmocionesHumanasValues emocionesHumanasValues)
		{
			return emotion switch
			{
				Emotion.enjoyment => DEBUG_DamageEmotions(ref emocionesHumanasValues.alegria, damage), 
				Emotion.relief => DEBUG_DamageEmotions(ref emocionesHumanasValues.alivio, damage), 
				Emotion.favorability => DEBUG_DamageEmotions(ref emocionesHumanasValues.consentToHero, damage), 
				Emotion.pleasure => DEBUG_DamageEmotions(ref emocionesHumanasValues.placer, damage), 
				Emotion.arousal => DEBUG_DamageEmotions(ref emocionesHumanasValues.arousal, damage), 
				Emotion.disappointment => DEBUG_DamageEmotions(ref emocionesHumanasValues.decepcion, damage), 
				Emotion.rage => DEBUG_DamageEmotions(ref emocionesHumanasValues.rage, damage), 
				Emotion.pain => DEBUG_DamageEmotions(ref emocionesHumanasValues.dolor, damage), 
				Emotion.fear => DEBUG_DamageEmotions(ref emocionesHumanasValues.fear, damage), 
				_ => throw new ArgumentOutOfRangeException(emotion.ToString()), 
			};
		}

		private static bool DEBUG_DamageEmotions(ref float emotionValue, float damage)
		{
			emotionValue += damage / 100f;
			if (emotionValue >= 1f)
			{
				emotionValue = UnityEngine.Random.Range(0.05f, 0.75f);
				return true;
			}
			return false;
		}

		private void OnInteractionCompleted(InteraccionesEntreCharacters interaccionesEntreCharacters, (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, Interaccion buffered, Guid Estimulo, ref EmocionesHumanasValues emocionesHumanasValues)
		{
			if (!(buffered.from == null) && !(buffered.to == null))
			{
				this.onInteraction?.Invoke(ref buffered.toReport, interaccionesEntreCharacters.bufferedInteraccion, interaccionesEntreCharacters.from.sceneCharacter, interaccionesEntreCharacters.to.sceneCharacter, this);
				if (buffered.canProduceBuff)
				{
					Interaccion stackedInteraction = GetStackedInteraction(interaccionesEntreCharacters.stackedMain, buffered);
					interaccionesEntreCharacters.stackedMain.Stack(stackedInteraction, buffered, ref Estimulo, ref emocionesHumanasValues);
				}
				else
				{
					Interaccion stackedInteraction2 = GetStackedInteraction(interaccionesEntreCharacters.stackedSec, buffered);
					interaccionesEntreCharacters.stackedSec.Stack(stackedInteraction2, buffered, ref Estimulo, ref emocionesHumanasValues);
				}
			}
		}

		private Interaccion GetStackedInteraction(InteraccionesEntreCharacters.Stacked stackedInteractions, Interaccion buffered)
		{
			(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key = (buffered.toReport.fromPart, buffered.toReport.toPart, buffered.toReport.interationReceivedType, buffered.toReport.emotion, buffered.toReport.triggerMaxValue);
			if (!stackedInteractions.IsStacked(key, out var interaccion))
			{
				interaccion = m_poolDeInteracciones.GetItem();
				interaccion.Initiate(buffered.from, buffered.to);
				interaccion.toReport.fromID = buffered.toReport.fromID;
				interaccion.toReport.toID = buffered.toReport.toID;
				interaccion.toReport.fromPart = buffered.toReport.fromPart;
				interaccion.toReport.toPart = buffered.toReport.toPart;
				interaccion.toReport.interationReceivedType = buffered.toReport.interationReceivedType;
				interaccion.toReport.emotion = buffered.toReport.emotion;
				interaccion.toReport.date = buffered.toReport.date;
				interaccion.toReport.startTime = buffered.toReport.startTime;
				interaccion.toReport.endTime = buffered.toReport.startTime;
				interaccion.toReport.startFrame = buffered.toReport.startFrame;
				interaccion.toReport.endFrame = buffered.toReport.startFrame;
				interaccion.toReport.times = 0;
				interaccion.toReport.stacks = 0;
				interaccion.toReport.emotionAtMaxValueTimes = 0;
				interaccion.toReport.triggerMaxValueTimes = 0;
				interaccion.toReport.damagePercentageDone = 0f;
				interaccion.toReport.overshootOrUndershootTotal = 0f;
				interaccion.toReport.damageScoreTotal = 0f;
				if (!stackedInteractions.Add(key, interaccion))
				{
					m_poolDeInteracciones.ReturnItem(interaccion);
				}
			}
			return interaccion;
		}

		private static void AddKeyConbinationsToSingle(Interaccion interaction, ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, ref Guid EstimuloID, Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> singleInteractionDeKeyCombinations, Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Guid> lastIdDeConbinacion, bool canAddTimes, bool fixStartTime, SimplePoolDeClearables<Interaccion> poolDeInteracciones, OnCombinationHandler onCombination)
		{
			if (key.Item1 == TriggeringBodyPart.All || key.Item2 == SensitiveBodyPart.All || key.Item3 == InterationReceivedType.All || key.Item4 == Emotion.All)
			{
				throw new InvalidOperationException("Key is invalid");
			}
			Combonaciones combinacionDeKey = GetCombinacionDeKey(ref key);
			addKeyConbinationsToSingle(ref combinacionDeKey.aaaa, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.aaab, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.aaba, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.aabb, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.abaa, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.abab, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.abba, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.abbb, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.baaa, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.baab, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.baba, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.babb, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.bbaa, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.bbab, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.bbba, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
			addKeyConbinationsToSingle(ref combinacionDeKey.bbbb, interaction, ref EstimuloID, singleInteractionDeKeyCombinations, lastIdDeConbinacion, canAddTimes, fixStartTime, poolDeInteracciones, onCombination);
		}

		private static void addKeyConbinationsToSingle(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) combination, Interaccion interaction, ref Guid EstimuloID, Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> singleInteractionDeKeyCombinations, Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Guid> lastIdDeConbinacion, bool camAddTimes, bool fixStartTime, SimplePoolDeClearables<Interaccion> poolDeInteracciones, OnCombinationHandler onCombination)
		{
			bool flag = camAddTimes;
			if (flag && lastIdDeConbinacion != null)
			{
				flag = !lastIdDeConbinacion.TryGetValue(combination, out var value) || value != EstimuloID;
				lastIdDeConbinacion.AddOrReplase(combination, EstimuloID);
			}
			if (!singleInteractionDeKeyCombinations.TryGetValue(combination, out var value2))
			{
				value2 = poolDeInteracciones.GetItem();
				value2.Initiate(interaction.from, interaction.to);
				value2.toReport.fromID = interaction.toReport.fromID;
				value2.toReport.toID = interaction.toReport.toID;
				value2.toReport.fromPart = combination.Item1;
				value2.toReport.toPart = combination.Item2;
				value2.toReport.interationReceivedType = combination.Item3;
				value2.toReport.emotion = combination.Item4;
				value2.toReport.date = interaction.toReport.date;
				value2.toReport.startTime = interaction.toReport.startTime;
				value2.toReport.endTime = interaction.toReport.startTime;
				value2.toReport.startFrame = interaction.toReport.startFrame;
				value2.toReport.endFrame = interaction.toReport.startFrame;
				value2.toReport.times = 1;
				value2.toReport.stacks = 0;
				value2.toReport.emotionAtMaxValueTimes = 0;
				value2.toReport.triggerMaxValueTimes = 0;
				value2.toReport.damagePercentageDone = 0f;
				value2.toReport.overshootOrUndershootTotal = 0f;
				value2.toReport.damageScoreTotal = 0f;
				value2.StackOnMe(interaction, addTimes: false, fixStartTime: false);
				singleInteractionDeKeyCombinations.Add(combination, value2);
			}
			else
			{
				value2.StackOnMe(interaction, flag, fixStartTime);
			}
			onCombination?.Invoke(ref combination, interaction, value2);
		}

		private static void RemoveKeyConbinationsToSingle(Interaccion interaction, ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) key, Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> singleInteractionDeKeyCombinations, SimplePoolDeClearables<Interaccion> poolDeInteracciones)
		{
			if (key.Item1 == TriggeringBodyPart.All || key.Item2 == SensitiveBodyPart.All || key.Item3 == InterationReceivedType.All || key.Item4 == Emotion.All)
			{
				throw new InvalidOperationException("Key is invalid");
			}
			Combonaciones combinacionDeKey = GetCombinacionDeKey(ref key);
			removeKeyConbinationsToSingle(ref combinacionDeKey.aaaa, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.aaab, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.aaba, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.aabb, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.abaa, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.abab, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.abba, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.abbb, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.baaa, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.baab, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.baba, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.babb, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.bbaa, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.bbab, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.bbba, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
			removeKeyConbinationsToSingle(ref combinacionDeKey.bbbb, interaction, singleInteractionDeKeyCombinations, poolDeInteracciones);
		}

		private static void removeKeyConbinationsToSingle(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) combination, Interaccion interaction, Dictionary<(TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool), Interaccion> singleInteractionDeKeyCombinations, SimplePoolDeClearables<Interaccion> poolDeInteracciones)
		{
			if (singleInteractionDeKeyCombinations.TryGetValue(combination, out var value))
			{
				if (value.toReport.stacks - interaction.toReport.stacks <= 0)
				{
					singleInteractionDeKeyCombinations.Remove(combination);
					poolDeInteracciones.ReturnItem(value);
				}
				else
				{
					value.UnStackOnMe(interaction, removeTimes: false);
				}
			}
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				editorTimeVisible = false,
				text = "toggle recording"
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			if (m_isRecording)
			{
				EndRecordign();
			}
			else
			{
				StartRecording();
			}
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
			DefaultBuffAndDebuffGenerate(MainChar.current.GetComponent<SceneCharacter>(), TargetChar.current.GetComponent<SceneCharacter>(), sceneAborted: false, Singleton<TiempoDeJuego>.instance.now, out var maleBuffByInteractions, out var femaleBuffByInteractions);
			Debug.LogWarning("---From---");
			maleBuffByInteractions.DebugPrint();
			Debug.LogWarning("---To---");
			femaleBuffByInteractions.DebugPrint();
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				text = "Debug Log Buff So Far, (Main Character->Main Target)",
				editorTimeVisible = false
			};
		}

		public override void Aplicar3()
		{
			base.Aplicar3();
			DefaultBuffAndDebuffGenerate(MainChar.current.GetComponent<SceneCharacter>(), TargetChar.current.GetComponent<SceneCharacter>(), sceneAborted: false, Singleton<TiempoDeJuego>.instance.now, out var maleBuffByInteractions, out var femaleBuffByInteractions);
			Debug.LogWarning("---From---");
			maleBuffByInteractions.DebugPrint();
			Debug.LogWarning("---To---");
			femaleBuffByInteractions.DebugPrint();
			maleBuffByInteractions.Apply();
			femaleBuffByInteractions.Apply();
			EndRecordign();
			StartRecording();
		}

		public override SingletonEditorBotones Boton3()
		{
			return new SingletonEditorBotones
			{
				text = "Debug, Apply And Reset Buff So Far, (Main Character->Main Target)",
				editorTimeVisible = false
			};
		}

		public override void Aplicar4()
		{
			base.Aplicar4();
			DEBUG_GenerateStackedRandom(10f, 0.1f, 10f, 0.1f);
		}

		public override SingletonEditorBotones Boton4()
		{
			return new SingletonEditorBotones
			{
				text = "Generate Random Interactions (BAD), (Main Character->Main Target)",
				editorTimeVisible = false
			};
		}

		public override void Aplicar5()
		{
			base.Aplicar4();
			DEBUG_GenerateStackedRandom(0.1f, 10f, 0.1f, 10f);
		}

		public override SingletonEditorBotones Boton5()
		{
			return new SingletonEditorBotones
			{
				text = "Generate Random Interactions (GOOD), (Main Character->Main Target)",
				editorTimeVisible = false
			};
		}

		public void DefaultBuffAndDebuffGenerate(SceneCharacter male, SceneCharacter female, bool sceneAborted, DateTime now, out SceneCharacterFromToBuffAndDebuff maleBuffByInteractions, out SceneCharacterFromToBuffAndDebuff femaleBuffByInteractions)
		{
			maleBuffByInteractions = DefaultBuffAndDebuffGenerateForMales(male, female.ID, sceneAborted, now);
			femaleBuffByInteractions = DefaultBuffAndDebuffGenerateForFemales(female, male.ID, sceneAborted, now, otherIsPermanentHero: true);
		}

		public void DefaultBuffAndDebuffGenerate(SceneCharacter male, Guid female, bool sceneAborted, DateTime now, out SceneCharacterFromToBuffAndDebuff maleBuffByInteractions)
		{
			throw new NotImplementedException("por ahora en jobs no se necesita un job q las female sean desechables");
		}

		public void DefaultBuffAndDebuffGenerateOnlyFemale(Guid male, SceneCharacter female, bool sceneAborted, DateTime now, out SceneCharacterFromToBuffAndDebuff femaleBuffByInteractions)
		{
			femaleBuffByInteractions = DefaultBuffAndDebuffGenerateForFemales(female, male, sceneAborted, now, otherIsPermanentHero: false);
		}

		public void DefaultBuffAndDebuffGenerateOnlyMale(Guid female, SceneCharacter male, bool sceneAborted, DateTime now, out SceneCharacterFromToBuffAndDebuff maleBuffByInteractions)
		{
			maleBuffByInteractions = DefaultBuffAndDebuffGenerateForMales(male, female, sceneAborted, now);
		}

		private SceneCharacterFromToBuffAndDebuff DefaultBuffAndDebuffGenerateForFemales(SceneCharacter female, Guid other, bool sceneAborted, DateTime now, bool otherIsPermanentHero)
		{
			SceneCharacterFromToBuffAndDebuff sceneCharacterFromToBuffAndDebuff = new SceneCharacterFromToBuffAndDebuff(female);
			sceneCharacterFromToBuffAndDebuff.BuffOnKarma = new Dictionary<ITuple, BuffOnKarma>();
			sceneCharacterFromToBuffAndDebuff.BuffOnPersonalityTrait = new Dictionary<ITuple, BuffOnPersonalityTrait>();
			sceneCharacterFromToBuffAndDebuff.BuffOnDesires = new Dictionary<ITuple, BuffOnDesires>();
			sceneCharacterFromToBuffAndDebuff.BuffOnFavorabilityReqOfInteraction = new Dictionary<ITuple, BuffOnFavorabilityReqOfInteraction>();
			sceneCharacterFromToBuffAndDebuff.BuffOnInteraction = new Dictionary<ITuple, BuffOnInteraction>();
			sceneCharacterFromToBuffAndDebuff.BuffOnEmotionAura = new Dictionary<ITuple, BuffOnEmotionAura>();
			sceneCharacterFromToBuffAndDebuff.BuffOnEmotionTowardCharacter = new Dictionary<ITuple, BuffOnEmotionTowardCharacter>();
			sceneCharacterFromToBuffAndDebuff.BuffOnEmotion = new Dictionary<ITuple, BuffOnEmotion>();
			sceneCharacterFromToBuffAndDebuff.BuffOnHoleWearingWalls = new Dictionary<ITuple, BuffOnHoleWearingWalls>();
			sceneCharacterFromToBuffAndDebuff.BuffOnHoleWearingBottom = new Dictionary<ITuple, BuffOnHoleWearingBottom>();
			sceneCharacterFromToBuffAndDebuff.BuffOnHoleWearingMotion = new Dictionary<ITuple, BuffOnHoleWearingMotion>();
			sceneCharacterFromToBuffAndDebuff.BuffOnOxygenDemand = new Dictionary<ITuple, BuffOnOxygenDemand>();
			Guid iD = female.ID;
			DefaultBuffAndDebuffGenerator.GenerateBuffOnKarmaBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnKarma);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnPersonalityTraitBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnPersonalityTrait);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnDesiresBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnDesires);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnFavorabilityReqOfInteractionBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnFavorabilityReqOfInteraction);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnInteractionBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnInteraction);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnEmotionAuraBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnEmotionAura);
			if (otherIsPermanentHero)
			{
				DefaultBuffAndDebuffGenerator.GenerateBuffOnEmotionTowardCharacterBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnEmotionTowardCharacter);
			}
			DefaultBuffAndDebuffGenerator.GenerateBuffOnEmotionBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnEmotion);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnHoleWearingWallsBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnHoleWearingWalls);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnHoleWearingBottomBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnHoleWearingBottom);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnHoleWearingMotionBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnHoleWearingMotion);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnOxygenDemandBySceneInteractionsForFemales(this, other, iD, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnOxygenDemand);
			return sceneCharacterFromToBuffAndDebuff;
		}

		private SceneCharacterFromToBuffAndDebuff DefaultBuffAndDebuffGenerateForMales(SceneCharacter male, Guid other, bool sceneAborted, DateTime now)
		{
			SceneCharacterFromToBuffAndDebuff sceneCharacterFromToBuffAndDebuff = new SceneCharacterFromToBuffAndDebuff(male);
			sceneCharacterFromToBuffAndDebuff.BuffOnKarma = new Dictionary<ITuple, BuffOnKarma>();
			sceneCharacterFromToBuffAndDebuff.BuffOnEmotionAura = new Dictionary<ITuple, BuffOnEmotionAura>();
			sceneCharacterFromToBuffAndDebuff.BuffOnEmotion = new Dictionary<ITuple, BuffOnEmotion>();
			sceneCharacterFromToBuffAndDebuff.BuffOnEyaculationTimes = new Dictionary<ITuple, BuffOnEyaculationTimes>();
			sceneCharacterFromToBuffAndDebuff.BuffOnEyaculationAmount = new Dictionary<ITuple, BuffOnEyaculationAmount>();
			Guid iD = male.ID;
			DefaultBuffAndDebuffGenerator.GenerateBuffOnKarmaBySceneInteractionsForMales(this, iD, other, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnKarma);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnEmotionAuraBySceneInteractionsForMales(this, iD, other, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnEmotionAura);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnEmotionBySceneInteractionsForMales(this, iD, other, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnEmotion);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnEyacTimesBySceneInteractionsForMales(this, iD, other, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnEyaculationTimes);
			DefaultBuffAndDebuffGenerator.GenerateBuffOnEyacAmountBySceneInteractionsForMales(this, iD, other, sceneAborted, now, sceneCharacterFromToBuffAndDebuff.BuffOnEyaculationAmount);
			return sceneCharacterFromToBuffAndDebuff;
		}

		public static Combonaciones GetCombinacionDeKey(ref (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) Key)
		{
			if (!CombinacionesDeKey.TryGetValue(Key, out var value))
			{
				value = new Combonaciones(Key);
				CombinacionesDeKey.Add(Key, value);
			}
			return value;
		}
	}
}
