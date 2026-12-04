using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public interface IColisionContraBodyPartes
	{
		IReadOnlyList<BodyPartEnum> partesImpactadas { get; }
	}
}
