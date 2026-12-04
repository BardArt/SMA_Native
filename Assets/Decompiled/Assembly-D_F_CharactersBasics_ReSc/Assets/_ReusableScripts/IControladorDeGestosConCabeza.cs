using Assets.Base.BeachGirl.Runtime;

namespace Assets._ReusableScripts
{
	public interface IControladorDeGestosConCabeza
	{
		bool Gestuar(TipoDeGestoDeCabeza tipo, float amplitudMod, float duracionMod, ControllerPrioridadConfig priConfig, bool puedePonerEnCola);

		bool Gestuar(TipoDeGestoDeCabeza tipo, ControllerPrioridadConfig priConfig, bool puedePonerEnCola);
	}
}
