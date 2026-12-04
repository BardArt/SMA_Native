using System;
using Assets.SystemasConstraints._Abstract;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.AI
{
	public class ExponiendoPartesSegunCurrentPose : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class PosesIniciales
		{
			public BonePoseInicial hips;

			public BonePoseInicial chest;

			public BonePoseInicial hombroL;

			public BonePoseInicial hombroR;

			public BonePoseInicial brazoL;

			public BonePoseInicial brazoR;

			public BonePoseInicial piernaL;

			public BonePoseInicial piernaR;
		}

		[Serializable]
		public class BonePoseInicial
		{
			public Transform bone;

			public Transform medidoDesde;

			public Vector3 localPosition;

			public Quaternion localRotation;

			public Vector3 spaceForward;

			public Vector3 spaceUp;

			public Vector3 spaceRight;

			public Vector3 forwardNormal;

			public Vector3 upNormal;

			public Vector3 rightNormal;
		}

		[Serializable]
		public class BonePose
		{
			public Transform bone;

			public Transform medidoDesde;

			public Vector3 localPosition;

			public Quaternion localRotation;

			public void Update()
			{
				localPosition = medidoDesde.InverseTransformPoint(bone.position);
				localRotation = Quaternion.Inverse(medidoDesde.rotation) * bone.rotation;
			}

			public void UpdateFromPose(Matrix4x4 medidoDesde, Quaternion medidoDesdeWorldRotation, Vector3 boneWorldPosition, Quaternion boneWorldRotation)
			{
				localPosition = medidoDesde.inverse.MultiplyPoint3x4(boneWorldPosition);
				localRotation = Quaternion.Inverse(medidoDesdeWorldRotation) * boneWorldRotation;
			}
		}

		[Serializable]
		public class Poses
		{
			public BonePose hips;

			public BonePose chest;

			public BonePose head;

			public BonePose hombroL;

			public BonePose hombroR;

			public BonePose brazoL;

			public BonePose brazoR;

			public BonePose piernaL;

			public BonePose piernaR;
		}

		private Character m_Character;

		[SerializeField]
		private PosesIniciales m_PosesIniciales = new PosesIniciales();

		public PosesIniciales posesIniciales => m_PosesIniciales;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ConstrainedSkeleton constrainedSkeleton = m_Character.rootBoneTransform?.GetComponent<ConstrainedSkeleton>();
			if (constrainedSkeleton == null)
			{
				throw new ArgumentNullException("skeletonConst", "skeletonConst null reference.");
			}
			Transform boneTransform = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.Hips);
			Transform boneTransform2 = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.Spine);
			Transform boneTransform3 = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.Chest);
			Transform boneTransform4 = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.LeftShoulder);
			Transform boneTransform5 = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightShoulder);
			Transform boneTransform6 = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
			Transform boneTransform7 = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightUpperArm);
			Transform boneTransform8 = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
			Transform boneTransform9 = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
			m_PosesIniciales.hips = CrearPoseDefault(boneTransform, boneTransform2, constrainedSkeleton);
			m_PosesIniciales.chest = CrearPoseDefault(boneTransform3, boneTransform2, constrainedSkeleton);
			m_PosesIniciales.hombroL = CrearPoseDefault(boneTransform4, boneTransform3, constrainedSkeleton);
			m_PosesIniciales.hombroR = CrearPoseDefault(boneTransform5, boneTransform3, constrainedSkeleton);
			m_PosesIniciales.brazoL = CrearPoseDefault(boneTransform6, boneTransform3, constrainedSkeleton);
			m_PosesIniciales.brazoR = CrearPoseDefault(boneTransform7, boneTransform3, constrainedSkeleton);
			m_PosesIniciales.piernaL = CrearPoseDefault(boneTransform8, boneTransform, constrainedSkeleton);
			m_PosesIniciales.piernaR = CrearPoseDefault(boneTransform9, boneTransform, constrainedSkeleton);
		}

		private static BonePoseInicial CrearPoseDefault(Transform bone, Transform medidoDesde, ConstrainedSkeleton skeletonConst)
		{
			Matrix4x4 mat = PosesHelper.ProducirLocalPose(skeletonConst.boneToBindPose[bone], skeletonConst.boneToBindPose[medidoDesde]);
			BonePoseInicial obj = new BonePoseInicial
			{
				bone = bone,
				medidoDesde = medidoDesde,
				localPosition = mat.Posicion(),
				localRotation = mat.Rotacion()
			};
			if (!skeletonConst.TryObtenerBoneInitialForward(medidoDesde, out var initialForward))
			{
				throw new InvalidOperationException();
			}
			if (!skeletonConst.TryObtenerBoneInitialUp(medidoDesde, out var initialUp))
			{
				throw new InvalidOperationException();
			}
			if (!skeletonConst.TryObtenerBoneInitialRight(medidoDesde, out var initialRight))
			{
				throw new InvalidOperationException();
			}
			obj.spaceForward = initialForward;
			obj.spaceUp = initialUp;
			obj.spaceRight = initialRight;
			obj.forwardNormal = Quaternion.LookRotation(obj.localRotation * Vector3.forward, initialForward) * Vector3.up;
			obj.upNormal = Quaternion.LookRotation(obj.localRotation * Vector3.forward, initialUp) * Vector3.up;
			obj.rightNormal = Quaternion.LookRotation(obj.localRotation * Vector3.forward, initialRight) * Vector3.up;
			return obj;
		}
	}
}
