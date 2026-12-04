using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[RequireComponent(typeof(FullBodyBipedIK))]
	public sealed class FixBendDirection : AplicableBehaviour
	{
		[Serializable]
		public class ChainFixArmV2
		{
			[Serializable]
			public class CustomTarget
			{
				[NonSerialized]
				private ChainFixArmV2 m_owner;

				[Range(0f, 1f)]
				public float weight;

				public Vector3 nodeDirection;

				private Vector3 m_lastDirection;

				public Vector3 calculedDirection;

				public CustomTarget(ChainFixArmV2 owner)
				{
					if (owner == null)
					{
						throw new ArgumentNullException("owner", "owner null reference.");
					}
					m_owner = owner;
				}

				public void OnPreBend()
				{
					if (!(weight <= 0f))
					{
						if (m_owner.chain.bendConstraint.weight > 0f)
						{
							m_owner.chain.bendConstraint.weight = Mathf.Max(m_owner.chain.bendConstraint.weight, Mathf.Clamp01(weight));
							m_owner.chain.bendConstraint.direction = Vector3.Lerp(m_owner.chain.bendConstraint.direction, nodeDirection, weight);
						}
						else
						{
							m_owner.chain.bendConstraint.weight = weight;
							m_owner.chain.bendConstraint.direction = nodeDirection;
						}
						_ = m_owner.debugDraw;
					}
				}
			}

			public bool debugDraw;

			public bool active = true;

			[Range(0f, 1f)]
			public float weight = 1f;

			public IKEffector brazoIKEffector;

			public IKEffector handIKEffector;

			public FBIKChain chain;

			private FullBodyBipedIK ik;

			private Transform chest;

			private Transform arm;

			private Transform foreArm;

			private Transform hand;

			private bool m_esMirror;

			private int chainIndex1;

			private int nodeIndex1;

			private int chainIndex2;

			private int nodeIndex2;

			private int chainIndex3;

			private int nodeIndex3;

			private Vector3 defaultChildDirection;

			private Vector3 defaultLocalOutDirection;

			private Vector3 defaultLocalForwardDirection;

			private Vector3 defaultLocalRightDirection;

			private Vector3 defaultLocalUpDirection;

			public float angleV2 = 45f;

			public float distanceMod = 0.66f;

			[NonSerialized]
			public Vector3 localOutDirectionV3 = new Vector3(0.15f, -0.75f, 1f);

			public float inwardsMod = 1f;

			public float inwardsPower = 6f;

			[SerializeField]
			private CustomTarget m_CustomTarget;

			public CustomTarget customTarget => m_CustomTarget;

			public void Init(Transform chest, Transform arm, Transform foreArm, Transform hand, Transform characterSpace, FullBodyBipedIK ik, bool esMirror)
			{
				this.chest = chest;
				this.arm = arm;
				this.foreArm = foreArm;
				this.hand = hand;
				this.ik = ik;
				ik.solver.GetChainAndNodeIndexes(arm, out chainIndex1, out nodeIndex1);
				ik.solver.GetChainAndNodeIndexes(foreArm, out chainIndex2, out nodeIndex2);
				ik.solver.GetChainAndNodeIndexes(hand, out chainIndex3, out nodeIndex3);
				Vector3 rhs = OrthoToBone1(ik.solver, OrthoToLimb(ik.solver, foreArm.position - arm.position));
				Vector3 vector = Vector3.Cross((hand.position - arm.position).normalized, rhs);
				defaultChildDirection = Quaternion.Inverse(hand.rotation) * vector;
				Vector3 normalized = (Math3d.ProjectPointOnPlane(characterSpace.up, chest.position, arm.position) - chest.position).normalized;
				Vector3 vector2 = ((!esMirror) ? localOutDirectionV3 : new Vector3(0f - localOutDirectionV3.x, localOutDirectionV3.y, localOutDirectionV3.z));
				defaultLocalOutDirection = chest.InverseTransformDirection(Quaternion.LookRotation(normalized, characterSpace.up) * vector2.normalized);
				Vector3 vector3 = ((!esMirror) ? characterSpace.right : (-characterSpace.right));
				defaultLocalForwardDirection = chest.InverseTransformDirection(vector3);
				Vector3 normalized2 = Vector3.Cross(vector3, characterSpace.up).normalized;
				Vector3 up = characterSpace.up;
				defaultLocalRightDirection = chest.InverseTransformDirection(normalized2);
				defaultLocalUpDirection = chest.InverseTransformDirection(up);
				chain = ik.solver.chain[chainIndex1];
				handIKEffector = ik.solver.GetEffector(hand);
				brazoIKEffector = ik.solver.GetEffector(arm);
				m_esMirror = esMirror;
				m_CustomTarget = new CustomTarget(this);
			}

			public void OnPreBend()
			{
				try
				{
					if (!active)
					{
						_ = debugDraw;
						return;
					}
					_ = debugDraw;
					float num = Mathf.Max(handIKEffector.positionWeight, handIKEffector.rotationWeight);
					chain.bendConstraint.weight = Mathf.Lerp(0f, 1f, (num * weight).InPow(2f));
					if (chain.bendConstraint.weight <= 0f)
					{
						return;
					}
					float magnitude = (arm.position - foreArm.position).magnitude;
					Vector3 vector = chest.TransformDirection(defaultLocalOutDirection);
					float num2 = magnitude * distanceMod;
					Vector3 vector2 = arm.position + vector.normalized * num2;
					Vector3 defaultDir = GetDefaultDir(ik.solver);
					Vector3 vector3 = arm.position + defaultDir;
					float num3 = Vector3.Angle(vector, vector3 - vector2);
					Vector3 vector4 = defaultDir;
					Vector3 planePoint = vector2;
					_ = debugDraw;
					if (num3 > angleV2)
					{
						vector4 = (Math3d.ProjectPointOnPlaneCone(vector, planePoint, vector3, angleV2, magnitude) - arm.position).SetMagnitud(magnitude);
					}
					Vector3 vector5 = ik.solver.GetNode(chainIndex3, nodeIndex3).solverPosition - ik.solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
					float num4 = Vector3.Dot(chest.TransformDirection(defaultLocalForwardDirection), vector5);
					if (num4 < 0f)
					{
						Vector3 vector6 = chest.TransformDirection(defaultLocalRightDirection);
						bool num5 = Vector3.Dot(vector5, m_esMirror ? vector6 : (-vector6)) < 0f;
						Vector3 normalized = localOutDirectionV3.normalized;
						normalized.x = (m_esMirror ? normalized.x : (0f - normalized.x));
						if (!num5)
						{
							normalized.x = 0f - normalized.x;
						}
						Vector3 b = chest.TransformDirection(Quaternion.LookRotation(defaultLocalForwardDirection, defaultLocalUpDirection) * normalized).SetMagnitud(magnitude);
						_ = debugDraw;
						vector4 = Vector3.Lerp(vector4, b, (num4 * -1f).OutPow(inwardsPower) * inwardsMod);
						_ = debugDraw;
					}
					if (vector4 != Vector3.zero)
					{
						chain.bendConstraint.direction = vector4;
					}
					_ = debugDraw;
				}
				finally
				{
					m_CustomTarget.OnPreBend();
				}
			}

			public Vector3 GetDefaultDir(IKSolverFullBody solver)
			{
				Vector3 vector = solver.GetNode(chainIndex3, nodeIndex3).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
				Vector3 vector2 = Quaternion.FromToRotation(hand.position - arm.position, vector) * (foreArm.position - arm.position);
				if (solver.GetNode(chainIndex3, nodeIndex3).effectorRotationWeight > 0f)
				{
					Vector3 b = -Vector3.Cross(vector, solver.GetNode(chainIndex3, nodeIndex3).solverRotation * defaultChildDirection);
					vector2 = Vector3.Lerp(vector2, b, solver.GetNode(chainIndex3, nodeIndex3).effectorRotationWeight);
				}
				if (debugDraw)
				{
					Debug.DrawRay(arm.position, vector2, Color.red, Time.deltaTime, depthTest: false);
				}
				return vector2;
			}

			private Vector3 OrthoToBone1(IKSolverFullBody solver, Vector3 tangent)
			{
				Vector3 normal = solver.GetNode(chainIndex2, nodeIndex2).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				return tangent;
			}

			private Vector3 OrthoToLimb(IKSolverFullBody solver, Vector3 tangent)
			{
				Vector3 normal = solver.GetNode(chainIndex3, nodeIndex3).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				return tangent;
			}
		}

		[Serializable]
		public class ChainFixArm
		{
			public bool active = true;

			public bool debugDraw;

			[Range(0f, 1f)]
			public float weight = 1f;

			[Range(0f, 1f)]
			public float maxBendConstraintWeightOnCalculed = 0.5f;

			[Range(0f, 1f)]
			public float maxBendConstraintWeightOnTarget = 1f;

			public IKEffector handIKEffector;

			public FBIKChain chain;

			public Transform chest;

			public Transform arm;

			public FullBodyBipedIK ik;

			public Vector3 localBendGoalFromChest;

			public int chainIndex;

			public int nodeIndex;

			public void Init(Transform chest, Transform arm, Transform hand, Transform characterSpace, float wToOutDirection, float wToBackwardsDirection, float resultDirectionMod, FullBodyBipedIK ik, bool invertX)
			{
				Vector3 copiMag = Math3d.ProjectPointOnPlane(characterSpace.up, chest.position, arm.position) - chest.position;
				Vector3 vector = characterSpace.right;
				if (invertX)
				{
					vector = -vector;
				}
				float num = wToOutDirection + wToBackwardsDirection;
				if (num <= 0f)
				{
					throw new InvalidOperationException();
				}
				wToOutDirection /= num;
				wToBackwardsDirection /= num;
				Vector3 vector2 = Vector3.Lerp(copiMag.normalized, vector, wToOutDirection);
				Vector3 vector3 = vector * wToOutDirection;
				Vector3 vector4 = -characterSpace.forward * wToBackwardsDirection;
				vector2 = vector3 + vector4;
				vector2 = vector2.SetMagnitud(copiMag) * resultDirectionMod;
				localBendGoalFromChest = chest.InverseTransformPoint(chest.position + vector2);
				this.ik = ik;
				this.chest = chest;
				this.arm = arm;
				ik.solver.GetChainAndNodeIndexes(arm, out chainIndex, out nodeIndex);
				chain = ik.solver.chain[chainIndex];
				handIKEffector = ik.solver.GetEffector(hand);
			}

			public void OnPreBend()
			{
				if (!active)
				{
					return;
				}
				float num = Mathf.Max(handIKEffector.positionWeight, handIKEffector.rotationWeight);
				chain.bendConstraint.weight = Mathf.Lerp(0f, maxBendConstraintWeightOnCalculed, (num * weight).InPow(2f));
				if (!(chain.bendConstraint.weight <= 0f))
				{
					Vector3 vector = chest.TransformPoint(localBendGoalFromChest);
					IKSolver.Node node = ik.solver.GetNode(chainIndex, nodeIndex);
					Vector3 vector2 = vector - node.solverPosition;
					if (vector2 != Vector3.zero)
					{
						chain.bendConstraint.direction = vector2.normalized;
					}
					_ = debugDraw;
				}
			}
		}

		private FullBodyBipedIK m_ik;

		private Transform m_chest;

		public ChainFixArmV2 brazoRV2 = new ChainFixArmV2();

		public ChainFixArmV2 brazoLV2 = new ChainFixArmV2();

		private static List<CustomBipedEffector> m_effectorsTypes = new List<CustomBipedEffector>
		{
			CustomBipedEffector.codoDerecho,
			CustomBipedEffector.codoIzquierdo
		};

		private FBIKChain brazoDerecho => m_ik.solver.GetChain(FullBodyBipedChain.RightArm);

		private FBIKChain brazoIzquierdo => m_ik.solver.GetChain(FullBodyBipedChain.RightArm);

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ik = GetComponent<FullBodyBipedIK>();
			if (m_ik == null)
			{
				throw new ArgumentNullException("m_ik", "m_ik null reference.");
			}
			Init();
		}

		private void Init()
		{
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			m_chest = componentEnRoot.GetBoneTransform(HumanBodyBones.Chest);
			Transform boneTransform = componentEnRoot.GetBoneTransform(HumanBodyBones.RightUpperArm);
			Transform boneTransform2 = componentEnRoot.GetBoneTransform(HumanBodyBones.LeftUpperArm);
			Transform boneTransform3 = componentEnRoot.GetBoneTransform(HumanBodyBones.RightLowerArm);
			Transform boneTransform4 = componentEnRoot.GetBoneTransform(HumanBodyBones.LeftLowerArm);
			Transform boneTransform5 = componentEnRoot.GetBoneTransform(HumanBodyBones.RightHand);
			Transform boneTransform6 = componentEnRoot.GetBoneTransform(HumanBodyBones.LeftHand);
			brazoRV2.Init(m_chest, boneTransform, boneTransform3, boneTransform5, componentEnRoot.transform, m_ik, esMirror: false);
			brazoLV2.Init(m_chest, boneTransform2, boneTransform4, boneTransform6, componentEnRoot.transform, m_ik, esMirror: true);
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			IKSolverFullBodyBiped solver = m_ik.solver;
			solver.OnPreBend = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreBend, new IKSolver.UpdateDelegate(OnPreBend));
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			IKSolverFullBodyBiped solver = m_ik.solver;
			solver.OnPreBend = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreBend, new IKSolver.UpdateDelegate(OnPreBend));
		}

		private void OnPreBend()
		{
			if (!(m_ik == null))
			{
				brazoRV2.OnPreBend();
				brazoLV2.OnPreBend();
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Debug.LogWarning("Re Init solo deberia usarse en una pose por defecto.");
			Init();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Re Init",
				editorTimeVisible = false
			};
		}
	}
}
