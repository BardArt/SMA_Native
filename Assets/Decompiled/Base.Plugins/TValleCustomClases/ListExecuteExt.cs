using System;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public static class ListExecuteExt
	{
		public static void Execute<T>(this List<T> list, Action<T> action)
		{
			for (int i = 0; i < list.Count; i++)
			{
				action(list[i]);
			}
		}
	}
}
