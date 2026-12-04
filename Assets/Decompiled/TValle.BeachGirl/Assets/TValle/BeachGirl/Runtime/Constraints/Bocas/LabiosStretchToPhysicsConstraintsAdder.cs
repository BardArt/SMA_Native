using System;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts;
using Assets._ReusableScripts.Globales.Mapas;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Constraints.Bocas
{
	public class LabiosStretchToPhysicsConstraintsAdder : ConstraintsAdder
	{
		public StretchToPhysicsUserForSkeleton inner_Up_R;

		public StretchToPhysicsUserForSkeleton inner_Up_L;

		public StretchToPhysicsUserForSkeleton inner_Down_R;

		public StretchToPhysicsUserForSkeleton inner_Down_L;

		public StretchToPhysicsUserForSkeleton inner_Up_001_R;

		public StretchToPhysicsUserForSkeleton inner_Up_001_L;

		public StretchToPhysicsUserForSkeleton inner_Down_001_R;

		public StretchToPhysicsUserForSkeleton inner_Down_001_L;

		public StretchToPhysicsUserForSkeleton outter_Up;

		public StretchToPhysicsUserForSkeleton outter_Down;

		public StretchToPhysicsUserForSkeleton outter_Up_R;

		public StretchToPhysicsUserForSkeleton outter_Up_L;

		public StretchToPhysicsUserForSkeleton outter_Down_R;

		public StretchToPhysicsUserForSkeleton outter_Down_L;

		public StretchToPhysicsUserForSkeleton outter_R;

		public StretchToPhysicsUserForSkeleton outter_L;

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
		{
			forwardAxis = Vector3.forward
		};

		public StretchToConfig exteriorConfigiracion = new StretchToConfig
		{
			volumeVariation = 0.5f,
			upwardAxis = Vector3.up,
			maxScale = new float2(2f, 2f)
		};

		public StretchToConfig interiorConfigiracion = new StretchToConfig
		{
			upwardAxis = Vector3.up,
			maxScale = new float2(3f, 3f)
		};

		protected override void OnInit()
		{
			AddOfInner();
			AddOfOutter();
		}

		private void AddOfInner()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string dEFLabioInUp_R = instance.DEFLabioInUp_R;
			string dEFLabioInUp_L = instance.DEFLabioInUp_L;
			string dEFLabioInDown_R = instance.DEFLabioInDown_R;
			string dEFLabioInDown_L = instance.DEFLabioInDown_L;
			string dEFLabioInUp_R_ = instance.DEFLabioInUp_R_001;
			string dEFLabioInUp_L_ = instance.DEFLabioInUp_L_001;
			string dEFLabioInDown_R_ = instance.DEFLabioInDown_R_001;
			string dEFLabioInDown_L_ = instance.DEFLabioInDown_L_001;
			string labioInUp_R = instance.LabioInUp_R;
			string labioInUp_L = instance.LabioInUp_L;
			string labioInDown_R = instance.LabioInDown_R;
			string labioInDown_L = instance.LabioInDown_L;
			string labioInSide_R = instance.LabioInSide_R;
			string labioInSide_L = instance.LabioInSide_L;
			string labioInSide_R2 = instance.LabioInSide_R;
			string labioInSide_L2 = instance.LabioInSide_L;
			CreateAndInitConstraint(ref inner_Up_R, dEFLabioInUp_R, labioInUp_R, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Up_L, dEFLabioInUp_L, labioInUp_L, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Down_R, dEFLabioInDown_R, labioInDown_R, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Down_L, dEFLabioInDown_L, labioInDown_L, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Up_001_R, dEFLabioInUp_R_, labioInSide_R, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Up_001_L, dEFLabioInUp_L_, labioInSide_L, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Down_001_R, dEFLabioInDown_R_, labioInSide_R2, interiorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Down_001_L, dEFLabioInDown_L_, labioInSide_L2, interiorConfigiracion, dampedTrackConfig);
		}

		private void AddOfOutter()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string labioOutSTREUp = instance.LabioOutSTREUp;
			string labioOutSTREDown = instance.LabioOutSTREDown;
			string labioOutSTREUp_L = instance.LabioOutSTREUp_L;
			string labioOutSTREUp_R = instance.LabioOutSTREUp_R;
			string labioOutSTREDown_R = instance.LabioOutSTREDown_R;
			string labioOutSTREDown_L = instance.LabioOutSTREDown_L;
			string labioOutSTRESide_R = instance.LabioOutSTRESide_R;
			string labioOutSTRESide_L = instance.LabioOutSTRESide_L;
			string labioInUp = instance.LabioInUp;
			string labioInDown = instance.LabioInDown;
			string labioInUp_L = instance.LabioInUp_L;
			string labioInUp_R = instance.LabioInUp_R;
			string labioInDown_R = instance.LabioInDown_R;
			string labioInDown_L = instance.LabioInDown_L;
			string labioInSide_R = instance.LabioInSide_R;
			string labioInSide_L = instance.LabioInSide_L;
			CreateAndInitConstraint(ref outter_Up, labioOutSTREUp, labioInUp, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Down, labioOutSTREDown, labioInDown, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Up_R, labioOutSTREUp_L, labioInUp_L, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Up_L, labioOutSTREUp_R, labioInUp_R, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Down_R, labioOutSTREDown_R, labioInDown_R, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Down_L, labioOutSTREDown_L, labioInDown_L, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_R, labioOutSTRESide_R, labioInSide_R, exteriorConfigiracion, dampedTrackConfig);
			CreateAndInitConstraint(ref outter_L, labioOutSTRESide_L, labioInSide_L, exteriorConfigiracion, dampedTrackConfig);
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
