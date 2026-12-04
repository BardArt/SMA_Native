using System;
using Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts;
using Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Implementation.Constraints;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts;
using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.TValle.BeachGirl.Runtime.Constraints.Bocas
{
	public class LabiosFixTransfomrsConstraintsAdder : ConstraintsAdder
	{
		public FixTransformMainUserForSkeleton inner_Up_R;

		public FixTransformMainUserForSkeleton inner_Up_L;

		public FixTransformMainUserForSkeleton inner_Down_R;

		public FixTransformMainUserForSkeleton inner_Down_L;

		public FixTransformMainUserForSkeleton inner_Up_001_R;

		public FixTransformMainUserForSkeleton inner_Up_001_L;

		public FixTransformMainUserForSkeleton inner_Down_001_R;

		public FixTransformMainUserForSkeleton inner_Down_001_L;

		public FixTransformMainUserForSkeleton outter_Up;

		public FixTransformMainUserForSkeleton outter_Down;

		public FixTransformMainUserForSkeleton outter_Up_R;

		public FixTransformMainUserForSkeleton outter_Up_L;

		public FixTransformMainUserForSkeleton outter_Down_R;

		public FixTransformMainUserForSkeleton outter_Down_L;

		public FixTransformMainUserForSkeleton outter_R;

		public FixTransformMainUserForSkeleton outter_L;

		public FixTransformConfig configiracion = new FixTransformConfig
		{
			usarPosicion = true,
			usarRotacion = true,
			usarScala = true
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
			CreateAndInitConstraint(ref inner_Up_R, dEFLabioInUp_R, configiracion);
			CreateAndInitConstraint(ref inner_Up_L, dEFLabioInUp_L, configiracion);
			CreateAndInitConstraint(ref inner_Down_R, dEFLabioInDown_R, configiracion);
			CreateAndInitConstraint(ref inner_Down_L, dEFLabioInDown_L, configiracion);
			CreateAndInitConstraint(ref inner_Up_001_R, dEFLabioInUp_R_, configiracion);
			CreateAndInitConstraint(ref inner_Up_001_L, dEFLabioInUp_L_, configiracion);
			CreateAndInitConstraint(ref inner_Down_001_R, dEFLabioInDown_R_, configiracion);
			CreateAndInitConstraint(ref inner_Down_001_L, dEFLabioInDown_L_, configiracion);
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
			CreateAndInitConstraint(ref outter_Up, labioOutSTREUp, configiracion);
			CreateAndInitConstraint(ref outter_Down, labioOutSTREDown, configiracion);
			CreateAndInitConstraint(ref outter_Up_R, labioOutSTREUp_L, configiracion);
			CreateAndInitConstraint(ref outter_Up_L, labioOutSTREUp_R, configiracion);
			CreateAndInitConstraint(ref outter_Down_R, labioOutSTREDown_R, configiracion);
			CreateAndInitConstraint(ref outter_Down_L, labioOutSTREDown_L, configiracion);
			CreateAndInitConstraint(ref outter_R, labioOutSTRESide_R, configiracion);
			CreateAndInitConstraint(ref outter_L, labioOutSTRESide_L, configiracion);
		}

		private void CreateAndInitConstraint(ref FixTransformMainUserForSkeleton constraint, string constrained, FixTransformConfig config)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained);
			constraint.config = config;
			constraint.Init(constrainedSkeleton, constrained);
		}
	}
}
