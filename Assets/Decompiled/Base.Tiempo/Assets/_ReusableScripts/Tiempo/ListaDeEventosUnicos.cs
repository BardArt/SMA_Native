using System;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class ListaDeEventosUnicos : SerializableHashSetList<EventoUnico>
	{
		public void Sort()
		{
			Sort(delegate(EventoUnico x, EventoUnico y)
			{
				DateTime startDateTime = x.StartDateTime;
				DateTime startDateTime2 = y.StartDateTime;
				return startDateTime.CompareTo(startDateTime2);
			});
		}
	}
}
