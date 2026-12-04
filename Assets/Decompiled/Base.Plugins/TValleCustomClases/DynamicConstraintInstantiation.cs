using System;

namespace TValleCustomClases
{
	public class DynamicConstraintInstantiation<TConstraint> : DynamicInstantiation where TConstraint : class
	{
		private static DynamicConstraintInstantiation<TConstraint> m_singleton;

		public static DynamicConstraintInstantiation<TConstraint> constraintInstance
		{
			get
			{
				if (m_singleton == null)
				{
					m_singleton = new DynamicConstraintInstantiation<TConstraint>();
				}
				return m_singleton;
			}
		}

		public static T InstantiateConstraintType<T>(Type type) where T : TConstraint
		{
			return (T)constraintInstance.Instantiate(type);
		}

		public static TConstraint InstantiateConstraintType(Type type)
		{
			return (TConstraint)constraintInstance.Instantiate(type);
		}

		protected override bool EvaluateType(Type type)
		{
			return typeof(TConstraint).IsAssignableFrom(type);
		}
	}
	public class DynamicConstraintInstantiation<TConstraint, TParam> : DynamicInstantiation<TParam> where TConstraint : class
	{
		private static DynamicConstraintInstantiation<TConstraint, TParam> m_singleton;

		public static DynamicConstraintInstantiation<TConstraint, TParam> constraintInstance
		{
			get
			{
				if (m_singleton == null)
				{
					m_singleton = new DynamicConstraintInstantiation<TConstraint, TParam>();
				}
				return m_singleton;
			}
		}

		public static T InstantiateConstraintType<T>(Type type, TParam param) where T : TConstraint
		{
			return (T)constraintInstance.Instantiate(type, param);
		}

		public static TConstraint InstantiateConstraintType(Type type, TParam param)
		{
			return (TConstraint)constraintInstance.Instantiate(type, param);
		}

		protected override bool EvaluateType(Type type)
		{
			return typeof(TConstraint).IsAssignableFrom(type);
		}
	}
	public class DynamicConstraintInstantiation<TConstraint, TParam1, TParam2> : DynamicInstantiation<TParam1, TParam2> where TConstraint : class
	{
		private static DynamicConstraintInstantiation<TConstraint, TParam1, TParam2> m_singleton;

		public static DynamicConstraintInstantiation<TConstraint, TParam1, TParam2> constraintInstance
		{
			get
			{
				if (m_singleton == null)
				{
					m_singleton = new DynamicConstraintInstantiation<TConstraint, TParam1, TParam2>();
				}
				return m_singleton;
			}
		}

		public static T InstantiateConstraintType<T>(Type type, TParam1 param1, TParam2 param2) where T : TConstraint
		{
			return (T)constraintInstance.Instantiate(type, param1, param2);
		}

		public static TConstraint InstantiateConstraintType(Type type, TParam1 param1, TParam2 param2)
		{
			return (TConstraint)constraintInstance.Instantiate(type, param1, param2);
		}

		protected override bool EvaluateType(Type type)
		{
			return typeof(TConstraint).IsAssignableFrom(type);
		}
	}
	public class DynamicConstraintInstantiation<TConstraint, TParam1, TParam2, TParam3> : DynamicInstantiation<TParam1, TParam2, TParam3> where TConstraint : class
	{
		private static DynamicConstraintInstantiation<TConstraint, TParam1, TParam2, TParam3> m_singleton;

		public static DynamicConstraintInstantiation<TConstraint, TParam1, TParam2, TParam3> constraintInstance
		{
			get
			{
				if (m_singleton == null)
				{
					m_singleton = new DynamicConstraintInstantiation<TConstraint, TParam1, TParam2, TParam3>();
				}
				return m_singleton;
			}
		}

		public static T InstantiateConstraintType<T>(Type type, TParam1 param1, TParam2 param2, TParam3 param3) where T : TConstraint
		{
			return (T)constraintInstance.Instantiate(type, param1, param2, param3);
		}

		public static TConstraint InstantiateConstraintType(Type type, TParam1 param1, TParam2 param2, TParam3 param3)
		{
			return (TConstraint)constraintInstance.Instantiate(type, param1, param2, param3);
		}

		protected override bool EvaluateType(Type type)
		{
			return typeof(TConstraint).IsAssignableFrom(type);
		}
	}
}
