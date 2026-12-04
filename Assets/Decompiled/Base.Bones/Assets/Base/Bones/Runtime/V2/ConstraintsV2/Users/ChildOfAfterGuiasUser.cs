using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas.Users;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users
{
	public sealed class ChildOfAfterGuiasUser : ChildOfStandAloneBaseUser<ChildOfAfterGuiasUser, ISystemaAfterGuiasChildOfUser, SystemaAfterGuiasChildOf>, ISystemaAfterGuiasChildOfUser, IUserDeSystema<SystemaAfterGuiasChildOf>, IUserDeSystema, IChildOfConstraintUser
	{
	}
}
