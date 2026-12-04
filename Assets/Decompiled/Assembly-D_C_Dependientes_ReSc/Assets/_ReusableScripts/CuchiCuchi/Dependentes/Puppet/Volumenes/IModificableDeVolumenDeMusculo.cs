using RootMotion.Dynamics;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Volumenes
{
	public interface IModificableDeVolumenDeMusculo
	{
		Muscle muscle { get; }

		BoxModificable boxModificable { get; }

		SphereModificable sphereModificable { get; }

		CapsuleModificable capsuleModificable { get; }
	}
}
