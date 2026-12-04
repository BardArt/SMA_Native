using System;
using UnityEngine;

namespace com.ootii.Actors.Attributes
{
	public class EnumAttributeTypes
	{
		public const int TAG = 0;

		public const int STRING = 1;

		public const int FLOAT = 2;

		public const int INT = 3;

		public const int BOOL = 4;

		public const int VECTOR2 = 5;

		public const int VECTOR3 = 6;

		public const int VECTOR4 = 7;

		public const int QUATERNION = 8;

		public const int TRANSFORM = 9;

		public const int GAMEOBJECT = 10;

		public static string[] Names = new string[11]
		{
			"Tag", "String", "Float", "Integer", "Boolean", "Vector2", "Vector3", "Vector4", "Quaternion", "Transform",
			"GameObject"
		};

		public static Type[] Types = new Type[11]
		{
			null,
			typeof(string),
			typeof(float),
			typeof(int),
			typeof(bool),
			typeof(Vector2),
			typeof(Vector3),
			typeof(Vector4),
			typeof(Quaternion),
			typeof(Transform),
			typeof(GameObject)
		};

		public static int GetEnum(Type rType)
		{
			for (int i = 0; i < Types.Length; i++)
			{
				if (Types[i] == rType)
				{
					return i;
				}
			}
			return 0;
		}

		public static string GetName(Type rType)
		{
			for (int i = 0; i < Types.Length; i++)
			{
				if (Types[i] == rType)
				{
					return Names[i];
				}
			}
			return "Tag";
		}
	}
}
