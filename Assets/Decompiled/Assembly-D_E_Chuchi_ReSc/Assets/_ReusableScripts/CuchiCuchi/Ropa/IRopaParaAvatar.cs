using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public interface IRopaParaAvatar
	{
		MapaDeRopa.RopaData ObtenerData(string ropaId);

		MapaDeRopa.RopaData SeleccionarFirstSubPrenda(string ropaId, Predicate<MapaDeRopa.RopaData> selector);

		MapaDeRopa.RopaData SeleccionarBestSubPrenda(string ropaId, Predicate<MapaDeRopa.RopaData> selector);

		void SeleccionarJerarquiaPadres(string padreRopaId, string hijoRopaId, IList<MapaDeRopa.RopaData> padres);
	}
}
