using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public interface ILinearChain
	{
		EstadoDeCadena estado { get; }

		IReadOnlyList<RecalculableJointBase> puntosExcluyendoRootList { get; }

		void FixEnOrdenAsc();

		void KillForces();
	}
}
