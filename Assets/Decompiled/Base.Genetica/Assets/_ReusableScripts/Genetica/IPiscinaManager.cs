using System;

namespace Assets._ReusableScripts.Genetica
{
	public interface IPiscinaManager : IPiscinaManagerBase
	{
		int gruposCount { get; }

		object ObtenerSujetoAleatorio();

		object ObtenerSujeto(int index);

		void Reproducir();

		[Obsolete("Se dividio en dos", true)]
		void Destruir();

		void DestruirPiscina(bool destroirTambienSuejtos);

		void BorrarPiscinaDeMemoria(bool borrarTambienSuejtos);
	}
}
