using System.Collections.Generic;

namespace Assets.TValle.IU.Runtime.Modales
{
	public interface ICustomDePortraitsDisponibles<T>
	{
		List<T> ObtenerDisponibles();

		string GetToolTipOf(int index);
	}
}
