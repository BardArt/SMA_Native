using System;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts.Anus
{
	public class AnusHoleConstraintsAdder : ConstraintsAdder
	{
		public StretchToPhysicsUserForSkeleton inner_000_l;

		public StretchToPhysicsUserForSkeleton inner_001_l;

		public StretchToPhysicsUserForSkeleton inner_002_l;

		public StretchToPhysicsUserForSkeleton inner_003_l;

		public StretchToPhysicsUserForSkeleton inner_000_r;

		public StretchToPhysicsUserForSkeleton inner_001_r;

		public StretchToPhysicsUserForSkeleton inner_002_r;

		public StretchToPhysicsUserForSkeleton inner_003_r;

		public StretchToPhysicsUserForSkeleton outter_f;

		public StretchToPhysicsUserForSkeleton outter_001_l;

		public StretchToPhysicsUserForSkeleton outter_002_l;

		public StretchToPhysicsUserForSkeleton outter_003_l;

		public StretchToPhysicsUserForSkeleton outter_001_r;

		public StretchToPhysicsUserForSkeleton outter_002_r;

		public StretchToPhysicsUserForSkeleton outter_003_r;

		public StretchToPhysicsUserForSkeleton outter_b;

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
		{
			forwardAxis = Vector3.forward
		};

		public StretchToConfig holeConfiguracion = new StretchToConfig
		{
			upwardAxis = Vector3.up
		};

		public StretchToConfig holeOutterConfiguracion = new StretchToConfig
		{
			upwardAxis = Vector3.up,
			positiveVolumeVariation = 0.5f,
			negativeVolumeVariation = 0.5f,
			maxXLocalScale = 5f,
			maxYLocalScale = 5f
		};

		protected override void OnInit()
		{
			AddOfInner();
			AddOfOutter();
		}

		private void AddOfInner()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string dEFAnusHole_L_ = instance.DEFAnusHole_L_000;
			string dEFAnusHole_L_2 = instance.DEFAnusHole_L_001;
			string dEFAnusHole_L_3 = instance.DEFAnusHole_L_002;
			string dEFAnusHole_L_4 = instance.DEFAnusHole_L_003;
			string dEFAnusHole_R_ = instance.DEFAnusHole_R_000;
			string dEFAnusHole_R_2 = instance.DEFAnusHole_R_001;
			string dEFAnusHole_R_3 = instance.DEFAnusHole_R_002;
			string dEFAnusHole_R_4 = instance.DEFAnusHole_R_003;
			string anusHole_L_ = instance.AnusHole_L_001;
			string anusHole_L_2 = instance.AnusHole_L_002;
			string anusHole_L_3 = instance.AnusHole_L_003;
			string anusHole_B = instance.AnusHole_B;
			string anusHole_R_ = instance.AnusHole_R_001;
			string anusHole_R_2 = instance.AnusHole_R_002;
			string anusHole_R_3 = instance.AnusHole_R_003;
			string anusHole_B2 = instance.AnusHole_B;
			CreateAndInitConstraint(ref inner_000_l, dEFAnusHole_L_, anusHole_L_, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_001_l, dEFAnusHole_L_2, anusHole_L_2, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_002_l, dEFAnusHole_L_3, anusHole_L_3, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_003_l, dEFAnusHole_L_4, anusHole_B, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_000_r, dEFAnusHole_R_, anusHole_R_, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_001_r, dEFAnusHole_R_2, anusHole_R_2, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_002_r, dEFAnusHole_R_3, anusHole_R_3, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_003_r, dEFAnusHole_R_4, anusHole_B2, holeConfiguracion, dampedTrackConfig);
		}

		private void AddOfOutter()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string sTRETCHAnusHoleOut_F = instance.STRETCHAnusHoleOut_F;
			string sTRETCHAnusHoleOut_L_ = instance.STRETCHAnusHoleOut_L_001;
			string sTRETCHAnusHoleOut_L_2 = instance.STRETCHAnusHoleOut_L_002;
			string sTRETCHAnusHoleOut_L_3 = instance.STRETCHAnusHoleOut_L_003;
			string sTRETCHAnusHoleOut_R_ = instance.STRETCHAnusHoleOut_R_001;
			string sTRETCHAnusHoleOut_R_2 = instance.STRETCHAnusHoleOut_R_002;
			string sTRETCHAnusHoleOut_R_3 = instance.STRETCHAnusHoleOut_R_003;
			string sTRETCHAnusHoleOut_B = instance.STRETCHAnusHoleOut_B;
			string anusHole_F = instance.AnusHole_F;
			string anusHole_L_ = instance.AnusHole_L_001;
			string anusHole_L_2 = instance.AnusHole_L_002;
			string anusHole_L_3 = instance.AnusHole_L_003;
			string anusHole_R_ = instance.AnusHole_R_001;
			string anusHole_R_2 = instance.AnusHole_R_002;
			string anusHole_R_3 = instance.AnusHole_R_003;
			string anusHole_B = instance.AnusHole_B;
			CreateAndInitConstraint(ref outter_f, sTRETCHAnusHoleOut_F, anusHole_F, holeOutterConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_001_l, sTRETCHAnusHoleOut_L_, anusHole_L_, holeOutterConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_002_l, sTRETCHAnusHoleOut_L_2, anusHole_L_2, holeOutterConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_003_l, sTRETCHAnusHoleOut_L_3, anusHole_L_3, holeOutterConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_001_r, sTRETCHAnusHoleOut_R_, anusHole_R_, holeOutterConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_002_r, sTRETCHAnusHoleOut_R_2, anusHole_R_2, holeOutterConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_003_r, sTRETCHAnusHoleOut_R_3, anusHole_R_3, holeOutterConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_b, sTRETCHAnusHoleOut_B, anusHole_B, holeOutterConfiguracion, dampedTrackConfig);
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
	}
}
