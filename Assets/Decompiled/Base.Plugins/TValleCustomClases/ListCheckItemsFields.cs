using System;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public static class ListCheckItemsFields
	{
		public static bool CheckItems<T>(this List<T> list, Func<T, bool> checker)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (!checker(list[i]))
				{
					return false;
				}
			}
			return true;
		}
	}
}
