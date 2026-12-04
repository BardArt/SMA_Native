using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	public static class TessellationDeMaterial
	{
		public static void Set(Material mat, MaterialFieldsDeTessellation<int> fields, float amount, float phongSmoothing, float minDistance, float maxDistance)
		{
			mat.SetFloat(fields.amount, amount);
			mat.SetFloat(fields.smoothness, phongSmoothing);
			mat.SetFloat(fields.startFadeDistance, minDistance);
			mat.SetFloat(fields.endFadeDistance, maxDistance);
		}

		public static void TurnOff(Material mat, MaterialFieldsDeTessellation<int> fields)
		{
			mat.SetFloat(fields.amount, 1f);
			mat.SetFloat(fields.smoothness, 0f);
			mat.SetFloat(fields.startFadeDistance, 0f);
			mat.SetFloat(fields.endFadeDistance, 0f);
		}

		public static void Set(IEnumerable<Material> mats, MaterialFieldsDeTessellation<int> fields, float amount, float phongSmoothing, float minDistance, float maxDistance)
		{
			foreach (Material mat in mats)
			{
				Set(mat, fields, amount, phongSmoothing, minDistance, maxDistance);
			}
		}

		public static void TurnOff(IEnumerable<Material> mats, MaterialFieldsDeTessellation<int> fields)
		{
			foreach (Material mat in mats)
			{
				TurnOff(mat, fields);
			}
		}
	}
}
