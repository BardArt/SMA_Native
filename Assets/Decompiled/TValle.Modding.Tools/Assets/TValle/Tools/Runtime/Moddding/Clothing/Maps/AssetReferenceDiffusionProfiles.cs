using System;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.TValle.Tools.Runtime.Moddding.Clothing.Maps
{
	[Serializable]
	public sealed class AssetReferenceDiffusionProfiles : AssetReferenceT<DiffusionProfileSettings>
	{
		public AssetReferenceDiffusionProfiles(string guid)
			: base(guid)
		{
		}
	}
}
