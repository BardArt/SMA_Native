using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public interface IDataOfInteractionArg
	{
		TipoDeEstimulo tipo { get; set; }

		DireccionDeEstimulo direccion { get; set; }

		ParteQuePuedeEstimular estiulante { get; set; }

		ParteDelCuerpoHumano[] estimuladas { get; set; }
	}
}
