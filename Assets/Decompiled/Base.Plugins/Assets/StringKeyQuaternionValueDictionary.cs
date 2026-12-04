using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyQuaternionValueDictionary : SerializableDictionary<string, Quaternion>
	{
		public StringKeyQuaternionValueDictionary()
		{
		}

		public StringKeyQuaternionValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}
	}
}
