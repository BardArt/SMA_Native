using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class RequiredAttribute : PropertyAttribute
{
	public bool readOnly;

	public RequiredAttribute()
	{
	}

	public RequiredAttribute(bool readOnly)
	{
		this.readOnly = readOnly;
	}
}
