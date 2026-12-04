using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class CalculosParaBounds
	{
		public static Vector3 ObtenerCentro(List<Vector3> posiciones)
		{
			if (posiciones.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (posiciones.Count == 1)
			{
				return posiciones[0];
			}
			Bounds bounds = new Bounds(posiciones[0], Vector3.zero);
			for (int i = 1; i < posiciones.Count; i++)
			{
				bounds.Encapsulate(posiciones[i]);
			}
			return bounds.center;
		}
	}
}
