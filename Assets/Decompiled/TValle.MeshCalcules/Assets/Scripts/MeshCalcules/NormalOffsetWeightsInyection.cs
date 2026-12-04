using System;

namespace Assets.Scripts.MeshCalcules
{
	[Obsolete]
	public struct NormalOffsetWeightsInyection
	{
		public int index;

		public float offsetWeight;

		public NormalOffsetWeightsInyection(int index, float offsetWeight)
		{
			this.index = index;
			this.offsetWeight = offsetWeight;
		}
	}
}
