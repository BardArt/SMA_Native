using System;
using UnityEngine;

namespace Assets
{
	public class SmoothVectors : SmoothItems<Vector3>
	{
		public override Vector3 suavizado
		{
			get
			{
				if (!base.contieneAlgo)
				{
					throw new InvalidOperationException("no se puede hallar el promedio de ningun vector.");
				}
				return suma / base.length;
			}
		}

		public override Vector3 suma
		{
			get
			{
				Vector3 zero = Vector3.zero;
				int num = base.length;
				for (int i = 0; i < num; i++)
				{
					zero += m_dirs[i];
				}
				return zero;
			}
		}

		public Vector3 velocidadPromedio
		{
			get
			{
				int siguienteIndex = m_siguienteIndex;
				int num = SmoothItems<Vector3>.GoNext(ref siguienteIndex, base.length);
				Vector3 zero = Vector3.zero;
				int num2 = base.length;
				num2--;
				for (int num3 = num2; num3 > 0; num3--)
				{
					Vector3 vector = m_dirs[num];
					Vector3 vector2 = m_dirs[siguienteIndex];
					zero += vector2 - vector;
					num = SmoothItems<Vector3>.GoNext(ref siguienteIndex, base.length);
				}
				return zero / num2;
			}
		}

		public SmoothVectors(int capacity)
			: base(capacity)
		{
		}

		public override Vector3 Suavizado(int maxCantidad)
		{
			if (!base.contieneAlgo)
			{
				throw new InvalidOperationException("no se puede hallar el promedio de ningun vector.");
			}
			int num = Mathf.Min(maxCantidad, base.length);
			int siguienteIndex = m_siguienteIndex;
			SmoothItems<Vector3>.GoPrevius(ref siguienteIndex, base.contenidos, base.length);
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < num; i++)
			{
				SmoothItems<Vector3>.GoPrevius(ref siguienteIndex, base.contenidos, base.length);
				try
				{
					zero += m_dirs[siguienteIndex];
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
			return zero / num;
		}
	}
}
