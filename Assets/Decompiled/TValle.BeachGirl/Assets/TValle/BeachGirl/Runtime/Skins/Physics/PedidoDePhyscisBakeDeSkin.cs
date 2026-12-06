using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Kalagaan;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.TValle.BeachGirl.Runtime.Skins.Physics
{
	public sealed class PedidoDePhyscisBakeDeSkin : CustomUpdatedMonobehaviourBase, IColliderBakerUserListiner
	{
		private enum BakeState
		{
			None,
			BakingCPU,
			BakingGPU,
			BakingGPUProcessing,
			BakingGPUFinnish,
			Cooking
		}

		private class CurrentVertex
		{
			public int id;

			public SkinnedMeshRenderer renderer;

			public Mesh workingMesh;

			public PedidoDePhyscisBakeDeSkin pedido;

			public NativeArray<Vector3> skinnedVertices;

			public NativeArray<Vector3> skinnedNormals;

			public NativeArray<Vector4> skinnedTangents;

			public int[] triangles;

			public CurrentVertex(Skin owner, Mesh WorkingMesh, PedidoDePhyscisBakeDeSkin Pedido)
			{
				workingMesh = WorkingMesh;
				renderer = owner.skinnedMeshRenderer;
				pedido = Pedido;
				triangles = WorkingMesh.triangles;
				skinnedVertices = new NativeArray<Vector3>(owner.skinnedMeshRenderer.sharedMesh.vertexCount, Allocator.Persistent);
				skinnedNormals = new NativeArray<Vector3>(owner.skinnedMeshRenderer.sharedMesh.vertexCount, Allocator.Persistent);
				skinnedTangents = new NativeArray<Vector4>(owner.skinnedMeshRenderer.sharedMesh.vertexCount, Allocator.Persistent);
			}

			public void Refresh(int currentID)
			{
				if (currentID != id)
				{
					id = currentID;
					using Mesh.MeshDataArray meshDataArray = Mesh.AcquireReadOnlyMeshData(workingMesh);
					Mesh.MeshData meshData = meshDataArray[0];
					meshData.GetVertices(skinnedVertices);
					meshData.GetNormals(skinnedNormals);
					meshData.GetTangents(skinnedTangents);
				}
			}

			public void Dispose()
			{
				if (skinnedVertices.IsCreated)
				{
					skinnedVertices.Dispose();
				}
				if (skinnedNormals.IsCreated)
				{
					skinnedNormals.Dispose();
				}
				if (skinnedTangents.IsCreated)
				{
					skinnedTangents.Dispose();
				}
			}
		}

		public interface IUser
		{
			void OnCooked(Mesh mesh, MeshCollider collider, object extraData, Skin cooked, PedidoDePhyscisBakeDeSkin sender);
		}

		private delegate void UpdateComputeShaderArrayHandler(ref ComputeShader cs);

		[SerializeField]
		[ReadOnlyUI]
		private GlobalUpdater.UpdateType m_ClearEvent = GlobalUpdater.UpdateType.beforeFixedUpdates3;

		public bool letMeshColliderEnabled;

		private CurrentVertex m_CurrentVertex;

		[SerializeField]
		[ReadOnlyUI]
		private Skin m_owner;

		[SerializeField]
		[ReadOnlyUI]
		private Mesh m_Mesh;

		[SerializeField]
		[ReadOnlyUI]
		private EntityId m_meshID;

		[SerializeField]
		[ReadOnlyUI]
		private MeshCollider m_MeshCollider;

		[SerializeField]
		[ReadOnlyUI]
		private IMeshColliderBaker m_Baker;

		[ReadOnlyUI]
		[SerializeField]
		private int m_id;

		[ReadOnlyUI]
		[SerializeField]
		private BakeState m_BakeState;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_failed;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_flagToAfterCookClean;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_GpuBakeMeshInitialized;

		[SerializeReference]
		private List<IUser> m_IUsers = new List<IUser>();

		[SerializeField]
		private List<object> m_IUsersData = new List<object>();

		[ReadOnlyUI]
		[SerializeField]
		private bool m_canGpuBakeMesh;

		[ReadOnlyUI]
		[SerializeField]
		private VertExmotionBase m_VertExmotionBase;

		private ComputeShader m_csBake;

		private int m_bakeKernel;

		private ComputeBuffer m_vertexBuff;

		private ComputeBuffer m_normalBuff;

		private ComputeBuffer m_tangentBuff;

		private ComputeBuffer m_colorBuff;

		private NativeArray<Vector3> m_bakedVertices;

		private NativeArray<Vector3> m_bakedNormals;

		private NativeArray<Vector4> m_bakedTangents;

		private NativeArray<Color> m_bakedColors;

		private UpdateComputeShaderArrayHandler UpdateComputeShaderArrayDelegate;

		private Coroutine m_GpuBakingCoroutine;

		public override GlobalUpdater.UpdateType? updateEvent1 => m_ClearEvent;

		public Skin owner => m_owner;

		public int id => m_id;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
		}

		public void Init(Skin Owner, bool afterPhyscis)
		{
			InitGpuBaking(Owner);
			m_owner = Owner;
			base.gameObject.layer = ConfiguracionGlobal.layersStatic.ignoreAll;
			IMeshColliderBaker baker;
			if (!afterPhyscis)
			{
				IMeshColliderBaker meshColliderBaker = base.gameObject.AddComponent<ColliderBakerLowPriorityUser>();
				baker = meshColliderBaker;
			}
			else
			{
				IMeshColliderBaker meshColliderBaker = base.gameObject.AddComponent<ColliderBakerAfterPhysicsLowPriorityUser>();
				baker = meshColliderBaker;
			}
			m_Baker = baker;
			m_Baker.enabled = false;
			if (!afterPhyscis)
			{
				m_ClearEvent = GlobalUpdater.UpdateType.meshUpdate2;
				ReSubscribeToGlobalUpdater();
			}
			m_MeshCollider = this.GetComponentNotNull<MeshCollider>();
			m_MeshCollider.enabled = false;
			m_Mesh = UnityEngine.Object.Instantiate(Owner.skinnedMeshRenderer.sharedMesh);
			m_Mesh.MarkDynamic();
			m_meshID = m_Mesh.GetEntityId();
			m_CurrentVertex = new CurrentVertex(Owner, m_Mesh, this);
			Initialize();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_CurrentVertex?.Dispose();
			AfterCookClean();
			if ((bool)m_Mesh)
			{
				UnityEngine.Object.Destroy(m_Mesh);
			}
			if ((bool)m_MeshCollider)
			{
				UnityEngine.Object.Destroy(m_MeshCollider);
			}
			DestroyGpuBaking();
		}

		public void Cook(IUser user, bool gpu, object extradata)
		{
			if (!m_canGpuBakeMesh)
			{
				gpu = false;
			}
			if (user != null)
			{
				m_IUsers.Add(user);
				m_IUsersData.Add(extradata);
			}
			if (m_BakeState == BakeState.None)
			{
				m_failed = false;
				m_id = Time.frameCount;
				m_MeshCollider.enabled = true;
				m_Baker.enabled = true;
				m_BakeState = ((!gpu) ? BakeState.BakingCPU : BakeState.BakingGPU);
			}
		}

		private void AfterCookClean()
		{
			m_IUsers.Clear();
			m_IUsersData.Clear();
			m_Baker.enabled = false;
			if (letMeshColliderEnabled)
			{
				m_MeshCollider.enabled = false;
			}
			m_BakeState = BakeState.None;
		}

		void IColliderBakerUserListiner.Scheduling(bool firstSchedulingForUser, out EntityId meshID, out bool convex, out bool doColliderBake)
		{
			meshID = m_meshID;
			convex = false;
			if (m_BakeState == BakeState.BakingCPU)
			{
				Bake(useScale: true);
				doColliderBake = true;
				m_BakeState = BakeState.Cooking;
			}
			else if (m_BakeState == BakeState.BakingGPU)
			{
				Bake(useScale: true);
				if (m_GpuBakingCoroutine != null)
				{
					Debug.LogError("multiple  m_GpuBakingCoroutine se estan ejecutando");
					StopCoroutine(m_GpuBakingCoroutine);
				}
				doColliderBake = false;
				m_BakeState = BakeState.BakingGPUProcessing;
				m_GpuBakingCoroutine = StartCoroutine(GpuBakeMeshAsync(OnGpuBaked));
			}
			else if (m_BakeState == BakeState.BakingGPUProcessing)
			{
				doColliderBake = false;
				m_BakeState = BakeState.BakingGPUProcessing;
			}
			else if (m_BakeState == BakeState.BakingGPUFinnish)
			{
				doColliderBake = true;
				m_BakeState = BakeState.Cooking;
			}
			else
			{
				Debug.LogException(new ArgumentOutOfRangeException(), this);
				doColliderBake = false;
			}
			void Bake(bool useScale)
			{
				if (useScale)
				{
					if (!m_owner.skinnedMeshRenderer.transform.localScale.Escala().AlmostEqualV2(1f))
					{
						m_owner.skinnedMeshRenderer.BakeMesh(m_Mesh, useScale: true);
						m_Mesh.RecalculateNormals();
						m_Mesh.RecalculateTangents();
					}
					else
					{
						m_owner.skinnedMeshRenderer.BakeMesh(m_Mesh, useScale: true);
					}
				}
				else
				{
					m_owner.skinnedMeshRenderer.BakeMesh(m_Mesh);
				}
			}
		}

		private void OnGpuBaked(bool exito)
		{
			m_GpuBakingCoroutine = null;
			if (!exito)
			{
				Debug.LogError("Cooking mesh failed, restarting using BakingCPU");
				m_failed = true;
				m_BakeState = BakeState.BakingCPU;
			}
			else
			{
				m_BakeState = BakeState.BakingGPUFinnish;
			}
		}

		void IColliderBakerUserListiner.Completed(bool didBake)
		{
			if (base.isDestroyed || !didBake)
			{
				return;
			}
			m_MeshCollider.sharedMesh = m_Mesh;
			if (m_MeshCollider.bounds.extents == Vector3.zero && m_MeshCollider.attachedRigidbody == null)
			{
				Debug.LogError("Cooking mesh collider failed, restarting using BakingCPU");
				m_failed = true;
				m_BakeState = BakeState.BakingCPU;
				return;
			}
			m_BakeState = BakeState.None;
			for (int i = 0; i < m_IUsers.Count; i++)
			{
				m_IUsers[i].OnCooked(m_Mesh, m_MeshCollider, m_IUsersData[i], m_owner, this);
			}
			m_flagToAfterCookClean = true;
			m_owner.OnCooked(this);
		}

		public override void OnUpdateEvent1()
		{
			if (m_flagToAfterCookClean)
			{
				AfterCookClean();
				m_flagToAfterCookClean = false;
			}
		}

		public bool TriangleIndexIsValid(int triangleIndex)
		{
			if (triangleIndex >= 0)
			{
				return m_CurrentVertex.triangles.ContieneIndex(triangleIndex * 3 + 2);
			}
			return false;
		}

		public void GetWorldVerticesOfTriangle(int triangleIndex, out int vertexIndex0, out int vertexIndex1, out int vertexIndex2, out Vector3 vertex0, out Vector3 vertex1, out Vector3 vertex2, out Vector3 wVertex0, out Vector3 wVertex1, out Vector3 wVertex2)
		{
			m_CurrentVertex.Refresh(m_id);
			int num = triangleIndex * 3;
			try
			{
				vertexIndex0 = m_CurrentVertex.triangles[num];
				vertexIndex1 = m_CurrentVertex.triangles[num + 1];
				vertexIndex2 = m_CurrentVertex.triangles[num + 2];
			}
			catch (Exception ex)
			{
				Debug.LogError("Indice Fuera de Range: " + triangleIndex + ", en Skin: " + owner.name);
				throw ex;
			}
			vertex0 = m_CurrentVertex.skinnedVertices[vertexIndex0];
			vertex1 = m_CurrentVertex.skinnedVertices[vertexIndex1];
			vertex2 = m_CurrentVertex.skinnedVertices[vertexIndex2];
			Transform transform = m_CurrentVertex.renderer.transform;
			wVertex0 = transform.TransformPoint(vertex0);
			wVertex1 = transform.TransformPoint(vertex1);
			wVertex2 = transform.TransformPoint(vertex2);
		}

		public void GetWorldVerticesOfTriangle(int triangleIndex, out int vertexIndex0, out int vertexIndex1, out int vertexIndex2, out Vector3 vertex0, out Vector3 vertex1, out Vector3 vertex2, out Vector3 normal0, out Vector3 normal1, out Vector3 normal2, out Vector3 tangent0, out Vector3 tangent1, out Vector3 tangent2, out Vector3 wVertex0, out Vector3 wVertex1, out Vector3 wVertex2, out Vector3 wNormal0, out Vector3 wNormal1, out Vector3 wNormal2, out Vector3 wTangent0, out Vector3 wTangent1, out Vector3 wTangent2)
		{
			m_CurrentVertex.Refresh(m_id);
			int num = triangleIndex * 3;
			try
			{
				vertexIndex0 = m_CurrentVertex.triangles[num];
				vertexIndex1 = m_CurrentVertex.triangles[num + 1];
				vertexIndex2 = m_CurrentVertex.triangles[num + 2];
			}
			catch (Exception ex)
			{
				Debug.LogError("Indice Fuera de Range: " + triangleIndex + ", en Skin: " + owner.name);
				throw ex;
			}
			vertex0 = m_CurrentVertex.skinnedVertices[vertexIndex0];
			vertex1 = m_CurrentVertex.skinnedVertices[vertexIndex1];
			vertex2 = m_CurrentVertex.skinnedVertices[vertexIndex2];
			normal0 = m_CurrentVertex.skinnedNormals[vertexIndex0];
			normal1 = m_CurrentVertex.skinnedNormals[vertexIndex1];
			normal2 = m_CurrentVertex.skinnedNormals[vertexIndex2];
			tangent0 = m_CurrentVertex.skinnedTangents[vertexIndex0];
			tangent1 = m_CurrentVertex.skinnedTangents[vertexIndex1];
			tangent2 = m_CurrentVertex.skinnedTangents[vertexIndex2];
			Transform transform = m_CurrentVertex.renderer.transform;
			wVertex0 = transform.TransformPoint(vertex0);
			wVertex1 = transform.TransformPoint(vertex1);
			wVertex2 = transform.TransformPoint(vertex2);
			wNormal0 = transform.TransformDirection(normal0);
			wNormal1 = transform.TransformDirection(normal1);
			wNormal2 = transform.TransformDirection(normal2);
			wTangent0 = transform.TransformDirection(tangent0);
			wTangent1 = transform.TransformDirection(tangent1);
			wTangent2 = transform.TransformDirection(tangent2);
		}

		private static void ReleaseBuffer(ref ComputeBuffer Buffer)
		{
			if (Buffer != null)
			{
				Buffer.Release();
			}
			Buffer = null;
		}

		private void InitGpuBaking(Skin Owner)
		{
			m_VertExmotionBase = Owner.GetComponent<VertExmotionBase>();
			m_canGpuBakeMesh = m_VertExmotionBase != null;
			if (m_canGpuBakeMesh)
			{
				MethodInfo method = typeof(VertExmotionBase).GetMethod("UpdateComputeShaderArray", BindingFlags.Instance | BindingFlags.NonPublic);
				UpdateComputeShaderArrayDelegate = (UpdateComputeShaderArrayHandler)Delegate.CreateDelegate(typeof(UpdateComputeShaderArrayHandler), m_VertExmotionBase, method);
			}
		}

		private void DestroyGpuBaking()
		{
			if (m_GpuBakingCoroutine != null)
			{
				StopCoroutine(m_GpuBakingCoroutine);
			}
			m_GpuBakingCoroutine = null;
			ReleaseBuffer(ref m_vertexBuff);
			ReleaseBuffer(ref m_normalBuff);
			ReleaseBuffer(ref m_tangentBuff);
			ReleaseBuffer(ref m_colorBuff);
			if (m_bakedVertices.IsCreated)
			{
				m_bakedVertices.Dispose();
			}
			if (m_bakedNormals.IsCreated)
			{
				m_bakedNormals.Dispose();
			}
			if (m_bakedTangents.IsCreated)
			{
				m_bakedTangents.Dispose();
			}
			if (m_bakedColors.IsCreated)
			{
				m_bakedColors.Dispose();
			}
		}

		private void GpuBakeMeshInit()
		{
			if (m_csBake == null)
			{
				m_csBake = UnityEngine.Object.Instantiate(Resources.Load<ComputeShader>("VertExmotionBakeMesh"));
			}
			if (m_csBake != null)
			{
				m_bakeKernel = m_csBake.FindKernel("CSMain");
			}
			if (m_vertexBuff == null)
			{
				DestroyGpuBaking();
				m_bakedVertices = new NativeArray<Vector3>(m_Mesh.vertexCount, Allocator.Persistent);
				m_bakedNormals = new NativeArray<Vector3>(m_Mesh.vertexCount, Allocator.Persistent);
				m_bakedTangents = new NativeArray<Vector4>(m_Mesh.vertexCount, Allocator.Persistent);
				m_bakedColors = new NativeArray<Color>(m_Mesh.vertexCount, Allocator.Persistent);
				m_vertexBuff = new ComputeBuffer(m_Mesh.vertexCount, Marshal.SizeOf(typeof(Vector3)));
				m_normalBuff = new ComputeBuffer(m_Mesh.vertexCount, Marshal.SizeOf(typeof(Vector3)));
				m_tangentBuff = new ComputeBuffer(m_Mesh.vertexCount, Marshal.SizeOf(typeof(Vector4)));
				m_colorBuff = new ComputeBuffer(m_Mesh.vertexCount, Marshal.SizeOf(typeof(Color)));
				m_csBake.SetBuffer(m_bakeKernel, "_vertexBuf", m_vertexBuff);
				m_csBake.SetBuffer(m_bakeKernel, "_normalBuf", m_normalBuff);
				m_csBake.SetBuffer(m_bakeKernel, "_tangentBuf", m_tangentBuff);
				m_csBake.SetBuffer(m_bakeKernel, "_colorBuf", m_colorBuff);
			}
			m_GpuBakeMeshInitialized = true;
		}

		private IEnumerator GpuBakeMeshAsync(Action<bool> onComplete)
		{
			if (!SystemInfo.supportsComputeShaders)
			{
				Debug.LogError("System doesn't support Compute shaders");
				yield break;
			}
			if (!m_GpuBakeMeshInitialized)
			{
				GpuBakeMeshInit();
			}
			if (m_csBake == null)
			{
				Debug.LogError("'VertExmotionBakeMesh.compute' not found");
				yield break;
			}
			m_VertExmotionBase.UpdateShaders();
			UpdateComputeShaderArrayDelegate(ref m_csBake);
			using (Mesh.MeshDataArray meshDataArray = Mesh.AcquireReadOnlyMeshData(m_Mesh))
			{
				Mesh.MeshData meshData = meshDataArray[0];
				meshData.GetVertices(m_bakedVertices);
				meshData.GetNormals(m_bakedNormals);
				meshData.GetTangents(m_bakedTangents);
				meshData.GetColors(m_bakedColors);
			}
			m_vertexBuff.SetData(m_bakedVertices);
			m_normalBuff.SetData(m_bakedNormals);
			m_tangentBuff.SetData(m_bakedTangents);
			m_colorBuff.SetData(m_bakedColors);
			m_csBake.SetMatrix("_ObjectToWorld", m_VertExmotionBase.transform.localToWorldMatrix);
			m_csBake.SetMatrix("_WorldToObject", m_VertExmotionBase.transform.worldToLocalMatrix);
			m_csBake.Dispatch(m_bakeKernel, Mathf.CeilToInt((float)m_Mesh.vertexCount / 512f), 1, 1);
			AsyncGPUReadbackRequest vertexRequest = AsyncGPUReadback.RequestIntoNativeArray(ref m_bakedVertices, m_vertexBuff);
			AsyncGPUReadbackRequest normalRequest = AsyncGPUReadback.RequestIntoNativeArray(ref m_bakedNormals, m_normalBuff);
			yield return new WaitUntil(() => vertexRequest.done && normalRequest.done);
			if (vertexRequest.hasError || normalRequest.hasError)
			{
				Debug.LogError("GPU readback error");
				onComplete?.Invoke(obj: false);
			}
			else
			{
				m_Mesh.SetVertices(m_bakedVertices);
				m_Mesh.SetNormals(m_bakedNormals);
				onComplete?.Invoke(obj: true);
			}
		}

		private void GpuBakeMeshSync()
		{
			if (!SystemInfo.supportsComputeShaders)
			{
				Debug.LogError("System doesn't support Compute shaders");
				return;
			}
			if (!m_GpuBakeMeshInitialized)
			{
				GpuBakeMeshInit();
			}
			if (m_csBake == null)
			{
				Debug.LogError("'VertExmotionBakeMesh.compute' not found");
				return;
			}
			m_VertExmotionBase.UpdateShaders();
			UpdateComputeShaderArrayDelegate(ref m_csBake);
			Vector3[] vertices = m_Mesh.vertices;
			Vector3[] normals = m_Mesh.normals;
			Vector4[] tangents = m_Mesh.tangents;
			Color[] colors = m_Mesh.colors;
			m_vertexBuff.SetData(vertices);
			m_normalBuff.SetData(normals);
			m_tangentBuff.SetData(tangents);
			m_colorBuff.SetData(colors);
			m_csBake.SetMatrix("_ObjectToWorld", m_VertExmotionBase.transform.localToWorldMatrix);
			m_csBake.SetMatrix("_WorldToObject", m_VertExmotionBase.transform.worldToLocalMatrix);
			m_csBake.Dispatch(m_bakeKernel, Mathf.CeilToInt((float)m_Mesh.vertexCount / 512f), 1, 1);
			m_vertexBuff.GetData(vertices);
			m_normalBuff.GetData(normals);
			m_Mesh.vertices = vertices;
			m_Mesh.normals = normals;
		}
	}
}
