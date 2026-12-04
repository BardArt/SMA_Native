using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDeRagePorPeticionDesvestidura : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "RagePorPeticionDesvestidura";

		public override string nombreDeUmbral => "RagePorPeticionDesvestidura";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.rage_Desvestidura.porSiMismo;
	}
}
