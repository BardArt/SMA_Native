namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	public interface IEstimulablePorToques : IComponentStartable
	{
		EstimuledBy touchedBy { get; }
	}
}
