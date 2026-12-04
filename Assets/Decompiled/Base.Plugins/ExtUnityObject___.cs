using UnityEngine;

public static class ExtUnityObject___
{
	public static T Coalescing<T>(this T obj) where T : Object
	{
		if (obj == null)
		{
			return null;
		}
		return obj;
	}
}
