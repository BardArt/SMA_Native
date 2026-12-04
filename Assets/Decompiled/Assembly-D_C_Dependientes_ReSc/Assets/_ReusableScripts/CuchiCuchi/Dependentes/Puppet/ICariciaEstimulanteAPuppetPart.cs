using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	[Obsolete]
	public interface ICariciaEstimulanteAPuppetPart : IPhysicsCariciaEstimulante, IInteraccionEstimulante
	{
		PuppetPart parteEstimulada { get; }

		List<PuppetPart.PartColision> collisionesContraPuppetPart { get; }
	}
}
