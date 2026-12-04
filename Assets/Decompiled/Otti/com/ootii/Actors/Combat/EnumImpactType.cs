namespace com.ootii.Actors.Combat
{
	public class EnumImpactType
	{
		public const int OTHER = 0;

		public const int SLASH = 1;

		public const int PIERCE = 2;

		public const int BLUDGEON = 3;

		public const int IMMERSE = 4;

		public const int MENTAL = 5;

		public static string[] Names = new string[6] { "Other", "Slash", "Pierce", "Bludgeon", "Immerse", "Mental" };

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
