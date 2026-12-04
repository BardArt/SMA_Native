using System;
using Assets.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Updates;
using Assets.Scripts.MeshCalcules.AbstractLayer.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Pedidos;
using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Updates;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Abstracts;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis.Abstracts
{
	public abstract class BaseWorkingMeshSemiWritable : BaseWorkingMesh, IWorkingOverridenMesh, IWorkingMeshSemiWritable, IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh, IWorkingMeshUpdate, IWorkingNormalsMagnitudesWritable
	{
		[SerializeField]
		private bool m_flagUpdateNextOverrides;

		private NativeArray<float3> m_verticesOverrided;

		private NativeArray<float3> m_normalesOverrided;

		[SerializeField]
		private int m_overridingNormalOffsetWeight = 1;

		[SerializeField]
		private int m_lastToUpdateNormalsEnqueue;

		private int m_inyectandoNormalesCount;

		private int m_capacidadMaxDeInyeccion;

		[Obsolete("", true)]
		private Handles m_PreModificationsHandles;

		private JobHandle? m_LastPreModificationsHandles;

		private JobHandle? m_clearSetHandle;

		private bool m_requierePrepareInyectNormals;

		private bool m_requierePrepareInyectNormalsOffsets;

		private bool m_requierePrepareInyectNormalsMagnitudes;

		private bool m_requierePrepareInyectVertices;

		private bool m_requiereUpdateInyectedNormals;

		private bool m_requiereUpdateInyectedNormalsMagnitudes;

		private bool m_requiereUpdateVertices;

		private JobHandle? m_normalOffsetsOverrideHandles;

		private JobHandle? m_overrideNormalsMagnitudesHandles;

		private JobHandle? m_normalInyectionHandles;

		private JobHandle? m_verticesOverrideHandles;

		private NativeArray<float3> m_VerticesWorkingNative;

		private NativeArray<float3> m_NormalesWorkingNative;

		private NativeQueue<NormalInyectionMathematics> m_toUpdateNormalsOffsets;

		private NativeArray<float3> m_NormalesOffsets;

		private FakeNativeList<float3> m_toUpdateNormalsVar2;

		private FakeNativeList<int> m_toUpdateIndicesVar2;

		private NativeArray<float> m_normalOffSetWeights;

		private FakeNativeListOld<int> m_toUpdateUniqueIndicesVar2;

		private NativeHashSet<int> m_toUpdateUniqueIndicesChecker;

		private FakeNativeList<float> m_toUpdateOffsetWeightsVar2;

		protected NativeArray<float> m_NormalesMagnitudWorking;

		private static ProfilerMarker PREPARE = new ProfilerMarker("BaseWorkingMeshSemiWritable.PrepareModifications");

		private static ProfilerMarker MODIFY = new ProfilerMarker("BaseWorkingMeshSemiWritable.ModifyMesh");

		private static ProfilerMarker OVNMAG = new ProfilerMarker("BaseWorkingMeshSemiWritable.OverrideNormalsMagnitudes");

		private static ProfilerMarker INNOR = new ProfilerMarker("BaseWorkingMeshSemiWritable.InyectNormales");

		private static ProfilerMarker OVVVERT = new ProfilerMarker("BaseWorkingMeshSemiWritable.OverrideVerticesJobed");

		public bool flagUpdateNextOverrides
		{
			get
			{
				return m_flagUpdateNextOverrides;
			}
			set
			{
				m_flagUpdateNextOverrides = value;
			}
		}

		public NativeArray<float3>.ReadOnly verticesOverrided => m_verticesOverrided.AsReadOnly();

		public NativeArray<float3>.ReadOnly normalesOverrided => m_normalesOverrided.AsReadOnly();

		public NativeArray<float4>.ReadOnly tangentesOverrided
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected override void PreInitiating()
		{
		}

		protected override void Initiating()
		{
		}

		protected override void OnInit()
		{
			m_capacidadMaxDeInyeccion = m_originalMesh.vertexCount;
			m_toUpdateNormalsVar2 = default(FakeNativeList<float3>);
			m_toUpdateNormalsVar2.Init(m_capacidadMaxDeInyeccion, Allocator.Persistent);
			m_toUpdateIndicesVar2 = default(FakeNativeList<int>);
			m_toUpdateIndicesVar2.Init(m_capacidadMaxDeInyeccion, Allocator.Persistent);
			m_toUpdateOffsetWeightsVar2 = default(FakeNativeList<float>);
			m_toUpdateOffsetWeightsVar2.Init(m_capacidadMaxDeInyeccion, Allocator.Persistent);
			m_toUpdateUniqueIndicesVar2 = default(FakeNativeListOld<int>);
			m_toUpdateUniqueIndicesVar2.Init(m_capacidadMaxDeInyeccion, Allocator.Persistent);
			m_toUpdateUniqueIndicesChecker = new NativeHashSet<int>(m_capacidadMaxDeInyeccion, Allocator.Persistent);
			m_toUpdateNormalsOffsets = new NativeQueue<NormalInyectionMathematics>(Allocator.Persistent);
			m_NormalesWorkingNative = new NativeArray<float3>(m_normalesOriginales, Allocator.Persistent);
			m_VerticesWorkingNative = new NativeArray<float3>(m_verticesOriginales, Allocator.Persistent);
			m_verticesOverrided = new NativeArray<float3>(m_verticesOriginales, Allocator.Persistent);
			m_normalesOverrided = new NativeArray<float3>(m_normalesOriginales, Allocator.Persistent);
			m_NormalesOffsets = new NativeArray<float3>(m_normalesOriginales.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			IWorkingMeshHandleFloat3.ResetArrayJobedCompleted(ref m_NormalesOffsets);
			m_normalOffSetWeights = new NativeArray<float>(m_normalesOriginales.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			IWorkingMeshHandleFloat.SetArrayJobedCompleted(ref m_normalOffSetWeights, 1f);
			m_NormalesMagnitudWorking = new NativeArray<float>(m_NormalesOriginalesMagnitud, Allocator.Persistent);
		}

		protected override void Initiated()
		{
		}

		protected override void OnDestroy()
		{
			m_LastPreModificationsHandles?.Complete();
			m_clearSetHandle?.Complete();
			base.OnDestroy();
			if (base.isInitiated)
			{
				m_VerticesWorkingNative.Dispose();
				m_NormalesWorkingNative.Dispose();
				m_verticesOverrided.Dispose();
				m_normalesOverrided.Dispose();
				m_toUpdateNormalsOffsets.Dispose();
				m_normalOffSetWeights.Dispose();
				m_NormalesOffsets.Dispose();
				m_toUpdateUniqueIndicesChecker.Dispose();
				m_toUpdateNormalsVar2.Dispose();
				m_toUpdateIndicesVar2.Dispose();
				m_toUpdateOffsetWeightsVar2.Dispose();
				m_toUpdateUniqueIndicesVar2.Dispose();
				m_NormalesMagnitudWorking.Dispose();
			}
		}

		public unsafe JobHandle PrepareModifications(JobHandle dependOn)
		{
			if (!m_initiated)
			{
				return dependOn;
			}
			m_normalOffsetsOverrideHandles?.Complete();
			m_overrideNormalsMagnitudesHandles?.Complete();
			m_normalInyectionHandles?.Complete();
			m_verticesOverrideHandles?.Complete();
			m_normalOffsetsOverrideHandles = null;
			m_overrideNormalsMagnitudesHandles = null;
			m_normalInyectionHandles = null;
			m_verticesOverrideHandles = null;
			m_LastPreModificationsHandles?.Complete();
			m_LastPreModificationsHandles = null;
			m_clearSetHandle?.Complete();
			m_clearSetHandle = null;
			if (m_requierePrepareInyectNormalsOffsets)
			{
				m_requierePrepareInyectNormalsOffsets = false;
				dependOn = new JobDequeueToUpdateNormalsOffsets
				{
					toUpdateNormalsOffsets = m_toUpdateNormalsOffsets,
					normalesOffsets = m_NormalesOffsets,
					normalesOriginales = base.normalesOriginales
				}.Schedule(dependOn);
			}
			if (m_requierePrepareInyectNormalsMagnitudes)
			{
				m_requierePrepareInyectNormalsMagnitudes = false;
				dependOn = IJobParallelForExtensions.Schedule(new JobSetVectorMagnitudes
				{
					magnitudes = m_NormalesMagnitudWorking,
					vectores = m_NormalesWorkingNative
				}, m_NormalesMagnitudWorking.Length, m_NormalesMagnitudWorking.Length.BatchCountSYNC(), dependOn);
				m_requiereUpdateInyectedNormalsMagnitudes = true;
			}
			if (m_requierePrepareInyectNormals)
			{
				m_requierePrepareInyectNormals = false;
				JobHandle job = new JobResetUsingOffsetNormalsWeights
				{
					count = m_toUpdateIndicesVar2.count,
					indices = m_toUpdateIndicesVar2.items,
					normalOffSetWeights = m_normalOffSetWeights
				}.Schedule(dependOn);
				JobHandle job2 = new JobResetUsingNormals
				{
					count = m_toUpdateIndicesVar2.count,
					indices = m_toUpdateIndicesVar2.items,
					normalesWorking = m_NormalesWorkingNative
				}.Schedule(dependOn);
				JobHandle job3 = new JobPopulateUniqueKeyFakeList
				{
					countSorce = m_toUpdateIndicesVar2.count,
					keysSorce = m_toUpdateIndicesVar2.items,
					countTarget = m_toUpdateUniqueIndicesVar2.countNative,
					keysTarget = m_toUpdateUniqueIndicesVar2.items,
					uniqueKeysChecker = m_toUpdateUniqueIndicesChecker
				}.Schedule(dependOn);
				JobHandle dependsOn = JobHandle.CombineDependencies(job, job2);
				JobHandle job4 = new JobAddNormalesToMainArray
				{
					countIndices = m_toUpdateIndicesVar2.count,
					countNormales = m_toUpdateNormalsVar2.count,
					indices = m_toUpdateIndicesVar2.items,
					normales = m_toUpdateNormalsVar2.items,
					normalResultado = m_NormalesWorkingNative
				}.Schedule(dependsOn);
				JobHandle job5 = new JobAddOffsetWeightsToMainArray
				{
					countIndices = m_toUpdateIndicesVar2.count,
					countOffsetWeights = m_toUpdateOffsetWeightsVar2.count,
					indices = m_toUpdateIndicesVar2.items,
					offsetWeights = m_toUpdateOffsetWeightsVar2.items,
					offsetWeightsResultado = m_normalOffSetWeights
				}.Schedule(dependsOn);
				JobHandle job6 = JobHandle.CombineDependencies(job4, job5);
				JobFixNormalsMagnitudesV2AsyncDefer jobData = new JobFixNormalsMagnitudesV2AsyncDefer
				{
					indicesUnique = m_toUpdateUniqueIndicesVar2.items,
					normalesOffsetsWeightsGlobal = m_overridingNormalOffsetWeight,
					normalsMagnitudesTarget = m_NormalesMagnitudWorking,
					normalesOffsets = m_NormalesOffsets,
					normalesOffsetsWeights = m_normalOffSetWeights,
					normalResultado = m_NormalesWorkingNative
				};
				int* unsafeBufferPointerWithoutChecks = (int*)NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_toUpdateUniqueIndicesVar2.countNative);
				dependOn = jobData.Schedule(unsafeBufferPointerWithoutChecks, m_inyectandoNormalesCount.BatchCountASYNC(), JobHandle.CombineDependencies(job3, job6));
				m_requiereUpdateInyectedNormals = true;
			}
			if (m_requierePrepareInyectVertices)
			{
				m_requierePrepareInyectVertices = false;
				m_requiereUpdateVertices = true;
			}
			m_LastPreModificationsHandles = dependOn;
			return dependOn;
		}

		public void ModifyMesh()
		{
			if (!m_initiated)
			{
				return;
			}
			m_LastPreModificationsHandles?.Complete();
			m_LastPreModificationsHandles = null;
			m_lastToUpdateNormalsEnqueue = m_toUpdateNormalsVar2.Count;
			bool flag = false;
			bool flag2 = false;
			if (m_requiereUpdateInyectedNormalsMagnitudes)
			{
				m_requiereUpdateInyectedNormalsMagnitudes = false;
				if (!m_requiereUpdateInyectedNormals)
				{
					m_workingMesh.SetNormals(m_NormalesWorkingNative);
					flag = true;
				}
			}
			if (m_requiereUpdateInyectedNormals)
			{
				m_requiereUpdateInyectedNormals = false;
				m_workingMesh.SetNormals(m_NormalesWorkingNative);
				flag = true;
				JobHandle value = new JobClearCustomSet<int>
				{
					target = m_toUpdateUniqueIndicesChecker
				}.Schedule();
				m_clearSetHandle = value;
				m_toUpdateNormalsVar2.Clear();
				m_toUpdateIndicesVar2.Clear();
				m_toUpdateOffsetWeightsVar2.Clear();
				m_toUpdateUniqueIndicesVar2.Clear();
				m_inyectandoNormalesCount = 0;
			}
			if (m_requiereUpdateVertices)
			{
				m_requiereUpdateVertices = false;
				m_workingMesh.SetVertices(m_VerticesWorkingNative);
				flag2 = true;
			}
			if (flagUpdateNextOverrides)
			{
				if (flag2)
				{
					m_verticesOverrided.CopyFrom(m_VerticesWorkingNative);
				}
				if (flag)
				{
					m_normalesOverrided.CopyFrom(m_NormalesWorkingNative);
				}
			}
		}

		public JobHandle OverrideNormalesOffsets(ref NativeArray<int> algunosIndices, ref NativeArray<float3> algunasNormales, JobHandle dependOn)
		{
			if (!base.isActiveAndEnabled)
			{
				return dependOn;
			}
			try
			{
				m_LastPreModificationsHandles?.Complete();
				m_LastPreModificationsHandles = null;
				if (m_normalOffsetsOverrideHandles.HasValue)
				{
					dependOn = JobHandle.CombineDependencies(dependOn, m_normalOffsetsOverrideHandles.Value);
				}
				m_requierePrepareInyectNormalsOffsets = true;
				m_normalOffsetsOverrideHandles = new JobEnqueueNormalInyectionVar4
				{
					algunosIndices = algunosIndices,
					algunasNormales = algunasNormales,
					toUpdateNormals = m_toUpdateNormalsOffsets
				}.Schedule(dependOn);
				return m_normalOffsetsOverrideHandles.Value;
			}
			catch (Exception ex)
			{
				dependOn.Complete();
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		public JobHandle OverrideNormalsMagnitudes(ref NativeArray<float> magnitudes, JobHandle dependOn)
		{
			if (!base.isActiveAndEnabled)
			{
				return dependOn;
			}
			try
			{
				m_LastPreModificationsHandles?.Complete();
				m_LastPreModificationsHandles = null;
				if (m_overrideNormalsMagnitudesHandles.HasValue)
				{
					dependOn = JobHandle.CombineDependencies(dependOn, m_overrideNormalsMagnitudesHandles.Value);
				}
				m_overrideNormalsMagnitudesHandles = new JobNativeArrayCopyTo<float>
				{
					source = magnitudes,
					target = m_NormalesMagnitudWorking
				}.Schedule(dependOn);
				m_requierePrepareInyectNormalsMagnitudes = true;
				return m_overrideNormalsMagnitudesHandles.Value;
			}
			catch (Exception ex)
			{
				dependOn.Complete();
				Debug.LogException(ex, this);
				throw ex;
			}
			finally
			{
			}
		}

		public JobHandle InyectNormales(ref NativeArray<int> algunosIndices, ref NativeArray<float3> algunasNormales, ref NativeArray<float> algunosOffsetWeight, JobHandle dependOn)
		{
			if (!base.isActiveAndEnabled)
			{
				return dependOn;
			}
			try
			{
				if (m_inyectandoNormalesCount + algunasNormales.Length > m_capacidadMaxDeInyeccion)
				{
					dependOn.Complete();
					Debug.LogError("Se ignoro Inyeccion de Normales, por q ya esta todo el cupo lleno: " + m_capacidadMaxDeInyeccion, this);
					return dependOn;
				}
				m_LastPreModificationsHandles?.Complete();
				m_LastPreModificationsHandles = null;
				if (m_normalInyectionHandles.HasValue)
				{
					dependOn = JobHandle.CombineDependencies(dependOn, m_normalInyectionHandles.Value);
				}
				m_requierePrepareInyectNormals = true;
				JobHandle job = new JobAddToFakeList<int>
				{
					count = m_toUpdateIndicesVar2.count,
					target = m_toUpdateIndicesVar2.items,
					source = algunosIndices
				}.Schedule(dependOn);
				JobHandle job2 = new JobAddToFakeList<float3>
				{
					count = m_toUpdateNormalsVar2.count,
					target = m_toUpdateNormalsVar2.items,
					source = algunasNormales
				}.Schedule(dependOn);
				JobHandle job3 = new JobAddToFakeList<float>
				{
					count = m_toUpdateOffsetWeightsVar2.count,
					target = m_toUpdateOffsetWeightsVar2.items,
					source = algunosOffsetWeight
				}.Schedule(dependOn);
				JobHandle value = JobHandle.CombineDependencies(job2, job, job3);
				m_normalInyectionHandles = value;
				m_inyectandoNormalesCount += algunosIndices.Length;
				return m_normalInyectionHandles.Value;
			}
			catch (Exception ex)
			{
				dependOn.Complete();
				Debug.LogException(ex, this);
				throw ex;
			}
			finally
			{
			}
		}

		public JobHandle OverrideVerticesJobed(ref NativeArray<int> indexes, ref NativeArray<float3> vertices, JobHandle dependOn)
		{
			if (!base.isActiveAndEnabled)
			{
				return dependOn;
			}
			try
			{
				m_LastPreModificationsHandles?.Complete();
				m_LastPreModificationsHandles = null;
				if (m_verticesOverrideHandles.HasValue)
				{
					dependOn = JobHandle.CombineDependencies(dependOn, m_verticesOverrideHandles.Value);
				}
				m_requierePrepareInyectVertices = true;
				m_verticesOverrideHandles = new JobCopySkinningResultToMainArray
				{
					indexes = indexes,
					vertices = vertices,
					allVertices = m_VerticesWorkingNative
				}.Schedule(dependOn);
				return m_verticesOverrideHandles.Value;
			}
			catch (Exception ex)
			{
				dependOn.Complete();
				Debug.LogException(ex, this);
				throw ex;
			}
			finally
			{
			}
		}
	}
}
