using System;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.Materiales
{
	[Serializable]
	public abstract class MaterialData : GlobalUserBigData
	{
		public AssetReference address;

		protected sealed override void OnInit()
		{
		}

		protected sealed override bool OnIsPostInitValid()
		{
			return true;
		}

		protected sealed override bool OnIsPreInitValid()
		{
			return !string.IsNullOrEmpty(address?.AssetGUID);
		}
	}
}
