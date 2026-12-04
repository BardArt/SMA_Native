using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	public class HeadChainEffectorTValle : CustomUpdatedMonobehaviourBase, IIKCustomEffector
	{
		[Serializable]
		public class Punto
		{
			[SerializeField]
			private bool m_resetOffsetRotation = true;

			[SerializeField]
			private bool debugDraw;

			public Transform bone;

			public Transform rootBone;

			[Range(0f, 1f)]
			public float rotationWeight;

			public Quaternion rotation = Quaternion.identity;

			public Vector3 offsetRotation;

			public float smoothOffsetRotationSpeed = 250f;

			public Vector3 smoothOffsetRotation;

			[SerializeField]
			[ReadOnlyUI]
			private Vector3 m_smoothOffsetRotation;

			private Quaternion m_initialLocalRotation;

			private Quaternion m_initialLocalRotationFromRoot;

			private Vector3 m_initialLocalPosition;

			private Quaternion m_offSetToForward;

			private Quaternion m_rootOffSetToForward;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_currentAnglesFromRoot;

			private Quaternion m_currentLocalFromRootRotation;

			[NonSerialized]
			private float m_lastUpdateTime;

			[NonSerialized]
			private bool init;

			[SerializeField]
			private float m_minSmoothValue = 0.01f;

			[SerializeField]
			private float m_inPowSmooth = 1.1f;

			public bool resetOffsetRotation => m_resetOffsetRotation;

			public bool activo
			{
				get
				{
					if (bone != null)
					{
						return rootBone != null;
					}
					return false;
				}
			}

			public Quaternion initialFromRootCurrentWorldRotation => rootBone.rotation * m_initialLocalRotationFromRoot * m_offSetToForward;

			public Quaternion initialCurrentWorldRotation => rootBone.rotation * m_initialLocalRotation * m_offSetToForward;

			public Quaternion currentWorldRotation => bone.rotation * m_offSetToForward;

			public Vector3 currentAnglesFromRoot => m_currentAnglesFromRoot;

			public Quaternion currentLocalFromRootRotation => m_currentLocalFromRootRotation;

			public Vector3 currentSmoothOffsetRotation => m_smoothOffsetRotation;

			public void Init(Animator anim)
			{
				if (anim == null)
				{
					throw new ArgumentNullException("anim", "anim null reference.");
				}
				if (activo && !init)
				{
					if (rotation.x == 0f && rotation.y == 0f && rotation.z == 0f && rotation.w == 0f)
					{
						rotation = Quaternion.identity;
					}
					init = true;
					m_initialLocalRotation = bone.localRotation;
					m_initialLocalPosition = bone.localPosition;
					m_initialLocalRotationFromRoot = Quaternion.Inverse(rootBone.rotation) * bone.rotation;
					m_offSetToForward = Quaternion.Inverse(bone.rotation) * anim.transform.rotation;
					m_rootOffSetToForward = Quaternion.Inverse(rootBone.rotation) * anim.transform.rotation;
				}
			}

			public void ForceSmooth()
			{
				m_smoothOffsetRotation = offsetRotation;
				offsetRotation = Vector3.zero;
			}

			public void FixTransforms()
			{
				if (activo && init)
				{
					bone.localRotation = m_initialLocalRotation;
					bone.localPosition = m_initialLocalPosition;
				}
			}

			public void Actualizar()
			{
				try
				{
					if (!activo || !init)
					{
						return;
					}
					Quaternion quaternion = bone.rotation * m_offSetToForward;
					Quaternion quaternion2 = rootBone.rotation * m_rootOffSetToForward;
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
						Quaternion a = bone.rotation;
						if (rotationWeight > 0f)
						{
							a = Quaternion.Slerp(a, rotation, rotationWeight);
						}
						if (vector.sqrMagnitude != 0f)
						{
							a *= Quaternion.Euler(m_offSetToForward * vector);
						}
						bone.rotation = a;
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
		}

		public bool fixTransforms = true;

		protected IIKUpdater m_updater;

		public Punto cuello1 = new Punto();

		public Punto cuello2 = new Punto();

		public Punto head = new Punto();

		private FullBodyBipedIK m_ik;

		private static List<CustomBipedEffector> m_effectorsTypes = new List<CustomBipedEffector>
		{
			CustomBipedEffector.cuello1,
			CustomBipedEffector.cuello2,
			CustomBipedEffector.head
		};

		IReadOnlyList<CustomBipedEffector> IIKCustomEffector.effectorsTypes => m_effectorsTypes;

		public event Action<HeadChainEffectorTValle> updating;

		public event Action<HeadChainEffectorTValle> updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_ik = GetComponentInParent<FullBodyBipedIK>();
			if (m_ik == null)
			{
				throw new ArgumentNullException("m_ik", "m_ik null reference.");
			}
			if (m_ik.solver.initiated)
			{
				OnPostInitiate();
				return;
			}
			IKSolverFullBodyBiped solver = m_ik.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostInitiate, new IKSolver.UpdateDelegate(OnPostInitiate));
		}

		private void OnPostInitiate()
		{
			IKSolverFullBodyBiped solver = m_ik.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostInitiate, new IKSolver.UpdateDelegate(OnPostInitiate));
			ICharacterRoot root = this.GetRoot();
			cuello1.Init(root.bodyAnimator);
			cuello2.Init(root.bodyAnimator);
			head.Init(root.bodyAnimator);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.onFixingTransforms += M_updater_iKsFixedTransforms;
			m_updater.onSingleIKUpdatedPass1 += OnPassed;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_updater.onFixingTransforms -= M_updater_iKsFixedTransforms;
			m_updater.onSingleIKUpdatedPass1 -= OnPassed;
		}

		private void M_updater_iKsFixedTransforms(IIKUpdater obj)
		{
			FixTransforms();
		}

		public void FixTransforms()
		{
			cuello1.FixTransforms();
			cuello2.FixTransforms();
			head.FixTransforms();
		}

		public void Actualizar()
		{
			this.updating?.Invoke(this);
			cuello1.Actualizar();
			cuello2.Actualizar();
			head.Actualizar();
			this.updated?.Invoke(this);
		}

		private void OnPassed(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (!(IK != m_ik) && PassEventData.index <= 0)
			{
				Actualizar();
			}
		}

		bool IIKCustomEffector.IsEffectorOf(CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.head => true, 
				CustomBipedEffector.cuello1 => true, 
				CustomBipedEffector.cuello2 => true, 
				_ => false, 
			};
		}

		void IIKCustomEffector.SetRotationWeightOf(CustomBipedEffector effector, float weight)
		{
			switch (effector)
			{
			case CustomBipedEffector.head:
				head.rotationWeight = Mathf.Clamp01(weight);
				break;
			case CustomBipedEffector.cuello1:
				cuello1.rotationWeight = Mathf.Clamp01(weight);
				break;
			case CustomBipedEffector.cuello2:
				cuello2.rotationWeight = Mathf.Clamp01(weight);
				break;
			case CustomBipedEffector.head | CustomBipedEffector.cuello1:
				break;
			}
		}

		void IIKCustomEffector.SetRotationTargetOf(CustomBipedEffector effector, Quaternion rotation)
		{
			switch (effector)
			{
			case CustomBipedEffector.head:
				head.rotation = rotation;
				break;
			case CustomBipedEffector.cuello1:
				cuello1.rotation = rotation;
				break;
			case CustomBipedEffector.cuello2:
				cuello2.rotation = rotation;
				break;
			case CustomBipedEffector.head | CustomBipedEffector.cuello1:
				break;
			}
		}

		float IIKCustomEffector.GetRotationWeightOf(CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.head => head.rotationWeight, 
				CustomBipedEffector.cuello1 => cuello1.rotationWeight, 
				CustomBipedEffector.cuello2 => cuello2.rotationWeight, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}

		Quaternion IIKCustomEffector.GetRotationTargetOf(CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.head => head.rotation, 
				CustomBipedEffector.cuello1 => cuello1.rotation, 
				CustomBipedEffector.cuello2 => cuello2.rotation, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}
	}
}
