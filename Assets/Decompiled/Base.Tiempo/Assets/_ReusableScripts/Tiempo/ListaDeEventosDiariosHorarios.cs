using System;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class ListaDeEventosDiariosHorarios : SerializableHashSetList<EventoDiarioHorario>
	{
		public void Sort()
		{
			Sort(delegate(EventoDiarioHorario x, EventoDiarioHorario y)
			{
				DateTime startDateTime = x.StartDateTime;
				DateTime startDateTime2 = y.StartDateTime;
				return startDateTime.CompareTo(startDateTime2);
			});
		}
	}
}
