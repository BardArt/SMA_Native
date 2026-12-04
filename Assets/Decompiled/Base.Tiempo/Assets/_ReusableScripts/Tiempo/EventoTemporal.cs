using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	public abstract class EventoTemporal : Evento
	{
		public abstract DateTime NextStartDateTime { get; }

		protected DateTime CurrentDate()
		{
			return Singleton<TiempoDeJuego>.instance.tiempoActual.Date;
		}

		public static DateTime GetNextWeekday(DateTime start, DayOfWeek day)
		{
			int num = (day - start.DayOfWeek + 7) % 7;
			return start.AddDays(num);
		}

		public static DateTime GetLastWeekday(DateTime start, DayOfWeek day)
		{
			try
			{
				start = start.AddDays(-2.0);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				throw ex;
			}
			int num = (start.DayOfWeek - day + 7) % 7;
			return start.AddDays(-num);
		}
	}
}
