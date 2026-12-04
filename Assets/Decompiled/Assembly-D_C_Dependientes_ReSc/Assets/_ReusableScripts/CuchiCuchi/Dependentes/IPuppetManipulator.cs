namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public interface IPuppetManipulator
	{
		bool manipulando { get; }

		IPuppetManipulable manipulandoA { get; }

		IPuppetManipulatorData manipulandoData { get; }

		void Drop();
	}
}
