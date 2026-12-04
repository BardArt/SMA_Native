using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public interface IAgarranteCharacter
	{
		Character character { get; }

		IReadOnlyList<AgarranteObjeto> agarrantes { get; }

		bool listoParaAgarrar { get; }

		bool ListoParaAgarrarCon(AgarranteObjeto agarrante);
	}
}
