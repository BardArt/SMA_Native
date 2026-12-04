using System;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class EventoHorario : EventoHorarioBase
	{
		public override DateTime StartDateTime => CurrentDate() + base.timeOfDayStart;

		public override DateTime EndDateTime => CurrentDate() + base.timeOfDayEnd;

		public override DateTime NextStartDateTime => CurrentDate().AddDays(1.0) + base.timeOfDayStart;
	}
}
