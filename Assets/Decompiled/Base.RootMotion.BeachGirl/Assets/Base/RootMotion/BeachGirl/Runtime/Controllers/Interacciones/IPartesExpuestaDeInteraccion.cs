using System.Collections.Generic;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	public interface IPartesExpuestaDeInteraccion
	{
		bool usarEspuestasCalculadas { get; set; }

		void ObtenerExponiendoPartes(out IReadOnlyList<ParteDelCuerpoHumano> exponiendo, ParteDelCuerpoHumano? defaultParte = null);

		void ObtenerExponiendoPartes(out IReadOnlyList<ParteDelCuerpoHumano> exponiendo, out IReadOnlyCollection<int> exponiendoSet, ParteDelCuerpoHumano? defaultParte = null);

		void ReemplazarPartesExponiendo(IReadOnlyList<ParteDelCuerpoHumano> exponiendoNuevas);
	}
}
