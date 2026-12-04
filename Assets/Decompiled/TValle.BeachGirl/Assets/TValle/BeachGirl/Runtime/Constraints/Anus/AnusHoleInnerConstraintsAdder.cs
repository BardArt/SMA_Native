using System;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts.Vags;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Constraints.Anus
{
	public class AnusHoleInnerConstraintsAdder : ConstraintsAdder
	{
		[Header("Hole data")]
		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_anusHoleStart_Par;

		[Header("Anus data")]
		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_anusRootHoleStart_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_anusRootToRectus_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Anus_000_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Anus_001_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Anus_002_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Anus_003_Par;

		[Header("Rectus data")]
		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Rectus_000_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Rectus_001_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Rectus_002_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Rectus_003_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Rectus_004_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Rectus_005_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Rectus_006_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Rectus_007_Par;

		[Header("Intestinal data")]
		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Intestinal_RootToPenisEnd_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Intestinal_000_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Intestinal_001_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Intestinal_002_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Intestinal_003_Par;

		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_Intestinal_004_Par;

		[Header("OverIntestinal data")]
		[SerializeField]
		private VagHoleInnerConstraintsAdder.Par m_OverIntestinal_RootToPenisEnd_Par;

		[Header("Hole Constraints")]
		public ChildOfPhysicsUser m_anusHoleStart;

		[Header("Anus Constraints")]
		public ChildOfFixedUser m_anusRootHoleStart;

		public StretchToFixedUser m_anusRootToRectusRoot;

		public StretchToPhysicsUserForSkeleton m_Anus_000;

		public StretchToPhysicsUserForSkeleton m_Anus_001;

		public StretchToPhysicsUserForSkeleton m_Anus_002;

		public StretchToPhysicsUserForSkeleton m_Anus_003;

		[Header("Rectus Constraints")]
		public StretchToPhysicsUserForSkeleton m_Rectus_000;

		public StretchToPhysicsUserForSkeleton m_Rectus_001;

		public StretchToPhysicsUserForSkeleton m_Rectus_002;

		public StretchToPhysicsUserForSkeleton m_Rectus_003;

		public StretchToPhysicsUserForSkeleton m_Rectus_004;

		public StretchToPhysicsUserForSkeleton m_Rectus_005;

		public StretchToPhysicsUserForSkeleton m_Rectus_006;

		public StretchToPhysicsUserForSkeleton m_Rectus_007;

		[Header("Intestinal Constraints")]
		public StretchToPhysicsUserForSkeleton m_Intestinal_RootToPenisEnd;

		public StretchToPhysicsUserForSkeleton m_Intestinal_000;

		public StretchToPhysicsUserForSkeleton m_Intestinal_001;

		public StretchToPhysicsUserForSkeleton m_Intestinal_002;

		public StretchToPhysicsUserForSkeleton m_Intestinal_003;

		public StretchToPhysicsUserForSkeleton m_Intestinal_004;

		[Header("OverIntestinal Constraints")]
		public StretchToPhysicsUserForSkeleton m_OverIntestinal_RootToPenisEnd;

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

		public StretchToConfig stretchToOverIntestinalConfiguracion = new StretchToConfig
		{
			upwardAxis = Vector3.up,
			volumeVariation = 1f
		};

		public StretchToConfig stretchToLastIntestinoConfiguracion = new StretchToConfig
		{
			upwardAxis = Vector3.up,
			volumeVariation = 0f,
			minZScale = 1f,
			maxZScale = 1f
		};

		protected override void OnInit()
		{
			CreateAndInitConstraint(ref m_anusHoleStart, m_anusHoleStart_Par.self, m_anusHoleStart_Par.other, childOfConfig, esCopier: false);
			CreateAndInitConstraint(ref m_Intestinal_RootToPenisEnd, m_Intestinal_RootToPenisEnd_Par.self.name, m_Intestinal_RootToPenisEnd_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_OverIntestinal_RootToPenisEnd, m_OverIntestinal_RootToPenisEnd_Par.self.name, m_OverIntestinal_RootToPenisEnd_Par.other.name, stretchToOverIntestinalConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_anusRootHoleStart, m_anusRootHoleStart_Par.self, m_anusRootHoleStart_Par.other, childOfConfig);
			CreateAndInitConstraint(ref m_anusRootToRectusRoot, m_anusRootToRectus_Par.self, m_anusRootToRectus_Par.other, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Anus_000, m_Anus_000_Par.self.name, m_Anus_000_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Anus_001, m_Anus_001_Par.self.name, m_Anus_001_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Anus_002, m_Anus_002_Par.self.name, m_Anus_002_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Anus_003, m_Anus_003_Par.self.name, m_Anus_003_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Rectus_000, m_Rectus_000_Par.self.name, m_Rectus_000_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Rectus_001, m_Rectus_001_Par.self.name, m_Rectus_001_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Rectus_002, m_Rectus_002_Par.self.name, m_Rectus_002_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Rectus_003, m_Rectus_003_Par.self.name, m_Rectus_003_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Rectus_004, m_Rectus_004_Par.self.name, m_Rectus_004_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Rectus_005, m_Rectus_005_Par.self.name, m_Rectus_005_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Rectus_006, m_Rectus_006_Par.self.name, m_Rectus_006_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Rectus_007, m_Rectus_007_Par.self.name, m_Rectus_007_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Intestinal_000, m_Intestinal_000_Par.self.name, m_Intestinal_000_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Intestinal_001, m_Intestinal_001_Par.self.name, m_Intestinal_001_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Intestinal_002, m_Intestinal_002_Par.self.name, m_Intestinal_002_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Intestinal_003, m_Intestinal_003_Par.self.name, m_Intestinal_003_Par.other.name, stretchToConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref m_Intestinal_004, m_Intestinal_004_Par.self.name, m_Intestinal_004_Par.other.name, stretchToLastIntestinoConfiguracion, dampedTrackConfig);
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
	}
}
