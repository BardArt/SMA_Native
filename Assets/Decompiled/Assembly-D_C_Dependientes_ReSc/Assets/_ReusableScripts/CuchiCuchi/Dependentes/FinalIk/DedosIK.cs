using System;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public sealed class DedosIK : AplicableCustomMonobehaviour
	{
		[Serializable]
		public class Par
		{
			[FormerlySerializedAs("IK")]
			public LimbIK limbIK;

			public Transform hand;

			public Transform tip;

			public Transform targetHand;

			public Transform target;

			public float manoTargetDistance;

			private Vector3 m_localPosicionDeBone3DesdeTip;

			private Quaternion m_localRotationDeBone3DesdeTip;

			public void Init()
			{
				if (tip == null)
				{
					throw new ArgumentNullException("tip", "tip null reference.");
				}
				if (limbIK == null)
				{
					throw new ArgumentNullException("IK", "IK null reference.");
				}
				if (!limbIK.esSolverIniciado)
				{
					limbIK.InitiateComponent();
				}
				m_localPosicionDeBone3DesdeTip = Matrix4x4.TRS(tip.position, tip.rotation, limbIK.solver.bone3.transform.lossyScale).inverse.MultiplyPoint3x4(limbIK.solver.bone3.transform.position);
				m_localRotationDeBone3DesdeTip = Quaternion.Inverse(tip.rotation) * limbIK.solver.bone3.transform.rotation;
				IKSolverLimb solver = limbIK.solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(OnPreUpdate));
				limbIK.solver.IKPositionWeight = 0f;
				limbIK.solver.IKRotationWeight = 0f;
				if (targetHand != null && target != null)
				{
					manoTargetDistance = Vector3.Distance(targetHand.position, target.position);
				}
			}

			public void OnEnableChanged(bool enabled)
			{
				if (!enabled)
				{
					limbIK.solver.IKPositionWeight = 0f;
					limbIK.solver.IKRotationWeight = 0f;
				}
			}

			public void GetIkPose(out Vector3 posicion, out Quaternion rotacion)
			{
				Vector3 position = Matrix4x4.TRS(target.position, target.rotation, Vector3.one).MultiplyPoint3x4(m_localPosicionDeBone3DesdeTip);
				Vector3 position2 = targetHand.InverseTransformPoint(position);
				posicion = hand.TransformPoint(position2);
				Quaternion quaternion = target.rotation * m_localRotationDeBone3DesdeTip;
				Quaternion quaternion2 = Quaternion.Inverse(targetHand.rotation) * quaternion;
				rotacion = hand.rotation * quaternion2;
			}

			private void OnPreUpdate()
			{
				if (target != null && targetHand != null && limbIK.enabled)
				{
					limbIK.solver.IKPositionWeight = Mathf.MoveTowards(limbIK.solver.IKPositionWeight, 1f, Time.deltaTime);
					limbIK.solver.IKRotationWeight = Mathf.MoveTowards(limbIK.solver.IKRotationWeight, 1f, Time.deltaTime);
					GetIkPose(out var posicion, out var rotacion);
					limbIK.solver.IKPosition = posicion;
					limbIK.solver.IKRotation = rotacion;
				}
				else
				{
					limbIK.solver.IKPositionWeight = Mathf.MoveTowards(limbIK.solver.IKPositionWeight, 0f, Time.deltaTime);
					limbIK.solver.IKRotationWeight = Mathf.MoveTowards(limbIK.solver.IKRotationWeight, 0f, Time.deltaTime);
				}
			}
		}

		[Serializable]
		internal class EditorAutoFill
		{
			internal class Dedo
			{
				public HumanBodyBones bone1;

				public HumanBodyBones bone2;

				public HumanBodyBones bone3;
			}

			public Side side;

			public Transform interPose;

			public Transform targets;

			private Dedo pulgar = new Dedo();

			private Dedo indice = new Dedo();

			private Dedo medio = new Dedo();

			private Dedo angular = new Dedo();

			private Dedo menique = new Dedo();

			public void Set(DedosIK owner, Animator anim)
			{
				HumanBodyBones humanBoneId;
				switch (side)
				{
				case Side.L:
					humanBoneId = HumanBodyBones.LeftHand;
					pulgar.bone1 = HumanBodyBones.LeftThumbProximal;
					pulgar.bone2 = HumanBodyBones.LeftThumbIntermediate;
					pulgar.bone3 = HumanBodyBones.LeftThumbDistal;
					indice.bone1 = HumanBodyBones.LeftIndexProximal;
					indice.bone2 = HumanBodyBones.LeftIndexIntermediate;
					indice.bone3 = HumanBodyBones.LeftIndexDistal;
					medio.bone1 = HumanBodyBones.LeftMiddleProximal;
					medio.bone2 = HumanBodyBones.LeftMiddleIntermediate;
					medio.bone3 = HumanBodyBones.LeftMiddleDistal;
					angular.bone1 = HumanBodyBones.LeftRingProximal;
					angular.bone2 = HumanBodyBones.LeftRingIntermediate;
					angular.bone3 = HumanBodyBones.LeftRingDistal;
					menique.bone1 = HumanBodyBones.LeftLittleProximal;
					menique.bone2 = HumanBodyBones.LeftLittleIntermediate;
					menique.bone3 = HumanBodyBones.LeftLittleDistal;
					break;
				case Side.R:
					humanBoneId = HumanBodyBones.RightHand;
					pulgar.bone1 = HumanBodyBones.RightThumbProximal;
					pulgar.bone2 = HumanBodyBones.RightThumbIntermediate;
					pulgar.bone3 = HumanBodyBones.RightThumbDistal;
					indice.bone1 = HumanBodyBones.RightIndexProximal;
					indice.bone2 = HumanBodyBones.RightIndexIntermediate;
					indice.bone3 = HumanBodyBones.RightIndexDistal;
					medio.bone1 = HumanBodyBones.RightMiddleProximal;
					medio.bone2 = HumanBodyBones.RightMiddleIntermediate;
					medio.bone3 = HumanBodyBones.RightMiddleDistal;
					angular.bone1 = HumanBodyBones.RightRingProximal;
					angular.bone2 = HumanBodyBones.RightRingIntermediate;
					angular.bone3 = HumanBodyBones.RightRingDistal;
					menique.bone1 = HumanBodyBones.RightLittleProximal;
					menique.bone2 = HumanBodyBones.RightLittleIntermediate;
					menique.bone3 = HumanBodyBones.RightLittleDistal;
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
				Transform boneTransform = anim.GetBoneTransform(humanBoneId);
				Transform boneTransform2 = anim.GetBoneTransform(pulgar.bone1);
				Transform boneTransform3 = anim.GetBoneTransform(indice.bone1);
				Transform boneTransform4 = anim.GetBoneTransform(medio.bone1);
				Transform boneTransform5 = anim.GetBoneTransform(angular.bone1);
				Transform boneTransform6 = anim.GetBoneTransform(menique.bone1);
				Transform boneTransform7 = anim.GetBoneTransform(pulgar.bone3);
				Transform boneTransform8 = anim.GetBoneTransform(indice.bone3);
				Transform boneTransform9 = anim.GetBoneTransform(medio.bone3);
				Transform boneTransform10 = anim.GetBoneTransform(angular.bone3);
				Transform boneTransform11 = anim.GetBoneTransform(menique.bone3);
				Set(owner.pulgar, boneTransform, boneTransform2, boneTransform7);
				Set(owner.indice, boneTransform, boneTransform3, boneTransform8);
				Set(owner.medio, boneTransform, boneTransform4, boneTransform9);
				Set(owner.angular, boneTransform, boneTransform5, boneTransform10);
				Set(owner.menique, boneTransform, boneTransform6, boneTransform11);
				interPose = null;
				targets = null;
				TValleEditorTools.SetDirty(owner);
			}

			private void Set(Par par, Transform handBone, Transform Bone1, Transform Bone3)
			{
				par.limbIK = interPose.FindDeepChild(Bone1.name).GetComponent<LimbIK>();
				par.hand = interPose.FindDeepChild(handBone.name);
				par.tip = interPose.FindDeepChild(Bone3.GetChild(0).name);
				par.targetHand = targets.FindDeepChild(handBone.name);
				par.target = targets.FindDeepChild(par.tip.name);
			}
		}

		[Serializable]
		internal class FixBendNormalsAndFreeze
		{
			internal class Dedo
			{
				public HumanBodyBones bone1;

				public HumanBodyBones bone2;

				public HumanBodyBones bone3;
			}

			public Side side;

			public Transform InterHand;

			public Transform endPoseHand;

			private Dedo pulgar = new Dedo();

			private Dedo indice = new Dedo();

			private Dedo medio = new Dedo();

			private Dedo angular = new Dedo();

			private Dedo menique = new Dedo();

			public void Fix(DedosIK owner, Animator anim)
			{
				HumanBodyBones humanBoneId;
				switch (side)
				{
				case Side.L:
					humanBoneId = HumanBodyBones.LeftHand;
					pulgar.bone1 = HumanBodyBones.LeftThumbProximal;
					pulgar.bone2 = HumanBodyBones.LeftThumbIntermediate;
					pulgar.bone3 = HumanBodyBones.LeftThumbDistal;
					indice.bone1 = HumanBodyBones.LeftIndexProximal;
					indice.bone2 = HumanBodyBones.LeftIndexIntermediate;
					indice.bone3 = HumanBodyBones.LeftIndexDistal;
					medio.bone1 = HumanBodyBones.LeftMiddleProximal;
					medio.bone2 = HumanBodyBones.LeftMiddleIntermediate;
					medio.bone3 = HumanBodyBones.LeftMiddleDistal;
					angular.bone1 = HumanBodyBones.LeftRingProximal;
					angular.bone2 = HumanBodyBones.LeftRingIntermediate;
					angular.bone3 = HumanBodyBones.LeftRingDistal;
					menique.bone1 = HumanBodyBones.LeftLittleProximal;
					menique.bone2 = HumanBodyBones.LeftLittleIntermediate;
					menique.bone3 = HumanBodyBones.LeftLittleDistal;
					break;
				case Side.R:
					humanBoneId = HumanBodyBones.RightHand;
					pulgar.bone1 = HumanBodyBones.RightThumbProximal;
					pulgar.bone2 = HumanBodyBones.RightThumbIntermediate;
					pulgar.bone3 = HumanBodyBones.RightThumbDistal;
					indice.bone1 = HumanBodyBones.RightIndexProximal;
					indice.bone2 = HumanBodyBones.RightIndexIntermediate;
					indice.bone3 = HumanBodyBones.RightIndexDistal;
					medio.bone1 = HumanBodyBones.RightMiddleProximal;
					medio.bone2 = HumanBodyBones.RightMiddleIntermediate;
					medio.bone3 = HumanBodyBones.RightMiddleDistal;
					angular.bone1 = HumanBodyBones.RightRingProximal;
					angular.bone2 = HumanBodyBones.RightRingIntermediate;
					angular.bone3 = HumanBodyBones.RightRingDistal;
					menique.bone1 = HumanBodyBones.RightLittleProximal;
					menique.bone2 = HumanBodyBones.RightLittleIntermediate;
					menique.bone3 = HumanBodyBones.RightLittleDistal;
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
				anim.GetBoneTransform(humanBoneId);
				Transform boneTransform = anim.GetBoneTransform(pulgar.bone1);
				Transform boneTransform2 = anim.GetBoneTransform(indice.bone1);
				Transform boneTransform3 = anim.GetBoneTransform(medio.bone1);
				Transform boneTransform4 = anim.GetBoneTransform(angular.bone1);
				Transform boneTransform5 = anim.GetBoneTransform(menique.bone1);
				Transform boneTransform6 = anim.GetBoneTransform(pulgar.bone2);
				Transform boneTransform7 = anim.GetBoneTransform(indice.bone2);
				Transform boneTransform8 = anim.GetBoneTransform(medio.bone2);
				Transform boneTransform9 = anim.GetBoneTransform(angular.bone2);
				Transform boneTransform10 = anim.GetBoneTransform(menique.bone2);
				Transform boneTransform11 = anim.GetBoneTransform(pulgar.bone3);
				Transform boneTransform12 = anim.GetBoneTransform(indice.bone3);
				Transform boneTransform13 = anim.GetBoneTransform(medio.bone3);
				Transform boneTransform14 = anim.GetBoneTransform(angular.bone3);
				Transform boneTransform15 = anim.GetBoneTransform(menique.bone3);
				Transform transform = endPoseHand.FindDeepChild(boneTransform.name);
				Transform transform2 = endPoseHand.FindDeepChild(boneTransform2.name);
				Transform transform3 = endPoseHand.FindDeepChild(boneTransform3.name);
				Transform transform4 = endPoseHand.FindDeepChild(boneTransform4.name);
				Transform transform5 = endPoseHand.FindDeepChild(boneTransform5.name);
				Transform transform6 = endPoseHand.FindDeepChild(boneTransform6.name);
				Transform transform7 = endPoseHand.FindDeepChild(boneTransform7.name);
				Transform transform8 = endPoseHand.FindDeepChild(boneTransform8.name);
				Transform transform9 = endPoseHand.FindDeepChild(boneTransform9.name);
				Transform transform10 = endPoseHand.FindDeepChild(boneTransform10.name);
				Transform transform11 = endPoseHand.FindDeepChild(boneTransform11.name);
				Transform transform12 = endPoseHand.FindDeepChild(boneTransform12.name);
				Transform transform13 = endPoseHand.FindDeepChild(boneTransform13.name);
				Transform transform14 = endPoseHand.FindDeepChild(boneTransform14.name);
				Transform transform15 = endPoseHand.FindDeepChild(boneTransform15.name);
				LimbIK limbIK = transform.gameObject.AddComponent<LimbIK>();
				LimbIK limbIK2 = transform2.gameObject.AddComponent<LimbIK>();
				LimbIK limbIK3 = transform3.gameObject.AddComponent<LimbIK>();
				LimbIK limbIK4 = transform4.gameObject.AddComponent<LimbIK>();
				LimbIK limbIK5 = transform5.gameObject.AddComponent<LimbIK>();
				limbIK.solver.bone1.transform = transform;
				limbIK2.solver.bone1.transform = transform2;
				limbIK3.solver.bone1.transform = transform3;
				limbIK4.solver.bone1.transform = transform4;
				limbIK5.solver.bone1.transform = transform5;
				limbIK.solver.bone2.transform = transform6;
				limbIK2.solver.bone2.transform = transform7;
				limbIK3.solver.bone2.transform = transform8;
				limbIK4.solver.bone2.transform = transform9;
				limbIK5.solver.bone2.transform = transform10;
				limbIK.solver.bone3.transform = transform11;
				limbIK2.solver.bone3.transform = transform12;
				limbIK3.solver.bone3.transform = transform13;
				limbIK4.solver.bone3.transform = transform14;
				limbIK5.solver.bone3.transform = transform15;
				limbIK.solver.Initiate(limbIK.transform);
				limbIK2.solver.Initiate(limbIK2.transform);
				limbIK3.solver.Initiate(limbIK3.transform);
				limbIK4.solver.Initiate(limbIK4.transform);
				limbIK5.solver.Initiate(limbIK5.transform);
				if (!limbIK.esSolverIniciado)
				{
					throw new InvalidOperationException();
				}
				if (!limbIK2.esSolverIniciado)
				{
					throw new InvalidOperationException();
				}
				if (!limbIK3.esSolverIniciado)
				{
					throw new InvalidOperationException();
				}
				if (!limbIK4.esSolverIniciado)
				{
					throw new InvalidOperationException();
				}
				if (!limbIK5.esSolverIniciado)
				{
					throw new InvalidOperationException();
				}
				LimbIK component = InterHand.FindDeepChild(boneTransform.name).GetComponent<LimbIK>();
				LimbIK component2 = InterHand.FindDeepChild(boneTransform2.name).GetComponent<LimbIK>();
				LimbIK component3 = InterHand.FindDeepChild(boneTransform3.name).GetComponent<LimbIK>();
				LimbIK component4 = InterHand.FindDeepChild(boneTransform4.name).GetComponent<LimbIK>();
				LimbIK component5 = InterHand.FindDeepChild(boneTransform5.name).GetComponent<LimbIK>();
				component.solver.bendNormal = limbIK.solver.bendNormal;
				component2.solver.bendNormal = limbIK2.solver.bendNormal;
				component3.solver.bendNormal = limbIK3.solver.bendNormal;
				component4.solver.bendNormal = limbIK4.solver.bendNormal;
				component5.solver.bendNormal = limbIK5.solver.bendNormal;
				component.solver.dontCalculeBendNormalOnInit = true;
				component2.solver.dontCalculeBendNormalOnInit = true;
				component3.solver.dontCalculeBendNormalOnInit = true;
				component4.solver.dontCalculeBendNormalOnInit = true;
				component5.solver.dontCalculeBendNormalOnInit = true;
				UnityEngine.Object.DestroyImmediate(limbIK, allowDestroyingAssets: true);
				UnityEngine.Object.DestroyImmediate(limbIK2, allowDestroyingAssets: true);
				UnityEngine.Object.DestroyImmediate(limbIK3, allowDestroyingAssets: true);
				UnityEngine.Object.DestroyImmediate(limbIK4, allowDestroyingAssets: true);
				UnityEngine.Object.DestroyImmediate(limbIK5, allowDestroyingAssets: true);
				InterHand = null;
				endPoseHand = null;
				TValleEditorTools.SetDirty(component);
				TValleEditorTools.SetDirty(component2);
				TValleEditorTools.SetDirty(component3);
				TValleEditorTools.SetDirty(component4);
				TValleEditorTools.SetDirty(component5);
				TValleEditorTools.SetDirty(owner);
			}
		}

		public Par pulgar;

		public Par indice;

		public Par medio;

		public Par angular;

		public Par menique;

		[Header("EDITOR")]
		[SerializeField]
		private EditorAutoFill m_EditorAutoFill;

		[SerializeField]
		private FixBendNormalsAndFreeze m_FixBendNormalsAndFreeze;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (pulgar?.limbIK != null)
			{
				pulgar.Init();
			}
			if (indice?.limbIK != null)
			{
				indice.Init();
			}
			if (medio?.limbIK != null)
			{
				medio.Init();
			}
			if (angular?.limbIK != null)
			{
				angular.Init();
			}
			if (menique?.limbIK != null)
			{
				menique.Init();
			}
			if (!base.enabled)
			{
				EnableIK(enable: false);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			EnableIK(enable: true);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			EnableIK(enable: false);
		}

		public void ClearTargets()
		{
			pulgar.targetHand = null;
			pulgar.target = null;
			indice.targetHand = null;
			indice.target = null;
			medio.targetHand = null;
			medio.target = null;
			angular.targetHand = null;
			angular.target = null;
			menique.targetHand = null;
			menique.target = null;
		}

		public void SetTargets(Transform handTarget, Transform pulgarTarget, Transform indiceTarget, Transform medioTarget, Transform angularTarget, Transform meniqueTarget)
		{
			pulgar.targetHand = handTarget;
			pulgar.target = pulgarTarget;
			indice.targetHand = handTarget;
			indice.target = indiceTarget;
			medio.targetHand = handTarget;
			medio.target = medioTarget;
			angular.targetHand = handTarget;
			angular.target = angularTarget;
			menique.targetHand = handTarget;
			menique.target = meniqueTarget;
		}

		public void SetTargets(HumanHandBonesTargetsIK<Transform> references)
		{
			SetTargets(references.hand, references.thumbNub, references.indexNub, references.middleNub, references.ringNub, references.littleNub);
		}

		private void EnableIK(bool enable)
		{
			if (pulgar?.limbIK != null)
			{
				pulgar.limbIK.enabled = enable;
				pulgar.OnEnableChanged(enable);
			}
			if (indice?.limbIK != null)
			{
				indice.limbIK.enabled = enable;
				indice.OnEnableChanged(enable);
			}
			if (medio?.limbIK != null)
			{
				medio.limbIK.enabled = enable;
				medio.OnEnableChanged(enable);
			}
			if (angular?.limbIK != null)
			{
				angular.limbIK.enabled = enable;
				angular.OnEnableChanged(enable);
			}
			if (menique?.limbIK != null)
			{
				menique.limbIK.enabled = enable;
				menique.OnEnableChanged(enable);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Auto Fill",
				confirmar = true,
				playTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			m_EditorAutoFill.Set(this, this.GetComponentEnRoot<ICharacter>().bodyAnimator);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Fix Bend Normals And Freeze",
				confirmar = true,
				playTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			m_FixBendNormalsAndFreeze.Fix(this, this.GetComponentEnRoot<ICharacter>().bodyAnimator);
		}
	}
}
