using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores
{
	public static class DiccDeModDeSonidoPatConcavaDeParteEstimulada
	{
		private static Dictionary<int, float> m_modsDeVolumen;

		private static Dictionary<int, float> m_modsDePitch;

		public static IReadOnlyDictionary<int, float> modsDeVolumen => m_modsDeVolumen;

		public static IReadOnlyDictionary<int, float> modsDePitch => m_modsDePitch;

		static DiccDeModDeSonidoPatConcavaDeParteEstimulada()
		{
			IReadOnlyList<int> enumValoresInt = typeof(ParteDelCuerpoHumano).GetEnumValoresInt();
			m_modsDeVolumen = new Dictionary<int, float>(enumValoresInt.Count);
			m_modsDePitch = new Dictionary<int, float>(enumValoresInt.Count);
			foreach (int item in enumValoresInt)
			{
				m_modsDeVolumen.Add(item, ModVolDeParte((ParteDelCuerpoHumano)item));
				m_modsDePitch.Add(item, ModPitchDeParte((ParteDelCuerpoHumano)item));
			}
		}

		private static float ModVolDeParte(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.testiculos:
				return 1.1f;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.lengua:
				return 1.05f;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.pene:
				return 1f;
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.orejas:
				return 0.95f;
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.pies:
				return 0.9f;
			default:
				return 1f;
			}
		}

		private static float ModPitchDeParte(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.testiculos:
				return 0.8f;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.lengua:
				return 0.9f;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.pene:
				return 1f;
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.orejas:
				return 1.1f;
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.pies:
				return 1.2f;
			default:
				return 1f;
			}
		}
	}
}
