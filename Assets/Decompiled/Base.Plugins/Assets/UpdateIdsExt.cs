namespace Assets
{
	public static class UpdateIdsExt
	{
		public static bool IsCurrent(this UpdateAutoId id)
		{
			return UpdateAutoId.isCurrent(id);
		}

		public static bool IsCurrent(this ForcedFixedUpdateId id)
		{
			return ForcedFixedUpdateId.isCurrent(id);
		}

		public static bool IsCurrent(this ForcedUpdateId id)
		{
			return ForcedUpdateId.isCurrent(id);
		}
	}
}
