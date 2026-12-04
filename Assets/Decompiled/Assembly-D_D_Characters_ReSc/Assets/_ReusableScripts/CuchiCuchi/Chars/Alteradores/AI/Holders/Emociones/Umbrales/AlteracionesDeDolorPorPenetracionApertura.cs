using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDeDolorPorPenetracionApertura : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "DolorPorPenetracionApertura";

		public override string nombreDeUmbral => "DolorPorPenetracionApertura";

		protected override Func<IDatosDeUmbral> umbralGetter => () => m_Personalidad.currentPersonalidad.emociones.umbralData.dolor_Penetracion.porPenetracionApertura;
	}
}
