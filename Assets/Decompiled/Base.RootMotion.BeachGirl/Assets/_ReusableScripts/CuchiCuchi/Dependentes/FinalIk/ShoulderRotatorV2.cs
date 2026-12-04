using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class ShoulderRotatorV2 : CustomUpdatedMonobehaviourBase, IHombrosIKEffector, IIKCustomEffector
	{
		[Serializable]
		public class MuertoConfig
		{
			public float modOnMax = 0.25f;

			public float power = 0.5f;
		}

		[Serializable]
		public class HombroIKEffector : IHombroIKEffector
		{
			[SerializeField]
			private bool m_resetOffsetRotation = true;

			[SerializeField]
			private bool debugDraw;

			private Side m_side;

			[SerializeField]
			[ReadOnlyUI]
			private ShoulderRotatorV2 m_ShoulderRotatorV2;

			public Quaternion rotation = Quaternion.identity;

			public Vector3 offsetRotation;

			public float smoothOffsetRotationSpeed = 250f;

			public Vector3 smoothOffsetRotation;

			[SerializeField]
			[ReadOnlyUI]
			private Vector3 m_smoothOffsetRotation;

			[Range(0f, 1f)]
			public float rotationWeight;

			private Quaternion m_initiallocalRotation;

			[SerializeField]
			[ReadOnlyUI]
			private Transform m_rootBone;

			[SerializeField]
			[ReadOnlyUI]
			private Transform m_bone;

			[SerializeField]
			[ReadOnlyUI]
			private Transform m_arm;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_currentAnglesFromRoot;

			private Quaternion m_currentLocalFromRootRotation;

			private Quaternion m_offSetToForward;

			private Quaternion m_rootOffSetToForward;

			[NonSerialized]
			private float m_lastUpdateTime;

			[SerializeField]
			private float m_minSmoothValue = 0.01f;

			[SerializeField]
			private float m_inPowSmooth = 1.1f;

			public bool resetOffsetRotation => m_resetOffsetRotation;

			public bool activo
			{
				get
				{
					if (m_bone != null)
					{
						return m_rootBone != null;
					}
					return false;
				}
			}

			public Vector3 currentAnglesFromRoot => m_currentAnglesFromRoot;

			public Quaternion currentLocalFromRootRotation => m_currentLocalFromRootRotation;

			public Vector3 currentSmoothOffsetRotation => m_smoothOffsetRotation;

			Quaternion IHombroIKEffector.rotation
			{
				get
				{
					return rotation;
				}
				set
				{
					rotation = value;
				}
			}

			Quaternion IHombroIKEffector.rotationOffset
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			float IHombroIKEffector.rotationWeight
			{
				get
				{
					return rotationWeight;
				}
				set
				{
					rotationWeight = value;
				}
			}

			public FullBodyBipedEffector effector => m_side switch
			{
				Side.L => FullBodyBipedEffector.LeftShoulder, 
				Side.R => FullBodyBipedEffector.RightShoulder, 
				_ => throw new ArgumentOutOfRangeException(m_side.ToString()), 
			};

			public FullBodyBipedChain chain => m_side switch
			{
				Side.L => FullBodyBipedChain.LeftArm, 
				Side.R => FullBodyBipedChain.RightArm, 
				_ => throw new ArgumentOutOfRangeException(m_side.ToString()), 
			};

			public void Init(Side side, ShoulderRotatorV2 Rotator, Animator anim)
			{
				if (Rotator == null)
				{
					throw new ArgumentNullException("Rotator", "Rotator null reference.");
				}
				m_side = side;
				m_ShoulderRotatorV2 = Rotator;
				IKMappingLimb limbMapping = m_ShoulderRotatorV2.ik.solver.GetLimbMapping(chain);
				m_arm = limbMapping.bone1;
				m_bone = limbMapping.parentBone;
				m_initiallocalRotation = m_bone.localRotation;
				m_rootBone = anim.GetBoneTransform(HumanBodyBones.UpperChest);
				if (m_rootBone == null)
				{
					m_rootBone = anim.GetBoneTransform(HumanBodyBones.Chest);
				}
				if (m_rootBone == null)
				{
					throw new ArgumentNullException("m_rootBone", "m_rootBone null reference.");
				}
				if (m_bone == null)
				{
					throw new ArgumentNullException("m_bone", "m_bone null reference.");
				}
				m_offSetToForward = Quaternion.Inverse(m_bone.rotation) * anim.transform.rotation;
				m_rootOffSetToForward = Quaternion.Inverse(m_rootBone.rotation) * anim.transform.rotation;
				_ = debugDraw;
			}

			public void ForceSmooth()
			{
				m_smoothOffsetRotation = offsetRotation;
				offsetRotation = Vector3.zero;
			}

			public void Update()
			{
				try
				{
					if (m_ShoulderRotatorV2 == null || m_ShoulderRotatorV2.ik == null || !activo)
					{
						return;
					}
					Quaternion quaternion = m_bone.rotation * m_offSetToForward;
					Quaternion quaternion2 = m_rootBone.rotation * m_rootOffSetToForward;
					_ = debugDraw;
					m_currentLocalFromRootRotation = Quaternion.Inverse(quaternion2) * quaternion;
					m_currentAnglesFromRoot = m_currentLocalFromRootRotation.eulerAngles.PolarizarAngulos();
					float num = Time.time - m_lastUpdateTime;
					if (m_smoothOffsetRotation.sqrMagnitude != 0f || smoothOffsetRotation.sqrMagnitude != 0f)
					{
						float b = Mathf.InverseLerp(0f, 45f, Mathf.Abs(m_smoothOffsetRotation.x - smoothOffsetRotation.x)).InPow(m_inPowSmooth);
						b = Mathf.Max(m_minSmoothValue, b);
						float b2 = Mathf.InverseLerp(0f, 45f, Mathf.Abs(m_smoothOffsetRotation.y - smoothOffsetRotation.y)).InPow(m_inPowSmooth);
						b2 = Mathf.Max(m_minSmoothValue, b2);
						float b3 = Mathf.InverseLerp(0f, 45f, Mathf.Abs(m_smoothOffsetRotation.z - smoothOffsetRotation.z)).InPow(m_inPowSmooth);
						b3 = Mathf.Max(m_minSmoothValue, b3);
						m_smoothOffsetRotation = new Vector3(Mathf.MoveTowardsAngle(m_smoothOffsetRotation.x, smoothOffsetRotation.x, smoothOffsetRotationSpeed * num * b), Mathf.MoveTowardsAngle(m_smoothOffsetRotation.y, smoothOffsetRotation.y, smoothOffsetRotationSpeed * num * b2), Mathf.MoveTowardsAngle(m_smoothOffsetRotation.z, smoothOffsetRotation.z, smoothOffsetRotationSpeed * num * b3));
					}
					Vector3 vector = m_smoothOffsetRotation + offsetRotation;
					if (rotationWeight > 0f || vector.sqrMagnitude != 0f)
					{
						Quaternion quaternion3 = m_bone.rotation;
						Quaternion quaternion4 = m_arm.rotation;
						if (vector.sqrMagnitude != 0f)
						{
							Quaternion quaternion5 = Quaternion.Euler(m_offSetToForward * vector);
							quaternion3 *= quaternion5;
						}
						if (rotationWeight > 0f)
						{
							Quaternion b4 = Quaternion.Inverse(quaternion3) * rotation;
							b4 = Quaternion.Slerp(Quaternion.identity, b4, rotationWeight);
							quaternion3 *= b4;
						}
						m_bone.rotation = quaternion3;
						m_arm.rotation = quaternion4;
					}
				}
				finally
				{
					if (m_resetOffsetRotation)
					{
						offsetRotation = Vector3.zero;
					}
					m_lastUpdateTime = Time.time;
				}
			}

			public void FixTransfroms()
			{
				m_bone.localRotation = m_initiallocalRotation;
			}

			public void Solve()
			{
				Update();
			}
		}

		[SerializeField]
		private Vector3 localDirectionUpwards = Vector3.up;

		[SerializeField]
		private Vector3 localDirectionMuerto = Vector3.down;

		[SerializeField]
		private MuertoConfig m_MuertoConfig = new MuertoConfig();

		[SerializeField]
		private Vector3 boneLocalForward = Vector3.forward;

		[Tooltip("que tanto se puede rotar el hombro")]
		public float maxAngle = 60f;

		[Tooltip("Weight of shoulder rotation")]
		public float weight = 0.5f;

		[Tooltip("The greater the offset, the sooner the shoulder will start rotating")]
		public float offset = 0.9f;

		[NonSerialized]
		[Obsolete("no es local, si no global")]
		public Vector3 customRotR = Vector3.zero;

		[NonSerialized]
		[Obsolete("no es local, si no global")]
		public Vector3 customRotL = Vector3.zero;

		[NonSerialized]
		[Obsolete("no es local, si no global")]
		public bool applyToBone1 = true;

		private FullBodyBipedIK ik;

		[Obsolete("", true)]
		private bool skip;

		[SerializeField]
		private HombroIKEffector rIKEffector = new HombroIKEffector();

		[SerializeField]
		private HombroIKEffector lIKEffector = new HombroIKEffector();

		private static List<CustomBipedEffector> m_effectorsTypes = new List<CustomBipedEffector>
		{
			CustomBipedEffector.hombroDerecho,
			CustomBipedEffector.hombroIzquierdo
		};

		private IIKUpdater m_updater;

		private int m_IKID;

		public FullBodyBipedIK fullBodyBipedIK => ik;

		public HombroIKEffector rEffector => rIKEffector;

		public HombroIKEffector lEffector => lIKEffector;

		IHombroIKEffector IHombrosIKEffector.derecho => rIKEffector;

		IHombroIKEffector IHombrosIKEffector.izquierdo => lIKEffector;

		IReadOnlyList<CustomBipedEffector> IIKCustomEffector.effectorsTypes => m_effectorsTypes;

		public event Action<ShoulderRotatorV2> updating;

		public event Action<ShoulderRotatorV2> updated;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ik = GetComponent<FullBodyBipedIK>();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_IKID = m_updater.IDDeIK(ik);
			if (m_IKID < 0)
			{
				throw new InvalidOperationException();
			}
			if (m_updater.CantidadDePasadasDeIK(m_IKID) < 2)
			{
				throw new InvalidOperationException("se necesitan dos pasadas almenos para ShoulderRotator");
			}
			if (ik.solver.initiated)
			{
				OnPostInitiate();
				return;
			}
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostInitiate, new IKSolver.UpdateDelegate(OnPostInitiate));
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.onSingleIKUpdatingPass1 += M_updater_passing;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_updater.onSingleIKUpdatingPass1 -= M_updater_passing;
		}

		private void OnPostInitiate()
		{
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostInitiate, new IKSolver.UpdateDelegate(OnPostInitiate));
			Animator animator = this.GetRoot()?.bodyAnimator;
			if (animator == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			lIKEffector.Init(Side.L, this, animator);
			rIKEffector.Init(Side.R, this, animator);
		}

		private void OnFixTransforms()
		{
			rIKEffector.FixTransfroms();
			rIKEffector.FixTransfroms();
		}

		private void M_updater_passing(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (m_IKID == IKEventData.id && PassEventData.esUltimo)
			{
				RotateShoulders_();
			}
		}

		private void RotateShoulders_()
		{
			if (!(ik == null))
			{
				this.updating?.Invoke(this);
				if (weight > 0f)
				{
					RotateShoulder(FullBodyBipedChain.LeftArm, weight, offset, maxAngle);
					RotateShoulder(FullBodyBipedChain.RightArm, weight, offset, maxAngle);
				}
				rIKEffector.Update();
				lIKEffector.Update();
				this.updated?.Invoke(this);
			}
		}

		private void RotateShoulder(FullBodyBipedChain chain, float weight, float offset, float maxAngle)
		{
			IKEffector endEffector = ik.solver.GetEndEffector(chain);
			FBIKChain chain2 = ik.solver.GetChain(chain);
			IKMappingLimb limbMapping = ik.solver.GetLimbMapping(chain);
			Transform parentBone = limbMapping.parentBone;
			float num = 1f;
			Vector3 lhs = limbMapping.bone1.TransformDirection(boneLocalForward.normalized);
			Vector3 rhs = parentBone.TransformDirection(localDirectionUpwards.normalized);
			float value = Vector3.Dot(lhs, rhs);
			float x = Mathf.InverseLerp(-1f, 1f, value);
			num = Mathf.Lerp(m_MuertoConfig.modOnMax, 1f, x.OutPow(m_MuertoConfig.power));
			maxAngle *= num;
			Quaternion b = Quaternion.FromToRotation(GetParentBoneMap(chain).swingDirection, endEffector.position - GetParentBoneMap(chain).transform.position);
			Vector3 vector = endEffector.position - limbMapping.bone1.position;
			float num2 = chain2.nodes[0].length + chain2.nodes[1].length;
			float num3 = num * (vector.magnitude / num2 - 1f + offset);
			num3 = Mathf.Clamp(num3 * weight, 0f, 1f);
			if (!(num3 <= 0f))
			{
				Quaternion to = Quaternion.Lerp(Quaternion.identity, b, num3 * ik.solver.GetEndEffector(chain).positionWeight * ik.solver.IKPositionWeight);
				to = Quaternion.RotateTowards(Quaternion.identity, to, maxAngle);
				limbMapping.parentBone.rotation = to * limbMapping.parentBone.rotation;
			}
		}

		[Obsolete]
		private void CustomRotation(Vector3 rotation, FullBodyBipedChain chain, FullBodyBipedIK ik)
		{
			IKMappingLimb limbMapping = ik.solver.GetLimbMapping(chain);
			if (rotation != Vector3.zero)
			{
				Quaternion quaternion = Quaternion.Euler(rotation);
				limbMapping.parentBone.rotation = quaternion * limbMapping.parentBone.rotation;
				if (applyToBone1)
				{
					limbMapping.bone1.rotation = Quaternion.Inverse(quaternion) * limbMapping.bone1.rotation;
				}
			}
		}

		private IKMapping.BoneMap GetParentBoneMap(FullBodyBipedChain chain)
		{
			return ik.solver.GetLimbMapping(chain).GetBoneMap(IKMappingLimb.BoneMapType.Parent);
		}

		protected sealed override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		IHombroIKEffector IHombrosIKEffector.Obtener(Side side)
		{
			return side switch
			{
				Side.L => rIKEffector, 
				Side.R => lIKEffector, 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
		}

		IHombroIKEffector IHombrosIKEffector.Obtener(FullBodyBipedEffector effector)
		{
			return effector switch
			{
				FullBodyBipedEffector.LeftShoulder => lIKEffector, 
				FullBodyBipedEffector.RightShoulder => rIKEffector, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}

		bool IIKCustomEffector.IsEffectorOf(CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.hombroDerecho => true, 
				CustomBipedEffector.hombroIzquierdo => true, 
				_ => false, 
			};
		}

		void IIKCustomEffector.SetRotationWeightOf(CustomBipedEffector effector, float weight)
		{
			switch (effector)
			{
			case CustomBipedEffector.hombroDerecho:
				rIKEffector.rotationWeight = Mathf.Clamp01(weight);
				break;
			case CustomBipedEffector.hombroIzquierdo:
				lIKEffector.rotationWeight = Mathf.Clamp01(weight);
				break;
			}
		}

		void IIKCustomEffector.SetRotationTargetOf(CustomBipedEffector effector, Quaternion rotation)
		{
			switch (effector)
			{
			case CustomBipedEffector.hombroDerecho:
				rIKEffector.rotation = rotation;
				break;
			case CustomBipedEffector.hombroIzquierdo:
				lIKEffector.rotation = rotation;
				break;
			}
		}

		float IIKCustomEffector.GetRotationWeightOf(CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.hombroDerecho => rIKEffector.rotationWeight, 
				CustomBipedEffector.hombroIzquierdo => lIKEffector.rotationWeight, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}

		Quaternion IIKCustomEffector.GetRotationTargetOf(CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.hombroDerecho => rIKEffector.rotation, 
				CustomBipedEffector.hombroIzquierdo => lIKEffector.rotation, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}
	}
}
