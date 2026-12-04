using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDeRagePorDesvestidura : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "RagePorDesvestidura";

		public override string nombreDeUmbral => "RagePorDesvestidura";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.rage_Desvestidura.PorOtros;
	}
}
