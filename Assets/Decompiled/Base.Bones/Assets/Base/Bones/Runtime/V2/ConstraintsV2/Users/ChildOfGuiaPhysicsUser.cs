using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas.Users;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users
{
	public sealed class ChildOfGuiaPhysicsUser : ChildOfStandAloneBaseUser<ChildOfGuiaPhysicsUser, ISystemaParaGuiasPhysicsChildOfUser, SystemaParaGuiasPhysicsChildOf>, ISystemaParaGuiasPhysicsChildOfUser, IUserDeSystema<SystemaParaGuiasPhysicsChildOf>, IUserDeSystema, IChildOfConstraintUser
	{
	}
}
