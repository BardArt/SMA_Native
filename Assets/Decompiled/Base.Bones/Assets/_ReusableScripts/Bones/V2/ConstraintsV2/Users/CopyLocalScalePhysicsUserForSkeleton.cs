using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.CopyLocalScaleConstraints.Abstracts.Constraints;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas.Users;

namespace Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users
{
	public class CopyLocalScalePhysicsUserForSkeleton : CopyLocalScaleBaseUserForSkeleton<CopyLocalScalePhysicsUserForSkeleton, ISystemaPhysicsCopyLocalScaleUser, SystemaPhysicsCopyLocalScale>, ISystemaPhysicsCopyLocalScaleUser, IUserDeSystema<SystemaPhysicsCopyLocalScale>, IUserDeSystema
	{
	}
}
