using System;
using UnityEngine;

namespace InterfaceFields
{
	public class ConstraintTypeAttribute : PropertyAttribute
	{
		public Type constraint;

		public bool required;

		public ConstraintTypeAttribute(Type Constraint)
		{
			constraint = Constraint;
		}

		public ConstraintTypeAttribute(Type Constraint, bool Required)
		{
			constraint = Constraint;
			required = Required;
		}
	}
}
