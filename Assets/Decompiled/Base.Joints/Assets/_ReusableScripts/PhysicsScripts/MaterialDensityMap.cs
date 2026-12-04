using System.Collections.Generic;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public static class MaterialDensityMap
	{
		public enum Material
		{
			def,
			water,
			meat,
			fatMeat,
			mamaria
		}

		private static Dictionary<int, float> m_map;

		static MaterialDensityMap()
		{
			m_map = new Dictionary<int, float>();
			m_map.Add(0, 1f);
			m_map.Add(1, 1000f);
			m_map.Add(2, 900f);
			m_map.Add(3, 650f);
			m_map.Add(4, 300f);
		}

		public static float GetDensityOf(Material mat)
		{
			return m_map[(int)mat];
		}

		public static float MassOf(Material mat, float volumen)
		{
			float densityOf = GetDensityOf(mat);
			return volumen * densityOf;
		}

		public static float VolumenOf(Material mat, float mass)
		{
			float densityOf = GetDensityOf(mat);
			return mass / densityOf;
		}
	}
}
