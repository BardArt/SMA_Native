using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Shaping.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Shaping.SystemasLocales
{
	public class SysLocShapeVertexPoints : MonoBehaviour, IMeshComponentInitializable
	{
		private bool m_init;

		private JobHandle? m_lastShapeHandler;

		[SerializeField]
		private SkinnedMeshRenderer m_renderer;

		[SerializeField]
		private List<PointInfo> m_points = new List<PointInfo>();

		private NativeReference<float4x4> m_meshLocalToWorldMatrix;

		private NativeArray<int> m_pointsVertexIndexes;

		private NativeArray<PointData> m_pointDeltas;

		private NativeParallelMultiHashMap<int, ShapeVertexData> m_pointsShapeData;

		private NativeArray<float> m_shapeWeights;

		private NativeArray<float3> m_pointsWorldPosition;

		private NativeArray<quaternion> m_pointsWorldRotation;

		private IMeshData m_meshData;

		private IShapeKeys m_shapeKeys;

		private ShapePointsJob m_shapingJob;

		public IReadOnlyList<PointInfo> points => m_points;

		public NativeArray<float3>.ReadOnly pointsWorldPosition => m_pointsWorldPosition.AsReadOnly();

		public NativeArray<quaternion>.ReadOnly pointsWorldRotation => m_pointsWorldRotation.AsReadOnly();

		public bool isInitiated => m_init;

		private void Awake()
		{
			m_meshData = m_renderer?.GetComponent<IMeshData>();
			if (m_meshData == null)
			{
				throw new ArgumentNullException("m_meshData", "m_meshData null reference.");
			}
			m_meshData.Initiate();
		}

		private void Start()
		{
			Initiate();
		}

		public void Initiate()
		{
			if (m_init)
			{
				return;
			}
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			m_meshData = m_renderer?.GetComponent<IMeshData>();
			if (m_meshData == null)
			{
				throw new ArgumentNullException("m_meshData", "m_meshData null reference.");
			}
			m_meshData.Initiate();
			m_shapeKeys = m_renderer?.GetComponent<IShapeKeys>();
			if (m_shapeKeys == null)
			{
				throw new ArgumentNullException("m_meshSkeleton", "m_meshSkeleton null reference.");
			}
			m_shapeKeys.Initiate();
			FixPointsIndexes();
			m_meshLocalToWorldMatrix = new NativeReference<float4x4>(Allocator.Persistent);
			m_pointsWorldPosition = new NativeArray<float3>(m_points.Count, Allocator.Persistent);
			m_pointsWorldRotation = new NativeArray<quaternion>(m_points.Count, Allocator.Persistent);
			m_pointsShapeData = new NativeParallelMultiHashMap<int, ShapeVertexData>(m_points.Count, Allocator.Persistent);
			m_pointsVertexIndexes = new NativeArray<int>(m_points.Select((PointInfo p) => p.vertice.index).ToArray(), Allocator.Persistent);
			m_pointDeltas = new NativeArray<PointData>(m_points.Select((PointInfo p) => p.deltaData).ToArray(), Allocator.Persistent);
			Vector3[] deltaVertices = new Vector3[m_meshData.verticesOriginalesCount];
			Vector3[] deltaNormals = new Vector3[m_meshData.verticesOriginalesCount];
			Vector3[] deltaTangents = new Vector3[m_meshData.verticesOriginalesCount];
			for (int num = 0; num < m_shapeKeys.shapeOriginalCount; num++)
			{
				m_meshData.originalMesh.GetBlendShapeFrameVertices(num, 0, deltaVertices, deltaNormals, deltaTangents);
				for (int num2 = 0; num2 < m_points.Count; num2++)
				{
					PointInfo pointInfo = m_points[num2];
					PopulateShapeVertexInfoJob populateShapeVertexInfoJob = default(PopulateShapeVertexInfoJob);
					populateShapeVertexInfoJob.deltaNormals = deltaNormals;
					populateShapeVertexInfoJob.deltaTangents = deltaTangents;
					populateShapeVertexInfoJob.deltaVertices = deltaVertices;
					populateShapeVertexInfoJob.pointIndex = pointInfo.pointIndex;
					populateShapeVertexInfoJob.pointsShapeNormals = m_pointsShapeData;
					populateShapeVertexInfoJob.shapeIndex = num;
					populateShapeVertexInfoJob.vertexIndex = pointInfo.vertice.index;
					populateShapeVertexInfoJob.Execute();
				}
			}
			m_shapeWeights = new NativeArray<float>(m_shapeKeys.shapeOriginalCount, Allocator.Persistent);
			m_shapingJob = default(ShapePointsJob);
			m_shapingJob.meshLocalToWorldMatrix = m_meshLocalToWorldMatrix;
			m_shapingJob.meshVertices = m_meshData.verticesOriginales;
			m_shapingJob.meshNormals = m_meshData.normalesOriginales;
			m_shapingJob.meshTangents = m_meshData.tangentesOriginales;
			m_shapingJob.pointsVertexIndexes = m_pointsVertexIndexes;
			m_shapingJob.pointsDeltas = m_pointDeltas;
			m_shapingJob.pointsShapeInfos = m_pointsShapeData;
			m_shapingJob.pointsWorldPosition = m_pointsWorldPosition;
			m_shapingJob.pointsWorldRotation = m_pointsWorldRotation;
			m_shapingJob.shapesWeights = m_shapeWeights;
			m_init = true;
		}

		private void OnDestroy()
		{
			m_lastShapeHandler?.Complete();
			if (m_init)
			{
				m_meshLocalToWorldMatrix.Dispose();
				m_pointsWorldPosition.Dispose();
				m_pointsWorldRotation.Dispose();
				m_pointsShapeData.Dispose();
				m_pointsVertexIndexes.Dispose();
				m_pointDeltas.Dispose();
				m_shapeWeights.Dispose();
			}
			m_shapingJob = default(ShapePointsJob);
		}

		public JobHandle ShapePoints(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_init)
			{
				return dependsOn;
			}
			m_lastShapeHandler?.Complete();
			m_lastShapeHandler = null;
			m_meshLocalToWorldMatrix.Value = m_meshData.meshTransform.localToWorldMatrix;
			m_shapeKeys.GetWeights(ref m_shapeWeights);
			m_lastShapeHandler = IJobParallelForExtensions.Schedule(m_shapingJob, m_points.Count, m_points.Count.BatchCountSYNC(), dependsOn);
			return m_lastShapeHandler.Value;
		}

		private void FixPointsIndexes()
		{
			for (int i = 0; i < m_points.Count; i++)
			{
				m_points[i].pointIndex = i;
			}
		}

		public PointInfo FindPoint(string name)
		{
			return m_points.FirstOrDefault((PointInfo p) => p.pointName == name);
		}

		public void ClearPoints()
		{
			if (m_init)
			{
				throw new InvalidOperationException();
			}
			m_points.Clear();
		}

		public bool AddPoint(Transform point, out PointInfo created)
		{
			if (Application.isPlaying)
			{
				throw new NotSupportedException("No se ha desarrollado el algoritmo para encontrar vertex mas cercano en runtime");
			}
			try
			{
				if (m_init)
				{
					throw new InvalidOperationException();
				}
				created = null;
				FixPointsIndexes();
				if (m_renderer == null)
				{
					throw new ArgumentNullException("m_renderer", "m_renderer null reference.");
				}
				if (m_points.FirstOrDefault((PointInfo p) => p.pointName == point.name) != null)
				{
					Debug.LogError("Ya existe un punto con el mismo nombre: " + point.name, this);
					return false;
				}
				Mesh sharedMesh = m_renderer.sharedMesh;
				Vector3[] vertices = sharedMesh.vertices;
				Vector3[] normals = sharedMesh.normals;
				Vector4[] tangents = sharedMesh.tangents;
				NativeArray<float3> nativeArray = new NativeArray<Vector3>(sharedMesh.vertices, Allocator.TempJob).Reinterpret<float3>();
				FindClosestVertexBruteForceJob jobData = new FindClosestVertexBruteForceJob
				{
					closestDistance = new NativeReference<float>(Allocator.TempJob),
					closestVertexIndex = new NativeReference<int>(Allocator.TempJob),
					meshLocalToWorld = new NativeReference<float4x4>(Allocator.TempJob)
					{
						Value = m_renderer.transform.localToWorldMatrix
					},
					meshVertices = nativeArray.AsReadOnly(),
					worldPointPosition = new NativeReference<float3>(Allocator.TempJob)
					{
						Value = point.position
					}
				};
				jobData.Schedule().Complete();
				_ = jobData.closestDistance.Value;
				int value = jobData.closestVertexIndex.Value;
				jobData.closestDistance.Dispose();
				jobData.closestVertexIndex.Dispose();
				jobData.meshLocalToWorld.Dispose();
				nativeArray.Dispose();
				jobData.worldPointPosition.Dispose();
				Vector3 vector = vertices[value];
				Vector3 vector2 = normals[value];
				float4 @float = tangents[value];
				quaternion quaternion = quaternion.LookRotationSafe(vector2, @float.xyz);
				PointInfo pointInfo = new PointInfo();
				pointInfo.pointIndex = m_points.Count;
				pointInfo.pointName = point.name;
				pointInfo.vertice = new Vertice
				{
					index = value,
					position = vector,
					normal = vector2,
					tangent = @float.xyz
				};
				pointInfo.initials = new PointData
				{
					postion = m_renderer.transform.InverseTransformPoint(point.position),
					rotation = Quaternion.Inverse(m_renderer.transform.rotation) * point.rotation
				};
				pointInfo.deltaData = new PointData
				{
					postion = (Vector3)pointInfo.initials.postion - vector,
					rotation = Quaternion.Inverse(quaternion) * pointInfo.initials.rotation
				};
				m_points.Add(pointInfo);
				created = pointInfo;
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				created = null;
				return false;
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (!(m_renderer?.sharedMesh == null))
			{
				Gizmos.matrix = m_renderer.transform.localToWorldMatrix;
				for (int i = 0; i < m_points.Count; i++)
				{
					PointInfo pointInfo = m_points[i];
					Gizmos.color = Color.blue * 0.75f + Color.white * 0.25f;
					Gizmos.DrawLine(pointInfo.vertice.position, pointInfo.vertice.position + pointInfo.vertice.normal * 0.001f);
					Gizmos.color = Color.green * 0.75f + Color.white * 0.25f;
					Gizmos.DrawLine(pointInfo.vertice.position, pointInfo.vertice.position + pointInfo.vertice.tangent * 0.001f);
					float3 @float = pointInfo.vertice.position + pointInfo.deltaData.postion;
					quaternion q = math.mul(quaternion.LookRotationSafe(math.normalizesafe(pointInfo.vertice.normal), math.normalizesafe(pointInfo.vertice.tangent)), pointInfo.deltaData.rotation);
					float3 float2 = math.rotate(q, new float3(0f, 0f, 1f));
					float3 float3 = math.rotate(q, new float3(0f, 1f, 0f));
					Gizmos.color = Color.blue;
					Gizmos.DrawLine(@float, pointInfo.vertice.position + float2 * 0.002f);
					Gizmos.color = Color.green;
					Gizmos.DrawLine(@float, pointInfo.vertice.position + float3 * 0.002f);
				}
			}
		}
	}
}
