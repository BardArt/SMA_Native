using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public interface ICharPeticionDeCambioDePoseInformer
	{
		void EstimulosRecibidosDe(Character productor, ICharCambioDePoseInformerInstanceGetter<EstimuloPorCambiarPose> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> result);
	}
}
