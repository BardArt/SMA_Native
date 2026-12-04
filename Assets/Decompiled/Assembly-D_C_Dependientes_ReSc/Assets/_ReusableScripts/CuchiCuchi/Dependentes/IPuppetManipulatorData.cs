using System;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime.IK;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public interface IPuppetManipulatorData
	{
		IPuppetManipulable manipulandoA { get; }

		Camera handMaleCamera { get; }

		GizmosDeSkeleton skeletonGizmos { get; }

		HitSkinBasica tomandoSkin { get; }

		GizmoDeBoneRMInfo gizmo { get; }

		BoneGuiable boneGuiable { get; }

		LimbIKDeCustomPose[] limbIKDeCustomPoses { get; }

		Collider[] handColliders { get; }

		[Obsolete("", true)]
		int[] handCollidersDefaultLayers { get; }

		Muscle handMuscle { get; }

		FixedJoint handToGizmoJoin { get; }

		bool puedeInteractuarDefecto { get; }

		bool puedeReaccionarDefecto { get; }
	}
}
