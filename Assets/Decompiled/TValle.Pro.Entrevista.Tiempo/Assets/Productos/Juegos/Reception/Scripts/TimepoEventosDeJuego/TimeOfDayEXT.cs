using System;

namespace Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego
{
	public static class TimeOfDayEXT
	{
		public static TimeOfDay GetTimeOfDay(this DateTime dateTime)
		{
			int hours = dateTime.TimeOfDay.Hours;
			if (hours >= 6 && hours < 12)
			{
				return TimeOfDay.morning;
			}
			if (hours >= 12 && hours < 18)
			{
				return TimeOfDay.afternoon;
			}
			throw new NotSupportedException();
		}
	}
}
