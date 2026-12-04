using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Interacciones.Donas;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	[Obsolete("", true)]
	public interface IOpcionesDeDonaProductor
	{
		[Obsolete("", true)]
		IEnumerable<DonaDeInteraccionBase.Item> ObtenerItems(LoaderOpcionesDeDonaBase caller);
	}
}
