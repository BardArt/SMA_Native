namespace com.ootii.Actors.Combat
{
	public class EnumDamageType
	{
		public const int OTHER = 0;

		public const int PHYSICAL = 1;

		public const int FIRE = 2;

		public const int COLD = 3;

		public const int ELECTRIC = 4;

		public const int POISON = 5;

		public const int ACID = 6;

		public const int SOUND = 7;

		public const int SMELL = 8;

		public const int ARCANE = 9;

		public const int PSYCHIC = 10;

		public const int HOLY = 11;

		public const int UNHOLY = 12;

		public static string[] Names = new string[13]
		{
			"Other", "Physical", "Fire", "Cold", "Electric", "Poison", "Acid", "Sound", "Smell", "Arcane",
			"Psychic", "Holy", "Unholy"
		};

		public static int GetEnum(string rName)
		{
			for (int i = 0; i < Names.Length; i++)
			{
				if (Names[i].ToLower() == rName.ToLower())
				{
					return i;
				}
			}
			return 0;
		}
	}
}
