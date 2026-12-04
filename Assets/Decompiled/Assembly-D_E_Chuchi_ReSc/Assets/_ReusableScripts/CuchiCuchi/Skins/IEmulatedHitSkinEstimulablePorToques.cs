using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public interface IEmulatedHitSkinEstimulablePorToques : IEstimulablePorToques, IComponentStartable
	{
		BodyPartEnum bodyPart { get; }
	}
}
