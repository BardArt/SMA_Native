using System;
using Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa.UI
{
	[Obsolete("usar la version para THS")]
	public class OpcionesDeDonaDeRopaCubre : GenericOpcionesDeDonaDeEnumerable<RopaCubre, OpcionesDeDonaDeRopaCubre.CurrentClicked>
	{
		[Serializable]
		public class CurrentClicked : OpcionesDeDonaCurrentClicked<RopaCubre>
		{
			public bool puedeDesvestir = true;
		}

		public override bool DibujarIndex(int index)
		{
			if (GenericOpcionesDeDonaDeEnumerable<RopaCubre, CurrentClicked>.valores[index] == RopaCubre.None)
			{
				return false;
			}
			if (GenericOpcionesDeDonaDeEnumerable<RopaCubre, CurrentClicked>.valores[index] == RopaCubre.pene)
			{
				return false;
			}
			if (GenericOpcionesDeDonaDeEnumerable<RopaCubre, CurrentClicked>.valores[index] == RopaCubre.testiculos)
			{
				return false;
			}
			return true;
		}
	}
}
