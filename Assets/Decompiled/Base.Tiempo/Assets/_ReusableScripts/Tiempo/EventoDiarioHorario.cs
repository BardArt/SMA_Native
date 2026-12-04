using System;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class EventoDiarioHorario : EventoDiarioHorarioBase
	{
		public override DateTime StartDateTime
		{
			get
			{
				DateTime dateTime = CurrentDate();
				if (startDay > dateTime.DayOfWeek)
				{
					return EventoTemporal.GetNextWeekday(dateTime, startDay) + base.timeOfDayStart;
				}
				if (startDay < dateTime.DayOfWeek)
				{
					return EventoTemporal.GetLastWeekday(dateTime, startDay) + base.timeOfDayStart;
				}
				return dateTime + base.timeOfDayStart;
			}
		}

		public override DateTime EndDateTime
		{
			get
			{
				DateTime dateTime = CurrentDate();
				if (endDay > dateTime.DayOfWeek)
				{
					return EventoTemporal.GetNextWeekday(dateTime, endDay) + base.timeOfDayEnd;
				}
				if (endDay < dateTime.DayOfWeek)
				{
					return EventoTemporal.GetLastWeekday(dateTime, endDay) + base.timeOfDayEnd;
				}
				return dateTime + base.timeOfDayEnd;
			}
		}

		public override DateTime NextStartDateTime => EventoTemporal.GetNextWeekday(CurrentDate().AddDays(1.0), startDay) + base.timeOfDayStart;
	}
}
