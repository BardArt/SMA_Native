using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores
{
	public static class DiccDeModDeSonidoConstantesDeParteEstimulada
	{
		private static Dictionary<int, float> m_modsDeVolumen;

		private static Dictionary<int, float> m_modsDePitch;

		public static IReadOnlyDictionary<int, float> modsDeVolumen => m_modsDeVolumen;

		public static IReadOnlyDictionary<int, float> modsDePitch => m_modsDePitch;

		static DiccDeModDeSonidoConstantesDeParteEstimulada()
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
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.testiculos:
				return 1.25f;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.canillas:
				return 1.175f;
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.piernas:
				return 1f;
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.orejas:
				return 0.75f;
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.pene:
				return 0.5f;
			default:
				return 1f;
			}
		}

		private static float ModPitchDeParte(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.testiculos:
				return 1.2f;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.canillas:
				return 1.1f;
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.piernas:
				return 1f;
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.orejas:
				return 0.733f;
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.pene:
				return 0.66f;
			default:
				return 1f;
			}
		}
	}
}
