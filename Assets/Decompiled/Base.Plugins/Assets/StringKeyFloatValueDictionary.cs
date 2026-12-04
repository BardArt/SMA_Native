using System;
using System.Collections.Generic;
using TValleCustomClases;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyFloatValueDictionary : SerializableDictionary<string, float>
	{
		public StringKeyFloatValueDictionary()
		{
		}

		public StringKeyFloatValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}
	}
}
