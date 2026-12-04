using System;

namespace Assets
{
	public interface INombrableLocalizadoSimple : INombrable
	{
		[Obsolete("no funciona bien con localizaciones, es mejor INombrable.nombre.GetLocalizedText().FirstLetterOrDefaultToUpperCaseOthersToLower()")]
		string ObtenerNombreDeCurrentLocalization(NombrableResult resultado);
	}
}
