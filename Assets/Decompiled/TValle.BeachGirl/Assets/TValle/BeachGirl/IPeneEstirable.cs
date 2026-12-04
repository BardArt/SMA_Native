using Assets._ReusableScripts.PhysicsScripts;
using Assets._ReusableScripts.PhysicsScripts.JointAdmins;

namespace Assets.TValle.BeachGirl
{
	public interface IPeneEstirable : IEstirable, IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple, IJointSuavisableV2, IFixableSuavisableJointAdmin, IFixableJointAdmin
	{
	}
}
