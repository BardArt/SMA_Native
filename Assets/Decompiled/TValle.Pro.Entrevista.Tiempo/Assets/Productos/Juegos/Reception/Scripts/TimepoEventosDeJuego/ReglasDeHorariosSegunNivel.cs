using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego
{
	[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
	public static class ReglasDeHorariosSegunNivel
	{
		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static int GetCantidadDePiscinasNecesarias(int nivel)
		{
			if (nivel < 1)
			{
				nivel = 1;
				Debug.LogError("El nivel no puede ser menor a 1");
			}
			return nivel switch
			{
				1 => 1, 
				2 => 2, 
				3 => 3, 
				4 => 4, 
				5 => 5, 
				6 => 6, 
				7 => 7, 
				8 => 8, 
				9 => 9, 
				_ => 10, 
			};
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID(int nivel, DayOfWeek day, TimeOfDay time)
		{
			if (nivel < 1)
			{
				nivel = 1;
				Debug.LogError("El nivel no puede ser menor a 1");
			}
			return nivel switch
			{
				1 => GetEventoID_1(day, time), 
				2 => GetEventoID_2(day, time), 
				3 => GetEventoID_3(day, time), 
				4 => GetEventoID_4(day, time), 
				5 => GetEventoID_5(day, time), 
				6 => GetEventoID_6(day, time), 
				7 => GetEventoID_7(day, time), 
				8 => GetEventoID_8(day, time), 
				9 => GetEventoID_9(day, time), 
				_ => GetEventoID_10(day, time), 
			};
		}

		public static string GetEventoID_1(DayOfWeek day, TimeOfDay time)
		{
			return "MondayMorning";
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_2(DayOfWeek day, TimeOfDay time)
		{
			return time switch
			{
				TimeOfDay.morning => "MondayMorning", 
				TimeOfDay.afternoon => "MondayAfternoon", 
				_ => throw new ArgumentOutOfRangeException(time.ToString()), 
			};
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_3(DayOfWeek day, TimeOfDay time)
		{
			if ((int)day % 2 != 0)
			{
				return GetEventoID_2(day, time);
			}
			return "TuesdayMorning";
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_4(DayOfWeek day, TimeOfDay time)
		{
			if ((int)day % 2 != 0)
			{
				return GetEventoID_2(day, time);
			}
			return time switch
			{
				TimeOfDay.morning => "TuesdayMorning", 
				TimeOfDay.afternoon => "TuesdayAfternoon", 
				_ => throw new ArgumentOutOfRangeException(time.ToString()), 
			};
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_5(DayOfWeek day, TimeOfDay time)
		{
			switch (day)
			{
			case DayOfWeek.Monday:
			case DayOfWeek.Thursday:
				return time switch
				{
					TimeOfDay.morning => "MondayMorning", 
					TimeOfDay.afternoon => "MondayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Tuesday:
			case DayOfWeek.Friday:
				return time switch
				{
					TimeOfDay.morning => "TuesdayMorning", 
					TimeOfDay.afternoon => "TuesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Wednesday:
				return "WednesdayMorning";
			default:
				throw new ArgumentOutOfRangeException(day.ToString());
			}
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_6(DayOfWeek day, TimeOfDay time)
		{
			switch (day)
			{
			case DayOfWeek.Monday:
			case DayOfWeek.Thursday:
				return time switch
				{
					TimeOfDay.morning => "MondayMorning", 
					TimeOfDay.afternoon => "MondayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Tuesday:
			case DayOfWeek.Friday:
				return time switch
				{
					TimeOfDay.morning => "TuesdayMorning", 
					TimeOfDay.afternoon => "TuesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Wednesday:
				return time switch
				{
					TimeOfDay.morning => "WednesdayMorning", 
					TimeOfDay.afternoon => "WednesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			default:
				throw new ArgumentOutOfRangeException(day.ToString());
			}
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_7(DayOfWeek day, TimeOfDay time)
		{
			switch (day)
			{
			case DayOfWeek.Monday:
			case DayOfWeek.Friday:
				return time switch
				{
					TimeOfDay.morning => "MondayMorning", 
					TimeOfDay.afternoon => "MondayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Tuesday:
				return time switch
				{
					TimeOfDay.morning => "TuesdayMorning", 
					TimeOfDay.afternoon => "TuesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Wednesday:
				return time switch
				{
					TimeOfDay.morning => "WednesdayMorning", 
					TimeOfDay.afternoon => "WednesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Thursday:
				return "ThursdayMorning";
			default:
				throw new ArgumentOutOfRangeException(day.ToString());
			}
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_8(DayOfWeek day, TimeOfDay time)
		{
			switch (day)
			{
			case DayOfWeek.Monday:
			case DayOfWeek.Friday:
				return time switch
				{
					TimeOfDay.morning => "MondayMorning", 
					TimeOfDay.afternoon => "MondayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Tuesday:
				return time switch
				{
					TimeOfDay.morning => "TuesdayMorning", 
					TimeOfDay.afternoon => "TuesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Wednesday:
				return time switch
				{
					TimeOfDay.morning => "WednesdayMorning", 
					TimeOfDay.afternoon => "WednesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			case DayOfWeek.Thursday:
				return time switch
				{
					TimeOfDay.morning => "ThursdayMorning", 
					TimeOfDay.afternoon => "ThursdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				};
			default:
				throw new ArgumentOutOfRangeException(day.ToString());
			}
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_9(DayOfWeek day, TimeOfDay time)
		{
			return day switch
			{
				DayOfWeek.Monday => time switch
				{
					TimeOfDay.morning => "MondayMorning", 
					TimeOfDay.afternoon => "MondayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				DayOfWeek.Tuesday => time switch
				{
					TimeOfDay.morning => "TuesdayMorning", 
					TimeOfDay.afternoon => "TuesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				DayOfWeek.Wednesday => time switch
				{
					TimeOfDay.morning => "WednesdayMorning", 
					TimeOfDay.afternoon => "WednesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				DayOfWeek.Thursday => time switch
				{
					TimeOfDay.morning => "ThursdayMorning", 
					TimeOfDay.afternoon => "ThursdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				DayOfWeek.Friday => "FridayMorning", 
				_ => throw new ArgumentOutOfRangeException(day.ToString()), 
			};
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID_10(DayOfWeek day, TimeOfDay time)
		{
			return day switch
			{
				DayOfWeek.Monday => time switch
				{
					TimeOfDay.morning => "MondayMorning", 
					TimeOfDay.afternoon => "MondayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				DayOfWeek.Tuesday => time switch
				{
					TimeOfDay.morning => "TuesdayMorning", 
					TimeOfDay.afternoon => "TuesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				DayOfWeek.Wednesday => time switch
				{
					TimeOfDay.morning => "WednesdayMorning", 
					TimeOfDay.afternoon => "WednesdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				DayOfWeek.Thursday => time switch
				{
					TimeOfDay.morning => "ThursdayMorning", 
					TimeOfDay.afternoon => "ThursdayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				DayOfWeek.Friday => time switch
				{
					TimeOfDay.morning => "FridayMorning", 
					TimeOfDay.afternoon => "FridayAfternoon", 
					_ => throw new ArgumentOutOfRangeException(time.ToString()), 
				}, 
				_ => throw new ArgumentOutOfRangeException(day.ToString()), 
			};
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static string GetEventoID(int nivel, DateTime start)
		{
			DayOfWeek dayOfWeek = start.DayOfWeek;
			TimeOfDay timeOfDay = start.GetTimeOfDay();
			return GetEventoID(nivel, dayOfWeek, timeOfDay);
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public static bool CheckPares(int nivel, IReadOnlyList<EventoDiarioHorario> eventosDeEntrevistas, IEnumerable<string> keys)
		{
			HashSet<string> hashSet = new HashSet<string>();
			for (int i = 0; i < eventosDeEntrevistas.Count; i++)
			{
				EventoDiarioHorario eventoDiarioHorario = eventosDeEntrevistas[i];
				hashSet.Add(GetEventoID(nivel, eventoDiarioHorario.StartDateTime));
			}
			if (hashSet.Count != GetCantidadDePiscinasNecesarias(nivel))
			{
				return false;
			}
			if (hashSet.Count != keys.Count())
			{
				return false;
			}
			foreach (string key in keys)
			{
				if (!hashSet.Contains(key))
				{
					return false;
				}
			}
			return true;
		}
	}
}
