using System;
using Assets.TValle.BeachGirl.Runtime.IK;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using InterfaceFields;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.LookAt
{
	public sealed class PhysicsLookAt : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			public bool usar = true;

			public float clampWeightHeadMod = 1f;

			public float minAngle = 2f;

			public float maxAngle = 10f;
		}

		public bool debugDraw;

		public Config config = new Config();

		[SerializeField]
		[ConstraintType(typeof(ILookAtIK), required = true)]
		private UnityEngine.Object m_lookAt;

		private IPhysicsIKJustUpdater m_updater;

		private HeadLookAtSolver m_PostPhysicsLookAtIK;

		private PostSuavizadorDeRotacionesGenerico m_postSuavizador;

		public EstadosDeBone headPhyscisStates = new EstadosDeBone();

		private Animator m_anim;

		public float LookAtWeightChangeVelocity = 0.5f;

		private ILookAtIK lookAt => m_lookAt as ILookAtIK;

		public event Action<PhysicsLookAt> updating;

		public event Action<PhysicsLookAt> updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacter componentInParent = GetComponentInParent<ICharacter>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("@char", "@char null reference.");
			}
			m_updater = componentInParent.GetComponentInChildren<IPhysicsIKJustUpdater>();
			if (m_lookAt == null)
			{
				throw new ArgumentNullException("m_lookAt", "m_lookAt null reference.");
			}
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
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
			if (m_updater != null)
			{
				m_updater.physicsIKJustUpdated += M_updater_physicsIKUpdated;
				m_updater.physicsIKJustUpdating += M_updater_physicsIKUpdating;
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
			if (m_updater != null)
			{
				m_updater.physicsIKJustUpdated -= M_updater_physicsIKUpdated;
				m_updater.physicsIKJustUpdating -= M_updater_physicsIKUpdating;
			}
			if (m_PostPhysicsLookAtIK != null)
			{
				m_PostPhysicsLookAtIK.onPreSolve -= OnPreSolve;
				m_PostPhysicsLookAtIK.onPostSolve -= OnPostSolve;
			}
		}

		private void M_updater_physicsIKUpdating(IPhysicsIKJustUpdater obj)
		{
			this.updating?.Invoke(this);
			headPhyscisStates.UpdatePreIKState();
		}

		private void M_updater_physicsIKUpdated(IPhysicsIKJustUpdater obj)
		{
			headPhyscisStates.UpdatePostIKState();
			IKSolverLookAt solver = lookAt.mainLookAtIK.solver;
			float num = (config.usar ? solver.IKPositionWeight : 0f);
			Vector3 iKPosition = Math3d.ProjectPointOnPlane(headPhyscisStates.postIK.up, headPhyscisStates.postIK.position, solver.IKPosition);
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
				m_PostPhysicsLookAtIK.clampWeightHead = solver.clampWeightHead * config.clampWeightHeadMod;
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
