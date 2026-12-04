using System;
using Assets._ReusableScripts;

namespace Assets.TValle.BeachGirl.Runtime
{
	public interface IControladorDeGestosDeBoca : IControllerColaDePrioridad
	{
		ModificableDeFloat modificableDeVelocidadDeEjeccion { get; }

		ModificableDeFloat modificableDeVelocidadDeDetencion { get; }

		ModificableDeBool modificableIgnorarOrdenes { get; }

		bool DetenerGesto(TiposDeGestosDeBoca tipoDeGesto);

		bool DetenerGestos();

		TiposDeGestosDeBoca Gestuandose();

		bool Gestuar(TiposDeGestosDeBoca tipoDeGesto, float weight, int prioridad, ControllerPrioridadConfig priConfig, float duracion, bool puedePonerEnCola, Func<bool> puedeContinuarEjecutandose = null, float InVelocityMod = 1f, float OutVelocityMod = 1f);
	}
}
