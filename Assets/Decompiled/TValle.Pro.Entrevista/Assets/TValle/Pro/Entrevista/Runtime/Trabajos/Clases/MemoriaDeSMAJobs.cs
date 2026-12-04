using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.Tools.Runtime.Memory;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Clases
{
	[MemoriaFunctions]
	public static class MemoriaDeSMAJobs
	{
		public static bool ConoceCharacterComoEmpleador(IContextMemory memoriaJobChar, string otherCharacterID, bool defaultValue = false)
		{
			memoriaJobChar.TryFindDataArrayNull<string>("Conocidos.Employer", out List<string> value);
			return value?.Contains(otherCharacterID) ?? defaultValue;
		}

		public static bool ConoceCharacterComoCliente(IContextMemory memoriaJobChar, string otherCharacterID, bool defaultValue = false)
		{
			memoriaJobChar.TryFindDataArrayNull<string>("Conocidos.Client", out List<string> value);
			return value?.Contains(otherCharacterID) ?? defaultValue;
		}

		public static void RegistrarCharacterComoEmpleador(IContextMemory memoriaJobChar, string otherCharacterID)
		{
			string id = "Conocidos.Employer";
			memoriaJobChar.TryFindDataArrayNull<string>(id, out List<string> value);
			if (value == null)
			{
				value = new List<string>();
			}
			if (!value.Contains(otherCharacterID))
			{
				value.Add(otherCharacterID);
			}
			memoriaJobChar.AddData(id, value);
		}

		public static void RegistrarCharacterComoCliente(IContextMemory memoriaJobChar, string otherCharacterID)
		{
			string id = "Conocidos.Client";
			memoriaJobChar.TryFindDataArrayNull<string>(id, out List<string> value);
			if (value == null)
			{
				value = new List<string>();
			}
			if (!value.Contains(otherCharacterID))
			{
				value.Add(otherCharacterID);
			}
			memoriaJobChar.AddData(id, value);
		}

		public static bool CharacterEsCurrentEmpleador(IContextMemory memoriaJobChar, string otherCharacterID, bool defaultValue = false)
		{
			string text = memoriaJobChar.FindData("Employer", null);
			if (string.IsNullOrWhiteSpace(text))
			{
				return defaultValue;
			}
			return otherCharacterID == text;
		}

		public static void RegistrarCharacterComoCurrentEmpleador(IContextMemory memoriaJobChar, string otherCharacterID)
		{
			memoriaJobChar.AddData("Employer", otherCharacterID);
		}

		public static bool CharacterWasLastClient(IContextMemory memoriaJobChar, string otherCharacterID, bool defaultValue = false)
		{
			string text = memoriaJobChar.FindData("Client", null);
			if (string.IsNullOrWhiteSpace(text))
			{
				return defaultValue;
			}
			return otherCharacterID == text;
		}

		public static void RegistrarCharacterComoLastClient(IContextMemory memoriaJobChar, string otherCharacterID)
		{
			memoriaJobChar.AddData("Client", otherCharacterID);
		}

		public static int SesionesLaboralesDeCharacter(IContextMemory memoriaJobChar, int defaultValue = 0)
		{
			return memoriaJobChar.FindDataInt("SesionesC", defaultValue);
		}

		public static void RegistrarNewSesionesLaboralDeCharacter(IContextMemory memoriaJobChar)
		{
			int num = SesionesLaboralesDeCharacter(memoriaJobChar);
			memoriaJobChar.AddData("SesionesC", num + 1);
		}

		public static void AddClienteID(IContextMemory memoriaJob, Guid clienteID)
		{
			string item = clienteID.ToString();
			memoriaJob.TryFindDataArrayNull<string>("Client", out List<string> value);
			if (value == null)
			{
				value = new List<string>();
			}
			if (!value.Contains(item))
			{
				value.Add(item);
			}
			memoriaJob.AddData("Client", value);
		}

		public static List<string> GetClienteStringID(IContextMemory memoriaJob)
		{
			if (!memoriaJob.TryFindDataArrayNull<string>("Client", out List<string> value))
			{
				return null;
			}
			return value;
		}

		public static List<Guid> GetClientesID(IContextMemory memoriaJob)
		{
			List<string> clienteStringID = GetClienteStringID(memoriaJob);
			if (clienteStringID == null)
			{
				return null;
			}
			List<Guid> list = new List<Guid>();
			foreach (string item in clienteStringID)
			{
				if (!string.IsNullOrWhiteSpace(item) && Guid.TryParse(item, out var result))
				{
					list.Add(result);
				}
			}
			return list;
		}

		private static int GetWeekNumberOfMonth(DateTime date)
		{
			date = date.Date;
			DateTime dateTime = new DateTime(date.Year, date.Month, 1);
			DateTime dateTime2 = dateTime.AddDays((int)(8 - dateTime.DayOfWeek) % 7);
			if (dateTime2 > date)
			{
				dateTime = dateTime.AddMonths(-1);
				dateTime2 = dateTime.AddDays((int)(8 - dateTime.DayOfWeek) % 7);
			}
			return (date - dateTime2).Days / 7 + 1;
		}

		private static int GetWeekNumberOfMonthClamped(DateTime date)
		{
			return Mathf.Clamp(GetWeekNumberOfMonth(date), 1, 4) - 1;
		}

		private static int GetDayIndexOfWeekToFriday(DateTime date)
		{
			int num = ((date.Hour < 0 || date.Hour >= 12) ? ((int)(5 - date.DayOfWeek + 7) % 7) : ((int)(date.DayOfWeek + 6) % 7));
			if (num > 4)
			{
				num = UnityEngine.Random.Range(0, 5);
			}
			return num;
		}

		public static void DeleteEmpleadoresID(IContextMemory memoriaJob)
		{
			List<string> data = new List<string>();
			memoriaJob.AddData("Employer", data);
		}

		public static void AddOrReplaceEmpleadorID(IContextMemory memoriaJob, Guid emplyerID)
		{
			string value = emplyerID.ToString();
			memoriaJob.TryFindDataArrayNull<string>("Employer", out List<string> value2);
			if (value2 == null)
			{
				value2 = new List<string>(1);
			}
			if (value2.Count > 1)
			{
				value2 = new List<string>(value2.Take(1));
				Debug.LogError("more that 5 emplyer where found in job :" + memoriaJob.id);
			}
			while (value2.Count < 1)
			{
				value2.Add(string.Empty);
			}
			int index = 0;
			value2[index] = value;
			memoriaJob.AddData("Employer", value2);
		}

		public static Guid GetEmpleadorID(IContextMemory memoriaJob)
		{
			int index = 0;
			List<Guid> empleadoresID = GetEmpleadoresID(memoriaJob);
			if (empleadoresID != null && empleadoresID.ContieneIndex(index))
			{
				return empleadoresID[index];
			}
			return Guid.Empty;
		}

		public static List<string> GetEmpleadoresStringID(IContextMemory memoriaJob)
		{
			if (!memoriaJob.TryFindDataArrayNull<string>("Employer", out List<string> value))
			{
				return null;
			}
			return value;
		}

		public static List<Guid> GetEmpleadoresID(IContextMemory memoriaJob)
		{
			List<string> empleadoresStringID = GetEmpleadoresStringID(memoriaJob);
			if (empleadoresStringID == null)
			{
				return null;
			}
			List<Guid> list = new List<Guid>();
			foreach (string item in empleadoresStringID)
			{
				if (!string.IsNullOrWhiteSpace(item) && Guid.TryParse(item, out var result))
				{
					list.Add(result);
				}
				else
				{
					list.Add(Guid.Empty);
				}
			}
			return list;
		}
	}
}
