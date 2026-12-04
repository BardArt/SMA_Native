using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;

namespace Assets.TValle.Tools.Runtime.Characters.Intections
{
	public static class InterationReceivedTypeEXT
	{
		public static bool IsContextValid(this InterationReceivedType inter, Emotion emo)
		{
			if (emo == Emotion.pain)
			{
				switch (inter)
				{
				case InterationReceivedType.lookAt:
				case InterationReceivedType.photoshoot:
				case InterationReceivedType.putInFront:
				case InterationReceivedType.pouringOn:
				case InterationReceivedType.pouringIn:
				case InterationReceivedType.askToExpose:
				case InterationReceivedType.askToPose:
				case InterationReceivedType.guideBody:
					return false;
				default:
					return true;
				}
			}
			return true;
		}

		public static bool TryInverse(this InterationReceivedType inter, out InterationReceivedType interInversed)
		{
			interInversed = inter;
			switch (inter)
			{
			case InterationReceivedType.All:
			case InterationReceivedType.None:
				return false;
			case InterationReceivedType.handJob:
				interInversed = InterationReceivedType.dryhump;
				break;
			}
			return true;
		}
	}
}
