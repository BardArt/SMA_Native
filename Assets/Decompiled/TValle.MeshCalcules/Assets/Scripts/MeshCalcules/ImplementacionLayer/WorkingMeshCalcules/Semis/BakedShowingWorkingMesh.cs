using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis.Abstracts;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis
{
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public class BakedShowingWorkingMesh : BaseWorkingMeshSemiWritable
	{
		public SkinnedMeshRenderer target;

		private MeshFilter m_filter;

		private MeshRenderer m_renderer;

		protected override ISkeletonGeneral ObtenerSkeleton()
		{
			return target.rootBone.GetComponentInParent<ISkeletonGeneral>();
		}

		protected override IMeshSkeleton ObtenerMeshSkeleton()
		{
			return target.transform.GetComponent<IMeshSkeleton>();
		}

		protected override Mesh ObtenerMeshOriginal()
		{
			return target.sharedMesh;
		}

		protected override IAllShapeKeys ObtenerOpcionalAllShapeKeys()
		{
			return target.rootBone.GetComponentInParent<IAllShapeKeys>();
		}

		protected override bool IsVisible()
		{
			return m_renderer.isVisible;
		}

		protected override Transform ObtenerMeshTransform()
		{
			return target.transform;
		}

		protected override void Initiating()
		{
			base.Initiating();
			m_filter = GetComponent<MeshFilter>();
			m_renderer = GetComponent<MeshRenderer>();
			m_filter.sharedMesh = base.workingMesh;
			Material[] array = new Material[base.workingMesh.subMeshCount];
			Material[] sharedMaterials = target.sharedMaterials;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				array[i] = sharedMaterials[i];
			}
			m_renderer.sharedMaterials = array;
		}

		protected override void OnDestroy()
		{
			m_filter.sharedMesh = null;
			base.OnDestroy();
		}
	}
}
