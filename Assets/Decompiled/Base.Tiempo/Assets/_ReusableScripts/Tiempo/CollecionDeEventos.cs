using System.Collections.Generic;

namespace Assets._ReusableScripts.Tiempo
{
	public abstract class CollecionDeEventos<T> where T : Evento
	{
		public abstract IList<T> eventos { get; }
	}
}
