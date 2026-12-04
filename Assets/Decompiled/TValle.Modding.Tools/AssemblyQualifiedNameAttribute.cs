using System;
using UnityEngine;

public class AssemblyQualifiedNameAttribute : PropertyAttribute
{
	public Type implementingClass;

	public Type implementingInterface;

	public AssemblyQualifiedNameAttribute(Type Implementing)
	{
		implementingClass = Implementing;
	}

	public AssemblyQualifiedNameAttribute(Type ImplementingClass, Type ImplementingInterface)
	{
		implementingClass = ImplementingClass;
		implementingInterface = ImplementingInterface;
	}

	public AssemblyQualifiedNameAttribute()
	{
	}

	public bool IsImplementing(Type other)
	{
		if (other == null)
		{
			return false;
		}
		bool flag = implementingClass != null;
		bool flag2 = implementingInterface != null;
		if (!flag && !flag2)
		{
			return true;
		}
		if (flag && flag2)
		{
			if (implementingClass.IsAssignableFrom(other))
			{
				return implementingInterface.IsAssignableFrom(other);
			}
			return false;
		}
		if (flag)
		{
			return implementingClass.IsAssignableFrom(other);
		}
		if (flag2)
		{
			return implementingInterface.IsAssignableFrom(other);
		}
		throw new ArgumentOutOfRangeException();
	}

	public string GetError(Type other)
	{
		if (other == null)
		{
			return string.Empty;
		}
		bool flag = implementingClass != null;
		bool flag2 = implementingInterface != null;
		if (!flag && !flag2)
		{
			return string.Empty;
		}
		if (flag && flag2)
		{
			return "The selected script (" + other.Name + ") does not implement the " + implementingClass.Name + " or " + implementingInterface.Name + " types.";
		}
		if (flag)
		{
			return "The selected script (" + other.Name + ") does not implement the type " + implementingClass.Name;
		}
		if (flag2)
		{
			return "The selected script (" + other.Name + ") does not implement the type " + implementingInterface.Name;
		}
		throw new ArgumentOutOfRangeException();
	}
}
