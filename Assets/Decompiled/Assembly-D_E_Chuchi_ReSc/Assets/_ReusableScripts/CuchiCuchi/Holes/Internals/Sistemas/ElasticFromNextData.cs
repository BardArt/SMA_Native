using UnityEngine.Jobs;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas
{
	internal class ElasticFromNextData : ElasticFromOtherData
	{
		protected override bool EsRoot()
		{
			return false;
		}

		protected override int IDIndex()
		{
			return 3;
		}

		protected override TransformAccessArray GetArray(TransformsData transformsData)
		{
			return transformsData.nextAccess;
		}
	}
}
