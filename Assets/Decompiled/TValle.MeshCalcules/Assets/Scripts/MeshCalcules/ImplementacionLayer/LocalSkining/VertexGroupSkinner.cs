using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.MeshCalcules.AbstractLayer.Jobs;
using Assets.MeshCalcules.AbstractLayer.LocalSkining.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining;
using Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining.Jobs.Matrices.General;
using Assets.TValle.MeshCalcules.Runtime.AbstractLayer.LocalSkining.Jobs.Matrices.General;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.LocalSkining
{
	public class VertexGroupSkinner : MonoBehaviour, IVertexGroupSkinner
	{
		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobLoadLocalPosesUsesJobNativeArrayCopyToCombined : IJob
		{
			public JobLoadLocalPosesUses jobLoadLocalPosesUses;

			public JobNativeArrayCopyTo<float4x4> jobCopyCurrentToLastModdedLocalPoses;

			public void Execute()
			{
				jobLoadLocalPosesUses.Execute();
				jobCopyCurrentToLastModdedLocalPoses.Execute();
			}
		}

		public class TransformsData : IDisposable
		{
			private TransformAccessArray m_transforms;

			public JobLocalSkinningUpdateTransformData.Data parent;

			public JobLocalSkinningUpdateTransformData.Data semiParent;

			public JobLocalSkinningUpdateTransformData.Data VG;

			public JobLocalSkinningUpdateTransformData.Data VGParent;

			public NativeArray<int> transformIndexToResultIndex;

			public NativeArray<JobLocalSkinningUpdateTransformData.Tipo> transformIndexToTipo;

			public JobHandle Update(JobHandle dependsOn = default(JobHandle))
			{
				return new JobLocalSkinningUpdateTransformData
				{
					transformIndexToResultIndex = transformIndexToResultIndex,
					transformIndexToTipo = transformIndexToTipo,
					parent = parent,
					semiParent = semiParent,
					VG = VG,
					VGParent = VGParent
				}.ScheduleReadOnly(m_transforms, m_transforms.length.BatchCountAllProcessors(), dependsOn);
			}

			public void Init(IWorkingMeshSemiWritable m_IWorkingMesh, int parentBoneIndex, int[] semiParentBoneIndex, Transform[] localBones, NativeArray<int> toUseLocalBonesIndexes)
			{
				NativeList<int> nativeList = new NativeList<int>(Allocator.Temp);
				NativeList<JobLocalSkinningUpdateTransformData.Tipo> nativeList2 = new NativeList<JobLocalSkinningUpdateTransformData.Tipo>(Allocator.Temp);
				m_transforms = new TransformAccessArray(3);
				Transform transform = m_IWorkingMesh.meshSkeleton.bones[parentBoneIndex];
				m_transforms.Add(transform);
				nativeList.Add(0);
				nativeList2.Add(JobLocalSkinningUpdateTransformData.Tipo.parent);
				parent.Init(1);
				for (int i = 0; i < semiParentBoneIndex.Length; i++)
				{
					int index = semiParentBoneIndex[i];
					Transform transform2 = m_IWorkingMesh.meshSkeleton.bones[index];
					m_transforms.Add(transform2);
					nativeList.Add(in i);
					nativeList2.Add(JobLocalSkinningUpdateTransformData.Tipo.semi_parent);
				}
				semiParent.Init(semiParentBoneIndex.Length);
				for (int j = 0; j < toUseLocalBonesIndexes.Length; j++)
				{
					Transform transform3 = localBones[toUseLocalBonesIndexes[j]];
					m_transforms.Add(transform3);
					nativeList.Add(in j);
					nativeList2.Add(JobLocalSkinningUpdateTransformData.Tipo.VG);
				}
				VG.Init(toUseLocalBonesIndexes.Length);
				for (int k = 0; k < toUseLocalBonesIndexes.Length; k++)
				{
					Transform transform4 = localBones[toUseLocalBonesIndexes[k]];
					m_transforms.Add(transform4.parent);
					nativeList.Add(in k);
					nativeList2.Add(JobLocalSkinningUpdateTransformData.Tipo.VG_parent);
				}
				VGParent.Init(toUseLocalBonesIndexes.Length);
				transformIndexToResultIndex = nativeList.ToArray(Allocator.Persistent);
				transformIndexToTipo = nativeList2.ToArray(Allocator.Persistent);
			}

			public void Dispose()
			{
				m_transforms.Dispose();
				parent.Dispose();
				semiParent.Dispose();
				VG.Dispose();
				VGParent.Dispose();
				transformIndexToResultIndex.Dispose();
				transformIndexToTipo.Dispose();
			}
		}

		public class PosesDeUserBones : IDisposable
		{
			[Obsolete("", true)]
			private TransformAccessArray m_VGBonesAccess;

			[Obsolete("", true)]
			private TransformAccessArray m_VGBonesParentsAccess;

			public NativeArray<float4x4> initialSemiLocalPoses;

			public NativeArray<float4x4> initialSemiLocalPosesDeBoneParents;

			[Obsolete("", true)]
			public NativeArray<float3> currentUserPosition;

			[Obsolete("", true)]
			public NativeArray<quaternion> currentUserRotation;

			[Obsolete("", true)]
			public NativeArray<float4x4> currentUserLocalToWorldMatrix;

			[Obsolete("", true)]
			public NativeArray<float3> currentUserParentsPosition;

			[Obsolete("", true)]
			public NativeArray<quaternion> currentUserParentsRotation;

			[Obsolete("", true)]
			public NativeArray<float4x4> currentUserParentsLocalToWorldMatrix;

			public NativeArray<float4x4> currentSemiLocalPoses;

			public NativeArray<float4x4> modedCurrentSemiLocalPoses;

			public NativeArray<float4x4> moddedCurrentLocalPoses;

			public NativeArray<float4x4> LastModdedLocalPoses;

			public NativeArray<float4x4> updatedUsingMatrices;

			[Obsolete("", true)]
			public JobHandle UpdateUsersTransformData(JobHandle dependsOn = default(JobHandle))
			{
				JobHandle job = new JobLoadTransformData
				{
					currentPosiciones = currentUserPosition,
					currentRotaciones = currentUserRotation,
					currentLocalToWorldMatrices = currentUserLocalToWorldMatrix
				}.Schedule(m_VGBonesAccess, dependsOn);
				JobHandle job2 = new JobLoadTransformData
				{
					currentPosiciones = currentUserParentsPosition,
					currentRotaciones = currentUserParentsRotation,
					currentLocalToWorldMatrices = currentUserParentsLocalToWorldMatrix
				}.Schedule(m_VGBonesParentsAccess, dependsOn);
				dependsOn = JobHandle.CombineDependencies(job, job2);
				return dependsOn;
			}

			public void Init(IWorkingMeshSemiWritable m_IWorkingMesh, int[] m_boneGroupIndexToBoneMeshIndex, int[] m_userBonesIndexes, PosesDeParentYNonUserBones posesDePArent, PosesDeSemiParent semiParentPoses, Transform[] m_localBones, NativeArray<int> toUseLocalBonesIndexes)
			{
				NativeArray<float4x4> nativeArray = new NativeArray<float4x4>(m_userBonesIndexes.Length, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
				initialSemiLocalPoses = new NativeArray<float4x4>(m_userBonesIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				moddedCurrentLocalPoses = new NativeArray<float4x4>(m_userBonesIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				LastModdedLocalPoses = new NativeArray<float4x4>(m_userBonesIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				initialSemiLocalPosesDeBoneParents = new NativeArray<float4x4>(m_userBonesIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				for (int i = 0; i < m_userBonesIndexes.Length; i++)
				{
					int index = ((semiParentPoses.semiPadreIndexes.Length > i) ? semiParentPoses.semiPadreIndexes[i] : semiParentPoses.semiPadreIndexes[0]);
					nativeArray[i] = PoseHandler.ProducirLocalBindPose(m_IWorkingMesh.binePoses[m_userBonesIndexes[i]], m_IWorkingMesh.binePoses[index]);
				}
				for (int j = 0; j < m_userBonesIndexes.Length; j++)
				{
					initialSemiLocalPoses[j] = math.inverse(nativeArray[j]);
				}
				for (int k = 0; k < m_userBonesIndexes.Length; k++)
				{
					int index2 = ((semiParentPoses.semiPadreIndexes.Length > k) ? semiParentPoses.semiPadreIndexes[k] : semiParentPoses.semiPadreIndexes[0]);
					int index3 = m_userBonesIndexes[k];
					Transform transform = m_IWorkingMesh.meshSkeleton.bones[index3];
					int index4 = m_IWorkingMesh.meshSkeleton.IndexDeBone(transform.parent);
					float4x4 m = PoseHandler.ProducirLocalBindPose(m_IWorkingMesh.binePoses[index4], m_IWorkingMesh.binePoses[index2]);
					initialSemiLocalPosesDeBoneParents[k] = math.inverse(m);
				}
				updatedUsingMatrices = new NativeArray<float4x4>(m_boneGroupIndexToBoneMeshIndex.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				currentSemiLocalPoses = new NativeArray<float4x4>(m_userBonesIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				modedCurrentSemiLocalPoses = new NativeArray<float4x4>(m_userBonesIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			}

			public void Dispose()
			{
				LastModdedLocalPoses.Dispose();
				moddedCurrentLocalPoses.Dispose();
				initialSemiLocalPoses.Dispose();
				updatedUsingMatrices.Dispose();
				currentSemiLocalPoses.Dispose();
				modedCurrentSemiLocalPoses.Dispose();
				initialSemiLocalPosesDeBoneParents.Dispose();
			}
		}

		public class PosesDeSemiParent : IDisposable
		{
			[Obsolete("", true)]
			private TransformAccessArray m_semiParentsAccess;

			public NativeArray<int> semiPadreIndexes;

			public NativeArray<float4x4> bindPoses;

			public NativeArray<float4x4> initialLocalPoseNative;

			[Obsolete("", true)]
			public NativeArray<float3> currentSemiParentsPosition;

			[Obsolete("", true)]
			public NativeArray<quaternion> currentSemiParentsRotation;

			[Obsolete("", true)]
			public NativeArray<float4x4> currentSemiParentsLocalToWorldMatrix;

			public NativeArray<float4x4> currentLocalPoses;

			public NativeArray<float4x4> modedCurrentLocalPoses;

			[Obsolete]
			public float4x4 initialLocalPose
			{
				get
				{
					return initialLocalPoseNative[0];
				}
				private set
				{
					initialLocalPoseNative[0] = value;
				}
			}

			public void Init(IWorkingMeshSemiWritable m_IWorkingMesh, float4x4 parentBindPose, int[] m_semiParentsIndexes)
			{
				currentLocalPoses = new NativeArray<float4x4>(m_semiParentsIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				modedCurrentLocalPoses = new NativeArray<float4x4>(m_semiParentsIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				initialLocalPoseNative = new NativeArray<float4x4>(m_semiParentsIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				semiPadreIndexes = new NativeArray<int>(m_semiParentsIndexes, Allocator.Persistent);
				bindPoses = new NativeArray<float4x4>(m_semiParentsIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				for (int i = 0; i < semiPadreIndexes.Length; i++)
				{
					int index = semiPadreIndexes[i];
					_ = m_IWorkingMesh.meshSkeleton.bones[index];
					bindPoses[i] = PoseHandler.ProducirLocalBindPose(m_IWorkingMesh.binePoses[index], parentBindPose);
					initialLocalPoseNative[i] = math.inverse(bindPoses[i]);
				}
			}

			[Obsolete("", true)]
			public JobHandle UpdateSemiParentsTransformData(JobHandle dependsOn = default(JobHandle))
			{
				return new JobLoadTransformData
				{
					currentPosiciones = currentSemiParentsPosition,
					currentRotaciones = currentSemiParentsRotation,
					currentLocalToWorldMatrices = currentSemiParentsLocalToWorldMatrix
				}.Schedule(m_semiParentsAccess, dependsOn);
			}

			public void Dispose()
			{
				initialLocalPoseNative.Dispose();
				currentLocalPoses.Dispose();
				modedCurrentLocalPoses.Dispose();
				bindPoses.Dispose();
				semiPadreIndexes.Dispose();
			}
		}

		public class PosesDeParentYNonUserBones : IDisposable
		{
			[Obsolete("", true)]
			private TransformAccessArray m_parentAccess;

			public int padreIndex;

			public float4x4 parentBindPose;

			public float4x4 parentLocalPose;

			[Obsolete("", true)]
			public NativeArray<float3> currentParentPosition;

			[Obsolete("", true)]
			public NativeArray<quaternion> currentParentRotation;

			[Obsolete("", true)]
			public NativeArray<float4x4> currentParentLocalToWorldMatrix;

			public NativeArray<bool> localBindPosesParentsUses;

			public NativeArray<float4x4> localBindPoses;

			public NativeArray<float4x4> localBindPosesDeParents;

			public NativeArray<float4x4> updatedMatrices;

			public void Init(IWorkingMeshSemiWritable m_IWorkingMesh, int m_padreIndex, int[] m_boneGroupIndexToBoneMeshIndex)
			{
				padreIndex = m_padreIndex;
				parentBindPose = m_IWorkingMesh.binePoses[m_padreIndex];
				parentLocalPose = math.inverse(parentBindPose);
				localBindPoses = new NativeArray<float4x4>(m_boneGroupIndexToBoneMeshIndex.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				localBindPosesDeParents = new NativeArray<float4x4>(m_boneGroupIndexToBoneMeshIndex.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				localBindPosesParentsUses = new NativeArray<bool>(m_boneGroupIndexToBoneMeshIndex.Length, Allocator.Persistent);
				for (int i = 0; i < m_boneGroupIndexToBoneMeshIndex.Length; i++)
				{
					int index = m_boneGroupIndexToBoneMeshIndex[i];
					localBindPoses[i] = PoseHandler.ProducirLocalBindPose(m_IWorkingMesh.binePoses[index], parentBindPose);
					Transform transform = m_IWorkingMesh.meshSkeleton.bones[index];
					int index2 = m_IWorkingMesh.meshSkeleton.IndexDeBone(transform.parent);
					try
					{
						localBindPosesDeParents[i] = PoseHandler.ProducirLocalBindPose(m_IWorkingMesh.binePoses[index2], parentBindPose);
					}
					catch (Exception)
					{
						Debug.LogError("Por ahora los mesh de ropa o skins, son solo compatibles con la misma armature del body mesh");
						throw;
					}
				}
				updatedMatrices = new NativeArray<float4x4>(m_boneGroupIndexToBoneMeshIndex.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			}

			[Obsolete]
			public JobHandle UpdateParentTransformData(JobHandle dependsOn = default(JobHandle))
			{
				return new JobLoadTransformData
				{
					currentPosiciones = currentParentPosition,
					currentRotaciones = currentParentRotation,
					currentLocalToWorldMatrices = currentParentLocalToWorldMatrix
				}.Schedule(m_parentAccess, dependsOn);
			}

			public void Dispose()
			{
				localBindPoses.Dispose();
				updatedMatrices.Dispose();
				localBindPosesDeParents.Dispose();
				localBindPosesParentsUses.Dispose();
			}
		}

		public class GruposPorCantidadDeWeights : IDisposable
		{
			public NativeArray<int> localVerticesIndexes;

			public NativeSlice<int> skinnedVerticesMeshIndexesV2;

			public NativeSlice<float3> skinnedVerticesV2;

			public void Init(IReadOnlyList<int> verticesIndexes, int[] vertexGroupIndexToVertexMeshIndex)
			{
				localVerticesIndexes = new NativeArray<int>(verticesIndexes.Select((int vertex) => Array.IndexOf(vertexGroupIndexToVertexMeshIndex, vertex)).ToArray(), Allocator.Persistent);
			}

			public void PrepareTargets(ref NativeArray<int> skinnedVerticesIndexesResult, ref NativeArray<float3> skinnedVerticesResult, ref int start)
			{
				int length = localVerticesIndexes.Length;
				skinnedVerticesMeshIndexesV2 = new NativeSlice<int>(skinnedVerticesIndexesResult, start, length);
				skinnedVerticesV2 = new NativeSlice<float3>(skinnedVerticesResult, start, length);
				start += length;
			}

			public void ObtenerExportLayout(ref NativeArray<int> vertexGroupIndexToVertexMeshIndex, Dictionary<int, int> meshIndexToLocalIndexResult, ref int exportIndex)
			{
				for (int i = 0; i < localVerticesIndexes.Length; i++)
				{
					int index = localVerticesIndexes[i];
					int key = vertexGroupIndexToVertexMeshIndex[index];
					try
					{
						meshIndexToLocalIndexResult.Add(key, exportIndex);
						exportIndex++;
					}
					catch (Exception ex)
					{
						Debug.LogError("Error Ahead: Tal vez Index De Mesh: " + key);
						throw ex;
					}
				}
			}

			public void Dispose()
			{
				localVerticesIndexes.Dispose();
			}
		}

		public bool drawVertices;

		public bool drawVerticesSkinning;

		[NonSerialized]
		public bool parallelMatricesCalculeSemi;

		public bool parallelMatricesCalculeVG;

		private IWorkingMeshSemiWritable m_IWorkingMesh;

		[Header("init config")]
		public List<string> vertexGroups;

		[Header("SemiParents config")]
		public string semiPadreEnComunBone;

		[Header("Parent config")]
		public string padreEnComunBone;

		[Header("Buscar config")]
		public bool buscarSemiPadreEnComun = true;

		public bool buscarPadreEnComun = true;

		private JobHandle? m_lastSkinningCalcule;

		private JobHandle? m_lastMatricesCalcule;

		private bool m_initiated;

		private int[] m_userBonesIndexes;

		private int[] m_semiParentsBonesIndexes;

		private int m_padreIndex = -1;

		private Transform[] m_semiParents;

		private Transform m_parent;

		private Transform[] m_localBones;

		private NativeArray<int> m_vertexGroupIndexToVertexMeshIndex;

		private int[] m_boneGroupIndexToBoneMeshIndex;

		private NativeArray<BoneWeight8> m_LocalBoneWeights;

		private Dictionary<int, int> m_MeshBoneIndexToLocalBoneIndex;

		private NativeArray<float3> m_localVertices;

		private GruposPorCantidadDeWeights m_localVerticesDeW1 = new GruposPorCantidadDeWeights();

		private GruposPorCantidadDeWeights m_localVerticesDeW2 = new GruposPorCantidadDeWeights();

		private GruposPorCantidadDeWeights m_localVerticesDeW3 = new GruposPorCantidadDeWeights();

		private GruposPorCantidadDeWeights m_localVerticesDeW4 = new GruposPorCantidadDeWeights();

		private GruposPorCantidadDeWeights m_localVerticesDeW5 = new GruposPorCantidadDeWeights();

		private GruposPorCantidadDeWeights m_localVerticesDeW6 = new GruposPorCantidadDeWeights();

		private GruposPorCantidadDeWeights m_localVerticesDeW7 = new GruposPorCantidadDeWeights();

		private GruposPorCantidadDeWeights m_localVerticesDeW8 = new GruposPorCantidadDeWeights();

		private NativeArray<JobHandle> m_skinningJobsHanldes;

		private NativeArray<int> m_updatedUsingMatricesLocalIndexes;

		private NativeArray<int> m_toUseLocalBonesIndexes;

		private PosesDeParentYNonUserBones m_PosesDeParentYNonUserBones = new PosesDeParentYNonUserBones();

		private PosesDeSemiParent m_PosesDeSemiParent = new PosesDeSemiParent();

		private PosesDeUserBones m_PosesDeUserBones = new PosesDeUserBones();

		private TransformsData m_TransformsData = new TransformsData();

		private Color? m_inyectColor;

		public new object transform
		{
			get
			{
				throw new NotSupportedException("transform NotSupportedException");
			}
		}

		public bool initiated => m_initiated;

		public int vertexCount
		{
			get
			{
				if (!initiated)
				{
					throw new InvalidOperationException();
				}
				return m_vertexGroupIndexToVertexMeshIndex.Length;
			}
		}

		public int userBoneCount
		{
			get
			{
				if (!initiated)
				{
					throw new InvalidOperationException();
				}
				return m_userBonesIndexes.Length;
			}
		}

		public IReadOnlyList<int> vertexGroupsIndex => m_userBonesIndexes;

		private void Awake()
		{
			m_IWorkingMesh = GetComponentInParent<IWorkingMeshSemiWritable>();
			if (m_IWorkingMesh == null)
			{
				throw new ArgumentNullException("m_IWorkingMesh", "m_IWorkingMesh null reference.");
			}
		}

		private void OnDestroy()
		{
			m_toUseLocalBonesIndexes.Dispose();
			m_updatedUsingMatricesLocalIndexes.Dispose();
			m_vertexGroupIndexToVertexMeshIndex.Dispose();
			m_localVertices.Dispose();
			m_LocalBoneWeights.Dispose();
			m_skinningJobsHanldes.Dispose();
			m_localVerticesDeW1.Dispose();
			m_localVerticesDeW2.Dispose();
			m_localVerticesDeW3.Dispose();
			m_localVerticesDeW4.Dispose();
			m_localVerticesDeW5.Dispose();
			m_localVerticesDeW6.Dispose();
			m_localVerticesDeW7.Dispose();
			m_localVerticesDeW8.Dispose();
			m_PosesDeParentYNonUserBones.Dispose();
			m_PosesDeSemiParent.Dispose();
			m_PosesDeUserBones.Dispose();
			m_TransformsData.Dispose();
		}

		private IEnumerator Start()
		{
			if (!m_IWorkingMesh.isInitiated)
			{
				m_IWorkingMesh.Initiate();
			}
			if (!m_IWorkingMesh.isInitiated)
			{
				throw new InvalidOperationException();
			}
			yield return Init();
		}

		private IEnumerator Init()
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			if (vertexGroups.Count == 0)
			{
				throw new NotSupportedException();
			}
			m_skinningJobsHanldes = new NativeArray<JobHandle>(8, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			List<int> list = new List<int>(vertexGroups.Count);
			for (int i = 0; i < vertexGroups.Count; i++)
			{
				list.Add(m_IWorkingMesh.meshSkeleton.IndexDeBone(vertexGroups[i]));
			}
			list.RemoveAll((int num18) => num18 < 0);
			if (list.Count != vertexGroups.Count)
			{
				Debug.LogError("Verificar que el mesh sea skinned y que el skeleton este activo y funcional a la hora de exportar");
				throw new InvalidOperationException();
			}
			m_userBonesIndexes = list.ToArray();
			List<int> verticesDeW1 = new List<int>();
			List<int> verticesDeW2 = new List<int>();
			List<int> verticesDeW3 = new List<int>();
			List<int> verticesDeW4 = new List<int>();
			List<int> verticesDeW5 = new List<int>();
			List<int> verticesDeW6 = new List<int>();
			List<int> verticesDeW7 = new List<int>();
			List<int> verticesDeW8 = new List<int>();
			HashSet<int> verticesEnVG = new HashSet<int>();
			HashSet<int> hashSet = new HashSet<int>();
			hashSet.UnionWith(m_userBonesIndexes);
			for (int num = 0; num < m_IWorkingMesh.boneWeightsCount; num++)
			{
				BoneWeight8 boneWeight = m_IWorkingMesh.boneWeights[num];
				if (boneWeight.ContieneBoneAny(m_userBonesIndexes))
				{
					int num2 = 0;
					verticesEnVG.Add(num);
					if (boneWeight.boneWeight0.weight > 0f)
					{
						num2++;
						hashSet.Add(boneWeight.boneWeight0.boneIndex);
					}
					if (boneWeight.boneWeight1.weight > 0f)
					{
						num2++;
						hashSet.Add(boneWeight.boneWeight1.boneIndex);
					}
					if (boneWeight.boneWeight2.weight > 0f)
					{
						num2++;
						hashSet.Add(boneWeight.boneWeight2.boneIndex);
					}
					if (boneWeight.boneWeight3.weight > 0f)
					{
						num2++;
						hashSet.Add(boneWeight.boneWeight3.boneIndex);
					}
					if (boneWeight.boneWeight4.weight > 0f)
					{
						num2++;
						hashSet.Add(boneWeight.boneWeight4.boneIndex);
					}
					if (boneWeight.boneWeight5.weight > 0f)
					{
						num2++;
						hashSet.Add(boneWeight.boneWeight5.boneIndex);
					}
					if (boneWeight.boneWeight6.weight > 0f)
					{
						num2++;
						hashSet.Add(boneWeight.boneWeight6.boneIndex);
					}
					if (boneWeight.boneWeight7.weight > 0f)
					{
						num2++;
						hashSet.Add(boneWeight.boneWeight7.boneIndex);
					}
					switch (num2)
					{
					case 1:
						verticesDeW1.Add(num);
						break;
					case 2:
						verticesDeW2.Add(num);
						break;
					case 3:
						verticesDeW3.Add(num);
						break;
					case 4:
						verticesDeW4.Add(num);
						break;
					case 5:
						verticesDeW5.Add(num);
						break;
					case 6:
						verticesDeW6.Add(num);
						break;
					case 7:
						verticesDeW7.Add(num);
						break;
					case 8:
						verticesDeW8.Add(num);
						break;
					default:
						throw new ArgumentOutOfRangeException(num2.ToString());
					case 0:
						break;
					}
				}
			}
			m_boneGroupIndexToBoneMeshIndex = hashSet.ToArray();
			for (int num3 = 0; num3 < m_userBonesIndexes.Length; num3++)
			{
				if (m_boneGroupIndexToBoneMeshIndex[num3] != m_userBonesIndexes[num3])
				{
					throw new InvalidOperationException();
				}
			}
			m_MeshBoneIndexToLocalBoneIndex = new Dictionary<int, int>(m_boneGroupIndexToBoneMeshIndex.Length);
			for (int num4 = 0; num4 < m_boneGroupIndexToBoneMeshIndex.Length; num4++)
			{
				m_MeshBoneIndexToLocalBoneIndex.Add(m_boneGroupIndexToBoneMeshIndex[num4], num4);
			}
			if (buscarPadreEnComun)
			{
				Transform parent = m_IWorkingMesh.meshSkeleton.bones[m_userBonesIndexes[0]];
				BuscarPadreEnComun(m_boneGroupIndexToBoneMeshIndex, m_IWorkingMesh.meshSkeleton.bones, ref parent);
				padreEnComunBone = parent.name;
			}
			if (buscarSemiPadreEnComun)
			{
				Transform parent2 = m_IWorkingMesh.meshSkeleton.bones[m_userBonesIndexes[0]];
				BuscarPadreEnComun(m_userBonesIndexes, m_IWorkingMesh.meshSkeleton.bones, ref parent2);
				semiPadreEnComunBone = parent2.name;
			}
			m_padreIndex = m_IWorkingMesh.meshSkeleton.IndexDeBone(padreEnComunBone);
			if (m_padreIndex < 0)
			{
				throw new InvalidOperationException();
			}
			m_parent = m_IWorkingMesh.meshSkeleton.bones[m_padreIndex];
			m_semiParentsBonesIndexes = new int[1];
			m_semiParents = new Transform[1];
			m_semiParentsBonesIndexes[0] = m_IWorkingMesh.meshSkeleton.IndexDeBone(semiPadreEnComunBone);
			if (m_semiParentsBonesIndexes[0] < 0)
			{
				throw new InvalidOperationException();
			}
			m_semiParents[0] = m_IWorkingMesh.meshSkeleton.bones[m_semiParentsBonesIndexes[0]];
			m_PosesDeParentYNonUserBones.Init(m_IWorkingMesh, m_padreIndex, m_boneGroupIndexToBoneMeshIndex);
			m_PosesDeSemiParent.Init(m_IWorkingMesh, m_PosesDeParentYNonUserBones.parentBindPose, m_semiParentsBonesIndexes);
			m_localBones = new Transform[m_boneGroupIndexToBoneMeshIndex.Length];
			for (int num5 = 0; num5 < m_boneGroupIndexToBoneMeshIndex.Length; num5++)
			{
				int index = m_boneGroupIndexToBoneMeshIndex[num5];
				m_localBones[num5] = m_IWorkingMesh.meshSkeleton.bones[index];
			}
			yield return null;
			int[] array = verticesEnVG.ToArray();
			m_vertexGroupIndexToVertexMeshIndex = new NativeArray<int>(array, Allocator.Persistent);
			m_localVerticesDeW1.Init(verticesDeW1, array);
			m_localVerticesDeW2.Init(verticesDeW2, array);
			m_localVerticesDeW3.Init(verticesDeW3, array);
			m_localVerticesDeW4.Init(verticesDeW4, array);
			m_localVerticesDeW5.Init(verticesDeW5, array);
			m_localVerticesDeW6.Init(verticesDeW6, array);
			m_localVerticesDeW7.Init(verticesDeW7, array);
			m_localVerticesDeW8.Init(verticesDeW8, array);
			try
			{
				HashSet<int> hashSet2 = new HashSet<int>();
				for (int num6 = 0; num6 < m_localVerticesDeW1.localVerticesIndexes.Length; num6++)
				{
					if (!hashSet2.Add(m_localVerticesDeW1.localVerticesIndexes[num6]))
					{
						throw new InvalidOperationException();
					}
				}
				for (int num7 = 0; num7 < m_localVerticesDeW2.localVerticesIndexes.Length; num7++)
				{
					if (!hashSet2.Add(m_localVerticesDeW2.localVerticesIndexes[num7]))
					{
						throw new InvalidOperationException();
					}
				}
				for (int num8 = 0; num8 < m_localVerticesDeW3.localVerticesIndexes.Length; num8++)
				{
					if (!hashSet2.Add(m_localVerticesDeW3.localVerticesIndexes[num8]))
					{
						throw new InvalidOperationException();
					}
				}
				for (int num9 = 0; num9 < m_localVerticesDeW4.localVerticesIndexes.Length; num9++)
				{
					if (!hashSet2.Add(m_localVerticesDeW4.localVerticesIndexes[num9]))
					{
						throw new InvalidOperationException();
					}
				}
				for (int num10 = 0; num10 < m_localVerticesDeW5.localVerticesIndexes.Length; num10++)
				{
					if (!hashSet2.Add(m_localVerticesDeW5.localVerticesIndexes[num10]))
					{
						throw new InvalidOperationException();
					}
				}
				for (int num11 = 0; num11 < m_localVerticesDeW6.localVerticesIndexes.Length; num11++)
				{
					if (!hashSet2.Add(m_localVerticesDeW6.localVerticesIndexes[num11]))
					{
						throw new InvalidOperationException();
					}
				}
				for (int num12 = 0; num12 < m_localVerticesDeW7.localVerticesIndexes.Length; num12++)
				{
					if (!hashSet2.Add(m_localVerticesDeW7.localVerticesIndexes[num12]))
					{
						throw new InvalidOperationException();
					}
				}
				for (int num13 = 0; num13 < m_localVerticesDeW8.localVerticesIndexes.Length; num13++)
				{
					if (!hashSet2.Add(m_localVerticesDeW8.localVerticesIndexes[num13]))
					{
						throw new InvalidOperationException();
					}
				}
				if (hashSet2.Count != m_vertexGroupIndexToVertexMeshIndex.Length)
				{
					throw new InvalidOperationException();
				}
			}
			catch (Exception)
			{
				throw new InvalidOperationException("Los grupos de w no estan bien generados, existen collisiones");
			}
			List<BoneWeight8> list2 = new List<BoneWeight8>();
			for (int num14 = 0; num14 < m_vertexGroupIndexToVertexMeshIndex.Length; num14++)
			{
				BoneWeight8 item = default(BoneWeight8);
				int index2 = m_vertexGroupIndexToVertexMeshIndex[num14];
				BoneWeight8 boneWeight2 = m_IWorkingMesh.boneWeights[index2];
				if (boneWeight2.boneWeight0.weight > 0f)
				{
					item.boneWeight0 = boneWeight2.boneWeight0;
					item.boneWeight0.boneIndex = m_MeshBoneIndexToLocalBoneIndex[item.boneWeight0.boneIndex];
				}
				if (boneWeight2.boneWeight1.weight > 0f)
				{
					item.boneWeight1 = boneWeight2.boneWeight1;
					item.boneWeight1.boneIndex = m_MeshBoneIndexToLocalBoneIndex[item.boneWeight1.boneIndex];
				}
				if (boneWeight2.boneWeight2.weight > 0f)
				{
					item.boneWeight2 = boneWeight2.boneWeight2;
					item.boneWeight2.boneIndex = m_MeshBoneIndexToLocalBoneIndex[item.boneWeight2.boneIndex];
				}
				if (boneWeight2.boneWeight3.weight > 0f)
				{
					item.boneWeight3 = boneWeight2.boneWeight3;
					item.boneWeight3.boneIndex = m_MeshBoneIndexToLocalBoneIndex[item.boneWeight3.boneIndex];
				}
				if (boneWeight2.boneWeight4.weight > 0f)
				{
					item.boneWeight4 = boneWeight2.boneWeight4;
					item.boneWeight4.boneIndex = m_MeshBoneIndexToLocalBoneIndex[item.boneWeight4.boneIndex];
				}
				if (boneWeight2.boneWeight5.weight > 0f)
				{
					item.boneWeight5 = boneWeight2.boneWeight5;
					item.boneWeight5.boneIndex = m_MeshBoneIndexToLocalBoneIndex[item.boneWeight5.boneIndex];
				}
				if (boneWeight2.boneWeight6.weight > 0f)
				{
					item.boneWeight6 = boneWeight2.boneWeight6;
					item.boneWeight6.boneIndex = m_MeshBoneIndexToLocalBoneIndex[item.boneWeight6.boneIndex];
				}
				if (boneWeight2.boneWeight7.weight > 0f)
				{
					item.boneWeight7 = boneWeight2.boneWeight7;
					item.boneWeight7.boneIndex = m_MeshBoneIndexToLocalBoneIndex[item.boneWeight7.boneIndex];
				}
				list2.Add(item);
			}
			m_LocalBoneWeights = new NativeArray<BoneWeight8>(list2.ToArray(), Allocator.Persistent);
			m_updatedUsingMatricesLocalIndexes = new NativeArray<int>(m_boneGroupIndexToBoneMeshIndex.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_toUseLocalBonesIndexes = new NativeArray<int>(m_userBonesIndexes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int num15 = 0; num15 < m_userBonesIndexes.Length; num15++)
			{
				m_toUseLocalBonesIndexes[num15] = num15;
			}
			m_PosesDeUserBones.Init(m_IWorkingMesh, m_boneGroupIndexToBoneMeshIndex, m_userBonesIndexes, m_PosesDeParentYNonUserBones, m_PosesDeSemiParent, m_localBones, m_toUseLocalBonesIndexes);
			m_TransformsData.Init(m_IWorkingMesh, m_padreIndex, m_semiParentsBonesIndexes, m_localBones, m_toUseLocalBonesIndexes);
			yield return null;
			m_localVertices = new NativeArray<float3>(m_vertexGroupIndexToVertexMeshIndex.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int num16 = 0; num16 < m_vertexGroupIndexToVertexMeshIndex.Length; num16++)
			{
				m_localVertices[num16] = math.transform(m_PosesDeParentYNonUserBones.parentBindPose, m_IWorkingMesh.verticesOriginales[m_vertexGroupIndexToVertexMeshIndex[num16]]);
			}
			m_initiated = true;
			if (drawVertices && Application.isEditor)
			{
				for (int num17 = 0; num17 < m_vertexGroupIndexToVertexMeshIndex.Length; num17++)
				{
					BoneWeight8 boneWeight3 = m_LocalBoneWeights[num17];
					int index3 = m_vertexGroupIndexToVertexMeshIndex[num17];
					float3 @float = m_IWorkingMesh.verticesOriginales[index3];
					float3 float2 = m_IWorkingMesh.normalesOriginales[index3];
					Debug.DrawRay(m_IWorkingMesh.meshTransform.TransformPoint(@float), m_IWorkingMesh.meshTransform.TransformDirection(float2) * 0.01f * boneWeight3.TotalWeights(), Color.red, 10f, depthTest: false);
				}
			}
		}

		private static void BuscarPadreEnComun(IReadOnlyList<int> targets, IReadOnlyList<Transform> allBones, ref Transform parent)
		{
			bool flag = false;
			while (!flag)
			{
				bool flag2 = true;
				for (int i = 0; i < targets.Count; i++)
				{
					int index = targets[i];
					Transform transform = allBones[index];
					if (!transform.IsChildOf(parent) || transform == parent)
					{
						parent = parent.parent;
						flag2 = false;
						break;
					}
				}
				flag = flag2;
			}
		}

		[Obsolete("", true)]
		private static int BuscarPadreConName(IReadOnlyList<Transform> allBones, string name)
		{
			for (int i = 0; i < allBones.Count; i++)
			{
				if (allBones[i].name == name)
				{
					return i;
				}
			}
			return -1;
		}

		public void ObtenerExportLayout(Dictionary<int, int> meshIndexToSkinnerLocalIndex)
		{
			if (!m_initiated)
			{
				throw new InvalidOperationException();
			}
			int exportIndex = 0;
			m_localVerticesDeW1.ObtenerExportLayout(ref m_vertexGroupIndexToVertexMeshIndex, meshIndexToSkinnerLocalIndex, ref exportIndex);
			m_localVerticesDeW2.ObtenerExportLayout(ref m_vertexGroupIndexToVertexMeshIndex, meshIndexToSkinnerLocalIndex, ref exportIndex);
			m_localVerticesDeW3.ObtenerExportLayout(ref m_vertexGroupIndexToVertexMeshIndex, meshIndexToSkinnerLocalIndex, ref exportIndex);
			m_localVerticesDeW4.ObtenerExportLayout(ref m_vertexGroupIndexToVertexMeshIndex, meshIndexToSkinnerLocalIndex, ref exportIndex);
			m_localVerticesDeW5.ObtenerExportLayout(ref m_vertexGroupIndexToVertexMeshIndex, meshIndexToSkinnerLocalIndex, ref exportIndex);
			m_localVerticesDeW6.ObtenerExportLayout(ref m_vertexGroupIndexToVertexMeshIndex, meshIndexToSkinnerLocalIndex, ref exportIndex);
			m_localVerticesDeW7.ObtenerExportLayout(ref m_vertexGroupIndexToVertexMeshIndex, meshIndexToSkinnerLocalIndex, ref exportIndex);
			m_localVerticesDeW8.ObtenerExportLayout(ref m_vertexGroupIndexToVertexMeshIndex, meshIndexToSkinnerLocalIndex, ref exportIndex);
		}

		public JobHandle UpdatePoses(NativeArray<bool3> usosDeSemiParent, NativeArray<bool3> usosDeUserBones, NativeArray<bool> usosDeUserParents, NativeArray<int3> tiposDeUsosDeSemiParent, NativeArray<int3> tiposDeUsosDeUserBones, ref NativeArray<bool> anyChanged, JobHandle inputDeps)
		{
			if (!m_initiated)
			{
				Debug.LogException(new InvalidOperationException(), this);
				return inputDeps;
			}
			if (anyChanged.Length != 1)
			{
				Debug.LogError("anyChanged Length debe ser 1", this);
			}
			m_lastMatricesCalcule?.Complete();
			m_lastMatricesCalcule = null;
			JobNativeArrayCopyTo<float4x4> jobCopyCurrentToLastModdedLocalPoses = new JobNativeArrayCopyTo<float4x4>
			{
				source = m_PosesDeUserBones.moddedCurrentLocalPoses,
				target = m_PosesDeUserBones.LastModdedLocalPoses
			};
			JobLoadLocalPosesUses jobLoadLocalPosesUses = new JobLoadLocalPosesUses
			{
				toUseLocalBonesIndexes = m_toUseLocalBonesIndexes,
				usosDeUserParents = usosDeUserParents,
				localBindPosesParentsUses = m_PosesDeParentYNonUserBones.localBindPosesParentsUses
			};
			JobHandle jobHandle = new JobLoadLocalPosesUsesJobNativeArrayCopyToCombined
			{
				jobCopyCurrentToLastModdedLocalPoses = jobCopyCurrentToLastModdedLocalPoses,
				jobLoadLocalPosesUses = jobLoadLocalPosesUses
			}.Schedule(inputDeps);
			JobHandle dependsOn;
			JobHandle jobHandle2 = (dependsOn = m_TransformsData.Update(inputDeps));
			JobCalculeLocalPoseMatrixV2_JobParcialSyncLocalPoses.JobCalculeLocalPoseMatrixV2_COPIA jobCalculeLocalPoseMatrixV = new JobCalculeLocalPoseMatrixV2_JobParcialSyncLocalPoses.JobCalculeLocalPoseMatrixV2_COPIA
			{
				parentsCurrentPosiciones = m_TransformsData.parent.currentPosiciones,
				parentsCurrentRotaciones = m_TransformsData.parent.currentRotaciones,
				parentsCurrentLocalToWorldMatrices = m_TransformsData.parent.currentLocalToWorldMatrices,
				childrenCurrentPosiciones = m_TransformsData.semiParent.currentPosiciones,
				childrenCurrentRotaciones = m_TransformsData.semiParent.currentRotaciones,
				childrenCurrentLocalToWorldMatrices = m_TransformsData.semiParent.currentLocalToWorldMatrices,
				localPoseMatrices = m_PosesDeSemiParent.currentLocalPoses
			};
			JobCalculeLocalPoseMatrixV2_JobParcialSyncLocalPoses.JobParcialSyncLocalPoses_COPIA jobParcialSyncLocalPoses = new JobCalculeLocalPoseMatrixV2_JobParcialSyncLocalPoses.JobParcialSyncLocalPoses_COPIA
			{
				tiposDeUsosPorVG = tiposDeUsosDeSemiParent,
				usosPorVG = usosDeSemiParent,
				initialLocalPoses = m_PosesDeSemiParent.initialLocalPoseNative,
				moddedLocalPoses = m_PosesDeSemiParent.modedCurrentLocalPoses
			};
			JobCalculeLocalPoseMatrixV2_JobParcialSyncLocalPoses jobData = new JobCalculeLocalPoseMatrixV2_JobParcialSyncLocalPoses
			{
				jobCalculeLocalPoseMatrixV2 = jobCalculeLocalPoseMatrixV,
				jobParcialSyncLocalPoses = jobParcialSyncLocalPoses
			};
			if (parallelMatricesCalculeSemi)
			{
				throw new NotSupportedException();
			}
			dependsOn = jobData.Schedule(dependsOn);
			JobHandle dependsOn2 = jobHandle2;
			JobCalculeLocalPoseMatrixV2_Usos_JobParcialSyncLocalPoses_Usos.JobCalculeLocalPoseMatrixV2_Usos_COPIA jobCalculeLocalPoseMatrixV2_Usos = new JobCalculeLocalPoseMatrixV2_Usos_JobParcialSyncLocalPoses_Usos.JobCalculeLocalPoseMatrixV2_Usos_COPIA
			{
				parentsCurrentPosiciones = m_TransformsData.semiParent.currentPosiciones,
				parentsCurrentRotaciones = m_TransformsData.semiParent.currentRotaciones,
				parentsCurrentLocalToWorldMatrices = m_TransformsData.semiParent.currentLocalToWorldMatrices,
				usosDeUserParents = usosDeUserParents,
				childrenCurrentPosiciones_A = m_TransformsData.VG.currentPosiciones,
				childrenCurrentRotaciones_A = m_TransformsData.VG.currentRotaciones,
				childrenCurrentLocalToWorldMatrices_A = m_TransformsData.VG.currentLocalToWorldMatrices,
				childrenCurrentPosiciones_B = m_TransformsData.VGParent.currentPosiciones,
				childrenCurrentRotaciones_B = m_TransformsData.VGParent.currentRotaciones,
				childrenCurrentLocalToWorldMatrices_B = m_TransformsData.VGParent.currentLocalToWorldMatrices,
				localPoseMatrices = m_PosesDeUserBones.currentSemiLocalPoses
			};
			JobCalculeLocalPoseMatrixV2_Usos_JobParcialSyncLocalPoses_Usos.JobParcialSyncLocalPoses_Usos_COPIA jobParcialSyncLocalPoses_Usos = new JobCalculeLocalPoseMatrixV2_Usos_JobParcialSyncLocalPoses_Usos.JobParcialSyncLocalPoses_Usos_COPIA
			{
				usarPadreInitiaPose = usosDeUserParents,
				initialLocalPosesDePadres = m_PosesDeUserBones.initialSemiLocalPosesDeBoneParents,
				tiposDeUsosPorVG = tiposDeUsosDeUserBones,
				usosPorVG = usosDeUserBones,
				initialLocalPoses = m_PosesDeUserBones.initialSemiLocalPoses,
				moddedLocalPoses = m_PosesDeUserBones.modedCurrentSemiLocalPoses
			};
			JobCalculeLocalPoseMatrixV2_Usos_JobParcialSyncLocalPoses_Usos jobData2 = new JobCalculeLocalPoseMatrixV2_Usos_JobParcialSyncLocalPoses_Usos
			{
				jobCalculeLocalPoseMatrixV2_Usos = jobCalculeLocalPoseMatrixV2_Usos,
				JobParcialSyncLocalPoses_Usos = jobParcialSyncLocalPoses_Usos
			};
			if (parallelMatricesCalculeVG)
			{
				throw new NotSupportedException();
			}
			dependsOn2 = jobData2.Schedule(dependsOn2);
			JobHandle dependsOn3 = JobHandle.CombineDependencies(dependsOn, dependsOn2, jobHandle);
			JoinCombineMatrices_SingleTo jobData3 = new JoinCombineMatrices_SingleTo
			{
				from = m_PosesDeUserBones.modedCurrentSemiLocalPoses,
				to = m_PosesDeSemiParent.modedCurrentLocalPoses,
				resultados = m_PosesDeUserBones.moddedCurrentLocalPoses
			};
			JobHandle job = IJobExtensions.Schedule(dependsOn: (!parallelMatricesCalculeVG) ? jobData3.Schedule(dependsOn3) : IJobParallelForExtensions.Schedule(jobData3, m_PosesDeUserBones.modedCurrentSemiLocalPoses.Length, m_PosesDeUserBones.modedCurrentSemiLocalPoses.Length.BatchCountSUPERLIGHT(), dependsOn3), jobData: new JobAnyMatrixChanged
			{
				a = m_PosesDeUserBones.moddedCurrentLocalPoses,
				b = m_PosesDeUserBones.LastModdedLocalPoses,
				anyChanged = anyChanged
			});
			m_lastMatricesCalcule = JobHandle.CombineDependencies(job, jobHandle);
			return m_lastMatricesCalcule.Value;
		}

		public JobHandle Skin(ref NativeArray<int> indexesInMeshResult, ref NativeArray<float3> verticesInMeshSpaceResult, JobHandle inputDeps)
		{
			if (!m_initiated || indexesInMeshResult.Length != vertexCount || verticesInMeshSpaceResult.Length != vertexCount)
			{
				Debug.LogException(new InvalidOperationException(), this);
				return inputDeps;
			}
			m_lastSkinningCalcule?.Complete();
			m_lastSkinningCalcule = null;
			int start = 0;
			m_localVerticesDeW1.PrepareTargets(ref indexesInMeshResult, ref verticesInMeshSpaceResult, ref start);
			m_localVerticesDeW2.PrepareTargets(ref indexesInMeshResult, ref verticesInMeshSpaceResult, ref start);
			m_localVerticesDeW3.PrepareTargets(ref indexesInMeshResult, ref verticesInMeshSpaceResult, ref start);
			m_localVerticesDeW4.PrepareTargets(ref indexesInMeshResult, ref verticesInMeshSpaceResult, ref start);
			m_localVerticesDeW5.PrepareTargets(ref indexesInMeshResult, ref verticesInMeshSpaceResult, ref start);
			m_localVerticesDeW6.PrepareTargets(ref indexesInMeshResult, ref verticesInMeshSpaceResult, ref start);
			m_localVerticesDeW7.PrepareTargets(ref indexesInMeshResult, ref verticesInMeshSpaceResult, ref start);
			m_localVerticesDeW8.PrepareTargets(ref indexesInMeshResult, ref verticesInMeshSpaceResult, ref start);
			JobHandle job = IJobParallelForExtensions.Schedule(new JobJoinMatricesSetDefaultMatrices
			{
				parentBindPosesInversed = m_PosesDeParentYNonUserBones.parentLocalPose,
				vertexGroupJoinMatricesResult = m_PosesDeParentYNonUserBones.updatedMatrices
			}, m_PosesDeParentYNonUserBones.updatedMatrices.Length, m_PosesDeParentYNonUserBones.updatedMatrices.Length.BatchCountSUPERLIGHT(), inputDeps);
			JobHandle job2 = IJobParallelForExtensions.Schedule(new JobJoinMatricesCalculeCurrentVar2
			{
				toUseBonesDeVertexGroup = m_toUseLocalBonesIndexes,
				currentLocalPoses = m_PosesDeUserBones.moddedCurrentLocalPoses,
				parentBindPosesInversed = m_PosesDeParentYNonUserBones.parentLocalPose,
				localBindPoses = m_PosesDeParentYNonUserBones.localBindPoses,
				localBindPosesOfParents = m_PosesDeParentYNonUserBones.localBindPosesDeParents,
				localBindPosesParentsUses = m_PosesDeParentYNonUserBones.localBindPosesParentsUses,
				currentUsingMatricesLocalIndexs = m_updatedUsingMatricesLocalIndexes,
				currentUsingMatrices = m_PosesDeUserBones.updatedUsingMatrices
			}, m_toUseLocalBonesIndexes.Length, m_toUseLocalBonesIndexes.Length.BatchCountSUPERLIGHT(), inputDeps);
			JobHandle dependsOn = JobHandle.CombineDependencies(job, job2);
			JobJoinMatrices jobData = new JobJoinMatrices
			{
				toUseBonesDeVertexGroup = m_toUseLocalBonesIndexes,
				currentUsingMatricesLocalIndexes = m_updatedUsingMatricesLocalIndexes,
				currentUsingMatrices = m_PosesDeUserBones.updatedUsingMatrices,
				vertexGroupJoinMatricesResult = m_PosesDeParentYNonUserBones.updatedMatrices
			};
			JobHandle dependsOn2 = jobData.Schedule(dependsOn);
			m_skinningJobsHanldes[0] = ScheduleSkinningJob(default(JobLocalVertexSkin1), m_localVerticesDeW1, ref m_vertexGroupIndexToVertexMeshIndex, ref m_localVertices, ref m_LocalBoneWeights, ref jobData.vertexGroupJoinMatricesResult, m_localVerticesDeW1.localVerticesIndexes.Length.BatchCountSUPERLIGHT(), ref dependsOn2);
			m_skinningJobsHanldes[1] = ScheduleSkinningJob(default(JobLocalVertexSkin2), m_localVerticesDeW2, ref m_vertexGroupIndexToVertexMeshIndex, ref m_localVertices, ref m_LocalBoneWeights, ref jobData.vertexGroupJoinMatricesResult, m_localVerticesDeW2.localVerticesIndexes.Length.BatchCountLIGHT(), ref dependsOn2);
			m_skinningJobsHanldes[2] = ScheduleSkinningJob(default(JobLocalVertexSkin3), m_localVerticesDeW3, ref m_vertexGroupIndexToVertexMeshIndex, ref m_localVertices, ref m_LocalBoneWeights, ref jobData.vertexGroupJoinMatricesResult, m_localVerticesDeW3.localVerticesIndexes.Length.BatchCountASYNC(), ref dependsOn2);
			m_skinningJobsHanldes[3] = ScheduleSkinningJob(default(JobLocalVertexSkin4), m_localVerticesDeW4, ref m_vertexGroupIndexToVertexMeshIndex, ref m_localVertices, ref m_LocalBoneWeights, ref jobData.vertexGroupJoinMatricesResult, m_localVerticesDeW4.localVerticesIndexes.Length.BatchCountASYNC(), ref dependsOn2);
			m_skinningJobsHanldes[4] = ScheduleSkinningJob(default(JobLocalVertexSkin5), m_localVerticesDeW5, ref m_vertexGroupIndexToVertexMeshIndex, ref m_localVertices, ref m_LocalBoneWeights, ref jobData.vertexGroupJoinMatricesResult, m_localVerticesDeW5.localVerticesIndexes.Length.BatchCountASYNC(), ref dependsOn2);
			m_skinningJobsHanldes[5] = ScheduleSkinningJob(default(JobLocalVertexSkin6), m_localVerticesDeW6, ref m_vertexGroupIndexToVertexMeshIndex, ref m_localVertices, ref m_LocalBoneWeights, ref jobData.vertexGroupJoinMatricesResult, m_localVerticesDeW6.localVerticesIndexes.Length.BatchCountASYNC(), ref dependsOn2);
			m_skinningJobsHanldes[6] = ScheduleSkinningJob(default(JobLocalVertexSkin7), m_localVerticesDeW7, ref m_vertexGroupIndexToVertexMeshIndex, ref m_localVertices, ref m_LocalBoneWeights, ref jobData.vertexGroupJoinMatricesResult, m_localVerticesDeW7.localVerticesIndexes.Length.BatchCountASYNC(), ref dependsOn2);
			m_skinningJobsHanldes[7] = ScheduleSkinningJob(default(JobLocalVertexSkin8), m_localVerticesDeW8, ref m_vertexGroupIndexToVertexMeshIndex, ref m_localVertices, ref m_LocalBoneWeights, ref jobData.vertexGroupJoinMatricesResult, m_localVerticesDeW8.localVerticesIndexes.Length.BatchCountASYNC(), ref dependsOn2);
			m_lastSkinningCalcule = JobHandle.CombineDependencies(m_skinningJobsHanldes);
			if (drawVerticesSkinning && Application.isEditor)
			{
				if (!m_inyectColor.HasValue)
				{
					m_inyectColor = UnityEngine.Random.ColorHSV();
					Color value = m_inyectColor.Value;
					value.a = 1f;
					m_inyectColor = value;
				}
				m_lastSkinningCalcule?.Complete();
				for (int i = 0; i < indexesInMeshResult.Length; i++)
				{
					int index = indexesInMeshResult[i];
					float3 @float = verticesInMeshSpaceResult[i];
					float3 float2 = m_IWorkingMesh.normalesOriginales[index];
					Debug.DrawRay(m_IWorkingMesh.meshTransform.TransformPoint(@float), m_IWorkingMesh.meshTransform.TransformDirection(float2) * 0.01f, m_inyectColor.Value, Time.deltaTime, depthTest: false);
				}
			}
			return m_lastSkinningCalcule.Value;
		}

		private static JobHandle ScheduleSkinningJob<TskinningJob>(TskinningJob skinJob, GruposPorCantidadDeWeights localVertexGroup, ref NativeArray<int> vertexGroupIndexToVertexMeshIndex, ref NativeArray<float3> localVertices, ref NativeArray<BoneWeight8> LocalBoneWeights, ref NativeArray<float4x4> vertexGroupJoinMatricesResult, int batchCount, ref JobHandle dependsOn) where TskinningJob : struct, IJobParallelFor, IJobLocalVertexSkin
		{
			skinJob.localVerticesIndexesDeXW = localVertexGroup.localVerticesIndexes;
			skinJob.vertexGroupIndexToVertexMeshIndex = vertexGroupIndexToVertexMeshIndex;
			skinJob.localVertices = localVertices;
			skinJob.localBoneWeights = LocalBoneWeights;
			skinJob.localJoinedMatrices = vertexGroupJoinMatricesResult;
			skinJob.skinnedVerticesIndexes = localVertexGroup.skinnedVerticesMeshIndexesV2;
			skinJob.skinnedVertices = localVertexGroup.skinnedVerticesV2;
			return IJobParallelForExtensions.Schedule(skinJob, localVertexGroup.localVerticesIndexes.Length, batchCount, dependsOn);
		}
	}
}
