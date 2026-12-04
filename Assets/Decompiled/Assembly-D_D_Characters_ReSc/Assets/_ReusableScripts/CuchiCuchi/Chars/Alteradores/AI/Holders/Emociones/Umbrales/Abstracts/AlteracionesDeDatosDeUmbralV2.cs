using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales.Abstracts
{
	public abstract class AlteracionesDeDatosDeUmbralV2 : AlteracionesDeDatosDeUmbral
	{
		protected abstract Func<IDatosDeUmbral> umbralGetter { get; }

		protected override float EstimulacionGeneradaGetter()
		{
			return umbralGetter().estimulacionQueGenera.@base;
		}

		protected override void EstimulacionGeneradaSetter(float generada)
		{
			IDatosDeUmbral datosDeUmbral = umbralGetter();
			ValorModificable estimulacionQueGenera = datosDeUmbral.estimulacionQueGenera;
			estimulacionQueGenera.@base = generada;
			datosDeUmbral.estimulacionQueGenera = estimulacionQueGenera;
		}

		protected override void IntervaloDeGeneracionGetter(out float min, out float max)
		{
			IDatosDeUmbral datosDeUmbral = umbralGetter();
			min = datosDeUmbral.intervaloDeGeneracion.min;
			max = datosDeUmbral.intervaloDeGeneracion.max;
		}

		protected override void IntervaloDeGeneracionSetter(float min, float max)
		{
			umbralGetter().intervaloDeGeneracion = RangeValueV2.TryNew(min, max);
		}

		protected override void SpotBonusesGetter(out float cercano, out float casi, out float enSpot)
		{
			IDatosDeUmbral datosDeUmbral = umbralGetter();
			cercano = datosDeUmbral.spotBonuses.cercano;
			casi = datosDeUmbral.spotBonuses.casiEnSpot;
			enSpot = datosDeUmbral.spotBonuses.enSpot;
		}

		protected override void SpotBonusesSetter(float cercano, float casi, float enSpot)
		{
			IDatosDeUmbral datosDeUmbral = umbralGetter();
			SpotBonuses spotBonuses = datosDeUmbral.spotBonuses;
			spotBonuses.cercano = cercano;
			spotBonuses.casiEnSpot = casi;
			spotBonuses.enSpot = enSpot;
			datosDeUmbral.spotBonuses = spotBonuses;
		}
	}
}
