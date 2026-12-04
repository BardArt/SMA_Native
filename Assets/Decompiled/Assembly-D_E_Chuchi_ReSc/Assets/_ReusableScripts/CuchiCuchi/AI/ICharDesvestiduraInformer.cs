using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICharDesvestiduraInformer
	{
		void EstimulosRecibidosDe(Character productor, ICharDesvestiduraInformerInstanceGetter<EstimuloPorDesvestir> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> result);
	}
}
