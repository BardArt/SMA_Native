using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public interface ICharManipulacionDeBonesInformer
	{
		void EstimulosRecibidosDe(Character productor, ICharMovimientoDeBonesInformerInstanceGetter<EstimuloPorManipulacionDeBone> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> result);
	}
}
