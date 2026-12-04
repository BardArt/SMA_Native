using System;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts.Vags
{
	public class VagMiddleConstraintsAdder : ConstraintsAdder
	{
		public StretchToPhysicsUserForSkeleton m_clitBaseToClitBasePunta;

		public StretchToPhysicsUserForSkeleton m_clitTo002;

		public StretchToPhysicsUserForSkeleton m_002To001;

		public StretchToPhysicsUserForSkeleton m_001To000;

		public StretchToPhysicsUserForSkeleton m_000ToVagHoleF;

		public MaintainRatioBetweenTwoPointsPhysicsUserForSkeleton m_middle_000;

		public MaintainRatioBetweenTwoPointsPhysicsUserForSkeleton m_middle_001;

		public MaintainRatioBetweenTwoPointsPhysicsUserForSkeleton m_middle_002;

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
		{
			forwardAxis = Vector3.forward
		};

		public StretchToConfig stretchToConfig = new StretchToConfig
		{
			upwardAxis = Vector3.up
		};

		protected override void OnInit()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string dEFVagClit_ = instance.DEFVagClit_001;
			string dEFVagClitBaseToMiddle = instance.DEFVagClitBaseToMiddle;
			string dEFVagMiddle_ = instance.DEFVagMiddle_002;
			string dEFVagMiddle_2 = instance.DEFVagMiddle_001;
			string dEFVagMiddle_3 = instance.DEFVagMiddle_000;
			string vagClitBase_ = instance.VagClitBase_001;
			string vagMiddle_ = instance.VagMiddle_002;
			string vagMiddle_2 = instance.VagMiddle_001;
			string vagMiddle_3 = instance.VagMiddle_000;
			string vagHole_F = instance.VagHole_F;
			CreateAndInitConstraint(ref m_clitBaseToClitBasePunta, dEFVagClit_, vagClitBase_, stretchToConfig, dampedTrackConfig);
			CreateAndInitConstraint(ref m_clitTo002, dEFVagClitBaseToMiddle, vagMiddle_, stretchToConfig, dampedTrackConfig);
			CreateAndInitConstraint(ref m_002To001, dEFVagMiddle_, vagMiddle_2, stretchToConfig, dampedTrackConfig);
			CreateAndInitConstraint(ref m_001To000, dEFVagMiddle_2, vagMiddle_3, stretchToConfig, dampedTrackConfig);
			CreateAndInitConstraint(ref m_000ToVagHoleF, dEFVagMiddle_3, vagHole_F, stretchToConfig, dampedTrackConfig);
			string vagMiddle_4 = instance.VagMiddle_000;
			string vagMiddle_5 = instance.VagMiddle_001;
			string vagMiddle_6 = instance.VagMiddle_002;
			string vagHole_F2 = instance.VagHole_F;
			string vagHole_F3 = instance.VagHole_F;
			string vagHole_F4 = instance.VagHole_F;
			string vagClitBase_2 = instance.VagClitBase_001;
			string vagClitBase_3 = instance.VagClitBase_001;
			string vagClitBase_4 = instance.VagClitBase_001;
			CreateAndInitConstraint(ref m_middle_000, vagMiddle_4, vagHole_F2, vagClitBase_2);
			CreateAndInitConstraint(ref m_middle_001, vagMiddle_5, vagHole_F3, vagClitBase_3);
			CreateAndInitConstraint(ref m_middle_002, vagMiddle_6, vagHole_F4, vagClitBase_4);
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

		private void CreateAndInitConstraint(ref MaintainRatioBetweenTwoPointsPhysicsUserForSkeleton constraint, string constrained, string target1, string target2)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained);
			constraint.Init(constrainedSkeleton, constrained, target1, target2);
		}
	}
}
