using System.Collections.Generic;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Shaping.Jobs
{
	public struct PopulateShapeVertexInfoJob
	{
		public int? pointIndex;

		public int? shapeIndex;

		public int? vertexIndex;

		public Vector3[] deltaVertices;

		public Vector3[] deltaNormals;

		public Vector3[] deltaTangents;

		public NativeParallelMultiHashMap<int, ShapeVertexData> pointsShapeNormals;

		public HashSet<int> usingShapes;

		public void Execute()
		{
			Vector3 vector = deltaVertices[vertexIndex.Value];
			if (math.lengthsq(vector) > 1.1754944E-38f)
			{
				ShapeVertexData item = new ShapeVertexData
				{
					deltaVertice = vector,
					deltaNormal = deltaNormals[vertexIndex.Value],
					deltaTangent = deltaTangents[vertexIndex.Value],
					shapeIndex = shapeIndex.Value
				};
				pointsShapeNormals.Add(pointIndex.Value, item);
				if (usingShapes != null)
				{
					usingShapes.Add(shapeIndex.Value);
				}
			}
		}
	}
}
