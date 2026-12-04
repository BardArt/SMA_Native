using System.Collections.Generic;

namespace Assets._ReusableScripts.Tiempo
{
	public class ListaDeEventosUnicosPorIdComparer<T_event> : IEqualityComparer<T_event> where T_event : EventoUnico
	{
		public bool Equals(T_event x, T_event y)
		{
			return x.id == y.id;
		}

		public int GetHashCode(T_event obj)
		{
			return obj.id.GetHashCode();
		}
	}
}
