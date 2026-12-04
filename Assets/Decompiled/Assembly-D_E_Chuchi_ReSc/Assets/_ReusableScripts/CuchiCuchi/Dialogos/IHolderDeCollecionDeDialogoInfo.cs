using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	public interface IHolderDeCollecionDeDialogoInfo
	{
		float modDeScore { get; }

		int cantidadDeListasDeDialogos { get; }

		int cantidadDeDialogosInfo { get; }

		bool paraCualquierRasgo { get; }

		bool IsValid();

		bool ContieneRasgo(PersonalidadRasgo rasgo);

		DialogoInfo ObtenerDialogo();

		DialogoInfo ObtenerDialogo(Localizacion localizacion, DialogoInfo last);

		[Obsolete("TODO: alterar el puntajeBuscando con las emociones del character")]
		bool Proc(PersonalidadRasgo rasgo, float puntajeBuscando, out float score);
	}
}
