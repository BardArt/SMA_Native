namespace Assets
{
	public static class ___ICharacterEXT
	{
		public static ICharacter GetMasterRoot(this ICharacter charr)
		{
			ICharacter master = charr.master;
			if (master == null)
			{
				return null;
			}
			do
			{
				charr = master;
				master = charr.master;
			}
			while (master != null);
			return charr;
		}
	}
}
