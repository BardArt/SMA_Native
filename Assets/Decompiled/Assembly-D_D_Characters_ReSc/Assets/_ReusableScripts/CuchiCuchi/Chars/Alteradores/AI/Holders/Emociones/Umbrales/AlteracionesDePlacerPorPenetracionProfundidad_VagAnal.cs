using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	[Obsolete("", true)]
	public sealed class AlteracionesDePlacerPorPenetracionProfundidad_VagAnal : AlteracionesDeDatosDeUmbralV2
	{
		public const string holderName = "PlacerPorPenetracionProfundidad_VagAnal";

		public override string nombreDeUmbral => "PlacerPorPenetracionProfundidad_VagAnal";

		protected override float minIntervaloDeGeneracionMod => 0.4f;

		protected override float maxIntervaloDeGeneracionMod => 2.5f;

		protected override Func<IDatosDeUmbral> umbralGetter
		{
			get
			{
				throw new NotSupportedException();
			}
		}
	}
}
