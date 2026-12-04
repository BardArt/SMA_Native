namespace Assets._ReusableScripts
{
	public interface IOrdenDeController
	{
		bool permanente { get; }

		bool stared { get; }

		IOrdenDeController anterior { get; }

		int tipoId { get; }

		int prioridad { get; }

		ControllerPrioridadConfig priConfig { get; }

		float duracion { get; }

		float startTime { get; }

		float currentTime { get; }

		float currentTimeMod { get; }

		float tiempoRestante { get; }

		bool Termino();

		bool TerminoTiempo();
	}
}
