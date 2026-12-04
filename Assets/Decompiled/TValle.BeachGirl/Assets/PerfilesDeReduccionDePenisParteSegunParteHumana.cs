using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public static class PerfilesDeReduccionDePenisParteSegunParteHumana
	{
		private static Dictionary<int, float> m_modDeMinScalaSegunParteHumana;

		static PerfilesDeReduccionDePenisParteSegunParteHumana()
		{
			m_modDeMinScalaSegunParteHumana = new Dictionary<int, float>
			{
				{ 26, 0.8f },
				{ 24, 1f },
				{ 22, 0.8f },
				{ 23, 0.9f },
				{ 2, 0.9f },
				{ 25, 0.9f },
				{ 34, 0.85f },
				{ 28, 1f },
				{ 32, 1f },
				{ 31, 1f },
				{ 30, 1f }
			};
		}

		public static float ModDeMinScalaSegunParteHumana(IReadOnlyList<ParteDelCuerpoHumano> partes)
		{
			float num = 1f;
			for (int i = 0; i < partes.Count; i++)
			{
				num = Mathf.Max(num, ModDeMinScalaSegunParteHumana(partes[i]));
			}
			return num;
		}

		public static float ModDeMinScalaSegunParteHumana(ParteDelCuerpoHumano parte)
		{
			if (!m_modDeMinScalaSegunParteHumana.TryGetValue((int)parte, out var value))
			{
				return 1f;
			}
			return value;
		}

		public static float ModDeVelocidadSegunModDeMinScala(float minScaleMod)
		{
			return 1f / minScaleMod;
		}
	}
}
