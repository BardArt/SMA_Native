using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDePlacerPorCaricias : AlteracionesDeDatosDeUmbral
	{
		public const string holderName = "PlacerPorCaricias";

		public override string nombreDeUmbral => "PlacerPorCaricias";

		protected override float EstimulacionGeneradaGetter()
		{
			return m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Caricias.porCaricias.estimulacionQueGenera.@base;
		}

		protected override void EstimulacionGeneradaSetter(float generada)
		{
			m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Caricias.porCaricias.estimulacionQueGenera.@base = generada;
		}

		protected override void IntervaloDeGeneracionGetter(out float min, out float max)
		{
			DatosDeUmbral porCaricias = m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Caricias.porCaricias;
			min = porCaricias.intervaloDeGeneracion.min;
			max = porCaricias.intervaloDeGeneracion.max;
		}

		protected override void IntervaloDeGeneracionSetter(float min, float max)
		{
			m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Caricias.porCaricias.intervaloDeGeneracion = RangeValueV2.TryNew(min, max);
		}

		protected override void SpotBonusesGetter(out float cercano, out float casi, out float enSpot)
		{
			DatosDeUmbral porCaricias = m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Caricias.porCaricias;
			cercano = porCaricias.spotBonuses.cercano;
			casi = porCaricias.spotBonuses.casiEnSpot;
			enSpot = porCaricias.spotBonuses.enSpot;
		}

		protected override void SpotBonusesSetter(float cercano, float casi, float enSpot)
		{
			DatosDeUmbral porCaricias = m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Caricias.porCaricias;
			porCaricias.spotBonuses.cercano = cercano;
			porCaricias.spotBonuses.casiEnSpot = casi;
			porCaricias.spotBonuses.enSpot = enSpot;
		}
	}
}
