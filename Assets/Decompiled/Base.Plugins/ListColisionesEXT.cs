using System;
using System.Collections.Generic;

public static class ListColisionesEXT
{
	public delegate void OnListCollisionHandler<T, T_Arg>(T a, T b, ref T_Arg argument);

	public static void ColisionarContra<T>(this IList<T> listA, IList<T> listB, Action<T, T> onCollision)
	{
		if (listA == null || listA.Count == 0 || listB == null || listB.Count == 0)
		{
			return;
		}
		for (int i = 0; i < listA.Count; i++)
		{
			T arg = listA[i];
			for (int j = 0; j < listB.Count; j++)
			{
				onCollision(arg, listB[j]);
			}
		}
	}

	public static void ColisionarContraReadOnly<T>(this IReadOnlyList<T> listA, IReadOnlyList<T> listB, Action<T, T> onCollision)
	{
		if (listA == null || listA.Count == 0 || listB == null || listB.Count == 0)
		{
			return;
		}
		for (int i = 0; i < listA.Count; i++)
		{
			T arg = listA[i];
			for (int j = 0; j < listB.Count; j++)
			{
				onCollision(arg, listB[j]);
			}
		}
	}

	public static void Colisionar<T>(this IList<T> list, Action<T, T> onCollision)
	{
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				onCollision(list[num], list[num2]);
			}
		}
	}

	public static void ColisionarReadOnly<T>(this IReadOnlyList<T> list, Action<T, T> onCollision)
	{
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				onCollision(list[num], list[num2]);
			}
		}
	}

	public static void CheckColisionASC<T, T_Arg>(this IReadOnlyList<T> list, Func<T, T, bool> isCollision, OnListCollisionHandler<T, T_Arg> onCollision, ref T_Arg argument)
	{
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				T val = list[num];
				T val2 = list[num2];
				if (isCollision(val, val2))
				{
					onCollision(val, val2, ref argument);
				}
			}
		}
	}

	public static void CheckColisionASC<T>(this IList<T> list, Func<T, T, bool> isCollision, Action<T, T> onCollision)
	{
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				T arg = list[num];
				T arg2 = list[num2];
				if (isCollision(arg, arg2))
				{
					onCollision(arg, arg2);
				}
			}
		}
	}

	public static void CheckColisionDESC<T>(this IList<T> list, Func<T, T, bool> isCollision, Action<T, T> onCollision)
	{
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				T arg = list[i];
				T arg2 = list[j];
				if (isCollision(arg, arg2))
				{
					onCollision(arg, arg2);
				}
			}
		}
	}
}
