using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa.Globales
{
	public class GeneradorDeConjuntosDeRopaAleatoriosMasculinos : Singleton<GeneradorDeConjuntosDeRopaAleatoriosMasculinos>
	{
		[NonSerialized]
		private DiccionaryEnum<GeneradorDeConjuntosDeRopaAleatoriosFemeninos.TipoDeConjunto, List<MapaDeRopa.TipoDePrenda>> m_TiposDePrendaDeConjunto = new DiccionaryEnum<GeneradorDeConjuntosDeRopaAleatoriosFemeninos.TipoDeConjunto, List<MapaDeRopa.TipoDePrenda>>((GeneradorDeConjuntosDeRopaAleatoriosFemeninos.TipoDeConjunto x) => (int)x) { 
		{
			GeneradorDeConjuntosDeRopaAleatoriosFemeninos.TipoDeConjunto.normal,
			new List<MapaDeRopa.TipoDePrenda>
			{
				MapaDeRopa.TipoDePrenda.inferior,
				MapaDeRopa.TipoDePrenda.shoes,
				MapaDeRopa.TipoDePrenda.superior,
				MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories,
				MapaDeRopa.TipoDePrenda.underwearInferiorAccessories,
				MapaDeRopa.TipoDePrenda.glases,
				MapaDeRopa.TipoDePrenda.accessories,
				MapaDeRopa.TipoDePrenda.gloves,
				MapaDeRopa.TipoDePrenda.hat,
				MapaDeRopa.TipoDePrenda.socks
			}
		} };

		public void GenerarRandom(List<Pieza> resultado, bool incluirShoes, ItemQuality lookingFor, float lookingForPrecisionPercentage)
		{
			GeneradorDeConjuntosDeRopaAleatoriosFemeninos.GenerarRandom(Sexo.masculino, m_TiposDePrendaDeConjunto, resultado, incluirShoes, lookingFor, lookingForPrecisionPercentage);
		}
	}
}
