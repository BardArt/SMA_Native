using System;
using System.Globalization;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.Intections
{
	[Serializable]
	public struct Interaction
	{
		[NonSerialized]
		private DateTime? m_date;

		public string fromID;

		public string toID;

		public TriggeringBodyPart fromPart;

		public SensitiveBodyPart toPart;

		public InterationReceivedType interationReceivedType;

		public Emotion emotion;

		public string dateString;

		public float startTime;

		public float endTime;

		public int startFrame;

		public int endFrame;

		public int times;

		public int stacks;

		public float damagePercentageDone;

		public int emotionAtMaxValueTimes;

		public int triggerMaxValueTimes;

		public float overshootOrUndershootTotal;

		public float damageScoreTotal;

		public float overshootOrUndershoot
		{
			get
			{
				if (stacks > 0)
				{
					return overshootOrUndershootTotal / (float)stacks;
				}
				return 0f;
			}
		}

		public float damageScore
		{
			get
			{
				if (stacks > 0)
				{
					return damageScoreTotal / (float)stacks;
				}
				return 0f;
			}
		}

		public float scoredDamagePercentageDone => damagePercentageDone * damageScore * 2f;

		public float damagePercentagePerSecond
		{
			get
			{
				if (duration != 0f)
				{
					return damagePercentageDone / duration;
				}
				return 0f;
			}
		}

		public bool emotionAtMaxValue => emotionAtMaxValueTimes > 0;

		public bool triggerMaxValue => triggerMaxValueTimes > 0;

		public float duration => endTime - startTime;

		public int frames => endFrame - startFrame;

		public bool isValid
		{
			get
			{
				if (toID != null && toPart != SensitiveBodyPart.None && fromPart != TriggeringBodyPart.None && interationReceivedType != InterationReceivedType.None && emotion != Emotion.None && times > 0)
				{
					return stacks > 0;
				}
				return false;
			}
		}

		public DateTime date
		{
			get
			{
				if (!m_date.HasValue)
				{
					if (string.IsNullOrWhiteSpace(dateString))
					{
						m_date = DateTime.MinValue;
					}
					else
					{
						m_date = Deserialize(dateString);
					}
				}
				return m_date.Value;
			}
			set
			{
				m_date = value;
				dateString = Serialize(value);
			}
		}

		public static void AddFromDifferentRecordings(ref Interaction mutable, ref Interaction inmutable)
		{
			float num = mutable.duration;
			float num2 = inmutable.duration;
			int num3 = mutable.frames;
			int num4 = inmutable.frames;
			StackFromSameRecording(ref mutable, ref inmutable, addTimes: false, fixStartTime: false);
			mutable.startTime = 0f;
			mutable.startFrame = 0;
			mutable.endTime = num + num2;
			mutable.endFrame = num3 + num4;
			mutable.times += inmutable.times;
			DateTime dateTime = mutable.date;
			DateTime dateTime2 = inmutable.date;
			mutable.date = ((dateTime < dateTime2) ? dateTime : dateTime2);
		}

		public static void AddFromSameRecording(ref Interaction toReport, ref Interaction newInteraccion)
		{
			StackFromSameRecording(ref toReport, ref newInteraccion, addTimes: false, fixStartTime: true);
			toReport.times += newInteraccion.times;
			DateTime dateTime = toReport.date;
			DateTime dateTime2 = newInteraccion.date;
			toReport.date = ((dateTime < dateTime2) ? dateTime : dateTime2);
		}

		public static void StackFromSameRecording(ref Interaction toReport, ref Interaction newInteraccion, bool addTimes, bool fixStartTime)
		{
			if (addTimes)
			{
				toReport.times++;
			}
			toReport.stacks++;
			if (fixStartTime)
			{
				float num = newInteraccion.startTime - toReport.endTime;
				int num2 = newInteraccion.startFrame - toReport.endFrame;
				if (num > 0f)
				{
					toReport.startTime += num;
				}
				if (num2 > 0)
				{
					toReport.startFrame += num2;
				}
			}
			toReport.endTime = Mathf.Max(newInteraccion.endTime, toReport.endTime);
			toReport.endFrame = Mathf.Max(newInteraccion.endFrame, toReport.endFrame);
			toReport.emotionAtMaxValueTimes = (toReport.emotionAtMaxValue ? Mathf.Clamp(toReport.emotionAtMaxValueTimes + newInteraccion.emotionAtMaxValueTimes, 1, int.MaxValue) : 0);
			toReport.triggerMaxValueTimes = (toReport.triggerMaxValue ? Mathf.Clamp(toReport.triggerMaxValueTimes + newInteraccion.triggerMaxValueTimes, 1, int.MaxValue) : 0);
			toReport.damagePercentageDone += newInteraccion.damagePercentageDone;
			toReport.overshootOrUndershootTotal += newInteraccion.overshootOrUndershoot;
			toReport.damageScoreTotal += newInteraccion.damageScore;
		}

		public static void UnStack(ref Interaction toReport, ref Interaction oldInteraccion, bool removeTimes)
		{
			if (removeTimes)
			{
				toReport.times--;
			}
			toReport.stacks -= oldInteraccion.stacks;
			toReport.emotionAtMaxValueTimes = (toReport.emotionAtMaxValue ? Mathf.Clamp(toReport.emotionAtMaxValueTimes - oldInteraccion.emotionAtMaxValueTimes, 1, int.MaxValue) : 0);
			toReport.triggerMaxValueTimes = (toReport.triggerMaxValue ? Mathf.Clamp(toReport.triggerMaxValueTimes - oldInteraccion.triggerMaxValueTimes, 1, int.MaxValue) : 0);
			toReport.damagePercentageDone -= oldInteraccion.damagePercentageDone;
			toReport.overshootOrUndershootTotal -= oldInteraccion.overshootOrUndershoot;
			toReport.damageScoreTotal -= oldInteraccion.damageScore;
		}

		public (TriggeringBodyPart, SensitiveBodyPart, InterationReceivedType, Emotion, bool) GetKey()
		{
			return (fromPart, toPart, interationReceivedType, emotion, triggerMaxValue);
		}

		public float GetScoredDamagePercentageDone(float mod, float defaultMod = 2f)
		{
			return damagePercentageDone * damageScore * mod * defaultMod;
		}

		public float GetScoredAndAddedDamagePercentageDone(float mod, float add, float defaultMod = 2f)
		{
			return damagePercentageDone * damageScore * mod * defaultMod + add;
		}

		public InteractionToDisk ToDiskInter()
		{
			return new InteractionToDisk
			{
				fID = fromID,
				tID = toID,
				fP = fromPart,
				tP = toPart,
				typ = interationReceivedType,
				emo = emotion,
				dS = dateString,
				sT = startTime,
				eT = endTime,
				sF = startFrame,
				eF = endFrame,
				ts = stacks,
				tss = times,
				dmg = damagePercentageDone,
				emoMxTs = emotionAtMaxValueTimes,
				tggMxTs = triggerMaxValueTimes,
				off = overshootOrUndershootTotal,
				dmgS = damageScoreTotal
			};
		}

		public static string Serialize(DateTime dateTime)
		{
			return dateTime.ToString("o", CultureInfo.InvariantCulture);
		}

		public static DateTime Deserialize(string date)
		{
			if (string.IsNullOrWhiteSpace(date))
			{
				return DateTime.MinValue;
			}
			if (DateTime.TryParseExact(date, "o", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
			{
				return result;
			}
			if (DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
			{
				return result;
			}
			if (DateTime.TryParse(date, out result))
			{
				return result;
			}
			return DateTime.MinValue;
		}
	}
}
