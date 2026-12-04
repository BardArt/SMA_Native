using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.TValle.Tools.Runtime.Moddding.Clothing.Maps
{
	[Serializable]
	public sealed class AssetReferenceMaterial : AssetReferenceT<Material>
	{
		public AssetReferenceMaterial(string guid)
			: base(guid)
		{
		}
	}
}
