using Assets.Base.BeachGirl.Runtime;

namespace Assets._ReusableScripts
{
	public interface IControladorDeGestosConHombros
	{
		bool Gestuar(TipoDeGestoDeHombro tipo, float amplitudMod, float duracionMod, ControllerPrioridadConfig priConfig, bool puedePonerEnCola);

		bool Gestuar(TipoDeGestoDeHombro tipo, ControllerPrioridadConfig priConfig, bool puedePonerEnCola);
	}
}
