using Assets._ReusableScripts.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques
{
	public interface IReproductorDeBlendingSonidoDeToques : IReproductorDeSonidoDeToques, IReproductorDeSonidos, IReproductorDeBlendingSonidos
	{
		event ModificarExtraDataDeBlendingSonidos registrandoToqueExtraData;
	}
}
