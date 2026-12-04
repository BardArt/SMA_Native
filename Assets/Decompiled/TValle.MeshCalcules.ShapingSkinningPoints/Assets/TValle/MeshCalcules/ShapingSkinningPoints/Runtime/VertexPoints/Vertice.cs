using System;
using Unity.Mathematics;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints
{
	[Serializable]
	public struct Vertice
	{
		public int index;

		public float3 position;

		public float3 normal;

		public float3 tangent;
	}
}
