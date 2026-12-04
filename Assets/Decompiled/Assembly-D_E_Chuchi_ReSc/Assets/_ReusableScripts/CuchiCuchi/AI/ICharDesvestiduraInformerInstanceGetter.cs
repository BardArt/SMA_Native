using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public delegate T ICharDesvestiduraInformerInstanceGetter<out T>() where T : EstimuloPorDesvestir;
}
