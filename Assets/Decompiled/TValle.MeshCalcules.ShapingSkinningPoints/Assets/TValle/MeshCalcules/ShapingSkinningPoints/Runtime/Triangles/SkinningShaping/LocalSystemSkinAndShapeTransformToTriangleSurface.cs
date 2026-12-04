using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.MeshCalcules;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.Jobs;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping
{
	public class LocalSystemSkinAndShapeTransformToTriangleSurface : SystemaLocalConUsuarios<LocalSystemSkinAndShapeTransformToTriangleSurface, SkinAndShapeTransformToTriangleSurfaceUser>
	{
		[Serializable]
		internal class UsuarioPorDefecto
		{
			public Transform constrainted;

			public int triangleIndex;

			public Vector3 barycentricCoordinates;

			public Quaternion deltaRotation;

			public Vector3 deltaPosition;
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobChangeTransformWorld : IJobParallelForTransform
		{
			[ReadOnly]
			public NativeArray<float3>.ReadOnly posiciones;

			[ReadOnly]
			public NativeArray<quaternion>.ReadOnly rotaciones;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly scalas;

			public void Execute(int i, TransformAccess transform)
			{
				transform.position = posiciones[i];
				transform.rotation = rotaciones[i];
				transform.localScale = scalas[i];
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobChangeTransformWorldNoScale : IJobParallelForTransform
		{
			[ReadOnly]
			public NativeArray<float3>.ReadOnly posiciones;

			[ReadOnly]
			public NativeArray<quaternion>.ReadOnly rotaciones;

			public void Execute(int i, TransformAccess transform)
			{
				transform.position = posiciones[i];
				transform.rotation = rotaciones[i];
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct SkinShapePointJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeReference<float4x4> meshLocalToWorldMatrix;

			[ReadOnly]
			public NativeArray<int3> triangleVerticesIndexes;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, BoneWeight1> skinningDataVertex0;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, BoneWeight1> skinningDataVertex1;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, BoneWeight1> skinningDataVertex2;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, ShapeVertexData> shapingDataVertex0;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, ShapeVertexData> shapingDataVertex1;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, ShapeVertexData> shapingDataVertex2;

			[ReadOnly]
			public NativeArray<float3> barycentricsCoordinates;

			[ReadOnly]
			public NativeArray<quaternion> triangleDeltaRotations;

			[ReadOnly]
			public NativeArray<float3> triangleDeltaPositions;

			[ReadOnly]
			public NativeArray<float> shapesWeights;

			[ReadOnly]
			public NativeArray<float4x4> deformMatrices;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly meshVertices;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly meshNormals;

			[ReadOnly]
			public NativeArray<float4>.ReadOnly meshTangents;

			[WriteOnly]
			public NativeArray<float3> userWorldPosition;

			[WriteOnly]
			public NativeArray<quaternion> userWorldRotation;

			[WriteOnly]
			public NativeArray<float3> userWorldScale;

			public void Execute(int userIndex)
			{
				int3 @int = triangleVerticesIndexes[userIndex];
				int x = @int.x;
				int y = @int.y;
				int z = @int.z;
				SkinVertice(userIndex, x, skinningDataVertex0, shapingDataVertex0, out var skinnedShapedVertexWPosition, out var skinnedShapedVertexWNormal, out var skinnedShapedVertexWTangent, out var skinnedShapedVertexWScale);
				SkinVertice(userIndex, y, skinningDataVertex1, shapingDataVertex1, out var skinnedShapedVertexWPosition2, out var skinnedShapedVertexWNormal2, out var skinnedShapedVertexWTangent2, out var skinnedShapedVertexWScale2);
				SkinVertice(userIndex, z, skinningDataVertex2, shapingDataVertex2, out var skinnedShapedVertexWPosition3, out var skinnedShapedVertexWNormal3, out var skinnedShapedVertexWTangent3, out var skinnedShapedVertexWScale3);
				float3 @float = barycentricsCoordinates[userIndex];
				float3 translation = skinnedShapedVertexWPosition * @float.x + skinnedShapedVertexWPosition2 * @float.y + skinnedShapedVertexWPosition3 * @float.z;
				float3 x2 = skinnedShapedVertexWNormal * @float.x + skinnedShapedVertexWNormal2 * @float.y + skinnedShapedVertexWNormal3 * @float.z;
				float3 x3 = skinnedShapedVertexWTangent * @float.x + skinnedShapedVertexWTangent2 * @float.y + skinnedShapedVertexWTangent3 * @float.z;
				float3 float2 = skinnedShapedVertexWScale * @float.x + skinnedShapedVertexWScale2 * @float.y + skinnedShapedVertexWScale3 * @float.z;
				quaternion b = triangleDeltaRotations[userIndex];
				float3 b2 = triangleDeltaPositions[userIndex];
				quaternion quaternion = quaternion.LookRotationSafe(math.normalizesafe(x2), math.normalizesafe(x3));
				float3 value = math.transform(float4x4.TRS(translation, quaternion, float2), b2);
				userWorldPosition[userIndex] = value;
				userWorldRotation[userIndex] = math.mul(quaternion, b);
				userWorldScale[userIndex] = float2;
			}

			private void SkinVertice(int userIndex, int verticeIndex, NativeParallelMultiHashMap<int, BoneWeight1> skinningData, NativeParallelMultiHashMap<int, ShapeVertexData> shapingData, out float3 skinnedShapedVertexWPosition, out float3 skinnedShapedVertexWNormal, out float3 skinnedShapedVertexWTangent, out float3 skinnedShapedVertexWScale)
			{
				float3 b = meshVertices[verticeIndex];
				float3 x = meshNormals[verticeIndex];
				float3 xyz = meshTangents[verticeIndex].xyz;
				if (shapingData.TryGetFirstValue(userIndex, out var item, out var it))
				{
					do
					{
						float num = shapesWeights[item.shapeIndex];
						b += item.deltaVertice * num;
						x += item.deltaNormal * num;
						xyz += item.deltaTangent * num;
					}
					while (shapingData.TryGetNextValue(out item, ref it));
				}
				quaternion b2 = quaternion.LookRotationSafe(math.normalizesafe(x), math.normalizesafe(xyz));
				float4x4 float4x = meshLocalToWorldMatrix.Value;
				if (skinningData.TryGetFirstValue(userIndex, out var item2, out var it2))
				{
					float4x = default(float4x4);
					do
					{
						float4x += deformMatrices[item2.boneIndex] * item2.weight;
					}
					while (skinningData.TryGetNextValue(out item2, ref it2));
				}
				b = math.transform(float4x, b);
				b2 = math.mul(float4x.Rotacion(), b2);
				skinnedShapedVertexWPosition = b;
				skinnedShapedVertexWNormal = math.mul(b2, new float3(0f, 0f, 1f));
				skinnedShapedVertexWTangent = math.mul(b2, new float3(0f, 1f, 0f));
				skinnedShapedVertexWScale = float4x.Scale();
			}
		}

		public SkeletonContexto deformMatricesContext = SkeletonContext.afterPhyscisConstraints;

		private IWorkingMesh m_meshData;

		private IShapeKeys m_shapeKeys;

		public bool updateScale = true;

		private MeshData m_MeshData = new MeshData();

		private TransformsData m_TransformsData = new TransformsData();

		private UsersData m_UsersData = new UsersData();

		[SerializeField]
		private List<UsuarioPorDefecto> m_usuariosPorDefecto = new List<UsuarioPorDefecto>();

		private static ProfilerMarker UPDATE_TransformsData = new ProfilerMarker("LocalSystemSkinAndShapeTransformToTriangleSurface.OnUsersChangedTransformsData");

		private static ProfilerMarker UPDATE_UsersData = new ProfilerMarker("LocalSystemSkinAndShapeTransformToTriangleSurface.OnUsersChangedUsersData");

		public IWorkingMesh meshData => m_meshData;

		public IShapeKeys shapeKeys => m_shapeKeys;

		protected override IEnumerator Initiating()
		{
			m_meshData = GetComponentInParent<IWorkingMesh>();
			if (m_meshData == null)
			{
				Debug.LogError(GetType().Name + ": " + base.name + ", no va a poder funcionar, no existe " + typeof(IWorkingMesh).Name, this);
				throw new ArgumentNullException("m_meshData", "m_meshData null reference.");
			}
			if (!m_meshData.isInitiated)
			{
				m_meshData.Initiate();
			}
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			m_shapeKeys = GetComponentInParent<IShapeKeys>();
			if (m_shapeKeys == null)
			{
				throw new ArgumentNullException("m_shapeKeys", "m_shapeKeys null reference.");
			}
			if (!m_shapeKeys.isInitiated)
			{
				m_shapeKeys.Initiate();
			}
			if (!m_meshData.isShapeKeysBinded && !m_meshData.isShapeKeysBinding)
			{
				yield return m_meshData.BindShapeKeys(m_shapeKeys);
			}
		}

		protected override void Initiated()
		{
			m_MeshData.Init(this);
			for (int i = 0; i < m_usuariosPorDefecto.Count; i++)
			{
				UsuarioPorDefecto usuarioPorDefecto = m_usuariosPorDefecto[i];
				SkinAndShapeTransformToTriangleSurfaceUser skinAndShapeTransformToTriangleSurfaceUser = usuarioPorDefecto.constrainted.gameObject.AddComponent<SkinAndShapeTransformToTriangleSurfaceUser>();
				skinAndShapeTransformToTriangleSurfaceUser.barycentricsCoordinates = usuarioPorDefecto.barycentricCoordinates;
				skinAndShapeTransformToTriangleSurfaceUser.deltaPosition = usuarioPorDefecto.deltaPosition;
				skinAndShapeTransformToTriangleSurfaceUser.deltaRotation = usuarioPorDefecto.deltaRotation;
				skinAndShapeTransformToTriangleSurfaceUser.Init(this, usuarioPorDefecto.constrainted, usuarioPorDefecto.triangleIndex);
			}
		}

		public void SetTrasformsPorDefecto(SkinnedMeshRenderer skinnedMeshRenderer, IReadOnlyList<Transform> defaults, ref List<Transform> added)
		{
			if (Application.isPlaying)
			{
				throw new NotSupportedException("No se ha desarrollado el algoritmo para encontrar triangle mas cercano en runtime");
			}
			if (base.initiated)
			{
				throw new InvalidOperationException("Se tienen que añadir trasform por defecto antes del inicio del systema");
			}
			try
			{
				if (added == null)
				{
					added = new List<Transform>(defaults.Count);
				}
				if (added.Count > 0)
				{
					added.Clear();
				}
				HashSet<Transform> hashSet = new HashSet<Transform>();
				for (int i = 0; i < defaults.Count; i++)
				{
					Transform guia = defaults[i];
					if (m_usuariosPorDefecto.FirstOrDefault((UsuarioPorDefecto p) => p.constrainted == guia) != null || !hashSet.Add(guia))
					{
						Debug.LogWarning("Ya existe un Transform con el mismo nombre: " + guia.name, this);
					}
					else
					{
						added.Add(guia);
					}
				}
				Mesh sharedMesh = skinnedMeshRenderer.sharedMesh;
				NativeArray<int> indices = new NativeArray<int>(sharedMesh.triangles, Allocator.TempJob);
				NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(sharedMesh.vertexCount, Allocator.TempJob);
				NativeArray<Vector3> nativeArray2 = new NativeArray<Vector3>(sharedMesh.vertexCount, Allocator.TempJob);
				NativeArray<Vector4> nativeArray3 = new NativeArray<Vector4>(sharedMesh.vertexCount, Allocator.TempJob);
				NativeParallelMultiHashMap<int, int> trianglesIndexesDeVertexIndex = new NativeParallelMultiHashMap<int, int>(2, Allocator.TempJob);
				using (Mesh.MeshDataArray meshDataArray = Mesh.AcquireReadOnlyMeshData(sharedMesh))
				{
					Mesh.MeshData meshData = meshDataArray[0];
					meshData.GetVertices(nativeArray);
					meshData.GetNormals(nativeArray2);
					meshData.GetTangents(nativeArray3);
				}
				JobHandle dependsOn = new LoadTrianglesDeVerticeJob
				{
					meshIndices = indices.AsReadOnly(),
					trianglesIndexesDeVertexIndex = trianglesIndexesDeVertexIndex
				}.Schedule();
				NativeList<JobHandle> nativeList = new NativeList<JobHandle>(added.Count, Allocator.Temp);
				List<FindClosestTriangleBruteForceJob> list = new List<FindClosestTriangleBruteForceJob>(added.Count);
				for (int num = 0; num < added.Count; num++)
				{
					Transform transform = added[num];
					FindClosestVertexBruteForceJob jobData = new FindClosestVertexBruteForceJob
					{
						meshVertices = nativeArray.Reinterpret<float3>().AsReadOnly(),
						meshLocalToWorld = new NativeReference<float4x4>(Allocator.TempJob)
						{
							Value = skinnedMeshRenderer.transform.localToWorldMatrix
						},
						worldPointPosition = new NativeReference<float3>(Allocator.TempJob)
						{
							Value = transform.position
						},
						closestDistance = new NativeReference<float>(Allocator.TempJob),
						closestVertexIndex = new NativeReference<int>(Allocator.TempJob)
					};
					JobHandle dependsOn2 = jobData.Schedule(dependsOn);
					FindClosestTriangleBruteForceJob findClosestTriangleBruteForceJob = new FindClosestTriangleBruteForceJob
					{
						meshLocalToWorld = jobData.meshLocalToWorld,
						worldPointPosition = jobData.worldPointPosition,
						closestVertexIndex = jobData.closestVertexIndex,
						meshIndices = indices.AsReadOnly(),
						meshVertices = jobData.meshVertices,
						trianglesIndexesDeVertexIndex = trianglesIndexesDeVertexIndex,
						closestTriangleIndex = new NativeReference<int>(Allocator.TempJob),
						barycentricCoordinate = new NativeReference<float3>(Allocator.TempJob)
					};
					list.Add(findClosestTriangleBruteForceJob);
					JobHandle value = findClosestTriangleBruteForceJob.Schedule(dependsOn2);
					nativeList.Add(in value);
					jobData.meshLocalToWorld.Dispose(value);
					jobData.worldPointPosition.Dispose(value);
					jobData.closestDistance.Dispose(value);
					jobData.closestVertexIndex.Dispose(value);
				}
				JobHandle.CompleteAll(nativeList);
				nativeList.Dispose();
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					FindClosestTriangleBruteForceJob findClosestTriangleBruteForceJob2 = list[num2];
					Transform guia2 = added[num2];
					int value2 = findClosestTriangleBruteForceJob2.closestTriangleIndex.Value;
					float3 value3 = findClosestTriangleBruteForceJob2.barycentricCoordinate.Value;
					findClosestTriangleBruteForceJob2.closestTriangleIndex.Dispose();
					findClosestTriangleBruteForceJob2.barycentricCoordinate.Dispose();
					addUserData(skinnedMeshRenderer, guia2, value2, value3, indices, nativeArray, nativeArray2, nativeArray3, m_usuariosPorDefecto);
				}
				indices.Dispose();
				nativeArray.Dispose();
				nativeArray2.Dispose();
				nativeArray3.Dispose();
				trianglesIndexesDeVertexIndex.Dispose();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				added = null;
			}
		}

		private static void addUserData(SkinnedMeshRenderer skinnedMeshRenderer, Transform guia, int triangleIndex, float3 barycentricCoordinate, NativeArray<int> indices, NativeArray<Vector3> vertices, NativeArray<Vector3> normals, NativeArray<Vector4> tangents, List<UsuarioPorDefecto> usuarios)
		{
			int num = triangleIndex * 3;
			int index;
			int index2;
			int index3;
			try
			{
				index = indices[num];
				index2 = indices[num + 1];
				index3 = indices[num + 2];
			}
			catch (Exception exception)
			{
				Debug.LogError("Indice Fuera de Range: " + triangleIndex + ", en Skin: " + skinnedMeshRenderer.name, skinnedMeshRenderer);
				Debug.LogException(exception, guia);
				return;
			}
			Vector3 position = vertices[index];
			Vector3 position2 = vertices[index2];
			Vector3 position3 = vertices[index3];
			Vector3 direction = normals[index];
			Vector3 direction2 = normals[index2];
			Vector3 direction3 = normals[index3];
			Vector3 direction4 = tangents[index];
			Vector3 direction5 = tangents[index2];
			Vector3 direction6 = tangents[index3];
			Transform obj = skinnedMeshRenderer.transform;
			Vector3 vector = obj.TransformPoint(position);
			Vector3 vector2 = obj.TransformPoint(position2);
			Vector3 vector3 = obj.TransformPoint(position3);
			Vector3 vector4 = obj.TransformDirection(direction);
			Vector3 vector5 = obj.TransformDirection(direction2);
			Vector3 vector6 = obj.TransformDirection(direction3);
			Vector3 vector7 = obj.TransformDirection(direction4);
			Vector3 vector8 = obj.TransformDirection(direction5);
			Vector3 vector9 = obj.TransformDirection(direction6);
			Vector3 vector10 = vector * barycentricCoordinate.x + vector2 * barycentricCoordinate.y + vector3 * barycentricCoordinate.z;
			Vector3 forward = vector4 * barycentricCoordinate.x + vector5 * barycentricCoordinate.y + vector6 * barycentricCoordinate.z;
			Vector3 upwards = vector7 * barycentricCoordinate.x + vector8 * barycentricCoordinate.y + vector9 * barycentricCoordinate.z;
			Quaternion rotation = Quaternion.LookRotation(forward, upwards);
			Vector3 vector11 = skinnedMeshRenderer.transform.InverseTransformPoint(guia.position);
			Quaternion quaternion = Quaternion.Inverse(skinnedMeshRenderer.transform.rotation) * guia.rotation;
			Vector3 deltaPosition = vector11 - vector10;
			Quaternion deltaRotation = Quaternion.Inverse(rotation) * quaternion;
			usuarios.Add(new UsuarioPorDefecto
			{
				barycentricCoordinates = barycentricCoordinate,
				constrainted = guia,
				deltaPosition = deltaPosition,
				deltaRotation = deltaRotation,
				triangleIndex = triangleIndex
			});
		}

		public void UpdateUserTransforms(SkinAndShapeTransformToTriangleSurfaceUser usuario, Transform constraint)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint);
		}

		public void UpdateUserInitialData(SkinAndShapeTransformToTriangleSurfaceUser usuario, int triangleIndex)
		{
			m_UsersData.SetInitialData(ObtenerIndexDeUsuario(usuario), triangleIndex);
		}

		public void UpdateUserData(SkinAndShapeTransformToTriangleSurfaceUser usuario, float3 barycentricCoordinates, quaternion deltaRotation, float3 deltaPosition)
		{
			m_UsersData.SetConfigData(ObtenerIndexDeUsuario(usuario), barycentricCoordinates, deltaRotation, deltaPosition);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (wasInitiated)
			{
				m_MeshData.Dispose();
				m_TransformsData.Dispose();
				m_UsersData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_UsersData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount, newUsersIndexes, newUsersIndexesCount);
		}

		protected override JobHandle OnScheduling(JobHandle dependsOn)
		{
			return dependsOn;
		}

		protected override JobHandle OnSchedulingFirstTimeUsers(NativeArray<int>.ReadOnly firstTimeUsersIndexes, JobHandle dependsOn)
		{
			return m_UsersData.PrepareNewUsers(this, firstTimeUsersIndexes, dependsOn);
		}

		protected override JobHandle OnSchedule(int arrayLength, int innerloopBatchCount, JobHandle dependsOn)
		{
			dependsOn = m_MeshData.UpdateData(this, dependsOn);
			dependsOn = IJobParallelForExtensions.Schedule(new SkinShapePointJob
			{
				meshLocalToWorldMatrix = m_MeshData.localToWorldMatrix,
				triangleVerticesIndexes = m_UsersData.vertexIndices,
				skinningDataVertex0 = m_UsersData.skinningDataVertex0,
				skinningDataVertex1 = m_UsersData.skinningDataVertex1,
				skinningDataVertex2 = m_UsersData.skinningDataVertex2,
				shapingDataVertex0 = m_UsersData.shapingDataVertex0,
				shapingDataVertex1 = m_UsersData.shapingDataVertex1,
				shapingDataVertex2 = m_UsersData.shapingDataVertex2,
				barycentricsCoordinates = m_UsersData.barycentricsCoordinates,
				triangleDeltaRotations = m_UsersData.triangleDeltaRotations,
				triangleDeltaPositions = m_UsersData.triangleDeltaPositions,
				shapesWeights = m_MeshData.shapeWeights,
				deformMatrices = m_MeshData.deformMatrices,
				meshVertices = m_meshData.verticesOriginales,
				meshNormals = m_meshData.normalesOriginales,
				meshTangents = m_meshData.tangentesOriginales,
				userWorldPosition = m_UsersData.worldPosition,
				userWorldRotation = m_UsersData.worldRotation,
				userWorldScale = m_UsersData.worldScale
			}, arrayLength, innerloopBatchCount, dependsOn);
			dependsOn = ((!updateScale) ? new JobChangeTransformWorldNoScale
			{
				posiciones = m_UsersData.worldPosition.AsReadOnly(),
				rotaciones = m_UsersData.worldRotation.AsReadOnly()
			}.Schedule(m_TransformsData.constraintsAccess, dependsOn) : new JobChangeTransformWorld
			{
				posiciones = m_UsersData.worldPosition.AsReadOnly(),
				rotaciones = m_UsersData.worldRotation.AsReadOnly(),
				scalas = m_UsersData.worldScale.AsReadOnly()
			}.Schedule(m_TransformsData.constraintsAccess, dependsOn));
			return dependsOn;
		}

		protected override void OnScheduled(JobHandle dependsOn)
		{
		}

		protected override void OnCompleting()
		{
		}

		protected override void OnCompleted()
		{
		}

		protected override void FastInitiating()
		{
			throw new NotSupportedException();
		}
	}
}
