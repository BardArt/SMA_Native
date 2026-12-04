using System;
using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	public abstract class EventoDiarioHorarioBase : EventoTemporal
	{
		[Tooltip("inclusivo")]
		public int horaStart;

		[Tooltip("inclusivo")]
		public int minutoStart;

		[Tooltip("exclusivo")]
		public int horaEnd;

		[Tooltip("exclusivo")]
		public int minutoEnd;

		[Tooltip("inclusivo")]
		public DayOfWeek startDay;

		[Tooltip("inclusivo, SI es inclusivo")]
		public DayOfWeek endDay;

		public TimeSpan timeOfDayStart => new TimeSpan(horaStart, minutoStart, 0);

		public TimeSpan timeOfDayEnd => new TimeSpan(horaEnd, minutoEnd, 0);
	}
}
