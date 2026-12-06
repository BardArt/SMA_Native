using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Abstracts
{
	public abstract class BaseWorkingMesh : MonoBehaviour, IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh
	{
		[BurstCompile]
		public struct PopulateShapeVertexInfoAllJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeReference<int> shapeIndex;

			[ReadOnly]
			public NativeArray<float3> deltaVertices;

			[ReadOnly]
			public NativeArray<float3> deltaNormals;

			[ReadOnly]
			public NativeArray<float3> deltaTangents;

			[WriteOnly]
			public NativeParallelMultiHashMap<int, ShapeVertexData>.ParallelWriter pointsShapeNormals;

			public void Execute(int vertexIndex)
			{
				float3 @float = deltaVertices[vertexIndex];
				float3 float2 = deltaNormals[vertexIndex];
				float3 float3 = deltaTangents[vertexIndex];
				if (math.lengthsq(@float) > 1.1754944E-38f || math.lengthsq(float2) > 1.1754944E-38f || math.lengthsq(float3) > 1.1754944E-38f)
				{
					ShapeVertexData item = new ShapeVertexData
					{
						deltaVertice = @float,
						deltaNormal = float2,
						deltaTangent = float3,
						shapeIndex = shapeIndex.Value
					};
					pointsShapeNormals.Add(vertexIndex, item);
				}
			}
		}

		[BurstCompile]
		public struct PopulateShapeVertexInfoJob : IJob
		{
			[ReadOnly]
			public NativeReference<int> vertexCount;

			[ReadOnly]
			public NativeReference<int> shapeIndex;

			[ReadOnly]
			public NativeArray<float3> deltaVertices;

			[ReadOnly]
			public NativeArray<float3> deltaNormals;

			[ReadOnly]
			public NativeArray<float3> deltaTangents;

			[WriteOnly]
			public NativeParallelMultiHashMap<int, ShapeVertexData> pointsShapeNormals;

			public void Execute()
			{
				int value = vertexCount.Value;
				for (int i = 0; i < value; i++)
				{
					float3 @float = deltaVertices[i];
					float3 float2 = deltaNormals[i];
					float3 float3 = deltaTangents[i];
					if (math.lengthsq(@float) > 1.1754944E-38f || math.lengthsq(float2) > 1.1754944E-38f || math.lengthsq(float3) > 1.1754944E-38f)
					{
						ShapeVertexData item = new ShapeVertexData
						{
							deltaVertice = @float,
							deltaNormal = float2,
							deltaTangent = float3,
							shapeIndex = shapeIndex.Value
						};
						pointsShapeNormals.Add(i, item);
					}
				}
			}
		}

		public struct PopulateShapeVertexInfoAll
		{
			public int shapeIndex;

			public int vertexIndex;

			public Vector3[] deltaVertices;

			public Vector3[] deltaNormals;

			public Vector3[] deltaTangents;

			public NativeParallelMultiHashMap<int, ShapeVertexData> pointsShapeNormals;

			public HashSet<int> usingShapes;

			public void Execute()
			{
				Vector3 vector = deltaVertices[vertexIndex];
				if (math.lengthsq(vector) > 1.1754944E-38f)
				{
					ShapeVertexData item = new ShapeVertexData
					{
						deltaVertice = vector,
						deltaNormal = deltaNormals[vertexIndex],
						deltaTangent = deltaTangents[vertexIndex],
						shapeIndex = shapeIndex
					};
					pointsShapeNormals.Add(vertexIndex, item);
					if (usingShapes != null)
					{
						usingShapes.Add(shapeIndex);
					}
				}
			}
		}

		public class Handles : IDisposable
		{
			private NativeList<JobHandle> m_handles;

			public void Init()
			{
				m_handles = new NativeList<JobHandle>(Allocator.Persistent);
			}

			public JobHandle Dependencies()
			{
				return JobHandle.CombineDependencies(m_handles);
			}

			public void Add(JobHandle handle)
			{
				m_handles.Add(in handle);
			}

			public void CompleteAll()
			{
				if (m_handles.Length > 0)
				{
					JobHandle.CompleteAll(m_handles);
					m_handles.Clear();
				}
			}

			public void Dispose()
			{
				CompleteAll();
				m_handles.Dispose();
			}
		}

		protected Transform m_meshTransform;

		protected bool m_initiated;

		protected bool m_workingMeshFueInstanciadoPorEsteObjeto;

		private int m_maxBoneWeightsPorVertex;

		protected Mesh m_originalMesh;

		[SerializeField]
		protected Mesh m_workingMesh;

		[Obsolete("Usar m_normalesOriginales", true)]
		protected NativeArray<float3> m_NormalesOriginalesNative;

		private ISkeletonGeneral m_ISkeleton;

		private IMeshSkeleton m_IMeshSkeleton;

		private IAllShapeKeys m_IAllShapeKeys;

		private IShapeKeys m_shapeKeys;

		protected NativeArray<Color> m_colors;

		protected NativeArray<BoneWeight8> m_boneWeights;

		protected NativeArray<int> m_triangles;

		protected NativeArray<float3> m_verticesOriginales;

		protected NativeArray<float3> m_normalesOriginales;

		protected NativeArray<float4> m_tangentesOriginales;

		protected NativeArray<float> m_NormalesOriginalesMagnitud;

		protected NativeArray<float4x4> m_bindPoses;

		protected NativeArray<BoneWeight1> m_AllBoneWeights;

		protected NativeArray<byte> m_BonesPerVertex;

		protected NativeParallelMultiHashMap<int, BoneWeight1> m_AllBoneWeightsPerVertIndex;

		protected NativeParallelMultiHashMap<int, ShapeVertexData> m_AllShapeDataPerVertIndex;

		protected NativeArray<float2> m_uvs;

		protected Renderer m_Renderer;

		private bool m_binding;

		private JobHandle ShapeKeysBindingHandle;

		private JobHandle CurrentVerticesReaders;

		public int binePosesCount => m_bindPoses.Length;

		public int boneWeightsCount => m_boneWeights.Length;

		public int trianglesCount => m_triangles.Length;

		public int coloresCount => m_colors.Length;

		public int verticesOriginalesCount => m_verticesOriginales.Length;

		public int normalesOriginalesCount => m_normalesOriginales.Length;

		public int tangentsOriginalesCount => m_tangentesOriginales.Length;

		public NativeArray<BoneWeight8>.ReadOnly boneWeights
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_boneWeights.AsReadOnly();
			}
		}

		public NativeArray<int>.ReadOnly triangles
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_triangles.AsReadOnly();
			}
		}

		public NativeArray<float2>.ReadOnly uvs
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_uvs.AsReadOnly();
			}
		}

		public NativeArray<float4x4>.ReadOnly binePoses
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_bindPoses.AsReadOnly();
			}
		}

		public NativeArray<float3>.ReadOnly verticesOriginales
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_verticesOriginales.AsReadOnly();
			}
		}

		public NativeArray<float3>.ReadOnly normalesOriginales
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_normalesOriginales.AsReadOnly();
			}
		}

		public NativeArray<float4>.ReadOnly tangentesOriginales
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_tangentesOriginales.AsReadOnly();
			}
		}

		public NativeArray<float>.ReadOnly normalesMagnitudesOriginales
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_NormalesOriginalesMagnitud.AsReadOnly();
			}
		}

		public NativeArray<Color>.ReadOnly colores
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_colors.AsReadOnly();
			}
		}

		public NativeArray<BoneWeight1>.ReadOnly allBoneWeights
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_AllBoneWeights.AsReadOnly();
			}
		}

		public NativeArray<byte>.ReadOnly bonesPerVertex
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_BonesPerVertex.AsReadOnly();
			}
		}

		public NativeParallelMultiHashMap<int, BoneWeight1> allBoneWeightsPerVertIndex
		{
			get
			{
				if (!m_initiated)
				{
					throw new InvalidOperationException();
				}
				return m_AllBoneWeightsPerVertIndex;
			}
		}

		public NativeParallelMultiHashMap<int, ShapeVertexData> allShapeDataPerVertIndex
		{
			get
			{
				if (!m_initiated || m_shapeKeys == null)
				{
					throw new InvalidOperationException();
				}
				return m_AllShapeDataPerVertIndex;
			}
		}

		public bool isVisible
		{
			get
			{
				if (!m_initiated)
				{
					return false;
				}
				return IsVisible();
			}
		}

		public bool isInitiated => m_initiated;

		public Transform meshTransform => m_meshTransform;

		public ISkeletonGeneral skeleton => m_ISkeleton;

		public IMeshSkeleton meshSkeleton => m_IMeshSkeleton;

		public IAllShapeKeys allShapeKeys => m_IAllShapeKeys;

		public int maxBoneWeightsPorVertex => m_maxBoneWeightsPorVertex;

		public Mesh workingMesh => m_workingMesh;

		public Mesh originalMesh => m_originalMesh;

		public bool isShapeKeysBinded => m_shapeKeys != null;

		public bool isShapeKeysBinding => m_binding;

		public int shapeCount => m_shapeKeys.shapeOriginalCount;

		public event Action<IWorkingMesh> initiating;

		protected abstract bool IsVisible();

		protected abstract Mesh ObtenerMeshOriginal();

		protected abstract Transform ObtenerMeshTransform();

		protected abstract ISkeletonGeneral ObtenerSkeleton();

		protected abstract IMeshSkeleton ObtenerMeshSkeleton();

		protected abstract IAllShapeKeys ObtenerOpcionalAllShapeKeys();

		public void Initiate()
		{
			if (!m_initiated)
			{
				this.initiating?.Invoke(this);
				this.initiating = null;
				PreInitiating();
				m_meshTransform = ObtenerMeshTransform();
				m_originalMesh = ObtenerMeshOriginal();
				m_ISkeleton = ObtenerSkeleton();
				m_IMeshSkeleton = ObtenerMeshSkeleton();
				m_IAllShapeKeys = ObtenerOpcionalAllShapeKeys();
				if (m_originalMesh == null)
				{
					throw new ArgumentNullException("m_originalMesh", "m_originalMesh null reference.");
				}
				if (m_meshTransform == null)
				{
					throw new ArgumentNullException("m_meshTransform", "m_meshTransform null reference.");
				}
				if (m_IMeshSkeleton == null)
				{
					throw new ArgumentNullException("m_IMeshSkeleton", "m_IMeshSkeleton null reference.");
				}
				if (m_ISkeleton == null)
				{
					throw new ArgumentNullException("m_ISkeleton", "m_ISkeleton null reference.");
				}
				if (!m_ISkeleton.isInitiated)
				{
					m_ISkeleton.Initiate();
				}
				if (!m_IMeshSkeleton.isInitiated)
				{
					m_IMeshSkeleton.Initiate();
				}
				if (m_IAllShapeKeys != null && !m_IAllShapeKeys.isInitiated)
				{
					((IAllShapeKeysInitialize)m_IAllShapeKeys).Init();
				}
				if (!m_ISkeleton.isInitiated)
				{
					throw new InvalidOperationException();
				}
				if (!m_IMeshSkeleton.isInitiated)
				{
					throw new InvalidOperationException();
				}
				if (m_IAllShapeKeys != null && !m_IAllShapeKeys.isInitiated)
				{
					throw new InvalidOperationException();
				}
				if (m_workingMesh == null)
				{
					m_workingMesh = UnityEngine.Object.Instantiate(m_originalMesh);
					m_workingMeshFueInstanciadoPorEsteObjeto = true;
				}
				else
				{
					_ = Application.isEditor;
					m_workingMeshFueInstanciadoPorEsteObjeto = false;
				}
				m_workingMesh.MarkDynamic();
				Initiating();
				Init();
				OnInit();
				m_initiated = true;
				Initiated();
			}
		}

		protected abstract void PreInitiating();

		protected abstract void Initiating();

		protected abstract void OnInit();

		protected abstract void Initiated();

		public void RegisterCurrentVerticesReader(JobHandle Reader)
		{
			CurrentVerticesReaders = CurrentVerticesReaders.Equals(default(JobHandle))
				? Reader
				: JobHandle.CombineDependencies(CurrentVerticesReaders, Reader);
		}

		protected void CompleteCurrentVerticesReaders()
		{
			CurrentVerticesReaders.Complete();
		}

		protected virtual void OnDestroy()
		{
			CompleteCurrentVerticesReaders();
			ShapeKeysBindingHandle.Complete();
			if (m_workingMeshFueInstanciadoPorEsteObjeto)
			{
				UnityEngine.Object.Destroy(m_workingMesh);
			}
			m_workingMesh = null;
			if (m_initiated)
			{
				m_colors.Dispose();
				m_boneWeights.Dispose();
				m_triangles.Dispose();
				m_verticesOriginales.Dispose();
				m_normalesOriginales.Dispose();
				m_tangentesOriginales.Dispose();
				m_NormalesOriginalesMagnitud.Dispose();
				m_bindPoses.Dispose();
				m_AllBoneWeights.Dispose();
				m_BonesPerVertex.Dispose();
				m_AllBoneWeightsPerVertIndex.Dispose();
				if (m_AllShapeDataPerVertIndex.IsCreated)
				{
					m_AllShapeDataPerVertIndex.Dispose();
				}
				m_uvs.Dispose();
			}
		}

		protected virtual void Init()
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			m_verticesOriginales = new NativeArray<float3>(m_originalMesh.vertexCount, Allocator.Persistent);
			m_normalesOriginales = new NativeArray<float3>(m_originalMesh.vertexCount, Allocator.Persistent);
			m_tangentesOriginales = new NativeArray<float4>(m_originalMesh.vertexCount, Allocator.Persistent);
			m_uvs = new NativeArray<Vector2>(m_originalMesh.uv, Allocator.Persistent).Reinterpret<float2>();
			using (Mesh.MeshDataArray meshDataArray = Mesh.AcquireReadOnlyMeshData(m_originalMesh))
			{
				Mesh.MeshData meshData = meshDataArray[0];
				NativeArray<Vector3> outVertices = m_verticesOriginales.Reinterpret<Vector3>();
				NativeArray<Vector3> outNormals = m_normalesOriginales.Reinterpret<Vector3>();
				NativeArray<Vector4> outTangents = m_tangentesOriginales.Reinterpret<Vector4>();
				try
				{
					meshData.GetVertices(outVertices);
					meshData.GetNormals(outNormals);
					meshData.GetTangents(outTangents);
				}
				catch (Exception)
				{
					Debug.LogError("Error Ahead In " + base.name, this);
					throw;
				}
			}
			Color[] colors = m_originalMesh.colors;
			if (colors.Length == 0)
			{
				Color black = Color.black;
				m_colors = new NativeArray<Color>(m_originalMesh.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				for (int i = 0; i < m_colors.Length; i++)
				{
					m_colors[i] = black;
				}
			}
			else
			{
				if (colors.Length != m_originalMesh.vertexCount)
				{
					throw new InvalidOperationException();
				}
				m_colors = new NativeArray<Color>(colors, Allocator.Persistent);
			}
			m_bindPoses = new NativeArray<Matrix4x4>(m_originalMesh.bindposes, Allocator.Persistent).Reinterpret<float4x4>();
			m_triangles = new NativeArray<int>(m_originalMesh.triangles, Allocator.Persistent);
			m_NormalesOriginalesMagnitud = new NativeArray<float>(m_normalesOriginales.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			IJobParallelForExtensions.Schedule(new JobObtenerNormalesMagnitud
			{
				magnitudesModGlobal = 1f,
				direcciones = m_normalesOriginales,
				magnitudes = m_NormalesOriginalesMagnitud
			}, m_normalesOriginales.Length, m_normalesOriginales.Length.BatchCountSYNC()).Complete();
			m_AllBoneWeights = new NativeArray<BoneWeight1>(m_originalMesh.GetAllBoneWeights(), Allocator.Persistent);
			m_BonesPerVertex = new NativeArray<byte>(m_originalMesh.GetBonesPerVertex(), Allocator.Persistent);
			m_boneWeights = new NativeArray<BoneWeight8>(m_BonesPerVertex.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_AllBoneWeightsPerVertIndex = new NativeParallelMultiHashMap<int, BoneWeight1>(m_AllBoneWeights.Length, Allocator.Persistent);
			int num = 0;
			for (int j = 0; j < m_BonesPerVertex.Length; j++)
			{
				byte b = m_BonesPerVertex[j];
				m_maxBoneWeightsPorVertex = Mathf.Max(b, m_maxBoneWeightsPorVertex);
				BoneWeight8 value = default(BoneWeight8);
				for (int k = 0; k < b; k++)
				{
					BoneWeight1 boneWeight = m_AllBoneWeights[num];
					m_AllBoneWeightsPerVertIndex.Add(j, boneWeight);
					switch (k)
					{
					case 0:
						value.boneWeight0 = boneWeight;
						break;
					case 1:
						value.boneWeight1 = boneWeight;
						break;
					case 2:
						value.boneWeight2 = boneWeight;
						break;
					case 3:
						value.boneWeight3 = boneWeight;
						break;
					case 4:
						value.boneWeight4 = boneWeight;
						break;
					case 5:
						value.boneWeight5 = boneWeight;
						break;
					case 6:
						value.boneWeight6 = boneWeight;
						break;
					case 7:
						value.boneWeight7 = boneWeight;
						break;
					default:
						throw new ArgumentOutOfRangeException(k.ToString());
					}
					num++;
				}
				m_boneWeights[j] = value;
			}
		}

		public IEnumerator BindShapeKeys(IShapeKeys shapeKeys)
		{
			if (!m_initiated)
			{
				throw new InvalidOperationException();
			}
			if (m_binding)
			{
				throw new InvalidOperationException();
			}
			if (m_shapeKeys == shapeKeys)
			{
				yield break;
			}
			if (isShapeKeysBinded)
			{
				throw new InvalidOperationException();
			}
			m_binding = true;
			m_AllShapeDataPerVertIndex = new NativeParallelMultiHashMap<int, ShapeVertexData>(2, Allocator.Persistent);
			Vector3[] deltaVertexTemp = new Vector3[verticesOriginalesCount];
			Vector3[] deltaNormalsTemp = new Vector3[verticesOriginalesCount];
			Vector3[] deltaTangentsTemp = new Vector3[verticesOriginalesCount];
			for (int shapeIndex = 0; shapeIndex < shapeKeys.shapeOriginalCount; shapeIndex++)
			{
				originalMesh.GetBlendShapeFrameVertices(shapeIndex, 0, deltaVertexTemp, deltaNormalsTemp, deltaTangentsTemp);
				NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(verticesOriginalesCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<Vector3> nativeArray2 = new NativeArray<Vector3>(verticesOriginalesCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<Vector3> nativeArray3 = new NativeArray<Vector3>(verticesOriginalesCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeReference<int> shapeIndex2 = new NativeReference<int>(Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				nativeArray.CopyFrom(deltaVertexTemp);
				nativeArray2.CopyFrom(deltaNormalsTemp);
				nativeArray3.CopyFrom(deltaTangentsTemp);
				shapeIndex2.Value = shapeIndex;
				PopulateShapeVertexInfoJob jobData = default(PopulateShapeVertexInfoJob);
				NativeReference<int> nativeReference = (jobData.vertexCount = new NativeReference<int>(verticesOriginalesCount, Allocator.TempJob));
				jobData.shapeIndex = shapeIndex2;
				jobData.deltaVertices = nativeArray.Reinterpret<float3>();
				jobData.deltaNormals = nativeArray2.Reinterpret<float3>();
				jobData.deltaTangents = nativeArray3.Reinterpret<float3>();
				jobData.pointsShapeNormals = m_AllShapeDataPerVertIndex;
				JobHandle jobHandle = jobData.Schedule(ShapeKeysBindingHandle);
				ShapeKeysBindingHandle = jobHandle;
				nativeReference.Dispose(jobHandle);
				nativeArray.Dispose(jobHandle);
				nativeArray2.Dispose(jobHandle);
				nativeArray3.Dispose(jobHandle);
				shapeIndex2.Dispose(jobHandle);
				if (shapeIndex % 30 == 0 || shapeIndex == shapeKeys.shapeOriginalCount - 1)
				{
					yield return null;
				}
			}
			ShapeKeysBindingHandle.Complete();
			m_shapeKeys = shapeKeys;
			m_binding = false;
		}
	}
}
