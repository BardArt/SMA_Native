namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public interface IPuppetManipulable
	{
		bool siendoManipulado { get; }

		IPuppetManipulator by { get; }
	}
}
