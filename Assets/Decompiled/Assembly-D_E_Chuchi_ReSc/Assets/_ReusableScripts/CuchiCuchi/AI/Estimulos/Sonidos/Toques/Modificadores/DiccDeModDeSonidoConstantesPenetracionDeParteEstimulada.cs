using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.Sonidos.Toques.Modificadores
{
	public static class DiccDeModDeSonidoConstantesPenetracionDeParteEstimulada
	{
		private static Dictionary<int, float> m_modsDeVolumen;

		private static Dictionary<int, float> m_modsDePitch;

		public static IReadOnlyDictionary<int, float> modsDeVolumen => m_modsDeVolumen;

		public static IReadOnlyDictionary<int, float> modsDePitch => m_modsDePitch;

		static DiccDeModDeSonidoConstantesPenetracionDeParteEstimulada()
		{
			int[] obj = new int[3] { 9, 32, 31 };
			m_modsDeVolumen = new Dictionary<int, float>(obj.Length);
			m_modsDePitch = new Dictionary<int, float>(obj.Length);
			int[] array = obj;
			foreach (int num in array)
			{
				m_modsDeVolumen.Add(num, ModVolDeParte((ParteDelCuerpoHumano)num));
				m_modsDePitch.Add(num, ModPitchDeParte((ParteDelCuerpoHumano)num));
			}
		}

		private static float ModVolDeParte(ParteDelCuerpoHumano parte)
		{
			return parte switch
			{
				ParteDelCuerpoHumano.bocaInterno => 1.1f, 
				ParteDelCuerpoHumano.vag => 1f, 
				ParteDelCuerpoHumano.ano => 0.8f, 
				_ => 1f, 
			};
		}

		private static float ModPitchDeParte(ParteDelCuerpoHumano parte)
		{
			return parte switch
			{
				ParteDelCuerpoHumano.bocaInterno => 1.2f, 
				ParteDelCuerpoHumano.vag => 1f, 
				ParteDelCuerpoHumano.ano => 0.8f, 
				_ => 1f, 
			};
		}
	}
}
