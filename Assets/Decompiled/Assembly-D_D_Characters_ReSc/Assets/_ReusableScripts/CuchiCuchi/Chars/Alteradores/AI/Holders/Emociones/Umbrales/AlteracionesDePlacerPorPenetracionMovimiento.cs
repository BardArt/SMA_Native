using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDePlacerPorPenetracionMovimiento : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "PlacerPorPenetracionMovimiento";

		public override string nombreDeUmbral => "PlacerPorPenetracionMovimiento";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porPenetracionMovimiento;
	}
}
