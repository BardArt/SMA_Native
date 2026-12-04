using System;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts.Vags
{
	public class VagHoleInnerConstraintsAdder : ConstraintsAdder
	{
		[Serializable]
		public class Par
		{
			public Transform self;

			public Transform other;
		}

		[Header("Hole data")]
		[SerializeField]
		private Par m_vagHoleStart_Par;

		[Header("Canal data")]
		[SerializeField]
		private Par m_canalToStart_Par;

		[SerializeField]
		private Par m_canal_000_Par;

		[SerializeField]
		private Par m_canal_001_Par;

		[SerializeField]
		private Par m_canal_002_Par;

		[SerializeField]
		private Par m_canal_003_Par;

		[SerializeField]
		private Par m_canal_004_Par;

		[SerializeField]
		private Par m_canal_005_Par;

		[Header("Capsule data")]
		[SerializeField]
		private Par m_cervixCapsule_000_Par;

		[SerializeField]
		private Par m_cervixCapsule_001_Par;

		[Header("Over Canal data")]
		[SerializeField]
		private Par m_overCanal_Par;

		[Header("Hole Constraints")]
		public ChildOfPhysicsUser m_vagHoleStart;

		[Header("Canal Constraints")]
		public StretchToPhysicsUserForSkeleton m_canalToStart;

		public StretchToPhysicsUserForSkeleton m_canal_000;

		public StretchToPhysicsUserForSkeleton m_canal_001;

		public StretchToPhysicsUserForSkeleton m_canal_002;

		public StretchToPhysicsUserForSkeleton m_canal_003;

		public StretchToPhysicsUserForSkeleton m_canal_004;

		public StretchToPhysicsUserForSkeleton m_canal_005;

		[Header("Capsule Constraints")]
		public StretchToPhysicsUserForSkeleton m_cervixCapsule_000;

		public StretchToPhysicsUserForSkeleton m_cervixCapsule_001;

		[Header("Over Canal Constraints")]
		public DampedTrackPhysicsUserForSkeleton m_overCanal;

		[Header("Configs")]
		public ChildOfConfig childOfConfig = new ChildOfConfig();

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
		{
			forwardAxis = Vector3.forward
		};

		public StretchToConfig stretchToConfiguracion = new StretchToConfig
		{
			upwardAxis = Vector3.up,
			volumeVariation = 0f
		};

		protected override void OnInit()
		{
			Add();
		}

		private void Add()
		{
			CreateAndInitConstraint(ref m_vagHoleStart, m_vagHoleStart_Par.self, m_vagHoleStart_Par.other, childOfConfig, esCopier: false);
			CreateAndInitConstraint(ref m_canalToStart, m_canalToStart_Par.self.name, m_canalToStart_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_canal_000, m_canal_000_Par.self.name, m_canal_000_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_canal_001, m_canal_001_Par.self.name, m_canal_001_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_canal_002, m_canal_002_Par.self.name, m_canal_002_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_canal_003, m_canal_003_Par.self.name, m_canal_003_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_canal_004, m_canal_004_Par.self.name, m_canal_004_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_canal_005, m_canal_005_Par.self.name, m_canal_005_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_cervixCapsule_000, m_cervixCapsule_000_Par.self.name, m_cervixCapsule_000_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_cervixCapsule_001, m_cervixCapsule_001_Par.self.name, m_cervixCapsule_001_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_overCanal, m_overCanal_Par.self.name, m_overCanal_Par.other.name, dampedTrackConfig);
		}

		private void CreateAndInitConstraint(ref ChildOfPhysicsUser constraint, Transform constrained, Transform target, ChildOfConfig config, bool esCopier)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained.name);
			constraint.config = config;
			if (esCopier)
			{
				Transform parent = constrained.parent;
				constrained.parent = target;
				constrained.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
				constrained.localScale = Vector3.one;
				constrained.parent = parent;
			}
			constraint.SetReferences(constrained, target);
		}

		private void CreateAndInitConstraint(ref ChildOfFixedUser constraint, Transform constrained, Transform target, ChildOfConfig config)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained.name);
			constraint.config = config;
			constraint.SetReferences(constrained, target);
		}

		private void CreateAndInitConstraint(ref StretchToFixedUser constraint, Transform constrained, Transform target, StretchToConfig stretchToConfig, DampedTrackConfig dampedTrackConfig)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained.name);
			constraint.stretchToConfig = stretchToConfig;
			constraint.dampedTrackConfig = dampedTrackConfig;
			constraint.Init(constrained, target);
		}

		private void CreateAndInitConstraint(ref StretchToPhysicsUserForSkeleton constraint, string constrained, string target, StretchToConfig stretchToConfig, DampedTrackConfig dampedTrackConfig)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained);
			constraint.stretchToConfig = stretchToConfig;
			constraint.dampedTrackConfig = dampedTrackConfig;
			constraint.Init(constrainedSkeleton, constrained, target);
		}

		private void CreateAndInitConstraint(ref DampedTrackPhysicsUserForSkeleton constraint, string constrained, string target, DampedTrackConfig dampedTrackConfig)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained);
			constraint.dampedTrackConfig = dampedTrackConfig;
			constraint.Init(constrainedSkeleton, constrained, target);
		}
	}
}
