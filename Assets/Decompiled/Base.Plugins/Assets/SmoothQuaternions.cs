using System;
using UnityEngine;

namespace Assets
{
	public class SmoothQuaternions : SmoothItems<Quaternion>
	{
		public override Quaternion suavizado
		{
			get
			{
				if (!base.contieneAlgo)
				{
					throw new InvalidOperationException("no se puede hallar el promedio de ningun vector.");
				}
				int num = base.length;
				Quaternion quaternion = m_dirs[0];
				for (int i = 1; i < num; i++)
				{
					float t = 1f / (float)(i + 1);
					quaternion = Quaternion.Slerp(quaternion, m_dirs[i], t);
				}
				return quaternion;
			}
		}

		public override Quaternion suma
		{
			get
			{
				if (!base.contieneAlgo)
				{
					throw new InvalidOperationException("no se puede hallar el promedio de ningun vector.");
				}
				int num = base.length;
				Quaternion result = m_dirs[0];
				for (int i = 1; i < num; i++)
				{
					result *= m_dirs[i];
				}
				return result;
			}
		}

		public SmoothQuaternions()
		{
		}

		public SmoothQuaternions(int capacity)
			: base(capacity)
		{
		}

		public override Quaternion Suavizado(int maxCantidad)
		{
			if (!base.contieneAlgo)
			{
				throw new InvalidOperationException("no se puede hallar el promedio de ningun vector.");
			}
			int num = Mathf.Min(maxCantidad, base.length);
			int siguienteIndex = m_siguienteIndex;
			SmoothItems<Quaternion>.GoPrevius(ref siguienteIndex, base.contenidos, base.length);
			Quaternion quaternion = m_dirs[siguienteIndex];
			for (int i = 0; i < num; i++)
			{
				SmoothItems<Quaternion>.GoPrevius(ref siguienteIndex, base.contenidos, base.length);
				float t = 1f / (float)(i + 2);
				try
				{
					quaternion = Quaternion.Slerp(quaternion, m_dirs[siguienteIndex], t);
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
			return quaternion;
		}
	}
}
