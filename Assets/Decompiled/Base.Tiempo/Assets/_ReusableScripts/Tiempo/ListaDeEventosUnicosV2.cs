using System;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class ListaDeEventosUnicosV2<T_event> : SerializableIdentificablesList<string, T_event> where T_event : EventoUnico
	{
		public void Sort()
		{
			Sort(delegate(T_event x, T_event y)
			{
				DateTime startDateTime = x.StartDateTime;
				DateTime startDateTime2 = y.StartDateTime;
				return startDateTime.CompareTo(startDateTime2);
			});
		}

		protected override string GetKeyDeItem(T_event item)
		{
			return item.id;
		}
	}
}
