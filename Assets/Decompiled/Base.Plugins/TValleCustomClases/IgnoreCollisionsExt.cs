using System.Collections.Generic;
using UnityEngine;

namespace TValleCustomClases
{
	public static class IgnoreCollisionsExt
	{
		private static List<Collider> TEMP_A = new List<Collider>();

		private static List<Collider> TEMP_b = new List<Collider>();

		public static void Collisions<T>(this List<T> list, Collider collider, bool ignore) where T : Collider
		{
			for (int i = 0; i < list.Count; i++)
			{
				Physics.IgnoreCollision(list[i], collider, ignore);
			}
		}

		public static void Collisions<T>(this HashSet<T> set, Collider collider, bool ignore) where T : Collider
		{
			foreach (T item in set)
			{
				Physics.IgnoreCollision(item, collider, ignore);
			}
		}

		public static void Collisions<T>(this HashSet<T> set, HashSet<T> others, bool ignore) where T : Collider
		{
			foreach (T other in others)
			{
				set.Collisions(other, ignore);
			}
		}

		public static void Collisions<T>(this HashSet<T> set, List<T> others, bool ignore) where T : Collider
		{
			for (int i = 0; i < others.Count; i++)
			{
				T collider = others[i];
				set.Collisions(collider, ignore);
			}
		}

		public static void Collisions<T>(this List<T> list, List<T> others, bool ignore) where T : Collider
		{
			for (int i = 0; i < others.Count; i++)
			{
				T collider = others[i];
				list.Collisions(collider, ignore);
			}
		}

		public static void Collisions<T>(this List<T> list, HashSet<T> others, bool ignore) where T : Collider
		{
			foreach (T other in others)
			{
				list.Collisions(other, ignore);
			}
		}

		public static void RemoveDisabledAndTriggers<T>(this List<T> list) where T : Collider
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				T val = list[num];
				if (!val.enabled || val.isTrigger)
				{
					list.RemoveAt(num);
				}
			}
		}

		public static void RemoveDisabledAndTriggers<T>(this HashSet<T> set) where T : Collider
		{
			set.RemoveWhere((T c) => !c.enabled || c.isTrigger);
		}

		public static void CollisionsNonTriggers(this Rigidbody a, Rigidbody b, bool ignore)
		{
			a.GetComponentsInChildren(includeInactive: false, TEMP_A);
			b.GetComponentsInChildren(includeInactive: false, TEMP_b);
			TEMP_A.RemoveDisabledAndTriggers();
			TEMP_b.RemoveDisabledAndTriggers();
			TEMP_A.Collisions(TEMP_b, ignore);
			TEMP_b.Clear();
			TEMP_A.Clear();
		}
	}
}
