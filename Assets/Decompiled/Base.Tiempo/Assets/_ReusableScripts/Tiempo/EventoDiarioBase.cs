using System;
using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	public abstract class EventoDiarioBase : EventoTemporal
	{
		[Tooltip("inclusivo")]
		public DayOfWeek startDay;

		[Tooltip("inclusivo, SI es inclusivo")]
		public DayOfWeek endDay;
	}
}
