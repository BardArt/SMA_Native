using System;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public abstract class RecalculableJoint<Tconfig> : RecalculableJointBase where Tconfig : RecalculableJointBase.JointConfiguracion
	{
		public sealed override JointConfiguracion configuracionBase => configuracion;

		public Action<RecalculableJoint<Tconfig>> beforeFixActionGeneric { get; set; }

		public abstract Tconfig configuracion { get; set; }

		public override void FixAdmins()
		{
			if (beforeFixActionGeneric != null)
			{
				beforeFixActionGeneric(this);
			}
			base.FixAdmins();
		}
	}
}
