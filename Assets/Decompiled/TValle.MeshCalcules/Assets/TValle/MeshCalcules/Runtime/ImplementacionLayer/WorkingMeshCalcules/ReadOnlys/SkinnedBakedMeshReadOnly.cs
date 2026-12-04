using Assets.Scripts.MeshCalcules;
using Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules.ReadOnlys.Abstracts;
using Assets.TValle.MeshCalcules.Runtime.V2;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules.ReadOnlys
{
	[RequireComponent(typeof(SkinnedMeshRenderer))]
	public class SkinnedBakedMeshReadOnly : BaseSkinnedBakedMeshReadOnly, IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh
	{
		private SkinnedMeshRenderer m_SkinnedMeshRenderer;

		protected override SkinnedMeshRenderer skinnedMeshRenderer => m_SkinnedMeshRenderer;

		protected override Mesh ObtenerMeshOriginal()
		{
			return m_SkinnedMeshRenderer.sharedMesh;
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

		protected override IAllShapeKeys ObtenerOpcionalAllShapeKeys()
		{
			return m_SkinnedMeshRenderer.rootBone.GetComponentInParent<IAllShapeKeys>();
		}

		protected override bool IsVisible()
		{
			return m_SkinnedMeshRenderer.isVisible;
		}

		protected override void PreInitiating()
		{
			m_SkinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
		}

		protected override void Initiating()
		{
		}

		protected override void OnDestroy()
		{
			if (m_SkinnedMeshRenderer != null)
			{
				m_SkinnedMeshRenderer.sharedMesh = base.originalMesh;
			}
			base.OnDestroy();
		}
	}
}
