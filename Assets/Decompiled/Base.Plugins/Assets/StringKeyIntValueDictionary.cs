using System;
using System.Collections.Generic;
using TValleCustomClases;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyIntValueDictionary : SerializableDictionary<string, int>
	{
		public StringKeyIntValueDictionary()
		{
		}

		public StringKeyIntValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}

		public StringKeyIntValueDictionary(IDictionary<string, int> dictionary)
			: base(dictionary)
		{
		}
	}
}
