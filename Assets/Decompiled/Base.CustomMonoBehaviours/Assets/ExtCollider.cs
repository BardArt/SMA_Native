using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public static class ExtCollider
	{
		public static bool ObtenerHit(this List<Collider> collider, bool isdebg, Vector3 punto, Vector3 normal)
		{
			for (int i = 0; i < collider.Count; i++)
			{
				if (collider[i].ObtenerHit(isdebg, punto, normal, out var _))
				{
					return true;
				}
			}
			return false;
		}

		public static bool ObtenerHit(this Collider collider, bool isdebg, Vector3 punto, Vector3 normal, out RaycastHit hit)
		{
			Ray ray = new Ray(punto + normal * 1f, -normal);
			bool flag = collider.Raycast(ray, out hit, 2f);
			if (!flag)
			{
				ray = new Ray(punto + -normal * 1f, normal);
				flag = collider.Raycast(ray, out hit, 2f);
			}
			return flag;
		}
	}
}
