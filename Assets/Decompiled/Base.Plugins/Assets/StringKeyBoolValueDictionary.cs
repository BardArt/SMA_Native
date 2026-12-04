using System;
using System.Collections.Generic;
using TValleCustomClases;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyBoolValueDictionary : SerializableDictionary<string, bool>
	{
		public StringKeyBoolValueDictionary()
		{
		}

		public StringKeyBoolValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}
	}
}
