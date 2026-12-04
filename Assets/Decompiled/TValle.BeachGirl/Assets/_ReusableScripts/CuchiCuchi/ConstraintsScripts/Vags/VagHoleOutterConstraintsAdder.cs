using System;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts.Vags
{
	public class VagHoleOutterConstraintsAdder : ConstraintsAdder
	{
		[Serializable]
		public class Par
		{
			public Transform self;

			public Transform other;
		}

		[Header("Canal data")]
		[SerializeField]
		private Par m_internalsRootPar;

		[SerializeField]
		private Par m_canal000Par;

		[SerializeField]
		private Par m_canal001Par;

		[SerializeField]
		private Par m_canal002Par;

		[SerializeField]
		private Par m_canal003Par;

		[SerializeField]
		private Par m_canal004Par;

		[SerializeField]
		private Par m_canal005Par;

		[Header("Capsule data")]
		[SerializeField]
		private Par m_capsule000Par;

		[SerializeField]
		private Par m_capsule001Par;

		[Header("Uterus data")]
		[SerializeField]
		private Par m_cervix001Par;

		[SerializeField]
		private Par m_uterusTipPar;

		[SerializeField]
		private Par m_uterus000Par;

		[SerializeField]
		private Par m_uterus001Par;

		[SerializeField]
		private Par m_uterus002Par;

		[Header("Over Canal data")]
		[SerializeField]
		private Par m_overCanal000Par;

		[SerializeField]
		private Par m_overCanal001Par;

		[SerializeField]
		private Par m_overCanal002Par;

		[SerializeField]
		private Par m_overCanal003Par;

		[Header("Hole Constraints")]
		public ChildOfGuiaPhysicsUser m_InternalVaginaRoot;

		[Header("Canal Constraints")]
		public ChildOfGuiaPhysicsUser m_canal_000;

		public ChildOfGuiaPhysicsUser m_canal_001;

		public ChildOfGuiaPhysicsUser m_canal_002;

		public ChildOfGuiaPhysicsUser m_canal_003;

		public ChildOfGuiaPhysicsUser m_canal_004;

		public ChildOfGuiaPhysicsUser m_canal_005;

		[Header("Capsule Constraints")]
		public ChildOfGuiaPhysicsUser m_CervixCapsule_000;

		public ChildOfGuiaPhysicsUser m_CervixCapsule_001;

		[Header("Uterus Constraints")]
		public ChildOfGuiaPhysicsUser m_Cervix_001;

		public ChildOfGuiaPhysicsUser m_uterusTip;

		public ChildOfGuiaPhysicsUser m_uterus000;

		public ChildOfGuiaPhysicsUser m_uterus001;

		public ChildOfGuiaPhysicsUser m_uterus002;

		[Header("Over Canal Constraints")]
		public ChildOfGuiaPhysicsUser m_overCanal_000;

		public ChildOfGuiaPhysicsUser m_overCanal_001;

		public ChildOfGuiaPhysicsUser m_overCanal_002;

		public ChildOfGuiaPhysicsUser m_overCanal_003;

		[Header("Configs")]
		public ChildOfConfig childOfConfig = new ChildOfConfig();

		public ChildOfConfig childOfConfigCanal000 = new ChildOfConfig();

		public ChildOfConfig childOfConfigCanal001 = new ChildOfConfig();

		public ChildOfConfig childOfConfigCanal002 = new ChildOfConfig();

		public ChildOfConfig childOfConfigCanal003 = new ChildOfConfig();

		public ChildOfConfig childOfConfigCanal004 = new ChildOfConfig();

		public ChildOfConfig childOfConfigCanal005 = new ChildOfConfig();

		public ChildOfConfig childOfConfigCapsule = new ChildOfConfig();

		public ChildOfConfig childOfConfigUterus = new ChildOfConfig
		{
			usarScala = false,
			usarPosicion = false
		};

		public ChildOfConfig childOfConfigOvercanal = new ChildOfConfig
		{
			usarScala = false,
			usarRotacion = false
		};

		protected override void OnInit()
		{
			Add();
		}

		private void Add()
		{
			CreateAndInitConstraint(ref m_InternalVaginaRoot, m_internalsRootPar.self, m_internalsRootPar.other, childOfConfig, esCopier: true);
			CreateAndInitConstraint(ref m_canal_000, m_canal000Par.self, m_canal000Par.other, childOfConfigCanal000, esCopier: true);
			CreateAndInitConstraint(ref m_canal_001, m_canal001Par.self, m_canal001Par.other, childOfConfigCanal001, esCopier: true);
			CreateAndInitConstraint(ref m_canal_002, m_canal002Par.self, m_canal002Par.other, childOfConfigCanal002, esCopier: true);
			CreateAndInitConstraint(ref m_canal_003, m_canal003Par.self, m_canal003Par.other, childOfConfigCanal003, esCopier: true);
			CreateAndInitConstraint(ref m_canal_004, m_canal004Par.self, m_canal004Par.other, childOfConfigCanal004, esCopier: true);
			CreateAndInitConstraint(ref m_canal_005, m_canal005Par.self, m_canal005Par.other, childOfConfigCanal005, esCopier: true);
			CreateAndInitConstraint(ref m_CervixCapsule_000, m_capsule000Par.self, m_capsule000Par.other, childOfConfigCapsule, esCopier: true);
			CreateAndInitConstraint(ref m_CervixCapsule_001, m_capsule001Par.self, m_capsule001Par.other, childOfConfigCapsule, esCopier: true);
			CreateAndInitConstraint(ref m_Cervix_001, m_cervix001Par.self, m_cervix001Par.other, childOfConfig, esCopier: true);
			CreateAndInitConstraint(ref m_uterusTip, m_uterusTipPar.self, m_uterusTipPar.other, childOfConfig, esCopier: true);
			CreateAndInitConstraint(ref m_uterus000, m_uterus000Par.self, m_uterus000Par.other, childOfConfigUterus, esCopier: true);
			CreateAndInitConstraint(ref m_uterus001, m_uterus001Par.self, m_uterus001Par.other, childOfConfigUterus, esCopier: true);
			CreateAndInitConstraint(ref m_uterus002, m_uterus002Par.self, m_uterus002Par.other, childOfConfigUterus, esCopier: true);
			CreateAndInitConstraint(ref m_overCanal_000, m_overCanal000Par.self, m_overCanal000Par.other, childOfConfigOvercanal, esCopier: true);
			CreateAndInitConstraint(ref m_overCanal_001, m_overCanal001Par.self, m_overCanal001Par.other, childOfConfigOvercanal, esCopier: true);
			CreateAndInitConstraint(ref m_overCanal_002, m_overCanal002Par.self, m_overCanal002Par.other, childOfConfigOvercanal, esCopier: true);
			CreateAndInitConstraint(ref m_overCanal_003, m_overCanal003Par.self, m_overCanal003Par.other, childOfConfigOvercanal, esCopier: true);
		}

		private void CreateAndInitConstraint(ref ChildOfGuiaPhysicsUser constraint, Transform constrained, Transform target, ChildOfConfig config, bool esCopier)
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
