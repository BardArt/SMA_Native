using Assets._ReusableScripts.PhysicsScripts.JointAdmins;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IJointSuavisableV2 : IFixableSuavisableJointAdmin, IFixableJointAdmin
	{
		DriversDeJointModificable suavisable { get; }
	}
}
