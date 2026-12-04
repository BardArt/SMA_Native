using System;
using UnityEngine;

namespace Assets._ReusableScripts.Materiales
{
	[Serializable]
	[Obsolete]
	public struct CopiaDeMaterialData
	{
		public int renderQueueOverride;

		public int renderQueueAdicion;

		[NonSerialized]
		[Obsolete("", true)]
		public Color color;

		public static CopiaDeMaterialData @default => default(CopiaDeMaterialData);
	}
}
