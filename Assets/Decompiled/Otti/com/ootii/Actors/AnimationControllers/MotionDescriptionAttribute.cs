using System;
using com.ootii.Helpers;

namespace com.ootii.Actors.AnimationControllers
{
	public class MotionDescriptionAttribute : Attribute
	{
		protected string mValue;

		public string Value => mValue;

		public MotionDescriptionAttribute(string rValue)
		{
			mValue = rValue;
		}

		public static string GetDescription(Type rType)
		{
			string result = "";
			MotionDescriptionAttribute attribute = ReflectionHelper.GetAttribute<MotionDescriptionAttribute>(rType);
			if (attribute != null)
			{
				result = attribute.Value;
			}
			return result;
		}
	}
}
