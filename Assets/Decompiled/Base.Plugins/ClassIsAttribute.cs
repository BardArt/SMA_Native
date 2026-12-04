using System;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public sealed class ClassIsAttribute : ClassTypeConstraintAttribute
{
	public Type BaseType1 { get; private set; }

	public Type BaseType2 { get; private set; }

	public ClassIsAttribute(Type baseType1)
	{
		BaseType1 = baseType1;
	}

	public ClassIsAttribute(Type baseType1, Type baseType2)
		: this(baseType1)
	{
		BaseType2 = baseType2;
	}

	public override bool IsConstraintSatisfied(Type type)
	{
		if (base.IsConstraintSatisfied(type) && BaseType1.IsAssignableFrom(type))
		{
			if (!(BaseType2 == null))
			{
				return BaseType2.IsAssignableFrom(type);
			}
			return true;
		}
		return false;
	}
}
