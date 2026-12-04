namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public interface IMovidoEnBonesRegistrador : IMovidoEnBonesEnFrameDataCollector
	{
		void RegistrarManipulacion(Character por, bool fueConsentido, bool forzandoMovimientoDeBone);
	}
}
