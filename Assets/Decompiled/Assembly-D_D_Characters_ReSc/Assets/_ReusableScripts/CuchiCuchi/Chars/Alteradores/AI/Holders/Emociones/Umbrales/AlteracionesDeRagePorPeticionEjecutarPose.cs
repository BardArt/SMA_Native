using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDeRagePorPeticionEjecutarPose : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "RagePorPeticionEjecutarPose";

		public override string nombreDeUmbral => "RagePorPeticionEjecutarPose";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.rage_EjecucionDePose.porSiMismo;
	}
}
