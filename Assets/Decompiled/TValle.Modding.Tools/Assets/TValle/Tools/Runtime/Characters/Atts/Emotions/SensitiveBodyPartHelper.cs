using System;
using System.Collections.Generic;

namespace Assets.TValle.Tools.Runtime.Characters.Atts.Emotions
{
	public static class SensitiveBodyPartHelper
	{
		public static readonly IReadOnlyList<SensitiveBodyPart> facialParts;

		public static readonly IReadOnlyList<SensitiveBodyPart> assParts;

		public static readonly IReadOnlyList<SensitiveBodyPart> crotchParts;

		public static readonly IReadOnlyList<SensitiveBodyPart> breastParts;

		static SensitiveBodyPartHelper()
		{
			facialParts = new List<SensitiveBodyPart>
			{
				SensitiveBodyPart.jaw,
				SensitiveBodyPart.nose,
				SensitiveBodyPart.cheeks,
				SensitiveBodyPart.eyebrows,
				SensitiveBodyPart.temples,
				SensitiveBodyPart.forehead,
				SensitiveBodyPart.ears,
				SensitiveBodyPart.lips,
				SensitiveBodyPart.tongue,
				SensitiveBodyPart.eyeballs,
				SensitiveBodyPart.eyes,
				SensitiveBodyPart.head,
				SensitiveBodyPart.throat,
				SensitiveBodyPart.throatBottom,
				SensitiveBodyPart.throatWalls
			};
			breastParts = new List<SensitiveBodyPart>
			{
				SensitiveBodyPart.breasts,
				SensitiveBodyPart.nipples
			};
			assParts = new List<SensitiveBodyPart>
			{
				SensitiveBodyPart.coccyx,
				SensitiveBodyPart.buttocks,
				SensitiveBodyPart.perineum,
				SensitiveBodyPart.anus,
				SensitiveBodyPart.anusBottom,
				SensitiveBodyPart.anusWalls
			};
			crotchParts = new List<SensitiveBodyPart>
			{
				SensitiveBodyPart.legs,
				SensitiveBodyPart.crotch,
				SensitiveBodyPart.clitorisOrPenis,
				SensitiveBodyPart.vaginalLipsOrBalls,
				SensitiveBodyPart.vag,
				SensitiveBodyPart.vagBottom,
				SensitiveBodyPart.vagWalls
			};
		}

		public static bool CanBePenetrated(this SensitiveBodyPart parte)
		{
			if ((uint)(parte - 38) <= 8u)
			{
				return true;
			}
			return false;
		}

		public static bool TryInverse(this SensitiveBodyPart parte, out TriggeringBodyPart triggeringBodyPart)
		{
			triggeringBodyPart = TriggeringBodyPart.None;
			switch (parte)
			{
			case SensitiveBodyPart.All:
			case SensitiveBodyPart.None:
				return false;
			case SensitiveBodyPart.head:
			case SensitiveBodyPart.temples:
			case SensitiveBodyPart.forehead:
			case SensitiveBodyPart.nose:
			case SensitiveBodyPart.cheeks:
			case SensitiveBodyPart.eyebrows:
			case SensitiveBodyPart.ears:
			case SensitiveBodyPart.neck:
			case SensitiveBodyPart.shoulders:
			case SensitiveBodyPart.armpits:
			case SensitiveBodyPart.arms:
			case SensitiveBodyPart.chest:
			case SensitiveBodyPart.breasts:
			case SensitiveBodyPart.nipples:
			case SensitiveBodyPart.back:
			case SensitiveBodyPart.abdomen:
			case SensitiveBodyPart.waist:
			case SensitiveBodyPart.hips:
			case SensitiveBodyPart.belly:
			case SensitiveBodyPart.navel:
			case SensitiveBodyPart.coccyx:
			case SensitiveBodyPart.buttocks:
			case SensitiveBodyPart.crotch:
			case SensitiveBodyPart.perineum:
				triggeringBodyPart = TriggeringBodyPart.torso;
				break;
			case SensitiveBodyPart.eyes:
			case SensitiveBodyPart.eyeballs:
				triggeringBodyPart = TriggeringBodyPart.eyes;
				break;
			case SensitiveBodyPart.jaw:
			case SensitiveBodyPart.lips:
			case SensitiveBodyPart.throat:
			case SensitiveBodyPart.throatBottom:
			case SensitiveBodyPart.throatWalls:
				triggeringBodyPart = TriggeringBodyPart.mouth;
				break;
			case SensitiveBodyPart.tongue:
				triggeringBodyPart = TriggeringBodyPart.tongue;
				break;
			case SensitiveBodyPart.forearms:
			case SensitiveBodyPart.hands:
				triggeringBodyPart = TriggeringBodyPart.hand;
				break;
			case SensitiveBodyPart.vaginalLipsOrBalls:
			case SensitiveBodyPart.clitorisOrPenis:
				triggeringBodyPart = TriggeringBodyPart.penis;
				break;
			case SensitiveBodyPart.legs:
			case SensitiveBodyPart.knees:
			case SensitiveBodyPart.calf:
			case SensitiveBodyPart.feet:
				triggeringBodyPart = TriggeringBodyPart.leg;
				break;
			case SensitiveBodyPart.vag:
			case SensitiveBodyPart.vagBottom:
			case SensitiveBodyPart.vagWalls:
				triggeringBodyPart = TriggeringBodyPart.vagina;
				break;
			case SensitiveBodyPart.anus:
			case SensitiveBodyPart.anusBottom:
			case SensitiveBodyPart.anusWalls:
				triggeringBodyPart = TriggeringBodyPart.anus;
				break;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
			return true;
		}
	}
}
