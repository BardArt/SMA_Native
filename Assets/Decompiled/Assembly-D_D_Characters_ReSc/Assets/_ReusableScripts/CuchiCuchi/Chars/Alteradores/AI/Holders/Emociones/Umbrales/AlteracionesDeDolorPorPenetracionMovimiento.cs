using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDeDolorPorPenetracionMovimiento : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "DolorPorPenetracionMovimiento";

		public override string nombreDeUmbral => "DolorPorPenetracionMovimiento";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.dolor_Penetracion.porPenetracionMovimiento;
	}
}
