using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICharVisionInformer
	{
		void EstimulosRecibidosPor(ICharacter productor, Func<EstimuloVisual> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> result, IList<EstimuloVisual> resultList);

		void EstimulosDadoA(ICharacter productor, Func<EstimuloVisual> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> result);
	}
}
