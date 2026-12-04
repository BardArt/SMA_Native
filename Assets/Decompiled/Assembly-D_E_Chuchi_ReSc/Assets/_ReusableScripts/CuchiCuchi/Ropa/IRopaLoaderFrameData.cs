using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public interface IRopaLoaderFrameData
	{
		IRopaManager manager { get; }

		IReadOnlyList<SiendoDesvestidoFrameData> enRemoverFrame { get; }

		[Obsolete("Se unificaron los mapas", true)]
		RopaTipoDeSingleton ropaTipoDeSingleton { get; }

		Character character { get; }

		void InyectData(ref SiendoDesvestidoFrameData data);
	}
}
