using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDeDolorPorPenetracionProfundidad_Anal : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "DolorPorPenetracionProfundidad_Anal";

		public override string nombreDeUmbral => "DolorPorPenetracionProfundidad_Anal";

		protected override float minIntervaloDeGeneracionMod => 5f / 6f;

		protected override float maxIntervaloDeGeneracionMod => 1.2f;

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.dolor_Penetracion.porProfundidadAnalV2;
	}
}
