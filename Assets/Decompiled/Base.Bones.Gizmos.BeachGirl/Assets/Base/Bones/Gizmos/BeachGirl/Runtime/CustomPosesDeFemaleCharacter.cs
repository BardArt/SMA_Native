using System;
using System.Collections.Generic;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.BeachGirl.Runtime
{
	public class CustomPosesDeFemaleCharacter : CustomMonobehaviour
	{
		[Serializable]
		public class Slot
		{
			public PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode;

			public GizmosDeSkeleton gizmosDeSkeleton;

			public FollowFemaleCharBone followFemaleCharBone;
		}

		[SerializeField]
		private Slot slot0 = new Slot();

		[SerializeField]
		private Slot slot1 = new Slot();

		private IInteraccionesDeCharacterFemenino m_interacciones;

		[NonSerialized]
		private GizmosDeSkeleton[] m_GizmosDeSkeletons;

		public IInteraccionesDeCharacterFemenino interacciones => m_interacciones;

		public IReadOnlyList<GizmosDeSkeleton> gizmosDeSkeletons => m_GizmosDeSkeletons;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interacciones = this.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>();
			m_GizmosDeSkeletons = new GizmosDeSkeleton[2] { slot0.gizmosDeSkeleton, slot1.gizmosDeSkeleton };
		}

		private Slot ObtenerSlot(int interID)
		{
			if (interID == InteraccionPrimariaName.customA.GetInteractionID())
			{
				return slot0;
			}
			if (interID == InteraccionPrimariaName.customB.GetInteractionID())
			{
				return slot1;
			}
			throw new ArgumentOutOfRangeException(interID.ToString());
		}

		private Slot ObtenerCurrentSlot(out bool ejecutandose)
		{
			InteraccionPrimariaName interaccionPrimariaName = m_interacciones.ObtenerCurrentCustom(out ejecutandose);
			return interaccionPrimariaName switch
			{
				InteraccionPrimariaName.customA => slot0, 
				InteraccionPrimariaName.customB => slot1, 
				_ => throw new ArgumentOutOfRangeException(interaccionPrimariaName.ToString()), 
			};
		}

		private Slot ObtenerNextSlot()
		{
			m_interacciones.ObtenerNextCustom(out var nextCustom, out var _);
			return nextCustom switch
			{
				InteraccionPrimariaName.customA => slot0, 
				InteraccionPrimariaName.customB => slot1, 
				_ => throw new ArgumentOutOfRangeException(nextCustom.ToString()), 
			};
		}

		public InteraccionPrimariaName CustomInteraccionDeSkeleton(GizmosDeSkeleton skeleton)
		{
			return m_GizmosDeSkeletons.IndexOf(skeleton) switch
			{
				0 => InteraccionPrimariaName.customA, 
				1 => InteraccionPrimariaName.customB, 
				_ => InteraccionPrimariaName.None, 
			};
		}

		public void Obtener(int interID, out PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode, out GizmosDeSkeleton skeletonGizmos)
		{
			Slot slot = ObtenerSlot(interID);
			prepararCustomPoseOnEditMode = slot.prepararCustomPoseOnEditMode;
			skeletonGizmos = slot.gizmosDeSkeleton;
		}

		public PrepararCustomPoseOnEditMode ObtenerPrepararCustomPoseOnEditMode(int interID)
		{
			return ObtenerSlot(interID).prepararCustomPoseOnEditMode;
		}

		public GizmosDeSkeleton ObtenerGizmosDeSkeleton(int interID)
		{
			return ObtenerSlot(interID).gizmosDeSkeleton;
		}

		public FollowFemaleCharBone ObtenerFollowFemaleCharBone(int interID)
		{
			return ObtenerSlot(interID).followFemaleCharBone;
		}

		public void ObtenerCurrent(out PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode, out GizmosDeSkeleton skeletonGizmos, out bool ejecutandose)
		{
			Slot slot = ObtenerCurrentSlot(out ejecutandose);
			prepararCustomPoseOnEditMode = slot.prepararCustomPoseOnEditMode;
			skeletonGizmos = slot.gizmosDeSkeleton;
		}

		public PrepararCustomPoseOnEditMode ObtenerCurrentPrepararCustomPoseOnEditMode(out bool ejecutandose)
		{
			return ObtenerCurrentSlot(out ejecutandose).prepararCustomPoseOnEditMode;
		}

		public GizmosDeSkeleton ObtenerCurrentGizmosDeSkeleton(out bool ejecutandose)
		{
			return ObtenerCurrentSlot(out ejecutandose).gizmosDeSkeleton;
		}

		public FollowFemaleCharBone ObtenerCurrentFollowFemaleCharBone(out bool ejecutandose)
		{
			return ObtenerCurrentSlot(out ejecutandose).followFemaleCharBone;
		}

		public void ObtenerNext(out PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode, out GizmosDeSkeleton skeletonGizmos)
		{
			Slot slot = ObtenerNextSlot();
			prepararCustomPoseOnEditMode = slot.prepararCustomPoseOnEditMode;
			skeletonGizmos = slot.gizmosDeSkeleton;
		}

		public PrepararCustomPoseOnEditMode ObtenerNextPrepararCustomPoseOnEditMode()
		{
			return ObtenerNextSlot().prepararCustomPoseOnEditMode;
		}

		public GizmosDeSkeleton ObtenerNextGizmosDeSkeleton()
		{
			return ObtenerNextSlot().gizmosDeSkeleton;
		}

		public FollowFemaleCharBone ObtenerNextFollowFemaleCharBone()
		{
			return ObtenerNextSlot().followFemaleCharBone;
		}
	}
}
