using System;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public static class ListCustomFind
	{
		public static T Find<T, Y>(this List<T> list, Y param, Func<T, Y, bool> comparer)
		{
			for (int i = 0; i < list.Count; i++)
			{
				T val = list[i];
				if (comparer(val, param))
				{
					return val;
				}
			}
			return default(T);
		}
	}
}
