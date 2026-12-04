using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDePlacerPorPenetracionAnchura_Vaginal : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "PlacerPorPenetracionAnchura_Vaginal";

		public override string nombreDeUmbral => "PlacerPorPenetracionAnchura_Vaginal";

		protected override float minIntervaloDeGeneracionMod => 5f / 6f;

		protected override float maxIntervaloDeGeneracionMod => 1.2f;

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porAnchuraVaginal;
	}
}
