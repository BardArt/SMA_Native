using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDePlacerPorPenetracionApertura : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "PlacerPorPenetracionApertura";

		public override string nombreDeUmbral => "PlacerPorPenetracionApertura";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porPenetracionApertura;
	}
}
