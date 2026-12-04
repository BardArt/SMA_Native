using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public interface IDataOfInteraccionMultArg
	{
		TipoDeEstimulo[] tipos { get; set; }

		DireccionDeEstimulo direccion { get; set; }

		ParteQuePuedeEstimular[] estiulantes { get; set; }

		ParteDelCuerpoHumano[] estimuladas { get; set; }
	}
}
