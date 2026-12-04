using System;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	[Obsolete]
	public struct VertexInyection
	{
		public int index;

		public Vector3 vertex;

		public VertexInyection(int index, Vector3 vertex)
		{
			this.index = index;
			this.vertex = vertex;
		}
	}
}
