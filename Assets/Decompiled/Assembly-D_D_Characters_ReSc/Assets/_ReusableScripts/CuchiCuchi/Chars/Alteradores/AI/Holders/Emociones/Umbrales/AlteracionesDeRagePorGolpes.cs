using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDeRagePorGolpes : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "RagePorGolpes";

		public override string nombreDeUmbral => "RagePorGolpes";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.rage_Caricias.porGolpes;
	}
}
