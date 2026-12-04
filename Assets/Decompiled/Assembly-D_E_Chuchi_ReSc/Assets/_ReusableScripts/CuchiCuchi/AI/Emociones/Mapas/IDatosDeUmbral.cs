using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas
{
	public interface IDatosDeUmbral
	{
		RangeValueV2 intervaloDeGeneracion { get; set; }

		ValorModificable estimulacionQueGenera { get; set; }

		SpotBonuses spotBonuses { get; set; }

		float promedioMod { get; set; }

		float modPorEncima { get; set; }

		float modPorDebajo { get; set; }
	}
}
