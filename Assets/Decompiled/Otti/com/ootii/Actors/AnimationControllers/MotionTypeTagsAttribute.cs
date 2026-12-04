using System;
using System.Linq;
using com.ootii.Helpers;

namespace com.ootii.Actors.AnimationControllers
{
	public class MotionTypeTagsAttribute : Attribute
	{
		protected string mValue;

		public string Value => mValue;

		public MotionTypeTagsAttribute(string rValue)
		{
			mValue = rValue;
		}

		public static string GetTypeTags(Type rType)
		{
			string result = "";
			MotionTypeTagsAttribute attribute = ReflectionHelper.GetAttribute<MotionTypeTagsAttribute>(rType);
			if (attribute != null)
			{
				result = attribute.Value;
			}
			return result;
		}

		public static bool Contains(Type rType, string rTypeTag)
		{
			MotionTypeTagsAttribute attribute = ReflectionHelper.GetAttribute<MotionTypeTagsAttribute>(rType);
			if (attribute == null)
			{
				return false;
			}
			if (attribute.Value.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Contains(rTypeTag, StringComparer.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}
}
