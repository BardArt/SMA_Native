using System;

namespace RootMotion.Dynamics
{
	public static class MuscleHelpler
	{
		public static Muscle.Group Parce(this Muscle.GroupCompleto grupo)
		{
			return grupo switch
			{
				Muscle.GroupCompleto.Hips => Muscle.Group.Hips, 
				Muscle.GroupCompleto.Spine => Muscle.Group.Spine, 
				Muscle.GroupCompleto.Head => Muscle.Group.Head, 
				Muscle.GroupCompleto.Arm => Muscle.Group.Arm, 
				Muscle.GroupCompleto.Hand => Muscle.Group.Hand, 
				Muscle.GroupCompleto.Leg => Muscle.Group.Leg, 
				Muscle.GroupCompleto.Foot => Muscle.Group.Foot, 
				Muscle.GroupCompleto.Tail => Muscle.Group.Tail, 
				Muscle.GroupCompleto.Prop => Muscle.Group.Prop, 
				Muscle.GroupCompleto.Neck => Muscle.Group.Head, 
				Muscle.GroupCompleto.Chest => Muscle.Group.Spine, 
				Muscle.GroupCompleto.ForeArm => Muscle.Group.Arm, 
				Muscle.GroupCompleto.Calf => Muscle.Group.Leg, 
				Muscle.GroupCompleto.Shoulder => Muscle.Group.Arm, 
				_ => throw new ArgumentOutOfRangeException(grupo.ToString()), 
			};
		}
	}
}
