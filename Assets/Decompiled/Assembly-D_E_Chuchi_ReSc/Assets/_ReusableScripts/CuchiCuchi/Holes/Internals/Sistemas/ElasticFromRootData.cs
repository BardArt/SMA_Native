using UnityEngine.Jobs;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas
{
	internal class ElasticFromRootData : ElasticFromOtherData
	{
		protected override bool EsRoot()
		{
			return true;
		}

		protected override TransformAccessArray GetArray(TransformsData transformsData)
		{
			return transformsData.rootAccess;
		}

		protected override int IDIndex()
		{
			return 1;
		}
	}
}
