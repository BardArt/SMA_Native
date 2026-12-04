namespace Assets._ReusableScripts.Sonidos
{
	public interface ISonidoUnaVez : ISonido
	{
		bool sonando { get; }

		void Stop();

		void StopImmediate();

		void Play();
	}
}
