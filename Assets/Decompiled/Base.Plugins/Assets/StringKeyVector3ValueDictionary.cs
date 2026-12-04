using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyVector3ValueDictionary : SerializableDictionary<string, Vector3>
	{
		public StringKeyVector3ValueDictionary()
		{
		}

		public StringKeyVector3ValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}
	}
}
