using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.TValle.Tools.Runtime.Characters.Atts.Emotions
{
	public static class TriggeringBodyPartHelper
	{
		public static readonly IReadOnlyList<TriggeringBodyPart> canPenetrateParts;

		public static readonly IReadOnlyList<TriggeringBodyPart> canTouchParts;

		static TriggeringBodyPartHelper()
		{
			canPenetrateParts = new List<TriggeringBodyPart>
			{
				TriggeringBodyPart.penis,
				TriggeringBodyPart.finger,
				TriggeringBodyPart.toy,
				TriggeringBodyPart.toyApplicator,
				TriggeringBodyPart.tongue,
				TriggeringBodyPart.tool
			}.ToHashSet().ToArray();
			canTouchParts = new List<TriggeringBodyPart>
			{
				TriggeringBodyPart.penis,
				TriggeringBodyPart.finger,
				TriggeringBodyPart.toy,
				TriggeringBodyPart.toyApplicator,
				TriggeringBodyPart.tongue,
				TriggeringBodyPart.tool,
				TriggeringBodyPart.torso,
				TriggeringBodyPart.hand,
				TriggeringBodyPart.leg,
				TriggeringBodyPart.semen,
				TriggeringBodyPart.vagina,
				TriggeringBodyPart.anus,
				TriggeringBodyPart.water,
				TriggeringBodyPart.lubricant,
				TriggeringBodyPart.orine
			}.ToHashSet().ToArray();
		}

		public static bool TryInverse(this TriggeringBodyPart parte, out SensitiveBodyPart sensitiveBodyPart)
		{
			sensitiveBodyPart = SensitiveBodyPart.None;
			switch (parte)
			{
			case TriggeringBodyPart.All:
			case TriggeringBodyPart.None:
			case TriggeringBodyPart.notSpecified:
			case TriggeringBodyPart.toy:
			case TriggeringBodyPart.semen:
			case TriggeringBodyPart.water:
			case TriggeringBodyPart.lubricant:
			case TriggeringBodyPart.orine:
			case TriggeringBodyPart.toyApplicator:
			case TriggeringBodyPart.tool:
				return false;
			case TriggeringBodyPart.eyes:
				sensitiveBodyPart = SensitiveBodyPart.eyes;
				break;
			case TriggeringBodyPart.mouth:
				sensitiveBodyPart = SensitiveBodyPart.throat;
				break;
			case TriggeringBodyPart.torso:
				sensitiveBodyPart = SensitiveBodyPart.chest;
				break;
			case TriggeringBodyPart.hand:
				sensitiveBodyPart = SensitiveBodyPart.hands;
				break;
			case TriggeringBodyPart.finger:
				sensitiveBodyPart = SensitiveBodyPart.hands;
				break;
			case TriggeringBodyPart.leg:
				sensitiveBodyPart = SensitiveBodyPart.legs;
				break;
			case TriggeringBodyPart.tongue:
				sensitiveBodyPart = SensitiveBodyPart.tongue;
				break;
			case TriggeringBodyPart.penis:
				sensitiveBodyPart = SensitiveBodyPart.clitorisOrPenis;
				break;
			case TriggeringBodyPart.vagina:
				sensitiveBodyPart = SensitiveBodyPart.vag;
				break;
			case TriggeringBodyPart.anus:
				sensitiveBodyPart = SensitiveBodyPart.anus;
				break;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
			return true;
		}
	}
}
