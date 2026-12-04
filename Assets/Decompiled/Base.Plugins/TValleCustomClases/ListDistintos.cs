using System;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public static class ListDistintos
	{
		public static bool Distintos<T>(this List<T> a, List<T> b)
		{
			if (!a.Distintos())
			{
				return false;
			}
			if (!b.Distintos())
			{
				return false;
			}
			for (int i = 0; i < a.Count; i++)
			{
				T item = a[i];
				if (b.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		public static bool DistintosSeveral<T>(this List<T> list, params List<T>[] lists)
		{
			for (int i = 0; i < lists.Length; i++)
			{
				if (!list.Distintos(lists[i]))
				{
					return false;
				}
			}
			for (int num = lists.Length - 1; num >= 0; num--)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (!lists[num].Distintos(lists[num2]))
					{
						return false;
					}
				}
			}
			return true;
		}

		public static bool Distintos<T>(this List<T> list)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (EqualityComparer<T>.Default.Equals(list[num], list[num2]))
					{
						return false;
					}
				}
			}
			return true;
		}

		public static bool Distintos<T>(this List<T> list, Func<T, T, bool> assert)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (EqualityComparer<T>.Default.Equals(list[num], list[num2]) || !assert(list[num], list[num2]))
					{
						return false;
					}
				}
			}
			return true;
		}

		public static bool Distintos<T>(this List<T> list, Func<T, T, bool> assert, out T duplicate)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (EqualityComparer<T>.Default.Equals(list[num], list[num2]) || !assert(list[num], list[num2]))
					{
						duplicate = list[num];
						return false;
					}
				}
			}
			duplicate = default(T);
			return true;
		}

		public static bool DistintosToNull<T>(this List<T> list)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list[num] == null)
				{
					return false;
				}
			}
			return true;
		}

		public static bool DistintosToNull<T>(this List<T> list, Predicate<T> TrueIfNull)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				T val = list[num];
				if (val == null || TrueIfNull(val))
				{
					return false;
				}
			}
			return true;
		}

		[Obsolete("error")]
		public static bool Comparar<T>(this List<T> list, Func<T, T, bool> comparador)
		{
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (i != j && comparador(list[i], list[j]))
					{
						return false;
					}
				}
			}
			return true;
		}

		[Obsolete("error")]
		public static bool CompararV2<T>(this List<T> list, Func<T, T, bool> comparador)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (EqualityComparer<T>.Default.Equals(list[num], list[num2]) || comparador(list[num], list[num2]))
					{
						return false;
					}
				}
			}
			return true;
		}
	}
}
