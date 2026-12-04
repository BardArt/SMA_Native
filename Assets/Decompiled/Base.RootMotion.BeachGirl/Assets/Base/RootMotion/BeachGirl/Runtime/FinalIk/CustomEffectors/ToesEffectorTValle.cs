using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.CustomEffectors
{
	public class ToesEffectorTValle : CustomMonobehaviour, IToesIKEffector, IIKCustomEffector
	{
		[Serializable]
		public class ToeEffecor : IToeIKEffector
		{
			[Range(0f, 1f)]
			[SerializeField]
			private float m_rotationWeight;

			[SerializeField]
			private Quaternion m_rotation;

			[SerializeField]
			private Vector3 m_offsetRotation;

			[SerializeField]
			private Transform m_heelBone;

			[SerializeField]
			private Transform m_toesBone;

			private ToesEffectorTValle m_effector;

			private Quaternion m_offSetToForward;

			private Quaternion m_defaultLocalRotation;

			public float rotationWeight
			{
				get
				{
					return m_rotationWeight;
				}
				set
				{
					m_rotationWeight = value;
				}
			}

			public Quaternion rotation
			{
				get
				{
					return m_rotation;
				}
				set
				{
					m_rotation = value;
				}
			}

			public Vector3 offsetRotation
			{
				get
				{
					return m_offsetRotation;
				}
				set
				{
					m_offsetRotation = value;
				}
			}

			public Quaternion defaultLocalRotation => m_defaultLocalRotation;

			public void Init(Side side, ToesEffectorTValle effector, Animator anim)
			{
				m_effector = effector;
				switch (side)
				{
				case Side.L:
					m_heelBone = anim.GetBoneTransform(HumanBodyBones.LeftFoot);
					m_toesBone = anim.GetBoneTransform(HumanBodyBones.LeftToes);
					break;
				case Side.R:
					m_heelBone = anim.GetBoneTransform(HumanBodyBones.RightFoot);
					m_toesBone = anim.GetBoneTransform(HumanBodyBones.RightToes);
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
				m_defaultLocalRotation = Quaternion.Inverse(m_heelBone.rotation) * m_toesBone.rotation;
				m_offSetToForward = Quaternion.Inverse(m_toesBone.rotation) * anim.transform.rotation;
			}

			public void Solve()
			{
				float num = rotationWeight;
				if (num > 0f || m_offsetRotation.sqrMagnitude != 0f)
				{
					Quaternion a = m_toesBone.rotation;
					if (num > 0f)
					{
						a = Quaternion.Slerp(a, rotation, rotationWeight);
					}
					if (m_offsetRotation.sqrMagnitude != 0f)
					{
						a *= Quaternion.Euler(m_offSetToForward * m_offsetRotation);
					}
					m_toesBone.rotation = a;
				}
			}
		}

		private static List<CustomBipedEffector> m_effectorsTypes = new List<CustomBipedEffector>
		{
			CustomBipedEffector.toeDerecho,
			CustomBipedEffector.toeIzquierdo
		};

		private FullBodyBipedIK ik;

		[SerializeField]
		private ToeEffecor m_derecho = new ToeEffecor();

		[SerializeField]
		private ToeEffecor m_izquierdo = new ToeEffecor();

		private IIKUpdater m_updater;

		private int m_IKID;

		public IToeIKEffector derecho => m_derecho;

		public IToeIKEffector izquierdo => m_izquierdo;

		public IReadOnlyList<CustomBipedEffector> effectorsTypes => m_effectorsTypes;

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
			m_updater.onSingleIKUpdatingPass1 += OnIkUpdaterPass;
			m_updater.onSingleIKUpdatedPass1 += OnIkUpdaterPass;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_updater != null)
			{
				m_updater.onSingleIKUpdatingPass1 -= OnIkUpdaterPass;
				m_updater.onSingleIKUpdatedPass1 -= OnIkUpdaterPass;
			}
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
			m_izquierdo.Init(Side.L, this, animator);
			m_derecho.Init(Side.R, this, animator);
		}

		private void OnIkUpdaterPass(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (m_IKID == IKEventData.id && PassEventData.esUltimo)
			{
				RotateToes();
			}
		}

		private void RotateToes()
		{
			if (!(ik == null))
			{
				m_derecho.Solve();
				m_izquierdo.Solve();
			}
		}

		public Quaternion GetRotationTargetOf(CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.toeIzquierdo => m_izquierdo.rotation, 
				CustomBipedEffector.toeDerecho => m_derecho.rotation, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}

		public float GetRotationWeightOf(CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.toeIzquierdo => m_izquierdo.rotationWeight, 
				CustomBipedEffector.toeDerecho => m_derecho.rotationWeight, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}

		public bool IsEffectorOf(CustomBipedEffector effector)
		{
			if (effector == CustomBipedEffector.toeIzquierdo || effector == CustomBipedEffector.toeDerecho)
			{
				return true;
			}
			return false;
		}

		public void SetRotationTargetOf(CustomBipedEffector effector, Quaternion rotation)
		{
			switch (effector)
			{
			case CustomBipedEffector.toeIzquierdo:
				m_izquierdo.rotation = rotation;
				break;
			case CustomBipedEffector.toeDerecho:
				m_derecho.rotation = rotation;
				break;
			default:
				throw new ArgumentOutOfRangeException(effector.ToString());
			}
		}

		public void SetRotationWeightOf(CustomBipedEffector effector, float weight)
		{
			switch (effector)
			{
			case CustomBipedEffector.toeIzquierdo:
				m_izquierdo.rotationWeight = weight;
				break;
			case CustomBipedEffector.toeDerecho:
				m_derecho.rotationWeight = weight;
				break;
			default:
				throw new ArgumentOutOfRangeException(effector.ToString());
			}
		}
	}
}
