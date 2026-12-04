using System;
using System.Collections.Generic;
using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs.Matrices;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules
{
	public class Skeleton : MonoBehaviour, ISkeletonGeneral, IMeshComponentInitializable
	{
		private class Contexto : IDisposable
		{
			public readonly SkeletonContexto contexto;

			private int m_Frame = -1;

			private bool m_initiated = true;

			private JobHandle? m_lastCopyToHandler;

			private JobHandle? m_lastUpdateMatricesHandler;

			private NativeArray<float4x4> m_updatedLocalToWorldMatrices;

			private NativeArray<float4x4> m_updatedDeformMatrices;

			private JobUpdateBoneDeformMatrices m_updateMatricesJob;

			public bool isInitiated => m_initiated;

			public NativeArray<float4x4>.ReadOnly updatedLocalToWorldMatrices => m_updatedLocalToWorldMatrices.AsReadOnly();

			public Contexto(SkeletonContext _contexto)
			{
				contexto = _contexto;
			}

			[Obsolete("", true)]
			public Contexto(IKPass ik, IKPass pass)
			{
			}

			public Contexto(SkeletonContexto _contexto)
			{
				contexto = _contexto;
			}

			public void Init(Transform[] allBones, NativeArray<float4x4> allBindPoses)
			{
				m_updatedLocalToWorldMatrices = new NativeArray<float4x4>(allBones.Length, Allocator.Persistent);
				m_updatedDeformMatrices = new NativeArray<float4x4>(allBones.Length, Allocator.Persistent);
				m_updateMatricesJob = default(JobUpdateBoneDeformMatrices);
				m_updateMatricesJob.allBindPoses = allBindPoses;
				m_updateMatricesJob.updatedDeformMatrices = m_updatedDeformMatrices;
				m_updateMatricesJob.updatedLocalToWorldMatrices = m_updatedLocalToWorldMatrices;
			}

			public bool CheckUpdateWeights(TransformAccessArray allBonesNative)
			{
				if (m_Frame == Time.frameCount)
				{
					return false;
				}
				m_Frame = Time.frameCount;
				UpdateMatrices(allBonesNative);
				return true;
			}

			public void UpdateMatrices(TransformAccessArray allBonesNative)
			{
				m_lastCopyToHandler?.Complete();
				m_lastCopyToHandler = null;
				m_lastUpdateMatricesHandler?.Complete();
				m_lastUpdateMatricesHandler = null;
				m_lastUpdateMatricesHandler = m_updateMatricesJob.ScheduleReadOnly(allBonesNative, allBonesNative.length.BatchCountAllProcessors());
			}

			public JobHandle SelectCurrentDeformMatrices(TransformAccessArray allBonesNative, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
			{
				if (!m_initiated)
				{
					return dependsOn;
				}
				CheckUpdateWeights(allBonesNative);
				m_lastCopyToHandler?.Complete();
				m_lastCopyToHandler = null;
				if (m_lastUpdateMatricesHandler.HasValue)
				{
					dependsOn = JobHandle.CombineDependencies(dependsOn, m_lastUpdateMatricesHandler.Value);
				}
				m_lastCopyToHandler = IJobParallelForExtensions.Schedule(new JobSelectUpdateMatrices
				{
					selected = selected,
					selectedDeformMatrices = result,
					updatedDeformMatrices = m_updatedDeformMatrices
				}, selected.Length, selected.Length.BatchCountSYNC(), dependsOn);
				return m_lastCopyToHandler.Value;
			}

			public JobHandle SelectCurrentLocalToWorldMatrices(TransformAccessArray allBonesNative, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
			{
				if (!m_initiated)
				{
					return dependsOn;
				}
				CheckUpdateWeights(allBonesNative);
				m_lastCopyToHandler?.Complete();
				m_lastCopyToHandler = null;
				if (m_lastUpdateMatricesHandler.HasValue)
				{
					dependsOn = JobHandle.CombineDependencies(dependsOn, m_lastUpdateMatricesHandler.Value);
				}
				m_lastCopyToHandler = IJobParallelForExtensions.Schedule(new JobSelectUpdateMatrices
				{
					selected = selected,
					selectedDeformMatrices = result,
					updatedDeformMatrices = m_updatedLocalToWorldMatrices
				}, selected.Length, selected.Length.BatchCountSYNC(), dependsOn);
				return m_lastCopyToHandler.Value;
			}

			public JobHandle SelectCurrentDeformMatrices(TransformAccessArray allBonesNative, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, NativeReference<float4x4>.ReadOnly meshLocalToWorld, JobHandle dependsOn = default(JobHandle))
			{
				if (!m_initiated)
				{
					return dependsOn;
				}
				CheckUpdateWeights(allBonesNative);
				m_lastCopyToHandler?.Complete();
				m_lastCopyToHandler = null;
				if (m_lastUpdateMatricesHandler.HasValue)
				{
					dependsOn = JobHandle.CombineDependencies(dependsOn, m_lastUpdateMatricesHandler.Value);
				}
				m_lastCopyToHandler = IJobParallelForExtensions.Schedule(new JobSelectUpdateDeformMatrices
				{
					meshLocalToWorld = meshLocalToWorld,
					selected = selected,
					selectedDeformMatrices = result,
					updatedDeformMatrices = m_updatedDeformMatrices
				}, selected.Length, selected.Length.BatchCountSYNC(), dependsOn);
				return m_lastCopyToHandler.Value;
			}

			public void Dispose()
			{
				if (m_initiated)
				{
					m_lastCopyToHandler?.Complete();
					m_lastCopyToHandler = null;
					m_lastUpdateMatricesHandler?.Complete();
					m_lastUpdateMatricesHandler = null;
					m_updatedLocalToWorldMatrices.Dispose();
					m_updatedDeformMatrices.Dispose();
				}
			}
		}

		[Header("Opcional (Puede ser un prefab)")]
		public GameObject prefabLayout;

		private bool m_initiated;

		private Transform[] m_allBones;

		private NativeArray<float4x4> m_allBindPoses;

		private Dictionary<string, int> m_nameToIndex;

		private Dictionary<Transform, int> m_boneToIndex;

		private TransformAccessArray m_allBonesNative;

		private Dictionary<int, Contexto> m_contextos = new Dictionary<int, Contexto>();

		public bool isInitiated => m_initiated;

		public IReadOnlyList<Transform> todosLosBones => m_allBones;

		public NativeArray<float4x4>.ReadOnly todosLasBindPoses => m_allBindPoses.AsReadOnly();

		public Transform skeletonRoot => base.transform;

		public void Initiate()
		{
			if (!m_initiated)
			{
				if (prefabLayout == null)
				{
					prefabLayout = GetComponentInParent<Animator>()?.gameObject;
				}
				if (prefabLayout == null)
				{
					throw new ArgumentNullException("layout", "layout null reference.");
				}
				this.GetAllBones(prefabLayout, ref m_allBones, ref m_allBindPoses, ref m_nameToIndex, ref m_boneToIndex);
				m_allBonesNative = new TransformAccessArray(m_allBones);
				m_initiated = true;
			}
		}

		private void OnDestroy()
		{
			if (!m_initiated)
			{
				return;
			}
			foreach (KeyValuePair<int, Contexto> contexto in m_contextos)
			{
				contexto.Value?.Dispose();
			}
			m_allBindPoses.Dispose();
			m_allBonesNative.Dispose();
		}

		public int IndexDeBoneEnSkeletonGeneral(string Name)
		{
			if (m_nameToIndex.TryGetValue(Name, out var value))
			{
				return value;
			}
			return -1;
		}

		public int IndexDeBoneEnSkeletonGeneral(Transform bone)
		{
			if (m_boneToIndex.TryGetValue(bone, out var value))
			{
				return value;
			}
			return -1;
		}

		private Contexto GetContexto(SkeletonContexto c)
		{
			if (!m_contextos.TryGetValue(c, out var value))
			{
				value = new Contexto(c);
				value.Init(m_allBones, m_allBindPoses);
				m_contextos.Add(c, value);
			}
			return value;
		}

		public JobHandle SelectCurrentDeformMatrices(SkeletonContexto contexto, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
		{
			if (!m_initiated)
			{
				return dependsOn;
			}
			return GetContexto(contexto).SelectCurrentDeformMatrices(m_allBonesNative, selected, ref result, dependsOn);
		}

		public JobHandle SelectCurrentLocalToWorldMatrices(SkeletonContexto contexto, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, JobHandle dependsOn = default(JobHandle))
		{
			if (!m_initiated)
			{
				return dependsOn;
			}
			return GetContexto(contexto).SelectCurrentLocalToWorldMatrices(m_allBonesNative, selected, ref result, dependsOn);
		}

		public JobHandle SelectCurrentDeformMatrices(SkeletonContexto contexto, NativeArray<int>.ReadOnly selected, ref NativeArray<float4x4> result, NativeReference<float4x4>.ReadOnly meshLocalToWorld, JobHandle dependsOn = default(JobHandle))
		{
			if (!m_initiated)
			{
				return dependsOn;
			}
			return GetContexto(contexto).SelectCurrentDeformMatrices(m_allBonesNative, selected, ref result, meshLocalToWorld, dependsOn);
		}

		public NativeArray<int> MeshBoneToAllBonesGenerator(Allocator allocator, IMeshSkeleton meshSkeleton)
		{
			if (!meshSkeleton.isInitiated)
			{
				throw new NotSupportedException();
			}
			NativeArray<int> result = new NativeArray<int>(meshSkeleton.bones.Count, allocator, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < meshSkeleton.bones.Count; i++)
			{
				result[i] = IndexDeBoneEnSkeletonGeneral(meshSkeleton.bones[i].name);
			}
			return result;
		}

		string ISkeletonGeneral.name => base.name;
	}
}
