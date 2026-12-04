using System;
using com.ootii.Helpers;

namespace com.ootii.Actors.AnimationControllers
{
	public class MotionNameAttribute : Attribute
	{
		protected string mValue;

		public string Value => mValue;

		public MotionNameAttribute(string rValue)
		{
			mValue = rValue;
		}

		public static string GetName(Type rType)
		{
			string result = "";
			MotionNameAttribute attribute = ReflectionHelper.GetAttribute<MotionNameAttribute>(rType);
			if (attribute != null)
			{
				result = attribute.Value;
			}
			return result;
		}
	}
}
