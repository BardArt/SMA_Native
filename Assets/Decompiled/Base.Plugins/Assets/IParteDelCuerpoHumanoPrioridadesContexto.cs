using System.Collections.Generic;

namespace Assets
{
	public interface IParteDelCuerpoHumanoPrioridadesContexto
	{
		Sexo para { get; set; }

		PrioridadDeParteDelCuerpoHumanoContexto contexto { get; }

		void UpdatePrioridades();

		ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadVisual(IReadOnlyList<ParteDelCuerpoHumano> list = null);

		ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadVisual(IReadOnlyList<ParteDelCuerpoHumano> list = null);

		ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadTactil(IReadOnlyList<ParteDelCuerpoHumano> list = null);

		ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadTactil(IReadOnlyList<ParteDelCuerpoHumano> list = null);

		ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadCoital(IReadOnlyList<ParteDelCuerpoHumano> list = null);

		ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadCoital(IReadOnlyList<ParteDelCuerpoHumano> list = null);

		float PrioridadVisual(ParteDelCuerpoHumano parte);

		float PrioridadTactil(ParteDelCuerpoHumano parte);

		float PrioridadCoital(ParteDelCuerpoHumano parte);
	}
}
