using System;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Writable.Abstracts;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Writable
{
	public class BakingWorkingMeshWritable : BaseWorkingMeshWritable
	{
		[Header("Puede ser UnPrefab")]
		public SkinnedMeshRenderer toBake;

		[Header("Para sacar la data de esqueleto y shapes")]
		public Animator dataSoruce;

		public bool becameAnimatorChild;

		protected override void PreInitiating()
		{
			if (toBake == null)
			{
				throw new ArgumentNullException("toBake", "toBake null reference.");
			}
			if (dataSoruce == null)
			{
				throw new ArgumentNullException("dataSoruce", "dataSoruce null reference.");
			}
			if (becameAnimatorChild)
			{
				base.transform.parent = dataSoruce.transform;
				base.transform.localPosition = default(Vector3);
				base.transform.localRotation = Quaternion.identity;
				base.transform.localScale = Vector3.one;
			}
			base.PreInitiating();
		}

		protected override bool IsVisible()
		{
			return false;
		}

		protected override ISkeletonGeneral ObtenerSkeleton()
		{
			return dataSoruce.GetComponentInChildren<ISkeletonGeneral>();
		}

		protected override IMeshSkeleton ObtenerMeshSkeleton()
		{
			return base.transform.GetComponent<IMeshSkeleton>();
		}

		protected override Mesh ObtenerMeshOriginal()
		{
			return toBake.sharedMesh;
		}

		protected override Transform ObtenerMeshTransform()
		{
			return base.transform;
		}

		protected override IAllShapeKeys ObtenerOpcionalAllShapeKeys()
		{
			return dataSoruce.GetComponentInChildren<IAllShapeKeys>();
		}
	}
}
