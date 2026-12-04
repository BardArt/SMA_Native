using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public interface IInteraccion
	{
		InteraccionEstado currentEstado { get; }

		bool algunaEstaEjecutandose { get; }

		bool ejecutandose { get; }

		InteraccionInfo datosDeParesDeEfecctors { get; }

		int interactionLayer { get; }

		bool EjecutarConHandler();

		void ForzarEjecucion(float duracion, float initialVelocidadInMod, float velocidadInMod, float velocidadOutMod, bool terminarDeInmediatoEjecutandosen, bool usarTransicionEntreInteracionesEnMismoLayerSiDisponible);

		bool EjecutarConEstadoActual();

		bool EjecutarWhile<T_Args>(GlobalUpdater.UpdateType updateType, T_Args argumentos, Func<Interaccion, T_Args, bool> whileDelegate, float interval, int prioridad, float maxDuracion, ControllerPrioridadConfig priConfig, float velocidadMod = 1f);

		bool Ejecutar(int prioridad, float duracion, ControllerPrioridadConfig priConfig, float velocidadInMod, float velocidadOutMod, bool usarTransicionEntreInteracionesEnMismoLayerSiDisponible);

		bool PuedeEjecutarseSinObstaculos();

		bool PuedeEjecutarse();

		void Detener(bool force = false);
	}
}
