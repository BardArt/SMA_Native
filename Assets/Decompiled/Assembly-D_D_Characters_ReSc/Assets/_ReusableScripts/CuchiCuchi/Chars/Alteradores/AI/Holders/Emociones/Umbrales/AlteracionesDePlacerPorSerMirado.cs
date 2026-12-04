using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDePlacerPorSerMirado : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "PlacerPorSerMirado";

		public override string nombreDeUmbral => "PlacerPorSerMirado";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Vision.siendoMirado;
	}
}
