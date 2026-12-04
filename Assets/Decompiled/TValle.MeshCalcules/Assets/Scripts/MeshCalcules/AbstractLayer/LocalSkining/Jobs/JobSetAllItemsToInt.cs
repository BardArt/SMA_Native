using System;
using Unity.Collections;
using Unity.Jobs;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs
{
	[Obsolete]
	public struct JobSetAllItemsToInt : IJobParallelFor
	{
		[ReadOnly]
		public int defaultValue;

		[WriteOnly]
		public NativeArray<int> result;

		public void Execute(int i)
		{
			result[i] = defaultValue;
		}
	}
}
