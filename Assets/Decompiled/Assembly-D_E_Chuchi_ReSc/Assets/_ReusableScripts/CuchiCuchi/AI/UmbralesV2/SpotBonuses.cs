using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2
{
	[Serializable]
	public struct SpotBonuses
	{
		public float cercano;

		public float casiEnSpot;

		public float enSpot;

		public static SpotBonuses none => new SpotBonuses
		{
			cercano = 1f,
			casiEnSpot = 1f,
			enSpot = 1f
		};

		public static SpotBonuses @default => new SpotBonuses
		{
			cercano = 1.15f,
			casiEnSpot = 1.45f,
			enSpot = 2f
		};

		public static SpotBonuses suave => new SpotBonuses
		{
			cercano = 1.05f,
			casiEnSpot = 1.15f,
			enSpot = 1.35f
		};

		public float GetBonus(SpotScore spotScore)
		{
			float result = 1f;
			switch (spotScore)
			{
			case SpotScore.cercano:
				result = cercano;
				break;
			case SpotScore.casiEnSpot:
				result = casiEnSpot;
				break;
			case SpotScore.enSpot:
				result = enSpot;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case SpotScore.fuera:
				break;
			}
			return result;
		}
	}
}
