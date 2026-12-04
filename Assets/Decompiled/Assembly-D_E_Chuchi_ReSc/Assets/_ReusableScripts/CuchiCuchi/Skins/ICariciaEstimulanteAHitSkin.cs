using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	[Obsolete]
	public interface ICariciaEstimulanteAHitSkin : IPhysicsCariciaEstimulante, IInteraccionEstimulante
	{
		HitSkin skinEstimulada { get; }

		List<BodyPartEnum> partesTocadasLista { get; }

		HashSet<int> partesTocadasSet { get; }

		List<HitSkin.Colision> collisionesContraHitSkin { get; }
	}
}
