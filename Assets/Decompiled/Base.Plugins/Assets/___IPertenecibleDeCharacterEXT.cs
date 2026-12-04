namespace Assets
{
	public static class ___IPertenecibleDeCharacterEXT
	{
		public static ICharacter GetRootOwner(this IPertenecibleDeCharacter obj)
		{
			if (obj.inmediateOwner?.master != null)
			{
				return obj.inmediateOwner.GetMasterRoot();
			}
			return obj.inmediateOwner;
		}
	}
}
