using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts.Constraints;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas.Users;

namespace Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users
{
	public class StretchToPhysicsUserForSkeleton : StretchToBaseUserForSkeleton<StretchToPhysicsUserForSkeleton, ISystemaPhysicsStretchToUser, SystemaPhysicsStretchTo>, ISystemaPhysicsStretchToUser, IUserDeSystema<SystemaPhysicsStretchTo>, IUserDeSystema
	{
	}
}
