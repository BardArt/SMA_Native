using System.Collections.Generic;
using System.Linq;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Hair.Scripts.Geometry.Abstract;
using GPUTools.Hair.Scripts.Geometry.Tools;
using GPUTools.Hair.Scripts.Utils;
using GPUTools.Skinner.Scripts.Providers;
using UnityEngine;

namespace GPUTools.Hair.Scripts.Geometry.Import
{
	[ExecuteInEditMode]
	public class HairGeometryImporter : GeometryProviderBase
	{
		[SerializeField]
		public bool DebugDraw = true;

		[SerializeField]
		public int Segments = 5;

		[SerializeField]
		public HairGroupsProvider HairGroupsProvider = new HairGroupsProvider();

		[SerializeField]
		public MeshProvider ScalpProvider = new MeshProvider();

		[SerializeField]
		public int[] Indices;

		[SerializeField]
		public Bounds Bounds;

		public override Transform rootBone => ScalpProvider.rootBone;

		public override bool Validate(bool log)
		{
			if (Indices == null || Indices.Length == 0)
			{
				if (log)
				{
					Debug.LogError("Provider does not have any generated hair geometry");
				}
				return false;
			}
			return ValidateImpl(log);
		}

		private bool ValidateImpl(bool log)
		{
			if (!ScalpProvider.Validate(log: false))
			{
				if (log)
				{
					Debug.LogError("Scalp field is null");
				}
				return false;
			}
			return HairGroupsProvider.Validate(log);
		}

		public void Process()
		{
			if (ValidateImpl(log: true))
			{
				HairGroupsProvider.Process(ScalpProvider.ToWorldMatrix.inverse);
				Indices = ProcessIndices();
			}
		}

		public override void Dispatch()
		{
			ScalpProvider.Dispatch();
		}

		private void OnDestroy()
		{
			ScalpProvider.Dispose();
		}

		private int[] ProcessMap()
		{
			float accuracy = ScalpProcessingTools.MiddleDistanceBetweenPoints(ScalpProvider.Mesh) * 0.1f;
			if (ScalpProvider.Type == ScalpMeshType.Skinned)
			{
				return ScalpProcessingTools.HairRootToScalpIndices(ScalpProvider.Mesh.vertices.ToList(), HairGroupsProvider.Vertices, GetSegmentsNum(), accuracy).ToArray();
			}
			return new int[HairGroupsProvider.Vertices.Count / GetSegmentsNum()];
		}

		private int[] ProcessIndices()
		{
			float accuracy = ScalpProcessingTools.MiddleDistanceBetweenPoints(ScalpProvider.Mesh) * 0.1f;
			List<int> scalpIndices = ScalpProvider.Mesh.GetIndices(0).ToList();
			List<Vector3> scalpVertices = ScalpProvider.Mesh.vertices.ToList();
			return ScalpProcessingTools.ProcessIndices(scalpIndices, scalpVertices, HairGroupsProvider.VerticesGroups, GetSegmentsNum(), accuracy).ToArray();
		}

		public override GpuBuffer<Matrix4x4> GetTransformsBuffer()
		{
			return ScalpProvider.ToWorldMatricesBuffer;
		}

		public override Matrix4x4 GetToWorldMatrix()
		{
			return ScalpProvider.ToWorldMatrix;
		}

		public override int[] GetHairRootToScalpMap()
		{
			return ProcessMap();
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
			return HairGroupsProvider.Vertices.Count / Segments;
		}

		public override int[] GetIndices()
		{
			return Indices;
		}

		public override List<Vector3> GetVertices()
		{
			return HairGroupsProvider.Vertices;
		}

		public override List<Color> GetColors()
		{
			return HairGroupsProvider.Colors;
		}

		private void OnDrawGizmos()
		{
			if (!DebugDraw || GetVertices() == null || !ValidateImpl(log: false))
			{
				return;
			}
			Matrix4x4 toWorldMatrix = ScalpProvider.ToWorldMatrix;
			List<Vector3> vertices = GetVertices();
			for (int i = 1; i < vertices.Count; i++)
			{
				if (i % Segments != 0)
				{
					Vector3 vector = toWorldMatrix.MultiplyPoint3x4(vertices[i - 1]);
					Vector3 to = toWorldMatrix.MultiplyPoint3x4(vertices[i]);
					Gizmos.DrawLine(vector, to);
				}
			}
			Bounds bounds = GetBounds();
			Gizmos.DrawWireCube(bounds.center, bounds.size);
		}
	}
}
