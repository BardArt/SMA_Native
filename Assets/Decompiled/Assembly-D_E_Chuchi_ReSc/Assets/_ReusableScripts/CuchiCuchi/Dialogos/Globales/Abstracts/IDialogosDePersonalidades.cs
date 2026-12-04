using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.Abstracts
{
	public interface IDialogosDePersonalidades
	{
		void ObtenerDialogos(IList<DialogoInfo> resultado, PersonalidadDinamica personalidad, Localizacion cultura, object argParaCalcular = null, DialogoInfo last = null, CalculadorDePuntajeDeEnvoltura calculadorDePuntaje = null);
	}
}
