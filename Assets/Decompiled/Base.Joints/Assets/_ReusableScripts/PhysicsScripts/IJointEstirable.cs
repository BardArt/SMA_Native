using Assets._ReusableScripts.PhysicsScripts.JointAdmins;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IJointEstirable : IFixableEstirableJointAdmin, IFixableJointAdmin
	{
		DistanciasDeJointModificable estirable { get; }
	}
}
