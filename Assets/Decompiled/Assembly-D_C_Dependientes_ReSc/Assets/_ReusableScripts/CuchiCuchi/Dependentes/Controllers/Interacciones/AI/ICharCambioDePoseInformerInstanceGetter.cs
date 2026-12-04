using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public delegate T ICharCambioDePoseInformerInstanceGetter<out T>() where T : EstimuloPorCambiarPose;
}
