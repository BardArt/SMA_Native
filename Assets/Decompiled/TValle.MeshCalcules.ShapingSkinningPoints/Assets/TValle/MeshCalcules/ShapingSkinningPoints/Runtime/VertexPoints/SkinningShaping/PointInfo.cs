using System;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping
{
	[Serializable]
	public class PointInfo
	{
		public int pointIndex;

		public string pointName;

		public PointData initials;

		public PointData deltaData;

		public Vertice vertice;
	}
}
