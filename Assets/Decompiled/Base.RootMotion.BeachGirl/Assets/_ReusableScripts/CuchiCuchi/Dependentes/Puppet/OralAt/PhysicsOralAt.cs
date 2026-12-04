using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using Assets.TValle.BeachGirl.Runtime.IK;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.LookAt;
using InterfaceFields;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.OralAt
{
	public sealed class PhysicsOralAt : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			public bool usar = true;

			[Range(0f, 1f)]
			public float clampWeightHead = 0.5f;

			public float minAngle = 0.2f;

			public float maxAngle = 3f;
		}

		public bool debugDraw;

		public Config config = new Config();

		[SerializeField]
		[ConstraintType(typeof(ILookAtSolverIK), required = true)]
		private UnityEngine.Object m_lookAt;

		private PhysicsLookAt m_PhysicsLookAt;

		private HeadLookAtSolver m_PostPhysicsLookAtIK;

		private PostSuavizadorDeRotacionesGenerico m_postSuavizador;

		public EstadosDeBone headPhyscisStates = new EstadosDeBone();

		private Animator m_anim;

		public float LookAtWeightChangeVelocity = 1f;

		private ILookAtSolverIK lookAt => m_lookAt as ILookAtSolverIK;

		public event Action<PhysicsOralAt> postUpdating;

		public event Action<PhysicsOralAt> updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacter componentInParent = GetComponentInParent<ICharacter>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("@char", "@char null reference.");
			}
			if (m_lookAt == null)
			{
				throw new ArgumentNullException("m_lookAt", "m_lookAt null reference.");
			}
			m_PhysicsLookAt = componentInParent.GetComponentInChildren<PhysicsLookAt>();
			if (m_PhysicsLookAt == null)
			{
				throw new ArgumentNullException("m_PhysicsLookAt", "m_PhysicsLookAt null reference.");
			}
			m_PostPhysicsLookAtIK = this.GetComponentNotNull<HeadLookAtSolver>();
			m_postSuavizador = this.GetComponentNotNull<PostSuavizadorDeRotacionesGenerico>();
			m_anim = componentInParent.bodyAnimator;
			if (m_anim == null)
			{
				throw new ArgumentNullException("m_anim", "m_anim null reference.");
			}
			headPhyscisStates.Init(m_anim.GetBoneTransform(HumanBodyBones.Head), m_anim);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_PostPhysicsLookAtIK.Init(m_anim);
			m_postSuavizador.Add(m_PostPhysicsLookAtIK.head, 1f);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_PhysicsLookAt != null)
			{
				m_PhysicsLookAt.updating += M_otherPhysicsLookAt_updating;
				m_PhysicsLookAt.updated += M_otherPhysicsLookAt_updated;
			}
			if (m_PostPhysicsLookAtIK != null)
			{
				m_PostPhysicsLookAtIK.onPreSolve += OnPreSolve;
				m_PostPhysicsLookAtIK.onPostSolve += OnPostSolve;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_PhysicsLookAt != null)
			{
				m_PhysicsLookAt.updating -= M_otherPhysicsLookAt_updating;
				m_PhysicsLookAt.updated -= M_otherPhysicsLookAt_updated;
			}
			if (m_PostPhysicsLookAtIK != null)
			{
				m_PostPhysicsLookAtIK.onPreSolve -= OnPreSolve;
				m_PostPhysicsLookAtIK.onPostSolve -= OnPostSolve;
			}
		}

		private void M_otherPhysicsLookAt_updating(PhysicsLookAt obj)
		{
			headPhyscisStates.UpdatePreIKState();
			this.postUpdating?.Invoke(this);
		}

		private void M_otherPhysicsLookAt_updated(PhysicsLookAt obj)
		{
			headPhyscisStates.UpdatePostIKState();
			IKSolverLookAt solver = lookAt.mainLookAtIK.solver;
			float num = (config.usar ? solver.IKPositionWeight : 0f);
			Vector3 iKPosition = Math3d.ProjectPointOnPlane(headPhyscisStates.postIK.up, headPhyscisStates.postIK.position, headPhyscisStates.preIK.forwardPoint);
			try
			{
				if (!config.usar || solver.IKPositionWeight == 0f)
				{
					return;
				}
				float value = Vector3.Angle(headPhyscisStates.preIK.forward, headPhyscisStates.postIK.forward);
				_ = debugDraw;
				float num2 = Mathf.InverseLerp(config.minAngle, config.maxAngle, value).InPow(2f);
				num *= num2;
			}
			finally
			{
				m_PostPhysicsLookAtIK.headWeight = solver.headWeight;
				m_PostPhysicsLookAtIK.clampWeightHead = Mathf.Clamp01(config.clampWeightHead);
				m_PostPhysicsLookAtIK.clampSmoothing = solver.clampSmoothing;
				m_PostPhysicsLookAtIK.IKPositionWeight = Mathf.MoveTowards(m_PostPhysicsLookAtIK.IKPositionWeight, num, LookAtWeightChangeVelocity * Time.deltaTime);
				m_PostPhysicsLookAtIK.IKPosition = iKPosition;
				m_PostPhysicsLookAtIK.Solve();
			}
			this.updated?.Invoke(this);
		}

		private void OnPreSolve(HeadLookAtSolver obj)
		{
			m_postSuavizador.OnPreIKUpdate();
		}

		private void OnPostSolve(HeadLookAtSolver obj)
		{
			m_postSuavizador.OnPostIKUpdate();
		}
	}
}
