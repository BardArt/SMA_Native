namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public delegate bool InteraccionTryEjecutarHanlder(Interaccion interaccion, out int prioridad, out float duracion, out ControllerPrioridadConfig priConfig, out float velocidadMod, out bool usarTransicionEntreInteracionesEnMismoLayerSiDisponible);
}
