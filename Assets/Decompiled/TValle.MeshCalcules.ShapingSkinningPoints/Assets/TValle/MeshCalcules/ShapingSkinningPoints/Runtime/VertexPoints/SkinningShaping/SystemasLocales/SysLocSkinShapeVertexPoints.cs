using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.MeshCalcules;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Shaping.Jobs;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Skinning.SystemasLocales;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.SystemasLocales
{
	public class SysLocSkinShapeVertexPoints : MonoBehaviour
	{
		private bool m_init;

		[SerializeField]
		private SkinnedMeshRenderer m_renderer;

		[SerializeField]
		private List<PointInfo> m_points = new List<PointInfo>();

		private NativeReference<float4x4> m_meshLocalToWorldMatrix;

		private NativeArray<int> m_pointsVertexIndexes;

		private NativeArray<float4x4> m_deformMatrices;

		private NativeArray<PointData> m_pointDeltas;

		private NativeArray<float> m_shapeWeights;

		private NativeParallelMultiHashMap<int, BoneWeight1> m_pointsBonesInfos;

		private NativeParallelMultiHashMap<int, ShapeVertexData> m_pointsShapeInfos;

		private NativeHashMap<int, int> m_indexDePointNameHash;

		private NativeArray<float3> m_pointsWorldPosition;

		private NativeArray<quaternion> m_pointsWorldRotation;

		private NativeArray<float3> m_pointsWorldScale;

		private IWorkingMesh m_meshData;

		private IShapeKeys m_shapeKeys;

		private SkinShapePointJob m_skinningShapingJob;

		private JobHandle? m_skinningShapingJobHandler;

		public SkeletonContexto skeletonContext;

		public IReadOnlyList<PointInfo> points => m_points;

		public NativeHashMap<int, int> indexDePointNameHash => m_indexDePointNameHash;

		public NativeArray<float3>.ReadOnly pointsWorldPosition => m_pointsWorldPosition.AsReadOnly();

		public NativeArray<quaternion>.ReadOnly pointsWorldRotation => m_pointsWorldRotation.AsReadOnly();

		public NativeArray<float3>.ReadOnly pointsWorldScale => m_pointsWorldScale.AsReadOnly();

		public bool isInitiated => m_init;

		private void Awake()
		{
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
			m_meshData = m_renderer?.GetComponent<IWorkingMesh>();
			if (m_meshData == null)
			{
				Debug.LogWarning(GetType().Name + ": " + base.name + ", no va a poder funcionar, no existe " + typeof(IWorkingMesh).Name + " en renderer.", this);
				return;
			}
			m_meshData.Initiate();
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			m_shapeKeys = m_renderer?.GetComponent<IShapeKeys>();
			if (m_shapeKeys == null)
			{
				throw new ArgumentNullException("m_shapeKeys", "m_shapeKeys null reference.");
			}
			m_shapeKeys.Initiate();
			FixPointsIndexes();
			m_meshLocalToWorldMatrix = new NativeReference<float4x4>(Allocator.Persistent);
			m_pointsWorldPosition = new NativeArray<float3>(m_points.Count, Allocator.Persistent);
			m_pointsWorldRotation = new NativeArray<quaternion>(m_points.Count, Allocator.Persistent);
			m_pointsWorldScale = new NativeArray<float3>(m_points.Count, Allocator.Persistent);
			m_pointsVertexIndexes = new NativeArray<int>(m_points.Select((PointInfo p) => p.vertice.index).ToArray(), Allocator.Persistent);
			m_pointDeltas = new NativeArray<PointData>(m_points.Select((PointInfo p) => p.deltaData).ToArray(), Allocator.Persistent);
			m_deformMatrices = new NativeArray<float4x4>(m_meshData.binePosesCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_pointsBonesInfos = new NativeParallelMultiHashMap<int, BoneWeight1>(m_points.Count, Allocator.Persistent);
			m_pointsShapeInfos = new NativeParallelMultiHashMap<int, ShapeVertexData>(m_points.Count, Allocator.Persistent);
			new SysLocSkinVertexPoints.GenerateSkinPointsData
			{
				pointsVertexIndexes = m_pointsVertexIndexes,
				input = m_meshData.allBoneWeightsPerVertIndex,
				output = m_pointsBonesInfos
			}.Schedule().Complete();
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
					populateShapeVertexInfoJob.pointsShapeNormals = m_pointsShapeInfos;
					populateShapeVertexInfoJob.shapeIndex = num;
					populateShapeVertexInfoJob.vertexIndex = pointInfo.vertice.index;
					populateShapeVertexInfoJob.Execute();
				}
			}
			m_shapeWeights = new NativeArray<float>(m_shapeKeys.shapeOriginalCount, Allocator.Persistent);
			m_indexDePointNameHash = new NativeHashMap<int, int>(m_points.Count, Allocator.Persistent);
			for (int num3 = 0; num3 < m_points.Count; num3++)
			{
				m_indexDePointNameHash.Add(m_points[num3].pointName.GetHashCode(), num3);
			}
			m_skinningShapingJob = default(SkinShapePointJob);
			m_skinningShapingJob.meshLocalToWorldMatrix = m_meshLocalToWorldMatrix;
			m_skinningShapingJob.pointsVertexIndexes = m_pointsVertexIndexes;
			m_skinningShapingJob.deformMatrices = m_deformMatrices;
			m_skinningShapingJob.pointsBonesInfos = m_pointsBonesInfos;
			m_skinningShapingJob.pointsShapeInfos = m_pointsShapeInfos;
			m_skinningShapingJob.pointsDeltas = m_pointDeltas;
			m_skinningShapingJob.shapesWeights = m_shapeWeights;
			m_skinningShapingJob.meshVertices = m_meshData.verticesOriginales;
			m_skinningShapingJob.meshNormals = m_meshData.normalesOriginales;
			m_skinningShapingJob.meshTangents = m_meshData.tangentesOriginales;
			m_skinningShapingJob.pointsWorldPosition = m_pointsWorldPosition;
			m_skinningShapingJob.pointsWorldRotation = m_pointsWorldRotation;
			m_skinningShapingJob.pointsWorldScale = m_pointsWorldScale;
			m_init = true;
		}

		private void FixPointsIndexes()
		{
			for (int i = 0; i < m_points.Count; i++)
			{
				m_points[i].pointIndex = i;
			}
		}

		private void OnDestroy()
		{
			m_skinningShapingJobHandler?.Complete();
			if (m_init)
			{
				m_meshLocalToWorldMatrix.Dispose();
				m_pointsWorldPosition.Dispose();
				m_pointsWorldRotation.Dispose();
				m_pointsWorldScale.Dispose();
				m_pointsBonesInfos.Dispose();
				m_pointsShapeInfos.Dispose();
				m_indexDePointNameHash.Dispose();
				m_pointsVertexIndexes.Dispose();
				m_pointDeltas.Dispose();
				m_deformMatrices.Dispose();
				m_shapeWeights.Dispose();
			}
			m_skinningShapingJob = default(SkinShapePointJob);
		}

		public JobHandle SkinShapePoints(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_init)
			{
				return dependsOn;
			}
			m_skinningShapingJobHandler?.Complete();
			m_skinningShapingJobHandler = null;
			m_meshLocalToWorldMatrix.Value = m_meshData.meshTransform.localToWorldMatrix;
			m_shapeKeys.GetWeights(ref m_shapeWeights);
			m_skinningShapingJobHandler = m_meshData.meshSkeleton.CurrentDeformWorldMatrices(skeletonContext, ref m_deformMatrices, dependsOn);
			m_skinningShapingJobHandler = IJobParallelForExtensions.Schedule(m_skinningShapingJob, m_points.Count, m_points.Count.BatchCountSYNC(), m_skinningShapingJobHandler.Value);
			return m_skinningShapingJobHandler.Value;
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

		public void SetRenderer(SkinnedMeshRenderer renderer)
		{
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer", "renderer null reference.");
			}
			if (m_init)
			{
				throw new InvalidOperationException();
			}
			m_renderer = renderer;
		}

		public void AddPoints(IReadOnlyList<Transform> guias, ref List<Transform> created)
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
				FixPointsIndexes();
				if (m_renderer == null)
				{
					throw new ArgumentNullException("m_renderer", "m_renderer null reference.");
				}
				if (created == null)
				{
					created = new List<Transform>(guias.Count);
				}
				if (created.Count > 0)
				{
					created.Clear();
				}
				HashSet<string> hashSet = new HashSet<string>();
				for (int i = 0; i < guias.Count; i++)
				{
					Transform guia = guias[i];
					if (m_points.FirstOrDefault((PointInfo p) => p.pointName == guia.name) != null || !hashSet.Add(guia.name))
					{
						Debug.LogWarning("Ya existe un punto con el mismo nombre: " + guia.name, this);
					}
					else
					{
						created.Add(guia);
					}
				}
				Mesh sharedMesh = m_renderer.sharedMesh;
				Vector3[] vertices = sharedMesh.vertices;
				Vector3[] normals = sharedMesh.normals;
				Vector4[] tangents = sharedMesh.tangents;
				NativeArray<float3> nativeArray = new NativeArray<Vector3>(sharedMesh.vertices, Allocator.TempJob).Reinterpret<float3>();
				NativeList<JobHandle> nativeList = new NativeList<JobHandle>(created.Count, Allocator.Temp);
				List<FindClosestVertexBruteForceJob> list = new List<FindClosestVertexBruteForceJob>(created.Count);
				for (int num = 0; num < created.Count; num++)
				{
					Transform transform = created[num];
					FindClosestVertexBruteForceJob findClosestVertexBruteForceJob = new FindClosestVertexBruteForceJob
					{
						meshVertices = nativeArray.AsReadOnly(),
						closestDistance = new NativeReference<float>(Allocator.TempJob),
						closestVertexIndex = new NativeReference<int>(Allocator.TempJob),
						meshLocalToWorld = new NativeReference<float4x4>(Allocator.TempJob)
						{
							Value = m_renderer.transform.localToWorldMatrix
						},
						worldPointPosition = new NativeReference<float3>(Allocator.TempJob)
						{
							Value = transform.position
						}
					};
					nativeList.Add(findClosestVertexBruteForceJob.Schedule());
					list.Add(findClosestVertexBruteForceJob);
				}
				JobHandle.CompleteAll(nativeList);
				nativeList.Dispose();
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					FindClosestVertexBruteForceJob findClosestVertexBruteForceJob2 = list[num2];
					Transform guia2 = created[num2];
					_ = findClosestVertexBruteForceJob2.closestDistance.Value;
					int value = findClosestVertexBruteForceJob2.closestVertexIndex.Value;
					findClosestVertexBruteForceJob2.closestDistance.Dispose();
					findClosestVertexBruteForceJob2.closestVertexIndex.Dispose();
					findClosestVertexBruteForceJob2.meshLocalToWorld.Dispose();
					findClosestVertexBruteForceJob2.worldPointPosition.Dispose();
					addPoint(m_renderer, guia2, value, vertices, normals, tangents, m_points);
				}
				nativeArray.Dispose();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				created = null;
			}
		}

		[Obsolete("Ya no va nha haber maestros y sclavos, enrealidad se necesita un child of constraint para emular la sclavitud de una guia", true)]
		public void AddSlavePoints(IReadOnlyList<IReadOnlyList<Transform>> guias, ref List<List<Transform>> created)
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
				FixPointsIndexes();
				if (m_renderer == null)
				{
					throw new ArgumentNullException("m_renderer", "m_renderer null reference.");
				}
				if (created == null)
				{
					created = new List<List<Transform>>(guias.Count);
				}
				if (created.Count > 0)
				{
					created.Clear();
				}
				HashSet<string> hashSet = new HashSet<string>();
				List<Transform> list = new List<Transform>(guias.Count);
				for (int i = 0; i < guias.Count; i++)
				{
					IReadOnlyList<Transform> readOnlyList = guias[i];
					List<Transform> list2 = new List<Transform>();
					created.Add(list2);
					for (int j = 0; j < readOnlyList.Count; j++)
					{
						Transform guia = readOnlyList[j];
						if (m_points.FirstOrDefault((PointInfo p) => p.pointName == guia.name) != null || !hashSet.Add(guia.name))
						{
							Debug.LogWarning("Ya existe un punto con el mismo nombre: " + guia.name, this);
							if (j == 0)
							{
								break;
							}
						}
						else
						{
							list2.Add(guia);
						}
						if (j == 0)
						{
							list.Add(guia);
						}
					}
				}
				Mesh sharedMesh = m_renderer.sharedMesh;
				Vector3[] vertices = sharedMesh.vertices;
				Vector3[] normals = sharedMesh.normals;
				Vector4[] tangents = sharedMesh.tangents;
				NativeArray<float3> nativeArray = new NativeArray<Vector3>(sharedMesh.vertices, Allocator.TempJob).Reinterpret<float3>();
				NativeList<JobHandle> nativeList = new NativeList<JobHandle>(list.Count, Allocator.Temp);
				List<FindClosestVertexBruteForceJob> list3 = new List<FindClosestVertexBruteForceJob>(list.Count);
				for (int num = 0; num < list.Count; num++)
				{
					Transform transform = list[num];
					FindClosestVertexBruteForceJob findClosestVertexBruteForceJob = new FindClosestVertexBruteForceJob
					{
						meshVertices = nativeArray.AsReadOnly(),
						closestDistance = new NativeReference<float>(Allocator.TempJob),
						closestVertexIndex = new NativeReference<int>(Allocator.TempJob),
						meshLocalToWorld = new NativeReference<float4x4>(Allocator.TempJob)
						{
							Value = m_renderer.transform.localToWorldMatrix
						},
						worldPointPosition = new NativeReference<float3>(Allocator.TempJob)
						{
							Value = transform.position
						}
					};
					nativeList.Add(findClosestVertexBruteForceJob.Schedule());
					list3.Add(findClosestVertexBruteForceJob);
				}
				JobHandle.CompleteAll(nativeList);
				nativeList.Dispose();
				for (int num2 = 0; num2 < list3.Count; num2++)
				{
					FindClosestVertexBruteForceJob findClosestVertexBruteForceJob2 = list3[num2];
					_ = findClosestVertexBruteForceJob2.closestDistance.Value;
					int value = findClosestVertexBruteForceJob2.closestVertexIndex.Value;
					findClosestVertexBruteForceJob2.closestDistance.Dispose();
					findClosestVertexBruteForceJob2.closestVertexIndex.Dispose();
					findClosestVertexBruteForceJob2.meshLocalToWorld.Dispose();
					findClosestVertexBruteForceJob2.worldPointPosition.Dispose();
					List<Transform> list4 = created[num2];
					for (int num3 = 0; num3 < list4.Count; num3++)
					{
						Transform guia2 = list4[num3];
						addPoint(m_renderer, guia2, value, vertices, normals, tangents, m_points);
					}
				}
				nativeArray.Dispose();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				created = null;
			}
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

		private static void addPoint(SkinnedMeshRenderer renderer, Transform guia, int closestVertexIndex, Vector3[] vertices, Vector3[] normals, Vector4[] tangents, List<PointInfo> toAdd)
		{
			Vector3 vector = vertices[closestVertexIndex];
			Vector3 vector2 = normals[closestVertexIndex];
			float4 @float = tangents[closestVertexIndex];
			quaternion quaternion = quaternion.LookRotationSafe(vector2, @float.xyz);
			PointInfo pointInfo = new PointInfo();
			pointInfo.pointIndex = toAdd.Count;
			pointInfo.pointName = guia.name;
			pointInfo.vertice = new Vertice
			{
				index = closestVertexIndex,
				position = vector,
				normal = vector2,
				tangent = @float.xyz
			};
			pointInfo.initials = new PointData
			{
				postion = renderer.transform.InverseTransformPoint(guia.position),
				rotation = Quaternion.Inverse(renderer.transform.rotation) * guia.rotation
			};
			pointInfo.deltaData = new PointData
			{
				postion = (Vector3)pointInfo.initials.postion - vector,
				rotation = Quaternion.Inverse(quaternion) * pointInfo.initials.rotation
			};
			toAdd.Add(pointInfo);
		}

		private void OnDrawGizmosSelected()
		{
			if (base.enabled && !(m_renderer?.sharedMesh == null))
			{
				Gizmos.matrix = m_renderer.transform.localToWorldMatrix;
				for (int i = 0; i < m_points.Count; i++)
				{
					PointInfo pointInfo = m_points[i];
					Gizmos.color = Color.blue * 0.75f + Color.white * 0.25f;
					Gizmos.DrawLine(pointInfo.vertice.position, pointInfo.vertice.position + pointInfo.vertice.normal * 0.002f);
					Gizmos.color = Color.green * 0.75f + Color.white * 0.25f;
					Gizmos.DrawLine(pointInfo.vertice.position, pointInfo.vertice.position + pointInfo.vertice.tangent * 0.002f);
					float3 @float = pointInfo.vertice.position + pointInfo.deltaData.postion;
					quaternion q = math.mul(quaternion.LookRotationSafe(math.normalizesafe(pointInfo.vertice.normal), math.normalizesafe(pointInfo.vertice.tangent)), pointInfo.deltaData.rotation);
					float3 float2 = math.rotate(q, new float3(0f, 0f, 1f));
					float3 float3 = math.rotate(q, new float3(0f, 1f, 0f));
					Gizmos.color = Color.blue;
					Gizmos.DrawLine(@float, @float + float2 * 0.005f);
					Gizmos.color = Color.green;
					Gizmos.DrawLine(@float, @float + float3 * 0.005f);
				}
			}
		}
	}
}
