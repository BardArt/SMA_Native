using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair
{
	public class CollectionGpuHairQuality : Singleton<CollectionGpuHairQuality>
	{
		[Serializable]
		public class Config
		{
			[Serializable]
			public struct Range
			{
				public float min;

				public float max;
			}

			public Range Distance;

			public Range Ticness;

			public Range Density;

			public Range Detail;
		}

		public Config low = new Config();

		public Config med = new Config();

		public Config hi = new Config();

		public Config veryHigh = new Config();

		protected override void InitData(bool esEditorTime)
		{
		}
	}
}
