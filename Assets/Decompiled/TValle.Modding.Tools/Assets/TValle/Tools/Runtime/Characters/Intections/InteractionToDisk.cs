using System;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;

namespace Assets.TValle.Tools.Runtime.Characters.Intections
{
	[Serializable]
	public struct InteractionToDisk
	{
		public string fID;

		public string tID;

		public TriggeringBodyPart fP;

		public SensitiveBodyPart tP;

		public InterationReceivedType typ;

		public Emotion emo;

		public string dS;

		public float sT;

		public float eT;

		public int sF;

		public int eF;

		public int ts;

		public int tss;

		public float dmg;

		public int emoMxTs;

		public int tggMxTs;

		public float off;

		public float dmgS;

		public Interaction ToInter()
		{
			Interaction result = new Interaction
			{
				fromID = fID,
				toID = tID,
				fromPart = fP,
				toPart = tP,
				interationReceivedType = typ,
				emotion = emo,
				dateString = dS,
				startTime = sT,
				endTime = eT,
				startFrame = sF,
				endFrame = eF,
				stacks = ts,
				times = tss,
				damagePercentageDone = dmg,
				emotionAtMaxValueTimes = emoMxTs,
				triggerMaxValueTimes = tggMxTs,
				overshootOrUndershootTotal = off,
				damageScoreTotal = dmgS
			};
			if (result.times <= 0)
			{
				result.times = 1;
			}
			if (result.stacks <= 0)
			{
				result.stacks = 1;
			}
			return result;
		}
	}
}
