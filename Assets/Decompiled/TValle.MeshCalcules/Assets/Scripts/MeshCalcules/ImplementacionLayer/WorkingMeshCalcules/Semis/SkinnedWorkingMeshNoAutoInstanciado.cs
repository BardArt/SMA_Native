using System;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis.Abstracts;
using Assets.TValle.MeshCalcules.Runtime.V2;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis
{
	[RequireComponent(typeof(SkinnedMeshRenderer))]
	public class SkinnedWorkingMeshNoAutoInstanciado : BaseWorkingMeshSemiWritable, IUnmaganedWorkingMesh, IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh
	{
		[SerializeField]
		private Mesh m_meshAsset;

		private SkinnedMeshRenderer m_SkinnedMeshRenderer;

		public void SetWorkingMesh(Mesh unmaganedWorkingMesh)
		{
			if (base.isInitiated)
			{
				throw new NotSupportedException("el working mesh ya ha sido inicializado");
			}
			_ = Application.isEditor;
			m_workingMesh = unmaganedWorkingMesh;
		}

		public void SetMeshAsset(Mesh meshAsset)
		{
			if (base.isInitiated)
			{
				throw new NotSupportedException();
			}
			m_meshAsset = meshAsset;
		}

		protected override Mesh ObtenerMeshOriginal()
		{
			if (m_meshAsset == null)
			{
				throw new ArgumentNullException("m_meshAsset", "m_meshAsset null reference.");
			}
			return m_meshAsset;
		}

		protected override Transform ObtenerMeshTransform()
		{
			return m_SkinnedMeshRenderer.transform;
		}

		protected override ISkeletonGeneral ObtenerSkeleton()
		{
			return m_SkinnedMeshRenderer.rootBone.GetComponentInParent<ISkeletonGeneral>();
		}

		protected override IMeshSkeleton ObtenerMeshSkeleton()
		{
			return m_SkinnedMeshRenderer.GetComponent<IMeshSkeleton>();
		}

		protected override bool IsVisible()
		{
			return m_SkinnedMeshRenderer.isVisible;
		}

		protected override void PreInitiating()
		{
			m_SkinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
			m_workingMesh = m_SkinnedMeshRenderer.sharedMesh;
			base.PreInitiating();
		}

		protected override IAllShapeKeys ObtenerOpcionalAllShapeKeys()
		{
			return m_SkinnedMeshRenderer.rootBone.GetComponentInParent<IAllShapeKeys>();
		}
	}
}
