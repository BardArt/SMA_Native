using System.Collections.Generic;
using UnityEngine;

public static class ListShuffleExt
{
	public static void AddOrReplase<TKey, TValue>(this IDictionary<TKey, TValue> dicc, TKey key, TValue value)
	{
		if (dicc.ContainsKey(key))
		{
			dicc[key] = value;
		}
		else
		{
			dicc.Add(key, value);
		}
	}

	public static void AddOrSum<TKey>(this IDictionary<TKey, float> dicc, TKey key, float value)
	{
		if (dicc.ContainsKey(key))
		{
			dicc[key] += value;
		}
		else
		{
			dicc.Add(key, value);
		}
	}

	public static int Plus<TKey>(this IDictionary<TKey, int> dicc, TKey key, int plus)
	{
		if (dicc.TryGetValue(key, out var value))
		{
			return dicc[key] = value + plus;
		}
		dicc.Add(key, plus);
		return plus;
	}

	public static int Plus<TKey>(this IDictionary<TKey, int> dicc, ref TKey key, int plus) where TKey : struct
	{
		if (dicc.TryGetValue(key, out var value))
		{
			int num = value + plus;
			dicc[key] = num;
			return num;
		}
		dicc.Add(key, plus);
		return plus;
	}

	public static void Shuffle<T>(this IList<T> list)
	{
		int num = list.Count;
		while (num > 1)
		{
			num--;
			int index = Random.Range(0, num + 1);
			T value = list[index];
			list[index] = list[num];
			list[num] = value;
		}
	}

	public static void Shuffle<T>(this IList<T> list, int length)
	{
		int num = length;
		while (num > 1)
		{
			num--;
			int index = Random.Range(0, num + 1);
			T value = list[index];
			list[index] = list[num];
			list[num] = value;
		}
	}
}
