using System;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class ListaDeEventosDiarios : SerializableHashSetList<EventoDiario>
	{
		public void Sort()
		{
			Sort(delegate(EventoDiario x, EventoDiario y)
			{
				DateTime startDateTime = x.StartDateTime;
				DateTime startDateTime2 = y.StartDateTime;
				return startDateTime.CompareTo(startDateTime2);
			});
		}
	}
}
