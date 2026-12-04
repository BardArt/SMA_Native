using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class SpotScoreExt
	{
		public static float SpotScoreToWeight(this SpotScore score)
		{
			return score switch
			{
				SpotScore.fuera => 0.45f, 
				SpotScore.cercano => 0.75f, 
				SpotScore.casiEnSpot => 0.9f, 
				SpotScore.enSpot => 1f, 
				_ => throw new ArgumentOutOfRangeException(score.ToString()), 
			};
		}
	}
}
