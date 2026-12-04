using System.Collections.Generic;

namespace Assets
{
	internal class TypeKeyUnityValueDictionaryComparador : IEqualityComparer<SerializableType>
	{
		public bool Equals(SerializableType x, SerializableType y)
		{
			return x.type == y.type;
		}

		public int GetHashCode(SerializableType obj)
		{
			return obj.type.GetHashCode();
		}
	}
}
