using Assets._ReusableScripts.CuchiCuchi.Ropa;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Ropa
{
	public sealed class ModificacionDeDesgastePorCambiosDeRopaVag : ModificacionDeDesgastePorCambiosDeRopaBase
	{
		protected override float ObtenerModificacionDeDesgaste(PiezaDeRopaBase pieza)
		{
			return pieza.dataDeRopa.vagConfig.modificadorDeDesgaste;
		}
	}
}
