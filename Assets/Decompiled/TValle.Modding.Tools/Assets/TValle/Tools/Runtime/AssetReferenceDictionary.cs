using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;

namespace Assets.TValle.Tools.Runtime
{
	[Serializable]
	public sealed class AssetReferenceDictionary : SerializableDictionary<string, AssetReference>
	{
		public AssetReferenceDictionary()
		{
		}

		public AssetReferenceDictionary(IEqualityComparer<string> comparer)
			: base(comparer)
		{
		}
	}
}
