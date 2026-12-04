using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts.Constraints;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas.Users;

namespace Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users
{
	public class LimitAxisRotationPhysicsUserForSkeleton : LimitAxisRotationBaseUserForSkeleton<LimitAxisRotationPhysicsUserForSkeleton, ISystemaPhysicsLimitAxisRotationUser, SystemaPhysicsLimitAxisRotation>, ISystemaPhysicsLimitAxisRotationUser, IUserDeSystema<SystemaPhysicsLimitAxisRotation>, IUserDeSystema
	{
	}
}
