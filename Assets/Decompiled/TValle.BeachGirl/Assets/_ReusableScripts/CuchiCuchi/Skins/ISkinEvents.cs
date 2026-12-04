namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public interface ISkinEvents
	{
		void Adding(ArmatureSkins owner);

		void Added(ArmatureSkins owner);

		void Removing(ArmatureSkins owner);

		void Removed(ArmatureSkins owner);
	}
}
