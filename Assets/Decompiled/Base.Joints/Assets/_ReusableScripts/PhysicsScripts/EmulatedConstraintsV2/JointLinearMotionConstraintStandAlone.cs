namespace Assets._ReusableScripts.PhysicsScripts.EmulatedConstraintsV2
{
	public sealed class JointLinearMotionConstraintStandAlone : JointLinearMotionConstraintBase
	{
		public override int updateEvent1Index => 53;

		public override int updateEvent1ExtraCalls => 3;

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			DoUpdate();
		}
	}
}
