using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public interface IHitSkinEstimulablePorToques : IEstimulablePorToques, IComponentStartable
	{
		HitPartEnum hitParte { get; }
	}
}
