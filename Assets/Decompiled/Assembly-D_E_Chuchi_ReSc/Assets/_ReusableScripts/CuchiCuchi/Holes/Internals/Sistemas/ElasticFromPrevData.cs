using UnityEngine.Jobs;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas
{
	internal class ElasticFromPrevData : ElasticFromOtherData
	{
		protected override bool EsRoot()
		{
			return false;
		}

		protected override int IDIndex()
		{
			return 2;
		}

		protected override TransformAccessArray GetArray(TransformsData transformsData)
		{
			return transformsData.prevAccess;
		}
	}
}
