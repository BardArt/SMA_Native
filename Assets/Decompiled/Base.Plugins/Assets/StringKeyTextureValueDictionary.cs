using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class StringKeyTextureValueDictionary : SerializableDictionary<string, Texture>
	{
		public StringKeyTextureValueDictionary()
		{
		}

		public StringKeyTextureValueDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}
	}
}
