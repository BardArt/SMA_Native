using System;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Implementation.Constraints;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Constraints.Bocas
{
	[RequireComponent(typeof(LabiosStretchToPhysicsConstraintsAdder))]
	public class LabiosStretchToConstraintsAdder : ConstraintsAdder
	{
		public StretchToMainUserForSkeleton inner_Up_R;

		public StretchToMainUserForSkeleton inner_Up_L;

		public StretchToMainUserForSkeleton inner_Down_R;

		public StretchToMainUserForSkeleton inner_Down_L;

		public StretchToMainUserForSkeleton inner_Up_001_R;

		public StretchToMainUserForSkeleton inner_Up_001_L;

		public StretchToMainUserForSkeleton inner_Down_001_R;

		public StretchToMainUserForSkeleton inner_Down_001_L;

		public StretchToMainUserForSkeleton outter_Up;

		public StretchToMainUserForSkeleton outter_Down;

		public StretchToMainUserForSkeleton outter_Up_R;

		public StretchToMainUserForSkeleton outter_Up_L;

		public StretchToMainUserForSkeleton outter_Down_R;

		public StretchToMainUserForSkeleton outter_Down_L;

		public StretchToMainUserForSkeleton outter_R;

		public StretchToMainUserForSkeleton outter_L;

		private LabiosStretchToPhysicsConstraintsAdder m_LabiosStretchToPhysicsConstraintsAdder;

		protected override void OnInit()
		{
			m_LabiosStretchToPhysicsConstraintsAdder = GetComponent<LabiosStretchToPhysicsConstraintsAdder>();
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
			CreateAndInitConstraint(ref inner_Up_R, dEFLabioInUp_R, labioInUp_R, m_LabiosStretchToPhysicsConstraintsAdder.interiorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Up_L, dEFLabioInUp_L, labioInUp_L, m_LabiosStretchToPhysicsConstraintsAdder.interiorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Down_R, dEFLabioInDown_R, labioInDown_R, m_LabiosStretchToPhysicsConstraintsAdder.interiorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Down_L, dEFLabioInDown_L, labioInDown_L, m_LabiosStretchToPhysicsConstraintsAdder.interiorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Up_001_R, dEFLabioInUp_R_, labioInSide_R, m_LabiosStretchToPhysicsConstraintsAdder.interiorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Up_001_L, dEFLabioInUp_L_, labioInSide_L, m_LabiosStretchToPhysicsConstraintsAdder.interiorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Down_001_R, dEFLabioInDown_R_, labioInSide_R2, m_LabiosStretchToPhysicsConstraintsAdder.interiorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref inner_Down_001_L, dEFLabioInDown_L_, labioInSide_L2, m_LabiosStretchToPhysicsConstraintsAdder.interiorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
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
			CreateAndInitConstraint(ref outter_Up, labioOutSTREUp, labioInUp, m_LabiosStretchToPhysicsConstraintsAdder.exteriorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Down, labioOutSTREDown, labioInDown, m_LabiosStretchToPhysicsConstraintsAdder.exteriorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Up_R, labioOutSTREUp_L, labioInUp_L, m_LabiosStretchToPhysicsConstraintsAdder.exteriorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Up_L, labioOutSTREUp_R, labioInUp_R, m_LabiosStretchToPhysicsConstraintsAdder.exteriorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Down_R, labioOutSTREDown_R, labioInDown_R, m_LabiosStretchToPhysicsConstraintsAdder.exteriorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref outter_Down_L, labioOutSTREDown_L, labioInDown_L, m_LabiosStretchToPhysicsConstraintsAdder.exteriorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref outter_R, labioOutSTRESide_R, labioInSide_R, m_LabiosStretchToPhysicsConstraintsAdder.exteriorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
			CreateAndInitConstraint(ref outter_L, labioOutSTRESide_L, labioInSide_L, m_LabiosStretchToPhysicsConstraintsAdder.exteriorConfigiracion, m_LabiosStretchToPhysicsConstraintsAdder.dampedTrackConfig);
		}

		private void CreateAndInitConstraint(ref StretchToMainUserForSkeleton constraint, string constrained, string target, StretchToConfig stretchToConfig, DampedTrackConfig dampedTrackConfig)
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
