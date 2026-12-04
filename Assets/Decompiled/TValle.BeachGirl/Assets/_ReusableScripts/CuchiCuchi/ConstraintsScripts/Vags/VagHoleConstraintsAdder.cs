using System;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts.Vags
{
	public class VagHoleConstraintsAdder : ConstraintsAdder
	{
		public StretchToPhysicsUserForSkeleton inner_000_l;

		public StretchToPhysicsUserForSkeleton inner_001_l;

		public StretchToPhysicsUserForSkeleton inner_002_l;

		public StretchToPhysicsUserForSkeleton inner_003_l;

		public StretchToPhysicsUserForSkeleton inner_000_r;

		public StretchToPhysicsUserForSkeleton inner_001_r;

		public StretchToPhysicsUserForSkeleton inner_002_r;

		public StretchToPhysicsUserForSkeleton inner_003_r;

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
		{
			forwardAxis = Vector3.forward
		};

		public StretchToConfig holeConfiguracion = new StretchToConfig
		{
			upwardAxis = Vector3.up,
			volumeVariation = 0.5f
		};

		protected override void OnInit()
		{
			AddOfInner();
		}

		private void AddOfInner()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string dEFVagHole_L_ = instance.DEFVagHole_L_000;
			string dEFVagHole_L_2 = instance.DEFVagHole_L_001;
			string dEFVagHole_L_3 = instance.DEFVagHole_L_002;
			string dEFVagHole_L_4 = instance.DEFVagHole_L_003;
			string dEFVagHole_R_ = instance.DEFVagHole_R_000;
			string dEFVagHole_R_2 = instance.DEFVagHole_R_001;
			string dEFVagHole_R_3 = instance.DEFVagHole_R_002;
			string dEFVagHole_R_4 = instance.DEFVagHole_R_003;
			string vagHole_L_ = instance.VagHole_L_001;
			string vagHole_L_2 = instance.VagHole_L_002;
			string vagHole_L_3 = instance.VagHole_L_003;
			string vagHole_B = instance.VagHole_B;
			string vagHole_R_ = instance.VagHole_R_001;
			string vagHole_R_2 = instance.VagHole_R_002;
			string vagHole_R_3 = instance.VagHole_R_003;
			string vagHole_B2 = instance.VagHole_B;
			CreateAndInitConstraint(ref inner_000_l, dEFVagHole_L_, vagHole_L_, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_001_l, dEFVagHole_L_2, vagHole_L_2, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_002_l, dEFVagHole_L_3, vagHole_L_3, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_003_l, dEFVagHole_L_4, vagHole_B, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_000_r, dEFVagHole_R_, vagHole_R_, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_001_r, dEFVagHole_R_2, vagHole_R_2, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_002_r, dEFVagHole_R_3, vagHole_R_3, holeConfiguracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_003_r, dEFVagHole_R_4, vagHole_B2, holeConfiguracion, dampedTrackConfig);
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
