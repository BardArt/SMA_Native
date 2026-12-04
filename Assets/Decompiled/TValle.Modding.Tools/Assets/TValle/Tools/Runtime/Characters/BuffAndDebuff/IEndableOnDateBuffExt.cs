using System;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	public static class IEndableOnDateBuffExt
	{
		public static int DaysToBuffEndHour(this DateTime now, int daysToAdd)
		{
			return Convert.ToInt32((now.AddDays(daysToAdd) - DateTime.MinValue).TotalHours);
		}
	}
}
