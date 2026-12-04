using System;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts.Vags
{
	public class VagLabiaConstraintsAdder : ConstraintsAdder
	{
		public StretchToPhysicsUserForSkeleton inner_000_l;

		public StretchToPhysicsUserForSkeleton inner_001_l;

		public StretchToPhysicsUserForSkeleton inner_002_l;

		public StretchToPhysicsUserForSkeleton inner_003_l;

		public StretchToPhysicsUserForSkeleton inner_004_l;

		public StretchToPhysicsUserForSkeleton inner_005_l;

		public StretchToPhysicsUserForSkeleton inner_006_l;

		public StretchToPhysicsUserForSkeleton inner_000_r;

		public StretchToPhysicsUserForSkeleton inner_001_r;

		public StretchToPhysicsUserForSkeleton inner_002_r;

		public StretchToPhysicsUserForSkeleton inner_003_r;

		public StretchToPhysicsUserForSkeleton inner_004_r;

		public StretchToPhysicsUserForSkeleton inner_005_r;

		public StretchToPhysicsUserForSkeleton inner_006_r;

		public StretchToPhysicsUserForSkeleton outter_000_l;

		public StretchToPhysicsUserForSkeleton outter_001_l;

		public StretchToPhysicsUserForSkeleton outter_002_l;

		public StretchToPhysicsUserForSkeleton outter_003_l;

		public StretchToPhysicsUserForSkeleton outter_004_l;

		public StretchToPhysicsUserForSkeleton outter_005_l;

		public StretchToPhysicsUserForSkeleton outter_006_l;

		public StretchToPhysicsUserForSkeleton outter_000_r;

		public StretchToPhysicsUserForSkeleton outter_001_r;

		public StretchToPhysicsUserForSkeleton outter_002_r;

		public StretchToPhysicsUserForSkeleton outter_003_r;

		public StretchToPhysicsUserForSkeleton outter_004_r;

		public StretchToPhysicsUserForSkeleton outter_005_r;

		public StretchToPhysicsUserForSkeleton outter_006_r;

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
		{
			forwardAxis = Vector3.forward
		};

		public StretchToConfig exteriorConfigiracion = new StretchToConfig
		{
			volumeVariation = 0.25f,
			upwardAxis = Vector3.up
		};

		public StretchToConfig interiorConfigiracion = new StretchToConfig
		{
			upwardAxis = Vector3.up
		};

		private Transform m_vagRoot;

		protected override void OnInit()
		{
			AddOfInner();
			AddOfOutter();
		}

		private void AddOfOutter()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string sTRETCHVagLipOut_L = instance.STRETCHVagLipOut_L;
			string sTRETCHVagLipOut_L_ = instance.STRETCHVagLipOut_L_001;
			string sTRETCHVagLipOut_L_2 = instance.STRETCHVagLipOut_L_002;
			string sTRETCHVagLipOut_L_3 = instance.STRETCHVagLipOut_L_003;
			string sTRETCHVagLipOut_L_4 = instance.STRETCHVagLipOut_L_004;
			string sTRETCHVagLipOut_L_5 = instance.STRETCHVagLipOut_L_005;
			string sTRETCHVagLipOut_L_6 = instance.STRETCHVagLipOut_L_006;
			string vagLip_L = instance.VagLip_L;
			string vagLip_L_ = instance.VagLip_L_001;
			string vagLip_L_2 = instance.VagLip_L_002;
			string vagLip_L_3 = instance.VagLip_L_003;
			string vagLip_L_4 = instance.VagLip_L_004;
			string vagLip_L_5 = instance.VagLip_L_005;
			string vagLip_L_6 = instance.VagLip_L_006;
			string sTRETCHVagLipOut_R = instance.STRETCHVagLipOut_R;
			string sTRETCHVagLipOut_R_ = instance.STRETCHVagLipOut_R_001;
			string sTRETCHVagLipOut_R_2 = instance.STRETCHVagLipOut_R_002;
			string sTRETCHVagLipOut_R_3 = instance.STRETCHVagLipOut_R_003;
			string sTRETCHVagLipOut_R_4 = instance.STRETCHVagLipOut_R_004;
			string sTRETCHVagLipOut_R_5 = instance.STRETCHVagLipOut_R_005;
			string sTRETCHVagLipOut_R_6 = instance.STRETCHVagLipOut_R_006;
			string vagLip_R = instance.VagLip_R;
			string vagLip_R_ = instance.VagLip_R_001;
			string vagLip_R_2 = instance.VagLip_R_002;
			string vagLip_R_3 = instance.VagLip_R_003;
			string vagLip_R_4 = instance.VagLip_R_004;
			string vagLip_R_5 = instance.VagLip_R_005;
			string vagLip_R_6 = instance.VagLip_R_006;
			CreateAndInitConstraint(ref outter_000_l, sTRETCHVagLipOut_L, vagLip_L, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_001_l, sTRETCHVagLipOut_L_, vagLip_L_, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_002_l, sTRETCHVagLipOut_L_2, vagLip_L_2, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_003_l, sTRETCHVagLipOut_L_3, vagLip_L_3, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_004_l, sTRETCHVagLipOut_L_4, vagLip_L_4, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_005_l, sTRETCHVagLipOut_L_5, vagLip_L_5, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_006_l, sTRETCHVagLipOut_L_6, vagLip_L_6, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_000_r, sTRETCHVagLipOut_R, vagLip_R, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_001_r, sTRETCHVagLipOut_R_, vagLip_R_, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_002_r, sTRETCHVagLipOut_R_2, vagLip_R_2, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_003_r, sTRETCHVagLipOut_R_3, vagLip_R_3, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_004_r, sTRETCHVagLipOut_R_4, vagLip_R_4, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_005_r, sTRETCHVagLipOut_R_5, vagLip_R_5, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_006_r, sTRETCHVagLipOut_R_6, vagLip_R_6, exteriorConfigiracion, dampedTrackConfig);
		}

		private void AddOfInner()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string dEFVagLip_L = instance.DEFVagLip_L;
			string dEFVagLip_L_ = instance.DEFVagLip_L_001;
			string dEFVagLip_L_2 = instance.DEFVagLip_L_002;
			string dEFVagLip_L_3 = instance.DEFVagLip_L_003;
			string dEFVagLip_L_4 = instance.DEFVagLip_L_004;
			string dEFVagLip_L_5 = instance.DEFVagLip_L_005;
			string dEFVagLip_L_6 = instance.DEFVagLip_L_006;
			string vagLip_L_ = instance.VagLip_L_001;
			string vagLip_L_2 = instance.VagLip_L_002;
			string vagLip_L_3 = instance.VagLip_L_003;
			string vagLip_L_4 = instance.VagLip_L_004;
			string vagLip_L_5 = instance.VagLip_L_005;
			string vagLip_L_6 = instance.VagLip_L_006;
			string vagLip_B = instance.VagLip_B;
			string dEFVagLip_R = instance.DEFVagLip_R;
			string dEFVagLip_R_ = instance.DEFVagLip_R_001;
			string dEFVagLip_R_2 = instance.DEFVagLip_R_002;
			string dEFVagLip_R_3 = instance.DEFVagLip_R_003;
			string dEFVagLip_R_4 = instance.DEFVagLip_R_004;
			string dEFVagLip_R_5 = instance.DEFVagLip_R_005;
			string dEFVagLip_R_6 = instance.DEFVagLip_R_006;
			string vagLip_R_ = instance.VagLip_R_001;
			string vagLip_R_2 = instance.VagLip_R_002;
			string vagLip_R_3 = instance.VagLip_R_003;
			string vagLip_R_4 = instance.VagLip_R_004;
			string vagLip_R_5 = instance.VagLip_R_005;
			string vagLip_R_6 = instance.VagLip_R_006;
			string vagLip_B2 = instance.VagLip_B;
			CreateAndInitConstraint(ref inner_000_l, dEFVagLip_L, vagLip_L_, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_001_l, dEFVagLip_L_, vagLip_L_2, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_002_l, dEFVagLip_L_2, vagLip_L_3, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_003_l, dEFVagLip_L_3, vagLip_L_4, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_004_l, dEFVagLip_L_4, vagLip_L_5, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_005_l, dEFVagLip_L_5, vagLip_L_6, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_006_l, dEFVagLip_L_6, vagLip_B, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_000_r, dEFVagLip_R, vagLip_R_, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_001_r, dEFVagLip_R_, vagLip_R_2, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_002_r, dEFVagLip_R_2, vagLip_R_3, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_003_r, dEFVagLip_R_3, vagLip_R_4, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_004_r, dEFVagLip_R_4, vagLip_R_5, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_005_r, dEFVagLip_R_5, vagLip_R_6, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_006_r, dEFVagLip_R_6, vagLip_B2, interiorConfigiracion, dampedTrackConfig);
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
