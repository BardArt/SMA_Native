using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class CoolArrayItemAttribute : PropertyAttribute
{
	public bool includeChildre = true;

	public bool reorderable = true;

	public bool removable = true;

	public CoolArrayItemAttribute()
	{
	}

	public CoolArrayItemAttribute(bool Reorderable)
	{
		reorderable = Reorderable;
	}

	public CoolArrayItemAttribute(bool Reorderable, bool Removable)
		: this(Reorderable)
	{
		removable = Removable;
	}

	public CoolArrayItemAttribute(bool Reorderable, bool Removable, bool includeChildre)
		: this(Reorderable, Removable)
	{
		this.includeChildre = includeChildre;
	}
}
