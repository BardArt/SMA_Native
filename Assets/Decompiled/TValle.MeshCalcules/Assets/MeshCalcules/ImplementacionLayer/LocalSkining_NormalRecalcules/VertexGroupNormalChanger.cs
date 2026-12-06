using System;
using System.Collections;
using Assets.Scripts.MeshCalcules;
using Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining;
using Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.MeshCalcules.ImplementacionLayer.LocalSkining_NormalRecalcules
{
	[RequireComponent(typeof(IVertexGroupSkinner))]
	[RequireComponent(typeof(IVertexGroupNormalRecalculator))]
	public class VertexGroupNormalChanger : MonoBehaviour
	{
		[Serializable]
		public class ConfigDeBone
		{
			public bool usarPosicion;

			public bool usarRotacion;

			public bool usarScala;

			public TipoDePartialPositionSync tipoDeUsoDePosicion;

			public TipoDePartialRotationSync tipoDeUsoDeRotacion;

			public TipoDePartialScaleSync tipoDeUsoDeScale;
		}

		[Serializable]
		public class ConfigDeUserBone : ConfigDeBone
		{
			public bool usarParentBone;
		}

		public bool overrideVertices;

		[Header("hace modificaciones en el mesh SOLO si las matrices de los bones especificos cambiaron")]
		public bool soloSiMatrixCambiaron = true;

		[Header("hace modificaciones en el mesh SOLO si es visible")]
		public bool soloSiEsVisible = true;

		[Header("hace modificaciones en el mesh SOLO si estos otros van a actualizar")]
		public VertexGroupNormalChanger[] soloSiOtrosActualizaran;

		[NonSerialized]
		private bool m_hacerModificaciones;

		[Header("Config Semi Parent Bone")]
		public ConfigDeBone semiBoneConfig = new ConfigDeBone();

		[Header("Config User Bones")]
		public ConfigDeUserBone[] UserBonesConfig = new ConfigDeUserBone[0];

		private IWorkingMeshSemiWritable m_IWorkingMesh;

		private IVertexGroupSkinner m_ILocalVertexSkinner;

		private IVertexGroupNormalRecalculator m_IVertexGroupNormalRecalculator;

		private NativeArray<int> indexesInMeshResult;

		private NativeArray<float3> verticesInMeshSpaceResult;

		private bool m_init;

		private JobHandle? m_lastJob;

		private NativeArray<bool3> m_semiUsosConfig;

		private NativeArray<int3> m_semiTiposDeUsosConfig;

		private NativeArray<bool3> m_UsosConfig;

		private NativeArray<int3> m_TiposDeUsosConfig;

		private NativeArray<bool> m_usosDeUserParents;

		private NativeArray<bool> m_anyMatrixChanged;

		public bool initiated => m_init;

		public EntityId instanceID => GetEntityId();

		private void Awake()
		{
			m_ILocalVertexSkinner = GetComponent<IVertexGroupSkinner>();
			m_IVertexGroupNormalRecalculator = GetComponent<IVertexGroupNormalRecalculator>();
			m_IWorkingMesh = GetComponentInParent<IWorkingMeshSemiWritable>();
			if (m_IVertexGroupNormalRecalculator == null)
			{
				throw new ArgumentNullException("m_IVertexGroupNormalRecalculator", "m_IVertexGroupNormalRecalculator null reference.");
			}
			if (m_ILocalVertexSkinner == null)
			{
				throw new ArgumentNullException("m_ILocalVertexSkinner", "m_ILocalVertexSkinner null reference.");
			}
			if (m_IWorkingMesh == null)
			{
				throw new ArgumentNullException("m_IWorkingMesh", "m_IWorkingMesh null reference.");
			}
		}

		private IEnumerator Start()
		{
			if (m_ILocalVertexSkinner != null)
			{
				while (!m_ILocalVertexSkinner.initiated)
				{
					yield return null;
				}
			}
			while (!m_IVertexGroupNormalRecalculator.initiated)
			{
				yield return null;
			}
			indexesInMeshResult = new NativeArray<int>(m_IVertexGroupNormalRecalculator.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			verticesInMeshSpaceResult = new NativeArray<float3>(m_IVertexGroupNormalRecalculator.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_semiUsosConfig = new NativeArray<bool3>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_semiTiposDeUsosConfig = new NativeArray<int3>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_UsosConfig = new NativeArray<bool3>(UserBonesConfig.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_TiposDeUsosConfig = new NativeArray<int3>(UserBonesConfig.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_usosDeUserParents = new NativeArray<bool>(UserBonesConfig.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_anyMatrixChanged = new NativeArray<bool>(1, Allocator.Persistent);
			m_init = true;
		}

		private void OnDestroy()
		{
			if (m_anyMatrixChanged.IsCreated)
			{
				m_anyMatrixChanged.Dispose();
			}
			if (indexesInMeshResult.IsCreated)
			{
				indexesInMeshResult.Dispose();
			}
			if (verticesInMeshSpaceResult.IsCreated)
			{
				verticesInMeshSpaceResult.Dispose();
			}
			if (m_semiUsosConfig.IsCreated)
			{
				m_semiUsosConfig.Dispose();
			}
			if (m_semiTiposDeUsosConfig.IsCreated)
			{
				m_semiTiposDeUsosConfig.Dispose();
			}
			if (m_UsosConfig.IsCreated)
			{
				m_UsosConfig.Dispose();
			}
			if (m_TiposDeUsosConfig.IsCreated)
			{
				m_TiposDeUsosConfig.Dispose();
			}
			if (m_usosDeUserParents.IsCreated)
			{
				m_usosDeUserParents.Dispose();
			}
		}

		private void Update()
		{
		}

		private void UpdateUsos()
		{
			m_semiUsosConfig[0] = new bool3(semiBoneConfig.usarPosicion, semiBoneConfig.usarRotacion, semiBoneConfig.usarScala);
			m_semiTiposDeUsosConfig[0] = new int3((int)semiBoneConfig.tipoDeUsoDePosicion, (int)semiBoneConfig.tipoDeUsoDeRotacion, (int)semiBoneConfig.tipoDeUsoDeScale);
			for (int i = 0; i < UserBonesConfig.Length; i++)
			{
				ConfigDeUserBone configDeUserBone = UserBonesConfig[i];
				m_UsosConfig[i] = new bool3(configDeUserBone.usarPosicion, configDeUserBone.usarRotacion, configDeUserBone.usarScala);
				m_TiposDeUsosConfig[i] = new int3((int)configDeUserBone.tipoDeUsoDePosicion, (int)configDeUserBone.tipoDeUsoDeRotacion, (int)configDeUserBone.tipoDeUsoDeScale);
				m_usosDeUserParents[i] = configDeUserBone.usarParentBone;
			}
		}

		[Obsolete("", true)]
		public JobHandle Schedule(JobHandle dependsOn = default(JobHandle))
		{
			if (m_init)
			{
				if (!m_IWorkingMesh.isInitiated)
				{
					return dependsOn;
				}
				if (!m_ILocalVertexSkinner.initiated)
				{
					return dependsOn;
				}
				m_lastJob?.Complete();
				m_lastJob = null;
				UpdateUsos();
				m_lastJob = m_ILocalVertexSkinner.UpdatePoses(m_semiUsosConfig, m_UsosConfig, m_usosDeUserParents, m_semiTiposDeUsosConfig, m_TiposDeUsosConfig, ref m_anyMatrixChanged, default(JobHandle));
				m_lastJob = m_ILocalVertexSkinner.Skin(ref indexesInMeshResult, ref verticesInMeshSpaceResult, m_lastJob.Value);
				m_lastJob = m_IVertexGroupNormalRecalculator.InyectVertexWithLayout(ref verticesInMeshSpaceResult, m_lastJob.Value);
				m_lastJob = m_IVertexGroupNormalRecalculator.RecalculeAndInyect(m_lastJob.Value);
				if (overrideVertices)
				{
					m_lastJob = m_IWorkingMesh.OverrideVerticesJobed(ref indexesInMeshResult, ref verticesInMeshSpaceResult, m_lastJob.Value);
				}
				return m_lastJob.Value;
			}
			return dependsOn;
		}

		public bool CheckVaAHacerModificaciones()
		{
			m_lastJob?.Complete();
			m_lastJob = null;
			bool num = !soloSiEsVisible || m_IWorkingMesh == null || m_IWorkingMesh.isVisible;
			bool flag = !soloSiMatrixCambiaron || !m_anyMatrixChanged.IsCreated || (m_anyMatrixChanged[0] ? true : false);
			return num && flag;
		}

		private bool CheckSiOtrosHacerModificaciones()
		{
			if (soloSiOtrosActualizaran == null || soloSiOtrosActualizaran.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < soloSiOtrosActualizaran.Length; i++)
			{
				if (soloSiOtrosActualizaran[i]?.CheckVaAHacerModificaciones() == true)
				{
					return true;
				}
			}
			return false;
		}

		public void UpdatePoses()
		{
			if (m_init && m_IWorkingMesh.isInitiated && m_ILocalVertexSkinner.initiated)
			{
				m_lastJob?.Complete();
				m_lastJob = null;
				UpdateUsos();
				m_lastJob = m_ILocalVertexSkinner.UpdatePoses(m_semiUsosConfig, m_UsosConfig, m_usosDeUserParents, m_semiTiposDeUsosConfig, m_TiposDeUsosConfig, ref m_anyMatrixChanged, default(JobHandle));
			}
		}

		public void DoSkin()
		{
			if (m_init && m_IWorkingMesh.isInitiated && m_ILocalVertexSkinner.initiated)
			{
				m_lastJob?.Complete();
				m_lastJob = null;
				m_hacerModificaciones = CheckVaAHacerModificaciones() || CheckSiOtrosHacerModificaciones();
				if (m_hacerModificaciones)
				{
					m_lastJob = m_ILocalVertexSkinner.Skin(ref indexesInMeshResult, ref verticesInMeshSpaceResult, default(JobHandle));
				}
			}
		}

		public void RecalculateNormalsAndInyect()
		{
			if (m_hacerModificaciones && m_init && m_IWorkingMesh.isInitiated && m_ILocalVertexSkinner.initiated)
			{
				m_lastJob?.Complete();
				m_lastJob = null;
				m_lastJob = m_IVertexGroupNormalRecalculator.InyectVertexWithLayout(ref verticesInMeshSpaceResult, default(JobHandle));
				m_lastJob = m_IVertexGroupNormalRecalculator.RecalculeAndInyect(m_lastJob.Value);
			}
		}

		public void DoOverrideVertices()
		{
			if (overrideVertices && m_hacerModificaciones && m_init && m_IWorkingMesh.isInitiated && m_ILocalVertexSkinner.initiated)
			{
				m_lastJob?.Complete();
				m_lastJob = null;
				m_lastJob = m_IWorkingMesh.OverrideVerticesJobed(ref indexesInMeshResult, ref verticesInMeshSpaceResult, default(JobHandle));
			}
		}

		public void CompleteAll()
		{
			m_lastJob?.Complete();
			m_lastJob = null;
		}
	}
}
