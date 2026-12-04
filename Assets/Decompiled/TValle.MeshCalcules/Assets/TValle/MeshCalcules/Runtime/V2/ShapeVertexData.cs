using System;
using Unity.Mathematics;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	[Serializable]
	public struct ShapeVertexData
	{
		public int shapeIndex;

		public float3 deltaVertice;

		public float3 deltaNormal;

		public float3 deltaTangent;
	}
}
