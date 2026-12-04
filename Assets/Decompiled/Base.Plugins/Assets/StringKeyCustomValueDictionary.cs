using System;
using System.Collections.Generic;
using TValleCustomClases;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyCustomValueDictionary : SerializableDictionary<string, object>
	{
		public StringKeyCustomValueDictionary()
		{
		}

		public StringKeyCustomValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}
	}
}
