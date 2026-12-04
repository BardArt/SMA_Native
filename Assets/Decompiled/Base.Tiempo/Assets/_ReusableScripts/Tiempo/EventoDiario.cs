using System;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class EventoDiario : EventoDiarioBase
	{
		public override DateTime StartDateTime
		{
			get
			{
				DateTime dateTime = CurrentDate();
				if (startDay > dateTime.DayOfWeek)
				{
					return EventoTemporal.GetNextWeekday(dateTime, startDay);
				}
				if (startDay < dateTime.DayOfWeek)
				{
					return EventoTemporal.GetLastWeekday(dateTime, startDay);
				}
				return dateTime;
			}
		}

		public override DateTime EndDateTime
		{
			get
			{
				DateTime start = CurrentDate();
				if (endDay > start.DayOfWeek)
				{
					return EventoTemporal.GetNextWeekday(start, endDay).AddDays(1.0);
				}
				if (endDay < start.DayOfWeek)
				{
					return EventoTemporal.GetLastWeekday(start, endDay).AddDays(1.0);
				}
				return start.AddDays(1.0);
			}
		}

		public override DateTime NextStartDateTime => EventoTemporal.GetNextWeekday(CurrentDate().AddDays(1.0), startDay);
	}
}
