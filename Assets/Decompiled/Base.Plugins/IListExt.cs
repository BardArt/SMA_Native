using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class IListExt
{
	public static int GetWrappedIndex(this int index, int length)
	{
		if (length <= 0)
		{
			throw new ArgumentException("Length must be greater than 0.");
		}
		return (index % length + length) % length;
	}

	public static void ForEach(this IEnumerable enumeration, Action<object, int> action)
	{
		int num = 0;
		foreach (object item in enumeration)
		{
			action(item, num);
			num++;
		}
	}

	public static void ForEach<T>(this IEnumerable<T> enumeration, Action<T, int> action)
	{
		int num = 0;
		foreach (T item in enumeration)
		{
			action(item, num);
			num++;
		}
	}

	public static void ForEach(this IEnumerable enumeration, Action<object> action)
	{
		foreach (object item in enumeration)
		{
			action(item);
		}
	}

	public static void ForEach<T>(this IEnumerable<T> enumeration, Action<T> action)
	{
		foreach (T item in enumeration)
		{
			action(item);
		}
	}

	public static bool ScrambledAndCountEquals<T>(this IEnumerable<T> list1, IEnumerable<T> list2)
	{
		int num = list1.Count();
		int num2 = list2.Count();
		if (num != num2)
		{
			return false;
		}
		if (num == 0)
		{
			return true;
		}
		return list1.ScrambledEquals(list2);
	}

	public static bool ScrambledAndCountEquals<T, T_Arg>(this IEnumerable<T> list1, IEnumerable<T> list2, Func<T, T_Arg> argGetter)
	{
		int num = list1.Count();
		int num2 = list2.Count();
		if (num != num2)
		{
			return false;
		}
		if (num == 0)
		{
			return true;
		}
		return list1.ScrambledEquals(list2, argGetter);
	}

	public static bool ScrambledAndCountEquals<T, T2>(this IEnumerable<T> list1, IEnumerable<T2> list2, Func<T2, T> getter)
	{
		int num = list1.Count();
		int num2 = list2.Count();
		if (num != num2)
		{
			return false;
		}
		if (num == 0)
		{
			return true;
		}
		return list1.ScrambledEquals(list2, getter);
	}

	public static bool ScrambledEquals<T>(this IEnumerable<T> list1, IEnumerable<T> list2)
	{
		Dictionary<T, int> dictionary = new Dictionary<T, int>();
		foreach (T item in list1)
		{
			if (dictionary.ContainsKey(item))
			{
				dictionary[item]++;
			}
			else
			{
				dictionary.Add(item, 1);
			}
		}
		foreach (T item2 in list2)
		{
			if (dictionary.ContainsKey(item2))
			{
				dictionary[item2]--;
				continue;
			}
			return false;
		}
		return dictionary.Values.All((int c) => c == 0);
	}

	public static bool ScrambledEquals<T, T_Arg>(this IEnumerable<T> list1, IEnumerable<T> list2, Func<T, T_Arg> argGetter)
	{
		Dictionary<T_Arg, int> dictionary = new Dictionary<T_Arg, int>();
		foreach (T item in list1)
		{
			T_Arg key = argGetter(item);
			if (dictionary.ContainsKey(key))
			{
				dictionary[key]++;
			}
			else
			{
				dictionary.Add(key, 1);
			}
		}
		foreach (T item2 in list2)
		{
			T_Arg key2 = argGetter(item2);
			if (dictionary.ContainsKey(key2))
			{
				dictionary[key2]--;
				continue;
			}
			return false;
		}
		return dictionary.Values.All((int c) => c == 0);
	}

	public static bool ScrambledEquals<T, T2>(this IEnumerable<T> list1, IEnumerable<T2> list2, Func<T2, T> getter)
	{
		Dictionary<T, int> dictionary = new Dictionary<T, int>();
		foreach (T item in list1)
		{
			if (dictionary.ContainsKey(item))
			{
				dictionary[item]++;
			}
			else
			{
				dictionary.Add(item, 1);
			}
		}
		foreach (T2 item2 in list2)
		{
			T key = getter(item2);
			if (dictionary.ContainsKey(key))
			{
				dictionary[key]--;
				continue;
			}
			return false;
		}
		return dictionary.Values.All((int c) => c == 0);
	}

	public static int IndexOf<T>(this IReadOnlyList<T> self, T elementToFind)
	{
		if (self is IList<T>)
		{
			return ((IList<T>)self).IndexOf(elementToFind);
		}
		int num;
		for (num = 0; num < self.Count; num++)
		{
			if (object.Equals(self[num], elementToFind))
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public static bool ContieneIndexReadOnly<T>(this IReadOnlyCollection<T> list, int index)
	{
		if (index < 0)
		{
			return false;
		}
		return index < list.Count;
	}

	public static bool ContainsAllItems<T>(this IEnumerable<T> a, IEnumerable<T> b)
	{
		return !b.Except(a).Any();
	}

	public static bool ContainsSomeItem<T>(this IEnumerable<T> a, IEnumerable<T> b)
	{
		return a.Intersect(b).Any();
	}

	public static bool ContieneIndexBase(this ICollection list, int index)
	{
		if (index < 0)
		{
			return false;
		}
		return index < list.Count;
	}

	public static bool ContieneIndex<T>(this ICollection<T> list, int index)
	{
		if (index < 0)
		{
			return false;
		}
		return index < list.Count;
	}

	public static T GetValueOrDefault<T>(this IList<T> list, int index)
	{
		if (!list.ContieneIndex(index))
		{
			return default(T);
		}
		return list[index];
	}

	public static void SetValueAt<T>(this IList<T> list, int index, T value)
	{
		if (index >= 0)
		{
			while (!list.ContieneIndex(index))
			{
				list.Add(default(T));
			}
			list[index] = value;
		}
	}

	public static T GetValueOrDefaultReadOnly<T>(this IReadOnlyList<T> list, int index)
	{
		if (!list.ContieneIndexReadOnly(index))
		{
			return default(T);
		}
		return list[index];
	}

	public static int RandomIndexConPreferenciaAlPrimeroReadOnly<T>(this IReadOnlyCollection<T> list, float probabilidadInicial = 50f, int maxCount = -1)
	{
		if (list.Count == 0)
		{
			return -1;
		}
		if (list.Count == 1)
		{
			return 0;
		}
		if (maxCount <= 0)
		{
			maxCount = list.Count;
		}
		maxCount = Math.Min(list.Count, maxCount);
		probabilidadInicial /= 100f;
		float num = 1f / (float)list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			if (i > maxCount)
			{
				return 0;
			}
			int num2 = list.Count - i;
			float num3 = num * (float)num2;
			if ((probabilidadInicial * num3).ProcMod())
			{
				return i;
			}
		}
		return 0;
	}

	public static int RandomIndexConPreferenciaAlPrimeroNoChanceMod<T>(this ICollection<T> list, float probabilidadInicial = 50f, int maxCount = -1)
	{
		if (list.Count == 0)
		{
			return -1;
		}
		if (list.Count == 1)
		{
			return 0;
		}
		if (maxCount <= 0)
		{
			maxCount = list.Count;
		}
		maxCount = Math.Min(list.Count, maxCount);
		probabilidadInicial /= 100f;
		for (int i = 0; i < list.Count; i++)
		{
			if (i > maxCount)
			{
				return 0;
			}
			if (probabilidadInicial.ProcMod())
			{
				return i;
			}
		}
		return 0;
	}

	public static int RandomIndexConPreferenciaAlPrimero<T>(this ICollection<T> list, float probabilidadInicial = 50f, int maxCount = -1)
	{
		if (list.Count == 0)
		{
			return -1;
		}
		if (list.Count == 1)
		{
			return 0;
		}
		if (maxCount <= 0)
		{
			maxCount = list.Count;
		}
		maxCount = Math.Min(list.Count, maxCount);
		probabilidadInicial /= 100f;
		float num = 1f / (float)list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			if (i > maxCount)
			{
				return 0;
			}
			int num2 = list.Count - i;
			float num3 = num * (float)num2;
			if ((probabilidadInicial * num3).ProcMod())
			{
				return i;
			}
		}
		return 0;
	}

	public static int NextIndexSafe(this int count, int currentIndex)
	{
		currentIndex++;
		if (currentIndex >= count)
		{
			return 0;
		}
		return currentIndex;
	}

	public static int NextIndexSafe(this ICollection collection, int currentIndex)
	{
		currentIndex++;
		if (currentIndex >= collection.Count)
		{
			return 0;
		}
		return currentIndex;
	}

	public static int RandomIndex<T>(this IList<T> list)
	{
		if (list.Count == 0)
		{
			return -1;
		}
		if (list.Count == 1)
		{
			return 0;
		}
		return UnityEngine.Random.Range(0, list.Count);
	}

	public static IEnumerable<T> RandomTake<T>(this IEnumerable<T> enumerable, int count)
	{
		return from par in (from item in enumerable
				select (item: item, value: UnityEngine.Random.value) into par
				orderby par.value
				select par).Take(count)
			select par.item;
	}

	public static int RandomIndex<T>(this IReadOnlyCollection<T> list)
	{
		if (list.Count == 0)
		{
			return -1;
		}
		if (list.Count == 1)
		{
			return 0;
		}
		return UnityEngine.Random.Range(0, list.Count);
	}

	public static T RandomItem<T>(this IList<T> list)
	{
		if (list.Count <= 0)
		{
			return default(T);
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	public static T RandomItemReadOnly<T>(this IReadOnlyList<T> list)
	{
		if (list.Count <= 0)
		{
			return default(T);
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	public static T RandomItemConPreferenciaAlPrimeroNoChaceMod<T>(this IList<T> list, float probabilidadInicial = 50f, int maxCount = -1)
	{
		int num = list.RandomIndexConPreferenciaAlPrimeroNoChanceMod(probabilidadInicial, maxCount);
		if (num < 0)
		{
			return default(T);
		}
		return list[num];
	}

	public static T RandomItemConPreferenciaAlPrimero<T>(this IList<T> list, float probabilidadInicial = 50f, int maxCount = -1)
	{
		int num = list.RandomIndexConPreferenciaAlPrimero(probabilidadInicial, maxCount);
		if (num < 0)
		{
			return default(T);
		}
		return list[num];
	}

	public static T RandomItemConPreferenciaAlPrimeroReadOnly<T>(this IReadOnlyList<T> list, float probabilidadInicial = 50f, int maxCount = -1)
	{
		int num = list.RandomIndexConPreferenciaAlPrimeroReadOnly(probabilidadInicial, maxCount);
		if (num < 0)
		{
			return default(T);
		}
		return list[num];
	}

	public static T MaxByOrDefault<T>(this IList<T> list, Func<T, float> valueGetter)
	{
		int count = list.Count;
		T result = default(T);
		float num = float.MinValue;
		for (int i = 0; i < count; i++)
		{
			T val = list[i];
			float num2 = valueGetter(val);
			if (num2 > num)
			{
				num = num2;
				result = val;
			}
		}
		return result;
	}
}
