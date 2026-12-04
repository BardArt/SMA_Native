using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales
{
	public sealed class AlteracionesDePlacerPorPenetracion : AlteracionesDeDatosDeUmbral
	{
		public const string holderName = "PlacerPorPenetracion";

		public override string nombreDeUmbral => "PlacerPorPenetracion";

		protected override float EstimulacionGeneradaGetter()
		{
			return m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porPenetracion.estimulacionQueGenera.@base;
		}

		protected override void EstimulacionGeneradaSetter(float generada)
		{
			m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porPenetracion.estimulacionQueGenera.@base = generada;
		}

		protected override void IntervaloDeGeneracionGetter(out float min, out float max)
		{
			DatosDeUmbral porPenetracion = m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porPenetracion;
			min = porPenetracion.intervaloDeGeneracion.min;
			max = porPenetracion.intervaloDeGeneracion.max;
		}

		protected override void IntervaloDeGeneracionSetter(float min, float max)
		{
			m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porPenetracion.intervaloDeGeneracion = RangeValueV2.TryNew(min, max);
		}

		protected override void SpotBonusesGetter(out float cercano, out float casi, out float enSpot)
		{
			DatosDeUmbral porPenetracion = m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porPenetracion;
			cercano = porPenetracion.spotBonuses.cercano;
			casi = porPenetracion.spotBonuses.casiEnSpot;
			enSpot = porPenetracion.spotBonuses.enSpot;
		}

		protected override void SpotBonusesSetter(float cercano, float casi, float enSpot)
		{
			DatosDeUmbral porPenetracion = m_Personalidad.currentPersonalidad.emociones.umbralData.placer_Penetracion.porPenetracion;
			porPenetracion.spotBonuses.cercano = cercano;
			porPenetracion.spotBonuses.casiEnSpot = casi;
			porPenetracion.spotBonuses.enSpot = enSpot;
		}
	}
}
