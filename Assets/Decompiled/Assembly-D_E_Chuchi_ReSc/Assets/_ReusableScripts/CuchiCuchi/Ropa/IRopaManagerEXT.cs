using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public static class IRopaManagerEXT
	{
		private static List<ParteDelCuerpoHumano> m_Temp = new List<ParteDelCuerpoHumano>();

		private static HashSet<int> m_TempSet = new HashSet<int>();

		public static void CorregirPartesExpuestasSiEstanVestidas(this IRopaManager manager, IList<ParteDelCuerpoHumano> expuestas)
		{
			try
			{
				int cubriendoFlags = (int)manager.cubriendoFlags;
				for (int i = 0; i < expuestas.Count; i++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano = expuestas[i];
					bool flag = parteDelCuerpoHumano.EsAnalInteraction();
					bool flag2 = parteDelCuerpoHumano.EsVaginalInteraction();
					bool flag3 = parteDelCuerpoHumano == ParteDelCuerpoHumano.pezones;
					if ((flag || flag2 || flag3) && parteDelCuerpoHumano.TryParce(out var cubre) && cubriendoFlags.HasFlag((int)cubre))
					{
						if (flag)
						{
							parteDelCuerpoHumano = ParteDelCuerpoHumano.nalgas;
						}
						if (flag2)
						{
							parteDelCuerpoHumano = ParteDelCuerpoHumano.vientreBajo;
						}
						if (flag3)
						{
							parteDelCuerpoHumano = ParteDelCuerpoHumano.senos;
						}
					}
					if (m_TempSet.Add((int)parteDelCuerpoHumano))
					{
						m_Temp.Add(parteDelCuerpoHumano);
					}
				}
				expuestas.Clear();
				for (int j = 0; j < m_Temp.Count; j++)
				{
					expuestas.Add(m_Temp[j]);
				}
			}
			finally
			{
				m_Temp.Clear();
				m_TempSet.Clear();
			}
		}

		public static void TransferirCorregiendoPartesExpuestasSiEstanVestidas(this IRopaManager manager, IReadOnlyList<ParteDelCuerpoHumano> expuestasSource, List<ParteDelCuerpoHumano> expuestasResultado, HashSet<int> expuestasResultadoSet)
		{
			int cubriendoFlags = (int)manager.cubriendoFlags;
			for (int i = 0; i < expuestasSource.Count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano = expuestasSource[i];
				bool flag = parteDelCuerpoHumano.EsAnalInteraction();
				bool flag2 = parteDelCuerpoHumano.EsVaginalInteraction();
				bool flag3 = parteDelCuerpoHumano == ParteDelCuerpoHumano.pezones;
				if ((flag || flag2 || flag3) && parteDelCuerpoHumano.TryParce(out var cubre) && cubriendoFlags.HasFlag((int)cubre))
				{
					if (flag)
					{
						parteDelCuerpoHumano = ParteDelCuerpoHumano.nalgas;
					}
					if (flag2)
					{
						parteDelCuerpoHumano = ParteDelCuerpoHumano.vientreBajo;
					}
					if (flag3)
					{
						parteDelCuerpoHumano = ParteDelCuerpoHumano.senos;
					}
				}
				if (expuestasResultadoSet.Add((int)parteDelCuerpoHumano))
				{
					expuestasResultado.Add(parteDelCuerpoHumano);
				}
			}
		}

		public static bool Cubriendo(this IRopaManager manager, RopaCubre parte)
		{
			if (manager == null)
			{
				return false;
			}
			return ((int)manager.cubriendoFlags).HasFlag((int)parte);
		}

		public static bool Cubriendo(this IRopaManager manager, ParteDelCuerpoHumano parte)
		{
			if (manager == null)
			{
				return false;
			}
			RopaCubre cubriendoFlags = manager.cubriendoFlags;
			int enumValue = (int)parte.Parce();
			return ((int)cubriendoFlags).HasFlag(enumValue);
		}

		public static bool TryParce(this ParteDelCuerpoHumano parte, out RopaCubre cubre)
		{
			cubre = tryparce(parte);
			if (cubre == RopaCubre.None)
			{
				return false;
			}
			return true;
		}

		public static RopaCubre Parce(this ParteDelCuerpoHumano parte)
		{
			RopaCubre num = parce(parte);
			if (num == RopaCubre.None)
			{
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
			return num;
		}

		private static RopaCubre parce(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.labios:
				return RopaCubre.labios;
			case ParteDelCuerpoHumano.bocaInterno:
				return RopaCubre.bocaHole;
			case ParteDelCuerpoHumano.brazos:
				return RopaCubre.brazos;
			case ParteDelCuerpoHumano.anteBrazos:
				return RopaCubre.anteBrazos;
			case ParteDelCuerpoHumano.manos:
				return RopaCubre.manos;
			case ParteDelCuerpoHumano.senos:
				return RopaCubre.pectorales;
			case ParteDelCuerpoHumano.pezones:
				return RopaCubre.pezones;
			case ParteDelCuerpoHumano.coxis:
				return RopaCubre.nalgas;
			case ParteDelCuerpoHumano.nalgas:
				return RopaCubre.nalgas;
			case ParteDelCuerpoHumano.vientreBajo:
				return RopaCubre.vientreBajo;
			case ParteDelCuerpoHumano.labiosVaginales:
				return RopaCubre.labiosVaginales;
			case ParteDelCuerpoHumano.clitoris:
				return RopaCubre.labiosVaginales;
			case ParteDelCuerpoHumano.perineo:
				return RopaCubre.ano;
			case ParteDelCuerpoHumano.ano:
				return RopaCubre.ano;
			case ParteDelCuerpoHumano.vag:
				return RopaCubre.vaginaHole;
			case ParteDelCuerpoHumano.piernas:
				return RopaCubre.piernas;
			case ParteDelCuerpoHumano.rodillas:
				return RopaCubre.canillas;
			case ParteDelCuerpoHumano.canillas:
				return RopaCubre.canillas;
			case ParteDelCuerpoHumano.pies:
				return RopaCubre.pies;
			case ParteDelCuerpoHumano.lengua:
				return RopaCubre.bocaHole;
			case ParteDelCuerpoHumano.pene:
				return RopaCubre.pene;
			case ParteDelCuerpoHumano.testiculos:
				return RopaCubre.testiculos;
			case ParteDelCuerpoHumano.ojos:
				return RopaCubre.ojos;
			case ParteDelCuerpoHumano.hombros:
				return RopaCubre.hombros;
			case ParteDelCuerpoHumano.vientre:
				return RopaCubre.belly;
			case ParteDelCuerpoHumano.cuello:
				return RopaCubre.cuello;
			case ParteDelCuerpoHumano.espalda:
				return RopaCubre.espalda;
			case ParteDelCuerpoHumano.pecho:
				return RopaCubre.torzo;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
				return RopaCubre.belly;
			case ParteDelCuerpoHumano.mandibula:
				return RopaCubre.labios;
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
				return RopaCubre.ojos;
			case ParteDelCuerpoHumano.axilas:
				return RopaCubre.hombros;
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.frente:
				return RopaCubre.rostro;
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.orejas:
				return RopaCubre.cabeza;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		private static RopaCubre tryparce(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.labios:
				return RopaCubre.labios;
			case ParteDelCuerpoHumano.bocaInterno:
				return RopaCubre.bocaHole;
			case ParteDelCuerpoHumano.brazos:
				return RopaCubre.brazos;
			case ParteDelCuerpoHumano.anteBrazos:
				return RopaCubre.anteBrazos;
			case ParteDelCuerpoHumano.manos:
				return RopaCubre.manos;
			case ParteDelCuerpoHumano.senos:
				return RopaCubre.pectorales;
			case ParteDelCuerpoHumano.pezones:
				return RopaCubre.pezones;
			case ParteDelCuerpoHumano.coxis:
				return RopaCubre.nalgas;
			case ParteDelCuerpoHumano.nalgas:
				return RopaCubre.nalgas;
			case ParteDelCuerpoHumano.vientreBajo:
				return RopaCubre.vientreBajo;
			case ParteDelCuerpoHumano.labiosVaginales:
				return RopaCubre.labiosVaginales;
			case ParteDelCuerpoHumano.clitoris:
				return RopaCubre.labiosVaginales;
			case ParteDelCuerpoHumano.perineo:
				return RopaCubre.ano;
			case ParteDelCuerpoHumano.ano:
				return RopaCubre.ano;
			case ParteDelCuerpoHumano.vag:
				return RopaCubre.vaginaHole;
			case ParteDelCuerpoHumano.piernas:
				return RopaCubre.piernas;
			case ParteDelCuerpoHumano.rodillas:
				return RopaCubre.canillas;
			case ParteDelCuerpoHumano.canillas:
				return RopaCubre.canillas;
			case ParteDelCuerpoHumano.pies:
				return RopaCubre.pies;
			case ParteDelCuerpoHumano.lengua:
				return RopaCubre.bocaHole;
			case ParteDelCuerpoHumano.pene:
				return RopaCubre.pene;
			case ParteDelCuerpoHumano.testiculos:
				return RopaCubre.testiculos;
			case ParteDelCuerpoHumano.ojos:
				return RopaCubre.ojos;
			case ParteDelCuerpoHumano.hombros:
				return RopaCubre.hombros;
			case ParteDelCuerpoHumano.vientre:
				return RopaCubre.belly;
			case ParteDelCuerpoHumano.cuello:
				return RopaCubre.cuello;
			case ParteDelCuerpoHumano.espalda:
				return RopaCubre.espalda;
			case ParteDelCuerpoHumano.pecho:
				return RopaCubre.torzo;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
				return RopaCubre.belly;
			case ParteDelCuerpoHumano.mandibula:
				return RopaCubre.labios;
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
				return RopaCubre.ojos;
			case ParteDelCuerpoHumano.axilas:
				return RopaCubre.hombros;
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.frente:
				return RopaCubre.rostro;
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.orejas:
				return RopaCubre.cabeza;
			default:
				return RopaCubre.None;
			}
		}
	}
}
