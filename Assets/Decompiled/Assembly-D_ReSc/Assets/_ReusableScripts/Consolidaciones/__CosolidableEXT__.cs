using System;
using UnityEngine;

namespace Assets._ReusableScripts.Consolidaciones
{
	public static class __CosolidableEXT__
	{
		public static string Ruta(this UnityEngine.Object obj)
		{
			throw new NotSupportedException("Solo se puede obtener ruta en EDITOR");
		}
	}
}
