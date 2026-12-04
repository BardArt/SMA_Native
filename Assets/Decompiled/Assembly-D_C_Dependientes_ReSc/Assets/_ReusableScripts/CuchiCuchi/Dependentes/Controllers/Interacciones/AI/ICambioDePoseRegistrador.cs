namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public interface ICambioDePoseRegistrador : ICambioDePoseEnFrameDataCollector
	{
		int IDFlag { get; set; }

		void RegistrarToggle(Character por, bool unaSolaVez, ParteQuePuedeEstimular estimulante, bool fueConsentido, bool ejecutarAnimacionForzando, float? VelocidadDeCambio, bool CambiaPoseActual = true, bool tryUsarTransicion = false);
	}
}
