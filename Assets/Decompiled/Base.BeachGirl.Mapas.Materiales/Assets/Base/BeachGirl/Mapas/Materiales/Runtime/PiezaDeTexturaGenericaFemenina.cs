using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[Serializable]
	public class PiezaDeTexturaGenericaFemenina : PiezaDeTexturaBase
	{
		[SerializeField]
		[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
		private string m_skin;

		[SerializeField]
		[StringSelector(typeof(MapaSingletonDeFemaleMateriales), "fieldsEditor")]
		private List<string> m_materials = new List<string>();

		[SerializeField]
		private AssetReference address;

		public override string rendererName => m_skin;

		public override List<string> materialsNames => m_materials;

		public override AssetReference Address => address;
	}
}
