using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class HumanTraitScoreEXT
	{
		public static int GetValorPolarizadoDeScore(this HumanTraitScore score)
		{
			return score switch
			{
				HumanTraitScore.normal => 0, 
				HumanTraitScore.alto => 1, 
				HumanTraitScore.muyAlto => 2, 
				HumanTraitScore.bajo => -1, 
				HumanTraitScore.muyBajo => -2, 
				_ => throw new ArgumentOutOfRangeException(score.ToString()), 
			};
		}

		public static float GetWeigthDeScore(this HumanTraitScore score)
		{
			int valorPolarizadoDeScore = score.GetValorPolarizadoDeScore();
			return MathfExtension.InverseLerpConMedio(-2f, 0f, 2f, valorPolarizadoDeScore);
		}

		public static int GetValorPolarizadoDeScore(this HumanTraitScore scoreA, HumanTraitScore scoreB)
		{
			return Mathf.Clamp(Mathf.RoundToInt(((float)scoreA.GetValorPolarizadoDeScore() + (float)scoreB.GetValorPolarizadoDeScore()) / 2f), -2, 2);
		}

		public static int GetValorPolarizadoDeScore(this HumanTraitScore scoreA, HumanTraitScore scoreB, HumanTraitScore scoreC)
		{
			return Mathf.Clamp(Mathf.RoundToInt(((float)scoreA.GetValorPolarizadoDeScore() + (float)scoreB.GetValorPolarizadoDeScore() + (float)scoreC.GetValorPolarizadoDeScore()) / 3f), -2, 2);
		}

		public static int GetValorPolarizadoDeScore(this HumanTraitScore scoreA, HumanTraitScore scoreB, HumanTraitScore scoreC, HumanTraitScore scoreD)
		{
			return Mathf.Clamp(Mathf.RoundToInt(((float)scoreA.GetValorPolarizadoDeScore() + (float)scoreB.GetValorPolarizadoDeScore() + (float)scoreC.GetValorPolarizadoDeScore() + (float)scoreD.GetValorPolarizadoDeScore()) / 4f), -2, 2);
		}

		public static int GetValorPolarizadoDeScore(this HumanTraitScore scoreA, HumanTraitScore scoreB, HumanTraitScore scoreC, HumanTraitScore scoreD, HumanTraitScore scoreE)
		{
			return Mathf.Clamp(Mathf.RoundToInt(((float)scoreA.GetValorPolarizadoDeScore() + (float)scoreB.GetValorPolarizadoDeScore() + (float)scoreC.GetValorPolarizadoDeScore() + (float)scoreD.GetValorPolarizadoDeScore() + (float)scoreE.GetValorPolarizadoDeScore()) / 5f), -2, 2);
		}
	}
}
