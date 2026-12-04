using System;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class ListaDeEventosHorarios : SerializableHashSetList<EventoHorario>
	{
		public void Sort()
		{
			Sort(delegate(EventoHorario x, EventoHorario y)
			{
				DateTime startDateTime = x.StartDateTime;
				DateTime startDateTime2 = y.StartDateTime;
				return startDateTime.CompareTo(startDateTime2);
			});
		}
	}
}
