using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.MeshCalcules;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Skinning.Jobs;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Skinning.SystemasLocales
{
	public class SysLocSkinVertexPoints : MonoBehaviour
	{
		[BurstCompile]
		internal struct GenerateSkinPointsData : IJob
		{
			[ReadOnly]
			public NativeArray<int> pointsVertexIndexes;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, BoneWeight1> input;

			public NativeParallelMultiHashMap<int, BoneWeight1> output;

			public void Execute()
			{
				output.Clear();
				for (int i = 0; i < pointsVertexIndexes.Length; i++)
				{
					int key = pointsVertexIndexes[i];
					if (input.TryGetFirstValue(key, out var item, out var it))
					{
						do
						{
							output.Add(i, item);
						}
						while (input.TryGetNextValue(out item, ref it));
					}
				}
			}
		}

		private bool m_init;

		[SerializeField]
		private SkinnedMeshRenderer m_renderer;

		[SerializeField]
		private List<PointInfo> m_points = new List<PointInfo>();

		private NativeReference<float4x4> m_meshLocalToWorldMatrix;

		private NativeArray<PointData> m_initials;

		private NativeArray<int> m_pointsVertexIndexes;

		private NativeParallelMultiHashMap<int, BoneWeight1> m_pointsData;

		private NativeArray<float4x4> m_deformMatrices;

		private NativeArray<float3> m_pointsWorldPosition;

		private NativeArray<quaternion> m_pointsWorldRotation;

		private NativeArray<float3> m_pointsWorldScale;

		private IWorkingMesh m_meshData;

		private SkinPointJob m_skinningJob;

		private JobHandle? m_skinningJobHandler;

		public IReadOnlyList<PointInfo> points => m_points;

		public NativeArray<float3>.ReadOnly pointsWorldPosition => m_pointsWorldPosition.AsReadOnly();

		public NativeArray<quaternion>.ReadOnly pointsWorldRotation => m_pointsWorldRotation.AsReadOnly();

		public NativeArray<float3>.ReadOnly pointsWorldScale => m_pointsWorldScale.AsReadOnly();

		public bool isInitiated => m_init;

		private void Awake()
		{
			m_meshData = m_renderer?.GetComponent<IWorkingMesh>();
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
			if (!m_init)
			{
				if (!Application.isPlaying)
				{
					throw new InvalidOperationException();
				}
				FixPointsIndexes();
				m_meshLocalToWorldMatrix = new NativeReference<float4x4>(Allocator.Persistent);
				m_pointsWorldPosition = new NativeArray<float3>(m_points.Count, Allocator.Persistent);
				m_pointsWorldRotation = new NativeArray<quaternion>(m_points.Count, Allocator.Persistent);
				m_pointsWorldScale = new NativeArray<float3>(m_points.Count, Allocator.Persistent);
				m_pointsData = new NativeParallelMultiHashMap<int, BoneWeight1>(m_points.Count, Allocator.Persistent);
				m_initials = new NativeArray<PointData>(m_points.Select((PointInfo p) => p.initials).ToArray(), Allocator.Persistent);
				m_pointsVertexIndexes = new NativeArray<int>(m_points.Select((PointInfo p) => p.vertice.index).ToArray(), Allocator.Persistent);
				m_deformMatrices = new NativeArray<float4x4>(m_meshData.binePosesCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				new GenerateSkinPointsData
				{
					pointsVertexIndexes = m_pointsVertexIndexes,
					input = m_meshData.allBoneWeightsPerVertIndex,
					output = m_pointsData
				}.Schedule().Complete();
				m_skinningJob = default(SkinPointJob);
				m_skinningJob.meshLocalToWorldMatrix = m_meshLocalToWorldMatrix;
				m_skinningJob.pointsVertexIndexes = m_pointsVertexIndexes;
				m_skinningJob.deformMatrices = m_deformMatrices;
				m_skinningJob.pointsBonesInfos = m_pointsData;
				m_skinningJob.pointsWorldPosition = m_pointsWorldPosition;
				m_skinningJob.pointsWorldRotation = m_pointsWorldRotation;
				m_skinningJob.pointsWorldScale = m_pointsWorldScale;
				m_skinningJob.pointsInitials = m_initials;
				m_init = true;
			}
		}

		private void OnDestroy()
		{
			m_skinningJobHandler?.Complete();
			if (m_init)
			{
				m_meshLocalToWorldMatrix.Dispose();
				m_pointsWorldPosition.Dispose();
				m_pointsWorldRotation.Dispose();
				m_pointsWorldScale.Dispose();
				m_pointsData.Dispose();
				m_pointsVertexIndexes.Dispose();
				m_initials.Dispose();
				m_deformMatrices.Dispose();
			}
			m_skinningJob = default(SkinPointJob);
		}

		public JobHandle SkinPoints(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_init)
			{
				return dependsOn;
			}
			m_skinningJobHandler?.Complete();
			m_skinningJobHandler = null;
			m_meshLocalToWorldMatrix.Value = m_meshData.meshTransform.localToWorldMatrix;
			m_skinningJobHandler = m_meshData.meshSkeleton.CurrentDeformWorldMatrices(SkeletonContext.None, ref m_deformMatrices, dependsOn);
			m_skinningJobHandler = IJobParallelForExtensions.Schedule(m_skinningJob, m_points.Count, m_points.Count.BatchCountSYNC(), m_skinningJobHandler.Value);
			return m_skinningJobHandler.Value;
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
