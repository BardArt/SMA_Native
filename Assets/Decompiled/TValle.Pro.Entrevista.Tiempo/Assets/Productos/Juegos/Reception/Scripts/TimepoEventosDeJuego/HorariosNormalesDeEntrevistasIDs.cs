using System;

namespace Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego
{
	public static class HorariosNormalesDeEntrevistasIDs
	{
		public const string mondayMorning = "MondayMorning";

		public const string mondayAfternoon = "MondayAfternoon";

		public const string tuesdayMorning = "TuesdayMorning";

		public const string tuesdayAfternoon = "TuesdayAfternoon";

		public const string wednesdayMorning = "WednesdayMorning";

		public const string wednesdayAfternoon = "WednesdayAfternoon";

		public const string thursdayMorning = "ThursdayMorning";

		public const string thursdayAfternoon = "ThursdayAfternoon";

		public const string fridayMorning = "FridayMorning";

		public const string fridayAfternoon = "FridayAfternoon";

		public const string saturdayMorning = "SaturdayMorning";

		public static string GetEntrevistaIDFromGrupoIndex(int grupoIndex)
		{
			return grupoIndex switch
			{
				0 => "MondayMorning", 
				1 => "MondayAfternoon", 
				2 => "TuesdayMorning", 
				3 => "TuesdayAfternoon", 
				4 => "WednesdayMorning", 
				5 => "WednesdayAfternoon", 
				6 => "ThursdayMorning", 
				7 => "ThursdayAfternoon", 
				8 => "FridayMorning", 
				9 => "FridayAfternoon", 
				_ => throw new ArgumentOutOfRangeException(grupoIndex.ToString()), 
			};
		}

		public static int GetGrupoIndexFromEntrevistaID(string entrevistaID)
		{
			return entrevistaID switch
			{
				"MondayMorning" => 0, 
				"MondayAfternoon" => 1, 
				"TuesdayMorning" => 2, 
				"TuesdayAfternoon" => 3, 
				"WednesdayMorning" => 4, 
				"WednesdayAfternoon" => 5, 
				"ThursdayMorning" => 6, 
				"ThursdayAfternoon" => 7, 
				"FridayMorning" => 8, 
				"FridayAfternoon" => 9, 
				_ => throw new ArgumentOutOfRangeException(entrevistaID.ToString()), 
			};
		}

		public static char GetGrupoLetterFromEntrevistaID(string entrevistaID)
		{
			return entrevistaID switch
			{
				"MondayMorning" => 'A', 
				"MondayAfternoon" => 'B', 
				"TuesdayMorning" => 'C', 
				"TuesdayAfternoon" => 'D', 
				"WednesdayMorning" => 'E', 
				"WednesdayAfternoon" => 'F', 
				"ThursdayMorning" => 'G', 
				"ThursdayAfternoon" => 'H', 
				"FridayMorning" => 'I', 
				"FridayAfternoon" => 'J', 
				_ => throw new ArgumentOutOfRangeException(entrevistaID.ToString()), 
			};
		}
	}
}
