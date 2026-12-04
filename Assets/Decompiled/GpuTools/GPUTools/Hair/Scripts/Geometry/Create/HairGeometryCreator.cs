using System;
using System.Collections.Generic;
using System.Linq;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Hair.Scripts.Geometry.Abstract;
using GPUTools.Hair.Scripts.Geometry.Tools;
using GPUTools.Hair.Scripts.Utils;
using GPUTools.Skinner.Scripts.Providers;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Geometry.Create
{
	[Serializable]
	public class HairGeometryCreator : GeometryProviderBase
	{
		[SerializeField]
		public bool DebugDraw;

		[SerializeField]
		public int Segments = 5;

		[SerializeField]
		public GeometryBrush Brush = new GeometryBrush();

		[SerializeField]
		public MeshProvider ScalpProvider = new MeshProvider();

		[SerializeField]
		public List<GameObject> ColliderProviders = new List<GameObject>();

		[SerializeField]
		public CreatorGeometry Geomery = new CreatorGeometry();

		[SerializeField]
		public Bounds Bounds;

		[SerializeField]
		private int[] indices;

		[SerializeField]
		private List<Vector3> vertices;

		[SerializeField]
		private List<Color> colors;

		[SerializeField]
		private int[] hairRootToScalpIndices;

		[SerializeField]
		private bool isProcessed;

		public override Transform rootBone => ScalpProvider.rootBone;

		private void Awake()
		{
			if (!isProcessed)
			{
				Process();
			}
		}

		public void Optimize()
		{
			Process();
		}

		public void SetDirty()
		{
			isProcessed = false;
		}

		public void Process()
		{
			if (!ScalpProvider.Validate(log: true))
			{
				return;
			}
			List<List<Vector3>> list = new List<List<Vector3>>();
			List<Vector3> list2 = new List<Vector3>();
			List<Color> list3 = new List<Color>();
			foreach (GeometryGroupData item in Geomery.List)
			{
				list.Add(item.Vertices);
				list2.AddRange(item.Vertices);
				list3.AddRange(item.Colors);
			}
			vertices = list2;
			colors = list3;
			Mesh mesh = ScalpProvider.Mesh;
			float accuracy = ScalpProcessingTools.MiddleDistanceBetweenPoints(mesh) * 0.1f;
			indices = ScalpProcessingTools.ProcessIndices(mesh.GetIndices(0).ToList(), mesh.vertices.ToList(), list, Segments, accuracy).ToArray();
			if (ScalpProvider.Type == ScalpMeshType.Skinned)
			{
				hairRootToScalpIndices = ScalpProcessingTools.HairRootToScalpIndices(mesh.vertices.ToList(), vertices, Segments, accuracy).ToArray();
			}
			else
			{
				hairRootToScalpIndices = new int[vertices.Count / GetSegmentsNum()];
			}
			isProcessed = true;
		}

		public override void Dispatch()
		{
			ScalpProvider.Dispatch();
		}

		public override bool Validate(bool log)
		{
			if (ScalpProvider.Validate(log))
			{
				return Geomery.Validate(log);
			}
			return false;
		}

		private void OnDestroy()
		{
			ScalpProvider.Dispose();
		}

		public override Bounds GetBounds()
		{
			return base.transform.TransformBounds(Bounds);
		}

		public override int GetSegmentsNum()
		{
			return Segments;
		}

		public override int GetStandsNum()
		{
			return vertices.Count / Segments;
		}

		public override int[] GetIndices()
		{
			return indices;
		}

		public override List<Vector3> GetVertices()
		{
			return vertices;
		}

		public override List<Color> GetColors()
		{
			return colors;
		}

		public override Matrix4x4 GetToWorldMatrix()
		{
			return ScalpProvider.ToWorldMatrix;
		}

		public override GpuBuffer<Matrix4x4> GetTransformsBuffer()
		{
			return ScalpProvider.ToWorldMatricesBuffer;
		}

		public override int[] GetHairRootToScalpMap()
		{
			return hairRootToScalpIndices;
		}

		private void OnDrawGizmos()
		{
			if (!DebugDraw || !ScalpProvider.Validate(log: false))
			{
				return;
			}
			foreach (GeometryGroupData item in Geomery.List)
			{
				bool isSelected = Geomery.Selected == item;
				item.OnDrawGizmos(Segments, isSelected, ScalpProvider.ToWorldMatrix);
			}
			Bounds bounds = GetBounds();
			Gizmos.DrawWireCube(bounds.center, bounds.size);
		}
	}
}
