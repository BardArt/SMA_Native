using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	public abstract class PiezaDeTexturaBase
	{
		public abstract string rendererName { get; }

		public abstract List<string> materialsNames { get; }

		public abstract AssetReference Address { get; }

		public bool isValid
		{
			get
			{
				if (!string.IsNullOrEmpty(rendererName) && materialsNames.Count > 0)
				{
					return Address != null;
				}
				return false;
			}
		}

		public void Load(Animator anim, Texture textura, IList<int> fields, ICollection<string> ignorarMateriales)
		{
			TextureFieldMaterialLoader.LoadOnFemale(rendererName, materialsNames, anim, textura, fields, ignorarMateriales);
		}
	}
}
